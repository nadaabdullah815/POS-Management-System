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
        public void AddProduct(Guid productId)
        {
            var product = _productService.GetById(productId);
            var items = _currentOrder.Items;
            /*
             * search in the list if the product already existing in the order increase the qty
             * else add it to the order
             */
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].ProductId == productId)
                {
                    var item = items[i];
                    item.Quantity++;
                    items[i] = item;
                    UpdateTotal();
                    return;
                    //ReadMe : OrderService
                }
            }
            items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.SalePrice,
                Quantity = 1
            });
            UpdateTotal();
        }
        // for add quantity from products form
        public void AddProduct(Guid productId, int quantity)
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
        }

        public void DecreaseProduct(Guid productId)
        {
            var items = _currentOrder.Items;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].ProductId == productId)
                {
                    var item = items[i];
                    item.Quantity--;
                    if (item.Quantity == 0)
                    {
                        items.RemoveAt(i);
                    }
                    else
                    {
                        items[i] = item;
                    }
                    UpdateTotal();
                    return;
                    //ReadMe : OrderService
                }
            }
        }
        public bool RemoveProduct(Guid productId)
        {
            var items = _currentOrder.Items;

            var index = items.FindIndex(i => i.ProductId == productId);
            if (index == -1)
                return false;

            items.RemoveAt(index);
            UpdateTotal();
            return true;
        }

        private Order CreateNewOrder()
        {
            return new Order();
        }
        private void UpdateTotal()
        {
            //using extension method
            _currentOrder.TotalPrice = _currentOrder.Items.CalculateTotal();
        }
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
