using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class CutElementsOnImplicitGraphTests
{
    /// <summary>
    /// An undirected graph that builds its edges on demand, oriented away from the
    /// vertex asked about — so the edge seen from one endpoint is not equal to the
    /// edge seen from the other.
    /// </summary>
    private sealed class ImplicitGraph : IReadOnlyGraph<int, Edge<int>>
    {
        private readonly SortedDictionary<int, List<int>> _neighbors = [];

        public ImplicitGraph(params (int First, int Second)[] connections)
        {
            foreach (var (first, second) in connections)
            {
                NeighborsOf(first).Add(second);
                NeighborsOf(second).Add(first);
            }
        }

        public int VertexCount => _neighbors.Count;

        public int EdgeCount => _neighbors.Values.Sum(list => list.Count) / 2;

        public bool IsDirected => false;

        public bool AllowsParallelEdges => false;

        public IEqualityComparer<int> VertexComparer => EqualityComparer<int>.Default;

        public IEnumerable<int> Vertices => _neighbors.Keys;

        public IEnumerable<Edge<int>> Edges
            => _neighbors.SelectMany(pair => pair.Value.Where(other => pair.Key < other).Select(other => new Edge<int>(pair.Key, other)));

        public bool ContainsVertex(int vertex) => _neighbors.ContainsKey(vertex);

        public bool ContainsEdge(int source, int target)
            => _neighbors.TryGetValue(source, out var list) && list.Contains(target);

        public int Degree(int vertex) => _neighbors[vertex].Count;

        public IEnumerable<Edge<int>> AdjacentEdges(int vertex)
            => _neighbors[vertex].Select(other => new Edge<int>(vertex, other));

        private List<int> NeighborsOf(int vertex)
        {
            if (!_neighbors.TryGetValue(vertex, out var list))
            {
                list = [];
                _neighbors[vertex] = list;
            }

            return list;
        }
    }

    private static (int, int) Normalize(Edge<int> edge)
        => (Math.Min(edge.Source, edge.Target), Math.Max(edge.Source, edge.Target));

    [Fact]
    public void FindBridges_PathWithPerEndpointEdgeObjects_ReturnsEveryEdge()
    {
        var graph = new ImplicitGraph((0, 1), (1, 2));

        var bridges = graph.FindBridges();

        Assert.Equal([(0, 1), (1, 2)], bridges.Select(Normalize).Order());
    }

    [Fact]
    public void FindBridges_TwoTrianglesJoinedByOneEdge_ReturnsTheJoiningEdge()
    {
        var graph = new ImplicitGraph((0, 1), (1, 2), (2, 0), (2, 3), (3, 4), (4, 5), (5, 3));

        var bridges = graph.FindBridges();

        Assert.Equal([(2, 3)], bridges.Select(Normalize));
    }

    [Fact]
    public void TwoEdgeConnectedComponents_PathWithPerEndpointEdgeObjects_SeparatesEveryVertex()
    {
        var graph = new ImplicitGraph((0, 1), (1, 2));

        var components = graph.TwoEdgeConnectedComponents();

        Assert.Equal(3, components.Count);
    }

    [Fact]
    public void BiconnectedComponents_PathWithPerEndpointEdgeObjects_ListsEachConnectionOnce()
    {
        var graph = new ImplicitGraph((0, 1), (1, 2));

        var components = graph.BiconnectedComponents();

        Assert.Equal(2, components.Count);
        Assert.All(components, component => Assert.Single(component));
    }

    [Fact]
    public void FindArticulationPoints_PathWithPerEndpointEdgeObjects_ReturnsTheMiddleVertex()
    {
        var graph = new ImplicitGraph((0, 1), (1, 2));

        var points = graph.FindArticulationPoints();

        Assert.Equal([1], points);
    }

    [Fact]
    public void BiconnectedComponents_TwoTrianglesJoinedByOneEdge_ListsEachConnectionOnce()
    {
        var graph = new ImplicitGraph((0, 1), (1, 2), (2, 0), (2, 3), (3, 4), (4, 5), (5, 3));

        var components = graph.BiconnectedComponents();

        Assert.Equal([1, 3, 3], components.Select(component => component.Count).Order());
        Assert.Equal(7, components.SelectMany(component => component).Select(Normalize).Distinct().Count());
    }

    [Fact]
    public void FindBridges_ParallelConnectionWithPerEndpointEdgeObjects_ReturnsNoBridge()
    {
        var graph = new ImplicitGraph((0, 1), (0, 1), (1, 2));

        var bridges = graph.FindBridges();

        Assert.Equal([(1, 2)], bridges.Select(Normalize));
    }

    [Fact]
    public void BiconnectedComponents_ParallelConnectionWithPerEndpointEdgeObjects_KeepsBothEdges()
    {
        var graph = new ImplicitGraph((0, 1), (0, 1));

        var components = graph.BiconnectedComponents();

        Assert.Equal(2, Assert.Single(components).Count);
    }
}
