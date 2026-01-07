namespace Adavanced_programming_project.Views
{
    partial class Control_Form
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
            btn_customer_reports = new Button();
            label1 = new Label();
            btn_back = new Button();
            btn_monthly_reports = new Button();
            btn_products_manag = new Button();
            btn_categories_manag = new Button();
            pictureBox1 = new PictureBox();
            panel_main2 = new Panel();
            btn_users_manag = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(btn_users_manag);
            panel1.Controls.Add(btn_customer_reports);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btn_back);
            panel1.Controls.Add(btn_monthly_reports);
            panel1.Controls.Add(btn_products_manag);
            panel1.Controls.Add(btn_categories_manag);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(372, 718);
            panel1.TabIndex = 1;
            // 
            // btn_customer_reports
            // 
            btn_customer_reports.BackColor = SystemColors.ActiveBorder;
            btn_customer_reports.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_customer_reports.Location = new Point(0, 473);
            btn_customer_reports.Name = "btn_customer_reports";
            btn_customer_reports.Size = new Size(372, 67);
            btn_customer_reports.TabIndex = 7;
            btn_customer_reports.Text = "Customer Reports";
            btn_customer_reports.UseVisualStyleBackColor = false;
            btn_customer_reports.Click += btn_customer_reports_Click;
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
            btn_back.Location = new Point(0, 546);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(372, 67);
            btn_back.TabIndex = 4;
            btn_back.Text = "Back";
            btn_back.UseVisualStyleBackColor = false;
            // 
            // btn_monthly_reports
            // 
            btn_monthly_reports.BackColor = SystemColors.ActiveBorder;
            btn_monthly_reports.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_monthly_reports.Location = new Point(0, 400);
            btn_monthly_reports.Name = "btn_monthly_reports";
            btn_monthly_reports.Size = new Size(372, 67);
            btn_monthly_reports.TabIndex = 3;
            btn_monthly_reports.Text = "Monthly Reports";
            btn_monthly_reports.UseVisualStyleBackColor = false;
            btn_monthly_reports.Click += btn_monthly_reports_Click;
            // 
            // btn_products_manag
            // 
            btn_products_manag.BackColor = SystemColors.ActiveBorder;
            btn_products_manag.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_products_manag.Location = new Point(0, 254);
            btn_products_manag.Name = "btn_products_manag";
            btn_products_manag.Size = new Size(372, 67);
            btn_products_manag.TabIndex = 2;
            btn_products_manag.Text = "Products Managment";
            btn_products_manag.UseVisualStyleBackColor = false;
            btn_products_manag.Click += btn_managemen_pro_Click;
            // 
            // btn_categories_manag
            // 
            btn_categories_manag.BackColor = SystemColors.ActiveBorder;
            btn_categories_manag.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_categories_manag.Location = new Point(0, 181);
            btn_categories_manag.Name = "btn_categories_manag";
            btn_categories_manag.Size = new Size(372, 67);
            btn_categories_manag.TabIndex = 1;
            btn_categories_manag.Text = "Categories Management";
            btn_categories_manag.UseVisualStyleBackColor = false;
            btn_categories_manag.Click += btn_management_cate_Click_1;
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
            // panel_main2
            // 
            panel_main2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel_main2.Location = new Point(378, 3);
            panel_main2.Name = "panel_main2";
            panel_main2.Size = new Size(989, 715);
            panel_main2.TabIndex = 2;
            // 
            // btn_users_manag
            // 
            btn_users_manag.BackColor = SystemColors.ActiveBorder;
            btn_users_manag.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_users_manag.Location = new Point(0, 327);
            btn_users_manag.Name = "btn_users_manag";
            btn_users_manag.Size = new Size(372, 67);
            btn_users_manag.TabIndex = 8;
            btn_users_manag.Text = "Users Managment";
            btn_users_manag.UseVisualStyleBackColor = false;
            btn_users_manag.Click += btn_users_manag_Click;
            // 
            // Control_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1369, 718);
            Controls.Add(panel_main2);
            Controls.Add(panel1);
            Name = "Control_Form";
            Text = "Control_Form";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btn_back;
        private Button btn_monthly_reports;
        private Button btn_products_manag;
        private Button btn_categories_manag;
        private PictureBox pictureBox1;
        private Panel panel_main2;
        private Button btn_customer_reports;
        private Button btn_users_manag;
    }
}