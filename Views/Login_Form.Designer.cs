namespace Adavanced_programming_project.Views
{
    partial class Login_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login_Form));
            login_to_system = new Label();
            username = new Label();
            password = new Label();
            panel1 = new Panel();
            btn_login = new Button();
            txt_password = new TextBox();
            txt_username = new TextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // login_to_system
            // 
            login_to_system.Anchor = AnchorStyles.Top;
            login_to_system.AutoSize = true;
            login_to_system.Font = new Font("Bookman Old Style", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login_to_system.ForeColor = SystemColors.ControlLightLight;
            login_to_system.Location = new Point(534, 42);
            login_to_system.Margin = new Padding(4, 0, 4, 0);
            login_to_system.Name = "login_to_system";
            login_to_system.Size = new Size(663, 84);
            login_to_system.TabIndex = 0;
            login_to_system.Text = "Login To System";
            login_to_system.TextAlign = ContentAlignment.TopCenter;
            // 
            // username
            // 
            username.AutoSize = true;
            username.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            username.ForeColor = SystemColors.ActiveCaptionText;
            username.Location = new Point(52, 69);
            username.Margin = new Padding(4, 0, 4, 0);
            username.Name = "username";
            username.Size = new Size(153, 32);
            username.TabIndex = 1;
            username.Text = "User Name :";
            username.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // password
            // 
            password.AutoSize = true;
            password.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            password.ForeColor = SystemColors.ActiveCaptionText;
            password.Location = new Point(71, 149);
            password.Margin = new Padding(4, 0, 4, 0);
            password.Name = "password";
            password.Size = new Size(136, 32);
            password.TabIndex = 2;
            password.Text = "Password :";
            password.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(btn_login);
            panel1.Controls.Add(txt_password);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(username);
            panel1.Controls.Add(password);
            panel1.Location = new Point(556, 243);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(641, 359);
            panel1.TabIndex = 3;
            // 
            // btn_login
            // 
            btn_login.BackColor = Color.Blue;
            btn_login.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_login.ForeColor = Color.White;
            btn_login.Location = new Point(448, 274);
            btn_login.Margin = new Padding(4);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(150, 49);
            btn_login.TabIndex = 5;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = false;
            btn_login.Click += btn_login_Click;
            // 
            // txt_password
            // 
            txt_password.Anchor = AnchorStyles.None;
            txt_password.Location = new Point(215, 149);
            txt_password.Margin = new Padding(4);
            txt_password.MaxLength = 8;
            txt_password.Name = "txt_password";
            txt_password.PlaceholderText = "Enter Password";
            txt_password.Size = new Size(383, 31);
            txt_password.TabIndex = 4;
            txt_password.UseSystemPasswordChar = true;
            // 
            // txt_username
            // 
            txt_username.Location = new Point(215, 71);
            txt_username.Margin = new Padding(4);
            txt_username.Name = "txt_username";
            txt_username.PlaceholderText = "Enter Username";
            txt_username.Size = new Size(383, 31);
            txt_username.TabIndex = 7;
            txt_username.Text = " ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(2, 0);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(374, 359);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(64, 291);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(246, 25);
            label1.TabIndex = 5;
            label1.Text = "M a n a g e r W e a r h o u s e";
            // 
            // Login_Form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1794, 882);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(login_to_system);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MinimizeBox = false;
            Name = "Login_Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label login_to_system;
        private Label username;
        private Label password;
        private Panel panel1;
        private Button btn_login;
        private TextBox txt_password;
        private TextBox txt_username;
        private PictureBox pictureBox1;
        private Label label1;
    }
}