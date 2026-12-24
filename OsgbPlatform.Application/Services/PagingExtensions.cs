using Microsoft.EntityFrameworkCore;
using OsgbPlatform.Application.Dtos;

namespace OsgbPlatform.Application.Services
{
    public static class PagingExtensions
    {
        // Expects a filtered, sorted, projected query (OFFSET needs ORDER BY) and validated page and pageSize.
        // Count and page are two queries; a concurrent insert or delete can shift a page by one row.
        public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(
            this IQueryable<T> source, int page, int pageSize, CancellationToken cancellationToken)
        {
            var totalCount = await source.CountAsync(cancellationToken);

            // long: (page - 1) * pageSize can overflow int for a large page.
            long skip = (long)(page - 1) * pageSize;

            // Past the last page: empty page, no second query; also keeps skip within int range.
            if (skip >= totalCount)
            {
                return new PagedResponse<T>([], page, pageSize, totalCount);
            }

            var items = await source.Skip((int)skip).Take(pageSize).ToListAsync(cancellationToken);

            return new PagedResponse<T>(items, page, pageSize, totalCount);
        }
    }
}
