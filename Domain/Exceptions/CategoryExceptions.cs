using System;

namespace WebApplicationLab.Domain.Exceptions;

public class CategoryNotFoundException : Exception
{
    public CategoryNotFoundException(int categoryId)
        : base($"Категорію з ID {categoryId} не знайдено.") { }
}

public class CategoryAlreadyExistsException : Exception
{
    public CategoryAlreadyExistsException(string categoryName)
        : base($"Категорія з назвою {categoryName} вже існує.") { }
}
