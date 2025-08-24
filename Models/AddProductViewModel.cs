
using System.ComponentModel.DataAnnotations;
using WebApplicationLab.Attributes;

namespace WebApplicationLab.Models;

public class AddProductViewModel
{
    [Required(ErrorMessage = "Назва товару обов'язкова.")]
    [MaxLength(200, ErrorMessage = "Назва не може перевищувати 200 символів.")]
    [UniqueProductName]
    public string Name { get; set; }

    [Required(ErrorMessage = "Ціна обов'язкова.")]
    [Range(0.01, 100000, ErrorMessage = "Ціна повинна бути від 0.01 до 100000.")]
    public decimal Price { get; set; }

    [MaxLength(1000, ErrorMessage = "Опис не може перевищувати 1000 символів.")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Категорія обов'язкова.")]
    public int CategoryId { get; set; }
}