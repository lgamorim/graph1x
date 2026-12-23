using System.Numerics;
using Graph1x.Edges;
using Graph1x.Internal;

namespace Graph1x.Algorithms;

/// <summary>
/// Dijkstra's shortest-path algorithm over a <see cref="PriorityQueue{TElement, TPriority}"/>.
/// Requires non-negative edge weights. A negative weight is rejected with
/// <see cref="NegativeWeightException"/> when the search examines its edge;
/// the graph is not scanned beforehand. A point-to-point query stops as soon
/// as the target is settled, so a negative edge it never reaches goes
/// unnoticed, and the path returned is then not guaranteed to be the shortest.
/// A single-source query examines every edge reachable from the source.
/// </summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TEdge">The edge type.</typeparam>
/// <typeparam name="TWeight">The numeric weight type.</typeparam>
public sealed class DijkstraShortestPath<TVertex, TEdge, TWeight> : IShortestPathAlgorithm<TVertex, TEdge, TWeight>
    where TVertex : notnull
    where TEdge : IEdge<TVertex>
    where TWeight : INumber<TWeight>
{
    private readonly Func<TEdge, TWeight> _weightSelector;

    /// <summary>Initializes the algorithm with the function that reads an edge's weight.</summary>
    /// <param name="weightSelector">Maps an edge to its weight.</param>
    /// <exception cref="ArgumentNullException"><paramref name="weightSelector"/> is <see langword="null"/>.</exception>
    public DijkstraShortestPath(Func<TEdge, TWeight> weightSelector)
    {
        ArgumentNullException.ThrowIfNull(weightSelector);
        _weightSelector = weightSelector;
    }

    /// <inheritdoc/>
    /// <exception cref="NegativeWeightException">A negative edge weight was encountered.</exception>
    public ShortestPathResult<TVertex, TWeight> FindPath(
        IReadOnlyGraph<TVertex, TEdge> graph,
        TVertex source,
        TVertex target)
    {
        ArgumentNullException.ThrowIfNull(graph);
        GraphTraversalCore.ValidateEndpoint(graph, source, nameof(source));
        GraphTraversalCore.ValidateEndpoint(graph, target, nameof(target));

        var (distance, predecessor) = Relax(graph, source, hasTarget: true, target);

        // Early exit only happens once the target is settled, and an exhausted
        // frontier settles every distance entry, so presence means reachable.
        return distance.TryGetValue(target, out var total)
            ? new ShortestPathResult<TVertex, TWeight>(
                source,
                target,
                total,
                GraphTraversalCore.BuildPath(source, target, predecessor, graph.VertexComparer))
            : new ShortestPathResult<TVertex, TWeight>(source, target);
    }

    /// <summary>
    /// Computes shortest paths from <paramref name="source"/> to every
    /// reachable vertex in one run, for querying many targets without
    /// re-running the algorithm.
    /// </summary>
    /// <param name="graph">The graph to search.</param>
    /// <param name="source">The start vertex.</param>
    /// <returns>A queryable single-source result.</returns>
    /// <exception cref="ArgumentException"><paramref name="source"/> is not in the graph.</exception>
    /// <exception cref="NegativeWeightException">A negative edge weight was encountered.</exception>
    public SingleSourceShortestPaths<TVertex, TWeight> FindPathsFrom(
        IReadOnlyGraph<TVertex, TEdge> graph,
        TVertex source)
        => FindPathsFrom(graph, source, CancellationToken.None);

    /// <summary>
    /// Computes shortest paths from <paramref name="source"/> to every
    /// reachable vertex, observing <paramref name="cancellationToken"/>
    /// between vertex settlements.
    /// </summary>
    /// <param name="graph">The graph to search.</param>
    /// <param name="source">The start vertex.</param>
    /// <param name="cancellationToken">Cancels the computation cooperatively.</param>
    /// <returns>A queryable single-source result.</returns>
    /// <exception cref="ArgumentException"><paramref name="source"/> is not in the graph.</exception>
    /// <exception cref="NegativeWeightException">A negative edge weight was encountered.</exception>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    public SingleSourceShortestPaths<TVertex, TWeight> FindPathsFrom(
        IReadOnlyGraph<TVertex, TEdge> graph,
        TVertex source,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(graph);
        cancellationToken.ThrowIfCancellationRequested();
        GraphTraversalCore.ValidateEndpoint(graph, source, nameof(source));

        var (distance, predecessor) = Relax(graph, source, hasTarget: false, target: default, cancellationToken);
        return new SingleSourceShortestPaths<TVertex, TWeight>(
            source,
            distance,
            predecessor,
            new HashSet<TVertex>(graph.Vertices, graph.VertexComparer),
            graph.VertexComparer);
    }

    private (Dictionary<TVertex, TWeight> Distance, Dictionary<TVertex, TVertex> Predecessor) Relax(
        IReadOnlyGraph<TVertex, TEdge> graph,
        TVertex source,
        bool hasTarget,
        TVertex? target,
        CancellationToken cancellationToken = default)
        => DijkstraCore.Relax(
            graph,
            _weightSelector,
            source,
            hasTarget,
            target,
            skipArc: null,
            "Dijkstra requires non-negative weights. Use Bellman-Ford instead.",
            cancellationToken);
}
