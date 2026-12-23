using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class PartialTraversalAllocationTests
{
    private const int VertexCount = 100_000;

    // Visiting a handful of vertices needs a few hundred bytes; pre-sizing for
    // 100,000 vertices needs megabytes. The budget sits far from both.
    private const long AllocationBudgetInBytes = 64 * 1024;

    private static readonly UndirectedGraph<int, WeightedEdge<int, int>> LargePath = BuildPath();

    private static UndirectedGraph<int, WeightedEdge<int, int>> BuildPath()
    {
        var graph = new UndirectedGraph<int, WeightedEdge<int, int>>();
        for (var vertex = 0; vertex < VertexCount - 1; vertex++)
        {
            graph.AddEdge(new WeightedEdge<int, int>(vertex, vertex + 1, 1));
        }

        // A two-vertex component beside the path, for traversals that end on their own.
        graph.AddEdge(new WeightedEdge<int, int>(-1, -2, 1));
        return graph;
    }

    /// <summary>Bytes allocated on this thread by one call, after a warm-up call has paid for JIT and statics.</summary>
    private static long AllocatedBy(Action action)
    {
        action();
        var before = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    [Fact]
    public void BreadthFirstSearch_FirstFiveVerticesOfALargeGraph_AllocatesWithinTheBudget()
    {
        var allocated = AllocatedBy(() => _ = LargePath.BreadthFirstSearch(0).Take(5).Count());

        Assert.InRange(allocated, 0, AllocationBudgetInBytes);
    }

    [Fact]
    public void DepthFirstSearch_FirstFiveVerticesOfALargeGraph_AllocatesWithinTheBudget()
    {
        var allocated = AllocatedBy(() => _ = LargePath.DepthFirstSearch(0).Take(5).Count());

        Assert.InRange(allocated, 0, AllocationBudgetInBytes);
    }

    [Fact]
    public void DepthFirstSearchPostOrder_TwoVertexComponentOfALargeGraph_AllocatesWithinTheBudget()
    {
        var allocated = AllocatedBy(() => _ = LargePath.DepthFirstSearchPostOrder(-1).Count());

        Assert.InRange(allocated, 0, AllocationBudgetInBytes);
    }

    [Fact]
    public void ShortestPath_BetweenAdjacentVerticesOfALargeGraph_AllocatesWithinTheBudget()
    {
        var allocated = AllocatedBy(() => _ = LargePath.ShortestPath(0, 1));

        Assert.InRange(allocated, 0, AllocationBudgetInBytes);
    }
}
