using System;

namespace WebApplicationLab.Domain.Exceptions;
public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(int productId)
        : base($"Товар з ID {productId} не знайдено.") { }
}

public class ProductAlreadyExistsException : Exception
{
    public ProductAlreadyExistsException(string productName)
        : base($"Товар з назвою {productName} вже існує.") { }
}
