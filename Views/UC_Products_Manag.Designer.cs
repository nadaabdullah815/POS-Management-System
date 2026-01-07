namespace Adavanced_programming_project.Views
{
    partial class UC_Products_Manag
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            txt_sale_price = new TextBox();
            lbl8 = new Label();
            txt_desc = new TextBox();
            label7 = new Label();
            txt_purchase_price = new TextBox();
            label6 = new Label();
            txt_quantity = new TextBox();
            label5 = new Label();
            btn_save = new Button();
            btn_remove_pro = new Button();
            btn_edit_pro = new Button();
            btn_add_pro = new Button();
            txt_product_name = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cmb_categories = new ComboBox();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(txt_sale_price);
            panel1.Controls.Add(lbl8);
            panel1.Controls.Add(txt_desc);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txt_purchase_price);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txt_quantity);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(btn_remove_pro);
            panel1.Controls.Add(btn_edit_pro);
            panel1.Controls.Add(btn_add_pro);
            panel1.Controls.Add(txt_product_name);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmb_categories);
            panel1.Location = new Point(3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(354, 766);
            panel1.TabIndex = 4;
            // 
            // txt_sale_price
            // 
            txt_sale_price.Location = new Point(-3, 433);
            txt_sale_price.Margin = new Padding(2, 2, 2, 2);
            txt_sale_price.Name = "txt_sale_price";
            txt_sale_price.PlaceholderText = "Sale Price";
            txt_sale_price.Size = new Size(354, 27);
            txt_sale_price.TabIndex = 17;
            // 
            // lbl8
            // 
            lbl8.AutoSize = true;
            lbl8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            lbl8.Location = new Point(3, 404);
            lbl8.Margin = new Padding(2, 0, 2, 0);
            lbl8.Name = "lbl8";
            lbl8.Size = new Size(144, 23);
            lbl8.TabIndex = 16;
            lbl8.Text = "Enter Sale Price :";
            // 
            // txt_desc
            // 
            txt_desc.Location = new Point(-3, 498);
            txt_desc.Name = "txt_desc";
            txt_desc.PlaceholderText = "Product Description";
            txt_desc.Size = new Size(354, 27);
            txt_desc.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(-3, 472);
            label7.Name = "label7";
            label7.Size = new Size(228, 23);
            label7.TabIndex = 14;
            label7.Text = "Enter Product  Description :";
            // 
            // txt_purchase_price
            // 
            txt_purchase_price.Location = new Point(-3, 366);
            txt_purchase_price.Name = "txt_purchase_price";
            txt_purchase_price.PlaceholderText = "Purchase Price";
            txt_purchase_price.Size = new Size(354, 27);
            txt_purchase_price.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(0, 340);
            label6.Name = "label6";
            label6.Size = new Size(183, 23);
            label6.TabIndex = 12;
            label6.Text = "Enter Purchase Price :";
            // 
            // txt_quantity
            // 
            txt_quantity.Location = new Point(0, 297);
            txt_quantity.Name = "txt_quantity";
            txt_quantity.PlaceholderText = "Product quantity";
            txt_quantity.Size = new Size(354, 27);
            txt_quantity.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(-3, 271);
            label5.Name = "label5";
            label5.Size = new Size(199, 23);
            label5.TabIndex = 10;
            label5.Text = "Enter Product quantity :";
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.DodgerBlue;
            btn_save.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(-3, 711);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(357, 52);
            btn_save.TabIndex = 9;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_remove_pro
            // 
            btn_remove_pro.BackColor = Color.Gray;
            btn_remove_pro.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_remove_pro.Location = new Point(-3, 653);
            btn_remove_pro.Name = "btn_remove_pro";
            btn_remove_pro.Size = new Size(357, 52);
            btn_remove_pro.TabIndex = 8;
            btn_remove_pro.Text = "Remove a Product";
            btn_remove_pro.UseVisualStyleBackColor = false;
            btn_remove_pro.Click += btn_remove_pro_Click;
            // 
            // btn_edit_pro
            // 
            btn_edit_pro.BackColor = Color.Gray;
            btn_edit_pro.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_edit_pro.Location = new Point(0, 595);
            btn_edit_pro.Name = "btn_edit_pro";
            btn_edit_pro.Size = new Size(354, 52);
            btn_edit_pro.TabIndex = 7;
            btn_edit_pro.Text = "Edit a Product";
            btn_edit_pro.UseVisualStyleBackColor = false;
            btn_edit_pro.Click += btn_edit_pro_Click;
            // 
            // btn_add_pro
            // 
            btn_add_pro.BackColor = Color.Gray;
            btn_add_pro.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add_pro.Location = new Point(-3, 537);
            btn_add_pro.Name = "btn_add_pro";
            btn_add_pro.Size = new Size(357, 52);
            btn_add_pro.TabIndex = 6;
            btn_add_pro.Text = "Add a new Product";
            btn_add_pro.UseVisualStyleBackColor = false;
            btn_add_pro.Click += btn_add_pro_Click;
            // 
            // txt_product_name
            // 
            txt_product_name.Location = new Point(0, 228);
            txt_product_name.Name = "txt_product_name";
            txt_product_name.PlaceholderText = "Product name";
            txt_product_name.Size = new Size(354, 27);
            txt_product_name.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(-3, 202);
            label4.Name = "label4";
            label4.Size = new Size(177, 23);
            label4.TabIndex = 4;
            label4.Text = "Enter Product name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 124);
            label3.Name = "label3";
            label3.Size = new Size(158, 23);
            label3.TabIndex = 3;
            label3.Text = "Select a Category :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 64);
            label2.Name = "label2";
            label2.Size = new Size(170, 23);
            label2.TabIndex = 2;
            label2.Text = "Enter the required :";
            // 
            // cmb_categories
            // 
            cmb_categories.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_categories.FormattingEnabled = true;
            cmb_categories.Location = new Point(0, 150);
            cmb_categories.Name = "cmb_categories";
            cmb_categories.Size = new Size(354, 28);
            cmb_categories.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(357, 152);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(861, 619);
            dataGridView1.TabIndex = 5;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged_1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(382, 44);
            label1.Name = "label1";
            label1.Size = new Size(416, 50);
            label1.TabIndex = 6;
            label1.Text = "Products Management";
            // 
            // UC_Management_Pro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "UC_Management_Pro";
            Size = new Size(1218, 771);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn_save;
        private Button btn_remove_pro;
        private Button btn_edit_pro;
        private Button btn_add_pro;
        private TextBox txt_product_name;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cmb_categories;
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txt_quantity;
        private Label label5;
        private Label label7;
        private TextBox txt_purchase_price;
        private Label label6;
        private TextBox txt_desc;
        private Label lbl8;
        private TextBox txt_sale_price;
    }
}
