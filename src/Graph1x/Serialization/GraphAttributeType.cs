namespace Graph1x.Serialization;

/// <summary>The declared value type of a <see cref="GraphAttribute{T}"/>, mirroring GraphML's attr.type domain.</summary>
public enum GraphAttributeType
{
    /// <summary>A text value.</summary>
    String,

    /// <summary>A true/false value.</summary>
    Bool,

    /// <summary>A 32-bit integer value.</summary>
    Int,

    /// <summary>A 64-bit integer value.</summary>
    Long,

    /// <summary>A single-precision floating-point value.</summary>
    Float,

    /// <summary>A double-precision floating-point value.</summary>
    Double,
}
