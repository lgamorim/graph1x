using System.Xml.Linq;
using Graph1x;
using Graph1x.Edges;
using Graph1x.Serialization;

namespace Graph1x.UnitTests.Serialization;

public class GraphMlSharedAttributeNameTests
{
    private static string ExportWithLabelOnBothDomains()
    {
        var graph = new DirectedGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));

        return graph.ToGraphMl(new GraphMlExportOptions<string, Edge<string>>
        {
            VertexAttributes = [GraphAttribute<string>.String("label", vertex => vertex.ToUpperInvariant())],
            EdgeAttributes = [GraphAttribute<Edge<string>>.Int("label", _ => 7)],
        });
    }

    [Fact]
    public void ToGraphMl_SameAttributeNameOnVerticesAndEdges_EmitsUniqueKeyIds()
    {
        var xml = ExportWithLabelOnBothDomains();

        var keyIds = XDocument.Parse(xml).Root!.Elements()
            .Where(element => element.Name.LocalName == "key")
            .Select(element => element.Attribute("id")!.Value)
            .ToList();

        Assert.Equal(keyIds.Distinct().Count(), keyIds.Count);
    }

    [Fact]
    public void ToGraphMl_SameAttributeNameOnVerticesAndEdges_RoundTripsBothWithTheirOwnTypes()
    {
        var xml = ExportWithLabelOnBothDomains();

        var document = GraphMl.ParseDocument(xml);

        Assert.Equal("A", document.VertexData["a"]["label"]);
        Assert.Equal(7, document.EdgeData[0]["label"]);
    }

    [Fact]
    public void ToGraphMl_AttributeNamesUniqueAcrossTheDocument_KeepsTheNamesAsKeyIds()
    {
        var graph = new DirectedGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));

        var xml = graph.ToGraphMl(new GraphMlExportOptions<string, Edge<string>>
        {
            VertexAttributes = [GraphAttribute<string>.String("label", vertex => vertex)],
            EdgeAttributes = [GraphAttribute<Edge<string>>.Int("rank", _ => 7)],
        });

        Assert.Equal(["label", "rank"], KeyIds(xml));
    }

    [Fact]
    public void ToGraphMl_VertexAttributeNamedLikeTheWeightKey_LeavesTheWeightKeyItsId()
    {
        var graph = new DirectedGraph<string, WeightedEdge<string, double>>();
        graph.AddEdge(new WeightedEdge<string, double>("a", "b", 2.5));

        var xml = graph.ToGraphMl(new GraphMlExportOptions<string, WeightedEdge<string, double>>
        {
            EdgeWeight = edge => edge.Weight,
            VertexAttributes = [GraphAttribute<string>.Double("weight", _ => 9.0)],
        });

        Assert.Equal(["weight", "node.weight"], KeyIds(xml));
        Assert.Equal(2.5, Assert.Single(GraphMl.ParseDirectedWeighted(xml).Edges).Weight);
        Assert.Equal(9.0, GraphMl.ParseDocument(xml).VertexData["a"]["weight"]);
    }

    [Fact]
    public void ToGraphMl_QualifiedIdAlreadyUsedAsAnAttributeName_StillEmitsUniqueKeyIds()
    {
        var graph = new DirectedGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));

        var xml = graph.ToGraphMl(new GraphMlExportOptions<string, Edge<string>>
        {
            VertexAttributes =
            [
                GraphAttribute<string>.String("label", vertex => vertex),
                GraphAttribute<string>.String("edge.label", vertex => vertex),
            ],
            EdgeAttributes = [GraphAttribute<Edge<string>>.Int("label", _ => 7)],
        });

        Assert.Equal(["label", "edge.label", "edge.label.2"], KeyIds(xml));
    }

    [Fact]
    public void ParseDocument_NodeKeyAndEdgeKeyShareAnId_TypesEachByItsOwnDeclaration()
    {
        // What ToGraphMl wrote up to 1.1.0 for the same attribute name in both domains.
        const string Xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <key id="label" for="node" attr.name="label" attr.type="string"/>
              <key id="label" for="edge" attr.name="label" attr.type="int"/>
              <graph edgedefault="directed">
                <node id="a"><data key="label">A</data></node>
                <node id="b"/>
                <edge source="a" target="b"><data key="label">7</data></edge>
              </graph>
            </graphml>
            """;

        var document = GraphMl.ParseDocument(Xml);

        Assert.Equal("A", document.VertexData["a"]["label"]);
        Assert.Equal(7, document.EdgeData[0]["label"]);
    }

    [Fact]
    public void ParseDocument_KeyDeclaredWithoutADomain_AppliesToNodesAndEdges()
    {
        const string Xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <key id="d0" attr.name="rank" attr.type="int"/>
              <graph edgedefault="directed">
                <node id="a"><data key="d0">1</data></node>
                <node id="b"/>
                <edge source="a" target="b"><data key="d0">2</data></edge>
              </graph>
            </graphml>
            """;

        var document = GraphMl.ParseDocument(Xml);

        Assert.Equal(1, document.VertexData["a"]["rank"]);
        Assert.Equal(2, document.EdgeData[0]["rank"]);
    }

    private static List<string> KeyIds(string xml)
        => XDocument.Parse(xml).Root!.Elements()
            .Where(element => element.Name.LocalName == "key")
            .Select(element => element.Attribute("id")!.Value)
            .ToList();
}
