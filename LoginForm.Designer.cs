namespace TicketTracker;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Label lblHeader = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox txtUsername = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox txtPassword = null!;
    private System.Windows.Forms.Button btnLogin = null!;
    private System.Windows.Forms.Button btnRegister = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeader = new System.Windows.Forms.Label();
        lblUsername = new System.Windows.Forms.Label();
        txtUsername = new System.Windows.Forms.TextBox();
        lblPassword = new System.Windows.Forms.Label();
        txtPassword = new System.Windows.Forms.TextBox();
        btnLogin = new System.Windows.Forms.Button();
        btnRegister = new System.Windows.Forms.Button();
        SuspendLayout();

        lblHeader.AutoSize = true;
        lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        lblHeader.Location = new System.Drawing.Point(28, 22);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new System.Drawing.Size(222, 25);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Ticket Tracker — Sign In";

        lblUsername.AutoSize = true;
        lblUsername.Location = new System.Drawing.Point(28, 66);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new System.Drawing.Size(60, 15);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Username";

        txtUsername.Location = new System.Drawing.Point(28, 86);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new System.Drawing.Size(300, 23);
        txtUsername.TabIndex = 2;

        lblPassword.AutoSize = true;
        lblPassword.Location = new System.Drawing.Point(28, 122);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new System.Drawing.Size(57, 15);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";

        txtPassword.Location = new System.Drawing.Point(28, 142);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new System.Drawing.Size(300, 23);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;

        btnLogin.Location = new System.Drawing.Point(28, 184);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new System.Drawing.Size(142, 32);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Sign In";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;

        btnRegister.Location = new System.Drawing.Point(186, 184);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new System.Drawing.Size(142, 32);
        btnRegister.TabIndex = 6;
        btnRegister.Text = "Create Account";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;

        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(358, 242);
        Controls.Add(btnRegister);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblHeader);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Sign In — Ticket Tracker";
        ResumeLayout(false);
        PerformLayout();
    }
}
