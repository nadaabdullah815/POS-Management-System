namespace Adavanced_programming_project.Views
{
    partial class UC_Users_Manag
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
            dgv_Cashiers = new DataGridView();
            btn_save = new Button();
            btn_delete_cate = new Button();
            btn_update_cate = new Button();
            btn_add_cash = new Button();
            txt_cash_name = new TextBox();
            label4 = new Label();
            label1 = new Label();
            txt_cash_pass = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_Cashiers).BeginInit();
            SuspendLayout();
            // 
            // dgv_Cashiers
            // 
            dgv_Cashiers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_Cashiers.BackgroundColor = SystemColors.Control;
            dgv_Cashiers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Cashiers.Location = new Point(363, 142);
            dgv_Cashiers.Name = "dgv_Cashiers";
            dgv_Cashiers.RowHeadersWidth = 51;
            dgv_Cashiers.Size = new Size(597, 599);
            dgv_Cashiers.TabIndex = 0;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.DodgerBlue;
            btn_save.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(0, 460);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(364, 52);
            btn_save.TabIndex = 15;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            // 
            // btn_delete_cate
            // 
            btn_delete_cate.BackColor = Color.Gray;
            btn_delete_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_delete_cate.Location = new Point(0, 402);
            btn_delete_cate.Name = "btn_delete_cate";
            btn_delete_cate.Size = new Size(364, 52);
            btn_delete_cate.TabIndex = 14;
            btn_delete_cate.Text = "Delete Cashier";
            btn_delete_cate.UseVisualStyleBackColor = false;
            // 
            // btn_update_cate
            // 
            btn_update_cate.BackColor = Color.Gray;
            btn_update_cate.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_update_cate.Location = new Point(0, 344);
            btn_update_cate.Name = "btn_update_cate";
            btn_update_cate.Size = new Size(364, 52);
            btn_update_cate.TabIndex = 13;
            btn_update_cate.Text = "Update Cashier";
            btn_update_cate.UseVisualStyleBackColor = false;
            // 
            // btn_add_cash
            // 
            btn_add_cash.BackColor = Color.Gray;
            btn_add_cash.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add_cash.Location = new Point(0, 286);
            btn_add_cash.Name = "btn_add_cash";
            btn_add_cash.Size = new Size(364, 52);
            btn_add_cash.TabIndex = 12;
            btn_add_cash.Text = "Add a new Cashier";
            btn_add_cash.UseVisualStyleBackColor = false;
            // 
            // txt_cash_name
            // 
            txt_cash_name.Location = new Point(6, 166);
            txt_cash_name.Name = "txt_cash_name";
            txt_cash_name.PlaceholderText = "Cashier name";
            txt_cash_name.Size = new Size(351, 27);
            txt_cash_name.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(3, 140);
            label4.Name = "label4";
            label4.Size = new Size(178, 23);
            label4.TabIndex = 10;
            label4.Text = "Enter Cashier Name :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(-3, 209);
            label1.Name = "label1";
            label1.Size = new Size(206, 23);
            label1.TabIndex = 16;
            label1.Text = "Enter Cashier Password :";
            // 
            // txt_cash_pass
            // 
            txt_cash_pass.Location = new Point(6, 235);
            txt_cash_pass.Name = "txt_cash_pass";
            txt_cash_pass.PlaceholderText = "Cashier password";
            txt_cash_pass.Size = new Size(351, 27);
            txt_cash_pass.TabIndex = 17;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(422, 50);
            label2.Name = "label2";
            label2.Size = new Size(328, 46);
            label2.TabIndex = 18;
            label2.Text = "Users Management";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // UC_Users_Manag
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(label2);
            Controls.Add(txt_cash_pass);
            Controls.Add(label1);
            Controls.Add(btn_save);
            Controls.Add(btn_delete_cate);
            Controls.Add(btn_update_cate);
            Controls.Add(btn_add_cash);
            Controls.Add(txt_cash_name);
            Controls.Add(label4);
            Controls.Add(dgv_Cashiers);
            Name = "UC_Users_Manag";
            Size = new Size(963, 744);
            ((System.ComponentModel.ISupportInitialize)dgv_Cashiers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_Cashiers;
        private Button btn_save;
        private Button btn_delete_cate;
        private Button btn_update_cate;
        private Button btn_add_cash;
        private TextBox txt_cash_name;
        private Label label4;
        private Label label1;
        private TextBox txt_cash_pass;
        private Label label2;
    }
}
