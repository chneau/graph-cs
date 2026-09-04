using System.Collections.Concurrent;
using System.IO.Compression;
using System.Runtime.CompilerServices;

namespace Chneau.Graph;

/// <summary>
/// Represents a graph vertex holding outgoing neighbor edges and their sorted visitation order.
/// </summary>
public sealed class Vertex
{
    public Dictionary<int, int> Neighbours { get; } = new();
    public List<int> Order { get; } = new();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Sort()
    {
        Order.Sort((i, j) => Neighbours[i].CompareTo(Neighbours[j]));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddEdge(int to, int cost)
    {
        if (Neighbours.TryGetValue(to, out int val))
        {
            if (val == cost) return;
            Neighbours[to] = cost;
            Sort();
            return;
        }

        Neighbours[to] = cost;
        Order.Add(to);
        Sort();
    }
}

/// <summary>
/// A directed graph indexed by node integer ID.
/// </summary>
public sealed class Graph
{
    public Dictionary<int, Vertex> Vertices { get; } = new();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddBiEdge(int from, int to, int cost)
    {
        AddEdge(from, to, cost);
        AddEdge(to, from, cost);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddEdge(int from, int to, int cost)
    {
        if (!Vertices.TryGetValue(from, out var vFrom))
        {
            vFrom = new Vertex();
            Vertices[from] = vFrom;
        }

        if (!Vertices.ContainsKey(to))
        {
            Vertices[to] = new Vertex();
        }

        vFrom.AddEdge(to, cost);
    }
}

/// <summary>
/// Result of a Dijkstra shortest path evaluation.
/// </summary>
public sealed class Result
{
    public int Distance { get; set; }
    public List<int> Path { get; set; } = new();
}

/// <summary>
/// High-performance Dijkstra shortest path algorithm using a min-heap priority queue.
/// </summary>
public static class Dijkstra
{
    private sealed class Info : IComparable<Info>
    {
        public int Id { get; }
        public int Distance { get; }
        public List<int> Path { get; }

        public Info(int id, int distance, List<int> path)
        {
            Id = id;
            Distance = distance;
            Path = path;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Info? other)
        {
            if (other is null) return 1;
            int cmp = Distance.CompareTo(other.Distance);
            if (cmp == 0) return Id.CompareTo(other.Id);
            return cmp;
        }
    }

    public static Result? Shortest(Graph g, int from, int to)
    {
        ArgumentNullException.ThrowIfNull(g);

        if (!g.Vertices.ContainsKey(from) || !g.Vertices.ContainsKey(to))
            return null;

        var startInfo = new Info(from, 0, new List<int> { from });
        var distances = new Dictionary<int, Info> { [from] = startInfo };

        var pq = new PriorityQueue<Info, Info>();
        pq.Enqueue(startInfo, startInfo);

        var visited = new HashSet<int>();

        while (pq.Count > 0)
        {
            Info current = pq.Dequeue();
            int u = current.Id;

            if (u == to)
            {
                return new Result
                {
                    Distance = current.Distance,
                    Path = current.Path
                };
            }

            if (!visited.Add(u))
                continue;

            if (!g.Vertices.TryGetValue(u, out var vertex))
                continue;

            foreach (int neighbor in vertex.Order)
            {
                if (visited.Contains(neighbor))
                    continue;

                if (!vertex.Neighbours.TryGetValue(neighbor, out int edgeCost))
                    continue;

                int newDist = current.Distance + edgeCost;
                if (!distances.TryGetValue(neighbor, out var existing) || newDist < existing.Distance)
                {
                    var newPath = new List<int>(current.Path.Count + 1);
                    newPath.AddRange(current.Path);
                    newPath.Add(neighbor);

                    var nextInfo = new Info(neighbor, newDist, newPath);
                    distances[neighbor] = nextInfo;
                    pq.Enqueue(nextInfo, nextInfo);
                }
            }
        }

        return null;
    }
}

/// <summary>
/// Topology simplification: reduces dead ends and contracts intermediate degree-2 vertices.
/// </summary>
public static class Simplify
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RemoveEdge(Vertex v, int edge)
    {
        v.Neighbours.Remove(edge);
        v.Order.Remove(edge);
    }

