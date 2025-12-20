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
        public Home_Form()
        {
            InitializeComponent();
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


        // private void btn_controlpanel_Click(object sender, EventArgs e)
        //{
        //  Control_Panel move = new Control_Panel();
        //move.ShowDialog();
        // this.Close();
        //}




    }
}
