using System.Text.RegularExpressions;
using Lab3_3.BLL.Exceptions;
using Lab3_3.DAL.Entities;

namespace Lab3_3.BLL.Validation;

public interface IValidator<in T>
{
    /// <summary>Кидає ValidationException, якщо дані некоректні.</summary>
    void Validate(T entity);
}

/// <summary>Регулярні вирази та спільні перевірки.</summary>
public static class Rules
{
    private const string Upper = "A-ZА-ЯІЇЄҐ";
    private const string Lower = "a-zа-яіїєґ'’";

    public static readonly Regex Name = new($"^[{Upper}][{Lower}]+(-[{Upper}][{Lower}]+)?$");
    public static readonly Regex StudentId = new(@"^[A-Z]{2}\d{6}$");
    public static readonly Regex MilitaryId = new($"^[{Upper}]{{2}}\\d{{6}}$");
    public static readonly Regex PlayerLicense = new(@"^FP-\d{6}$");
    public static readonly Regex LawyerLicense = new(@"^UA\d{5}$");
    public static readonly Regex Text = new($"^[{Upper}{Lower}0-9\\- ]{{2,40}}$");

    public static void Match(Regex regex, string value, string property, string message)
    {
        if (value == null || !regex.IsMatch(value))
            throw new ValidationException(property, $"{message} Отримано: \"{value}\".");
    }

    public static void Range(int value, int min, int max, string property, string message)
    {
        if (value < min || value > max)
            throw new ValidationException(property, message);
    }

    public static void ValidatePerson(Person person)
    {
        if (person == null)
            throw new ValidationException(nameof(person), "Дані не задано.");

        Match(Name, person.FirstName, nameof(person.FirstName), "Некоректне ім'я.");
        Match(Name, person.LastName, nameof(person.LastName), "Некоректне прізвище.");
    }
}

public sealed class StudentValidator : IValidator<Student>
{
    public const int MinCourse = 1;
    public const int MaxCourse = 6;

    public void Validate(Student s)
    {
        Rules.ValidatePerson(s);
        Rules.Range(s.Course, MinCourse, MaxCourse, nameof(s.Course), $"Курс має бути від {MinCourse} до {MaxCourse}.");
        Rules.Match(Rules.StudentId, s.StudentId, nameof(s.StudentId), "Студентський квиток має формат KB123456.");
        Rules.Range(s.RecitedPoems, 0, int.MaxValue, nameof(s.RecitedPoems), "Кількість віршів не може бути від'ємною.");

        if (s.ServedInArmy)
            Rules.Match(Rules.MilitaryId, s.MilitaryId, nameof(s.MilitaryId), "Військовий квиток має формат АА123456.");
        else if (!string.IsNullOrEmpty(s.MilitaryId))
            throw new ValidationException(nameof(s.MilitaryId), "Військовий квиток вказується лише для тих, хто служив.");
    }
}

public sealed class FootballPlayerValidator : IValidator<FootballPlayer>
{
    public void Validate(FootballPlayer p)
    {
        Rules.ValidatePerson(p);
        Rules.Match(Rules.PlayerLicense, p.License, nameof(p.License), "Ліцензія гравця має формат FP-123456.");
        if (!string.IsNullOrEmpty(p.Team))
            Rules.Match(Rules.Text, p.Team, nameof(p.Team), "Некоректна назва команди.");
        Rules.Range(p.MatchesPlayed, 0, int.MaxValue, nameof(p.MatchesPlayed), "Кількість матчів не може бути від'ємною.");
        Rules.Range(p.Goals, 0, int.MaxValue, nameof(p.Goals), "Кількість голів не може бути від'ємною.");
    }
}

public sealed class LawyerValidator : IValidator<Lawyer>
{
    public void Validate(Lawyer l)
    {
        Rules.ValidatePerson(l);
        Rules.Match(Rules.LawyerLicense, l.LicenseNumber, nameof(l.LicenseNumber), "Свідоцтво адвоката має формат UA12345.");
        if (!string.IsNullOrEmpty(l.Specialization))
            Rules.Match(Rules.Text, l.Specialization, nameof(l.Specialization), "Некоректна спеціалізація.");
        Rules.Range(l.CasesWon, 0, int.MaxValue, nameof(l.CasesWon), "Кількість справ не може бути від'ємною.");
    }
}
