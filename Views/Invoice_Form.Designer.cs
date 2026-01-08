namespace Adavanced_programming_project.Views
{
    partial class Invoice_Form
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgv_invoice = new DataGridView();
            label_name = new Label();
            label_date = new Label();
            label_total_price = new Label();
            btn_done = new Button();
            label_payment_type = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_invoice).BeginInit();
            SuspendLayout();
            // 
            // dgv_invoice
            // 
            dgv_invoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_invoice.Location = new Point(1, 81);
            dgv_invoice.Name = "dgv_invoice";
            dgv_invoice.RowHeadersWidth = 51;
            dgv_invoice.Size = new Size(938, 460);
            dgv_invoice.TabIndex = 0;
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Location = new Point(119, 18);
            label_name.Name = "label_name";
            label_name.Size = new Size(46, 20);
            label_name.TabIndex = 1;
            label_name.Text = "name";
            // 
            // label_date
            // 
            label_date.AutoSize = true;
            label_date.Location = new Point(844, 18);
            label_date.Name = "label_date";
            label_date.Size = new Size(50, 20);
            label_date.TabIndex = 2;
            label_date.Text = "label1";
            // 
            // label_total_price
            // 
            label_total_price.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label_total_price.AutoSize = true;
            label_total_price.Location = new Point(119, 577);
            label_total_price.Name = "label_total_price";
            label_total_price.Size = new Size(50, 20);
            label_total_price.TabIndex = 3;
            label_total_price.Text = "label1";
            // 
            // btn_done
            // 
            btn_done.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_done.Location = new Point(783, 619);
            btn_done.Name = "btn_done";
            btn_done.Size = new Size(94, 29);
            btn_done.TabIndex = 4;
            btn_done.Text = "button1";
            btn_done.UseVisualStyleBackColor = true;
            // 
            // label_payment_type
            // 
            label_payment_type.AutoSize = true;
            label_payment_type.Location = new Point(119, 628);
            label_payment_type.Name = "label_payment_type";
            label_payment_type.Size = new Size(50, 20);
            label_payment_type.TabIndex = 5;
            label_payment_type.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 576);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 6;
            label1.Text = "label1";
            // 
            // Invoice_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 679);
            Controls.Add(label1);
            Controls.Add(label_payment_type);
            Controls.Add(btn_done);
            Controls.Add(label_total_price);
            Controls.Add(label_date);
            Controls.Add(label_name);
            Controls.Add(dgv_invoice);
            Name = "Invoice_Form";
            Text = "Invoice_Form";
            ((System.ComponentModel.ISupportInitialize)dgv_invoice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_invoice;
        private Label label_name;
        private Label label_date;
        private Label label_total_price;
        private Button btn_done;
        private Label label_payment_type;
        private Label label1;
    }
}