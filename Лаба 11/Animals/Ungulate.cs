namespace Animals;

public class Ungulate : Mammal
{
    public int Herd { get; }

    public Ungulate(string name, int age, int weight, int herd) : base(name, age, weight)
    {
        Herd = CheckRange(herd, 1, 1000);
    }

    public override string ToString()
    {
        return $"{base.ToString()}, стадо {Herd}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Ungulate other && base.Equals(other) && Herd == other.Herd;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Herd);
    }
}
