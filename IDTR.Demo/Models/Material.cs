using System.ComponentModel.DataAnnotations;

namespace IDTR.Demo.Models;

public sealed class Material
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть код.")]
    [StringLength(30, ErrorMessage = "Код може містити до 30 символів.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть назву.")]
    [StringLength(100, ErrorMessage = "Назва може містити до 100 символів.")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Group { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 1_000_000_000, ErrorMessage = "Залишок не може бути від'ємним.")]
    public decimal Stock { get; set; }

    [StringLength(100)]
    public string Supplier { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
