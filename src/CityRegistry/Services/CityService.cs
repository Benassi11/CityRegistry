using System.ComponentModel.DataAnnotations;

using CityRegistry.Data;
using CityRegistry.Models;

using Microsoft.EntityFrameworkCore;

namespace CityRegistry.Services;

public class CityService(AppDbContext db)
{
    public City Create(string? name, string? state, string? populationInput)
    {
        _ = int.TryParse(populationInput, out int population);

        City city = new()
        {
            Name = (name ?? string.Empty).Trim(),
            State = (state ?? string.Empty).Trim(),
            Population = population,
        };

        ValidateCity(city);

        _ = db.Cities.Add(city);
        _ = db.SaveChanges();
        return city;
    }

    public List<City> GetAll()
    {
        return [.. db.Cities.AsNoTracking().OrderBy(c => c.Name)];
    }

    public City? Find(int id)
    {
        return db.Cities.Find(id);
    }

    public City? Update(int id, string? name, string? state, string? populationInput)
    {
        City? city = db.Cities.Find(id);
        if (city is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            city.Name = name.Trim();
        }

        if (!string.IsNullOrWhiteSpace(state))
        {
            city.State = state.Trim();
        }

        if (!string.IsNullOrWhiteSpace(populationInput))
        {
            city.Population = int.TryParse(populationInput, out int population) ? population : 0;
        }

        ValidateCity(city);

        _ = db.SaveChanges();
        return city;
    }

    public bool Delete(int id)
    {
        City? city = db.Cities.Find(id);
        if (city is null)
        {
            return false;
        }

        _ = db.Cities.Remove(city);
        _ = db.SaveChanges();
        return true;
    }

    private static void ValidateCity(City city)
    {
        Validator.ValidateObject(city, new ValidationContext(city), validateAllProperties: true);
    }
}