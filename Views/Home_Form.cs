using Adavanced_programming_project.Models;
using Adavanced_programming_project.Models.@enum;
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
    public partial class Home_Form : Form
    {
        private User _loggedUser;
        public Home_Form()
        {
            InitializeComponent();
        }
        public Home_Form(User loggedUser)
        {
            InitializeComponent();
            _loggedUser = loggedUser;
            ApplyPermissions();
        }
        private void ApplyPermissions()
        {
            if (_loggedUser.Role == UserRole.Cashier)
            {
                btn_control.Enabled = false;
            }
            else if (_loggedUser.Role == UserRole.Manager)
            {
                btn_control.Enabled = true;
            }
        }

        public void LoadUserControl(UserControl uc)
        {
            panel_main.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel_main.Controls.Add(uc);
        }

        private void btn_products_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Product());
        }


        private void btn_Cart_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Cart());
        }

        private void btn_control_Click(object sender, EventArgs e)
        {
            Control_Form frm = new Control_Form();
            frm.Show();
            
        }


        // private void btn_controlpanel_Click(object sender, EventArgs e)
        //{
        //  Control_Panel move = new Control_Panel();
        //move.ShowDialog();
        // this.Close();
        //}




    }
}
