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
}
