using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Repository;

namespace ProvaPub.Services
{
    public class ProductService
    {
        private readonly TestDbContext _ctx;
        private const int PageSize = 10;

        public ProductService(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public ProductList ListProducts(int page)
        {
            if (page < 1) page = 1;

            var query = _ctx.Products
                .AsNoTracking()
                .OrderBy(p => p.Id);

            var total = query.Count();

            var items = query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            return new ProductList
            {
                Products = items,
                TotalCount = total,
                HasNext = page * PageSize < total
            };
        }
    }
}
