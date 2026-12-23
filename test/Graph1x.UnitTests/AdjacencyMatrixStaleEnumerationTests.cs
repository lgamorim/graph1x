using Graph1x;
using Graph1x.Edges;

namespace Graph1x.UnitTests;

public class AdjacencyMatrixStaleEnumerationTests
{
    [Fact]
    public void OutEdges_EnumeratedAfterRemoveVertexMovedTheRow_ReflectsTheGraphAsItIsNow()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("b", "x"));
        graph.AddEdge(new Edge<string>("a", "x"));
        var outEdgesOfA = graph.OutEdges("a");

        graph.RemoveVertex("b");

        Assert.Equal([new Edge<string>("a", "x")], outEdgesOfA);
    }

    [Fact]
    public void InEdges_EnumeratedAfterRemoveVertexMovedTheColumn_ReflectsTheGraphAsItIsNow()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("x", "b"));
        graph.AddEdge(new Edge<string>("x", "a"));
        var inEdgesOfA = graph.InEdges("a");

        graph.RemoveVertex("b");

        Assert.Equal([new Edge<string>("x", "a")], inEdgesOfA);
    }

    [Fact]
    public void AdjacentEdges_EnumeratedAfterRemoveVertexMovedTheRow_ReflectsTheGraphAsItIsNow()
    {
        var graph = new UndirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("b", "x"));
        graph.AddEdge(new Edge<string>("a", "x"));
        var adjacentToA = graph.AdjacentEdges("a");

        graph.RemoveVertex("b");

        Assert.Equal([new Edge<string>("a", "x")], adjacentToA);
    }

    [Fact]
    public void OutEdges_EnumeratedAfterClearShrankTheMatrix_ReflectsTheGraphAsItIsNow()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        foreach (var vertex in new[] { "a", "b", "c", "d", "e" })
        {
            graph.AddVertex(vertex);
        }

        var outEdgesOfE = graph.OutEdges("e");

        graph.Clear();
        graph.AddVertex("e");

        Assert.Empty(outEdgesOfE);
    }

    [Fact]
    public void Edges_MutatedDuringEnumeration_Throws()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("b", "c"));
        graph.AddEdge(new Edge<string>("c", "a"));

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var edge in graph.Edges)
            {
                graph.RemoveVertex(edge.Source);
            }
        });
    }

    [Fact]
    public void OutEdges_MutatedDuringEnumeration_Throws()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("a", "c"));

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var edge in graph.OutEdges("a"))
            {
                graph.RemoveEdge(edge);
            }
        });
    }

    [Fact]
    public void OutEdges_EnumeratedAfterItsVertexWasRemoved_ThrowsInvalidOperationException()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "x"));
        var outEdgesOfA = graph.OutEdges("a");

        graph.RemoveVertex("a");

        Assert.Throws<InvalidOperationException>(() => outEdgesOfA.ToList());
    }

    [Fact]
    public void OutEdges_EnumeratedAfterAnEdgeWasAdded_IncludesIt()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        var outEdgesOfA = graph.OutEdges("a");

        graph.AddEdge(new Edge<string>("a", "c"));

        Assert.Equal([new Edge<string>("a", "b"), new Edge<string>("a", "c")], outEdgesOfA);
    }

    [Fact]
    public void AdjacentEdges_DirectedGraphMutatedBetweenItsRowAndColumn_Throws()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("c", "a"));

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var edge in graph.AdjacentEdges("a"))
            {
                graph.AddVertex("z" + edge.Target);
            }
        });
    }

    [Fact]
    public void AdjacentEdges_UndirectedGraphMutatedDuringEnumeration_Throws()
    {
        var graph = new UndirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("a", "c"));

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var _ in graph.AdjacentEdges("a"))
            {
                graph.Clear();
            }
        });
    }

    [Fact]
    public void Edges_EnumeratedTwiceAroundAMutation_SecondEnumerationSucceeds()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        var edges = graph.Edges;
        _ = edges.ToList();

        graph.AddEdge(new Edge<string>("b", "c"));

        Assert.Equal(2, edges.Count());
    }

    [Fact]
    public void OutEdges_FailedMutationDuringEnumeration_DoesNotThrow()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("a", "c"));

        var seen = 0;
        foreach (var edge in graph.OutEdges("a"))
        {
            graph.AddEdge(edge); // already present: returns false, changes nothing
            graph.RemoveVertex("missing");
            seen++;
        }

        Assert.Equal(2, seen);
    }
}
