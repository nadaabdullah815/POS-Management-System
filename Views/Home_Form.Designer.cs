namespace Adavanced_programming_project.Views
{
    partial class Home_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            btn_back = new Button();
            btn_control = new Button();
            btn_Cart = new Button();
            btn_products = new Button();
            pictureBox1 = new PictureBox();
            panel_main = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btn_back);
            panel1.Controls.Add(btn_control);
            panel1.Controls.Add(btn_Cart);
            panel1.Controls.Add(btn_products);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(372, 706);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(91, 146);
            label1.Name = "label1";
            label1.Size = new Size(187, 17);
            label1.TabIndex = 6;
            label1.Text = "M a n a g e r W e a r h o u s e";
            // 
            // btn_back
            // 
            btn_back.BackColor = SystemColors.ActiveBorder;
            btn_back.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_back.Location = new Point(0, 400);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(372, 67);
            btn_back.TabIndex = 4;
            btn_back.Text = "Back";
            btn_back.UseVisualStyleBackColor = false;
            // 
            // btn_control
            // 
            btn_control.BackColor = SystemColors.ActiveBorder;
            btn_control.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_control.Location = new Point(0, 327);
            btn_control.Name = "btn_control";
            btn_control.Size = new Size(372, 67);
            btn_control.TabIndex = 3;
            btn_control.Text = "Control Panel";
            btn_control.UseVisualStyleBackColor = false;
            // 
            // btn_Cart
            // 
            btn_Cart.BackColor = SystemColors.ActiveBorder;
            btn_Cart.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Cart.Location = new Point(0, 254);
            btn_Cart.Name = "btn_Cart";
            btn_Cart.Size = new Size(372, 67);
            btn_Cart.TabIndex = 2;
            btn_Cart.Text = "Cart Shopping";
            btn_Cart.UseVisualStyleBackColor = false;
            btn_Cart.Click += btn_Cart_Click_1;
            // 
            // btn_products
            // 
            btn_products.BackColor = SystemColors.ActiveBorder;
            btn_products.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_products.Location = new Point(0, 181);
            btn_products.Name = "btn_products";
            btn_products.Size = new Size(372, 67);
            btn_products.TabIndex = 1;
            btn_products.Text = "Products";
            btn_products.UseVisualStyleBackColor = false;
            btn_products.Click += btn_products_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.letter_nm_or_mn_logo_vector;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(366, 172);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel_main
            // 
            panel_main.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel_main.Location = new Point(377, 5);
            panel_main.Name = "panel_main";
            panel_main.Size = new Size(1036, 703);
            panel_main.TabIndex = 1;
            // 
            // Home_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1413, 709);
            Controls.Add(panel_main);
            Controls.Add(panel1);
            Name = "Home_Form";
            Text = "Home_Form";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn_Cart;
        private Button btn_products;
        private PictureBox pictureBox1;
        private Button btn_back;
        private Button btn_control;
        private Panel panel_main;
        private Label label1;
    }
}