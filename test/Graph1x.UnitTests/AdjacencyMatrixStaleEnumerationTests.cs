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
    public void Edges_VertexRemovedDuringEnumeration_Throws()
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
    public void OutEdges_VertexRemovedDuringEnumeration_Throws()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("a", "c"));

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var edge in graph.OutEdges("a"))
            {
                graph.RemoveVertex(edge.Target);
            }
        });
    }

    [Fact]
    public void OutEdges_EdgesRemovedDuringEnumeration_RemovesEveryEdge()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("a", "c"));
        graph.AddEdge(new Edge<string>("a", "d"));

        var seen = new List<Edge<string>>();
        foreach (var edge in graph.OutEdges("a"))
        {
            seen.Add(edge);
            graph.RemoveEdge(edge);
        }

        Assert.Equal([new Edge<string>("a", "b"), new Edge<string>("a", "c"), new Edge<string>("a", "d")], seen);
        Assert.Equal(0, graph.EdgeCount);
    }

    [Fact]
    public void Edges_EdgesRemovedDuringEnumeration_RemovesTheChosenEdges()
    {
        var graph = new DirectedAdjacencyMatrixGraph<int, Edge<int>>();
        for (var source = 0; source < 3; source++)
        {
            for (var target = 0; target < 3; target++)
            {
                graph.AddEdge(new Edge<int>(source, target));
            }
        }

        foreach (var edge in graph.Edges)
        {
            if (edge.Source == edge.Target)
            {
                graph.RemoveEdge(edge);
            }
        }

        Assert.Equal(6, graph.EdgeCount);
        Assert.DoesNotContain(graph.Edges, edge => edge.Source == edge.Target);
    }

    [Fact]
    public void AdjacentEdges_UndirectedGraphEdgesRemovedDuringEnumeration_RemovesEveryEdge()
    {
        var graph = new UndirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("a", "c"));
        graph.AddEdge(new Edge<string>("b", "c"));

        var seen = 0;
        foreach (var edge in graph.AdjacentEdges("a"))
        {
            graph.RemoveEdge(edge);
            seen++;
        }

        Assert.Equal(2, seen);
        Assert.Equal([new Edge<string>("b", "c")], graph.Edges);
    }

    [Fact]
    public void Edges_EdgeAddedDuringEnumerationGrowingTheMatrix_DoesNotThrow()
    {
        var graph = new DirectedAdjacencyMatrixGraph<int, Edge<int>>();
        graph.AddEdge(new Edge<int>(0, 1));
        graph.AddEdge(new Edge<int>(1, 2));
        graph.AddEdge(new Edge<int>(2, 3));

        var seen = new List<Edge<int>>();
        foreach (var edge in graph.Edges)
        {
            seen.Add(edge);
            if (edge.Target == 1)
            {
                // A fifth and a sixth vertex: the matrix starts at four and is reallocated.
                graph.AddEdge(new Edge<int>(4, 5));
            }
        }

        Assert.Equal(4, graph.EdgeCount);
        Assert.Equal(
            [new Edge<int>(0, 1), new Edge<int>(1, 2), new Edge<int>(2, 3), new Edge<int>(4, 5)],
            seen);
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
    public void AdjacentEdges_DirectedGraphVertexRemovedBetweenItsRowAndColumn_Throws()
    {
        var graph = new DirectedAdjacencyMatrixGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("c", "a"));
        graph.AddVertex("unrelated");

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (var _ in graph.AdjacentEdges("a"))
            {
                graph.RemoveVertex("unrelated");
            }
        });
    }

    [Fact]
    public void AdjacentEdges_UndirectedGraphClearedDuringEnumeration_Throws()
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