    public static void Reduce(Graph g)
    {
        int l = g.Vertices.Count;
        while (true)
        {
            SimplifyStep(g);
            if (l == g.Vertices.Count) break;
            l = g.Vertices.Count;
        }

        while (true)
        {
            BiSimplifyStep(g);
            if (l == g.Vertices.Count) break;
            l = g.Vertices.Count;
        }
    }

    private static void SimplifyStep(Graph g)
    {
        var optimisable = new HashSet<int>();
        var where = new Dictionary<int, List<int>>();

        foreach (var (k, v) in g.Vertices)
        {
            if (v.Order.Count == 1)
                optimisable.Add(k);

            foreach (int i in v.Order)
            {
                if (!where.TryGetValue(i, out var list))
                {
                    list = new List<int>();
                    where[i] = list;
                }
                list.Add(k);
            }
        }

        var optCopy = new HashSet<int>(optimisable);
        foreach (int k in optCopy)
        {
            if (!where.TryGetValue(k, out var w) || w.Count != 1)
                optimisable.Remove(k);
        }

        foreach (int mid in optimisable)
        {
            int from = where[mid][0];
            if (mid == from) continue;
            if (!g.Vertices.ContainsKey(from)) continue;

            int to = g.Vertices[mid].Order[0];
            if (mid == to || from == to) continue;

            SimplifyVertices(g, from, mid, to);
            g.Vertices.Remove(mid);
        }
    }

