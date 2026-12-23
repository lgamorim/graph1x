using System.Numerics;
using Graph1x.Edges;

namespace Graph1x.Algorithms;

/// <summary>
/// A maximum-flow strategy for directed graphs with non-negative edge
/// capacities. Implementations compute the maximum flow from a source to a
/// sink together with a certifying minimum cut. The built-in implementations
/// treat parallel edges as separate arcs and leave self-loops, which can
/// carry no flow, out of the result.
/// </summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TEdge">The edge type.</typeparam>
/// <typeparam name="TWeight">The numeric capacity type.</typeparam>
public interface IMaximumFlowAlgorithm<TVertex, TEdge, TWeight>
    where TVertex : notnull
    where TEdge : IEdge<TVertex>
    where TWeight : INumber<TWeight>
{
    /// <summary>Computes the maximum flow from <paramref name="source"/> to <paramref name="sink"/>.</summary>
    /// <param name="graph">The directed flow network.</param>
    /// <param name="source">The vertex the flow originates from.</param>
    /// <param name="sink">The vertex the flow drains into.</param>
    /// <returns>The flow value, per-edge flows, and a minimum cut.</returns>
    /// <exception cref="ArgumentException">Either endpoint is missing, or source equals sink.</exception>
    /// <exception cref="NegativeWeightException">An edge has negative or NaN capacity.</exception>
    /// <exception cref="InvalidOperationException">The flow is unbounded: a source-to-sink path has infinite capacity on every edge.</exception>
    MaximumFlowResult<TVertex, TEdge, TWeight> FindMaximumFlow(
        IDirectedGraph<TVertex, TEdge> graph,
        TVertex source,
        TVertex sink);

    /// <summary>
    /// Computes the maximum flow, observing <paramref name="cancellationToken"/>
    /// cooperatively. The default implementation forwards to the tokenless
    /// overload and therefore ignores the token — implementations should
    /// override it to honor cancellation.
    /// </summary>
    /// <param name="graph">The directed flow network.</param>
    /// <param name="source">The vertex the flow originates from.</param>
    /// <param name="sink">The vertex the flow drains into.</param>
    /// <param name="cancellationToken">Cancels the computation cooperatively.</param>
    /// <returns>The flow value, per-edge flows, and a minimum cut.</returns>
    /// <exception cref="OperationCanceledException">The token was cancelled (honored by overriding implementations).</exception>
    MaximumFlowResult<TVertex, TEdge, TWeight> FindMaximumFlow(
        IDirectedGraph<TVertex, TEdge> graph,
        TVertex source,
        TVertex sink,
        CancellationToken cancellationToken)
        => FindMaximumFlow(graph, source, sink);
}
