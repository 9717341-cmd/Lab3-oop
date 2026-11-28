using System.Text;
using Lab3_3.Serialization.Models;
using Lab3_3.Serialization.Serializers;

namespace Lab3_3.Serialization;

/// <summary>
/// Частина 1: серіалізація масиву і колекції об'єктів Circle
/// чотирма способами — Binary, XML, JSON, Custom.
/// </summary>
public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string outputDir = Path.Combine(AppContext.BaseDirectory, "serialized");
        Directory.CreateDirectory(outputDir);

        ICollectionSerializer<Circle>[] serializers =
        {
            new CircleBinarySerializer(),
            new XmlCollectionSerializer<Circle>(),
            new JsonCollectionSerializer<Circle>(),
            new CircleCustomSerializer()
        };

        // Варіант 4: 6 об'єктів
        Circle[] circles =
        {
            new("Червоний", "Чорний", 5),
            new("Зелений", "Синій", 3),
            new("Синій", "Білий", 8),
            new("Жовтий", "Червоний", 1.5),
            new("Білий", "Зелений", 4),
            new("Чорний", "Жовтий", 9.5)
        };

        var collection = new List<Circle>(circles) { new("Сірий", "Помаранчевий", 2.75) };

        foreach (ICollectionSerializer<Circle> serializer in serializers)
        {
            Title(serializer.FormatName);

            // 1) Масив -> файл -> НОВИЙ масив
            string arrayPath = Path.Combine(outputDir, "circles_array" + serializer.FileExtension);
            serializer.Serialize(arrayPath, circles);
            Circle[] restoredArray = serializer.Deserialize(arrayPath).ToArray();
            Print($"Масив: записано {circles.Length}, відновлено {restoredArray.Length} -> {Path.GetFileName(arrayPath)} ({new FileInfo(arrayPath).Length} байт)", restoredArray);

            // 2) Колекція -> файл -> колекція
            string listPath = Path.Combine(outputDir, "circles_list" + serializer.FileExtension);
            serializer.Serialize(listPath, collection);
            List<Circle> restoredList = serializer.Deserialize(listPath);
            Console.WriteLine($"Колекція List<Circle>: записано {collection.Count}, відновлено {restoredList.Count} -> {Path.GetFileName(listPath)}");
            Console.WriteLine($"Дані збігаються: {AreEqual(collection, restoredList)}");
        }

        Title("Порівняння масиву та колекції");
        Console.WriteLine("* Формат файлу для масиву і для List<T> однаковий — серіалізується послідовність об'єктів.");
        Console.WriteLine("* Масив має фіксований розмір: при відновленні його довжина визначається кількістю прочитаних об'єктів");
        Console.WriteLine("  (спершу читаємо в колекцію, потім ToArray()), тоді як List<T> росте автоматично.");
        Console.WriteLine("* Binary — найкомпактніший, але не читається людиною; XML — найбільш «багатослівний»;");
        Console.WriteLine("  JSON — компактний і читабельний; Custom — повний контроль над форматом, але все пишемо вручну.");
        Console.WriteLine($"\nФайли збережено в: {outputDir}");
    }

    private static bool AreEqual(IReadOnlyList<Circle> a, IReadOnlyList<Circle> b)
    {
        if (a.Count != b.Count)
            return false;

        for (int i = 0; i < a.Count; i++)
        {
            if (a[i].FillColor != b[i].FillColor || a[i].ContourColor != b[i].ContourColor || a[i].Radius != b[i].Radius)
                return false;
        }

        return true;
    }

    private static void Print(string header, Circle[] circles)
    {
        Console.WriteLine(header);
        foreach (Circle circle in circles)
            Console.WriteLine("   " + circle.Info);
    }

    private static void Title(string text)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"===== {text} =====");
        Console.ResetColor();
    }
}
