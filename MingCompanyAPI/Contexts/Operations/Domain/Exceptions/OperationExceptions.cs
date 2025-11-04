namespace MingCompanyAPI.Contexts.Operations.Domain.Exceptions;

public class FutureDateNotAllowedException : Exception
{
    public FutureDateNotAllowedException(DateTime date)
        : base($"Operation date '{date:yyyy-MM-dd}' cannot be in the future.")
    {
    }
}

public class CompletedAtRequiredException : Exception
{
    public CompletedAtRequiredException()
        : base("CompletedAt date is required when Status is 'Completed'.")
    {
    }
}

public class CompletedAtNotAllowedException : Exception
{
    public CompletedAtNotAllowedException()
        : base("CompletedAt date is not allowed when Status is not 'Completed'.")
    {
    }
}

public class InvalidCompletedAtException : Exception
{
    public InvalidCompletedAtException(string reason)
        : base($"Invalid CompletedAt date: {reason}")
    {
    }
}

public class OperationNotFoundException : Exception
{
    public OperationNotFoundException(int id)
        : base($"Operation with id '{id}' not found.")
    {
    }
}

public class OperationCannotBeDeletedException : Exception
{
    public OperationCannotBeDeletedException(int id, string reason)
        : base($"Operation '{id}' cannot be deleted: {reason}")
    {
    }
}