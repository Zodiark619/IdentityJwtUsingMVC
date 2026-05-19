using blablazorBusiness.Services.IServices;
using blablazorDataAccess.Data;
using blablazorModels.Northwind;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blablazorBusiness.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContextNorthwind _dbContextNorthwind;

        public ProductService(ApplicationDbContextNorthwind dbContextNorthwind)
        {
            _dbContextNorthwind = dbContextNorthwind;
        }
        public async Task<List<Product>> GetProductsAsync(string searchQuery = "")
        {
            IQueryable<Product> query = _dbContextNorthwind.Products
       .Include(p => p.Category);

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();

                query = query.Where(x =>
                    x.ProductName.Contains(searchQuery) ||
                    x.Category.CategoryName.Contains(searchQuery));
            }

            return await query.ToListAsync();
        }
    }
}
