using System;
using System.Collections.Generic;

public class Animal
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Age { get; set; }
    public bool IsAdopted { get; set; }
    public Volunteer Caretaker { get; set; }
    public Animal(string name, string species, int age)
    {
        Name = name;
        Species = species;
        Age = age;
        IsAdopted = false;
        Caretaker = null;
    }
    public void DisplayInfo()
    {
        string caretaker = Caretaker != null ? Caretaker.Name : "brak";
        string status = IsAdopted ? "adoptowany" : "do adopcji";
        Console.WriteLine($"Zwierzak: {Name} ({Species}), Wiek: {Age} lat, Opiekun: {caretaker}, Status: {status}");
    }
}

public class Volunteer
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public List<Animal> Animals { get; private set; }
    public Volunteer(string name, string phone)
    {
        Name = name;
        Phone = phone;
        Animals = new List<Animal>();
    }
    public void AssignAnimal(Animal animal)
    {
        Animals.Add(animal);
        animal.Caretaker = this;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Wolontariusz: {Name}, Telefon: {Phone}, Liczba podopiecznych: {Animals.Count}");
    }
}

public class Adoption
{
    public Animal Animal { get; set; }
    public string AdopterName { get; set; }
    public DateTime Date { get; set; }
    public Adoption(Animal animal, string adopterName, DateTime date)
    {
        Animal = animal;
        AdopterName = adopterName;
        Date = date;
    }
    public bool Process()
    {
        if (Animal.IsAdopted)
        {
            Console.WriteLine($"{Animal.Name} jest juz adoptowany");
            return false;
        }
        Animal.IsAdopted = true;
        Console.WriteLine($"{AdopterName} adoptowal {Animal.Name} dnia {Date:dd.MM.yyyy}");
        return true;
    }
}

class Program
{
    static void Main()
    {
        List<Animal> animals = new List<Animal>();
        Animal burek = new Animal("Burek", "Pies", 10);
        Animal filemon = new Animal("Filemon", "Kot", 3);
        Animal reksio = new Animal("Reksio", "Pies", 5);
        animals.Add(burek);
        animals.Add(filemon);
        animals.Add(reksio);

        Volunteer anna = new Volunteer("Anna Kowalska", "123-456-789");
        anna.AssignAnimal(burek);
        anna.AssignAnimal(filemon);

        foreach (Animal animal in animals)
        {
            animal.DisplayInfo();
        }
        anna.DisplayInfo();

        Adoption adoption1 = new Adoption(filemon, "Tomasz Nowak", new DateTime(2026, 12, 4));
        adoption1.Process();

        Adoption adoption2 = new Adoption(filemon, "Jan Kowalski", new DateTime(2026, 12, 5));
        adoption2.Process();

        foreach (Animal animal in animals)
        {
            animal.DisplayInfo();
        }
    }
}
