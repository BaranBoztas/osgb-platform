namespace OsgbPlatform.Application.Exceptions
{
    // Well-formed request rejected by a rule that needs stored data; mapped to 422.
    public class UnprocessableEntityException : Exception
    {
        public UnprocessableEntityException(string message) : base(message)
        {
        }
    }
}
