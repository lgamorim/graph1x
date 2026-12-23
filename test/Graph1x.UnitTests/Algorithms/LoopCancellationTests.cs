using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Edges;

namespace Graph1x.UnitTests.Algorithms;

/// <summary>
/// Cancels each long-running algorithm from inside its main loop. The loops
/// call no user code (the weight and capacity selectors run before them), so a
/// token cancelled from a selector is caught by the check that follows the
/// set-up and says nothing about the check inside the loop. These tests
/// cancel from the weight arithmetic itself, half-way through the work.
/// </summary>
public class LoopCancellationTests
{
    private static DirectedGraph<int, WeightedEdge<int, int>> Network(IEqualityComparer<int>? comparer = null)
    {
        var random = new Random(20260705);
        var graph = comparer is null
            ? new DirectedGraph<int, WeightedEdge<int, int>>()
            : new DirectedGraph<int, WeightedEdge<int, int>>(comparer);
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

    /// <summary>
    /// Thirty disjoint two-edge routes from 0 to 1. Edmonds-Karp needs one
    /// augmentation per route, each after a search of the whole network, so
    /// nearly all of its work is inside the augmentation loop. On the random
    /// network it needs so few augmentations that half-way through the run is
    /// still the set-up.
    /// </summary>
    private static DirectedGraph<int, WeightedEdge<int, int>> Fan()
    {
        var graph = new DirectedGraph<int, WeightedEdge<int, int>>();
        for (var route = 2; route < 32; route++)
        {
            graph.AddEdge(new WeightedEdge<int, int>(0, route, 1));
            graph.AddEdge(new WeightedEdge<int, int>(route, 1, 1));
        }

        return graph;
    }

    public static TheoryData<string> WeightedLoops
        => new("FloydWarshall", "BellmanFord", "EdmondsKarp", "Dinic", "MinCostFlow");

    private static void Run(string algorithm, OperationProbe probe, CancellationToken token)
    {
        var graph = Network();
        ProbedWeight Weight(WeightedEdge<int, int> edge) => new(edge.Weight, probe);

        switch (algorithm)
        {
            case "FloydWarshall":
                new FloydWarshallAllShortestPaths<int, WeightedEdge<int, int>, ProbedWeight>(Weight).Compute(graph, token);
                break;
            case "BellmanFord":
                new BellmanFordShortestPath<int, WeightedEdge<int, int>, ProbedWeight>(Weight).FindPathsFrom(graph, 0, token);
                break;
            case "EdmondsKarp":
                new EdmondsKarpMaximumFlow<int, WeightedEdge<int, int>, ProbedWeight>(Weight).FindMaximumFlow(Fan(), 0, 1, token);
                break;
            case "Dinic":
                new DinicMaximumFlow<int, WeightedEdge<int, int>, ProbedWeight>(Weight).FindMaximumFlow(graph, 0, 19, token);
                break;
            case "MinCostFlow":
                new MinCostMaximumFlow<int, WeightedEdge<int, int>, ProbedWeight>(Weight, Weight)
                    .FindMinimumCostMaximumFlow(graph, 0, 19, token);
                break;
            default:
                Assert.Fail($"Unknown algorithm '{algorithm}'.");
                break;
        }
    }

    [Theory]
    [MemberData(nameof(WeightedLoops))]
    public void Compute_TokenCancelledHalfWayThroughTheLoop_StopsAndThrows(string algorithm)
    {
        var fullRun = new OperationProbe();
        Run(algorithm, fullRun, CancellationToken.None);

        using var source = new CancellationTokenSource();
        var cancelAt = fullRun.Count / 2;
        var probe = new OperationProbe(cancelAt, source);

        Assert.Throws<OperationCanceledException>(() => Run(algorithm, probe, source.Token));
        Assert.InRange(probe.Count, cancelAt, fullRun.Count - 1);
    }

    [Fact]
    public void PageRank_TokenCancelledHalfWayThroughTheIterations_StopsAndThrows()
    {
        // PageRank works on doubles, so its hook is the vertex comparer: every
        // dictionary lookup in an iteration asks it for a hash code.
        var fullRun = new OperationProbe();
        var graph = Network(new ProbingComparer(fullRun));
        var built = fullRun.Count;
        graph.PageRank(0.85, 100, 0.0, CancellationToken.None);

        using var source = new CancellationTokenSource();
        var cancelAt = built + ((fullRun.Count - built) / 2);
        var probe = new OperationProbe(cancelAt, source);
        var cancelled = Network(new ProbingComparer(probe));

        Assert.Throws<OperationCanceledException>(() => cancelled.PageRank(0.85, 100, 0.0, source.Token));
        Assert.InRange(probe.Count, cancelAt, fullRun.Count - 1);
    }
}
