using Adavanced_programming_project.Models;
using Adavanced_programming_project.Models.@enum;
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
        private static OrderService _orderService;
        private static InvoiceService _invoiceService;
        public static CheckoutService _checkoutService;
        public static ReportService _reportService;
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
        public static OrderService GetOrderService()
        {
            if (_orderService == null)
            {
                CreateServices();
            }
            return _orderService;
        }
        public static InvoiceService GetInvoiceService()
        {
            if (_invoiceService == null)
            {
                CreateServices();
            }
            return _invoiceService;
        }
        public static CheckoutService GetCheckoutService()
        {
            if (_checkoutService == null)
            {
                CreateServices();
            }
            return _checkoutService;
        }
        public static ReportService GetReportService()
        {
            if (_reportService == null)
            {
                CreateServices();
            }
            return _reportService;
        }
        private static void CreateServices()
        {
            //Repository
            var categoryRepo = new FileCategoryRepository();
            var productRepo = new FileProductRepository();
            var userRepo = new FileUserRepository();
            var invoiceRepo = new FileInvoiceRepository();

            //Services
            _categoryService = new CategoryService(categoryRepo);
            _productService = new ProductService(productRepo, _categoryService);
            _userService = new UserService(userRepo);
            _orderService = new OrderService(_productService);
            _invoiceService = new InvoiceService(invoiceRepo);
            _checkoutService = new CheckoutService(_invoiceService);
            _reportService = new ReportService(invoiceRepo);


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
