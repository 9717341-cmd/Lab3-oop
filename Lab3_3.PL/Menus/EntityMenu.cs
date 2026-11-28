using Lab3_3.BLL.Exceptions;
using Lab3_3.BLL.Services;
using Lab3_3.DAL.Entities;

namespace Lab3_3.PL.Menus;

public interface IEntityMenu
{
    string Title { get; }
    void Show();
}

/// <summary>
/// Спільне підменю для будь-якої сутності: перегляд, додавання, видалення, пошук.
/// Нащадки описують лише введення/виведення полів і додаткові пункти.
/// Тут же перехоплюються винятки BLL — не в місці їх генерації.
/// </summary>
public abstract class EntityMenu<T> : IEntityMenu where T : Person
{
    protected EntityMenu(EntityService<T> service)
    {
        Service = service;
    }

    public abstract string Title { get; }

    protected EntityService<T> Service { get; }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine($"\n----- {Title} -----");
            Console.WriteLine("1. Показати всіх");
            Console.WriteLine("2. Додати");
            Console.WriteLine("3. Видалити за ідентифікатором");
            Console.WriteLine("4. Пошук за прізвищем");
            Console.WriteLine("5. Пошук за ідентифікатором");
            PrintExtraItems();
            Console.WriteLine("0. Назад");

            string choice = ConsoleInput.ReadString("Ваш вибір: ");
            if (choice == "0")
                return;

            try
            {
                if (!HandleCommon(choice) && !HandleExtra(choice))
                    ConsoleInput.WriteColored("Невідомий пункт меню.", ConsoleColor.Yellow);
            }
            catch (ValidationException ex)
            {
                ConsoleInput.WriteColored($"Помилка даних ({ex.PropertyName}): {ex.Message}", ConsoleColor.Red);
            }
            catch (BllException ex)
            {
                ConsoleInput.WriteColored($"Помилка: {ex.Message}", ConsoleColor.Red);
            }
        }
    }

    protected abstract T ReadEntity();

    protected abstract void PrintDetails(T entity);

    protected virtual void PrintExtraItems()
    {
    }

    protected virtual bool HandleExtra(string choice) => false;

    protected void PrintList(List<T> entities)
    {
        if (entities.Count == 0)
        {
            Console.WriteLine("(записів немає)");
            return;
        }

        foreach (T entity in entities)
            Print(entity);
    }

    protected void Print(T entity)
    {
        Console.WriteLine($"[{entity.Id}] {entity.LastName} {entity.FirstName}");
        PrintDetails(entity);
    }

    private bool HandleCommon(string choice)
    {
        switch (choice)
        {
            case "1":
                PrintList(Service.GetAll());
                return true;
            case "2":
                Service.Add(ReadEntity());
                ConsoleInput.WriteColored("Додано та збережено у файл.", ConsoleColor.Green);
                return true;
            case "3":
                Service.Remove(ConsoleInput.ReadString("Ідентифікатор: "));
                ConsoleInput.WriteColored("Видалено.", ConsoleColor.Green);
                return true;
            case "4":
                PrintList(Service.FindByLastName(ConsoleInput.ReadString("Прізвище: ")));
                return true;
            case "5":
                Print(Service.GetById(ConsoleInput.ReadString("Ідентифікатор: ")));
                return true;
            default:
                return false;
        }
    }
}
