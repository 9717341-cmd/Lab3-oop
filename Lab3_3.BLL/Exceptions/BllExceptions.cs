namespace Lab3_3.BLL.Exceptions;

/// <summary>Базовий виняток бізнес-логіки. Меню перехоплює саме його.</summary>
public class BllException : Exception
{
    public BllException(string message) : base(message)
    {
    }

    public BllException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>Дані не пройшли перевірку.</summary>
public class ValidationException : BllException
{
    public ValidationException(string propertyName, string message) : base(message)
    {
        PropertyName = propertyName;
    }

    public string PropertyName { get; }
}

/// <summary>Сутність з таким ідентифікатором не знайдена.</summary>
public class EntityNotFoundException : BllException
{
    public EntityNotFoundException(string entityName, string id)
        : base($"{entityName} з ідентифікатором \"{id}\" не знайдено.")
    {
        EntityId = id;
    }

    public string EntityId { get; }
}

/// <summary>Спроба додати сутність з уже наявним ідентифікатором.</summary>
public class DuplicateEntityException : BllException
{
    public DuplicateEntityException(string entityName, string id)
        : base($"{entityName} з ідентифікатором \"{id}\" вже існує.")
    {
        EntityId = id;
    }

    public string EntityId { get; }
}

/// <summary>Операція заборонена правилами предметної області (напр., переведення з 6-го курсу).</summary>
public class BusinessRuleException : BllException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}

/// <summary>Помилка читання/запису файлу БД, загорнута для верхнього рівня.</summary>
public class DataAccessException : BllException
{
    public DataAccessException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
