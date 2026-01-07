using Adavanced_programming_project.Exceptions;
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
    public partial class UC_Products_Manag : UserControl
    {
        private readonly CategoryService _categoryService;
        private readonly ProductService _productService;
        public UC_Products_Manag()
        {
            InitializeComponent();
            _categoryService = ServiceFactory.GetCategoryService();
            _productService = ServiceFactory.GetProductService();
            LoadCategoriesCombo();
            cmb_categories.SelectedIndexChanged += comboBox_categories_SelectedIndexChanged;
        }
        private void LoadCategoriesCombo()
        {
            var categories = _categoryService.GetAll();
            cmb_categories.DataSource = categories;
            cmb_categories.DisplayMember = "Name";
            cmb_categories.ValueMember = "Id";
            cmb_categories.SelectedIndex = -1;
        }

        private void LoadProductsByCategory(Guid categoryId)
        {
            var products = _productService.GetAll()
                            .Where(p => p.CategoryId == categoryId)
                            .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = products;
            dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["CategoryId"].Visible = false;
        }

        private void comboBox_categories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_categories.SelectedItem is Category selectedCategory)
            {
                LoadProductsByCategory(selectedCategory.Id);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Product selectedProduct)
            {
                txt_product_name.Text = selectedProduct.Name;
                txt_quantity.Text = selectedProduct.Quantity.ToString();
                txt_purchase_price.Text = selectedProduct.PurchasePrice.ToString("C");
                txt_sale_price.Text = selectedProduct.SalePrice.ToString("C");
                txt_desc.Text = selectedProduct.Description;
                cmb_categories.SelectedValue = selectedProduct.CategoryId;
            }
        }

        private void btn_add_pro_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_product_name.Text) ||
                    string.IsNullOrWhiteSpace(txt_quantity.Text) ||
                    string.IsNullOrWhiteSpace(txt_purchase_price.Text) ||
                    string.IsNullOrWhiteSpace(txt_sale_price.Text) ||
                    string.IsNullOrWhiteSpace(txt_desc.Text) ||
                    cmb_categories.SelectedItem == null)
                {
                    MessageBox.Show("Please fill in all product details.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = txt_product_name.Text.Trim();
                int quantity = int.Parse(txt_quantity.Text.Trim());
                decimal purchasePrice = decimal.Parse(txt_purchase_price.Text.Trim());
                decimal salePrice = decimal.Parse(txt_sale_price.Text.Trim());
                string description = txt_desc.Text.Trim();
                Guid categoryId = ((Category)cmb_categories.SelectedItem).Id;

                _productService.AddProduct(name, purchasePrice, salePrice, description, quantity, categoryId);

                LoadProductsByCategory(categoryId);

                txt_product_name.Clear();
                txt_quantity.Clear();
                txt_purchase_price.Clear();
                txt_sale_price.Clear();
                txt_desc.Clear();
                MessageBox.Show("Product added successfully!");
            }
            catch (ProductAlreadyExistsException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidProductNameException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidProductPriceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_edit_pro_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProduct = (Product)dataGridView1.CurrentRow.DataBoundItem;

            if (string.IsNullOrWhiteSpace(txt_product_name.Text) ||
                string.IsNullOrWhiteSpace(txt_quantity.Text) ||
                string.IsNullOrWhiteSpace(txt_purchase_price.Text) ||
                string.IsNullOrWhiteSpace(txt_sale_price.Text) ||
                string.IsNullOrWhiteSpace(txt_desc.Text))
            {
                MessageBox.Show("Please fill in all product details.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txt_quantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Invalid quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txt_purchase_price.Text, out decimal purchasePrice) || purchasePrice < 0)
            {
                MessageBox.Show("Invalid purchase price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txt_sale_price.Text, out decimal salePrice) || salePrice < 0)
            {
                MessageBox.Show("Invalid sale price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!(cmb_categories.SelectedItem is Category selectedCategory))
            {
                MessageBox.Show("Please select a category.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _productService.UpdateProduct(
                    selectedProduct.Id,
                    txt_product_name.Text.Trim(),
                    purchasePrice,
                    salePrice,
                    txt_desc.Text.Trim(),
                    quantity,
                    selectedCategory.Id
                );
                MessageBox.Show("Product updated successfully!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductsByCategory(selectedCategory.Id);
            }
            catch (ProductAlreadyExistsException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidProductNameException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidProductPriceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_remove_pro_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var selectedProduct = (Product)dataGridView1.CurrentRow.DataBoundItem;
            var confirm = MessageBox.Show(
                $"Are you sure you want to delete '{selectedProduct.Name}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _productService.DeleteProduct(selectedProduct.Id);
                    LoadProductsByCategory(selectedProduct.CategoryId);
                    MessageBox.Show("Product deleted successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                return;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            MessageBox.Show("All changes saved!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Product selectedProduct)
            {
                txt_product_name.Text = selectedProduct.Name;
                txt_quantity.Text = selectedProduct.Quantity.ToString();
                txt_purchase_price.Text = selectedProduct.PurchasePrice.ToString();
                txt_sale_price.Text = selectedProduct.SalePrice.ToString();
                txt_desc.Text = selectedProduct.Description;
                cmb_categories.SelectedValue = selectedProduct.CategoryId;
            }
        }
    }
}