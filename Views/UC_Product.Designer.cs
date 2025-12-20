namespace Adavanced_programming_project.Views
{
    partial class UC_Product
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
            dataGridView1 = new DataGridView();
            comboBox_categories = new ComboBox();
            panel1 = new Panel();
            btn_remove = new Button();
            btn_add = new Button();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(352, 150);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(774, 603);
            dataGridView1.TabIndex = 0;
            // 
            // comboBox_categories
            // 
            comboBox_categories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBox_categories.FormattingEnabled = true;
            comboBox_categories.Location = new Point(0, 150);
            comboBox_categories.Name = "comboBox_categories";
            comboBox_categories.Size = new Size(349, 28);
            comboBox_categories.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.NavajoWhite;
            panel1.Controls.Add(btn_remove);
            panel1.Controls.Add(btn_add);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(comboBox_categories);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(352, 753);
            panel1.TabIndex = 2;
            // 
            // btn_remove
            // 
            btn_remove.BackColor = Color.Chocolate;
            btn_remove.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_remove.Location = new Point(3, 360);
            btn_remove.Name = "btn_remove";
            btn_remove.Size = new Size(349, 52);
            btn_remove.TabIndex = 7;
            btn_remove.Text = "Remove Product from Cart ";
            btn_remove.UseVisualStyleBackColor = false;
            // 
            // btn_add
            // 
            btn_add.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btn_add.BackColor = Color.Chocolate;
            btn_add.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add.Location = new Point(3, 287);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(349, 52);
            btn_add.TabIndex = 6;
            btn_add.Text = "Add Product to Cart ";
            btn_add.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(0, 228);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Number of products";
            textBox1.Size = new Size(349, 27);
            textBox1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(-3, 202);
            label4.Name = "label4";
            label4.Size = new Size(162, 23);
            label4.TabIndex = 4;
            label4.Text = "Enter the quantity :";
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
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(452, 35);
            label1.Name = "label1";
            label1.Size = new Size(223, 62);
            label1.TabIndex = 3;
            label1.Text = "Products";
            // 
            // UC_Product
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Name = "UC_Product";
            Size = new Size(1129, 756);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private ComboBox comboBox_categories;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Button btn_add;
        private Button btn_remove;
    }
}
