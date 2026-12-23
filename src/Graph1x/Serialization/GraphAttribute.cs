namespace Graph1x.Serialization;

/// <summary>
/// A named, typed attribute read off a vertex or edge during export — the
/// same declaration drives GraphML (typed <c>&lt;key&gt;</c> elements) and
/// node-link JSON (typed properties). A <see langword="null"/> string value
/// omits the attribute on that element. Names must be unique per element
/// kind and must not collide with structural names (<c>id</c>,
/// <c>source</c>, <c>target</c>, or the <c>weight</c> key when a weight
/// selector is set).
/// </summary>
/// <typeparam name="T">The vertex or edge type the attribute reads from.</typeparam>
public sealed class GraphAttribute<T>
{
    private readonly Func<T, GraphAttributeValue> _value;

    private GraphAttribute(string name, GraphAttributeType type, Func<T, GraphAttributeValue> value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        Name = name;
        Type = type;
        _value = value;
    }

    /// <summary>Gets the attribute name, used as the GraphML key and the JSON property name.</summary>
    public string Name { get; }

    /// <summary>Gets the declared value type.</summary>
    public GraphAttributeType Type { get; }

    /// <summary>Declares a string attribute; a <see langword="null"/> value omits it on that element.</summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="value">Reads the value off an element.</param>
    /// <returns>The attribute declaration.</returns>
    public static GraphAttribute<T> String(string name, Func<T, string?> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(name, GraphAttributeType.String, item => GraphAttributeValue.Of(value(item)));
    }

    /// <summary>Declares a boolean attribute.</summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="value">Reads the value off an element.</param>
    /// <returns>The attribute declaration.</returns>
    public static GraphAttribute<T> Bool(string name, Func<T, bool> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(name, GraphAttributeType.Bool, item => GraphAttributeValue.Of(value(item)));
    }

    /// <summary>Declares a 32-bit integer attribute.</summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="value">Reads the value off an element.</param>
    /// <returns>The attribute declaration.</returns>
    public static GraphAttribute<T> Int(string name, Func<T, int> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(name, GraphAttributeType.Int, item => GraphAttributeValue.Of(value(item)));
    }

    /// <summary>Declares a 64-bit integer attribute.</summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="value">Reads the value off an element.</param>
    /// <returns>The attribute declaration.</returns>
    public static GraphAttribute<T> Long(string name, Func<T, long> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(name, GraphAttributeType.Long, item => GraphAttributeValue.Of(value(item)));
    }

    /// <summary>Declares a single-precision floating-point attribute.</summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="value">Reads the value off an element.</param>
    /// <returns>The attribute declaration.</returns>
    public static GraphAttribute<T> Float(string name, Func<T, float> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(name, GraphAttributeType.Float, item => GraphAttributeValue.Of(value(item)));
    }

    /// <summary>Declares a double-precision floating-point attribute.</summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="value">Reads the value off an element.</param>
    /// <returns>The attribute declaration.</returns>
    public static GraphAttribute<T> Double(string name, Func<T, double> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new(name, GraphAttributeType.Double, item => GraphAttributeValue.Of(value(item)));
    }

    internal GraphAttributeValue GetValue(T item) => _value(item);
}
