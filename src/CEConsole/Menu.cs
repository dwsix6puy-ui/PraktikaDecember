using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1": CompanyMenu(); break;
                    case "2": EmployeeMenu(); break;
                    case "3": ViewData(); break;
                    case "4": ClearAllData(); break;
                    case "5": exit = true; break;
                    default: ViewUtils.PrintError("Нет такого пункта меню."); break;
                }
            }
            catch (Exception ex)
            {
                ViewUtils.PrintError(ex.Message);
                Console.ReadKey();
            }
        }
    }

    private void CompanyMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var name = ConsoleInput.ReadString("Введите название компании: ");
                    if (name == null) { ViewUtils.PrintError("Название не может быть пустым."); break; }
                    var newComp = _repo.AddCompany(name);
                    ViewUtils.PrintMessage($"Компания '{newComp?.Name}' создана с ID {newComp?.Id}");
                    Console.ReadKey();
                    break;
                case "2":
                    ViewUtils.PrintHeader("Список компаний");
                    var comps = _repo.GetCompanies();
                    if (!comps.Any()) ViewUtils.PrintMessage("Список пуст.");
                    else foreach (var c in comps) ViewUtils.PrintCompanyInfo(c);
                    Console.ReadKey();
                    break;
                case "3":
                    var updId = ConsoleInput.ReadInt("ID компании для обновления: ");
                    var compUpd = _repo.GetCompany(updId);
                    if (compUpd == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    var newName = ConsoleInput.ReadString("Новое название: ");
                    if (newName == null) break;
                    compUpd.Name = newName;
                    _repo.UpdateCompany(compUpd);
                    ViewUtils.PrintMessage("Обновлено.");
                    Console.ReadKey();
                    break;
                case "4":
                    var delId = ConsoleInput.ReadInt("ID компании для удаления: ");
                    var compDel = _repo.GetCompany(delId);
                    if (compDel == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    if (ConsoleInput.Confirm("Точно удалить компанию и всех её сотрудников? (y/n): "))
                    {
                        _repo.RemoveCompany(compDel);
                        ViewUtils.PrintMessage("Удалено.");
                    }
                    else ViewUtils.PrintMessage("Действие отменено.");
                    Console.ReadKey();
                    break;
                case "5": back = true; break;
            }
        }
    }

    private void EmployeeMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var cId = ConsoleInput.ReadInt("ID компании: ");
                    var comp = _repo.GetCompany(cId);
                    if (comp == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    var eName = ConsoleInput.ReadString("Имя сотрудника: ");
                    if (eName == null) break;
                    var newEmp = _repo.AddEmployee(eName, comp);
                    ViewUtils.PrintMessage($"Сотрудник '{newEmp?.Name}' добавлен.");
                    Console.ReadKey();
                    break;
                case "2":
                    var cIdList = ConsoleInput.ReadInt("ID компании: ");
                    var compList = _repo.GetCompany(cIdList);
                    if (compList == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    ViewUtils.PrintHeader($"Сотрудники {compList.Name}");
                    var emps = _repo.GetEmployees(compList);
                    if (!emps.Any()) ViewUtils.PrintMessage("Сотрудников нет.");
                    else foreach (var e in emps) ViewUtils.PrintEmployeeInfo(e);
                    Console.ReadKey();
                    break;
                case "3":
                    var cIdUpd = ConsoleInput.ReadInt("ID компании: ");
                    var compUpd = _repo.GetCompany(cIdUpd);
                    if (compUpd == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    var eIdUpd = ConsoleInput.ReadInt("ID сотрудника: ");
                    var empUpd = _repo.GetEmployee(eIdUpd, cIdUpd);
                    if (empUpd == null) { ViewUtils.PrintError("Сотрудник не найден."); break; }
                    var eNewName = ConsoleInput.ReadString("Новое имя: ");
                    if (eNewName == null) break;
                    empUpd.Name = eNewName;
                    _repo.UpdateEmployee(empUpd, compUpd);
                    ViewUtils.PrintMessage("Обновлено.");
                    Console.ReadKey();
                    break;
                case "4":
                    var cIdDel = ConsoleInput.ReadInt("ID компании: ");
                    var compDel = _repo.GetCompany(cIdDel);
                    if (compDel == null) { ViewUtils.PrintError("Компания не найдена."); break; }
                    var eIdDel = ConsoleInput.ReadInt("ID сотрудника: ");
                    var empDel = _repo.GetEmployee(eIdDel, cIdDel);
                    if (empDel == null) { ViewUtils.PrintError("Сотрудник не найден."); break; }
                    if (ConsoleInput.Confirm("Удалить сотрудника? (y/n): "))
                    {
                        _repo.RemoveEmployee(empDel, compDel);
                        ViewUtils.PrintMessage("Удалено.");
                    }
                    Console.ReadKey();
                    break;
                case "5": back = true; break;
            }
        }
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var comps = _repo.GetCompanies();
        Console.WriteLine($"Всего компаний: {comps.Count()}");
        ViewUtils.PrintSeparator();
        
        if (!comps.Any())
        {
            ViewUtils.PrintMessage("Данных нет.");
        }
        else
        {
            foreach (var c in comps)
            {
                ViewUtils.PrintCompanyInfo(c);
                foreach (var e in c.Employees)
                {
                    ViewUtils.PrintEmployeeInfo(e);
                }
            }
        }
        ViewUtils.PrintSeparator();
        Console.ReadKey();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? (y/n): "))
        {
            _repo.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные очищены.");
        }
        else
        {
            ViewUtils.PrintMessage("Отмена.");
        }
        Console.ReadKey();
    }
}