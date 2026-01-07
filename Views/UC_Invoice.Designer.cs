namespace Adavanced_programming_project.Views
{
    partial class UC_Invoice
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
            label_name = new Label();
            label_date = new Label();
            dgv_invoice = new DataGridView();
            btn_done = new Button();
            label5 = new Label();
            label4 = new Label();
            label_total_price = new Label();
            label_payment_type = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_invoice).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 18);
            label1.Name = "label1";
            label1.Size = new Size(152, 25);
            label1.TabIndex = 0;
            label1.Text = "Customer Name :";
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_name.Location = new Point(179, 21);
            label_name.Name = "label_name";
            label_name.Size = new Size(57, 23);
            label_name.TabIndex = 1;
            label_name.Text = "Name";
            // 
            // label_date
            // 
            label_date.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label_date.AutoSize = true;
            label_date.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_date.Location = new Point(712, 21);
            label_date.Name = "label_date";
            label_date.Size = new Size(52, 25);
            label_date.TabIndex = 2;
            label_date.Text = "Date";
            // 
            // dgv_invoice
            // 
            dgv_invoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_invoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_invoice.Location = new Point(0, 68);
            dgv_invoice.Name = "dgv_invoice";
            dgv_invoice.RowHeadersWidth = 51;
            dgv_invoice.Size = new Size(819, 514);
            dgv_invoice.TabIndex = 3;
            // 
            // btn_done
            // 
            btn_done.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_done.BackColor = Color.Green;
            btn_done.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_done.Location = new Point(690, 630);
            btn_done.Name = "btn_done";
            btn_done.Size = new Size(101, 48);
            btn_done.TabIndex = 4;
            btn_done.Text = "Done";
            btn_done.UseVisualStyleBackColor = false;
            btn_done.Click += btn_done_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(11, 650);
            label5.Name = "label5";
            label5.Size = new Size(157, 28);
            label5.TabIndex = 6;
            label5.Text = "Payment Type :";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(11, 603);
            label4.Name = "label4";
            label4.Size = new Size(123, 28);
            label4.TabIndex = 7;
            label4.Text = "Total Price :";
            // 
            // label_total_price
            // 
            label_total_price.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label_total_price.AutoSize = true;
            label_total_price.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_total_price.Location = new Point(151, 610);
            label_total_price.Name = "label_total_price";
            label_total_price.Size = new Size(55, 23);
            label_total_price.TabIndex = 8;
            label_total_price.Text = "000.0";
            // 
            // label_payment_type
            // 
            label_payment_type.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label_payment_type.AutoSize = true;
            label_payment_type.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_payment_type.Location = new Point(181, 655);
            label_payment_type.Name = "label_payment_type";
            label_payment_type.Size = new Size(48, 23);
            label_payment_type.TabIndex = 9;
            label_payment_type.Text = "Type";
            // 
            // UC_Invoice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label_payment_type);
            Controls.Add(label_total_price);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(btn_done);
            Controls.Add(dgv_invoice);
            Controls.Add(label_date);
            Controls.Add(label_name);
            Controls.Add(label1);
            Name = "UC_Invoice";
            Size = new Size(819, 696);
            ((System.ComponentModel.ISupportInitialize)dgv_invoice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label_name;
        private Label label_date;
        private DataGridView dgv_invoice;
        private Button btn_done;
        private Label label5;
        private Label label4;
        private Label label_total_price;
        private Label label_payment_type;
    }
}
