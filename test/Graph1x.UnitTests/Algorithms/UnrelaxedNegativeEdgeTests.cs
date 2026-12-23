using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

/// <summary>
/// Dijkstra and A* reject a negative weight on an edge they examine. They do not
/// scan the graph first: a point-to-point query stops once the target is settled,
/// and checking every edge beforehand would cost O(E) per query and undo that.
/// These tests pin both halves of that contract.
/// </summary>
public class UnrelaxedNegativeEdgeTests
{
    /// <summary>
    /// s -> t costs 2 directly and -2 through a, but t is settled at distance 2
    /// before a (distance 3) is expanded, so the negative edge a -> t is never looked at.
    /// </summary>
    private static DirectedGraph<string, WeightedEdge<string, int>> NegativeEdgeBehindTheTarget()
    {
        var graph = new DirectedGraph<string, WeightedEdge<string, int>>();
        graph.AddEdge(new WeightedEdge<string, int>("s", "t", 2));
        graph.AddEdge(new WeightedEdge<string, int>("s", "a", 3));
        graph.AddEdge(new WeightedEdge<string, int>("a", "t", -5));
        return graph;
    }

    [Fact]
    public void ShortestPath_NegativeEdgeBeyondWhereTheSearchStops_IsNotDetected()
    {
        var graph = NegativeEdgeBehindTheTarget();

        var path = graph.ShortestPath("s", "t");

        Assert.Equal(["s", "t"], path.Path);
        Assert.Equal(2, path.Distance);
    }

    [Fact]
    public void AStarFindPath_NegativeEdgeBeyondWhereTheSearchStops_IsNotDetected()
    {
        var graph = NegativeEdgeBehindTheTarget();
        var algorithm = new AStarShortestPath<string, WeightedEdge<string, int>, int>(e => e.Weight, (_, _) => 0);

        var path = algorithm.FindPath(graph, "s", "t");

        Assert.Equal(["s", "t"], path.Path);
        Assert.Equal(2, path.Distance);
    }

    [Fact]
    public void ShortestPath_NegativeEdgeExaminedBeforeTheTargetIsSettled_ThrowsNegativeWeightException()
    {
        var graph = NegativeEdgeBehindTheTarget();

        // a is settled on the way to b, so its negative edge is examined.
        graph.AddEdge(new WeightedEdge<string, int>("a", "b", 10));

        Assert.Throws<NegativeWeightException>(() => graph.ShortestPath("s", "b"));
    }

    [Fact]
    public void AStarFindPath_NegativeEdgeExaminedBeforeTheTargetIsSettled_ThrowsNegativeWeightException()
    {
        var graph = NegativeEdgeBehindTheTarget();
        graph.AddEdge(new WeightedEdge<string, int>("a", "b", 10));
        var algorithm = new AStarShortestPath<string, WeightedEdge<string, int>, int>(e => e.Weight, (_, _) => 0);

        Assert.Throws<NegativeWeightException>(() => algorithm.FindPath(graph, "s", "b"));
    }

    [Fact]
    public void ShortestPathsFrom_NegativeEdgeReachableFromTheSource_ThrowsNegativeWeightException()
    {
        // The full single-source run examines every reachable edge, so it always finds one.
        var graph = NegativeEdgeBehindTheTarget();

        Assert.Throws<NegativeWeightException>(() => graph.ShortestPathsFrom("s"));
    }
}
