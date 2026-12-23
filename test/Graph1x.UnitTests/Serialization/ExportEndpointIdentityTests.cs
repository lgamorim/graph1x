using Graph1x;
using Graph1x.Edges;
using Graph1x.Serialization;

namespace Graph1x.UnitTests.Serialization;

public class ExportEndpointIdentityTests
{
    /// <summary>One stored vertex "Lisbon", and an edge whose endpoint spells it "LISBON" — equal under the comparer.</summary>
    private static DirectedGraph<string, Edge<string>> CaseInsensitiveGraph()
    {
        var graph = new DirectedGraph<string, Edge<string>>(StringComparer.OrdinalIgnoreCase);
        graph.AddVertex("Lisbon");
        graph.AddEdge(new Edge<string>("LISBON", "Porto"));
        return graph;
    }

    [Fact]
    public void ToDot_EdgeEndpointSpelledDifferentlyFromTheStoredVertex_UsesTheDeclaredNodeId()
    {
        var graph = CaseInsensitiveGraph();

        var dot = graph.ToDot();

        Assert.DoesNotContain("LISBON", dot);
    }

    [Fact]
    public void ToGraphMl_EdgeEndpointSpelledDifferentlyFromTheStoredVertex_RoundTripsTheSameVertexCount()
    {
        var graph = CaseInsensitiveGraph();

        var parsed = GraphMl.Parse(graph.ToGraphMl());

        Assert.Equal(graph.VertexCount, parsed.VertexCount);
    }

    [Fact]
    public void ToJson_EdgeEndpointSpelledDifferentlyFromTheStoredVertex_RoundTripsTheSameVertexCount()
    {
        var graph = CaseInsensitiveGraph();

        var parsed = GraphJson.Parse(graph.ToJson());

        Assert.Equal(graph.VertexCount, parsed.VertexCount);
    }

    [Fact]
    public void ToDot_CustomVertexLabel_WritesEdgesWithTheStoredVertexsLabel()
    {
        var graph = CaseInsensitiveGraph();

        var dot = graph.ToDot(new DotExportOptions<string, Edge<string>> { VertexLabel = vertex => $"<{vertex}>" });

        Assert.Contains("\"<Lisbon>\" -> \"<Porto>\"", dot);
    }

    [Fact]
    public void ToJson_UndirectedGraphWithTheEndpointAsTarget_UsesTheDeclaredNodeId()
    {
        var graph = new UndirectedGraph<string, Edge<string>>(StringComparer.OrdinalIgnoreCase);
        graph.AddVertex("Lisbon");
        graph.AddEdge(new Edge<string>("Porto", "LISBON"));

        var json = graph.ToJson();

        Assert.DoesNotContain("LISBON", json);
    }
}
