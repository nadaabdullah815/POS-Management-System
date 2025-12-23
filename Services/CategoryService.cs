using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Helpers;
using Adavanced_programming_project.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services
{
    internal class CategoryService
    {
        private readonly IRepository<Category> _categoryRepo;
        private ProductService _productService;
        public CategoryService(IRepository<Category> categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        /*
         * for Delete Method
         * because I want to delete the products that belongs to the category
         */
        public void SetProductService(ProductService productService)
        {
            _productService = productService;
        }
        public void AddCategory (string name)
        {
            ValidationHelper.ValidateCategoryName(name);
            var categories = GetAll();

            if (categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new CategoryAlreadyExistsException();
            }

            var category = new Category(name);
            _categoryRepo.Add(category);
        }
        public void UpdateCategory(Guid id, string newName)
        {
            ValidationHelper.ValidateCategoryName(newName);
            var categories = GetAll();
            var category = categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                throw new Exception("Category not found");
            }
            if (categories.Any(c => c.Id != id && c.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new CategoryAlreadyExistsException();
            }
            category.Name = newName;
            _categoryRepo.Update(category);
        }
        public void DeleteCategory(Guid id)
        {
            var products = _productService.GetAll().Where(p => p.CategoryId == id).ToList();
            foreach (var product in products)
            {
                _productService.DeleteProduct(product.Id);
            }
            _categoryRepo.Delete(id);
        }
        public List<Category> GetAll()
        {
            return _categoryRepo.GetAll();
        }
    }
}
