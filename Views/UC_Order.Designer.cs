namespace Adavanced_programming_project.Views
{
    partial class UC_Order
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
            btn_increase = new Button();
            txt_name = new TextBox();
            label4 = new Label();
            label3 = new Label();
            cmb_payment_type = new ComboBox();
            dgv_order = new DataGridView();
            btn_reduce = new Button();
            btn_remove = new Button();
            label1 = new Label();
            label_total_price = new Label();
            btn_buying = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_order).BeginInit();
            SuspendLayout();
            // 
            // btn_increase
            // 
            btn_increase.BackColor = Color.Chocolate;
            btn_increase.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_increase.Location = new Point(-3, 308);
            btn_increase.Name = "btn_increase";
            btn_increase.Size = new Size(279, 52);
            btn_increase.TabIndex = 12;
            btn_increase.Text = "Increase Quantity";
            btn_increase.UseVisualStyleBackColor = false;
            btn_increase.Click += btn_increase_Click;
            // 
            // txt_name
            // 
            txt_name.Location = new Point(6, 174);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(276, 27);
            txt_name.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(3, 226);
            label4.Name = "label4";
            label4.Size = new Size(183, 23);
            label4.TabIndex = 10;
            label4.Text = "Choss Payment Type :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 148);
            label3.Name = "label3";
            label3.Size = new Size(190, 23);
            label3.TabIndex = 9;
            label3.Text = "Inter Customer Name :";
            // 
            // cmb_payment_type
            // 
            cmb_payment_type.FormattingEnabled = true;
            cmb_payment_type.Location = new Point(-2, 252);
            cmb_payment_type.Name = "cmb_payment_type";
            cmb_payment_type.Size = new Size(284, 28);
            cmb_payment_type.TabIndex = 7;
            // 
            // dgv_order
            // 
            dgv_order.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_order.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_order.Location = new Point(282, 91);
            dgv_order.Name = "dgv_order";
            dgv_order.RowHeadersWidth = 51;
            dgv_order.Size = new Size(667, 532);
            dgv_order.TabIndex = 13;
            // 
            // btn_reduce
            // 
            btn_reduce.BackColor = Color.Chocolate;
            btn_reduce.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_reduce.Location = new Point(-3, 366);
            btn_reduce.Name = "btn_reduce";
            btn_reduce.Size = new Size(279, 52);
            btn_reduce.TabIndex = 14;
            btn_reduce.Text = "reduce Quantity";
            btn_reduce.UseVisualStyleBackColor = false;
            btn_reduce.Click += btn_reduce_Click;
            // 
            // btn_remove
            // 
            btn_remove.BackColor = Color.Chocolate;
            btn_remove.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_remove.Location = new Point(-3, 433);
            btn_remove.Name = "btn_remove";
            btn_remove.Size = new Size(279, 52);
            btn_remove.TabIndex = 15;
            btn_remove.Text = "Remove";
            btn_remove.UseVisualStyleBackColor = false;
            btn_remove.Click += btn_remove_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 567);
            label1.Name = "label1";
            label1.Size = new Size(111, 25);
            label1.TabIndex = 16;
            label1.Text = "Total Price :";
            // 
            // label_total_price
            // 
            label_total_price.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label_total_price.AutoSize = true;
            label_total_price.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_total_price.Location = new Point(129, 567);
            label_total_price.Name = "label_total_price";
            label_total_price.Size = new Size(57, 25);
            label_total_price.TabIndex = 17;
            label_total_price.Text = "000.0";
            // 
            // btn_buying
            // 
            btn_buying.BackColor = Color.Green;
            btn_buying.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_buying.Location = new Point(-2, 491);
            btn_buying.Name = "btn_buying";
            btn_buying.Size = new Size(279, 52);
            btn_buying.TabIndex = 18;
            btn_buying.Text = "Buying";
            btn_buying.UseVisualStyleBackColor = false;
            btn_buying.Click += btn_buying_Click;
            // 
            // UC_Order
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_buying);
            Controls.Add(label_total_price);
            Controls.Add(label1);
            Controls.Add(btn_remove);
            Controls.Add(btn_reduce);
            Controls.Add(dgv_order);
            Controls.Add(btn_increase);
            Controls.Add(txt_name);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cmb_payment_type);
            Name = "UC_Order";
            Size = new Size(949, 626);
            ((System.ComponentModel.ISupportInitialize)dgv_order).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_increase;
        private TextBox txt_name;
        private Label label4;
        private Label label3;
        private ComboBox cmb_payment_type;
        private DataGridView dgv_order;
        private Button btn_reduce;
        private Button btn_remove;
        private Label label1;
        private Label label_total_price;
        private Button btn_buying;
    }
}
