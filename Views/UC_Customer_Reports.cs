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
    public partial class UC_Customer_Reports : UserControl
    {
        private readonly ReportService _reportService;
        public UC_Customer_Reports()
        {
            InitializeComponent();
            _reportService = ServiceFactory.GetReportService();
        }

        private void btn_show_Click(object sender, EventArgs e)
        {
            string customerName = txt_customer_name.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter customer name.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var report = _reportService.GetCustomerReport(customerName);

                if (report.Invoices.Count == 0)
                {
                    MessageBox.Show("No invoices found for this customer.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                dgv_invoices.DataSource = report.Invoices;


                dgv_items_invoice.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_invoices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_invoices.CurrentRow?.DataBoundItem is Invoice invoice)
            {
                dgv_items_invoice.DataSource = invoice.Items.Select(i => new
                {
                    i.ProductName,
                    i.Quantity,
                    UnitPrice = i.UnitPrice.ToString("C2"),
                    TotalPrice = i.TotalPrice.ToString("C2")
                }).ToList();
            }
        }
    }
}
