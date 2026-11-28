using System.Text;
using Lab3_3.BLL.Services;

namespace Lab3_3.PL.Menus;

/// <summary>Головне меню — рівень представлення (PL).</summary>
public sealed class Menu
{
    public void MainMenu()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var factory = new ServiceFactory(Path.Combine(AppContext.BaseDirectory, "data"));
        IEntityMenu[] menus =
        {
            new StudentMenu(factory.CreateStudentService()),
            new FootballPlayerMenu(factory.CreateFootballPlayerService()),
            new LawyerMenu(factory.CreateLawyerService())
        };

        while (true)
        {
            Console.WriteLine("\n========== Лабораторна 3.3, частина 2 (варіант 4) ==========");
            for (int i = 0; i < menus.Length; i++)
                Console.WriteLine($"{i + 1}. {menus[i].Title}");
            Console.WriteLine("0. Вихід");

            string choice = ConsoleInput.ReadString("Ваш вибір: ");
            if (choice == "0")
                return;

            if (int.TryParse(choice, out int index) && index >= 1 && index <= menus.Length)
                menus[index - 1].Show();
            else
                ConsoleInput.WriteColored("Невідомий пункт меню.", ConsoleColor.Yellow);
        }
    }
}
