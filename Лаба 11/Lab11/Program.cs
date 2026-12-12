using System.Text;
using Animals;

namespace Lab11;

public static class Program
{
    public static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Run();
    }

    public static void Run()
    {
        var first = CreateCatalog(false);
        var second = CreateCatalog(true);
        var experiment = new TestCollections();

        try
        {
            while (true)
            {
                Console.WriteLine("\n1 — SortedList, 2 — SortedDictionary, 3 — сравнение поиска, 0 — выход");
                switch (ReadNumber("Ваш выбор", 0, 3))
                {
                    case 0: return;
                    case 1: RunCatalog(first); break;
                    case 2: RunCatalog(second); break;
                    case 3: RunExperiment(experiment); break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static AnimalCatalog CreateCatalog(bool isGeneric)
    {
        var catalog = new AnimalCatalog(isGeneric);
        catalog.Add(new Mammal("Лев", 5, 150));
        catalog.Add(new Bird("Сова", 2, 80));
        catalog.Add(new Ungulate("Зубр", 7, 400, 4));
        catalog.Add(new Animal("Барс", 3));
        catalog.Add(new Ungulate("Лань", 4, 100, 7));
        return catalog;
    }

    private static void RunCatalog(AnimalCatalog catalog)
    {
        AnimalCatalog? copy = null;
        while (true)
        {
            Console.WriteLine("\n1 — список, 2 — добавить, 3 — удалить, 4 — найти по имени");
            Console.WriteLine("5 — три запроса, 6 — создать копию, 7 — показать копию, 0 — назад");
            switch (ReadNumber("Ваш выбор", 0, 7))
            {
                case 0: return;
                case 1: PrintAnimals(catalog.GetAnimals()); break;
                case 2:
                    var animal = ReadAnimal();
                    Console.WriteLine(catalog.Add(animal) ? "Добавлено." : "Имя уже занято.");
                    break;
                case 3:
                    Console.WriteLine(catalog.Remove(ReadName()) ? "Удалено." : "Имя не найдено.");
                    break;
                case 4:
                    var found = catalog.Find(ReadName());
                    Console.WriteLine(found?.ToString() ?? "Имя не найдено.");
                    break;
                case 5: ShowQueries(catalog); break;
                case 6:
                    copy = catalog.Copy();
                    Console.WriteLine("Копия создана.");
                    break;
                case 7:
                    if (copy == null)
                        Console.WriteLine("Сначала создайте копию.");
                    else
                        PrintAnimals(copy.GetAnimals());
                    break;
            }
        }
    }

    private static void ShowQueries(AnimalCatalog catalog)
    {
        var age = ReadNumber("Минимальный возраст млекопитающего", 0, 100);
        Console.WriteLine($"Млекопитающих: {catalog.CountMammals(age)}");
        var span = ReadNumber("Минимальный размах крыльев, см", 1, 400);
        Console.WriteLine("Подходящие птицы:");
        PrintAnimals(catalog.FindBirds(span));
        var average = catalog.GetAverageWeight();
        if (average.HasValue)
            Console.WriteLine($"Средняя масса парнокопытных: {average:0.##} кг");
        else
            Console.WriteLine("Парнокопытных нет.");
    }

    private static void PrintAnimals(IEnumerable<Animal> animals)
    {
        var isEmpty = true;
        foreach (var animal in animals)
        {
            Console.WriteLine(animal);
            isEmpty = false;
        }
        if (isEmpty)
            Console.WriteLine("Список пуст.");
    }

    private static void RunExperiment(TestCollections experiment)
    {
        while (true)
        {
            Console.WriteLine("\n1 — измерить поиск, 2 — добавить млекопитающее, 3 — удалить, 0 — назад");
            switch (ReadNumber("Ваш выбор", 0, 3))
            {
                case 0: return;
                case 1: experiment.ShowSearchTimes(Console.Out); break;
                case 2:
                    var mammal = new Mammal(ReadName(), ReadAge(), ReadWeight());
                    Console.WriteLine(experiment.Add(mammal) ? "Добавлено." : "Ключ уже занят.");
                    break;
                case 3:
                    var key = new Animal(ReadName(), ReadAge());
                    Console.WriteLine(experiment.Remove(key) ? "Удалено." : "Ключ не найден.");
                    break;
            }
        }
    }

    private static Animal ReadAnimal()
    {
        Console.WriteLine("1 — животное, 2 — млекопитающее, 3 — парнокопытное, 4 — птица");
        var type = ReadNumber("Тип", 1, 4);
        var name = ReadName();
        var age = ReadAge();
        switch (type)
        {
            case 2: return new Mammal(name, age, ReadWeight());
            case 3: return new Ungulate(name, age, ReadWeight(), ReadNumber("Размер стада", 1, 1000));
            case 4: return new Bird(name, age, ReadNumber("Размах крыльев, см", 1, 400));
            default: return new Animal(name, age);
        }
    }

    private static int ReadAge() => ReadNumber("Возраст", 0, 100);

    private static int ReadWeight() => ReadNumber("Масса, кг", 1, 10000);

    private static string ReadName()
    {
        while (true)
        {
            Console.WriteLine("Имя:");
            var name = ReadLine().Trim();
            if (name.Length > 0)
                return name;

            Console.WriteLine("Введите непустое имя.");
        }
    }

    private static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            Console.WriteLine($"{prompt} ({min}–{max}):");
            if (int.TryParse(ReadLine(), out var number) && number >= min && number <= max)
                return number;

            Console.WriteLine("Введите целое число в указанном диапазоне.");
        }
    }

    private static string ReadLine()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}
