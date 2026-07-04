using System.Collections.Generic;
using System.Threading.Tasks;
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task AddProduct(Product product);
        Task DeleteProduct(int id);
        Task<Product?> GetProductById(int id);
        Task UpdateProduct(Product product);
    }
}
