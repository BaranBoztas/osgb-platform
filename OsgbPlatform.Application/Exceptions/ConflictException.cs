namespace OsgbPlatform.Application.Exceptions
{
    // Mapped to 409 by ConflictExceptionHandler.
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}
