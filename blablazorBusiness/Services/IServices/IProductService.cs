using blablazorModels.Northwind;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blablazorBusiness.Services.IServices
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync(string searchQuery="");
    }
}
