using System.Text;
using Graph1x.Edges;

namespace Graph1x.Serialization;

/// <summary>
/// Exports graphs to the Graphviz DOT language. Output is deterministic
/// (vertices in insertion order, edges in the graph's enumeration order —
/// grouped by source vertex — and <c>\n</c> line endings) so it can be
/// asserted, diffed, and cached; every identifier is quoted and escaped,
/// so arbitrary vertex strings are safe.
/// </summary>
public static class GraphDotExtensions
{
    /// <summary>Renders the graph in DOT with default options.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdge">The edge type.</typeparam>
    /// <param name="graph">The graph to render.</param>
    /// <returns>The DOT document.</returns>
    public static string ToDot<TVertex, TEdge>(this IReadOnlyGraph<TVertex, TEdge> graph)
        where TVertex : notnull
        where TEdge : IEdge<TVertex>
        => graph.ToDot(new DotExportOptions<TVertex, TEdge>());

    /// <summary>Renders the graph in DOT.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdge">The edge type.</typeparam>
    /// <param name="graph">The graph to render.</param>
    /// <param name="options">Rendering options.</param>
    /// <returns>The DOT document: <c>digraph</c>/<c>-&gt;</c> for directed graphs, <c>graph</c>/<c>--</c> for undirected ones.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    public static string ToDot<TVertex, TEdge>(
        this IReadOnlyGraph<TVertex, TEdge> graph,
        DotExportOptions<TVertex, TEdge> options)
        where TVertex : notnull
        where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(options);

        var vertexId = options.VertexLabel ?? (vertex => vertex.ToString() ?? string.Empty);
        var keyword = graph.IsDirected ? "digraph" : "graph";
        var edgeOperator = graph.IsDirected ? "->" : "--";

        // An edge endpoint only has to equal a stored vertex under the graph's
        // comparer, so its own text can differ from the declared node's. Edges
        // are written with the id of the stored vertex; an endpoint the graph
        // does not list keeps its own.
        var ids = new Dictionary<TVertex, string>(graph.VertexCount, graph.VertexComparer);
        string EndpointId(TVertex endpoint) => ids.TryGetValue(endpoint, out var id) ? id : vertexId(endpoint);

        var builder = new StringBuilder();
        builder.Append(keyword).Append(' ').Append(Quote(options.GraphName)).Append(" {\n");

        foreach (var vertex in graph.Vertices)
        {
            var id = vertexId(vertex);
            ids[vertex] = id;
            builder.Append("    ").Append(Quote(id)).Append(";\n");
        }

        foreach (var edge in graph.Edges)
        {
            builder.Append("    ")
                .Append(Quote(EndpointId(edge.Source)))
                .Append(' ').Append(edgeOperator).Append(' ')
                .Append(Quote(EndpointId(edge.Target)));

            if (options.EdgeLabel is not null)
            {
                builder.Append(" [label=").Append(Quote(options.EdgeLabel(edge))).Append(']');
            }

            builder.Append(";\n");
        }

        builder.Append("}\n");
        return builder.ToString();
    }

    private static string Quote(string? value)
    {
        // A selector written without nullable annotations, or the graph name,
        // can be null despite its type; that is written as an empty string.
        value ??= string.Empty;
        var builder = new StringBuilder(value.Length + 2);
        builder.Append('"');
        for (var i = 0; i < value.Length; i++)
        {
            var character = value[i];
            switch (character)
            {
                case '"':
                    builder.Append("\\\"");
                    break;
                case '\\':
                    builder.Append("\\\\");
                    break;
                case '\n':
                    builder.Append("\\n");
                    break;
                case '\r':
                    // CRLF is one line break, written by the \n that follows. A
                    // carriage return on its own is a line break too: dropping it
                    // would merge "a\rb" with "ab".
                    if (i + 1 == value.Length || value[i + 1] != '\n')
                    {
                        builder.Append("\\n");
                    }

                    break;
                default:
                    builder.Append(character);
                    break;
            }
        }

        builder.Append('"');
        return builder.ToString();
    }
}
