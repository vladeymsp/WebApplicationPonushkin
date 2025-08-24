using System.ComponentModel.DataAnnotations;
using WebApplicationLab.Infrastructure.Data;

namespace WebApplicationLab.Attributes;

public class UniqueProductNameAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var dbContext = (AppDbContext)validationContext.GetService(typeof(AppDbContext));
        var productName = value as string;

        if (dbContext != null && !string.IsNullOrEmpty(productName))
        {
            var existingProduct = dbContext.Products.FirstOrDefault(p => p.Name == productName);
            if (existingProduct != null)
            {
                return new ValidationResult("Товар з такою назвою вже існує.");
            }
        }

        return ValidationResult.Success;
    }
}
