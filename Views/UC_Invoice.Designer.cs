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
            dataGridView1 = new DataGridView();
            label2 = new Label();
            label_totalprice = new Label();
            btn_done = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 25);
            label1.Name = "label1";
            label1.Size = new Size(144, 23);
            label1.TabIndex = 0;
            label1.Text = "Customer Name :";
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label_name.Location = new Point(163, 22);
            label_name.Name = "label_name";
            label_name.Size = new Size(136, 25);
            label_name.TabIndex = 1;
            label_name.Text = "customer name";
            // 
            // label_date
            // 
            label_date.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label_date.AutoSize = true;
            label_date.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_date.Location = new Point(669, 22);
            label_date.Name = "label_date";
            label_date.Size = new Size(62, 25);
            label_date.TabIndex = 2;
            label_date.Text = "label2";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 65);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(787, 563);
            dataGridView1.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 655);
            label2.Name = "label2";
            label2.Size = new Size(138, 31);
            label2.TabIndex = 4;
            label2.Text = "Total Price :";
            // 
            // label_totalprice
            // 
            label_totalprice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label_totalprice.AutoSize = true;
            label_totalprice.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_totalprice.Location = new Point(159, 660);
            label_totalprice.Name = "label_totalprice";
            label_totalprice.Size = new Size(56, 25);
            label_totalprice.TabIndex = 5;
            label_totalprice.Text = "000.0";
            // 
            // btn_done
            // 
            btn_done.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_done.BackColor = Color.ForestGreen;
            btn_done.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_done.Location = new Point(658, 706);
            btn_done.Name = "btn_done";
            btn_done.Size = new Size(105, 53);
            btn_done.TabIndex = 6;
            btn_done.Text = "Done";
            btn_done.UseVisualStyleBackColor = false;
            // 
            // UC_Invoice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_done);
            Controls.Add(label_totalprice);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label_date);
            Controls.Add(label_name);
            Controls.Add(label1);
            Name = "UC_Invoice";
            Size = new Size(787, 777);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label_name;
        private Label label_date;
        private DataGridView dataGridView1;
        private Label label2;
        private Label label_totalprice;
        private Button btn_done;
    }
}
