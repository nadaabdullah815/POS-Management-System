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
            dgv_products = new DataGridView();
            cmb_categories = new ComboBox();
            panel1 = new Panel();
            btn_add = new Button();
            txt_qty = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_products).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_products
            // 
            dgv_products.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_products.BackgroundColor = SystemColors.Control;
            dgv_products.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_products.Location = new Point(440, 188);
            dgv_products.Margin = new Padding(4);
            dgv_products.MultiSelect = false;
            dgv_products.Name = "dgv_products";
            dgv_products.ReadOnly = true;
            dgv_products.RowHeadersWidth = 51;
            dgv_products.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_products.Size = new Size(968, 754);
            dgv_products.TabIndex = 0;
            // 
            // cmb_categories
            // 
            cmb_categories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmb_categories.FormattingEnabled = true;
            cmb_categories.Location = new Point(0, 188);
            cmb_categories.Margin = new Padding(4);
            cmb_categories.Name = "cmb_categories";
            cmb_categories.Size = new Size(435, 33);
            cmb_categories.TabIndex = 1;
            cmb_categories.SelectedIndexChanged += cmb_categories_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.NavajoWhite;
            panel1.Controls.Add(btn_add);
            panel1.Controls.Add(txt_qty);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmb_categories);
            panel1.Location = new Point(4, 4);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(440, 941);
            panel1.TabIndex = 2;
            // 
            // btn_add
            // 
            btn_add.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btn_add.BackColor = Color.Chocolate;
            btn_add.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add.Location = new Point(4, 359);
            btn_add.Margin = new Padding(4);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(436, 65);
            btn_add.TabIndex = 6;
            btn_add.Text = "Add Product to Cart ";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += btn_add_Click;
            // 
            // txt_qty
            // 
            txt_qty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txt_qty.Location = new Point(0, 285);
            txt_qty.Margin = new Padding(4);
            txt_qty.Name = "txt_qty";
            txt_qty.PlaceholderText = "Number of products";
            txt_qty.Size = new Size(435, 31);
            txt_qty.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(-4, 252);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(204, 30);
            label4.TabIndex = 4;
            label4.Text = "Enter the quantity :";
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
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(565, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(268, 76);
            label1.TabIndex = 3;
            label1.Text = "Products";
            // 
            // UC_Product
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(dgv_products);
            Margin = new Padding(4);
            Name = "UC_Product";
            Size = new Size(1411, 945);
            ((System.ComponentModel.ISupportInitialize)dgv_products).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_products;
        private ComboBox cmb_categories;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private TextBox txt_qty;
        private Label label4;
        private Label label3;
        private Button btn_add;
    }
}
