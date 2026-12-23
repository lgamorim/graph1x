using Graph1x.Serialization;

namespace Graph1x.UnitTests.Serialization;

public class GraphMlForeignDocumentTests
{
    private static string WeightedDocument(string edgeDefault, string keyId, string attributeName) => $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
          <key id="{keyId}" for="edge" attr.name="{attributeName}" attr.type="double"/>
          <graph edgedefault="{edgeDefault}">
            <node id="a"/>
            <node id="b"/>
            <edge source="a" target="b"><data key="{keyId}">2.5</data></edge>
          </graph>
        </graphml>
        """;

    private static string BooleanDocument(string value) => $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
          <key id="d0" for="node" attr.name="active" attr.type="boolean"/>
          <graph edgedefault="undirected">
            <node id="a"><data key="d0">{value}</data></node>
          </graph>
        </graphml>
        """;

    [Fact]
    public void ParseDirectedWeighted_KeyIdDiffersFromAttributeName_ReadsTheWeight()
    {
        var xml = WeightedDocument("directed", keyId: "d0", attributeName: "weight");

        var graph = GraphMl.ParseDirectedWeighted(xml);

        Assert.Equal(2.5, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void ParseUndirectedWeighted_KeyIdDiffersFromAttributeName_ReadsTheWeight()
    {
        var xml = WeightedDocument("undirected", keyId: "d0", attributeName: "weight");

        var graph = GraphMl.ParseUndirectedWeighted(xml);

        Assert.Equal(2.5, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void ParseDirectedWeighted_CustomWeightKeyNamesTheAttribute_ReadsTheWeight()
    {
        var xml = WeightedDocument("directed", keyId: "d7", attributeName: "cost");

        var graph = GraphMl.ParseDirectedWeighted(xml, weightKey: "cost");

        Assert.Equal(2.5, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void ParseDirectedWeighted_KeyIdEqualsWeightKey_StillReadsTheWeight()
    {
        var xml = WeightedDocument("directed", keyId: "weight", attributeName: "weight");

        var graph = GraphMl.ParseDirectedWeighted(xml);

        Assert.Equal(2.5, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void ParseDirectedWeighted_KeyIdAndAnotherKeysNameBothMatch_PrefersTheKeyId()
    {
        const string Xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <key id="d0" for="edge" attr.name="weight" attr.type="double"/>
              <key id="weight" for="edge" attr.name="cost" attr.type="double"/>
              <graph edgedefault="directed">
                <edge source="a" target="b"><data key="d0">1.5</data><data key="weight">4.5</data></edge>
              </graph>
            </graphml>
            """;

        var graph = GraphMl.ParseDirectedWeighted(Xml);

        Assert.Equal(4.5, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void ParseDirectedWeighted_OnlyANodeKeyHasTheName_ReadsNoWeight()
    {
        const string Xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <key id="d0" for="node" attr.name="weight" attr.type="double"/>
              <graph edgedefault="directed">
                <edge source="a" target="b"><data key="d0">1.5</data></edge>
              </graph>
            </graphml>
            """;

        var graph = GraphMl.ParseDirectedWeighted(Xml);

        Assert.Equal(0.0, Assert.Single(graph.Edges).Weight);
    }

    [Fact]
    public void ParseDirectedWeighted_KeyWithoutAForAttribute_ReadsTheWeight()
    {
        const string Xml = """
            <graphml>
              <key id="d0" attr.name="weight" attr.type="double"/>
              <graph edgedefault="directed">
                <edge source="a" target="b"><data key="d0">1.5</data></edge>
              </graph>
            </graphml>
            """;

        var graph = GraphMl.ParseDirectedWeighted(Xml);

        Assert.Equal(1.5, Assert.Single(graph.Edges).Weight);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    [InlineData("TRUE", true)]
    [InlineData(" true ", true)]
    [InlineData("\n      false\n    ", false)]
    [InlineData("1", true)]
    [InlineData("0", false)]
    public void ParseDocument_BooleanWrittenInAnotherCasing_IsParsed(string text, bool expected)
    {
        var xml = BooleanDocument(text);

        var document = GraphMl.ParseDocument(xml);

        Assert.Equal(expected, document.VertexData["a"]["active"]);
    }

    [Theory]
    [InlineData("yes")]
    [InlineData("")]
    [InlineData("truee")]
    public void ParseDocument_BooleanThatIsNotOne_ThrowsFormatException(string text)
    {
        var xml = BooleanDocument(text);

        Assert.Throws<FormatException>(() => GraphMl.ParseDocument(xml));
    }

    [Fact]
    public void ParseDirectedWeighted_KeysThatCannotNameTheWeight_AreSkipped()
    {
        // Three keys that must not be taken for the weight: one for nodes, one
        // without a name, and one without an id. The fourth is the real one.
        const string xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <key id="d0" for="node" attr.name="weight" attr.type="double"/>
              <key id="d1" for="edge" attr.type="double"/>
              <key for="edge" attr.name="weight" attr.type="double"/>
              <key id="d3" attr.name="weight" attr.type="double"/>
              <graph edgedefault="directed">
                <node id="a"/>
                <node id="b"/>
                <edge source="a" target="b">
                  <data>9</data>
                  <data key="d0">7</data>
                  <data key="d1">8</data>
                  <data key="d3">2.5</data>
                </edge>
              </graph>
            </graphml>
            """;

        var graph = GraphMl.ParseDirectedWeighted(xml);

        Assert.Equal(2.5, Assert.Single(graph.Edges).Weight);
    }
}
