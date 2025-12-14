using Adavanced_programming_project.Exceptions;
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
        public CategoryService(IRepository<Category> categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        public void AddCategory (string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !IsVallidName(name))
            {
                throw new InvalidCategoryNameException();
            }
            var categories = GetAll();
            if (categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new CategoryAlreadyExistsException();
            }

            var category = new Category(name);
            _categoryRepo.Add(category);
        }
        public void UpdateCategory(Guid id, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !IsVallidName(name))
            {
                throw new InvalidCategoryNameException();
            }
            var categories = GetAll();
            var category = categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                throw new Exception("Category not found");
            }
            if (categories.Any(c => c.Id != id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new CategoryAlreadyExistsException();
            }
            category.Name = name;
            _categoryRepo.Update(category);
        }
        public void DeleteCategory(Guid id)
        {
            _categoryRepo.Delete(id);
        }
        public List<Category> GetAll()
        {
            return _categoryRepo.GetAll();
        }
        private bool IsVallidName(string name)
        {
            return Regex.IsMatch(name, @"^[^0-9]\w*$");
        }
    }
}
