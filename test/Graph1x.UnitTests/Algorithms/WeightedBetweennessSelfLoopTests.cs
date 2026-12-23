using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class WeightedBetweennessSelfLoopTests
{
    private static DirectedGraph<string, WeightedEdge<string, double>> Chain(bool withZeroWeightSelfLoop)
    {
        var graph = new DirectedGraph<string, WeightedEdge<string, double>>();
        graph.AddEdge(new WeightedEdge<string, double>("a", "b", 1.0));
        graph.AddEdge(new WeightedEdge<string, double>("b", "c", 1.0));
        if (withZeroWeightSelfLoop)
        {
            graph.AddEdge(new WeightedEdge<string, double>("b", "b", 0.0));
        }

        return graph;
    }

    [Fact]
    public void BetweennessCentrality_ZeroWeightSelfLoop_MatchesTheGraphWithoutTheLoop()
    {
        var expected = Chain(withZeroWeightSelfLoop: false).BetweennessCentrality(e => e.Weight);

        var actual = Chain(withZeroWeightSelfLoop: true).BetweennessCentrality(e => e.Weight);

        Assert.Equal(expected.OrderBy(pair => pair.Key), actual.OrderBy(pair => pair.Key));
    }

    [Fact]
    public void BetweennessCentrality_ZeroWeightSelfLoopOnUndirectedGraph_MatchesTheGraphWithoutTheLoop()
    {
        var plain = new UndirectedGraph<string, WeightedEdge<string, double>>();
        plain.AddEdge(new WeightedEdge<string, double>("a", "b", 1.0));
        plain.AddEdge(new WeightedEdge<string, double>("b", "c", 1.0));
        var looped = new UndirectedGraph<string, WeightedEdge<string, double>>();
        looped.AddEdge(new WeightedEdge<string, double>("a", "b", 1.0));
        looped.AddEdge(new WeightedEdge<string, double>("b", "c", 1.0));
        looped.AddEdge(new WeightedEdge<string, double>("b", "b", 0.0));

        var expected = plain.BetweennessCentrality(e => e.Weight);
        var actual = looped.BetweennessCentrality(e => e.Weight);

        Assert.Equal(expected.OrderBy(pair => pair.Key), actual.OrderBy(pair => pair.Key));
    }

    [Fact]
    public void BetweennessCentrality_ZeroWeightSelfLoopWithParallelOptions_MatchesTheSequentialResult()
    {
        var expected = Chain(withZeroWeightSelfLoop: false).BetweennessCentrality(e => e.Weight);

        var actual = Chain(withZeroWeightSelfLoop: true)
            .BetweennessCentrality(e => e.Weight, new ParallelOptions { MaxDegreeOfParallelism = 2 });

        Assert.Equal(expected.OrderBy(pair => pair.Key), actual.OrderBy(pair => pair.Key));
    }

    [Fact]
    public void BetweennessCentrality_NegativeWeightSelfLoop_ThrowsNegativeWeightException()
    {
        var graph = Chain(withZeroWeightSelfLoop: false);
        graph.AddEdge(new WeightedEdge<string, double>("b", "b", -1.0));

        Assert.Throws<NegativeWeightException>(() => graph.BetweennessCentrality(e => e.Weight));
    }

    [Fact]
    public void BetweennessCentrality_ZeroWeightEdgeBetweenDistinctVertices_StillThrowsNegativeWeightException()
    {
        var graph = Chain(withZeroWeightSelfLoop: true);
        graph.AddEdge(new WeightedEdge<string, double>("c", "d", 0.0));

        Assert.Throws<NegativeWeightException>(() => graph.BetweennessCentrality(e => e.Weight));
    }
}
