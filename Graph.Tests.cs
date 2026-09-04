using Xunit;

namespace Chneau.Graph.Tests;

public class GraphTests
{
    [Fact]
    public void TestDijkstraSimple1()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 1);
        g.AddEdge(1, 3, 1);
        g.AddEdge(2, 4, 5);
        g.AddEdge(3, 4, 1);
        g.AddEdge(4, 5, 1);

        var res = Dijkstra.Shortest(g, 1, 5);
        Assert.NotNull(res);
        Assert.Equal(new List<int> { 1, 3, 4, 5 }, res.Path);
        Assert.Equal(3, res.Distance);
    }

    [Fact]
    public void TestDijkstraSimple2()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 1);
        g.AddEdge(1, 3, 1);
        g.AddEdge(2, 4, 5);
        g.AddEdge(3, 4, 1);
        g.AddEdge(4, 5, 1);
        g.AddEdge(2, 5, 0);

        var res = Dijkstra.Shortest(g, 1, 5);
        Assert.NotNull(res);
        Assert.Equal(new List<int> { 1, 2, 5 }, res.Path);
        Assert.Equal(1, res.Distance);
    }

    [Fact]
    public void TestDijkstraUnreachable()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 5);
        g.AddEdge(3, 4, 2);

        var res = Dijkstra.Shortest(g, 1, 4);
        Assert.Null(res);
    }

    [Fact]
    public void TestDijkstraSameSourceAndTarget()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 5);

        var res = Dijkstra.Shortest(g, 1, 1);
        Assert.NotNull(res);
        Assert.Equal(0, res.Distance);
        Assert.Equal(new List<int> { 1 }, res.Path);
    }

    [Fact]
    public void TestSimplifySimple1()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 1);
        g.AddEdge(2, 3, 1);
        g.AddEdge(3, 4, 1);
        g.AddEdge(4, 5, 1);

        Simplify.Reduce(g);

        Assert.Equal(2, g.Vertices.Count);
        Assert.True(g.Vertices.ContainsKey(1));
        Assert.True(g.Vertices.ContainsKey(5));
        Assert.Equal(4, g.Vertices[1].Neighbours[5]);
    }

    [Fact]
    public void TestSimplifyBi1()
    {
        var g = new Graph();
        g.AddBiEdge(1, 2, 1);
        g.AddBiEdge(2, 3, 1);
        g.AddBiEdge(3, 4, 1);
        g.AddBiEdge(4, 5, 1);

        Simplify.Reduce(g);

        Assert.Equal(2, g.Vertices.Count);
        Assert.Equal(4, g.Vertices[1].Neighbours[5]);
        Assert.Equal(4, g.Vertices[5].Neighbours[1]);
    }

    [Fact]
    public void TestVertexEdgeReplacement()
    {
        var v = new Vertex();
        v.AddEdge(2, 10);
        Assert.Single(v.Order);
        Assert.Equal(10, v.Neighbours[2]);

        // Same cost should be no-op
        v.AddEdge(2, 10);
        Assert.Single(v.Order);

        // Updated cost
        v.AddEdge(2, 5);
        Assert.Single(v.Order);
        Assert.Equal(5, v.Neighbours[2]);
    }
}
