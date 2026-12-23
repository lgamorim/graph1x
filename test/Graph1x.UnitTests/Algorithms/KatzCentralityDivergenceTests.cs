using Graph1x.Algorithms;
using Graph1x.Builders;

namespace Graph1x.UnitTests.Algorithms;

public class KatzCentralityDivergenceTests
{
    [Fact]
    public void KatzCentrality_ScoresTooLargeToSquare_ReturnsTheCurrentValuesNormalized()
    {
        // Spectral radius 399, so alpha 0.1 multiplies the scores by ~39.9 per iteration:
        // after the default 100 iterations they are near 1e160, finite, but their squares are not.
        var graph = GraphGenerator.Complete(400);

        var scores = graph.KatzCentrality();

        Assert.All(scores.Values, score => Assert.Equal(0.05, score, precision: 12));
    }

    [Fact]
    public void KatzCentrality_ScoresTooSmallToSquare_ReturnsTheCurrentValuesNormalized()
    {
        var graph = GraphGenerator.Complete(4);

        var scores = graph.KatzCentrality(beta: 1e-200);

        Assert.All(scores.Values, score => Assert.Equal(0.5, score, precision: 12));
    }

    [Fact]
    public void KatzCentrality_ScoresReachInfinity_ThrowsArgumentOutOfRangeExceptionForAlpha()
    {
        var graph = GraphGenerator.Complete(400);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => graph.KatzCentrality(alpha: 10.0, maxIterations: 200));

        Assert.Equal("alpha", exception.ParamName);
    }

    /// <summary>double.NaN has its sign bit set; the second value is the same NaN with it cleared.</summary>
    public static TheoryData<double> NonFiniteValues =>
        [double.NaN, BitConverter.Int64BitsToDouble(0x7FF8000000000000), double.PositiveInfinity];

    [Theory]
    [MemberData(nameof(NonFiniteValues))]
    public void KatzCentrality_NonFiniteAlpha_ThrowsArgumentOutOfRangeException(double alpha)
    {
        var graph = GraphGenerator.Complete(3);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => graph.KatzCentrality(alpha: alpha));

        Assert.Equal("alpha", exception.ParamName);
    }

    [Theory]
    [MemberData(nameof(NonFiniteValues))]
    public void KatzCentrality_NonFiniteBeta_ThrowsArgumentOutOfRangeException(double beta)
    {
        var graph = GraphGenerator.Complete(3);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => graph.KatzCentrality(beta: beta));

        Assert.Equal("beta", exception.ParamName);
    }
}
