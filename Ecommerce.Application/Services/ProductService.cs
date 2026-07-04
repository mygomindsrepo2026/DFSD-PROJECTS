using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Persistance.Interfaces;
using DomainProduct = Ecommerce.Domain.Entities.Product;

namespace Ecommerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            var entities = await _productRepository.GetAllAsync();
            // Map persistence entity -> DTO
            return entities.Select(e => new Product
            {
                Id = e.Id,
                Name = e.Name,
                Price = e.Price,
                Stock = e.Stock
            }).ToList();
        }

        public async Task AddProduct(Product product)
        {
            var entity = new DomainProduct
            {
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            };

            await _productRepository.AddAsync(entity);
        }

        public async Task DeleteProduct(int id)
        {
            // Forward the delete request to the repository.
            await _productRepository.DeleteAsync(id);
        }

        public async Task<Product?> GetProductById(int id)
        {
            var entity = await _productRepository.GetByIdAsync(id);
            if (entity == null) return null;

            return new Product
            {
                Id = entity.Id,
                Name = entity.Name,
                Price = entity.Price,
                Stock = entity.Stock
            };
        }

        public async Task UpdateProduct(Product product)
        {
            var entity = new DomainProduct
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            };

            await _productRepository.UpdateAsync(entity);
        }
    }
}
