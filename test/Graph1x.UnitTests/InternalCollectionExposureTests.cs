using Graph1x;
using Graph1x.Edges;
using Graph1x.Hypergraphs;

namespace Graph1x.UnitTests;

public class InternalCollectionExposureTests
{
    /// <summary>Does what a caller holding the query result could do: empty it, if it is a writable collection.</summary>
    private static void ClearIfWritable<T>(IEnumerable<T> sequence)
    {
        if (sequence is ICollection<T> { IsReadOnly: false } collection)
        {
            collection.Clear();
        }
    }

    [Fact]
    public void OutEdges_OnDirectedMultigraph_CannotBeUsedToMutateTheGraph()
    {
        var graph = new DirectedMultigraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));

        ClearIfWritable(graph.OutEdges("a"));

        Assert.Equal(1, graph.OutDegree("a"));
    }

    [Fact]
    public void InEdges_OnDirectedMultigraph_CannotBeUsedToMutateTheGraph()
    {
        var graph = new DirectedMultigraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));

        ClearIfWritable(graph.InEdges("b"));

        Assert.Equal(1, graph.InDegree("b"));
    }

    [Fact]
    public void AdjacentEdges_OnUndirectedMultigraph_CannotBeUsedToMutateTheGraph()
    {
        var graph = new UndirectedMultigraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));

        ClearIfWritable(graph.AdjacentEdges("a"));

        Assert.Equal(1, graph.Degree("a"));
    }

    [Fact]
    public void AsReadOnly_OnDirectedMultigraph_CannotBeUsedToMutateTheSource()
    {
        var graph = new DirectedMultigraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        var view = graph.AsReadOnly();

        ClearIfWritable(view.OutEdges("a"));

        Assert.Equal(1, graph.OutDegree("a"));
    }

    [Fact]
    public void ToFrozen_OnUndirectedMultigraph_CannotBeMutatedThroughAdjacentEdges()
    {
        var graph = new UndirectedMultigraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        var frozen = graph.ToFrozen();

        ClearIfWritable(frozen.AdjacentEdges("a"));

        Assert.Equal(1, frozen.Degree("a"));
    }

    [Fact]
    public void Hyperedges_CannotBeUsedToMutateTheHypergraph()
    {
        var hypergraph = new Hypergraph<string>();
        hypergraph.AddHyperedge(["a", "b", "c"]);

        ClearIfWritable(hypergraph.Hyperedges);

        Assert.Equal(1, hypergraph.HyperedgeCount);
    }

    [Fact]
    public void IncidentHyperedges_CannotBeUsedToMutateTheHypergraph()
    {
        var hypergraph = new Hypergraph<string>();
        hypergraph.AddHyperedge(["a", "b", "c"]);

        ClearIfWritable(hypergraph.IncidentHyperedges("a"));

        Assert.Equal(1, hypergraph.Degree("a"));
    }

    [Fact]
    public void HyperedgeVertices_CannotBeUsedToAddAVertexTheHypergraphDoesNotKnow()
    {
        var hypergraph = new Hypergraph<string>();
        var hyperedge = hypergraph.AddHyperedge(["a", "b"]);

        if (hyperedge.Vertices is ISet<string> { IsReadOnly: false } writable)
        {
            writable.Add("zed");
        }

        Assert.Equal(2, hyperedge.Size);
        Assert.Single(hypergraph.ConnectedComponents());
    }

    [Fact]
    public void OutEdges_OnDirectedMultigraph_StillReflectsEdgesAddedLater()
    {
        var graph = new DirectedMultigraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        var outEdges = graph.OutEdges("a");

        graph.AddEdge(new Edge<string>("a", "b"));

        Assert.Equal(2, outEdges.Count());
    }

    [Fact]
    public void Hyperedges_StillReflectsHyperedgesAddedLater()
    {
        var hypergraph = new Hypergraph<string>();
        var hyperedges = hypergraph.Hyperedges;

        hypergraph.AddHyperedge(["a", "b"]);

        Assert.Single(hyperedges);
    }

    [Fact]
    public void HyperedgeVertices_AnswersSetQueriesLikeTheSetItWraps()
    {
        var hypergraph = new Hypergraph<string>(StringComparer.OrdinalIgnoreCase);
        var vertices = hypergraph.AddHyperedge(["a", "b"]).Vertices;

        Assert.Equal(2, vertices.Count);
        Assert.Equal(["a", "b"], vertices);
        Assert.Contains("A", vertices);
        Assert.True(vertices.SetEquals(["b", "a"]));
        Assert.True(vertices.Overlaps(["b", "c"]));
        Assert.True(vertices.IsSubsetOf(["a", "b", "c"]));
        Assert.True(vertices.IsProperSubsetOf(["a", "b", "c"]));
        Assert.True(vertices.IsSupersetOf(["a"]));
        Assert.True(vertices.IsProperSupersetOf(["a"]));
        Assert.False(vertices.IsProperSupersetOf(["a", "b"]));
    }
}
