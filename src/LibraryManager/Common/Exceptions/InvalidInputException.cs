using System;

namespace LibraryManager.Common.Exceptions;

public sealed class InvalidInputException(string message) : Exception(message)
{
}
