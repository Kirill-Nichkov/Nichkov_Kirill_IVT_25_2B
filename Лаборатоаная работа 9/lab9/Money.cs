using System;

public class Money
{
    private static int count = 0;

    private int rubles;
    private int kopeks;

    public static int Count => count;

    public int Rubles
    {
        get => rubles;
        set
        {
            if (value < 0)
            {
                rubles = 0;
                return;
            }

            rubles = value;
        }
    }

    public int Kopeks
    {
        get => kopeks;
        set
        {
            if (value < 0)
            {
                kopeks = 0;
                return;
            }

            if (value > 99)
            {
                kopeks = 99;
                return;
            }

            kopeks = value;
        }
    }

    public Money() : this(0, 0)
    {
    }

    public Money(int rubles, int kopeks)
    {
        var totalKopeks = rubles * 100 + kopeks;
        if (totalKopeks < 0)
        {
            totalKopeks = 0;
        }

        Rubles = totalKopeks / 100;
        Kopeks = totalKopeks % 100;
        count++;
    }

    public static void ResetCount()
    {
        count = 0;
    }

    public static Money CreateFromKopeks(int totalKopeks)
    {
        return new Money(0, totalKopeks);
    }

    public static Money SubtractKopeks(Money money, int kopeksToSubtract)
    {
        var totalKopeks = money.GetTotalKopeks() - kopeksToSubtract;
        if (totalKopeks < 0)
        {
            totalKopeks = 0;
        }

        return CreateFromKopeks(totalKopeks);
    }

    public Money SubtractKopeks(int kopeksToSubtract)
    {
        return SubtractKopeks(this, kopeksToSubtract);
    }

    public Money AddKopeks(int addedKopeks)
    {
        return CreateFromKopeks(GetTotalKopeks() + addedKopeks);
    }

    public int GetTotalKopeks()
    {
        return rubles * 100 + kopeks;
    }

    public override string ToString()
    {
        return $"{rubles} руб. {kopeks:D2} коп.";
    }

    public override bool Equals(object obj)
    {
        if (obj is Money other)
        {
            return rubles == other.rubles && kopeks == other.kopeks;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return rubles.GetHashCode() ^ kopeks.GetHashCode();
    }

    public static Money operator ++(Money money)
    {
        return money.AddKopeks(1);
    }

    public static Money operator --(Money money)
    {
        return money.SubtractKopeks(1);
    }

    public static explicit operator int(Money money)
    {
        return money.Rubles;
    }

    public static implicit operator bool(Money money)
    {
        return money.GetTotalKopeks() != 0;
    }

    public static Money operator -(Money money, int addedKopeks)
    {
        return money.AddKopeks(addedKopeks);
    }

    public static Money operator -(int addedKopeks, Money money)
    {
        return money - addedKopeks;
    }

    public static Money operator -(Money firstMoney, Money secondMoney)
    {
        var totalKopeks = firstMoney.GetTotalKopeks() - secondMoney.GetTotalKopeks();
        if (totalKopeks < 0)
        {
            totalKopeks = 0;
        }

        return CreateFromKopeks(totalKopeks);
    }

    public static Money operator +(Money firstMoney, Money secondMoney)
    {
        return CreateFromKopeks(firstMoney.GetTotalKopeks() + secondMoney.GetTotalKopeks());
    }

    public static Money operator /(Money money, int divisor)
    {
        if (divisor <= 0)
        {
            throw new ArgumentException("Делитель должен быть строго больше нуля.");
        }

        return CreateFromKopeks(money.GetTotalKopeks() / divisor);
    }

    public static bool operator ==(Money firstMoney, Money secondMoney)
    {
        if (ReferenceEquals(firstMoney, secondMoney))
        {
            return true;
        }

        if (ReferenceEquals(firstMoney, null) || ReferenceEquals(secondMoney, null))
        {
            return false;
        }

        return firstMoney.Equals(secondMoney);
    }

    public static bool operator !=(Money firstMoney, Money secondMoney)
    {
        return !(firstMoney == secondMoney);
    }
}
