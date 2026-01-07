namespace Adavanced_programming_project.Views
{
    partial class UC_Management_Cate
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
            btn_save = new Button();
            btn_delete_cate = new Button();
            btn_update_cate = new Button();
            btn_add_cate = new Button();
            txt_category_name = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            comboBox_categories = new ComboBox();
            dgv_categories = new DataGridView();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_categories).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(btn_delete_cate);
            panel1.Controls.Add(btn_update_cate);
            panel1.Controls.Add(btn_add_cate);
            panel1.Controls.Add(txt_category_name);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(comboBox_categories);
            panel1.Location = new Point(4, 4);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(442, 958);
            panel1.TabIndex = 3;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.DodgerBlue;
            btn_save.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(-4, 576);
            btn_save.Margin = new Padding(4);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(446, 65);
            btn_save.TabIndex = 9;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_delete_cate
            // 
            btn_delete_cate.BackColor = Color.Gray;
            btn_delete_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_delete_cate.Location = new Point(-4, 504);
            btn_delete_cate.Margin = new Padding(4);
            btn_delete_cate.Name = "btn_delete_cate";
            btn_delete_cate.Size = new Size(446, 65);
            btn_delete_cate.TabIndex = 8;
            btn_delete_cate.Text = "Delete a category";
            btn_delete_cate.UseVisualStyleBackColor = false;
            btn_delete_cate.Click += btn_delete_cate_Click;
            // 
            // btn_update_cate
            // 
            btn_update_cate.BackColor = Color.Gray;
            btn_update_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_update_cate.Location = new Point(0, 431);
            btn_update_cate.Margin = new Padding(4);
            btn_update_cate.Name = "btn_update_cate";
            btn_update_cate.Size = new Size(442, 65);
            btn_update_cate.TabIndex = 7;
            btn_update_cate.Text = "Update a category";
            btn_update_cate.UseVisualStyleBackColor = false;
            btn_update_cate.Click += btn_update_cate_Click;
            // 
            // btn_add_cate
            // 
            btn_add_cate.BackColor = Color.Gray;
            btn_add_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add_cate.Location = new Point(-4, 359);
            btn_add_cate.Margin = new Padding(4);
            btn_add_cate.Name = "btn_add_cate";
            btn_add_cate.Size = new Size(446, 65);
            btn_add_cate.TabIndex = 6;
            btn_add_cate.Text = "Add a new category";
            btn_add_cate.UseVisualStyleBackColor = false;
            btn_add_cate.Click += btn_add_cate_Click;
            // 
            // txt_category_name
            // 
            txt_category_name.Location = new Point(0, 285);
            txt_category_name.Margin = new Padding(4);
            txt_category_name.Name = "txt_category_name";
            txt_category_name.PlaceholderText = "Category name";
            txt_category_name.Size = new Size(438, 31);
            txt_category_name.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(-4, 252);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(312, 30);
            label4.TabIndex = 4;
            label4.Text = "Enter the new category name :";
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
            comboBox_categories.FormattingEnabled = true;
            comboBox_categories.Location = new Point(0, 188);
            comboBox_categories.Margin = new Padding(4);
            comboBox_categories.Name = "comboBox_categories";
            comboBox_categories.Size = new Size(438, 33);
            comboBox_categories.TabIndex = 1;
            comboBox_categories.Click += dgv_categories_SelectionChanged;
            // 
            // dgv_categories
            // 
            dgv_categories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_categories.BackgroundColor = SystemColors.Control;
            dgv_categories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_categories.Location = new Point(450, 191);
            dgv_categories.Margin = new Padding(4);
            dgv_categories.MultiSelect = false;
            dgv_categories.Name = "dgv_categories";
            dgv_categories.ReadOnly = true;
            dgv_categories.RowHeadersWidth = 51;
            dgv_categories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_categories.Size = new Size(1072, 770);
            dgv_categories.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(515, 50);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(544, 61);
            label1.TabIndex = 5;
            label1.Text = "Categories Management";
            // 
            // UC_Management_Cate
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(label1);
            Controls.Add(dgv_categories);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "UC_Management_Cate";
            Size = new Size(1526, 965);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_categories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn_update_cate;
        private Button btn_add_cate;
        private TextBox txt_category_name;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox comboBox_categories;
        private Button btn_delete_cate;
        private Button btn_save;
        private DataGridView dgv_categories;
        private Label label1;
    }
}
