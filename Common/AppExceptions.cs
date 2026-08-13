namespace TaskManagerApi.Common
{
    /// <summary>Base class for exceptions that should map to a specific HTTP status code.</summary>
    public abstract class AppException : Exception
    {
        public int StatusCode { get; }

        protected AppException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public class NotFoundException : AppException
    {
        public NotFoundException(string entity, object key)
            : base($"{entity} with id '{key}' was not found.", StatusCodes.Status404NotFound)
        {
        }

        public NotFoundException(string message) : base(message, StatusCodes.Status404NotFound)
        {
        }
    }

    public class ValidationAppException : AppException
    {
        public List<string> Errors { get; }

        public ValidationAppException(List<string> errors)
            : base("One or more validation errors occurred.", StatusCodes.Status400BadRequest)
        {
            Errors = errors;
        }

        public ValidationAppException(string error)
            : base(error, StatusCodes.Status400BadRequest)
        {
            Errors = new List<string> { error };
        }
    }

    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(message, StatusCodes.Status409Conflict)
        {
        }
    }
}
