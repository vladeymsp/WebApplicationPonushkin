using System.ComponentModel.DataAnnotations;

namespace WebApplicationLab.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Адреса доставки обов'язкова.")]
    [MaxLength(500, ErrorMessage = "Адреса не може перевищувати 500 символів.")]
    public string DeliveryAddress { get; set; }

    [Required(ErrorMessage = "Номер телефону обов'язковий.")]
    [Phone(ErrorMessage = "Невірний формат номеру телефону.")]
    public string PhoneNumber { get; set; }
}