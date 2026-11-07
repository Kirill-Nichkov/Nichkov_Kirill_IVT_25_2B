using System;
using System.Text;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        RunPart1();
        RunPart2();
        RunPart3();

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage($"Всего создано объектов Money: {Money.Count}");
        ConsoleUI.PrintMessage($"Всего создано объектов MoneyArray: {MoneyArray.Count}");
    }

    public static Money CalculateAverage(MoneyArray moneyArray)
    {
        if (moneyArray == null || moneyArray.Length == 0)
        {
            return new Money(0, 0);
        }

        var sum = new Money(0, 0);
        for (var i = 0; i < moneyArray.Length; i++)
        {
            sum = sum + moneyArray[i];
        }

        return sum / moneyArray.Length;
    }

    private static void RunPart1()
    {
        var firstMoney = new Money(10, 50);
        var secondMoney = new Money(5, 5);
        var thirdMoney = new Money();

        ConsoleUI.PrintMessage($"Объект firstMoney: {firstMoney} (рублей = {firstMoney.Rubles}, копеек = {firstMoney.Kopeks})");
        ConsoleUI.PrintMessage($"Объект secondMoney: {secondMoney} (рублей = {secondMoney.Rubles}, копеек = {secondMoney.Kopeks})");
        ConsoleUI.PrintMessage($"Объект thirdMoney (по умолчанию): {thirdMoney} (рублей = {thirdMoney.Rubles}, копеек = {thirdMoney.Kopeks})");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("Демонстрация вычитания копеек:");

        var staticResult = Money.SubtractKopeks(firstMoney, 70);
        ConsoleUI.PrintMessage($"1) Статическая функция Money.SubtractKopeks(firstMoney, 70): {staticResult}");

        var instanceResult = secondMoney.SubtractKopeks(70);
        ConsoleUI.PrintMessage($"2) Метод класса secondMoney.SubtractKopeks(70): {instanceResult}");

        var zeroClampResult = secondMoney.SubtractKopeks(1000);
        ConsoleUI.PrintMessage($"3) Метод класса secondMoney.SubtractKopeks(1000) (не меньше 0): {zeroClampResult}");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage($"Создано объектов Money на текущий момент: {Money.Count}");
    }

    private static void RunPart2()
    {
        var moneyA = new Money(10, 99);
        var moneyB = new Money(3, 20);
        var zeroMoney = new Money(0, 0);

        ConsoleUI.PrintMessage($"Исходные объекты: moneyA = {moneyA}, moneyB = {moneyB}, zeroMoney = {zeroMoney}");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("1) Унарные операции ++ и --:");
        moneyA++;
        ConsoleUI.PrintMessage($"moneyA++ (добавлена копейка, учесть что копеек не более 99): {moneyA}");

        moneyA--;
        ConsoleUI.PrintMessage($"moneyA-- (вычтена копейка): {moneyA}");

        zeroMoney--;
        ConsoleUI.PrintMessage($"zeroMoney-- (вычитание из 0, результат не меньше 0): {zeroMoney}");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("2) Операции приведения типа:");
        var rublesCount = (int)moneyA;
        ConsoleUI.PrintMessage($"Явное приведение (int)moneyA (количество рублей): {rublesCount}");

        bool isMoneyANonZero = moneyA;
        bool isZeroMoneyNonZero = zeroMoney;
        ConsoleUI.PrintMessage("Неявное приведение в bool (true, если сумма не 0):");
        ConsoleUI.PrintMessage($"  moneyA: {isMoneyANonZero}");
        ConsoleUI.PrintMessage($"  zeroMoney: {isZeroMoneyNonZero}");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("3) Бинарные операции:");
        ConsoleUI.PrintMessage($"Левосторонняя операция moneyA - 5 (увеличиваются копейки): {moneyA - 5}");
        ConsoleUI.PrintMessage($"Правосторонняя операция 5 - moneyA (увеличиваются копейки): {5 - moneyA}");
        ConsoleUI.PrintMessage($"Вычитание денежных сумм moneyA - moneyB: {moneyA - moneyB}");
        ConsoleUI.PrintMessage($"Вычитание денежных сумм moneyB - moneyA (не меньше 0): {moneyB - moneyA}");
    }

    private static void RunPart3()
    {
            ConsoleUI.PrintMessage("1. Создание пустого массива конструктором без параметров:");
        var emptyArray = new MoneyArray();
        ConsoleUI.PrintMessage(emptyArray.GetElementsInfo());

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("2. Создание массива со случайными элементами (размер 5):");
        var randomArray = new MoneyArray(5);
        ConsoleUI.PrintMessage(randomArray.GetElementsInfo());
        ConsoleUI.PrintMessage($"Среднее арифметическое случайного массива: {CalculateAverage(randomArray)}");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("3. Создание массива с элементами, вводимыми с клавиатуры:");
        var userSize = ConsoleUI.ReadInteger("Введите количество элементов массива (>= 0): ", 0, 100);
        var userItems = ConsoleUI.ReadMoneyArray(userSize);
        var userArray = new MoneyArray(userItems);

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("Элементы введённого массива:");
        ConsoleUI.PrintMessage(userArray.GetElementsInfo());
        ConsoleUI.PrintMessage($"Среднее арифметическое пользовательского массива: {CalculateAverage(userArray)}");

        ConsoleUI.PrintEmptyLine();
        ConsoleUI.PrintMessage("4. Проверка индексатора и обработки исключения ArgumentException:");
        try
        {
            ConsoleUI.PrintMessage("Попытка обращения к несуществующему индексу userArray[999]...");
            var invalidItem = userArray[999];
            ConsoleUI.PrintMessage($"Получен элемент: {invalidItem}");
        }
        catch (ArgumentException exception)
        {
            ConsoleUI.PrintMessage($"Исключение успешно перехвачено: {exception.Message}");
        }
    }
}
