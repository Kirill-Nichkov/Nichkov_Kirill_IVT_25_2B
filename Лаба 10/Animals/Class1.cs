using System;
using System.Collections.Generic;
using System.IO;

namespace Animals;

public interface IInit
{
    void Init();
    void RandomInit();
}

public static class Input
{
    public static string ReadName()
    {
        while (true)
        {
            var name = ReadLine("Имя:");
            if (!string.IsNullOrWhiteSpace(name))
                return name.Trim();

            Console.WriteLine("Введите имя.");
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(prompt), out var value)
                && value >= min && value <= max)
                return value;

            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    public static int CheckInt(int value, int min, int max)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(nameof(value));

        return value;
    }

    private static string ReadLine(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}

public class Animal : IInit, IComparable<Animal>, IComparable, ICloneable
{
    public const int MaxAge = 100;
    private static readonly string[] Names = ["Луна", "Кедр", "Дымка", "Туман"];

    private string name = "";
    private int age;

    public string Name
    {
        get => name;
        set => name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Имя не может быть пустым.", nameof(value))
            : value.Trim();
    }

    public int Age
    {
        get => age;
        set => age = Input.CheckInt(value, 0, MaxAge);
    }

    public string[] Notes { get; private set; } = ["Плановый осмотр"];

    public Animal() : this("Без имени", 0) { }

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public Animal(Animal other) : this(other.Name, other.Age)
    {
        Notes = (string[])other.Notes.Clone();
    }

    public void ShowBasic() => Console.WriteLine(GetInfo());

    public virtual void Show() => Console.WriteLine($"Животное: {GetInfo()}");

    public virtual void Init()
    {
        Name = Input.ReadName();
        Age = Input.ReadInt("Возраст:", 0, MaxAge);
    }

    public virtual void RandomInit()
    {
        Name = Names[Random.Shared.Next(Names.Length)];
        Age = Random.Shared.Next(0, 21);
    }

    public override bool Equals(object? obj)
    {
        return obj is Animal other && GetType() == other.GetType()
            && Name == other.Name && Age == other.Age
            && Notes[0] == other.Notes[0] && GetData() == other.GetData();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Name, Age, Notes[0], GetData());
    }

    public int CompareTo(Animal? other)
    {
        return other is null ? 1 : StringComparer.OrdinalIgnoreCase.Compare(Name, other.Name);
    }

    int IComparable.CompareTo(object? obj)
    {
        if (obj is null || obj is Animal)
            return CompareTo(obj as Animal);

        throw new ArgumentException("Ожидается животное.", nameof(obj));
    }

    public Animal ShallowCopy() => (Animal)MemberwiseClone();

    public object Clone()
    {
        var clone = ShallowCopy();
        clone.Notes = (string[])Notes.Clone();
        return clone;
    }

    protected string GetInfo() => $"{Name}, возраст {Age}";

    protected virtual (int Weight, int Herd, int Span) GetData() => (0, 0, 0);
}

public class Mammal : Animal
{
    private int weight;

    public int Weight
    {
        get => weight;
        set => weight = Input.CheckInt(value, 1, 10000);
    }

    public Mammal() : this("Без имени", 0, 1) { }

    public Mammal(string name, int age, int weight) : base(name, age)
    {
        Weight = weight;
    }

    public Mammal(Mammal other) : base(other)
    {
        Weight = other.Weight;
    }

    public override void Show() => Console.WriteLine($"Млекопитающее: {GetInfo()}, {Weight} кг");

    public override void Init()
    {
        base.Init();
        Weight = Input.ReadInt("Масса в кг:", 1, 10000);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Weight = Random.Shared.Next(1, 501);
    }

    protected override (int Weight, int Herd, int Span) GetData() => (Weight, 0, 0);
}

public sealed class Ungulate : Mammal
{
    private int herd;

    public int Herd
    {
        get => herd;
        set => herd = Input.CheckInt(value, 1, 1000);
    }

    public Ungulate() : this("Без имени", 0, 50, 1) { }

    public Ungulate(string name, int age, int weight, int herd) : base(name, age, weight)
    {
        Herd = herd;
    }

    public Ungulate(Ungulate other) : base(other)
    {
        Herd = other.Herd;
    }

    public override void Show()
    {
        Console.WriteLine($"Парнокопытное: {GetInfo()}, {Weight} кг, стадо {Herd}");
    }

    public override void Init()
    {
        base.Init();
        Herd = Input.ReadInt("Размер стада:", 1, 1000);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Herd = Random.Shared.Next(1, 51);
    }

    protected override (int Weight, int Herd, int Span) GetData() => (Weight, Herd, 0);
}

public sealed class Bird : Animal
{
    public const int MaxSpan = 400;
    private int span;

    public int Span
    {
        get => span;
        set => span = Input.CheckInt(value, 1, MaxSpan);
    }

    public Bird() : this("Без имени", 0, 30) { }

    public Bird(string name, int age, int span) : base(name, age)
    {
        Span = span;
    }

    public Bird(Bird other) : base(other)
    {
        Span = other.Span;
    }

    public override void Show()
    {
        Console.WriteLine($"Птица: {GetInfo()}, размах крыльев {Span} см");
    }

    public override void Init()
    {
        base.Init();
        Span = Input.ReadInt("Размах крыльев в см:", 1, MaxSpan);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Span = Random.Shared.Next(15, 281);
    }

    protected override (int Weight, int Herd, int Span) GetData() => (0, 0, Span);
}

public sealed class Enclosure : IInit
{
    public int Number { get; private set; } = 1;

    public void Init() => Number = Input.ReadInt("Номер вольера:", 1, 100);

    public void RandomInit() => Number = Random.Shared.Next(1, 101);

    public override string ToString() => $"Вольер № {Number}";
}

public sealed class AgeComparer : IComparer<Animal>
{
    public int Compare(Animal? first, Animal? second)
    {
        return Nullable.Compare(first?.Age, second?.Age);
    }
}

public static class Queries
{
    public static int CountMammals(Animal[] animals, int age)
    {
        var count = 0;
        foreach (var animal in animals)
        {
            if (animal is Mammal && animal.Age >= age)
                count++;
        }

        return count;
    }

    public static List<string> FindBirds(Animal[] animals, int span)
    {
        var names = new List<string>();
        foreach (var animal in animals)
        {
            var bird = animal as Bird;
            if (bird is not null && bird.Span >= span)
                names.Add(bird.Name);
        }

        return names;
    }

    public static double? GetAverageWeight(Animal[] animals)
    {
        var sum = 0.0;
        var count = 0;
        foreach (var animal in animals)
        {
            if (animal.GetType() == typeof(Ungulate))
            {
                sum += ((Ungulate)animal).Weight;
                count++;
            }
        }

        return count == 0 ? null : sum / count;
    }

    public static int FindAge(Animal[] animals, int age, AgeComparer comparer)
    {
        var sample = new Animal { Age = age };
        var left = 0;
        var right = animals.Length - 1;

        // Массив отсортирован по возрасту тем же компаратором.
        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var order = comparer.Compare(animals[mid], sample);

            if (order == 0)
                return mid;
            if (order < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}