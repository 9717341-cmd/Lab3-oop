namespace Lab3_3.Serialization.Serializers;

/// <summary>
/// Спільна абстракція для всіх способів серіалізації. Приймає будь-який набір
/// (масив, List, ...) і повертає відновлені об'єкти.
/// </summary>
public interface ICollectionSerializer<T>
{
    string FormatName { get; }
    string FileExtension { get; }

    void Serialize(string path, IEnumerable<T> items);

    List<T> Deserialize(string path);
}
