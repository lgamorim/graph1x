using System.Globalization;
using System.Text.Json;

namespace Graph1x.Serialization;

/// <summary>A typed attribute value: which kind it is and the matching payload.</summary>
internal readonly struct GraphAttributeValue
{
    private readonly GraphAttributeType _kind;
    private readonly string? _text;
    private readonly long _integer;
    private readonly double _number;
    private readonly bool _flag;

    private GraphAttributeValue(GraphAttributeType kind, string? text, long integer, double number, bool flag)
    {
        _kind = kind;
        _text = text;
        _integer = integer;
        _number = number;
        _flag = flag;
    }

    internal static GraphAttributeValue Of(string? value) => new(GraphAttributeType.String, value, 0, 0, false);

    internal static GraphAttributeValue Of(bool value) => new(GraphAttributeType.Bool, null, 0, 0, value);

    internal static GraphAttributeValue Of(int value) => new(GraphAttributeType.Int, null, value, 0, false);

    internal static GraphAttributeValue Of(long value) => new(GraphAttributeType.Long, null, value, 0, false);

    internal static GraphAttributeValue Of(float value) => new(GraphAttributeType.Float, null, 0, value, false);

    internal static GraphAttributeValue Of(double value) => new(GraphAttributeType.Double, null, 0, value, false);

    /// <summary>Renders the value as GraphML data text, or <see langword="null"/> to omit the element.</summary>
    internal string? ToGraphMlText() => _kind switch
    {
        GraphAttributeType.String => _text,
        GraphAttributeType.Bool => _flag ? "true" : "false",
        GraphAttributeType.Int or GraphAttributeType.Long => _integer.ToString(CultureInfo.InvariantCulture),
        GraphAttributeType.Float => ((float)_number).ToString(CultureInfo.InvariantCulture),
        _ => _number.ToString(CultureInfo.InvariantCulture),
    };

    /// <summary>Writes the value as a typed JSON property, or nothing when a string value is <see langword="null"/>.</summary>
    internal void WriteTo(Utf8JsonWriter writer, string name)
    {
        switch (_kind)
        {
            case GraphAttributeType.String when _text is not null:
                writer.WriteString(name, _text);
                break;
            case GraphAttributeType.String:
                break; // null: omit the property
            case GraphAttributeType.Bool:
                writer.WriteBoolean(name, _flag);
                break;
            case GraphAttributeType.Int or GraphAttributeType.Long:
                writer.WriteNumber(name, _integer);
                break;
            case GraphAttributeType.Float:
                writer.WriteNumber(name, (float)_number);
                break;
            default:
                writer.WriteNumber(name, _number);
                break;
        }
    }
}
