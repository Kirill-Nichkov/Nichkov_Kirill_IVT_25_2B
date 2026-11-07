using System;

public class MoneyArray
{
    private static readonly Random random = new Random();
    private static int count = 0;

    private Money[] items;

    public static int Count => count;

    public int Length => items.Length;

    public Money this[int index]
    {
        get
        {
            CheckIndex(index);
            return items[index];
        }
        set
        {
            CheckIndex(index);
            items[index] = value;
        }
    }

    public MoneyArray()
    {
        items = new Money[0];
        count++;
    }

    public MoneyArray(int size)
    {
        if (size < 0)
        {
            size = 0;
        }

        items = new Money[size];
        for (var i = 0; i < size; i++)
        {
            items[i] = new Money(random.Next(0, 100), random.Next(0, 100));
        }

        count++;
    }

    public MoneyArray(Money[] sourceItems)
    {
        if (sourceItems == null)
        {
            items = new Money[0];
        }
        else
        {
            items = new Money[sourceItems.Length];
            for (var i = 0; i < sourceItems.Length; i++)
            {
                items[i] = sourceItems[i];
            }
        }

        count++;
    }

    public static void ResetCount()
    {
        count = 0;
    }

    public string GetElementsInfo()
    {
        if (items.Length == 0)
        {
            return "Массив пуст.";
        }

        var text = "";
        for (var i = 0; i < items.Length; i++)
        {
            text += $"[{i}] = {items[i]}\n";
        }

        return text.TrimEnd();
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= items.Length)
        {
            throw new ArgumentException("Индекс выходит за пределы массива.");
        }
    }
}
