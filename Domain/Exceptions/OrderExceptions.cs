using System;

namespace WebApplicationLab.Domain.Exceptions;

public class OrderNotFoundException : Exception
{
    public OrderNotFoundException(int orderId)
        : base($"Замовлення з ID {orderId} не знайдено.") { }
}

public class OrderEmptyException : Exception
{
    public OrderEmptyException()
        : base("Замовлення порожнє.") { }
}
