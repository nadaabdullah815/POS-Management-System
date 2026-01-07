using Adavanced_programming_project.Extensions;
using Adavanced_programming_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adavanced_programming_project.Services
{
    internal class OrderService
    {
        private readonly ProductService _productService;
        private Order _currentOrder;
        public OrderService(ProductService productService)
        {
            _productService = productService;
            _currentOrder = CreateNewOrder();
        }
        // for + button in the cart
        public void IncreaseQuantity(Guid productId)
        {
            var product = _productService.GetById(productId);
            var itemIndex = _currentOrder.Items.FindIndex(i => i.ProductId == productId);

            if (itemIndex == -1)
                throw new Exception("Product not found in cart");

            var item = _currentOrder.Items[itemIndex];

            if (item.Quantity >= product.Quantity)
                throw new Exception("Not enough stock available");

            item.Quantity++;
            _currentOrder.Items[itemIndex] = item;

            UpdateTotal();
        }
        // for add quantity from products form
        public void AddProduct(Guid productId, int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Quantity must be greater than zero");

            var product = _productService.GetById(productId);
            var items = _currentOrder.Items;

            // تحقق إذا المنتج موجود بالسلة
            var existingItem = items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem.ProductId != Guid.Empty)
            {
                throw new Exception("This product is already in the cart.");
            }

            // تحقق إذا الكمية المطلوبة أكبر من المخزون
            if (quantity > product.Quantity)
                throw new Exception("Quantity exceeds stock");

            items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.SalePrice,
                Quantity = quantity
            });

            UpdateTotal();
        }


        /* public void AddProduct(Guid productId, int quantity)
         {
             if (quantity <= 0)
                 throw new Exception("Quantity must be greater than zero");

             var product = _productService.GetById(productId);
             var items = _currentOrder.Items;

             for (int i = 0; i < items.Count; i++)
             {
                 if (items[i].ProductId == productId)
                 {
                     var item = items[i];
                     item.Quantity += quantity;

                     if (item.Quantity > product.Quantity)
                         throw new Exception("Quantity exceeds stock");

                     items[i] = item;
                     UpdateTotal();
                     return;
                 }
             }

             if (quantity > product.Quantity)
                 throw new Exception("Quantity exceeds stock");

             items.Add(new OrderItem
             {
                 ProductId = product.Id,
                 ProductName = product.Name,
                 UnitPrice = product.SalePrice,
                 Quantity = quantity
             });

             UpdateTotal();
         } */

        public void DecreaseProduct(Guid productId)
        {
            var items = _currentOrder.Items;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].ProductId == productId)
                {
                    var item = items[i];
                    item.Quantity--;
                    items[i] = item;
                    UpdateTotal();
                    return;
                    //ReadMe : OrderService
                }
            }
        }
        public void RemoveProduct(Guid productId)
        {
            var items = _currentOrder.Items;
            var index = items.FindIndex(i => i.ProductId == productId);
            items.RemoveAt(index);
            UpdateTotal();
        }

        private Order CreateNewOrder()
        {
            return new Order();
        }

        private decimal UpdateTotal()
        {
            return _currentOrder.Items.Sum(i => i.TotalPrice);
        }

        //private void UpdateTotal()
        //{
        //    //using extension method
        //    _currentOrder.TotalPrice = _currentOrder.Items.CalculateTotal();
        //}
        public Order GetCurrentOrder()
        {
            return _currentOrder;
        }
        public void ClearOrder()
        {
            _currentOrder = CreateNewOrder();
        }
    }
}
