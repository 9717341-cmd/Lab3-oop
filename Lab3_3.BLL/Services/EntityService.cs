using System.Text.Json;
using Lab3_3.BLL.Exceptions;
using Lab3_3.BLL.Validation;
using Lab3_3.DAL;
using Lab3_3.DAL.Entities;

namespace Lab3_3.BLL.Services;

/// <summary>
/// Рівень бізнес-логіки: додавання, видалення, пошук. Не працює з консоллю та потоками —
/// лише з EntityContext (DAL). Помилки не обробляються тут, а передаються вгору як BllException.
/// </summary>
public class EntityService<T> where T : Person
{
    private readonly IValidator<T> _validator;

    public EntityService(EntityContext<T> context, IValidator<T> validator, string entityName)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        EntityName = entityName;
    }

    public string EntityName { get; }

    protected EntityContext<T> Context { get; }

    public List<T> GetAll() => Execute(() => Context.GetAll());

    public T GetById(string id) =>
        Execute(() => Context.GetAll().Find(e => e.Id == id)) ?? throw new EntityNotFoundException(EntityName, id);

    public List<T> FindByLastName(string lastName) =>
        Execute(() => Context.GetAll().FindAll(e => string.Equals(e.LastName, lastName, StringComparison.OrdinalIgnoreCase)));

    public void Add(T entity)
    {
        _validator.Validate(entity);

        if (Execute(() => Context.GetAll().Exists(e => e.Id == entity.Id)))
            throw new DuplicateEntityException(EntityName, entity.Id);

        Execute(() =>
        {
            Context.Add(entity);
            Context.SaveChanges();
        });
    }

    public void Remove(string id)
    {
        if (!Execute(() => Context.Remove(id)))
            throw new EntityNotFoundException(EntityName, id);

        Execute(Context.SaveChanges);
    }

    /// <summary>Зберігає змінений стан сутності після перевірки.</summary>
    protected void Update(T entity)
    {
        _validator.Validate(entity);
        Execute(Context.SaveChanges);
    }

    /// <summary>Перетворює технічні помилки DAL на виняток рівня BLL.</summary>
    protected TResult Execute<TResult>(Func<TResult> action)
    {
        try
        {
            return action();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new DataAccessException($"Помилка роботи з файлом \"{Context.FilePath}\": {ex.Message}", ex);
        }
    }

    protected void Execute(Action action) => Execute(() =>
    {
        action();
        return true;
    });
}
