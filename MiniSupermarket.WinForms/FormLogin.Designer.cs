namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            lblUser.AutoSize = true;
            lblUser.Location = new Point(28, 35);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tài khoản";

            txtUser.Location = new Point(125, 32);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(265, 27);
            txtUser.TabIndex = 0;

            lblPass.AutoSize = true;
            lblPass.Location = new Point(28, 85);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu";

            txtPass.Location = new Point(125, 82);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(265, 27);
            txtPass.TabIndex = 1;
            // Bật thuộc tính UseSystemPasswordChar = true để ẩn ký tự
            txtPass.UseSystemPasswordChar = true;

            btnLogin.Location = new Point(125, 135);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(265, 40);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 210);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Mini Supermarket";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
    }
}
