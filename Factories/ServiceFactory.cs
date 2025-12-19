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
        private static void CreateServices()
        {
            var categoryRepo = new FileCategoryRepository();
            var productRepo = new FileProductRepository();

            _categoryService = new CategoryService(categoryRepo);
            _productService = new ProductService(productRepo, _categoryService);

            _categoryService.SetProductService(_productService);
        }
    }
}
