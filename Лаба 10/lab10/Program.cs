using Animals;
using System;
using System.IO;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        var bird = new Bird();
        Animal[] animals = [new Animal(), new Mammal(), new Ungulate(), bird];

        foreach (var animal in animals)
            animal.RandomInit();

        Console.WriteLine("Обычный вывод:");
        foreach (var animal in animals)
            animal.ShowBasic();

        Console.WriteLine("\nВиртуальный вывод:");
        ShowAnimals(animals);

        try
        {
            ShowQueries(animals);
            ShowSort(animals);
            ShowInit();
            ShowCopies(bird);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static void ShowQueries(Animal[] animals)
    {
        var age = Input.ReadInt("\nМинимальный возраст:", 0, Animal.MaxAge);
        Console.WriteLine($"Млекопитающих: {Queries.CountMammals(animals, age)}");

        var span = Input.ReadInt("Минимальный размах крыльев:", 1, Bird.MaxSpan);
        var names = Queries.FindBirds(animals, span);
        Console.WriteLine(names.Count == 0
            ? "Подходящих птиц нет."
            : $"Птицы: {string.Join(", ", names)}");

        var average = Queries.GetAverageWeight(animals);
        Console.WriteLine(average.HasValue
            ? $"Средняя масса парнокопытных: {average:0.##} кг"
            : "Парнокопытных нет.");
    }

    private static void ShowSort(Animal[] animals)
    {
        Array.Sort(animals);
        Console.WriteLine("\nСортировка по имени:");
        ShowAnimals(animals);

        var comparer = new AgeComparer();
        Array.Sort(animals, comparer);
        Console.WriteLine("\nСортировка по возрасту:");
        ShowAnimals(animals);

        var age = Input.ReadInt("Введите возраст для поиска:", 0, Animal.MaxAge);
        var index = Queries.FindAge(animals, age, comparer);
        if (index >= 0)
            animals[index].Show();
        else
            Console.WriteLine("Совпадений нет.");
    }

    private static void ShowInit()
    {
        IInit pen = new Enclosure();
        IInit[] items = [new Animal(), new Mammal(), new Ungulate(), new Bird(), pen];

        Console.WriteLine("\nСлучайная инициализация через IInit:");
        foreach (var item in items)
        {
            item.RandomInit();
            if (item is Animal animal)
                animal.Show();
            else
                Console.WriteLine(item);
        }

        pen.Init();
        Console.WriteLine(pen);
    }

    private static void ShowCopies(Animal animal)
    {
        var copy = animal.ShallowCopy();
        ICloneable item = animal;
        var clone = (Animal)item.Clone();

        Console.WriteLine($"\nКлон равен оригиналу: {animal.Equals(clone)}");
        animal.Notes[0] = "Новая заметка";

        Console.WriteLine($"Оригинал: {animal.Notes[0]}");
        Console.WriteLine($"Поверхностная копия: {copy.Notes[0]}");
        Console.WriteLine($"Глубокая копия: {clone.Notes[0]}");
    }

    private static void ShowAnimals(Animal[] animals)
    {
        foreach (var animal in animals)
            animal.Show();
    }
}