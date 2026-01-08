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
    public partial class Control_Form : Form
    {
        public Control_Form()
        {
            InitializeComponent();
        }

       


        public void LoadUserControl(UserControl uc)
        {
            panel_main2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel_main2.Controls.Add(uc);
        }



        private void btn_management_cate_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Categories_Manag());
        }

        private void btn_managemen_pro_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Products_Manag());
        }

        private void btn_monthly_reports_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Monthly_Reports());
        }

        private void btn_customer_reports_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Customer_Reports());
        }

        private void btn_users_manag_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Users_Manag());
        }
    }
}
