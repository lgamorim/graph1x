using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Builders;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

public class CancellationTests
{
    private static DirectedGraph<int, WeightedEdge<int, int>> Network()
    {
        var random = new Random(20260705);
        var graph = new DirectedGraph<int, WeightedEdge<int, int>>();
        for (var v = 0; v < 20; v++)
        {
            graph.AddVertex(v);
        }

        for (var i = 0; i < 80; i++)
        {
            var a = random.Next(20);
            var b = random.Next(20);
            if (a != b)
            {
                graph.AddEdge(new WeightedEdge<int, int>(a, b, random.Next(1, 10)));
            }
        }

        return graph;
    }

    public static TheoryData<string> CancellableOperations => new(
        "FloydWarshall", "DijkstraPathsFrom", "BellmanFordPathsFrom", "ShortestPathsFromFacade",
        "Betweenness", "BetweennessWeighted", "Closeness", "ClosenessWeighted", "PageRank",
        "EdmondsKarp", "Dinic", "MaximumFlowFacade", "MinCostFlow", "MinCostFlowFacade",
        "Johnson", "JohnsonParallel", "TransitiveClosure", "TransitiveReduction",
        "Condense", "Diameter", "AveragePathLength");

    private static object? Run(string operation, IDirectedGraph<int, WeightedEdge<int, int>> graph, CancellationToken token)
    {
        // A strongly connected ring keeps metrics happy where required.
        var ring = new DirectedGraph<int, WeightedEdge<int, int>>();
        for (var i = 0; i < 10; i++)
        {
            ring.AddEdge(new WeightedEdge<int, int>(i, (i + 1) % 10, 1));
        }

        var dag = new DirectedGraph<int, WeightedEdge<int, int>>();
        dag.AddEdge(new WeightedEdge<int, int>(0, 1, 1));
        dag.AddEdge(new WeightedEdge<int, int>(1, 2, 1));
        dag.AddEdge(new WeightedEdge<int, int>(0, 2, 1));

        switch (operation)
        {
            case "FloydWarshall":
                return new FloydWarshallAllShortestPaths<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .Compute(graph, token);
            case "DijkstraPathsFrom":
                return new DijkstraShortestPath<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .FindPathsFrom(graph, 0, token);
            case "BellmanFordPathsFrom":
                return new BellmanFordShortestPath<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .FindPathsFrom(graph, 0, token);
            case "ShortestPathsFromFacade":
                return graph.ShortestPathsFrom(0, e => e.Weight, token);
            case "Betweenness":
                return graph.BetweennessCentrality(token);
            case "BetweennessWeighted":
                return graph.BetweennessCentrality(e => e.Weight, token);
            case "Closeness":
                return graph.ClosenessCentrality(token);
            case "ClosenessWeighted":
                return graph.ClosenessCentrality(e => e.Weight, token);
            case "PageRank":
                return graph.PageRank(0.85, 100, 1e-9, token);
            case "EdmondsKarp":
                return new EdmondsKarpMaximumFlow<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .FindMaximumFlow(graph, 0, 19, token);
            case "Dinic":
                return new DinicMaximumFlow<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .FindMaximumFlow(graph, 0, 19, token);
            case "MaximumFlowFacade":
                return graph.MaximumFlow(0, 19, e => e.Weight, token);
            case "MinCostFlow":
                return new MinCostMaximumFlow<int, WeightedEdge<int, int>, int>(e => e.Weight, e => e.Weight)
                    .FindMinimumCostMaximumFlow(graph, 0, 19, token);
            case "MinCostFlowFacade":
                return graph.MinimumCostMaximumFlow(0, 19, e => e.Weight, e => e.Weight, token);
            case "Johnson":
                return new JohnsonAllShortestPaths<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .Compute(graph, token);
            case "JohnsonParallel":
                return new JohnsonAllShortestPaths<int, WeightedEdge<int, int>, int>(e => e.Weight)
                    .Compute(graph, new ParallelOptions { CancellationToken = token });
            case "TransitiveClosure":
                return graph.TransitiveClosure((s, t) => new WeightedEdge<int, int>(s, t, 0), token);
            case "TransitiveReduction":
                return dag.TransitiveReduction(token);
            case "Condense":
                return graph.Condense(token);
            case "Diameter":
                return ring.Diameter(e => e.Weight, token);
            case "AveragePathLength":
                return ring.AveragePathLength(e => e.Weight, token);
            default:
                Assert.Fail($"Unknown operation '{operation}'.");
                return null;
        }
    }

