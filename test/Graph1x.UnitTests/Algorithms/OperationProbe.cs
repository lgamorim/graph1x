namespace Graph1x.UnitTests.Algorithms;

/// <summary>
/// Counts the operations an algorithm performs on <see cref="ProbedWeight"/>
/// values or through a <see cref="ProbingComparer"/>, and can cancel a token
/// when the count reaches a chosen number. That gives a test a repeatable way
/// to cancel from inside a loop that calls no user code of its own.
/// </summary>
internal sealed class OperationProbe(int cancelAt = 0, CancellationTokenSource? source = null)
{
    public int Count { get; private set; }

    public void Tick()
    {
        if (++Count == cancelAt)
        {
            source?.Cancel();
        }
    }
}
