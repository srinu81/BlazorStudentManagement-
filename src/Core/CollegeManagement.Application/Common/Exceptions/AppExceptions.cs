namespace CollegeManagement.Application.Common.Exceptions;

/// <summary>Thrown when authentication fails (bad credentials). Maps to HTTP 401.</summary>
public class AuthenticationException : Exception
{
    public AuthenticationException(string message = "Invalid email or password.") : base(message) { }
}

/// <summary>Thrown when a requested resource does not exist. Maps to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"\"{name}\" ({key}) was not found.") { }

    public NotFoundException(string message) : base(message) { }
}

/// <summary>Thrown when an operation violates a business rule. Maps to HTTP 409/400.</summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
