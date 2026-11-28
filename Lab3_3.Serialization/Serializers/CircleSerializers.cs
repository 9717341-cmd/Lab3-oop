using System.Globalization;
using System.Text;
using Lab3_3.Serialization.Models;

namespace Lab3_3.Serialization.Serializers;

/// <summary>
/// Бінарна серіалізація через BinaryWriter/BinaryReader.
/// (BinaryFormatter із [Serializable] позначено небезпечним і застарілим з .NET 5,
/// а в .NET 9 його вилучено, тому бінарний формат записуємо явно.)
/// Формат: [int кількість] далі для кожного кола: [string заповнення][string контур][double радіус].
/// </summary>
public sealed class CircleBinarySerializer : ICollectionSerializer<Circle>
{
    public string FormatName => "Binary";
    public string FileExtension => ".bin";

    public void Serialize(string path, IEnumerable<Circle> items)
    {
        var list = new List<Circle>(items);

        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var writer = new BinaryWriter(stream, Encoding.UTF8);

        writer.Write(list.Count);
        foreach (Circle circle in list)
        {
            writer.Write(circle.FillColor ?? string.Empty);
            writer.Write(circle.ContourColor ?? string.Empty);
            writer.Write(circle.Radius);
        }
    }

    public List<Circle> Deserialize(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        using var reader = new BinaryReader(stream, Encoding.UTF8);

        int count = reader.ReadInt32();
        var result = new List<Circle>(count);
        for (int i = 0; i < count; i++)
            result.Add(new Circle(reader.ReadString(), reader.ReadString(), reader.ReadDouble()));

        return result;
    }
}

/// <summary>
/// Користувацька (власна) серіалізація у текстовий формат:
/// CIRCLE|заповнення|контур|радіус — один об'єкт на рядок.
/// </summary>
public sealed class CircleCustomSerializer : ICollectionSerializer<Circle>
{
    private const string Prefix = "CIRCLE";
    private const char Separator = '|';

    public string FormatName => "Custom";
    public string FileExtension => ".txt";

    public void Serialize(string path, IEnumerable<Circle> items)
    {
        using var writer = new StreamWriter(path, append: false, Encoding.UTF8);
        foreach (Circle circle in items)
        {
            writer.WriteLine(string.Join(Separator,
                Prefix,
                Escape(circle.FillColor),
                Escape(circle.ContourColor),
                circle.Radius.ToString("R", CultureInfo.InvariantCulture)));
        }
    }

    public List<Circle> Deserialize(string path)
    {
        var result = new List<Circle>();
        using var reader = new StreamReader(path, Encoding.UTF8);

        string line;
        int lineNumber = 0;
        while ((line = reader.ReadLine()) != null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(Separator);
            if (parts.Length != 4 || parts[0] != Prefix)
                throw new FormatException($"Рядок {lineNumber}: некоректний формат \"{line}\".");

            result.Add(new Circle(parts[1], parts[2], double.Parse(parts[3], CultureInfo.InvariantCulture)));
        }

        return result;
    }

    private static string Escape(string value) => (value ?? string.Empty).Replace(Separator, '/');
}
