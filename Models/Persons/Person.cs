using System.Collections.ObjectModel;
using TestConsole1.Shared;

namespace TestConsole1.Models.Persons;

public class Person : Entity
{
    private Person(
        int id,
        string name,
        Weight weight) : base(id)
    {
        Name = name;
        Weight = weight;
    }

    public static Person Create(
        int id,
        string name,
        Weight weight)
    {
        return new Person(
            id: id,
            name: name,
            weight: weight);
    }

    public void Update(string name, Weight weight)
    {
        Name = name;
        Weight = weight;
    }

    public void AddCar(int carId)
    {
        if (_carIds.Contains(carId))
        {
            return;
        }

        _carIds.Add(carId);
    }

    public void RemoveCar(int carId)
    {
        _carIds.Remove(carId);
    }

    public string Name { get; private set; }

    public Weight Weight { get; private set; }

    private readonly List<int> _carIds = new();

    public IReadOnlyCollection<int> CarIds => _carIds.AsReadOnly();
}
