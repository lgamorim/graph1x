using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Graph1x.UnitTests.Algorithms;

/// <summary>
/// An integer weight that reports every arithmetic operation and comparison
/// to the <see cref="OperationProbe"/> it carries. Results inherit the probe
/// of either operand, so it follows the values through an algorithm.
/// </summary>
internal readonly struct ProbedWeight(int value, OperationProbe? probe = null) : INumber<ProbedWeight>
{
    private readonly int _value = value;
    private readonly OperationProbe? _probe = probe;

    public int Value => _value;

    public static ProbedWeight One => new(1);

    public static ProbedWeight Zero => new(0);

    public static int Radix => 2;

    public static ProbedWeight AdditiveIdentity => Zero;

    public static ProbedWeight MultiplicativeIdentity => One;

    private static OperationProbe? Tick(ProbedWeight left, ProbedWeight right)
    {
        var probe = left._probe ?? right._probe;
        probe?.Tick();
        return probe;
    }

    public static ProbedWeight operator +(ProbedWeight left, ProbedWeight right) => new(left._value + right._value, Tick(left, right));

    public static ProbedWeight operator -(ProbedWeight left, ProbedWeight right) => new(left._value - right._value, Tick(left, right));

    public static ProbedWeight operator *(ProbedWeight left, ProbedWeight right) => new(left._value * right._value, Tick(left, right));

    public static ProbedWeight operator /(ProbedWeight left, ProbedWeight right) => new(left._value / right._value, Tick(left, right));

    public static ProbedWeight operator %(ProbedWeight left, ProbedWeight right) => new(left._value % right._value, Tick(left, right));

    public static ProbedWeight operator -(ProbedWeight value) => new(-value._value, Tick(value, value));

    public static ProbedWeight operator +(ProbedWeight value) => value;

    public static ProbedWeight operator ++(ProbedWeight value) => new(value._value + 1, Tick(value, value));

    public static ProbedWeight operator --(ProbedWeight value) => new(value._value - 1, Tick(value, value));

    public static bool operator ==(ProbedWeight left, ProbedWeight right)
    {
        Tick(left, right);
        return left._value == right._value;
    }

    public static bool operator !=(ProbedWeight left, ProbedWeight right) => !(left == right);

    public static bool operator <(ProbedWeight left, ProbedWeight right)
    {
        Tick(left, right);
        return left._value < right._value;
    }

    public static bool operator >(ProbedWeight left, ProbedWeight right) => right < left;

    public static bool operator <=(ProbedWeight left, ProbedWeight right) => !(right < left);

    public static bool operator >=(ProbedWeight left, ProbedWeight right) => !(left < right);

    public static ProbedWeight Abs(ProbedWeight value) => new(Math.Abs(value._value), value._probe);

    public static bool IsCanonical(ProbedWeight value) => true;

    public static bool IsComplexNumber(ProbedWeight value) => false;

    public static bool IsEvenInteger(ProbedWeight value) => int.IsEvenInteger(value._value);

    public static bool IsFinite(ProbedWeight value) => true;

    public static bool IsImaginaryNumber(ProbedWeight value) => false;

    public static bool IsInfinity(ProbedWeight value) => false;

    public static bool IsInteger(ProbedWeight value) => true;

    public static bool IsNaN(ProbedWeight value) => false;

    public static bool IsNegative(ProbedWeight value) => value._value < 0;

    public static bool IsNegativeInfinity(ProbedWeight value) => false;

    public static bool IsNormal(ProbedWeight value) => value._value != 0;

    public static bool IsOddInteger(ProbedWeight value) => int.IsOddInteger(value._value);

    public static bool IsPositive(ProbedWeight value) => value._value >= 0;

    public static bool IsPositiveInfinity(ProbedWeight value) => false;

    public static bool IsRealNumber(ProbedWeight value) => true;

    public static bool IsSubnormal(ProbedWeight value) => false;

    public static bool IsZero(ProbedWeight value) => value._value == 0;

    public static ProbedWeight MaxMagnitude(ProbedWeight x, ProbedWeight y) => Math.Abs(x._value) >= Math.Abs(y._value) ? x : y;

    public static ProbedWeight MaxMagnitudeNumber(ProbedWeight x, ProbedWeight y) => MaxMagnitude(x, y);

    public static ProbedWeight MinMagnitude(ProbedWeight x, ProbedWeight y) => Math.Abs(x._value) <= Math.Abs(y._value) ? x : y;

    public static ProbedWeight MinMagnitudeNumber(ProbedWeight x, ProbedWeight y) => MinMagnitude(x, y);

    public static ProbedWeight Parse(string s, NumberStyles style, IFormatProvider? provider) => new(int.Parse(s, style, provider));

    public static ProbedWeight Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => new(int.Parse(s, style, provider));

    public static ProbedWeight Parse(string s, IFormatProvider? provider) => new(int.Parse(s, provider));

    public static ProbedWeight Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => new(int.Parse(s, provider));

    public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out ProbedWeight result)
        => Wrap(int.TryParse(s, style, provider, out var parsed), parsed, out result);

    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out ProbedWeight result)
        => Wrap(int.TryParse(s, style, provider, out var parsed), parsed, out result);

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out ProbedWeight result)
        => Wrap(int.TryParse(s, provider, out var parsed), parsed, out result);

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out ProbedWeight result)
        => Wrap(int.TryParse(s, provider, out var parsed), parsed, out result);

    static bool INumberBase<ProbedWeight>.TryConvertFromChecked<TOther>(TOther value, out ProbedWeight result)
        => Wrap(true, int.CreateChecked(value), out result);

    static bool INumberBase<ProbedWeight>.TryConvertFromSaturating<TOther>(TOther value, out ProbedWeight result)
        => Wrap(true, int.CreateSaturating(value), out result);

    static bool INumberBase<ProbedWeight>.TryConvertFromTruncating<TOther>(TOther value, out ProbedWeight result)
        => Wrap(true, int.CreateTruncating(value), out result);

    static bool INumberBase<ProbedWeight>.TryConvertToChecked<TOther>(ProbedWeight value, [MaybeNullWhen(false)] out TOther result)
    {
        result = TOther.CreateChecked(value._value);
        return true;
    }

    static bool INumberBase<ProbedWeight>.TryConvertToSaturating<TOther>(ProbedWeight value, [MaybeNullWhen(false)] out TOther result)
    {
        result = TOther.CreateSaturating(value._value);
        return true;
    }

    static bool INumberBase<ProbedWeight>.TryConvertToTruncating<TOther>(ProbedWeight value, [MaybeNullWhen(false)] out TOther result)
    {
        result = TOther.CreateTruncating(value._value);
        return true;
    }

    public int CompareTo(object? obj) => obj is ProbedWeight other ? CompareTo(other) : 1;

    public int CompareTo(ProbedWeight other)
    {
        Tick(this, other);
        return _value.CompareTo(other._value);
    }

    public bool Equals(ProbedWeight other) => _value == other._value;

    public override bool Equals(object? obj) => obj is ProbedWeight other && Equals(other);

    public override int GetHashCode() => _value;

    public override string ToString() => _value.ToString(CultureInfo.InvariantCulture);

    public string ToString(string? format, IFormatProvider? formatProvider) => _value.ToString(format, formatProvider);

    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => _value.TryFormat(destination, out charsWritten, format, provider);

    private static bool Wrap(bool succeeded, int parsed, out ProbedWeight result)
    {
        result = new ProbedWeight(parsed);
        return succeeded;
    }
}