    private static void BiSimplifyStep(Graph g)
    {
        var optimisable = new HashSet<int>();
        var where = new Dictionary<int, List<int>>();

        foreach (var (k, v) in g.Vertices)
        {
            if (v.Order.Count == 2)
                optimisable.Add(k);

            foreach (int i in v.Order)
            {
                if (!where.TryGetValue(i, out var list))
                {
                    list = new List<int>();
                    where[i] = list;
                }
                list.Add(k);
            }
        }

        var optCopy = new HashSet<int>(optimisable);
        foreach (int k in optCopy)
        {
            if (!where.TryGetValue(k, out var w) || w.Count != 2)
                optimisable.Remove(k);
        }

        foreach (int mid in optimisable)
        {
            int from = where[mid][0];
            int to = where[mid][1];

            if (!g.Vertices.TryGetValue(from, out var vFrom) ||
                !g.Vertices.TryGetValue(to, out var vTo) ||
                !g.Vertices.TryGetValue(mid, out var vMid))
                continue;

            if (!vFrom.Neighbours.ContainsKey(mid) ||
                !vMid.Neighbours.ContainsKey(to) ||
                !vTo.Neighbours.ContainsKey(mid) ||
                !vMid.Neighbours.ContainsKey(from))
                continue;

            if (from == mid || mid == to) continue;

            SimplifyVertices(g, from, mid, to);
            SimplifyVertices(g, to, mid, from);
            g.Vertices.Remove(mid);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool SimplifyVertices(Graph g, int from, int mid, int to)
    {
        if (!g.Vertices[from].Neighbours.TryGetValue(mid, out int cost1)) return false;
        if (!g.Vertices[mid].Neighbours.TryGetValue(to, out int cost2)) return false;

        RemoveEdge(g.Vertices[from], mid);
        g.Vertices[from].AddEdge(to, cost1 + cost2);
        return true;
    }
}

/// <summary>
/// GTFS transit data containers and streaming parser.
/// </summary>
public sealed class GTFS
{
    public Dictionary<string, Dictionary<string, StopTime>> StopTimes { get; } = new();
    public Dictionary<string, Calendar> Calendars { get; } = new();
    public Dictionary<string, Stop> Stops { get; } = new();

    public sealed class Calendar
    {
        public bool[] Days { get; } = new bool[7];
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public sealed class Stop
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }

    public sealed class StopTime
    {
        public string Arrival { get; set; } = "";
        public string Departure { get; set; } = "";
    }

    public static GTFS Read(string fpath)
    {
        using var archive = ZipFile.OpenRead(fpath);
        var gtfs = new GTFS();

        foreach (var entry in archive.Entries)
        {
            if (entry.Name == "calendar.txt")
            {
                using var stream = entry.Open();
                using var reader = new StreamReader(stream);
                string? header = reader.ReadLine();
                if (header == null) continue;

                var cols = header.Split(',');
                var idx = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < cols.Length; i++) idx[cols[i].Trim()] = i;

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    var c = new Calendar();
                    if (idx.TryGetValue("monday", out int m)) c.Days[0] = parts[m] != "0";
                    if (idx.TryGetValue("tuesday", out int tu)) c.Days[1] = parts[tu] != "0";
                    if (idx.TryGetValue("wednesday", out int w)) c.Days[2] = parts[w] != "0";
                    if (idx.TryGetValue("thursday", out int th)) c.Days[3] = parts[th] != "0";
                    if (idx.TryGetValue("friday", out int f)) c.Days[4] = parts[f] != "0";
                    if (idx.TryGetValue("saturday", out int sa)) c.Days[5] = parts[sa] != "0";
                    if (idx.TryGetValue("sunday", out int su)) c.Days[6] = parts[su] != "0";
                    if (idx.TryGetValue("start_date", out int s) && DateTime.TryParseExact(parts[s], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var dtStart))
                        c.Start = dtStart;
                    if (idx.TryGetValue("end_date", out int e) && DateTime.TryParseExact(parts[e], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var dtEnd))
                        c.End = dtEnd;

                    if (idx.TryGetValue("service_id", out int sid))
                        gtfs.Calendars[parts[sid]] = c;
                }
            }
            else if (entry.Name == "stops.txt")
            {
                using var stream = entry.Open();
                using var reader = new StreamReader(stream);
                string? header = reader.ReadLine();
                if (header == null) continue;

                var cols = header.Split(',');
                var idx = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < cols.Length; i++) idx[cols[i].Trim()] = i;

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    var stop = new Stop();
                    if (idx.TryGetValue("stop_lat", out int latIdx) && double.TryParse(parts[latIdx], out double lat))
                        stop.Lat = lat;
                    if (idx.TryGetValue("stop_lon", out int lonIdx) && double.TryParse(parts[lonIdx], out double lon))
                        stop.Lng = lon;

                    if (idx.TryGetValue("stop_id", out int sid))
                        gtfs.Stops[parts[sid]] = stop;
                }
            }
            else if (entry.Name == "stop_times.txt")
            {
                using var stream = entry.Open();
                using var reader = new StreamReader(stream);
                string? header = reader.ReadLine();
                if (header == null) continue;

                var cols = header.Split(',');
                var idx = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < cols.Length; i++) idx[cols[i].Trim()] = i;

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(',');
                    var st = new StopTime();
                    if (idx.TryGetValue("arrival_time", out int aIdx)) st.Arrival = parts[aIdx];
                    if (idx.TryGetValue("departure_time", out int dIdx)) st.Departure = parts[dIdx];

                    if (idx.TryGetValue("trip_id", out int tIdx) && idx.TryGetValue("stop_id", out int sIdx))
                    {
                        string tripId = parts[tIdx];
                        string stopId = parts[sIdx];
                        if (!gtfs.StopTimes.TryGetValue(tripId, out var map))
                        {
                            map = new Dictionary<string, StopTime>();
                            gtfs.StopTimes[tripId] = map;
                        }
                        map[stopId] = st;
                    }
                }
            }
        }

        return gtfs;
    }
}
