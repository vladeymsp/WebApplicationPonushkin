using System;

namespace WebApplicationLab.Domain.Exceptions;

public class UserNotFoundException : Exception
{
    public UserNotFoundException(int userId)
        : base($"Користувача з ID {userId} не знайдено.") { }
}

public class UserAlreadyExistsException : Exception
{
    public UserAlreadyExistsException(string email)
        : base($"Користувач з email {email} вже існує.") { }
}
