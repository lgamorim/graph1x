using System.Collections;

namespace Graph1x.Internal;

/// <summary>
/// A read-only view over a set, for handing out as <see cref="IReadOnlySet{T}"/>.
/// Returning the <see cref="HashSet{T}"/> itself would let a caller cast it back
/// and change it. (The framework's own ReadOnlySet is not available on net8.0.)
/// </summary>
internal sealed class ReadOnlySetView<T>(HashSet<T> set) : IReadOnlySet<T>
{
    public int Count => set.Count;

    public bool Contains(T item) => set.Contains(item);

    public bool IsProperSubsetOf(IEnumerable<T> other) => set.IsProperSubsetOf(other);

    public bool IsProperSupersetOf(IEnumerable<T> other) => set.IsProperSupersetOf(other);

    public bool IsSubsetOf(IEnumerable<T> other) => set.IsSubsetOf(other);

    public bool IsSupersetOf(IEnumerable<T> other) => set.IsSupersetOf(other);

    public bool Overlaps(IEnumerable<T> other) => set.Overlaps(other);

    public bool SetEquals(IEnumerable<T> other) => set.SetEquals(other);

    public IEnumerator<T> GetEnumerator() => set.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
