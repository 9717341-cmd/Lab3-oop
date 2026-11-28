using Lab3_3.BLL.Validation;
using Lab3_3.DAL;
using Lab3_3.DAL.Entities;
using Lab3_3.DAL.Providers;

namespace Lab3_3.BLL.Services;

/// <summary>
/// Створює сервіси разом з їхніми контекстами даних. Рівень представлення
/// передає лише каталог БД і не знає, як влаштовано DAL.
/// </summary>
public sealed class ServiceFactory
{
    private readonly string _dataDirectory;

    public ServiceFactory(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
    }

    public StudentService CreateStudentService() =>
        new(CreateContext<Student>("students.json"));

    public EntityService<FootballPlayer> CreateFootballPlayerService() =>
        new(CreateContext<FootballPlayer>("football_players.json"), new FootballPlayerValidator(), "Футболіста");

    public EntityService<Lawyer> CreateLawyerService() =>
        new(CreateContext<Lawyer>("lawyers.json"), new LawyerValidator(), "Юриста");

    private EntityContext<T> CreateContext<T>(string fileName) where T : class, IEntity =>
        new(Path.Combine(_dataDirectory, fileName), new JsonDataProvider<T>());
}
