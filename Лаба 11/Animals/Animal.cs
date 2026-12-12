namespace Animals;

public class Animal
{
    public string Name { get; }
    public int Age { get; }

    public Animal(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Введите имя животного.", nameof(name));

        Name = name.Trim();
        Age = CheckRange(age, 0, 100);
    }

    protected static int CheckRange(int value, int min, int max)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(nameof(value));

        return value;
    }

    public Animal Copy()
    {
        // У животных только числа и строка. Их можно безопасно копировать по полям.
        return (Animal)MemberwiseClone();
    }

    public override string ToString()
    {
        return $"{Name}, возраст {Age}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Animal other && GetType() == other.GetType()
            && Name == other.Name && Age == other.Age;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Age);
    }
}
