using Microsoft.EntityFrameworkCore;

namespace ProvaPub.Services
{
    internal static class PaginationHelper
    {
        internal static (List<T> items, int total, bool hasNext) Page<T>(
            IQueryable<T> source, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var total = source.Count();
            var items = source
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var hasNext = page * pageSize < total;
            return (items, total, hasNext);
        }
    }
}
