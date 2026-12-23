using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class IterativeCentralityArgumentTests
{
    private static DirectedGraph<string, Edge<string>> Cycle()
    {
        var graph = new DirectedGraph<string, Edge<string>>();
        graph.AddEdge(new Edge<string>("a", "b"));
        graph.AddEdge(new Edge<string>("b", "c"));
        graph.AddEdge(new Edge<string>("c", "a"));
        return graph;
    }

    [Theory]
    [InlineData(-1e-9)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.NaN)]
    public void PageRank_ToleranceThatCanNeverBeMet_ThrowsArgumentOutOfRangeException(double tolerance)
    {
        var graph = Cycle();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => graph.PageRank(tolerance: tolerance, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("tolerance", exception.ParamName);
    }

    [Theory]
    [InlineData(-1e-9)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.NaN)]
    public void EigenvectorCentrality_ToleranceThatCanNeverBeMet_ThrowsArgumentOutOfRangeException(double tolerance)
    {
        var graph = Cycle();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => graph.EigenvectorCentrality(tolerance: tolerance, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("tolerance", exception.ParamName);
    }

    [Theory]
    [InlineData(-1e-9)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.NaN)]
    public void KatzCentrality_ToleranceThatCanNeverBeMet_ThrowsArgumentOutOfRangeException(double tolerance)
    {
        var graph = Cycle();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => graph.KatzCentrality(tolerance: tolerance, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("tolerance", exception.ParamName);
    }

    [Fact]
    public void PageRank_ZeroTolerance_RunsToTheIterationCapAndReturnsScores()
    {
        var graph = Cycle();

        var ranks = graph.PageRank(maxIterations: 5, tolerance: 0.0, cancellationToken: TestContext.Current.CancellationToken);

        Assert.All(ranks.Values, rank => Assert.Equal(1.0 / 3.0, rank, 9));
    }
}
