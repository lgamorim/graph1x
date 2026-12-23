# Changelog

All notable changes to Graph1x are documented in this file. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versions follow
[Semantic Versioning](https://semver.org).

## [Unreleased]

## [1.1.1] - 2026-12-23

### Fixed

- `DinicMaximumFlow` threw `ArgumentOutOfRangeException` on some floating-point
  capacities. When rounding left the bottleneck arc of an augmenting path a
  sliver short of saturated, the retreat step found no saturated arc and
  removed a range starting at index -1. It now retreats to the bottleneck arc
  and pushes the remainder. Integer capacities were never affected.

- Maximum flow never returned (`MaximumFlow`, `EdmondsKarpMaximumFlow`,
  `MinCostMaximumFlow`) or failed on an internal index error (`DinicMaximumFlow`)
  when a capacity was `NaN` or a source-to-sink path had infinite capacity on
  every edge. A `NaN` capacity is now rejected with `NegativeWeightException`,
  like a negative one, wherever the edge sits in the network; an unbounded flow
  throws `InvalidOperationException`. Infinite capacities behind a finite
  bottleneck keep working.

- Weighted `BetweennessCentrality` threw `NegativeWeightException` for a graph
  whose only zero weights were on self-loops, a regression in 1.0.1. A
  zero-weight self-loop ties a vertex only with itself and lies on no shortest
  path, so it is accepted again. Zero weights between distinct vertices, and
  negative weights anywhere, are still rejected.

- `KatzCentrality` returned `0.0` for every vertex, or `NaN` for every vertex,
  when the iteration had not converged and the scores had grown large — which
  the default `alpha` of 0.1 already does on dense graphs. The final
  normalization squared the scores and overflowed. The scores are now scaled
  before squaring, so the current values come back L2-normalized as documented;
  when the scores themselves have overflowed, `ArgumentOutOfRangeException` is
  thrown for `alpha`. A `NaN` or infinite `alpha` or `beta` is rejected up front
  (`double.NaN` was, but not every NaN). Scores too small to square are now
  normalized as well, instead of being returned as they were.

- `FindBridges`, `TwoEdgeConnectedComponents` and `BiconnectedComponents`
  returned wrong results — no bridges, merged components, every edge listed
  twice — on a custom `IReadOnlyGraph` whose `AdjacentEdges` yields a different
  edge value from each endpoint (for example `Edge(a, b)` from `a` and
  `Edge(b, a)` from `b`), a regression in 1.1.0. The built-in graph types were
  not affected.

- Edge sequences of `DirectedAdjacencyMatrixGraph` and
  `UndirectedAdjacencyMatrixGraph` (`Edges`, `OutEdges`, `InEdges`,
  `AdjacentEdges`) went wrong when the graph was changed after the sequence was
  obtained: after `RemoveVertex` they could return another vertex's edges or
  nothing, and after `Clear` they could throw `IndexOutOfRangeException`. A
  sequence now finds its vertex when it is enumerated, so one obtained earlier
  reflects the graph as it is, and throws `InvalidOperationException` if its
  vertex has been removed. Calling `RemoveVertex` or `Clear` *during* an
  enumeration now throws `InvalidOperationException` at the next step instead
  of yielding wrong edges. Adding vertices or edges and removing edges during
  an enumeration still work as they did in 1.1.0.

- `DirectedMultigraph.OutEdges` / `InEdges`, `UndirectedMultigraph.AdjacentEdges`,
  `Hypergraph.Hyperedges` / `IncidentHyperedges` and `Hyperedge.Vertices`
  returned the graph's internal list or set, so a caller could cast the result
  back and change it — also through `AsReadOnly()` and on a `ToFrozen()`
  snapshot — leaving counts and incidence out of step. They now return
  read-only views. The views are still live, and the declared return types are
  unchanged; code that cast a result to `List<T>` or `HashSet<T>` no longer
  can.

- `Subgraph` stored the vertex instances passed in the selection instead of
  the graph's own. With a custom comparer the subgraph's vertices then differed
  from its edges' endpoints (`"LISBON"` as a vertex, `"Lisbon"` on the edge),
  and with vertices compared by key it held the caller's lookup objects rather
  than the stored ones. The subgraph now holds the source graph's instances,
  still in the order of the selection.

- `GraphMl.ParseDirectedWeighted` and `ParseUndirectedWeighted` read every
  weight as `0.0`, with no error, for GraphML written by NetworkX, igraph, yEd
  and most other tools. Those name the attribute in the `<key>` declaration
  (`attr.name="weight"`) and give it an arbitrary id such as `d0`, while the
  importer compared `weightKey` with the id only. `weightKey` is now also
  matched against the `attr.name` of the edge keys; a data element whose key id
  equals `weightKey` still takes precedence.

- `GraphMl.ParseDocument` threw `FormatException` on boolean attributes written
  as `True` / `False`, as NetworkX writes them, or with surrounding whitespace.
  Boolean values are now trimmed and compared case-insensitively.

- `GraphJson.ParseDocument` and `GraphMl.ParseDocument` left vertices that
  appear only as edge endpoints out of `VertexData`, so indexing it with a
  vertex of the parsed graph could throw `KeyNotFoundException`. Every vertex
  of the graph now has an entry, empty when the document gave it no data.

- `ToGraphMl` wrote two `<key>` elements with the same `id` when a vertex
  attribute and an edge attribute had the same name (or a vertex attribute was
  named `weight` next to `EdgeWeight`), which is invalid GraphML;
  `GraphMl.ParseDocument` then typed both by the later declaration or threw
  `FormatException`. A key whose name is already taken now gets a qualified id
  (`edge.label`), with `attr.name` unchanged; documents without such a clash
  come out exactly as before. `ParseDocument` also resolves a data element by
  the key declared for its own element kind first, so files written by earlier
  versions read correctly.

- `ToDot`, `ToGraphMl` and `ToJson` wrote an edge with the text of the edge's
  own endpoints instead of the id of the vertex stored in the graph. With a
  custom vertex comparer the two can differ (`"Lisbon"` stored, `"LISBON"` on
  the edge), so the export named a node it never declared and a reader created
  an extra one. Edges are now written with the declared node's id. Graphs using
  the default comparer were not affected.

- `ToMermaid` produced text that Mermaid rejects or renders differently from
  the label supplied. An empty vertex label (`v0[""]`) or edge label (`|""|`)
  failed the whole diagram: an empty vertex label is now written as a space and
  an empty edge label as a plain arrow. A backtick is escaped, since a label
  starting with one was read as a Markdown string. A label Mermaid could take
  for a `style` or `classDef` statement, such as `style:#fff`, lost a character
  when rendered; its colons are now escaped too. A carriage return on its own
  is a line break instead of being dropped, and a label selector that returns
  `null` gives an empty label instead of a `NullReferenceException`. Checked
  against Mermaid 11.17.2.

- `ToMermaid` wrote `<`, `>`, `&` and `%%` in labels as they were, although
  Mermaid renders labels as HTML and reads `%%` as the start of a comment or
  directive anywhere in a diagram. `List<int>` showed as `List`, and label text
  could be taken for markup or for a directive instead of being displayed.
  These characters are now written as entities, so every label is shown as
  text. A single `%` is unchanged. Checked against Mermaid 11.17.2.

- The documentation of Dijkstra and A* said a negative edge weight is always
  rejected with `NegativeWeightException`. It is rejected when the search
  examines the edge: a point-to-point query stops as soon as the target is
  settled, so a negative edge it never reaches goes unnoticed and the path
  returned may not be the shortest. The XML documentation and the README now
  say so. Behaviour is unchanged; scanning every edge first would cost O(E) per
  query. Use Bellman-Ford when weights can be negative.

- `BreadthFirstSearch`, `DepthFirstSearch`, `DepthFirstSearchPostOrder` and
  point-to-point `ShortestPath` reserved memory for every vertex of the graph
  on each call, so a search that stopped early, or started in a small
  component, cost as much as the graph is large: about 2 MB to take the first
  five vertices of a 100,000-vertex graph. They now reserve for at most 256
  vertices and grow with what they visit (about 6 KB for the same call).
  Traversing a whole graph of more than 256 vertices allocates roughly 10–15%
  more than in 1.1.0, in exchange; `ShortestPathsFrom` is unchanged.

- `PageRank`, `EigenvectorCentrality` and `KatzCentrality` accepted a negative
  or `NaN` `tolerance`. No iteration can change by less than that, so the loop
  always ran to `maxIterations` without saying so. They now throw
  `ArgumentOutOfRangeException`. A tolerance of zero is still accepted, and
  now does what it says: the iteration stops as soon as nothing changes. In
  1.1.0 a zero tolerance also ran to `maxIterations` every time, because the
  loop stopped only when the change was strictly below the tolerance.

- `DirectedAcyclicGraph.AddEdge(default)` returned `false`, taking an edge
  with no endpoints for a self-loop. It now throws `ArgumentNullException`, as
  every other graph type does.

- `ToDot` deleted a carriage return that was not followed by a line feed, so
  the vertices `"a\rb"` and `"ab"` were written as the same node. A lone
  carriage return is now written as a line break, like `\n` and `\r\n`.

- `ToDot` threw `NullReferenceException` when a `VertexLabel` or `EdgeLabel`
  selector returned `null` or `GraphName` was `null`. A `null` is now written
  as an empty string.

- `GraphGenerator.WattsStrogatz` reported an out-of-range `rewiringProbability`
  under the parameter name `edgeProbability`, which the method does not have.

- `ToMermaid` reported an undefined `MermaidDirection` under the parameter name
  `direction`, which the method does not have, and without the value. The
  `ArgumentOutOfRangeException` now names `options`, carries the value, and is
  listed in the method's documentation.

- Documentation that promised more than the code does, with no change in
  behaviour: two README samples that threw or did not compile when pasted
  now run as written; the doc comments on `TopologicalSort` (tie order after a
  removal), `MaximumFlowResult.EdgeFlows` (self-loops are left out),
  `MinimumCostFlowResult.TotalCost` (negative cycles the source cannot reach
  are ignored), `ToGraphMl` (throws on characters XML 1.0 cannot represent)
  and `EnumerateShortestPaths` (which graph changes are detected) say what
  happens. The package description and tags list the current feature set.

## [1.1.0] - 2026-10-07

### Added

- K-shortest paths: `EnumerateShortestPaths` (Yen's algorithm), a lazy
  sequence of simple paths in nondecreasing total weight — `.Take(k)` is the
  classic k-shortest query and enumeration cost is caller-controlled, like
  the clique enumerator. Paths are vertex-distinct (parallel edges only
  contribute their cheapest weight); non-negative weights required, matching
  Dijkstra; unreachable targets yield an empty sequence.

- Johnson's all-pairs shortest paths: `JohnsonAllShortestPaths`, the sparse
  alternative to Floyd-Warshall — one Bellman-Ford pass from an implicit
  virtual source (no graph mutation) sets potentials, then Dijkstra runs per
  source on reduced weights. Same `AllPairsShortestPaths` result type, same
  negative-weight support and `NegativeCycleException`, plus a
  `ParallelOptions` overload running per-source passes on all cores with
  results identical to the sequential path.

- Minimum-cost maximum flow: `MinCostMaximumFlow` (successive shortest
  augmenting paths with vertex potentials — Bellman-Ford once for initial
  potentials, Dijkstra on reduced costs per augmentation) plus the
  `MinimumCostMaximumFlow` extension entry point. Capacity and cost come
  from separate selectors; negative costs are supported until a
  negative-cost cycle is reachable from the source
  (`NegativeCycleException`). The result adds `TotalCost` to the familiar
  flow-value/per-edge-flow shape, and unit capacities make it an
  assignment-problem solver.

- Biconnected components (`BiconnectedComponents`: maximal edge sets where
  any two edges share a simple cycle; bridges come out as single-edge
  components, articulation points are the vertices in more than one) and
  2-edge-connected components (`TwoEdgeConnectedComponents`: the vertex
  partition left after removing all bridges). Both ride the existing
  iterative low-link DFS that already produced bridges and articulation
  points, so all four views agree by construction.

## [1.0.1] - 2026-07-17

Correctness and packaging fixes found after the 1.0.0 release. No API changes,
but weighted `BetweennessCentrality` now rejects input it previously accepted —
see below.

### Fixed

- Weighted `BetweennessCentrality` silently returned wrong scores when any edge
  weight was zero, and now throws `NegativeWeightException` instead. Brandes'
  path counting requires every vertex to settle after its shortest-path
  predecessors; a zero-weight edge ties the two at equal distance, so the settle
  order could invert them and drop shortest paths from the counts. Affected all
  three weighted overloads. Strictly positive weights were, and remain, correct;
  the hop-count overloads were never affected. Support for zero-weight edges is
  planned for a future release.
- `ToMermaid` now escapes `#` as `#35;` in vertex and edge labels. Mermaid reads
  `#` as the start of an entity escape, so a label containing one rendered as
  different text — and the literal label `#quot;` was indistinguishable from a
  label holding a real quote.
- The NuGet.org package readme now renders the logo: the image is a Markdown
  reference (NuGet strips the bare `<img>` HTML) and the package ships a
  dedicated `icon.png` rather than reusing `logo.png`.
- The documentation site shows the Graph1x logo in the navbar instead of the
  default DocFX logo.

### Changed

- Both READMEs gained CI and coverage badges and a "How this was built"
  disclosure; CI now publishes coverage to Codecov.

## [1.0.0] - 2026-07-13

First stable release. The public API is identical to 1.0.0-rc.1 (and to the
surface shipped in 0.7.0): zero API delta through the release candidate.

From this release, versioning follows SemVer strictly: breaking changes to
the public API only in a new major version; additions in minor versions;
fixes in patch versions. The API surface is analyzer-locked
(Microsoft.CodeAnalysis.PublicApiAnalyzers), so any accidental change is a
build error.

## [1.0.0-rc.1] - 2026-07-07

Release candidate for 1.0.0. The public API surface shipped in 0.7.0 is
frozen: no API changes between this candidate and 1.0.0.

### Changed

- The LICENSE copyright notice names the copyright holder (Copyright 2026
  Luís Amorim) instead of the stock Apache 2.0 placeholder, and the README
  shows the Apache 2.0 license badge and a License section.
- The release workflow marks SemVer prerelease tags (a `-` after the
  version, like this candidate) as prereleases on the GitHub Release.

## [0.7.0] - 2026-07-06

### Added

- Maximal clique enumeration: `EnumerateMaximalCliques` (Bron–Kerbosch with
  Tomita pivoting), a lazy iterative generator so the caller controls the
  cost of the exponential worst case by how far it enumerates. Direction is
  ignored, self-loops never count, and multigraph neighbors count once —
  the clustering-coefficient conventions. Deterministic order.

- Mermaid flowchart export: `ToMermaid` with `MermaidExportOptions`
  (vertex/edge label selectors and flow `Direction`). Nodes get synthetic
  insertion-order identifiers (`v0`, `v1`, …) with the display label attached
  at declaration, so arbitrary vertex strings are safe; labels use Mermaid
  entity escaping. Output is deterministic, like the DOT exporter.

## [0.6.0] - 2026-07-06

### Fixed

- `GraphGenerator.CompleteBipartite` now rejects a negative right-side count
  with `ArgumentOutOfRangeException` as documented, instead of silently
  producing a smaller edgeless graph when the two counts summed to a
  non-negative total.
- `GraphDocument.EdgeData` documentation no longer claims document order
  always matches the graph's edge enumeration order: multigraphs enumerate
  edges grouped by source vertex, so foreign documents with interleaved
  edge sources must be correlated by document position. The exporter
  documentation now states the actual (still deterministic) edge order.

### Changed

- The assembly is strong-name signed from this release (the key ships in
  the repository — strong naming is identity, not security). .NET 8+
  ignores strong names for loading, but strongly-named consumers can now
  reference the package.

### Added

- Parallel analysis overloads taking `System.Threading.Tasks.ParallelOptions`
  (degree of parallelism + cancellation, composing with the 0.5.0 token
  design) on the per-source algorithms: `BetweennessCentrality` (hop-count
  and weighted), `ClosenessCentrality`, `Diameter`, `Radius`, `Center`,
  `Periphery`, and `AveragePathLength`. Sequential paths are unchanged and
  remain the reference implementations; per-vertex results (closeness,
  eccentricity-based metrics) are bit-identical to sequential, accumulated
  ones (betweenness) differ only by floating-point merge order. Benchmarks
  compare both paths.

- Attribute round-trips for GraphML and node-link JSON: one
  `GraphAttribute<T>` declaration (typed factories: String/Bool/Int/Long/
  Float/Double) drives both exporters via `VertexAttributes`/
  `EdgeAttributes` on the existing option records; `GraphMl.ParseDocument`
  and `GraphJson.ParseDocument` return a `GraphDocument` carrying the graph
  plus typed per-vertex and per-edge attribute data. Existing `Parse*`
  entry points are unchanged; the JSON path stays reflection-free.

- Random-graph generators with realistic structure: `BarabasiAlbert`
  (preferential attachment; connected, simple, exactly m·(n−m) edges) and
  `WattsStrogatz` (ring lattice with in-place rewiring, so the edge count
  is always n·k/2). Seeded and deterministic like the existing generators.

- Clustering coefficients: `LocalClusteringCoefficient`,
  `ClusteringCoefficients`, `AverageClusteringCoefficient`, and
  `GlobalClusteringCoefficient` (transitivity). Direction is ignored,
  self-loops never count, and multigraph neighbors count once.
- Spectral centrality: `EigenvectorCentrality` (shifted power iteration,
  so bipartite graphs cannot oscillate) and `KatzCentrality`
  (attenuation `alpha` + base `beta`; the DAG-safe alternative), both
  L2-normalized with PageRank-style optional parameters and cancellation.

- DAG path algorithms via single-pass topological relaxation:
  `DagShortestPathsFrom`, `DagLongestPathsFrom` (both reuse
  `SingleSourceShortestPaths`), and `CriticalPath` (the maximum-weight path
  anywhere in the DAG). Negative weights are supported; cyclic input throws
  `GraphCycleException`.

- Graph set operations in `Graph1x.Algorithms`: `Subgraph` (induced by a
  vertex selection; unknown vertices ignored), `Union` (operands must agree
  on direction; result family and comparer come from the first), and
  `Complement` (simple graphs only; never emits self-loops). Results are new
  graphs matching the source's direction/parallel-edge policy, with
  directed-typed overloads preserving `IDirectedGraph` dispatch.

## [0.5.0] - 2026-07-05

### Added

- DocFX documentation site (API reference generated from the XML docs)
  deployed to GitHub Pages on every master push.
- Node-link JSON serialization: `ToJson` export (Utf8JsonWriter, no
  reflection) and `GraphJson.Parse`/`ParseDirected`/`ParseUndirected`
  (+ weighted variants) importing into lossless multigraph types.
- `CancellationToken` overloads on long-running algorithms (Floyd-Warshall,
  single-source bulk queries, centrality, PageRank, max-flow, transitive
  closure/reduction, condensation, distance metrics), checked cooperatively
  at phase boundaries; `IMaximumFlowAlgorithm` gains a default-implemented
  token overload so existing implementations keep compiling.
- Public API lockdown via Microsoft.CodeAnalysis.PublicApiAnalyzers: the full
  surface is baselined, so any accidental signature change is now a build
  error.
- Trim/Native AOT compatibility (`IsAotCompatible`): analyzers report zero
  findings and a full-trim consumer publish runs correctly.

### Changed

- Dev dependencies refreshed to latest: coverlet.collector 10.0.1,
  Microsoft.NET.Test.Sdk 18.7.0, xunit.runner.visualstudio 3.1.5,
  BenchmarkDotNet 0.15.8. The library itself keeps zero runtime package
  references; the PublicApiAnalyzers reference added in this release is
  build-only.
- `PageRank` is now a single method with four optional parameters (the token
  overload merged in), per the Roslyn optional-parameter API guideline; all
  existing call shapes still compile.
- Benchmark-guided allocation reductions: pre-sized collections in BFS/DFS,
  Dijkstra/Bellman-Ford, Tarjan/components, and the flow residual network;
  PageRank caches out-degrees and swaps rank buffers instead of allocating
  per iteration. Typical wins: −18–36% allocations on traversal and
  shortest-path hot paths (A* intentionally left unsized — measurement showed
  pre-sizing hurts it).

## [0.4.0] - 2026-07-05

### Added

- Distance metrics: `Eccentricity`, `Diameter`, `Radius`, `Center`,
  `Periphery`, and `AveragePathLength`, in hop-count and weighted variants;
  connected input required (strongly connected for directed graphs).
- Centrality measures: `DegreeCentrality`, `ClosenessCentrality`
  (Wasserman-Faust scaled), `BetweennessCentrality` (Brandes, hop-count and
  weighted), and `PageRank` with damping, tolerance, and dangling-node
  handling.
- `Condense()`: the SCC condensation DAG with component/member lookups,
  making DAG-only tools applicable to any directed graph.
- GraphML serialization: `ToGraphMl` export (weights, escaping, deterministic
  output) and `GraphMl.Parse`/`ParseDirected`/`ParseUndirected` (+ weighted
  variants) importing into lossless multigraph types.
- `DinicMaximumFlow` behind the existing `IMaximumFlowAlgorithm` interface
  (level graphs + blocking flows), sharing the residual network with
  Edmonds-Karp.
- `bench/Graph1x.Benchmarks`: BenchmarkDotNet suite (storage, traversal,
  shortest paths, Edmonds-Karp vs Dinic, MST, SCC/matching) over seeded
  generator fixtures.

### Changed

- Package author corrected to "Luís Amorim" (matching the git identity).
- Package license expression corrected to Apache-2.0, matching the LICENSE
  change in the repository.

## [0.3.0] - 2026-07-03

### Added

- Tag-triggered release workflow publishing the package and symbols to
  NuGet.org and creating a GitHub Release with notes from this changelog.
- `AsReadOnly()` live read-only views (directed views keep directed dispatch)
  and `ToFrozen()` immutable snapshots safe for concurrent readers.
- Eulerian trails: `HasEulerianCircuit`/`HasEulerianPath` existence checks and
  Hierholzer-based `FindEulerianCircuit`/`FindEulerianPath`, multigraph-aware.
- DSatur vertex coloring (`ColorVertices`) returning a proper coloring and a
  chromatic-number upper bound; exact on bipartite graphs.
- Hypergraph expansions: `ToCliqueExpansion` (2-section) and the lossless
  `ToBipartiteIncidenceGraph`, making the whole binary-edge algorithm suite
  usable on hypergraph data.
- `GraphGenerator`: deterministic seeded Erdős–Rényi (directed/undirected),
  `Complete`, `CompleteBipartite`, `Path`, `Cycle`, `Star`, and `Grid`
  generators over integer vertices.

## [0.2.0] - 2026-07-03

### Added

- CI on GitHub Actions (Linux + Windows, .NET 8 + .NET 10), Source Link,
  snupkg symbol packages, deterministic CI builds.
- Edmonds-Karp maximum flow with per-edge flows and a certifying minimum cut.
- Hopcroft-Karp maximum bipartite matching.
- Bridges and articulation points (shared iterative low-link DFS).
- Transitive closure and DAG-only transitive reduction.
- Graphviz DOT export with escaping and label selectors.
- Single-source shortest paths: `FindPathsFrom` on Dijkstra/Bellman-Ford and
  the `ShortestPathsFrom` facade.

### Fixed

- Test project `RollForward` policy (`LatestMajor` → `Major`) so the matching
  runtime is used when installed.

## [0.1.0] - 2026-07-02

### Added

- Graph types: `DirectedGraph`, `UndirectedGraph`, `DirectedMultigraph`,
  `UndirectedMultigraph`, `DirectedAcyclicGraph`,
  `DirectedAdjacencyMatrixGraph`, `UndirectedAdjacencyMatrixGraph`, and a
  standalone `Hypergraph`.
- Edge types `Edge` and `WeightedEdge` with generic-math (`INumber`) weights.
- Algorithms: BFS/DFS (lazy, iterative), cycle detection, topological sort,
  connected/weakly connected components, Tarjan SCC, Dijkstra, Bellman-Ford,
  Floyd-Warshall, A*, Kruskal, Prim, density, degree sequence, bipartiteness,
  and transpose.
- Fluent `GraphBuilder`, `net8.0` + `net10.0` multi-targeting, NuGet package
  metadata.
