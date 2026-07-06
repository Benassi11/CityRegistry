using System.ComponentModel.DataAnnotations;

using CityRegistry.Data;
using CityRegistry.Models;
using CityRegistry.Services;

using AppDbContext db = new();
db.Database.EnsureCreated();

CityService service = new(db);

bool exit = false;
while (!exit)
{
    ShowMenu();
    string? option = Console.ReadLine();

    try
    {
        switch (option)
        {
            case "1":
                Create(service);
                break;
            case "2":
                List(service);
                break;
            case "3":
                Update(service);
                break;
            case "4":
                Delete(service);
                break;
            case "5":
                exit = true;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (ValidationException ex)
    {
        db.ChangeTracker.Clear();
        Console.WriteLine($"Validation error: {ex.Message}");
    }
}

static void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== City Registry ===");
    Console.WriteLine("1. Create city");
    Console.WriteLine("2. List cities");
    Console.WriteLine("3. Update city");
    Console.WriteLine("4. Delete city");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");
}

static void Create(CityService service)
{
    Console.Write("Name: ");
    string? name = Console.ReadLine();

    Console.Write("State: ");
    string? state = Console.ReadLine();

    Console.Write("Population: ");
    string? population = Console.ReadLine();

    City city = service.Create(name, state, population);
    Console.WriteLine($"City created with Id {city.Id}.");
}

static void List(CityService service)
{
    List<City> cities = service.GetAll();
    if (cities.Count == 0)
    {
        Console.WriteLine("No cities registered.");
        return;
    }

    foreach (City city in cities)
    {
        Console.WriteLine($"{city.Id} - {city.Name}/{city.State} - {city.Population} inhabitants");
    }
}

static void Update(CityService service)
{
    Console.Write("City Id: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid Id.");
        return;
    }

    City? city = service.Find(id);
    if (city is null)
    {
        Console.WriteLine("City not found.");
        return;
    }

    Console.Write($"Name ({city.Name}): ");
    string? name = Console.ReadLine();

    Console.Write($"State ({city.State}): ");
    string? state = Console.ReadLine();

    Console.Write($"Population ({city.Population}): ");
    string? population = Console.ReadLine();

    _ = service.Update(id, name, state, population);
    Console.WriteLine("City updated.");
}

static void Delete(CityService service)
{
    Console.Write("City Id: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid Id.");
        return;
    }

    Console.WriteLine(service.Delete(id) ? "City deleted." : "City not found.");
}