    [Theory]
    [MemberData(nameof(CancellableOperations))]
    public void PreCancelledToken_ThrowsImmediately(string operation)
    {
        var graph = Network();
        using var source = new CancellationTokenSource();
        source.Cancel();

        Assert.Throws<OperationCanceledException>(() => Run(operation, graph, source.Token));
    }

    [Theory]
    [MemberData(nameof(CancellableOperations))]
    public void NoneToken_RunsToCompletionAndReturnsAResult(string operation)
    {
        var graph = Network();

        var result = Run(operation, graph, CancellationToken.None);

        Assert.NotNull(result);
    }

    [Fact]
    public void MidComputation_CancellationFromWeightSelector_IsObserved()
    {
        var graph = Network();
        using var source = new CancellationTokenSource();
        var calls = 0;
        var algorithm = new DijkstraShortestPath<int, WeightedEdge<int, int>, int>(edge =>
        {
            if (++calls == 25)
            {
                source.Cancel();
            }

            return edge.Weight;
        });

        Assert.Throws<OperationCanceledException>(() => algorithm.FindPathsFrom(graph, 0, source.Token));
        Assert.True(calls >= 25);
    }

    [Fact]
    public void MidComputation_BetweennessObservesCancellationBetweenSources()
    {
        var graph = Network();
        using var source = new CancellationTokenSource();
        var calls = 0;

        Assert.Throws<OperationCanceledException>(() => graph.BetweennessCentrality(
            edge =>
            {
                if (++calls == 100)
                {
                    source.Cancel();
                }

                return edge.Weight;
            },
            source.Token));
    }

    [Fact]
    public void MidComputation_FlowObservesCancellationFromCapacitySelector()
    {
        var graph = Network();
        using var source = new CancellationTokenSource();
        var calls = 0;
        var algorithm = new EdmondsKarpMaximumFlow<int, WeightedEdge<int, int>, int>(edge =>
        {
            if (++calls == 40)
            {
                source.Cancel();
            }

            return edge.Weight;
        });

        Assert.Throws<OperationCanceledException>(() => algorithm.FindMaximumFlow(graph, 0, 19, source.Token));
    }

    [Fact]
    public void MidComputation_JohnsonObservesCancellationBetweenSources()
    {
        // The weight selector runs while the workspace is built, before the
        // per-source loop, so cancelling from it exercises the per-source
        // check rather than the entry check.
        var graph = Network();
        using var source = new CancellationTokenSource();
        var calls = 0;
        var algorithm = new JohnsonAllShortestPaths<int, WeightedEdge<int, int>, int>(edge =>
        {
            if (++calls == 30)
            {
                source.Cancel();
            }

            return edge.Weight;
        });

        Assert.Throws<OperationCanceledException>(() => algorithm.Compute(graph, source.Token));
        Assert.True(calls >= 30);
    }

    [Fact]
    public void MidComputation_MinCostFlowObservesCancellationFromCapacitySelector()
    {
        // The capacity selector runs while the residual network is built, so
        // cancelling from it is caught by the check that follows the set-up,
        // before the first augmentation. The check inside the augmentation
        // loop is covered by LoopCancellationTests.
        var graph = Network();
        using var source = new CancellationTokenSource();
        var calls = 0;
        var algorithm = new MinCostMaximumFlow<int, WeightedEdge<int, int>, int>(
            edge =>
            {
                if (++calls == 40)
                {
                    source.Cancel();
                }

                return edge.Weight;
            },
            edge => edge.Weight);

        Assert.Throws<OperationCanceledException>(() => algorithm.FindMinimumCostMaximumFlow(graph, 0, 19, source.Token));
        Assert.True(calls >= 40);
    }

