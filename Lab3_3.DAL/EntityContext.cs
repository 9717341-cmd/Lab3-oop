using Lab3_3.DAL.Entities;
using Lab3_3.DAL.Providers;

namespace Lab3_3.DAL;

/// <summary>
/// Рівень доступу до даних: створення/відкриття файлу БД, оновлення, закриття та видалення.
/// Узагальнений — однаково працює для Student, FootballPlayer, Lawyer.
/// </summary>
public class EntityContext<T> where T : class, IEntity
{
    private readonly IDataProvider<T> _provider;
    private List<T> _items;

    public EntityContext(string filePath, IDataProvider<T> provider)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

        FilePath = filePath;
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    public string FilePath { get; }

    public bool IsOpen => _items != null;

    /// <summary>Відкриває файл БД; якщо його немає — створює порожній.</summary>
    public void Open()
    {
        if (IsOpen)
            return;

        if (!File.Exists(FilePath))
        {
            string directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            _provider.Save(FilePath, new List<T>());
        }

        _items = _provider.Load(FilePath);
    }

    /// <summary>Повертає копію даних, щоб зовнішній код не змінював їх в обхід контексту.</summary>
    public List<T> GetAll()
    {
        EnsureOpen();
        return new List<T>(_items);
    }

    public void Add(T entity)
    {
        EnsureOpen();
        _items.Add(entity);
    }

    public bool Remove(string id)
    {
        EnsureOpen();
        return _items.RemoveAll(e => e.Id == id) > 0;
    }

    /// <summary>Записує поточний стан у файл (оновлення БД).</summary>
    public void SaveChanges()
    {
        EnsureOpen();
        _provider.Save(FilePath, _items);
    }

    public void Close() => _items = null;

    public void DeleteFile()
    {
        Close();
        if (File.Exists(FilePath))
            File.Delete(FilePath);
    }

    private void EnsureOpen()
    {
        if (!IsOpen)
            Open();
    }
}
