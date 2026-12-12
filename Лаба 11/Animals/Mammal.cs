namespace Animals;

public class Mammal : Animal
{
    public int Weight { get; }
    public Animal BaseAnimal => new Animal(Name, Age);

    public Mammal(string name, int age, int weight) : base(name, age)
    {
        Weight = CheckRange(weight, 1, 10000);
    }

    public override string ToString()
    {
        return $"{base.ToString()}, масса {Weight} кг";
    }

    public override bool Equals(object? obj)
    {
        return obj is Mammal other && base.Equals(other) && Weight == other.Weight;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Weight);
    }
}
