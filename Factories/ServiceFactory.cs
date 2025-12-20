using Adavanced_programming_project.Models;
using Adavanced_programming_project.Repositories;
using Adavanced_programming_project.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Factories
{
    internal static class ServiceFactory
    {
        private static CategoryService _categoryService;
        private static ProductService _productService;
        private static UserService _userService;
        public static CategoryService GetCategoryService()
        {
            if (_categoryService == null)
            {
                CreateServices();
            }
            return _categoryService;
        }
        public static ProductService GetProductService()
        {
            if (_productService == null)
            {
                CreateServices();
            }
            return _productService;
        }
        public static UserService GetUserService()
        {
            if (_userService == null)
            {
                CreateServices();
            }
            return _userService;
        }
        private static void CreateServices()
        {
            var categoryRepo = new FileCategoryRepository();
            var productRepo = new FileProductRepository();
            var userRepo = new FileUserRepository();

            _categoryService = new CategoryService(categoryRepo);
            _productService = new ProductService(productRepo, _categoryService);
            _userService = new UserService(userRepo);

            _categoryService.SetProductService(_productService);
            // seed manager for first app run
            if (!_userService.GetAll().Exists(u => u.Role == UserRole.Manager))
            {
                var manager = new User("admin", "admin123", UserRole.Manager);
                _userService.AddManager(manager);
            }
        }
    }
}
