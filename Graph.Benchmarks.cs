using System.Diagnostics;
using Xunit;

namespace Chneau.Graph.Benchmarks;

public static class GraphBenchmarks
{
    public static void RunBenchmarks(TextWriter? writer = null)
    {
        writer ??= Console.Out;
        writer.WriteLine("========================================================");
        writer.WriteLine("Running Graph Benchmarks (.NET 10 Suite)");
        writer.WriteLine("========================================================");

        int gridSize = 30; // 900 vertices
        var g = new Graph();
        var rng = new Random(42);

        for (int r = 0; r < gridSize; r++)
        {
            for (int c = 0; c < gridSize; c++)
            {
                int u = r * gridSize + c;
                if (c + 1 < gridSize)
                {
                    int right = r * gridSize + (c + 1);
                    int cost = 1 + rng.Next(10);
                    g.AddBiEdge(u, right, cost);
                }
                if (r + 1 < gridSize)
                {
                    int down = (r + 1) * gridSize + c;
                    int cost = 1 + rng.Next(10);
                    g.AddBiEdge(u, down, cost);
                }
            }
        }

        int target = (gridSize - 1) * gridSize + (gridSize - 1);

        // Warmup
        for (int i = 0; i < 500; i++)
        {
            Dijkstra.Shortest(g, 0, target);
        }

        // Benchmark 1: Dijkstra on 900-vertex grid graph
        int dijkstraRuns = 5_000;
        long memBefore1 = GC.GetAllocatedBytesForCurrentThread();
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < dijkstraRuns; i++)
        {
            Dijkstra.Shortest(g, 0, target);
        }
        sw.Stop();
        long memAfter1 = GC.GetAllocatedBytesForCurrentThread();
        double d1 = sw.Elapsed.TotalMilliseconds;
        double us1 = sw.Elapsed.TotalMicroseconds / dijkstraRuns;
        double b1 = (double)(memAfter1 - memBefore1) / dijkstraRuns;
        writer.WriteLine($"1. Dijkstra Shortest Path ({dijkstraRuns} calls, 900 nodes):   {d1,6:F1} ms ({us1:F3} us/op, {b1:F1} B/op)");

        // Benchmark 2: Graph Construction
        int constructRuns = 10_000;
        long memBefore2 = GC.GetAllocatedBytesForCurrentThread();
        sw.Restart();
        for (int i = 0; i < constructRuns; i++)
        {
            var small = new Graph();
            for (int k = 0; k < 20; k++)
            {
                small.AddBiEdge(k, k + 1, k + 2);
            }
        }
        sw.Stop();
        long memAfter2 = GC.GetAllocatedBytesForCurrentThread();
        double d2 = sw.Elapsed.TotalMilliseconds;
        double us2 = sw.Elapsed.TotalMicroseconds / constructRuns;
        double b2 = (double)(memAfter2 - memBefore2) / constructRuns;
        writer.WriteLine($"2. Graph Construction ({constructRuns} calls):                 {d2,6:F1} ms ({us2:F3} us/op, {b2:F1} B/op)");

        // Benchmark 3: Graph Simplification
        int simplifyRuns = 5_000;
        long memBefore3 = GC.GetAllocatedBytesForCurrentThread();
        sw.Restart();
        for (int i = 0; i < simplifyRuns; i++)
        {
            var chain = new Graph();
            for (int k = 0; k < 20; k++)
            {
                chain.AddBiEdge(k, k + 1, 1);
            }
            Simplify.Reduce(chain);
        }
        sw.Stop();
        long memAfter3 = GC.GetAllocatedBytesForCurrentThread();
        double d3 = sw.Elapsed.TotalMilliseconds;
        double us3 = sw.Elapsed.TotalMicroseconds / simplifyRuns;
        double b3 = (double)(memAfter3 - memBefore3) / simplifyRuns;
        writer.WriteLine($"3. Topology Reduction / Simplify ({simplifyRuns} calls):       {d3,6:F1} ms ({us3:F3} us/op, {b3:F1} B/op)");
        writer.WriteLine("========================================================");
    }
}

public class BenchmarkRunnerTests
{
    [Fact]
    public void TestRunBenchmarkSuite()
    {
        GraphBenchmarks.RunBenchmarks(Console.Out);
    }
}
