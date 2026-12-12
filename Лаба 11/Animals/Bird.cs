namespace Animals;

public class Bird : Animal
{
    public int Span { get; }

    public Bird(string name, int age, int span) : base(name, age)
    {
        Span = CheckRange(span, 1, 400);
    }

    public override string ToString()
    {
        return $"{base.ToString()}, размах крыльев {Span} см";
    }

    public override bool Equals(object? obj)
    {
        return obj is Bird other && base.Equals(other) && Span == other.Span;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Span);
    }
}