    [Fact]
    public void TokenOverloads_MatchTokenlessResults()
    {
        var graph = Network();

        Assert.Equal(
            graph.PageRank(),
            graph.PageRank(0.85, 100, 1e-9, CancellationToken.None));
        Assert.Equal(
            graph.BetweennessCentrality(),
            graph.BetweennessCentrality(CancellationToken.None));
        Assert.Equal(
            graph.MaximumFlow(0, 19, e => e.Weight).FlowValue,
            graph.MaximumFlow(0, 19, e => e.Weight, CancellationToken.None).FlowValue);
    }

    [Fact]
    public void TokenOverloads_ReturnTheKnownAnswers()
    {
        // The tokenless methods call the token overloads, so comparing the two
        // (above) cannot tell a wrong answer from a right one. These are small
        // enough to know by hand.
        var ring = new DirectedGraph<string, WeightedEdge<string, int>>();
        ring.AddEdge(new WeightedEdge<string, int>("a", "b", 1));
        ring.AddEdge(new WeightedEdge<string, int>("b", "c", 1));
        ring.AddEdge(new WeightedEdge<string, int>("c", "a", 1));
        var chain = new DirectedGraph<string, WeightedEdge<string, int>>();
        chain.AddEdge(new WeightedEdge<string, int>("s", "m", 5));
        chain.AddEdge(new WeightedEdge<string, int>("m", "t", 3));
        chain.AddEdge(new WeightedEdge<string, int>("s", "t", 2));

        var ranks = ring.PageRank(0.85, 100, 1e-9, CancellationToken.None);
        var weighted = chain.BetweennessCentrality(e => e.Weight, CancellationToken.None);
        var hops = chain.BetweennessCentrality(CancellationToken.None);
        chain.RemoveEdge(new WeightedEdge<string, int>("s", "t", 2));
        var withoutShortcut = chain.BetweennessCentrality(e => e.Weight, CancellationToken.None);
        chain.AddEdge(new WeightedEdge<string, int>("s", "t", 2));
        var flow = chain.MaximumFlow("s", "t", e => e.Weight, CancellationToken.None);

        Assert.All(ranks.Values, rank => Assert.Equal(1.0 / 3.0, rank, 9));
        Assert.Equal(0.0, weighted["m"], 9);        // s→t direct (2) beats s→m→t (8)
        Assert.Equal(0.0, hops["m"], 9);            // one hop beats two
        Assert.Equal(1.0, withoutShortcut["m"], 9); // the only s→t path runs through m
        Assert.Equal(5, flow.FlowValue);            // 3 through m, 2 direct
    }

    [Fact]
    public void InterfaceDefaultImplementation_ForwardsWhenNotOverridden()
    {
        // A minimal third-party implementation that only provides the
        // tokenless member still works through the token overload (the
        // default interface implementation forwards and documents that the
        // token is ignored unless overridden).
        IMaximumFlowAlgorithm<int, WeightedEdge<int, int>, int> custom = new TokenlessFlow();
        var graph = Network();

        var result = custom.FindMaximumFlow(graph, 0, 19, CancellationToken.None);

        Assert.Equal(123, result.FlowValue);
    }

    private sealed class TokenlessFlow : IMaximumFlowAlgorithm<int, WeightedEdge<int, int>, int>
    {
        public MaximumFlowResult<int, WeightedEdge<int, int>, int> FindMaximumFlow(
            IDirectedGraph<int, WeightedEdge<int, int>> graph,
            int source,
            int sink)
            => new EdmondsKarpMaximumFlow<int, WeightedEdge<int, int>, int>(_ => 123)
                .FindMaximumFlow(
                    new DirectedGraph<int, WeightedEdge<int, int>>().Also(g => g.AddEdge(new WeightedEdge<int, int>(source, sink, 123))),
                    source,
                    sink);
    }
}

/// <summary>Tiny fluent helper for building inline fixtures.</summary>
internal static class FixtureExtensions
{
    public static T Also<T>(this T value, Action<T> configure)
    {
        configure(value);
        return value;
    }
}
