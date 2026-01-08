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
            dgv_users = new DataGridView();
            btn_save = new Button();
            btn_delete_cash = new Button();
            btn_update_cash = new Button();
            btn_add_cash = new Button();
            txt_cash_name = new TextBox();
            label4 = new Label();
            label1 = new Label();
            txt_cash_pass = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgv_users).BeginInit();
            SuspendLayout();
            // 
            // dgv_users
            // 
            dgv_users.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv_users.BackgroundColor = SystemColors.Control;
            dgv_users.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_users.Location = new Point(454, 178);
            dgv_users.Margin = new Padding(4);
            dgv_users.MultiSelect = false;
            dgv_users.Name = "dgv_users";
            dgv_users.ReadOnly = true;
            dgv_users.RowHeadersWidth = 51;
            dgv_users.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_users.Size = new Size(746, 749);
            dgv_users.TabIndex = 0;
            dgv_users.SelectionChanged += dgv_users_SelectionChanged;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.DodgerBlue;
            btn_save.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_save.Location = new Point(0, 575);
            btn_save.Margin = new Padding(4);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(455, 65);
            btn_save.TabIndex = 15;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_delete_cash
            // 
            btn_delete_cash.BackColor = Color.Gray;
            btn_delete_cash.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_delete_cash.Location = new Point(0, 502);
            btn_delete_cash.Margin = new Padding(4);
            btn_delete_cash.Name = "btn_delete_cash";
            btn_delete_cash.Size = new Size(455, 65);
            btn_delete_cash.TabIndex = 14;
            btn_delete_cash.Text = "Delete Cashier";
            btn_delete_cash.UseVisualStyleBackColor = false;
            btn_delete_cash.Click += btn_delete_cash_Click;
            // 
            // btn_update_cash
            // 
            btn_update_cash.BackColor = Color.Gray;
            btn_update_cash.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_update_cash.Location = new Point(0, 430);
            btn_update_cash.Margin = new Padding(4);
            btn_update_cash.Name = "btn_update_cash";
            btn_update_cash.Size = new Size(455, 65);
            btn_update_cash.TabIndex = 13;
            btn_update_cash.Text = "Update Cashier";
            btn_update_cash.UseVisualStyleBackColor = false;
            btn_update_cash.Click += btn_update_cash_Click;
            // 
            // btn_add_cash
            // 
            btn_add_cash.BackColor = Color.Gray;
            btn_add_cash.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add_cash.Location = new Point(0, 358);
            btn_add_cash.Margin = new Padding(4);
            btn_add_cash.Name = "btn_add_cash";
            btn_add_cash.Size = new Size(455, 65);
            btn_add_cash.TabIndex = 12;
            btn_add_cash.Text = "Add a new Cashier";
            btn_add_cash.UseVisualStyleBackColor = false;
            btn_add_cash.Click += btn_add_cash_Click;
            // 
            // txt_cash_name
            // 
            txt_cash_name.Location = new Point(8, 208);
            txt_cash_name.Margin = new Padding(4);
            txt_cash_name.Name = "txt_cash_name";
            txt_cash_name.PlaceholderText = "Cashier name";
            txt_cash_name.Size = new Size(438, 31);
            txt_cash_name.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(4, 175);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(220, 30);
            label4.TabIndex = 10;
            label4.Text = "Enter Cashier Name :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(-4, 261);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(253, 30);
            label1.TabIndex = 16;
            label1.Text = "Enter Cashier Password :";
            // 
            // txt_cash_pass
            // 
            txt_cash_pass.Location = new Point(8, 294);
            txt_cash_pass.Margin = new Padding(4);
            txt_cash_pass.Name = "txt_cash_pass";
            txt_cash_pass.PlaceholderText = "Cashier password";
            txt_cash_pass.Size = new Size(438, 31);
            txt_cash_pass.TabIndex = 17;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(528, 62);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(389, 54);
            label2.TabIndex = 18;
            label2.Text = "Users Management";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // UC_Users_Manag
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(label2);
            Controls.Add(txt_cash_pass);
            Controls.Add(label1);
            Controls.Add(btn_save);
            Controls.Add(btn_delete_cash);
            Controls.Add(btn_update_cash);
            Controls.Add(btn_add_cash);
            Controls.Add(txt_cash_name);
            Controls.Add(label4);
            Controls.Add(dgv_users);
            Margin = new Padding(4);
            Name = "UC_Users_Manag";
            Size = new Size(1204, 930);
            ((System.ComponentModel.ISupportInitialize)dgv_users).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_users;
        private Button btn_save;
        private Button btn_delete_cash;
        private Button btn_update_cash;
        private Button btn_add_cash;
        private TextBox txt_cash_name;
        private Label label4;
        private Label label1;
        private TextBox txt_cash_pass;
        private Label label2;
    }
}
