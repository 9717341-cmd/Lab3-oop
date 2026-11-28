using Lab3_3.BLL.Services;
using Lab3_3.DAL.Entities;

namespace Lab3_3.PL.Menus;

public sealed class StudentMenu : EntityMenu<Student>
{
    private readonly StudentService _studentService;

    public StudentMenu(StudentService service) : base(service)
    {
        _studentService = service;
    }

    public override string Title => "Студенти";

    protected override Student ReadEntity()
    {
        var student = new Student
        {
            FirstName = ConsoleInput.ReadString("Ім'я: "),
            LastName = ConsoleInput.ReadString("Прізвище: "),
            Course = ConsoleInput.ReadInt("Курс (1-6): "),
            StudentId = ConsoleInput.ReadString("Студентський квиток (KB123456): "),
            ServedInArmy = ConsoleInput.ReadYesNo("Служив в армії? (y/n): ")
        };

        if (student.ServedInArmy)
            student.MilitaryId = ConsoleInput.ReadString("Військовий квиток (АА123456): ");

        return student;
    }

    protected override void PrintDetails(Student s)
    {
        string service = s.ServedInArmy ? "так, квиток " + s.MilitaryId : "ні";
        Console.WriteLine($"    Курс: {s.Course}; служба в армії: {service}; прочитано віршів: {s.RecitedPoems}");
    }

    protected override void PrintExtraItems()
    {
        Console.WriteLine("6. Студенти 5-го курсу, які служили в армії");
        Console.WriteLine("7. Перевести на наступний курс");
        Console.WriteLine("8. Продекламувати вірш");
    }

    protected override bool HandleExtra(string choice)
    {
        switch (choice)
        {
            case "6":
                List<Student> veterans = _studentService.GetArmyVeteransOfFifthCourse();
                Console.WriteLine($"Кількість: {veterans.Count}");
                PrintList(veterans);
                return true;
            case "7":
                Print(_studentService.TransferToNextCourse(ConsoleInput.ReadString("Студентський квиток: ")));
                return true;
            case "8":
                string id = ConsoleInput.ReadString("Студентський квиток: ");
                string poem = ConsoleInput.ReadString("Назва вірша: ");
                Student student = _studentService.RecitePoem(id, poem);
                Console.WriteLine($"{student.FirstName} продекламував(ла) «{poem}».");
                return true;
            default:
                return false;
        }
    }
}

public sealed class FootballPlayerMenu : EntityMenu<FootballPlayer>
{
    public FootballPlayerMenu(EntityService<FootballPlayer> service) : base(service)
    {
    }

    public override string Title => "Футболісти";

    protected override FootballPlayer ReadEntity() => new()
    {
        FirstName = ConsoleInput.ReadString("Ім'я: "),
        LastName = ConsoleInput.ReadString("Прізвище: "),
        License = ConsoleInput.ReadString("Ліцензія (FP-123456): "),
        Team = ConsoleInput.ReadOptional("Команда (Enter — пропустити): "),
        MatchesPlayed = ConsoleInput.ReadInt("Зіграно матчів: "),
        Goals = ConsoleInput.ReadInt("Забито голів: ")
    };

    protected override void PrintDetails(FootballPlayer p) =>
        Console.WriteLine($"    Команда: {p.Team ?? "—"}; матчів: {p.MatchesPlayed}; голів: {p.Goals}");
}

public sealed class LawyerMenu : EntityMenu<Lawyer>
{
    public LawyerMenu(EntityService<Lawyer> service) : base(service)
    {
    }

    public override string Title => "Юристи";

    protected override Lawyer ReadEntity() => new()
    {
        FirstName = ConsoleInput.ReadString("Ім'я: "),
        LastName = ConsoleInput.ReadString("Прізвище: "),
        LicenseNumber = ConsoleInput.ReadString("Свідоцтво (UA12345): "),
        Specialization = ConsoleInput.ReadOptional("Спеціалізація (Enter — пропустити): "),
        CasesWon = ConsoleInput.ReadInt("Виграно справ: ")
    };

    protected override void PrintDetails(Lawyer l) =>
        Console.WriteLine($"    Спеціалізація: {l.Specialization ?? "—"}; виграно справ: {l.CasesWon}");
}
