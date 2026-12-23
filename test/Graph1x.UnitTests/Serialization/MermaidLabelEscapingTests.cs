using System.Text.RegularExpressions;
using Graph1x;
using Graph1x.Edges;
using Graph1x.Serialization;

namespace Graph1x.UnitTests.Serialization;

public partial class MermaidLabelEscapingTests
{
    private static DirectedGraph<string, Edge<string>> SingleEdge(string source = "a", string target = "b")
    {
        var graph = new DirectedGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>(source, target));
        return graph;
    }

    // Mermaid strips the last ';' of any source line matching this pattern before it
    // decodes entities (a rule meant for "style" statements), which corrupts an entity
    // escape on a label line. Pattern taken from mermaid's encodeEntities.
    [GeneratedRegex(@"style.*:\S*#.*;")]
    private static partial Regex MermaidStyleStatement();

    [Fact]
    public void ToMermaid_EmptyVertexLabel_DoesNotEmitAnEmptyQuotedLabel()
    {
        var graph = SingleEdge(source: string.Empty);

        var mermaid = graph.ToMermaid();

        Assert.DoesNotContain("[\"\"]", mermaid);
    }

    [Fact]
    public void ToMermaid_EmptyEdgeLabel_DoesNotEmitAnEmptyQuotedLabel()
    {
        var graph = SingleEdge();

        var mermaid = graph.ToMermaid(new MermaidExportOptions<string, Edge<string>> { EdgeLabel = _ => string.Empty });

        Assert.DoesNotContain("|\"\"|", mermaid);
    }

    [Fact]
    public void ToMermaid_LabelStartingWithBacktick_DoesNotOpenAMarkdownString()
    {
        var graph = SingleEdge(source: "`a` and `b`");

        var mermaid = graph.ToMermaid();

        Assert.DoesNotContain("[\"`", mermaid);
    }

    [Fact]
    public void ToMermaid_EdgeLabelStartingWithBacktick_DoesNotOpenAMarkdownString()
    {
        var graph = SingleEdge();

        var mermaid = graph.ToMermaid(new MermaidExportOptions<string, Edge<string>> { EdgeLabel = _ => "`x`" });

        Assert.DoesNotContain("|\"`", mermaid);
    }

    [Fact]
    public void ToMermaid_LabelLikeAStyleStatement_IsNotMatchedByMermaidsStyleRule()
    {
        var graph = SingleEdge(source: "style:#fff");

        var mermaid = graph.ToMermaid();

        Assert.DoesNotMatch(MermaidStyleStatement(), mermaid);
    }

    [Fact]
    public void ToMermaid_LoneCarriageReturn_KeepsTheLineBreak()
    {
        var graph = SingleEdge(source: "line1\rline2");

        var mermaid = graph.ToMermaid();

        Assert.DoesNotContain("line1line2", mermaid);
    }

    [Fact]
    public void ToMermaid_VertexLabelSelectorReturnsNull_DoesNotThrowNullReferenceException()
    {
        var graph = SingleEdge();
        var options = new MermaidExportOptions<string, Edge<string>>
        {
            // The selector's return type is non-nullable; this is what a caller with
            // nullable analysis disabled, or a missing dictionary entry, can still do.
            VertexLabel = _ => null!,
        };

        var exception = Record.Exception(() => graph.ToMermaid(options));

        Assert.False(exception is NullReferenceException, "A null label surfaced as a NullReferenceException.");
    }

    [Fact]
    public void ToMermaid_EmptyVertexLabel_EmitsASpaceWhichMermaidDrawsAsAnEmptyNode()
    {
        var graph = SingleEdge(source: string.Empty);

        var mermaid = graph.ToMermaid();

        Assert.Contains("v0[\" \"]\n", mermaid);
    }

    [Fact]
    public void ToMermaid_EmptyOrNullEdgeLabel_EmitsAPlainArrow()
    {
        var graph = SingleEdge();
        graph.AddEdge(new Edge<string>("b", "c"));
        var options = new MermaidExportOptions<string, Edge<string>>
        {
            EdgeLabel = edge => edge.Source == "a" ? string.Empty : null!,
        };

        var mermaid = graph.ToMermaid(options);

        Assert.Contains("    v0 --> v1\n", mermaid);
        Assert.Contains("    v1 --> v2\n", mermaid);
    }

    [Fact]
    public void ToMermaid_BackticksAnywhereInALabel_AreEscaped()
    {
        var graph = SingleEdge(source: "`a` and `b`");

        var mermaid = graph.ToMermaid();

        Assert.Contains("v0[\"#96;a#96; and #96;b#96;\"]", mermaid);
    }

    [Theory]
    [InlineData("style:#fff", "style#58;#35;fff")]
    [InlineData("classDef x:#fff", "classDef x#58;#35;fff")]
    [InlineData("lifestyle: \"x\"", "lifestyle#58; #quot;x#quot;")]
    public void ToMermaid_LabelThatCouldPassForAStyleStatement_EscapesItsColons(string label, string expected)
    {
        var graph = SingleEdge(source: label);

        var mermaid = graph.ToMermaid();

        Assert.Contains($"v0[\"{expected}\"]", mermaid);
        Assert.DoesNotMatch(MermaidStyleStatement(), mermaid);
    }

    [Fact]
    public void ToMermaid_ColonInAnOrdinaryLabel_IsLeftAsItIs()
    {
        var graph = SingleEdge(source: "http://example.test/a?b=1");

        var mermaid = graph.ToMermaid();

        Assert.Contains("v0[\"http://example.test/a?b=1\"]", mermaid);
    }

    [Theory]
    [InlineData("a\rb", "a<br/>b")]
    [InlineData("a\r\nb", "a<br/>b")]
    [InlineData("a\nb", "a<br/>b")]
    [InlineData("a\r\rb", "a<br/><br/>b")]
    [InlineData("a\r", "a<br/>")]
    public void ToMermaid_AnyLineBreak_BecomesOneBreakElement(string label, string expected)
    {
        var graph = SingleEdge(source: label);

        var mermaid = graph.ToMermaid();

        Assert.Contains($"v0[\"{expected}\"]", mermaid);
    }

    [Fact]
    public void ToMermaid_VertexLabelSelectorReturnsNull_EmitsAnEmptyNode()
    {
        var graph = SingleEdge();

        var mermaid = graph.ToMermaid(new MermaidExportOptions<string, Edge<string>> { VertexLabel = _ => null! });

        Assert.Contains("v0[\" \"]\n", mermaid);
    }

    [Theory]
    [InlineData("List<int>", "List#lt;int#gt;")]
    [InlineData("R&D", "R#amp;D")]
    [InlineData("a &lt; b", "a #amp;lt; b")]
    [InlineData("<b>bold</b>", "#lt;b#gt;bold#lt;/b#gt;")]
    public void ToMermaid_MarkupCharactersInAVertexLabel_AreWrittenAsEntities(string label, string expected)
    {
        var graph = SingleEdge(source: label);

        var mermaid = graph.ToMermaid();

        Assert.Contains($"v0[\"{expected}\"]", mermaid);
    }

    [Fact]
    public void ToMermaid_MarkupCharactersInAnEdgeLabel_AreWrittenAsEntities()
    {
        var graph = SingleEdge();

        var mermaid = graph.ToMermaid(new MermaidExportOptions<string, Edge<string>> { EdgeLabel = _ => "a < b & c" });

        Assert.Contains("|\"a #lt; b #amp; c\"|", mermaid);
    }

    [Fact]
    public void ToMermaid_LineBreakNextToMarkupCharacters_IsStillABreakElement()
    {
        var graph = SingleEdge(source: "a<b\nc");

        var mermaid = graph.ToMermaid();

        Assert.Contains("v0[\"a#lt;b<br/>c\"]", mermaid);
    }

    [Theory]
    [InlineData("%%{init}%%", "#37;%{init}#37;%")]
    [InlineData("%%{x", "#37;%{x")]
    [InlineData("%%%", "#37;#37;%")]
    public void ToMermaid_RepeatedPercentSigns_NeverReachTheOutputSideBySide(string label, string expected)
    {
        var graph = SingleEdge(source: label);

        var mermaid = graph.ToMermaid();

        Assert.Contains($"v0[\"{expected}\"]", mermaid);
        Assert.DoesNotContain("%%", mermaid);
    }

    [Fact]
    public void ToMermaid_SinglePercentSign_IsLeftAsItIs()
    {
        var graph = SingleEdge(source: "100% of 50%");

        var mermaid = graph.ToMermaid();

        Assert.Contains("v0[\"100% of 50%\"]", mermaid);
    }
}
