using System.ComponentModel.DataAnnotations;

namespace wt_lab8_8razor_postgresql_borisevich.Models;

public class Car
{
    public int Id { get; set; }

public string Description { get; set; } = "";

    [Required(ErrorMessage = "Введите марку")]
    [StringLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите модель")]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "Год должен быть от 1900 до 2100")]
    public int Year { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal PricePerDay { get; set; }
    
    public bool IsAvailable { get; set; }
}