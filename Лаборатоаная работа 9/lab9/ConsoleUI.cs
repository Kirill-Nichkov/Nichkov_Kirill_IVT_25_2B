using System;

public static class ConsoleUI
{
    public static int ReadInteger(string message, int minValue = int.MinValue, int maxValue = int.MaxValue)
    {
        var isValid = false;
        var result = 0;

        while (!isValid)
        {
            Console.Write(message);
            var input = Console.ReadLine();

            if (int.TryParse(input, out result) && result >= minValue && result <= maxValue)
            {
                isValid = true;
            }
            else
            {
                Console.WriteLine($"Ошибка ввода! Введите целое число в диапазоне от {minValue} до {maxValue}.");
            }
        }

        return result;
    }

    public static Money ReadMoney()
    {
        var rubles = ReadInteger("  Введите рубли: ", 0, 1000000000);
        var kopeks = ReadInteger("  Введите копейки: ", 0, 99);
        return new Money(rubles, kopeks);
    }

    public static Money[] ReadMoneyArray(int size)
    {
        var items = new Money[size];
        for (var i = 0; i < size; i++)
        {
            Console.WriteLine($"Элемент [{i}]:");
            items[i] = ReadMoney();
        }

        return items;
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintEmptyLine()
    {
        Console.WriteLine();
    }
}
