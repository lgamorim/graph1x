using Graph1x;
using Graph1x.Edges;

namespace Graph1x.UnitTests;

/// <summary>
/// A read-only graph that reports exactly what it is given, consistent or
/// not: an edge may name a vertex that <see cref="Vertices"/> does not list,
/// and <see cref="ContainsVertex"/> accepts such a vertex. The built-in graph
/// types cannot get into that state; a graph written by a user of the library
/// can, and the library says what it does with one.
/// </summary>
internal sealed class LooseGraph(IReadOnlyList<string> listed, IReadOnlyList<Edge<string>> edges)
    : IReadOnlyGraph<string, Edge<string>>
{
    public int VertexCount => listed.Count;

    public int EdgeCount => edges.Count;

    public bool IsDirected => true;

    public bool AllowsParallelEdges => false;

    public IEqualityComparer<string> VertexComparer => StringComparer.Ordinal;

    public IEnumerable<string> Vertices => listed;

    public IEnumerable<Edge<string>> Edges => edges;

    public bool ContainsVertex(string vertex)
        => listed.Contains(vertex) || edges.Any(edge => edge.Source == vertex || edge.Target == vertex);

    public bool ContainsEdge(string source, string target)
        => edges.Any(edge => edge.Source == source && edge.Target == target);

    public int Degree(string vertex) => AdjacentEdges(vertex).Count();

    public IEnumerable<Edge<string>> AdjacentEdges(string vertex) => edges.Where(edge => edge.Source == vertex);
}
