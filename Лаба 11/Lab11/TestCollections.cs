using System.Diagnostics;
using Animals;

namespace Lab11;

public class TestCollections
{
    private readonly List<Mammal> mammals = new();
    private readonly List<string> descriptions = new();
    private readonly Dictionary<Animal, Mammal> byAnimal = new();
    private readonly Dictionary<string, Mammal> byText = new();

    public int Count => mammals.Count;

    public TestCollections(int count = 1000)
    {
        for (var i = 1; i <= count; i++)
            Add(new Mammal($"Зверь-{i}", i % 21, 1 + i % 500));
    }

    public bool Add(Mammal mammal)
    {
        var key = mammal.BaseAnimal;
        if (byAnimal.ContainsKey(key))
            return false;

        mammals.Add(mammal);
        descriptions.Add(mammal.ToString());
        byAnimal.Add(key, mammal);
        byText.Add(key.ToString(), mammal);
        return true;
    }

    public bool Remove(Animal key)
    {
        if (!byAnimal.TryGetValue(key, out var mammal))
            return false;

        mammals.Remove(mammal);
        descriptions.Remove(mammal.ToString());
        byAnimal.Remove(key);
        byText.Remove(key.ToString());
        return true;
    }

    public void ShowSearchTimes(TextWriter output)
    {
        if (Count == 0)
        {
            output.WriteLine("Коллекции пусты.");
            return;
        }

        output.WriteLine("Элементов в каждой коллекции: " + Count);
        output.WriteLine("Время в тиках Stopwatch за 1000 поисков.");
        MeasureSample("Первый", mammals[0], output);
        MeasureSample("Центральный", mammals[Count / 2], output);
        MeasureSample("Последний", mammals[Count - 1], output);

        var missing = new Mammal("Отсутствует", 0, 1);
        while (byAnimal.ContainsKey(missing.BaseAnimal))
            missing = new Mammal(missing.Name + "*", 0, 1);

        MeasureSample("Отсутствующий", missing, output);
    }

    private void MeasureSample(string position, Mammal original, TextWriter output)
    {
        // Создаём равные по полям объекты и строки до включения таймера.
        var sample = (Mammal)original.Copy();
        var key = sample.BaseAnimal;
        var description = sample.ToString();
        var keyText = key.ToString();

        output.WriteLine(position + " — " + sample.Name);
        PrintTime("List<Mammal>.Contains", () => mammals.Contains(sample), output);
        PrintTime("List<string>.Contains", () => descriptions.Contains(description), output);
        PrintTime("Dictionary<Animal, Mammal>.ContainsKey", () => byAnimal.ContainsKey(key), output);
        PrintTime("Dictionary<string, Mammal>.ContainsKey", () => byText.ContainsKey(keyText), output);
        PrintTime("Dictionary<Animal, Mammal>.ContainsValue", () => byAnimal.ContainsValue(sample), output);
    }

    private static void PrintTime(string method, Func<bool> search, TextWriter output)
    {
        var isFound = search(); // Первый вызов прогревает метод.
        var timer = Stopwatch.StartNew();
        for (var i = 0; i < 1000; i++)
            isFound = search();

        timer.Stop();
        var result = isFound ? "найден" : "не найден";
        output.WriteLine($"{method} | {result} | {timer.ElapsedTicks}");
    }
}
