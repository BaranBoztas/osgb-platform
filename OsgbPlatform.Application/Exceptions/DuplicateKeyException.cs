namespace OsgbPlatform.Application.Exceptions
{
    // A unique index rejected the row. Services turn it into a ConflictException with a readable message.
    public class DuplicateKeyException : Exception
    {
        public DuplicateKeyException(Exception innerException)
            : base("A row with the same unique key already exists.", innerException)
        {
        }
    }
}
