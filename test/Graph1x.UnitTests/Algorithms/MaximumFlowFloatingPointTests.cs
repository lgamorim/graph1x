using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class MaximumFlowFloatingPointTests
{
    private static DirectedGraph<string, WeightedEdge<string, double>> Directed(
        params (string Source, string Target, double Capacity)[] edges)
    {
        var graph = new DirectedGraph<string, WeightedEdge<string, double>>();
        foreach (var (source, target, capacity) in edges)
        {
            graph.AddEdge(new WeightedEdge<string, double>(source, target, capacity));
        }

        return graph;
    }

    public static TheoryData<string> AlgorithmNames => ["EdmondsKarp", "Dinic"];

    private static IMaximumFlowAlgorithm<string, WeightedEdge<string, double>, double> Algorithm(string name)
        => name == "Dinic"
            ? new DinicMaximumFlow<string, WeightedEdge<string, double>, double>(e => e.Weight)
            : new EdmondsKarpMaximumFlow<string, WeightedEdge<string, double>, double>(e => e.Weight);

    /// <summary>
    /// Runs the algorithm under a watchdog token, because the defect these tests guard
    /// against is a call that never returns. A call that ends on its own never waits
    /// for the watchdog; one that does not surfaces as an OperationCanceledException.
    /// </summary>
    private static (MaximumFlowResult<string, WeightedEdge<string, double>, double>? Result, Exception? Exception) Run(
        string algorithm,
        DirectedGraph<string, WeightedEdge<string, double>> graph)
    {
        using var watchdog = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        MaximumFlowResult<string, WeightedEdge<string, double>, double>? result = null;
        var exception = Record.Exception(() => result = Algorithm(algorithm).FindMaximumFlow(graph, "s", "t", watchdog.Token));
        return (result, exception);
    }

    [Fact]
    public void FindMaximumFlow_DinicPushRoundsWithoutSaturatingAnArc_ReturnsTheFlow()
    {
        // The second augmentation (s -> a -> v -> t) pushes 1.0 onto an arc that
        // already carries 1.1e-16; the sum rounds to 1.0, leaving a 2.2e-16 residual
        // on s -> a, so no arc of the path ends up saturated.
        var graph = Directed(
            ("s", "a", 1.0000000000000002),
            ("a", "u", 1.1102230246251565E-16),
            ("a", "v", 5.0),
            ("u", "t", 5.0),
            ("v", "t", 5.0));

        var result = new DinicMaximumFlow<string, WeightedEdge<string, double>, double>(e => e.Weight)
            .FindMaximumFlow(graph, "s", "t");

        Assert.Equal(1.0, result.FlowValue, precision: 12);
    }

    [Theory]
    [MemberData(nameof(AlgorithmNames))]
    public void FindMaximumFlow_NaNCapacity_ThrowsNegativeWeightException(string algorithm)
    {
        var graph = Directed(("s", "a", 1.0), ("a", "t", double.NaN));

        var (_, exception) = Run(algorithm, graph);

        Assert.IsType<NegativeWeightException>(exception);
    }

    [Theory]
    [MemberData(nameof(AlgorithmNames))]
    public void FindMaximumFlow_NaNCapacityOffEverySourceToSinkPath_ThrowsNegativeWeightException(string algorithm)
    {
        var graph = Directed(("s", "t", 1.0), ("t", "x", double.NaN));

        var (_, exception) = Run(algorithm, graph);

        Assert.IsType<NegativeWeightException>(exception);
    }

    [Theory]
    [MemberData(nameof(AlgorithmNames))]
    public void FindMaximumFlow_AllInfinitePath_ThrowsInvalidOperationException(string algorithm)
    {
        var graph = Directed(("s", "t", double.PositiveInfinity));

        var (_, exception) = Run(algorithm, graph);

        Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [MemberData(nameof(AlgorithmNames))]
    public void FindMaximumFlow_AllInfinitePathBesideAFiniteOne_ThrowsInvalidOperationException(string algorithm)
    {
        var graph = Directed(
            ("s", "a", 2.0),
            ("a", "t", 2.0),
            ("s", "b", double.PositiveInfinity),
            ("b", "t", double.PositiveInfinity));

        var (_, exception) = Run(algorithm, graph);

        Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [MemberData(nameof(AlgorithmNames))]
    public void FindMaximumFlow_InfiniteEdgeBehindFiniteBottleneck_ReturnsTheBottleneck(string algorithm)
    {
        var graph = Directed(("s", "a", double.PositiveInfinity), ("a", "t", 3.0));

        var (result, exception) = Run(algorithm, graph);

        Assert.Null(exception);
        Assert.Equal(3.0, result!.FlowValue);
    }

    [Fact]
    public void FindMinimumCostMaximumFlow_AllInfinitePath_ThrowsInvalidOperationException()
    {
        var graph = Directed(("s", "t", double.PositiveInfinity));
        using var watchdog = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var algorithm = new MinCostMaximumFlow<string, WeightedEdge<string, double>, double>(e => e.Weight, _ => 1.0);

        var exception = Record.Exception(() => algorithm.FindMinimumCostMaximumFlow(graph, "s", "t", watchdog.Token));

        Assert.IsType<InvalidOperationException>(exception);
    }
}
