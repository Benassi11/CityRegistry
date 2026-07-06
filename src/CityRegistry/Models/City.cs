using System.ComponentModel.DataAnnotations;

namespace CityRegistry.Models;

public class City
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(100, ErrorMessage = "Name must be at most 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "State must be exactly 2 characters.")]
    public string State { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Population is required and must be greater than zero.")]
    public int Population { get; set; }
}