using System.ComponentModel.DataAnnotations;

using CityRegistry.Data;
using CityRegistry.Models;
using CityRegistry.Services;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CityRegistry.Tests;

public sealed class CityServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly CityService _service;

    public CityServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _ = _db.Database.EnsureCreated();
        _service = new CityService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public void Create_ValidInput_PersistsAndReturnsCityWithId()
    {
        City city = _service.Create("Campinas", "SP", "1200000");

        Assert.True(city.Id > 0);
        City? saved = _db.Cities.AsNoTracking().Single();
        Assert.Equal("Campinas", saved.Name);
        Assert.Equal("SP", saved.State);
        Assert.Equal(1200000, saved.Population);
    }

    [Fact]
    public void Create_TrimsNameAndState()
    {
        City city = _service.Create("  Campinas  ", " SP ", "100");

        Assert.Equal("Campinas", city.Name);
        Assert.Equal("SP", city.State);
    }

    [Fact]
    public void Create_EmptyName_ThrowsAndPersistsNothing()
    {
        ValidationException ex = Assert.Throws<ValidationException>(
            () => _service.Create("", "SP", "100"));

        Assert.Equal("Name is required.", ex.Message);
        Assert.Empty(_db.Cities.AsNoTracking().ToList());
    }

    [Fact]
    public void Create_NullName_Throws()
    {
        _ = Assert.Throws<ValidationException>(() => _service.Create(null, "SP", "100"));
    }

    [Fact]
    public void Create_InvalidState_Throws()
    {
        ValidationException ex = Assert.Throws<ValidationException>(
            () => _service.Create("Campinas", "S", "100"));

        Assert.Equal("State must be exactly 2 characters.", ex.Message);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("0")]
    [InlineData("-5")]
    public void Create_InvalidPopulation_Throws(string? populationInput)
    {
        ValidationException ex = Assert.Throws<ValidationException>(
            () => _service.Create("Campinas", "SP", populationInput));

        Assert.Equal("Population is required and must be greater than zero.", ex.Message);
    }

    [Fact]
    public void GetAll_EmptyDatabase_ReturnsEmptyList()
    {
        Assert.Empty(_service.GetAll());
    }

    [Fact]
    public void GetAll_ReturnsCitiesOrderedByName()
    {
        _ = _service.Create("Sorocaba", "SP", "700000");
        _ = _service.Create("Campinas", "SP", "1200000");
        _ = _service.Create("Ouro Preto", "MG", "74000");

        List<City> cities = _service.GetAll();

        Assert.Equal(["Campinas", "Ouro Preto", "Sorocaba"], cities.Select(c => c.Name));
    }

    [Fact]
    public void Find_ExistingId_ReturnsCity()
    {
        City created = _service.Create("Campinas", "SP", "100");

        City? found = _service.Find(created.Id);

        Assert.NotNull(found);
        Assert.Equal("Campinas", found.Name);
    }

    [Fact]
    public void Find_UnknownId_ReturnsNull()
    {
        Assert.Null(_service.Find(999));
    }

    [Fact]
    public void Update_AllFields_PersistsChanges()
    {
        City created = _service.Create("Campinas", "SP", "100");

        City? updated = _service.Update(created.Id, "Ouro Preto", "MG", "74000");

        Assert.NotNull(updated);
        City saved = _db.Cities.AsNoTracking().Single();
        Assert.Equal("Ouro Preto", saved.Name);
        Assert.Equal("MG", saved.State);
        Assert.Equal(74000, saved.Population);
    }

    [Fact]
    public void Update_BlankInputs_KeepExistingValues()
    {
        City created = _service.Create("Campinas", "SP", "100");

        _ = _service.Update(created.Id, "", "  ", null);

        City saved = _db.Cities.AsNoTracking().Single();
        Assert.Equal("Campinas", saved.Name);
        Assert.Equal("SP", saved.State);
        Assert.Equal(100, saved.Population);
    }

    [Fact]
    public void Update_UnknownId_ReturnsNull()
    {
        Assert.Null(_service.Update(999, "Campinas", "SP", "100"));
    }

    [Fact]
    public void Update_InvalidState_ThrowsAndDoesNotPersist()
    {
        City created = _service.Create("Campinas", "SP", "100");

        _ = Assert.Throws<ValidationException>(
            () => _service.Update(created.Id, null, "SPX", null));

        _db.ChangeTracker.Clear();
        City saved = _db.Cities.AsNoTracking().Single();
        Assert.Equal("SP", saved.State);
    }

    [Fact]
    public void Update_NonNumericPopulation_Throws()
    {
        City created = _service.Create("Campinas", "SP", "100");

        ValidationException ex = Assert.Throws<ValidationException>(
            () => _service.Update(created.Id, null, null, "abc"));

        Assert.Equal("Population is required and must be greater than zero.", ex.Message);
    }

    [Fact]
    public void Delete_ExistingId_RemovesCityAndReturnsTrue()
    {
        City created = _service.Create("Campinas", "SP", "100");

        bool deleted = _service.Delete(created.Id);

        Assert.True(deleted);
        Assert.Empty(_db.Cities.AsNoTracking().ToList());
    }

    [Fact]
    public void Delete_UnknownId_ReturnsFalse()
    {
        Assert.False(_service.Delete(999));
    }
}