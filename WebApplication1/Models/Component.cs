using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Component
{
    [Key]
    [MaxLength(10)]
    public string Code { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? ConfigurationDetails { get; set; }

    public int ComponentTypeId { get; set; }
    public ComponentType ComponentType { get; set; } = null!;

    public int ComponentManufacturerId { get; set; }
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    public ICollection<PcComponent> PcComponents { get; set; } = new List<PcComponent>();
}