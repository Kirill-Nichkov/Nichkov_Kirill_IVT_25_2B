using Animals;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace Lab11.Tests;

[TestClass]
public class CollectionTests
{
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CheckCatalog(bool isGeneric)
    {
        var catalog = new AnimalCatalog(isGeneric);
        var owl = new Bird("Сова", 2, 80);
        Assert.IsTrue(catalog.Add(owl));
        Assert.IsTrue(catalog.Add(new Animal("Барс", 3)));
        Assert.IsFalse(catalog.Add(new Mammal("сова", 5, 6)));

        var animals = catalog.GetAnimals().ToArray();
        Assert.AreEqual("Барс", animals[0].Name);
        Assert.AreSame(owl, animals[1]);
        Assert.AreSame(owl, catalog.Find("СОВА"));

        var copy = catalog.Copy();
        Assert.AreEqual(owl, copy.Find("Сова"));
        Assert.AreNotSame(owl, copy.Find("Сова"));
        Assert.IsTrue(catalog.Remove("сова"));
        Assert.IsFalse(catalog.Remove("сова"));
        Assert.IsNull(catalog.Find("Сова"));
        Assert.IsNotNull(copy.Find("Сова"));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void CheckQueries(bool isGeneric)
    {
        var catalog = new AnimalCatalog(isGeneric);
        Assert.AreEqual(0, catalog.CountMammals(0));
        Assert.IsEmpty(catalog.FindBirds(1));
        Assert.IsNull(catalog.GetAverageWeight());

        catalog.Add(new Mammal("Лев", 5, 150));
        catalog.Add(new Ungulate("Зубр", 7, 400, 4));
        catalog.Add(new Ungulate("Лань", 4, 100, 7));
        catalog.Add(new Bird("Сова", 2, 80));
        Assert.AreEqual(2, catalog.CountMammals(5));
        Assert.AreEqual(0, catalog.CountMammals(8));
        Assert.AreEqual("Сова", catalog.FindBirds(80).Single().Name);
        Assert.IsEmpty(catalog.FindBirds(81));
        Assert.AreEqual(250.0, catalog.GetAverageWeight());
    }

    [TestMethod]
    public void CheckAnimalFields()
    {
        var mammal = new Mammal(" Лев ", 5, 150);
        var same = new Mammal("Лев", 5, 150);
        Assert.AreEqual(mammal, same);
        Assert.AreEqual(mammal.GetHashCode(), same.GetHashCode());
        Assert.AreNotEqual(mammal, new Mammal("Лев", 5, 151));
        Assert.AreEqual(new Animal("Лев", 5), mammal.BaseAnimal);
        Assert.AreNotEqual<Animal>(mammal, mammal.BaseAnimal);

        var bird = new Bird("Сова", 2, 80);
        Assert.AreEqual(bird, bird.Copy());
        Assert.AreEqual(bird.GetHashCode(), bird.Copy().GetHashCode());
        Assert.AreNotEqual(bird, new Bird("Сова", 2, 81));
        var ungulate = new Ungulate("Лань", 4, 100, 7);
        Assert.AreEqual(ungulate, ungulate.Copy());
        Assert.AreEqual(ungulate.GetHashCode(), ungulate.Copy().GetHashCode());
        Assert.AreNotEqual(ungulate, new Ungulate("Лань", 4, 100, 8));

        Assert.ThrowsExactly<ArgumentException>(() => new Animal(" ", 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Animal("А", -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Animal("А", 101));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Mammal("А", 0, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Bird("А", 0, 401));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Ungulate("А", 0, 1, 0));
    }

    [TestMethod]
    public void CheckFourCollections()
    {
        var data = new TestCollections(0);
        using var output = new StringWriter();
        data.ShowSearchTimes(output);
        StringAssert.Contains(output.ToString(), "Коллекции пусты.");

        var mammal = new Mammal("Отсутствует", 0, 5);
        Assert.IsTrue(data.Add(mammal));
        Assert.IsFalse(data.Add(new Mammal("Отсутствует", 0, 7)));
        Assert.IsFalse(data.Remove(new Animal("Отсутствует", 1)));
        Assert.AreEqual(1, data.Count);
        output.GetStringBuilder().Clear();
        data.ShowSearchTimes(output);
        var text = output.ToString();
        Assert.AreEqual(15, text.Split("| найден |").Length - 1);
        Assert.AreEqual(5, text.Split("| не найден |").Length - 1);
        StringAssert.Contains(text, "Отсутствующий — Отсутствует*");

        Assert.IsTrue(data.Remove(new Animal("Отсутствует", 0)));
        Assert.IsFalse(data.Remove(mammal.BaseAnimal));
        Assert.AreEqual(0, data.Count);
        Assert.IsTrue(data.Add(mammal));
    }

    [TestMethod]
    public void CheckSearchPositions()
    {
        var data = new TestCollections();
        using var output = new StringWriter();
        data.ShowSearchTimes(output);
        var text = output.ToString();
        StringAssert.Contains(text, "Первый — Зверь-1");
        StringAssert.Contains(text, "Центральный — Зверь-501");
        StringAssert.Contains(text, "Последний — Зверь-1000");
        var groups = text.Split(" — ");
        for (var i = 1; i <= 3; i++)
            Assert.AreEqual(5, groups[i].Split("| найден |").Length - 1);

        Assert.AreEqual(5, groups[4].Split("| не найден |").Length - 1);
    }
}
