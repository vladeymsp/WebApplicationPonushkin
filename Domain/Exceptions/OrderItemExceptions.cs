using System;

namespace WebApplicationLab.Domain.Exceptions;

public class OrderItemNotFoundException : Exception
{
    public OrderItemNotFoundException(int orderItemId)
        : base($"Елемент замовлення з ID {orderItemId} не знайдено.") { }
}

public class OrderItemOutOfStockException : Exception
{
    public OrderItemOutOfStockException(int productId)
        : base($"Товар з ID {productId} відсутній на складі.") { }
}
