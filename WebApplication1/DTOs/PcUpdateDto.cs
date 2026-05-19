using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public class PcUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [Range(0.1, 1000)]
    public double Weight { get; set; }

    [Range(0, 120)]
    public int Warranty { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}