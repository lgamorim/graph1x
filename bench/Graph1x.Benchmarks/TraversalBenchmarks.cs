using BenchmarkDotNet.Attributes;
using Graph1x;
using Graph1x.Algorithms;
using Graph1x.Builders;
using Graph1x.Edges;

namespace Graph1x.Benchmarks;

/// <summary>Full BFS/DFS sweeps over deep and random structures.</summary>
[MemoryDiagnoser]
public class TraversalBenchmarks
{
    private UndirectedGraph<int, Edge<int>> _path = new();
    private UndirectedGraph<int, Edge<int>> _random = new();

    [Params(1_000, 10_000, 100_000)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _path = GraphGenerator.Path(Size);
        // Preferential attachment, not Erdős–Rényi: that generator tries every
        // vertex pair, which is too slow to set up at the largest size. Four
        // edges per vertex keeps the average degree near 8 at every size.
        _random = GraphGenerator.BarabasiAlbert(Size, 4, seed: 42);
    }

    [Benchmark]
    public int BfsPath() => _path.BreadthFirstSearch(0).Count();

    [Benchmark]
    public int DfsPath() => _path.DepthFirstSearch(0).Count();

    // Traversals that stop early: the cost should follow what is visited,
    // not the size of the graph.
    [Benchmark]
    public int BfsPathFirstFive() => _path.BreadthFirstSearch(0).Take(5).Count();

    [Benchmark]
    public int DfsPathFirstFive() => _path.DepthFirstSearch(0).Take(5).Count();

    [Benchmark]
    public int ConnectedComponentsRandom() => _random.ConnectedComponents().Count;
}
