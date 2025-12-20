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
            btn_remove_cate = new Button();
            btn_edit_cate = new Button();
            btn_add_cate = new Button();
            textBox1 = new TextBox();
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
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(btn_remove_cate);
            panel1.Controls.Add(btn_edit_cate);
            panel1.Controls.Add(btn_add_cate);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(comboBox_categories);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(354, 766);
            panel1.TabIndex = 3;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.DodgerBlue;
            btn_save.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(-3, 461);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(357, 52);
            btn_save.TabIndex = 9;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            // 
            // btn_remove_cate
            // 
            btn_remove_cate.BackColor = Color.Gray;
            btn_remove_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_remove_cate.Location = new Point(-3, 403);
            btn_remove_cate.Name = "btn_remove_cate";
            btn_remove_cate.Size = new Size(357, 52);
            btn_remove_cate.TabIndex = 8;
            btn_remove_cate.Text = "Remove a category";
            btn_remove_cate.UseVisualStyleBackColor = false;
            // 
            // btn_edit_cate
            // 
            btn_edit_cate.BackColor = Color.Gray;
            btn_edit_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_edit_cate.Location = new Point(0, 345);
            btn_edit_cate.Name = "btn_edit_cate";
            btn_edit_cate.Size = new Size(354, 52);
            btn_edit_cate.TabIndex = 7;
            btn_edit_cate.Text = "Edit a category";
            btn_edit_cate.UseVisualStyleBackColor = false;
            // 
            // btn_add_cate
            // 
            btn_add_cate.BackColor = Color.Gray;
            btn_add_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add_cate.Location = new Point(-3, 287);
            btn_add_cate.Name = "btn_add_cate";
            btn_add_cate.Size = new Size(357, 52);
            btn_add_cate.TabIndex = 6;
            btn_add_cate.Text = "Add a new category";
            btn_add_cate.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(0, 228);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Category name";
            textBox1.Size = new Size(351, 27);
            textBox1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(-3, 202);
            label4.Name = "label4";
            label4.Size = new Size(214, 23);
            label4.TabIndex = 4;
            label4.Text = "Enter the category name :";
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
            // comboBox_categories
            // 
            comboBox_categories.FormattingEnabled = true;
            comboBox_categories.Location = new Point(0, 150);
            comboBox_categories.Name = "comboBox_categories";
            comboBox_categories.Size = new Size(351, 28);
            comboBox_categories.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(360, 153);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(858, 616);
            dataGridView1.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(412, 40);
            label1.Name = "label1";
            label1.Size = new Size(447, 50);
            label1.TabIndex = 5;
            label1.Text = "Categories Management";
            // 
            // UC_Management_Cate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "UC_Management_Cate";
            Size = new Size(1221, 772);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn_edit_cate;
        private Button btn_add_cate;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox comboBox_categories;
        private Button btn_remove_cate;
        private Button btn_save;
        private DataGridView dataGridView1;
        private Label label1;
    }
}
