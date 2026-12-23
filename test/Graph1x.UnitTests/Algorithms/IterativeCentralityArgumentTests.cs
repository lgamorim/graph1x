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

    // A zero tolerance asks for an exact fixed point. On a three-vertex cycle
    // every one of these iterations reaches one well inside 60 rounds, so a
    // run capped at 600 must do no more work than a run capped at 60. The
    // work is counted through the vertex comparer, which every dictionary
    // lookup in an iteration calls.
    private static int LookupsFor(Action<DirectedGraph<int, Edge<int>>> run)
    {
        var probe = new OperationProbe();
        var graph = new DirectedGraph<int, Edge<int>>(new ProbingComparer(probe));
        graph.AddEdge(new Edge<int>(0, 1));
        graph.AddEdge(new Edge<int>(1, 2));
        graph.AddEdge(new Edge<int>(2, 0));
        var built = probe.Count;

        run(graph);

        return probe.Count - built;
    }

    [Fact]
    public void PageRank_ZeroToleranceOnceTheRanksStopChanging_StopsBeforeTheIterationCap()
    {
        var token = TestContext.Current.CancellationToken;

        var shortCap = LookupsFor(graph => graph.PageRank(0.85, 60, 0.0, token));
        var longCap = LookupsFor(graph => graph.PageRank(0.85, 600, 0.0, token));

        Assert.Equal(shortCap, longCap);
    }

    [Fact]
    public void EigenvectorCentrality_ZeroToleranceOnceTheScoresStopChanging_StopsBeforeTheIterationCap()
    {
        var token = TestContext.Current.CancellationToken;

        var shortCap = LookupsFor(graph => graph.EigenvectorCentrality(60, 0.0, token));
        var longCap = LookupsFor(graph => graph.EigenvectorCentrality(600, 0.0, token));

        Assert.Equal(shortCap, longCap);
    }

    [Fact]
    public void KatzCentrality_ZeroToleranceOnceTheScoresStopChanging_StopsBeforeTheIterationCap()
    {
        var token = TestContext.Current.CancellationToken;

        var shortCap = LookupsFor(graph => graph.KatzCentrality(0.1, 1.0, 60, 0.0, token));
        var longCap = LookupsFor(graph => graph.KatzCentrality(0.1, 1.0, 600, 0.0, token));

        Assert.Equal(shortCap, longCap);
    }
}
