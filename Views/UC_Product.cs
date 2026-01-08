using Adavanced_programming_project.Factories;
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
    public partial class UC_Product : UserControl
    {
        private readonly CategoryService _categoryService;
        private readonly ProductService _productService;
        private readonly OrderService _orderService;
        public UC_Product()
        {
            InitializeComponent();
            _categoryService = ServiceFactory.GetCategoryService();
            _productService = ServiceFactory.GetProductService();
            _orderService = ServiceFactory.GetOrderService();

            LoadCategories();
        }
        private void LoadCategories()
        {
            var categories = _categoryService.GetAll();

            cmb_categories.DataSource = categories;
            cmb_categories.DisplayMember = "Name";
            cmb_categories.ValueMember = "Id";
        }
        private void LoadProductsByCategory(Guid categoryId)
        {
            var products = _productService
                .GetAll()
                .Where(p => p.CategoryId == categoryId)
                .ToList();

            dgv_products.DataSource = products;
            dgv_products.Columns["Id"].Visible = false;
            dgv_products.Columns["PurchasePrice"].Visible = false;
            dgv_products.Columns["CategoryId"].Visible = false;
            dgv_products.Columns["SalePrice"].HeaderText = "Price";
        }

        private Guid? _selectedCategoryId;
        private void cmb_categories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_categories.SelectedItem is Category selectedCategory)
            {
                _selectedCategoryId = selectedCategory.Id;
                LoadProductsByCategory(selectedCategory.Id);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (dgv_products.CurrentRow == null)
            {
                MessageBox.Show("Please select a product");
                return;
            }
            //TryParse : convert from string to int, if success (true): value -> quantity, if fail (false) quantity = 0
            if (!int.TryParse(txt_qty.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Invalid quantity");
                return;
            }
            var selectedProduct = (Product)dgv_products.CurrentRow.DataBoundItem;

            try
            {
                _orderService.AddProduct(selectedProduct.Id, quantity);
                if (_selectedCategoryId.HasValue)
                {
                    LoadProductsByCategory(_selectedCategoryId.Value);
                }
                MessageBox.Show("Added successfully");
                txt_qty.Clear();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
