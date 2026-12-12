using System.Collections;
using Animals;

namespace Lab11;

public class AnimalCatalog
{
    // Обе коллекции предоставляют одинаковые операции через IDictionary.
    private readonly IDictionary animals;

    public AnimalCatalog(bool isGeneric)
    {
        if (isGeneric)
            animals = new SortedDictionary<string, Animal>(StringComparer.OrdinalIgnoreCase);
        else
            animals = new SortedList(StringComparer.OrdinalIgnoreCase);
    }

    public bool Add(Animal animal)
    {
        if (animals.Contains(animal.Name))
            return false;

        animals.Add(animal.Name, animal);
        return true;
    }

    public bool Remove(string name)
    {
        if (!animals.Contains(name))
            return false;

        animals.Remove(name);
        return true;
    }

    public Animal? Find(string name)
    {
        return (Animal?)animals[name];
    }

    public IEnumerable<Animal> GetAnimals()
    {
        foreach (Animal animal in animals.Values)
            yield return animal;
    }

    public AnimalCatalog Copy()
    {
        var copy = new AnimalCatalog(animals is SortedDictionary<string, Animal>);
        foreach (var animal in GetAnimals())
            copy.Add(animal.Copy());

        return copy;
    }

    public int CountMammals(int minAge)
    {
        var count = 0;
        foreach (var animal in GetAnimals())
        {
            if (animal is Mammal && animal.Age >= minAge)
                count++;
        }
        return count;
    }

    public List<Bird> FindBirds(int minSpan)
    {
        var birds = new List<Bird>();
        foreach (var animal in GetAnimals())
        {
            if (animal is Bird bird && bird.Span >= minSpan)
                birds.Add(bird);
        }
        return birds;
    }

    public double? GetAverageWeight()
    {
        var sum = 0.0;
        var count = 0;
        foreach (var animal in GetAnimals())
        {
            if (animal is Ungulate ungulate)
            {
                sum += ungulate.Weight;
                count++;
            }
        }
        if (count == 0)
            return null;

        return sum / count;
    }
}
