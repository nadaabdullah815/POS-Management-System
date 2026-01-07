using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Factories;
using Adavanced_programming_project.Models;
using Adavanced_programming_project.Services;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.CodeDom;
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
    public partial class UC_Users_Manag : UserControl
    {
        private readonly UserService _userService;
        public UC_Users_Manag()
        {
            InitializeComponent();
            _userService = ServiceFactory.GetUserService();
            LoadUsersGrid();
        }
        private void LoadUsersGrid()
        {
            dgv_users.DataSource = null;
            dgv_users.DataSource = _userService.GetAll();

            dgv_users.Columns["Id"].Visible = false;
            dgv_users.Columns["HashPassword"].Visible = false;
        }

        private void dgv_users_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_users.CurrentRow?.DataBoundItem is Models.User user)
            {
                txt_cash_name.Text = user.UserName;
                txt_cash_pass.Text = "";
            }
        }

        private void btn_add_cash_Click(object sender, EventArgs e)
        {
            string userName = txt_cash_name.Text.Trim();
            string password = txt_cash_pass.Text;
            try
            {
                _userService.AddCashier(userName, password);
                LoadUsersGrid();
                txt_cash_name.Clear();
                txt_cash_pass.Clear();
            }
            catch (InvalidPasswordException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_update_cash_Click(object sender, EventArgs e)
        {
            if (dgv_users.CurrentRow?.DataBoundItem is not Models.User selectedUser)
            {
                MessageBox.Show("Please select a user to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string newName = txt_cash_name.Text.Trim();
            string newPassword = txt_cash_pass.Text;
            try
            {
                _userService.UpdateCashier(selectedUser.Id, newName, newPassword);
                LoadUsersGrid();
                txt_cash_name.Clear();
                txt_cash_pass.Clear();
            }
            catch (InvalidPasswordException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_cash_Click(object sender, EventArgs e)
        {
            if (dgv_users.CurrentRow?.DataBoundItem is not Models.User selectedUser)
            {
                MessageBox.Show("Please select a user to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show($"Are you sure you want to delete user '{selectedUser.UserName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;
            try
            {
                _userService.DeleteCashier(selectedUser.Id);
                LoadUsersGrid();
                txt_cash_name.Clear();
                txt_cash_pass.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            MessageBox.Show("All changes saved!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
