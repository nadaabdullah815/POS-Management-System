using Adavanced_programming_project.Factories;
using Adavanced_programming_project.Models;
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
    public partial class UC_Order : UserControl
    {
        private readonly OrderService _orderService;
        private readonly InvoiceService _invoiceService;
        private readonly CheckoutService _checkoutService;
        public UC_Order()
        {
            InitializeComponent();
            _orderService = ServiceFactory.GetOrderService();
            _invoiceService = ServiceFactory.GetInvoiceService();
            _checkoutService = ServiceFactory.GetCheckoutService();
            LoadCategoriesCombo();
            RefreshOrder();
        }
        private void RefreshOrder()
        {
            dgv_order.DataSource = null;
            dgv_order.DataSource = _orderService.GetCurrentOrder().Items;
            dgv_order.Columns["ProductId"].Visible = false;
            label_total_price.Text = _orderService.GetCurrentOrder().TotalPrice.ToString("C");
        }
        private void LoadCategoriesCombo()
        {
            cmb_payment_type.DataSource = null;
            cmb_payment_type.Items.AddRange(new string[]
            {
                "Cash",
                "Credit Card"
            }); cmb_payment_type.DisplayMember = "Name";
            cmb_payment_type.ValueMember = "Id";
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
        public event Action<Invoice> OnInvoiceCreated;
        private void btn_buying_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_name.Text))
                {
                    MessageBox.Show(
                        "Please enter customer name.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (cmb_payment_type.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please select payment type.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                var order = _orderService.GetCurrentOrder();

                if (order.Items.Count == 0)
                {
                    MessageBox.Show("Cart is empty!");
                    return;
                }

                var invoice = _invoiceService.CreateInvoice(order);

                var invoiceText = _invoiceService.BuildInvoiceText(invoice);
                MessageBox.Show(invoiceText, "Invoice");

                // تفريغ السلة
                _orderService.ClearOrder();
                OnInvoiceCreated?.Invoke(invoice);

                RefreshOrder();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
