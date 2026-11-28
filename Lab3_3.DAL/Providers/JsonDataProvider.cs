using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Lab3_3.DAL.Providers;

/// <summary>Абстракція способу серіалізації (можна додати XML/Binary без змін EntityContext).</summary>
public interface IDataProvider<T>
{
    void Save(string path, List<T> items);
    List<T> Load(string path);
}

/// <summary>JSON-серіалізація колекції сутностей.</summary>
public sealed class JsonDataProvider<T> : IDataProvider<T>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public void Save(string path, List<T> items) =>
        File.WriteAllText(path, JsonSerializer.Serialize(items, Options), Encoding.UTF8);

    public List<T> Load(string path)
    {
        string json = File.ReadAllText(path, Encoding.UTF8);
        return string.IsNullOrWhiteSpace(json)
            ? new List<T>()
            : JsonSerializer.Deserialize<List<T>>(json, Options) ?? new List<T>();
    }
}
