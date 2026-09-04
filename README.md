# graph-cs

[![NuGet](https://img.shields.io/nuget/v/Chneau.Graph.svg)](https://www.nuget.org/packages/Chneau.Graph/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Modern, high-performance graph processing, Dijkstra shortest path, topology simplification, and GTFS transit feed parser in C# (.NET 10).

Ported from [chneau/graph-java](https://github.com/chneau/graph-java) and [chneau/graph](https://github.com/chneau/graph).

## Features

- **Optimized Dijkstra Shortest Path**: $O((V + E) \log V)$ shortest-path search using .NET `PriorityQueue<TElement, TPriority>`.
- **Bidirectional Topology Reduction**: Iterative dead-end and degree-2 intermediate node contraction (`Simplify.Reduce(g)`).
- **Streaming GTFS Transit Archive Parser**: High-speed reader for GTFS `.zip` archives (`stops.txt`, `calendar.txt`, `stop_times.txt`).

## Installation

```bash
dotnet add package Chneau.Graph
```

## Quick Start

```csharp
using Chneau.Graph;

var g = new Graph();
g.AddBiEdge(1, 2, 5);
g.AddBiEdge(2, 3, 2);
g.AddBiEdge(1, 3, 10);

var res = Dijkstra.Shortest(g, 1, 3);
Console.WriteLine($"Distance: {res?.Distance}"); // 7
Console.WriteLine($"Path: [{string.Join(", ", res?.Path ?? [])}]"); // [1, 2, 3]

Simplify.Reduce(g);
```

## Benchmarks

Run benchmarks locally:

```bash
dotnet test -c Release --filter TestRunBenchmarkSuite --logger "console;verbosity=detailed"
```

## License

MIT © [chneau](https://github.com/chneau)
