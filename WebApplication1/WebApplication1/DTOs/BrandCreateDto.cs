using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public class BrandCreateDto
{
    [Required(ErrorMessage = "Назва бренду обов'язкова")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
