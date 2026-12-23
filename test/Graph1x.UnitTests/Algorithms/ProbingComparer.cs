namespace Graph1x.UnitTests.Algorithms;

/// <summary>An integer comparer that reports every hash-code request to an <see cref="OperationProbe"/>.</summary>
internal sealed class ProbingComparer(OperationProbe probe) : IEqualityComparer<int>
{
    public bool Equals(int x, int y) => x == y;

    public int GetHashCode(int obj)
    {
        probe.Tick();
        return obj;
    }
}
