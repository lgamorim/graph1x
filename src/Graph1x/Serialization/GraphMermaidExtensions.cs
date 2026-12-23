using System.Globalization;
using System.Text;
using Graph1x.Edges;

namespace Graph1x.Serialization;

/// <summary>
/// Exports graphs to Mermaid flowchart syntax. Output is deterministic
/// (vertices in insertion order, edges in the graph's enumeration order —
/// grouped by source vertex — and <c>\n</c> line endings) so it can be
/// asserted, diffed, and cached. Mermaid node identifiers cannot be arbitrary
/// strings, so nodes get synthetic identifiers (<c>v0</c>, <c>v1</c>, … in
/// insertion order) with the display label attached at declaration; labels
/// are escaped, so arbitrary vertex strings are safe and are shown as text,
/// never read as Mermaid syntax or as markup.
/// </summary>
public static class GraphMermaidExtensions
{
    /// <summary>Renders the graph as a Mermaid flowchart with default options.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdge">The edge type.</typeparam>
    /// <param name="graph">The graph to render.</param>
    /// <returns>The Mermaid document.</returns>
    public static string ToMermaid<TVertex, TEdge>(this IReadOnlyGraph<TVertex, TEdge> graph)
        where TVertex : notnull
        where TEdge : IEdge<TVertex>
        => graph.ToMermaid(new MermaidExportOptions<TVertex, TEdge>());

    /// <summary>Renders the graph as a Mermaid flowchart.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdge">The edge type.</typeparam>
    /// <param name="graph">The graph to render.</param>
    /// <param name="options">Rendering options.</param>
    /// <returns>The Mermaid document: <c>--&gt;</c> edges for directed graphs, <c>---</c> for undirected ones.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The <c>Direction</c> of <paramref name="options"/> is not a defined <see cref="MermaidDirection"/> value.</exception>
    public static string ToMermaid<TVertex, TEdge>(
        this IReadOnlyGraph<TVertex, TEdge> graph,
        MermaidExportOptions<TVertex, TEdge> options)
        where TVertex : notnull
        where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(options);

        var vertexLabel = options.VertexLabel ?? (vertex => vertex.ToString() ?? string.Empty);
        var edgeOperator = graph.IsDirected ? "-->" : "---";

        var builder = new StringBuilder();
        builder.Append("flowchart ").Append(DirectionCode(options.Direction)).Append('\n');

        var ids = new Dictionary<TVertex, string>(graph.VertexCount, graph.VertexComparer);
        foreach (var vertex in graph.Vertices)
        {
            var id = "v" + ids.Count.ToString(CultureInfo.InvariantCulture);
            ids[vertex] = id;
            builder.Append("    ").Append(id).Append("[\"");

            // A selector can return null despite its signature. Mermaid rejects
            // an empty quoted label, so an empty one is written as a space,
            // which it draws as a node without text.
            var label = vertexLabel(vertex);
            if (string.IsNullOrEmpty(label))
            {
                builder.Append(' ');
            }
            else
            {
                AppendEscaped(builder, label);
            }

            builder.Append("\"]\n");
        }

        foreach (var edge in graph.Edges)
        {
            builder.Append("    ").Append(ids[edge.Source]).Append(' ').Append(edgeOperator);

            // An empty edge label is a plain arrow: Mermaid rejects |""|.
            if (options.EdgeLabel?.Invoke(edge) is { Length: > 0 } edgeLabel)
            {
                builder.Append("|\"");
                AppendEscaped(builder, edgeLabel);
                builder.Append("\"|");
            }

            builder.Append(' ').Append(ids[edge.Target]).Append('\n');
        }

        return builder.ToString();
    }

    private static string DirectionCode(MermaidDirection direction) => direction switch
    {
        MermaidDirection.TopDown => "TD",
        MermaidDirection.LeftToRight => "LR",
        MermaidDirection.BottomToTop => "BT",
        MermaidDirection.RightToLeft => "RL",
        // Reported against the public method's parameter: the caller never
        // passed anything called "direction".
        _ => throw new ArgumentOutOfRangeException(
            "options",
            direction,
            $"Direction is not a defined {nameof(MermaidDirection)} value."),
    };

    private static void AppendEscaped(StringBuilder builder, string value)
    {
        // Before it decodes entities, Mermaid drops the last ';' of any line
        // that looks like a style or classDef statement ("style...:...#...;"),
        // which would cut an entity escape in half. Such a line needs a colon,
        // so in a label that could be taken for one the colons become entities.
        var escapeColons = value.Contains("style", StringComparison.Ordinal)
            || value.Contains("classDef", StringComparison.Ordinal);

        for (var i = 0; i < value.Length; i++)
        {
            var character = value[i];
            switch (character)
            {
                case '#':
                    // Mermaid reads '#' as the start of an entity escape, so a
                    // literal one must become an entity itself — otherwise the
                    // label "#quot;" would render as the quote below.
                    builder.Append("#35;");
                    break;
                case '"':
                    builder.Append("#quot;");
                    break;
                case '\n':
                    builder.Append("<br/>");
                    break;
                case '\r':
                    // CRLF is one line break, emitted for its \n; a carriage
                    // return on its own is a line break too.
                    if (i + 1 == value.Length || value[i + 1] != '\n')
                    {
                        builder.Append("<br/>");
                    }

                    break;
                case '`':
                    // "`...`" is a Markdown string to Mermaid, with its own syntax.
                    builder.Append("#96;");
                    break;
                case ':' when escapeColons:
                    builder.Append("#58;");
                    break;
                case '<':
                    // Mermaid renders labels as HTML, so the characters that
                    // are markup there must be entities to show as text.
                    builder.Append("#lt;");
                    break;
                case '>':
                    builder.Append("#gt;");
                    break;
                case '&':
                    builder.Append("#amp;");
                    break;
                case '%' when i + 1 < value.Length && value[i + 1] == '%':
                    // "%%" starts a Mermaid comment or directive wherever it
                    // appears in the document, so no two reach it side by side.
                    builder.Append("#37;");
                    break;
                default:
                    builder.Append(character);
                    break;
            }
        }
    }
}
