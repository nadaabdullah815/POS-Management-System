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
    public partial class UC_Invoice : UserControl
    {
        private readonly InvoiceService _invoiceService;
        private readonly Guid _invoiceId;
        private readonly string _paymentType;
        private Invoice _invoice;
        public UC_Invoice(Invoice invoice)
        {
            InitializeComponent();
            _invoiceService = ServiceFactory.GetInvoiceService();
            
            //_paymentType = paymentType.ToString();
            _invoice = invoice;
            LoadInvoice();
        }
        private void LoadInvoice()
        {
            try
            {
                var invoice = _invoiceService.GetInvoiceById(_invoiceId);

                label_name.Text = invoice.CustomerName;
                label_date.Text = invoice.CreatedAt.ToString("dd/MM/yyyy");
                label_total_price.Text = invoice.TotalPrice.ToString("C2");
                label_payment_type.Text = _paymentType;

                dgv_invoice.DataSource = null;
                dgv_invoice.DataSource = invoice.Items
                    .Select(i => new
                    {
                        i.ProductName,
                        i.Quantity,
                        UnitPrice = i.UnitPrice.ToString("C2"),
                        TotalPrice = i.TotalPrice.ToString("C2")
                    })
                    .ToList();
                dgv_invoice.ReadOnly = true;
                dgv_invoice.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading invoice: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_done_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }
    } 
}

