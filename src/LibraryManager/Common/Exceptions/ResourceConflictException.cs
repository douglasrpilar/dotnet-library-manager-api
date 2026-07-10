using System;

namespace LibraryManager.Common.Exceptions;

public sealed class ResourceConflictException : Exception
{
    public ResourceConflictException(string message)
        : base(message)
    {
    }
}
