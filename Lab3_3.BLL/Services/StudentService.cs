using Lab3_3.BLL.Exceptions;
using Lab3_3.BLL.Validation;
using Lab3_3.DAL;
using Lab3_3.DAL.Entities;

namespace Lab3_3.BLL.Services;

/// <summary>Операції зі студентами за варіантом 4.</summary>
public sealed class StudentService : EntityService<Student>
{
    public const int TargetCourse = 5;

    public StudentService(EntityContext<Student> context)
        : base(context, new StudentValidator(), "Студента")
    {
    }

    /// <summary>Студенти 5-го курсу, які служили в армії (дані читаються з файлу).</summary>
    public List<Student> GetArmyVeteransOfFifthCourse() =>
        GetAll().FindAll(s => s.Course == TargetCourse && s.ServedInArmy);

    public int CountArmyVeteransOfFifthCourse() => GetArmyVeteransOfFifthCourse().Count;

    public Student TransferToNextCourse(string studentId)
    {
        Student student = GetById(studentId);
        if (student.Course >= StudentValidator.MaxCourse)
            throw new BusinessRuleException($"Студент {student.LastName} уже на останньому ({StudentValidator.MaxCourse}-му) курсі.");

        student.Course++;
        Update(student);
        return student;
    }

    /// <summary>Уміння «Декламувати вірші».</summary>
    public Student RecitePoem(string studentId, string poemTitle)
    {
        if (string.IsNullOrWhiteSpace(poemTitle))
            throw new ValidationException(nameof(poemTitle), "Назва вірша не може бути порожньою.");

        Student student = GetById(studentId);
        student.RecitedPoems++;
        Update(student);
        return student;
    }
}
