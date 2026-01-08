using Adavanced_programming_project.Factories;
using Adavanced_programming_project.Models;
using Adavanced_programming_project.Models.@enum;
using Adavanced_programming_project.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adavanced_programming_project.Views
{
    public partial class UC_Cart : UserControl
    {
        private readonly OrderService _orderService;
        public UC_Cart()
        {
            InitializeComponent();
            _orderService = ServiceFactory.GetOrderService();
            RefreshOrder();
        }
        private void RefreshOrder()
        {
            dgv_order.DataSource = null;
            dgv_order.DataSource = _orderService.GetCurrentOrder().Items;
            dgv_order.Columns["ProductId"].Visible = false;
            txt_total.Text = _orderService.GetCurrentOrder().TotalPrice.ToString("C");
        }

        private void btn_increase_Click(object sender, EventArgs e)
        {
            if (dgv_order.CurrentRow == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }
            var item = (OrderItem)dgv_order.CurrentRow.DataBoundItem;

            try
            {
                _orderService.IncreaseQuantity(item.ProductId);
                RefreshOrder();  // refresh order
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_reduce_Click(object sender, EventArgs e)
        {
            if (dgv_order.CurrentRow == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            var item = (OrderItem)dgv_order.CurrentRow.DataBoundItem;
            if (item.Quantity == 1)
            {
                var result = MessageBox.Show(
                    "Are you shure you wan't delete the product ?",
                    "Confirm delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _orderService.RemoveProduct(item.ProductId);
                    RefreshOrder();
                }
            }
            else
            {
                _orderService.DecreaseProduct(item.ProductId);
                RefreshOrder();
            }

        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            if (dgv_order.CurrentRow == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }
            var item = (OrderItem)dgv_order.CurrentRow.DataBoundItem;
            _orderService.RemoveProduct(item.ProductId);
            RefreshOrder();
        }
    }
}
