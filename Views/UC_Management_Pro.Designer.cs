namespace Adavanced_programming_project.Views
{
    partial class UC_Management_Pro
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
            textBox3 = new TextBox();
            label7 = new Label();
            textBox2 = new TextBox();
            label6 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            btn_save = new Button();
            btn_remove_pro = new Button();
            btn_edit_pro = new Button();
            btn_add_pro = new Button();
            txt_product_name = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            comboBox_categories = new ComboBox();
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
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(btn_remove_pro);
            panel1.Controls.Add(btn_edit_pro);
            panel1.Controls.Add(btn_add_pro);
            panel1.Controls.Add(txt_product_name);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(comboBox_categories);
            panel1.Location = new Point(4, 2);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(442, 958);
            panel1.TabIndex = 4;
            // 
            // txt_sale_price
            // 
            txt_sale_price.Location = new Point(0, 541);
            txt_sale_price.Name = "txt_sale_price";
            txt_sale_price.PlaceholderText = "Sale Price";
            txt_sale_price.Size = new Size(438, 31);
            txt_sale_price.TabIndex = 17;
            // 
            // lbl8
            // 
            lbl8.AutoSize = true;
            lbl8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            lbl8.Location = new Point(4, 505);
            lbl8.Name = "lbl8";
            lbl8.Size = new Size(178, 30);
            lbl8.TabIndex = 16;
            lbl8.Text = "Enter Sale Price :";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(-4, 622);
            textBox3.Margin = new Padding(4);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Product Description";
            textBox3.Size = new Size(442, 31);
            textBox3.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(-4, 590);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(321, 30);
            label7.TabIndex = 14;
            label7.Text = "Enter the Product  Description :";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(-4, 458);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Purchase Price";
            textBox2.Size = new Size(442, 31);
            textBox2.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(0, 425);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(226, 30);
            label6.TabIndex = 12;
            label6.Text = "Enter Purchase Price :";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(0, 371);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Product quantity";
            textBox1.Size = new Size(442, 31);
            textBox1.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(-4, 339);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(286, 30);
            label5.TabIndex = 10;
            label5.Text = "Enter the Product quantity :";
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.DodgerBlue;
            btn_save.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(-4, 889);
            btn_save.Margin = new Padding(4);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(446, 65);
            btn_save.TabIndex = 9;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_remove_pro
            // 
            btn_remove_pro.BackColor = Color.Gray;
            btn_remove_pro.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_remove_pro.Location = new Point(-4, 816);
            btn_remove_pro.Margin = new Padding(4);
            btn_remove_pro.Name = "btn_remove_pro";
            btn_remove_pro.Size = new Size(446, 65);
            btn_remove_pro.TabIndex = 8;
            btn_remove_pro.Text = "Remove a Product";
            btn_remove_pro.UseVisualStyleBackColor = false;
            btn_remove_pro.Click += btn_remove_pro_Click;
            // 
            // btn_edit_pro
            // 
            btn_edit_pro.BackColor = Color.Gray;
            btn_edit_pro.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_edit_pro.Location = new Point(0, 744);
            btn_edit_pro.Margin = new Padding(4);
            btn_edit_pro.Name = "btn_edit_pro";
            btn_edit_pro.Size = new Size(442, 65);
            btn_edit_pro.TabIndex = 7;
            btn_edit_pro.Text = "Edit a Product";
            btn_edit_pro.UseVisualStyleBackColor = false;
            btn_edit_pro.Click += btn_edit_pro_Click;
            // 
            // btn_add_pro
            // 
            btn_add_pro.BackColor = Color.Gray;
            btn_add_pro.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add_pro.Location = new Point(-4, 671);
            btn_add_pro.Margin = new Padding(4);
            btn_add_pro.Name = "btn_add_pro";
            btn_add_pro.Size = new Size(446, 65);
            btn_add_pro.TabIndex = 6;
            btn_add_pro.Text = "Add a new Product";
            btn_add_pro.UseVisualStyleBackColor = false;
            btn_add_pro.Click += btn_add_pro_Click;
            // 
            // txt_product_name
            // 
            txt_product_name.Location = new Point(0, 285);
            txt_product_name.Margin = new Padding(4);
            txt_product_name.Name = "txt_product_name";
            txt_product_name.PlaceholderText = "Product name";
            txt_product_name.Size = new Size(442, 31);
            txt_product_name.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(-4, 252);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(257, 30);
            label4.TabIndex = 4;
            label4.Text = "Enter the Product name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 155);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(194, 30);
            label3.TabIndex = 3;
            label3.Text = "Select a Category :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 80);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(210, 30);
            label2.TabIndex = 2;
            label2.Text = "Enter the required :";
            // 
            // comboBox_categories
            // 
            comboBox_categories.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_categories.FormattingEnabled = true;
            comboBox_categories.Location = new Point(0, 188);
            comboBox_categories.Margin = new Padding(4);
            comboBox_categories.Name = "comboBox_categories";
            comboBox_categories.Size = new Size(442, 33);
            comboBox_categories.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(446, 190);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1076, 774);
            dataGridView1.TabIndex = 5;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged_1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(478, 55);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(508, 61);
            label1.TabIndex = 6;
            label1.Text = "Products Management";
            // 
            // UC_Management_Pro
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "UC_Management_Pro";
            Size = new Size(1522, 964);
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
        private ComboBox comboBox_categories;
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox textBox1;
        private Label label5;
        private Label label7;
        private TextBox textBox2;
        private Label label6;
        private TextBox textBox3;
        private Label lbl8;
        private TextBox txt_sale_price;
    }
}
