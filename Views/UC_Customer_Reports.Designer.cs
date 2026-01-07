namespace Adavanced_programming_project.Views
{
    partial class UC_Customer_Reports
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
            dgv_invoices = new DataGridView();
            dgv_items_invoice = new DataGridView();
            label1 = new Label();
            txt_customer_name = new TextBox();
            btn_show = new Button();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_invoices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_items_invoice).BeginInit();
            SuspendLayout();
            // 
            // dgv_invoices
            // 
            dgv_invoices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgv_invoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_invoices.Location = new Point(0, 95);
            dgv_invoices.Name = "dgv_invoices";
            dgv_invoices.RowHeadersWidth = 51;
            dgv_invoices.Size = new Size(1044, 327);
            dgv_invoices.TabIndex = 0;
            // 
            // dgv_items_invoice
            // 
            dgv_items_invoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_items_invoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_items_invoice.Location = new Point(0, 459);
            dgv_items_invoice.Name = "dgv_items_invoice";
            dgv_items_invoice.RowHeadersWidth = 51;
            dgv_items_invoice.Size = new Size(1044, 326);
            dgv_items_invoice.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 20);
            label1.Name = "label1";
            label1.Size = new Size(194, 25);
            label1.TabIndex = 2;
            label1.Text = "Inter Customer Name :";
            // 
            // txt_customer_name
            // 
            txt_customer_name.Location = new Point(203, 21);
            txt_customer_name.Name = "txt_customer_name";
            txt_customer_name.PlaceholderText = "Customer Name";
            txt_customer_name.Size = new Size(240, 27);
            txt_customer_name.TabIndex = 3;
            // 
            // btn_show
            // 
            btn_show.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_show.BackColor = Color.DeepSkyBlue;
            btn_show.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_show.Location = new Point(875, 21);
            btn_show.Name = "btn_show";
            btn_show.Size = new Size(134, 46);
            btn_show.TabIndex = 4;
            btn_show.Text = "Show Reports";
            btn_show.UseVisualStyleBackColor = false;
            btn_show.Click += btn_show_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(14, 425);
            label2.Name = "label2";
            label2.Size = new Size(161, 31);
            label2.TabIndex = 5;
            label2.Text = "Items Invoice";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, 61);
            label3.Name = "label3";
            label3.Size = new Size(104, 31);
            label3.TabIndex = 6;
            label3.Text = "Invoices";
            // 
            // UC_Customer_Reports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btn_show);
            Controls.Add(txt_customer_name);
            Controls.Add(label1);
            Controls.Add(dgv_items_invoice);
            Controls.Add(dgv_invoices);
            Name = "UC_Customer_Reports";
            Size = new Size(1047, 788);
            ((System.ComponentModel.ISupportInitialize)dgv_invoices).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_items_invoice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_invoices;
        private DataGridView dgv_items_invoice;
        private Label label1;
        private TextBox txt_customer_name;
        private Button btn_show;
        private Label label2;
        private Label label3;
    }
}
