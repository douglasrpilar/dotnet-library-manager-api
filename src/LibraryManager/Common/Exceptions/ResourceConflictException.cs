using System;

namespace LibraryManager.Common.Exceptions;

public sealed class ResourceConflictException(string message) : Exception(message)
{
}
