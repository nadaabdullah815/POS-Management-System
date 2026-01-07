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
    public partial class UC_Management_Cate : UserControl
    {
        private readonly CategoryService _categoryService;
        public UC_Management_Cate()
        {
            InitializeComponent();
            _categoryService = ServiceFactory.GetCategoryService();

            LoadCategoriesGrid();
            LoadCategoriesCombo();
        }

        private void LoadCategoriesGrid()
        {
            var categories = _categoryService.GetAll();

            dgv_categories.DataSource = null;
            dgv_categories.DataSource = categories;
            dgv_categories.Columns["Id"].Visible = false;
        }

        private void LoadCategoriesCombo()
        {
            comboBox_categories.DataSource = null;
            comboBox_categories.DataSource = _categoryService.GetAll();
            comboBox_categories.DisplayMember = "Name";
            comboBox_categories.ValueMember = "Id";
        }

        private void dgv_categories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_categories.CurrentRow?.DataBoundItem is Category category)
            {
                txt_category_name.Text = category.Name;
                comboBox_categories.SelectedValue = category.Id;
            }
        }


        //btn Add
        private void btn_add_cate_Click(object sender, EventArgs e)
        {
            string name = txt_category_name.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            try
            {
                _categoryService.AddCategory(name);
                LoadCategoriesGrid();
                LoadCategoriesCombo();
                txt_category_name.Clear();
            }
            catch (CategoryAlreadyExistsException)
            {
                MessageBox.Show("This category already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        //btn Update
        private void btn_update_cate_Click(object sender, EventArgs e)
        {
            if (dgv_categories.CurrentRow?.DataBoundItem is Category category)
            {
                string newName = txt_category_name.Text.Trim();
                if (string.IsNullOrEmpty(newName))
                {
                    MessageBox.Show("Please enter a new category name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    _categoryService.UpdateCategory(category.Id, newName);
                    LoadCategoriesGrid();
                    LoadCategoriesCombo();
                    txt_category_name.Clear();
                }
                catch (CategoryAlreadyExistsException)
                {
                    MessageBox.Show("A category with this name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a category to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        //btn Delete
        private void btn_delete_cate_Click(object sender, EventArgs e)
        {
            if (dgv_categories.CurrentRow?.DataBoundItem is Category category)
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete '{category.Name}' with all products ?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        _categoryService.DeleteCategory(category.Id); // استدعاء السيرفيس للحذف
                        LoadCategoriesGrid();    // تحديث DataGridView
                        LoadCategoriesCombo();   // تحديث ComboBox
                        txt_category_name.Clear(); // مسح TextBox بعد الحذف
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a category to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        //confirm save
        private void btn_save_Click(object sender, EventArgs e)
        {

            MessageBox.Show("All changes saved!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

