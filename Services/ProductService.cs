using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Helpers;
using Adavanced_programming_project.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Adavanced_programming_project.Services
{
    internal class ProductService
    {
        private readonly IRepository<Product> _productRepo;
        private readonly CategoryService _categoryService;
        public ProductService(IRepository<Product> productRepo, CategoryService categoryService)
        {
            _productRepo = productRepo;
            _categoryService = categoryService;
        }
        public void AddProduct(string name, decimal purchasePrice, decimal salePrice, string description, int quantity, Guid categoryId)
        {
            ValidationHelper.ValidateProductName(name);
            ValidationHelper.ValidationProductPrice(purchasePrice);
            ValidationHelper.ValidationProductPrice(salePrice);

            if (salePrice < purchasePrice)
            {
                throw new Exception("Sale price cannot be less than purchase price.");
            }
            if (quantity <= 0)
            {
                throw new Exception("Quantity cannot be 0 or negative");
            }
            var category = _categoryService.GetAll().FirstOrDefault(c => c.Id == categoryId);

            var existingProducts = GetAll();
            if (existingProducts.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && p.CategoryId == categoryId))
            {
                throw new ProductAlreadyExistsException();
            }
            var product = new Product(name, purchasePrice, salePrice, description, quantity, categoryId);
            _productRepo.Add(product);
        }
        public void UpdateProduct(Guid id, string name, decimal purchasePrice, decimal salePrice, string description, int quantity, Guid categoryId)
        {
            ValidationHelper.ValidateProductName(name);
            ValidationHelper.ValidationProductPrice(purchasePrice);
            ValidationHelper.ValidationProductPrice(salePrice);
            if (salePrice < purchasePrice)
            {
                throw new Exception("Sale price cannot be less than purchase price.");
            }
            if (quantity <= 0)
            {
                throw new Exception("Quantity cannot be 0 or negative");
            }
            var products = GetAll();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new Exception("Product not fouund");
            }
            var category = _categoryService.GetAll().FirstOrDefault(c => c.Id == categoryId);
            if (products.Any(p => p.Id != id && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && p.CategoryId == categoryId))
            {
                throw new ProductAlreadyExistsException();
            }
            product.Name = name;
            product.PurchasePrice = purchasePrice;
            product.SalePrice = salePrice;
            product.Description = description;
            product.Quantity = quantity;
            product.CategoryId = categoryId;

            _productRepo.Update(product);
        }
        public void DeleteProduct(Guid id)
        {
            _productRepo.Delete(id);
        }
        public Product? GetById(Guid id)
        {
            return _productRepo.GetAll().FirstOrDefault(p => p.Id == id);
        }
        public List<Product> GetAll()
        {
            return _productRepo.GetAll();
        }
    }
}
