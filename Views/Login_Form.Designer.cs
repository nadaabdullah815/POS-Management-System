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
            txt_email = new TextBox();
            email = new Label();
            button1 = new Button();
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
            login_to_system.Location = new Point(427, 34);
            login_to_system.Name = "login_to_system";
            login_to_system.Size = new Size(553, 70);
            login_to_system.TabIndex = 0;
            login_to_system.Text = "Login To System";
            login_to_system.TextAlign = ContentAlignment.TopCenter;
            // 
            // username
            // 
            username.AutoSize = true;
            username.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            username.ForeColor = SystemColors.ActiveCaptionText;
            username.Location = new Point(33, 53);
            username.Name = "username";
            username.Size = new Size(127, 28);
            username.TabIndex = 1;
            username.Text = "User Name :";
            username.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // password
            // 
            password.AutoSize = true;
            password.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            password.ForeColor = SystemColors.ActiveCaptionText;
            password.Location = new Point(33, 191);
            password.Name = "password";
            password.Size = new Size(112, 28);
            password.TabIndex = 2;
            password.Text = "Password :";
            password.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(txt_email);
            panel1.Controls.Add(email);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txt_password);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(username);
            panel1.Controls.Add(password);
            panel1.Location = new Point(440, 143);
            panel1.Name = "panel1";
            panel1.Size = new Size(513, 434);
            panel1.TabIndex = 3;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(114, 125);
            txt_email.Name = "txt_email";
            txt_email.PlaceholderText = "Enter your email address";
            txt_email.Size = new Size(344, 27);
            txt_email.TabIndex = 7;
            // 
            // email
            // 
            email.AutoSize = true;
            email.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            email.ForeColor = SystemColors.ActiveCaptionText;
            email.Location = new Point(33, 125);
            email.Name = "email";
            email.Size = new Size(75, 28);
            email.TabIndex = 6;
            email.Text = "Email :";
            email.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(196, 337);
            button1.Name = "button1";
            button1.Size = new Size(120, 39);
            button1.TabIndex = 5;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            // 
            // txt_password
            // 
            txt_password.Anchor = AnchorStyles.None;
            txt_password.Location = new Point(151, 191);
            txt_password.MaxLength = 8;
            txt_password.Name = "txt_password";
            txt_password.PlaceholderText = "Enter password";
            txt_password.Size = new Size(307, 27);
            txt_password.TabIndex = 4;
            txt_password.UseSystemPasswordChar = true;
            // 
            // txt_username
            // 
            txt_username.Location = new Point(166, 54);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(292, 27);
            txt_username.TabIndex = 7;
            txt_username.Text = " ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(2, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(299, 287);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(51, 233);
            label1.Name = "label1";
            label1.Size = new Size(202, 20);
            label1.TabIndex = 5;
            label1.Text = "M a n a g e r W e a r h o u s e";
            // 
            // Login_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1435, 706);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(login_to_system);
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
        private Button button1;
        private TextBox txt_password;
        private TextBox txt_username;
        private PictureBox pictureBox1;
        private Label label1;
        private Label email;
        private TextBox txt_email;
    }
}