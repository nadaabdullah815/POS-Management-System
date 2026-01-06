using Adavanced_programming_project.Exceptions;
using Adavanced_programming_project.Factories;
using Adavanced_programming_project.Models;
using Adavanced_programming_project.Models.@enum;
using Adavanced_programming_project.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adavanced_programming_project.Views
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txt_username.Text.Trim();
                string password = txt_password.Text;
                var userService = ServiceFactory.GetUserService();
                User loggedUser = userService.Login(user, password);
                Home_Form home = new Home_Form(loggedUser);
                home.ShowDialog();
                this.Close();
            }
            catch (InvalidLoginException ex)
            {
                MessageBox.Show(ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
