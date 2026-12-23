using Graph1x.Serialization;

namespace Graph1x.UnitTests.Serialization;

public class ParseDocumentVertexDataTests
{
    [Fact]
    public void GraphJsonParseDocument_VertexDeclaredOnlyByAnEdge_HasAnEmptyVertexDataEntry()
    {
        const string Json = """{"directed":true,"edges":[{"source":"a","target":"b"}]}""";

        var document = GraphJson.ParseDocument(Json);

        Assert.All(document.Graph.Vertices, vertex => Assert.Empty(document.VertexData[vertex]));
    }

    [Fact]
    public void GraphJsonParseDocument_MixOfDeclaredAndEdgeOnlyVertices_CoversEveryVertex()
    {
        const string Json = """
            {"directed":false,
             "nodes":[{"id":"a","rank":1}],
             "edges":[{"source":"a","target":"b"}]}
            """;

        var document = GraphJson.ParseDocument(Json);

        Assert.Equal(document.Graph.Vertices.Order(), document.VertexData.Keys.Order());
    }

    [Fact]
    public void GraphMlParseDocument_VertexDeclaredOnlyByAnEdge_HasAnEmptyVertexDataEntry()
    {
        const string Xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <graph edgedefault="directed">
                <edge source="a" target="b"/>
              </graph>
            </graphml>
            """;

        var document = GraphMl.ParseDocument(Xml);

        Assert.All(document.Graph.Vertices, vertex => Assert.Empty(document.VertexData[vertex]));
    }

    [Fact]
    public void GraphMlParseDocument_NodeDeclaredAfterTheEdgeThatNamesIt_KeepsTheNodesData()
    {
        const string Xml = """
            <graphml xmlns="http://graphml.graphdrawing.org/xmlns">
              <key id="rank" for="node" attr.name="rank" attr.type="int"/>
              <graph edgedefault="directed">
                <edge source="a" target="b"/>
                <node id="a"><data key="rank">7</data></node>
              </graph>
            </graphml>
            """;

        var document = GraphMl.ParseDocument(Xml);

        Assert.Equal(7, document.VertexData["a"]["rank"]);
        Assert.Empty(document.VertexData["b"]);
    }

    [Fact]
    public void GraphJsonParseDocument_SelfLoopOnAnUndeclaredVertex_HasOneVertexDataEntry()
    {
        const string Json = """{"directed":true,"edges":[{"source":"a","target":"a"}]}""";

        var document = GraphJson.ParseDocument(Json);

        Assert.Empty(Assert.Single(document.VertexData).Value);
    }
}
