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
    public partial class UC_Monthly_Reports : UserControl
    {
        private readonly ReportService _reportService;
        public UC_Monthly_Reports()
        {
            InitializeComponent();
            _reportService = ServiceFactory.GetReportService();
            LoadMonths();
            LoadYears();
        }
        private void LoadMonths()
        {
            cmb_month.Items.AddRange(new string[]
            {
        "January","February","March","April","May","June",
        "July","August","September","October","November","December"
            });
        }
        private void LoadYears()
        {
            int currentYear = DateTime.Now.Year;

            for (int y = currentYear; y >= 2000; y--)
                cmb_year.Items.Add(y);
        }
       
        //show Items Invoice
        private void dgv_invoices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_invoices.CurrentRow?.DataBoundItem is Invoice invoice)
            {
                dgv_invoice_items.DataSource = invoice.Items.Select(i => new
                {
                    i.ProductName,
                    i.Quantity,
                    UnitPrice = i.UnitPrice.ToString("C2"),
                    TotalPrice = i.TotalPrice.ToString("C2")
                }).ToList();
            }
        }

        //btn show Invoices
        private void btn_show_Click(object sender, EventArgs e)
        {
            if (cmb_month.SelectedIndex == -1 || cmb_year.SelectedIndex == -1)
            {
                MessageBox.Show("Please select month and year.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int month = cmb_month.SelectedIndex + 1;
                int year = (int)cmb_year.SelectedItem;

                var report = _reportService.GetMonthlyReport(month, year);

                //  عرض الفواتير
                dgv_invoices.DataSource = report.Invoices;

                // السعر الإجمالي
                label_renevue.Text = report.TotalRevenue.ToString("C2");

                //  تفريغ جدول العناصر
                dgv_invoice_items.DataSource = null;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Date",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
