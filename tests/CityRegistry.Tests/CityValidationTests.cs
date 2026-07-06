using System.ComponentModel.DataAnnotations;

using CityRegistry.Models;

namespace CityRegistry.Tests;

public class CityValidationTests
{
    private static City ValidCity()
    {
        return new City { Name = "Campinas", State = "SP", Population = 1_200_000 };
    }

    private static void Validate(City city)
    {
        Validator.ValidateObject(city, new ValidationContext(city), validateAllProperties: true);
    }

    [Fact]
    public void ValidCity_PassesValidation()
    {
        Exception? ex = Record.Exception(() => Validate(ValidCity()));
        Assert.Null(ex);
    }

    [Fact]
    public void EmptyName_Throws()
    {
        City city = ValidCity();
        city.Name = string.Empty;

        ValidationException ex = Assert.Throws<ValidationException>(() => Validate(city));
        Assert.Equal("Name is required.", ex.Message);
    }

    [Fact]
    public void NameLongerThan100Characters_Throws()
    {
        City city = ValidCity();
        city.Name = new string('a', 101);

        ValidationException ex = Assert.Throws<ValidationException>(() => Validate(city));
        Assert.Equal("Name must be at most 100 characters.", ex.Message);
    }

    [Fact]
    public void NameWithExactly100Characters_PassesValidation()
    {
        City city = ValidCity();
        city.Name = new string('a', 100);

        Exception? ex = Record.Exception(() => Validate(city));
        Assert.Null(ex);
    }

    [Fact]
    public void EmptyState_Throws()
    {
        City city = ValidCity();
        city.State = string.Empty;

        ValidationException ex = Assert.Throws<ValidationException>(() => Validate(city));
        Assert.Equal("State is required.", ex.Message);
    }

    [Theory]
    [InlineData("S")]
    [InlineData("SPX")]
    public void StateWithLengthDifferentFromTwo_Throws(string state)
    {
        City city = ValidCity();
        city.State = state;

        ValidationException ex = Assert.Throws<ValidationException>(() => Validate(city));
        Assert.Equal("State must be exactly 2 characters.", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void PopulationZeroOrNegative_Throws(int population)
    {
        City city = ValidCity();
        city.Population = population;

        ValidationException ex = Assert.Throws<ValidationException>(() => Validate(city));
        Assert.Equal("Population is required and must be greater than zero.", ex.Message);
    }

    [Fact]
    public void PopulationOfOne_PassesValidation()
    {
        City city = ValidCity();
        city.Population = 1;

        Exception? ex = Record.Exception(() => Validate(city));
        Assert.Null(ex);
    }
}