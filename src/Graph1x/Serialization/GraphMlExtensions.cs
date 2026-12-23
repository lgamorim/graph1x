using System.Globalization;
using System.Xml.Linq;
using Graph1x.Edges;

namespace Graph1x.Serialization;

/// <summary>
/// Exports graphs to GraphML (http://graphml.graphdrawing.org). Vertices are
/// declared first (isolated ones included) and edges follow in the graph's
/// enumeration order (grouped by source vertex); XML escaping is handled by
/// the writer, so markup characters in vertex strings are safe. A character
/// that XML 1.0 cannot represent at all, such as U+0001, makes the export
/// throw. Weights are written with the invariant culture.
/// </summary>
public static class GraphMlExtensions
{
    internal static readonly XNamespace Namespace = "http://graphml.graphdrawing.org/xmlns";
    internal const string WeightKeyId = "weight";

    /// <summary>Renders the graph in GraphML with default options.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdge">The edge type.</typeparam>
    /// <param name="graph">The graph to render.</param>
    /// <returns>The GraphML document text.</returns>
    public static string ToGraphMl<TVertex, TEdge>(this IReadOnlyGraph<TVertex, TEdge> graph)
        where TVertex : notnull
        where TEdge : IEdge<TVertex>
        => graph.ToGraphMl(new GraphMlExportOptions<TVertex, TEdge>());

    /// <summary>Renders the graph in GraphML.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdge">The edge type.</typeparam>
    /// <param name="graph">The graph to render.</param>
    /// <param name="options">Rendering options.</param>
    /// <returns>The GraphML document text; <c>edgedefault</c> follows <see cref="IReadOnlyGraph{TVertex, TEdge}.IsDirected"/>.</returns>
    /// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A vertex id or attribute value holds a character that XML 1.0 cannot represent.</exception>
    public static string ToGraphMl<TVertex, TEdge>(
        this IReadOnlyGraph<TVertex, TEdge> graph,
        GraphMlExportOptions<TVertex, TEdge> options)
        where TVertex : notnull
        where TEdge : IEdge<TVertex>
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(options);

        var vertexId = options.VertexId ?? (vertex => vertex.ToString() ?? string.Empty);

        // An edge endpoint only has to equal a stored vertex under the graph's
        // comparer, so its own text can differ from the declared node's. Edges
        // are written with the id of the stored vertex; an endpoint the graph
        // does not list keeps its own.
        var ids = new Dictionary<TVertex, string>(graph.VertexCount, graph.VertexComparer);
        string EndpointId(TVertex endpoint) => ids.TryGetValue(endpoint, out var id) ? id : vertexId(endpoint);

        // Key ids must be unique in the document, while attribute names only
        // have to be unique per element kind. Ids are handed out in the order
        // the keys are declared below.
        var takenKeyIds = new HashSet<string>(StringComparer.Ordinal);
        if (options.EdgeWeight is not null)
        {
            takenKeyIds.Add(WeightKeyId);
        }

        var vertexKeyIds = AssignKeyIds(options.VertexAttributes, "node", takenKeyIds);
        var edgeKeyIds = AssignKeyIds(options.EdgeAttributes, "edge", takenKeyIds);

        var graphElement = new XElement(
            Namespace + "graph",
            new XAttribute("id", options.GraphId),
            new XAttribute("edgedefault", graph.IsDirected ? "directed" : "undirected"));

        foreach (var vertex in graph.Vertices)
        {
            var id = vertexId(vertex);
            ids[vertex] = id;
            var nodeElement = new XElement(Namespace + "node", new XAttribute("id", id));
            AddDataElements(nodeElement, options.VertexAttributes, vertexKeyIds, vertex);
            graphElement.Add(nodeElement);
        }

        foreach (var edge in graph.Edges)
        {
            var edgeElement = new XElement(
                Namespace + "edge",
                new XAttribute("source", EndpointId(edge.Source)),
                new XAttribute("target", EndpointId(edge.Target)));

            if (options.EdgeWeight is not null)
            {
                edgeElement.Add(new XElement(
                    Namespace + "data",
                    new XAttribute("key", WeightKeyId),
                    options.EdgeWeight(edge).ToString(CultureInfo.InvariantCulture)));
            }

            AddDataElements(edgeElement, options.EdgeAttributes, edgeKeyIds, edge);
            graphElement.Add(edgeElement);
        }

        var root = new XElement(Namespace + "graphml");
        if (options.EdgeWeight is not null)
        {
            root.Add(new XElement(
                Namespace + "key",
                new XAttribute("id", WeightKeyId),
                new XAttribute("for", "edge"),
                new XAttribute("attr.name", "weight"),
                new XAttribute("attr.type", "double")));
        }

        AddKeyDeclarations(root, options.VertexAttributes, vertexKeyIds, "node");
        AddKeyDeclarations(root, options.EdgeAttributes, edgeKeyIds, "edge");

        root.Add(graphElement);
        return new XDocument(new XDeclaration("1.0", "utf-8", null), root).ToString();
    }

    /// <summary>
    /// Picks a key id for each attribute: its name when no earlier key has
    /// taken it, so that documents which were valid before come out unchanged,
    /// and otherwise the name qualified by <paramref name="domain"/>.
    /// </summary>
    private static string[] AssignKeyIds<T>(
        IReadOnlyList<GraphAttribute<T>> attributes,
        string domain,
        HashSet<string> taken)
    {
        var ids = new string[attributes.Count];
        for (var i = 0; i < ids.Length; i++)
        {
            var id = attributes[i].Name;
            for (var attempt = 1; !taken.Add(id); attempt++)
            {
                id = attempt == 1 ? $"{domain}.{attributes[i].Name}" : $"{domain}.{attributes[i].Name}.{attempt}";
            }

            ids[i] = id;
        }

        return ids;
    }

    private static void AddKeyDeclarations<T>(
        XElement root,
        IReadOnlyList<GraphAttribute<T>> attributes,
        string[] keyIds,
        string domain)
    {
        for (var i = 0; i < attributes.Count; i++)
        {
            root.Add(new XElement(
                Namespace + "key",
                new XAttribute("id", keyIds[i]),
                new XAttribute("for", domain),
                new XAttribute("attr.name", attributes[i].Name),
                new XAttribute("attr.type", AttributeTypeName(attributes[i].Type))));
        }
    }

    private static void AddDataElements<T>(
        XElement element,
        IReadOnlyList<GraphAttribute<T>> attributes,
        string[] keyIds,
        T item)
    {
        for (var i = 0; i < attributes.Count; i++)
        {
            if (attributes[i].GetValue(item).ToGraphMlText() is { } text)
            {
                element.Add(new XElement(Namespace + "data", new XAttribute("key", keyIds[i]), text));
            }
        }
    }

    internal static string AttributeTypeName(GraphAttributeType type) => type switch
    {
        GraphAttributeType.String => "string",
        GraphAttributeType.Bool => "boolean",
        GraphAttributeType.Int => "int",
        GraphAttributeType.Long => "long",
        GraphAttributeType.Float => "float",
        _ => "double",
    };
}
