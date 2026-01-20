namespace Template.Core.Exceptions;

/// <summary>
/// 實體未找到異常
/// </summary>
public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, Guid id)
        : base($"{entityName} with ID '{id}' was not found.")
    {
    }

    public EntityNotFoundException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// 業務驗證異常
/// </summary>
public class BusinessValidationException : Exception
{
    public BusinessValidationException(string message)
        : base(message)
    {
    }

    public BusinessValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
