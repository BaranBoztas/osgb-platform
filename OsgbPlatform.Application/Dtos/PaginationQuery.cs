namespace OsgbPlatform.Application.Dtos
{
    public record PaginationQuery(int Page, int PageSize)
    {
        public const int DefaultPageSize = 20;

        public const int MaxPageSize = 100;
    }
}
