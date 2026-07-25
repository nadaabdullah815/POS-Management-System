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
            dgv_invoice = new DataGridView();
            btn_done = new Button();
            label1 = new Label();
            label_name = new Label();
            label_date = new Label();
            label2 = new Label();
            label_total_price = new Label();
            label3 = new Label();
            label_payment_type = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_invoice).BeginInit();
            SuspendLayout();
            // 
            // dgv_invoice
            // 
            dgv_invoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_invoice.Location = new Point(3, 79);
            dgv_invoice.Name = "dgv_invoice";
            dgv_invoice.RowHeadersWidth = 51;
            dgv_invoice.Size = new Size(834, 519);
            dgv_invoice.TabIndex = 0;
            // 
            // btn_done
            // 
            btn_done.Location = new Point(703, 627);
            btn_done.Name = "btn_done";
            btn_done.Size = new Size(94, 29);
            btn_done.TabIndex = 1;
            btn_done.Text = "Done";
            btn_done.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 25);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 2;
            label1.Text = "Customer Name :";
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Location = new Point(146, 26);
            label_name.Name = "label_name";
            label_name.Size = new Size(46, 20);
            label_name.TabIndex = 3;
            label_name.Text = "name";
            // 
            // label_date
            // 
            label_date.AutoSize = true;
            label_date.Location = new Point(697, 20);
            label_date.Name = "label_date";
            label_date.Size = new Size(41, 20);
            label_date.TabIndex = 4;
            label_date.Text = "Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 616);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 5;
            label2.Text = "Total Price :";
            // 
            // label_total_price
            // 
            label_total_price.AutoSize = true;
            label_total_price.Location = new Point(120, 619);
            label_total_price.Name = "label_total_price";
            label_total_price.Size = new Size(44, 20);
            label_total_price.TabIndex = 6;
            label_total_price.Text = "000.0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 639);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 7;
            label3.Text = "Payment Type :";
            // 
            // label_payment_type
            // 
            label_payment_type.AutoSize = true;
            label_payment_type.Location = new Point(144, 638);
            label_payment_type.Name = "label_payment_type";
            label_payment_type.Size = new Size(38, 20);
            label_payment_type.TabIndex = 8;
            label_payment_type.Text = "type";
            // 
            // UC_Invoice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            Controls.Add(label_payment_type);
            Controls.Add(label3);
            Controls.Add(label_total_price);
            Controls.Add(label2);
            Controls.Add(label_date);
            Controls.Add(label_name);
            Controls.Add(label1);
            Controls.Add(btn_done);
            Controls.Add(dgv_invoice);
            Name = "UC_Invoice";
            Size = new Size(837, 676);
            ((System.ComponentModel.ISupportInitialize)dgv_invoice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_invoice;
        private Button btn_done;
        private Label label1;
        private Label label_name;
        private Label label_date;
        private Label label2;
        private Label label_total_price;
        private Label label3;
        private Label label_payment_type;
    }
}
