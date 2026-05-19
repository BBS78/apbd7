using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class ComponentManufacturer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = null!;

    public DateTime FoundationDate { get; set; }

    public ICollection<Component> Components { get; set; } = new List<Component>();
}