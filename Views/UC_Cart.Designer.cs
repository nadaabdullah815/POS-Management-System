namespace Adavanced_programming_project.Views
{
    partial class UC_Cart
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
            dgv_order = new DataGridView();
            btn_increase = new Button();
            btn_reduce = new Button();
            label1 = new Label();
            label2 = new Label();
            btn_buying = new Button();
            label3 = new Label();
            btn_remove = new Button();
            label4 = new Label();
            txt_total = new TextBox();
            label5 = new Label();
            txt_customer_name = new TextBox();
            label6 = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgv_order).BeginInit();
            SuspendLayout();
            // 
            // dgv_order
            // 
            dgv_order.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_order.BackgroundColor = SystemColors.Control;
            dgv_order.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_order.Enabled = false;
            dgv_order.Location = new Point(428, 195);
            dgv_order.Margin = new Padding(4, 4, 4, 4);
            dgv_order.MultiSelect = false;
            dgv_order.Name = "dgv_order";
            dgv_order.RowHeadersWidth = 51;
            dgv_order.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_order.Size = new Size(956, 768);
            dgv_order.TabIndex = 1;
            // 
            // btn_increase
            // 
            btn_increase.BackColor = Color.Chocolate;
            btn_increase.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_increase.Location = new Point(0, 239);
            btn_increase.Margin = new Padding(4, 4, 4, 4);
            btn_increase.Name = "btn_increase";
            btn_increase.Size = new Size(425, 65);
            btn_increase.TabIndex = 7;
            btn_increase.Text = "Increase quantity";
            btn_increase.UseVisualStyleBackColor = false;
            btn_increase.Click += btn_increase_Click;
            // 
            // btn_reduce
            // 
            btn_reduce.BackColor = Color.Chocolate;
            btn_reduce.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_reduce.Location = new Point(0, 325);
            btn_reduce.Margin = new Padding(4, 4, 4, 4);
            btn_reduce.Name = "btn_reduce";
            btn_reduce.Size = new Size(425, 65);
            btn_reduce.TabIndex = 8;
            btn_reduce.Text = "Reduce quantity";
            btn_reduce.UseVisualStyleBackColor = false;
            btn_reduce.Click += btn_reduce_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(490, 52);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 76);
            label1.TabIndex = 9;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(490, 52);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(418, 76);
            label2.TabIndex = 10;
            label2.Text = "Cart Shopping";
            // 
            // btn_buying
            // 
            btn_buying.BackColor = Color.DarkGreen;
            btn_buying.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_buying.Location = new Point(0, 471);
            btn_buying.Margin = new Padding(4, 4, 4, 4);
            btn_buying.Name = "btn_buying";
            btn_buying.Size = new Size(425, 65);
            btn_buying.TabIndex = 11;
            btn_buying.Text = "Buying";
            btn_buying.UseVisualStyleBackColor = false;
            btn_buying.Click += btn_buying_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 195);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(259, 30);
            label3.TabIndex = 12;
            label3.Text = "Click on the product to :";
            // 
            // btn_remove
            // 
            btn_remove.BackColor = Color.Chocolate;
            btn_remove.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_remove.Location = new Point(0, 398);
            btn_remove.Margin = new Padding(4, 4, 4, 4);
            btn_remove.Name = "btn_remove";
            btn_remove.Size = new Size(425, 65);
            btn_remove.TabIndex = 13;
            btn_remove.Text = "Remove Product";
            btn_remove.UseVisualStyleBackColor = false;
            btn_remove.Click += btn_remove_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(4, 888);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(153, 32);
            label4.TabIndex = 14;
            label4.Text = "Total Price :";
            // 
            // txt_total
            // 
            txt_total.Enabled = false;
            txt_total.Location = new Point(168, 892);
            txt_total.Margin = new Padding(2);
            txt_total.Name = "txt_total";
            txt_total.ReadOnly = true;
            txt_total.Size = new Size(252, 31);
            txt_total.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 838);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(191, 30);
            label5.TabIndex = 16;
            label5.Text = "Customer Name :";
            // 
            // txt_customer_name
            // 
            txt_customer_name.Location = new Point(202, 842);
            txt_customer_name.Margin = new Padding(4, 4, 4, 4);
            txt_customer_name.Name = "txt_customer_name";
            txt_customer_name.Size = new Size(216, 31);
            txt_customer_name.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 215);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(146, 23);
            label6.TabIndex = 18;
            label6.Text = " Payment Type :";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "CreditCardPayment CashPayment" });
            comboBox1.Location = new Point(161, 210);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(174, 28);
            comboBox1.TabIndex = 19;
            // 
            // UC_Cart
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            Controls.Add(comboBox1);
            Controls.Add(label6);
            Controls.Add(txt_customer_name);
            Controls.Add(label5);
            Controls.Add(txt_total);
            Controls.Add(label4);
            Controls.Add(btn_remove);
            Controls.Add(label3);
            Controls.Add(btn_buying);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_reduce);
            Controls.Add(btn_increase);
            Controls.Add(dgv_order);
            Margin = new Padding(4, 4, 4, 4);
            Name = "UC_Cart";
            Size = new Size(1388, 966);
            ((System.ComponentModel.ISupportInitialize)dgv_order).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_order;
        private Button btn_increase;
        private Button btn_reduce;
        private Label label1;
        private Label label2;
        private Button btn_buying;
        private Label label3;
        private Button btn_remove;
        private Label label4;
        private TextBox txt_total;
        private Label label5;
        private TextBox txt_customer_name;
        private Label label6;
        private ComboBox comboBox1;
    }
}
