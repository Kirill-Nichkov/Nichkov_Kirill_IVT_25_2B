using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab11.Tests;

[TestClass]
public class MenuTests
{
    [TestMethod]
    [DataRow("1")]
    [DataRow("2")]
    public void CheckCatalogMenu(string menu)
    {
        var text = RunMenu(menu, "1", "7", "6", "3", "Сова", "4", "Сова", "7",
            "5", "5", "80", "2", "4", "Сова", "2", "80", "4", "Сова",
            "2", "1", "Сова", "2", "0", "0");
        StringAssert.Contains(text, "Сначала создайте копию.");
        StringAssert.Contains(text, "Копия создана.");
        StringAssert.Contains(text, "Удалено.");
        StringAssert.Contains(text, "Имя не найдено.");
        StringAssert.Contains(text, "Сова, возраст 2, размах крыльев 80 см");
        StringAssert.Contains(text, "Млекопитающих: 2");
        StringAssert.Contains(text, "Список пуст.");
        StringAssert.Contains(text, "Средняя масса парнокопытных: 250 кг");
        StringAssert.Contains(text, "Добавлено.");
        StringAssert.Contains(text, "Имя уже занято.");
    }

    [TestMethod]
    public void CheckInputAndEmptyCatalog()
    {
        var text = RunMenu("ошибка", "9", "1", "3", "Барс", "3", "Зубр", "3", "Лань",
            "3", "Лев", "3", "Сова", "1", "5", "0", "1", "3", "Крот",
            "2", "2", "", "Лев", "-1", "100", "10000", "2", "3", "Лань", "0", "1", "1000");
        StringAssert.Contains(text, "Введите целое число в указанном диапазоне.");
        StringAssert.Contains(text, "Введите непустое имя.");
        StringAssert.Contains(text, "Парнокопытных нет.");
        StringAssert.Contains(text, "Ввод завершён.");
    }

    [TestMethod]
    public void CheckExperimentMenu()
    {
        var text = RunMenu("3", "2", "Крот", "1", "3", "2", "Крот", "1", "4", "1",
            "3", "Крот", "1", "3", "Крот", "1", "0", "0");
        StringAssert.Contains(text, "Ключ уже занят.");
        StringAssert.Contains(text, "Элементов в каждой коллекции: 1001");
        StringAssert.Contains(text, "Последний — Крот");
        StringAssert.Contains(text, "Ключ не найден.");
    }

    private static string RunMenu(params string[] lines)
    {
        var input = Console.In;
        var output = Console.Out;
        using var reader = new StringReader(string.Join("\n", lines));
        using var writer = new StringWriter();
        try
        {
            Console.SetIn(reader);
            Console.SetOut(writer);
            Program.Run();
            return writer.ToString();
        }
        finally
        {
            Console.SetIn(input);
            Console.SetOut(output);
        }
    }
}
