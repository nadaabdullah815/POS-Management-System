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
            dataGridView1 = new DataGridView();
            btn_increase = new Button();
            btn_reduce = new Button();
            label1 = new Label();
            label2 = new Label();
            btn_buying = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(342, 156);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(765, 614);
            dataGridView1.TabIndex = 1;
            // 
            // btn_increase
            // 
            btn_increase.BackColor = Color.Chocolate;
            btn_increase.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_increase.Location = new Point(0, 191);
            btn_increase.Name = "btn_increase";
            btn_increase.Size = new Size(340, 52);
            btn_increase.TabIndex = 7;
            btn_increase.Text = "Increase quantity";
            btn_increase.UseVisualStyleBackColor = false;
            // 
            // btn_reduce
            // 
            btn_reduce.BackColor = Color.Chocolate;
            btn_reduce.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_reduce.Location = new Point(0, 260);
            btn_reduce.Name = "btn_reduce";
            btn_reduce.Size = new Size(340, 52);
            btn_reduce.TabIndex = 8;
            btn_reduce.Text = "Reduce quantity";
            btn_reduce.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(392, 42);
            label1.Name = "label1";
            label1.Size = new Size(0, 62);
            label1.TabIndex = 9;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(392, 42);
            label2.Name = "label2";
            label2.Size = new Size(343, 62);
            label2.TabIndex = 10;
            label2.Text = "Cart Shopping";
            // 
            // btn_buying
            // 
            btn_buying.BackColor = Color.SandyBrown;
            btn_buying.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_buying.Location = new Point(0, 338);
            btn_buying.Name = "btn_buying";
            btn_buying.Size = new Size(340, 52);
            btn_buying.TabIndex = 11;
            btn_buying.Text = "Buying";
            btn_buying.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 156);
            label3.Name = "label3";
            label3.Size = new Size(209, 23);
            label3.TabIndex = 12;
            label3.Text = "Click on the product to :";
            // 
            // UC_Cart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            Controls.Add(label3);
            Controls.Add(btn_buying);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_reduce);
            Controls.Add(btn_increase);
            Controls.Add(dataGridView1);
            Name = "UC_Cart";
            Size = new Size(1110, 773);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btn_increase;
        private Button btn_reduce;
        private Label label1;
        private Label label2;
        private Button btn_buying;
        private Label label3;
    }
}
