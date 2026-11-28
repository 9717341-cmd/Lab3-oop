using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lab3_3.Serialization.Serializers;

/// <summary>XML-серіалізація через XmlSerializer (узагальнена — підходить для будь-якого T).</summary>
public sealed class XmlCollectionSerializer<T> : ICollectionSerializer<T>
{
    private readonly XmlSerializer _serializer = new(typeof(List<T>));

    public string FormatName => "XML";
    public string FileExtension => ".xml";

    public void Serialize(string path, IEnumerable<T> items)
    {
        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        _serializer.Serialize(stream, new List<T>(items));
    }

    public List<T> Deserialize(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        return (List<T>)_serializer.Deserialize(stream) ?? new List<T>();
    }
}

/// <summary>JSON-серіалізація через System.Text.Json (узагальнена).</summary>
public sealed class JsonCollectionSerializer<T> : ICollectionSerializer<T>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping // кирилиця без \uXXXX
    };

    public string FormatName => "JSON";
    public string FileExtension => ".json";

    public void Serialize(string path, IEnumerable<T> items) =>
        File.WriteAllText(path, JsonSerializer.Serialize(new List<T>(items), Options), Encoding.UTF8);

    public List<T> Deserialize(string path) =>
        JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path, Encoding.UTF8), Options) ?? new List<T>();
}
