namespace Adavanced_programming_project.Views
{
    partial class UC_Monthly_Reports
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
            label1 = new Label();
            cmb_month = new ComboBox();
            label2 = new Label();
            cmb_year = new ComboBox();
            btn_show = new Button();
            label3 = new Label();
            label4 = new Label();
            dgv_invoices = new DataGridView();
            dgv_items_invoice = new DataGridView();
            k = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_invoices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv_items_invoice).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(8, 18);
            label1.Name = "label1";
            label1.Size = new Size(126, 20);
            label1.TabIndex = 2;
            label1.Text = "Choss the Month :";
            // 
            // cmb_month
            // 
            cmb_month.FormattingEnabled = true;
            cmb_month.Items.AddRange(new object[] { "January", "", "", "February", "", "", "March", "", "", "April", "", "", "May", "", "", "June", "", "", "July", "", "", "August", "", "", "September", "", "", "October", "", "", "November", "", "", "Decembe" });
            cmb_month.Location = new Point(140, 11);
            cmb_month.Name = "cmb_month";
            cmb_month.Size = new Size(129, 28);
            cmb_month.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(295, 18);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 4;
            label2.Text = "Choss the Year :";
            // 
            // cmb_year
            // 
            cmb_year.FormattingEnabled = true;
            cmb_year.Location = new Point(412, 10);
            cmb_year.Name = "cmb_year";
            cmb_year.Size = new Size(151, 28);
            cmb_year.TabIndex = 5;
            // 
            // btn_show
            // 
            btn_show.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_show.BackColor = Color.DeepSkyBlue;
            btn_show.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_show.Location = new Point(593, 10);
            btn_show.Name = "btn_show";
            btn_show.Size = new Size(132, 42);
            btn_show.TabIndex = 6;
            btn_show.Text = "Show Reports";
            btn_show.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(18, 50);
            label3.Name = "label3";
            label3.Size = new Size(100, 31);
            label3.TabIndex = 7;
            label3.Text = "Invoices";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(8, 405);
            label4.Name = "label4";
            label4.Size = new Size(155, 31);
            label4.TabIndex = 8;
            label4.Text = "Items Invoice";
            // 
            // dgv_invoices
            // 
            dgv_invoices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgv_invoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_invoices.Location = new Point(-3, 84);
            dgv_invoices.Name = "dgv_invoices";
            dgv_invoices.RowHeadersWidth = 51;
            dgv_invoices.Size = new Size(757, 318);
            dgv_invoices.TabIndex = 9;
            // 
            // dgv_items_invoice
            // 
            dgv_items_invoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_items_invoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_items_invoice.Location = new Point(0, 439);
            dgv_items_invoice.Name = "dgv_items_invoice";
            dgv_items_invoice.RowHeadersWidth = 51;
            dgv_items_invoice.Size = new Size(757, 269);
            dgv_items_invoice.TabIndex = 10;
            // 
            // k
            // 
            k.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            k.AutoSize = true;
            k.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            k.ForeColor = Color.White;
            k.Location = new Point(8, 721);
            k.Name = "k";
            k.Size = new Size(175, 31);
            k.TabIndex = 11;
            k.Text = "Total Revenue :";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(202, 730);
            label5.Name = "label5";
            label5.Size = new Size(55, 23);
            label5.TabIndex = 12;
            label5.Text = "000.0";
            // 
            // UC_Monthly_Reports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            Controls.Add(label5);
            Controls.Add(k);
            Controls.Add(dgv_items_invoice);
            Controls.Add(dgv_invoices);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btn_show);
            Controls.Add(cmb_year);
            Controls.Add(label2);
            Controls.Add(cmb_month);
            Controls.Add(label1);
            Name = "UC_Monthly_Reports";
            Size = new Size(757, 761);
            ((System.ComponentModel.ISupportInitialize)dgv_invoices).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv_items_invoice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private ComboBox cmb_month;
        private Label label2;
        private ComboBox cmb_year;
        private Button btn_show;
        private Label label3;
        private Label label4;
        private DataGridView dgv_invoices;
        private DataGridView dgv_items_invoice;
        private Label k;
        private Label label5;
    }
}
