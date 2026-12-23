using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class SubgraphVertexIdentityTests
{
    /// <summary>Compared by key only, so a lookup stub equals the full vertex stored in the graph.</summary>
    private sealed class City(string key, string? description = null) : IEquatable<City>
    {
        public string Key { get; } = key;

        public string? Description { get; } = description;

        public bool Equals(City? other) => other is not null && Key == other.Key;

        public override bool Equals(object? obj) => Equals(obj as City);

        public override int GetHashCode() => Key.GetHashCode(StringComparison.Ordinal);
    }

    [Fact]
    public void Subgraph_CustomComparerAndDifferentlySpelledSelection_KeepsTheGraphsOwnVertices()
    {
        var graph = new UndirectedGraph<string, Edge<string>>(StringComparer.OrdinalIgnoreCase);
        graph.AddEdge(new Edge<string>("Lisbon", "Porto"));

        var subgraph = graph.Subgraph(["LISBON", "porto"]);

        Assert.Equal(["Lisbon", "Porto"], subgraph.Vertices.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Subgraph_DirectedGraphWithCustomComparer_KeepsTheGraphsOwnVertices()
    {
        var graph = new DirectedGraph<string, Edge<string>>(StringComparer.OrdinalIgnoreCase);
        graph.AddEdge(new Edge<string>("Lisbon", "Porto"));

        var subgraph = graph.Subgraph(["LISBON", "porto"]);

        Assert.Equal(["Lisbon", "Porto"], subgraph.Vertices.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Subgraph_SelectionOfLookupStubs_KeepsTheStoredVertexInstances()
    {
        var lisbon = new City("lis", "Capital of Portugal");
        var porto = new City("opo", "Second city");
        var graph = new UndirectedGraph<City, Edge<City>>();
        graph.AddEdge(new Edge<City>(lisbon, porto));

        var subgraph = graph.Subgraph([new City("lis"), new City("opo")]);

        Assert.All(subgraph.Vertices, vertex => Assert.NotNull(vertex.Description));
    }

    [Fact]
    public void Subgraph_IsolatedVertexSelectedByAnotherSpelling_KeepsTheGraphsOwnVertex()
    {
        var graph = new UndirectedGraph<string, Edge<string>>(StringComparer.OrdinalIgnoreCase);
        graph.AddVertex("Faro");

        var subgraph = graph.Subgraph(["FARO"]);

        Assert.Equal(["Faro"], subgraph.Vertices);
    }

    [Fact]
    public void Subgraph_SelectionInAnotherOrder_KeepsTheOrderOfTheSelection()
    {
        var graph = new UndirectedGraph<string, Edge<string>>();
        graph.AddVertex("a");
        graph.AddVertex("b");
        graph.AddVertex("c");

        var subgraph = graph.Subgraph(["c", "a"]);

        Assert.Equal(["c", "a"], subgraph.Vertices);
    }
}
