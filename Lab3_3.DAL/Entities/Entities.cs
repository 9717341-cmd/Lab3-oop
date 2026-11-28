using System.Text.Json.Serialization;

namespace Lab3_3.DAL.Entities;

/// <summary>Будь-яка сутність, що має унікальний ідентифікатор.</summary>
public interface IEntity
{
    string Id { get; }
}

/// <summary>Спільні атрибути осіб. Класи — прості контейнери даних для серіалізації.</summary>
public abstract class Person : IEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    [JsonIgnore]
    public abstract string Id { get; }
}

/// <summary>Студент (варіант 4).</summary>
public class Student : Person
{
    public int Course { get; set; }
    public string StudentId { get; set; }
    public bool ServedInArmy { get; set; }
    public string MilitaryId { get; set; }
    public int RecitedPoems { get; set; }

    public override string Id => StudentId;
}

public class FootballPlayer : Person
{
    public string License { get; set; }
    public string Team { get; set; }
    public int MatchesPlayed { get; set; }
    public int Goals { get; set; }

    public override string Id => License;
}

public class Lawyer : Person
{
    public string LicenseNumber { get; set; }
    public string Specialization { get; set; }
    public int CasesWon { get; set; }
    public int RecitedPoems { get; set; }

    public override string Id => LicenseNumber;
}
