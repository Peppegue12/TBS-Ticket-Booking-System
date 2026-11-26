using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

partial class LoginForm
{
    // Required designer variable.
    private IContainer components = null;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnRegister;
    private Label lblMessage;

    private void InitializeComponent() // Method required for Designer support
    {
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnRegister = new Button();
        lblMessage = new Label();
        SuspendLayout();
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(20, 20);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(200, 23);
        txtUsername.TabIndex = 0;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(20, 50);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(200, 23);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(20, 85);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(95, 30);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnRegister
        // 
        btnRegister.Location = new Point(125, 85);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(95, 30);
        btnRegister.TabIndex = 3;
        btnRegister.Text = "Register";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;
        // 
        // lblMessage
        // 
        lblMessage.Location = new Point(20, 125);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(200, 40);
        lblMessage.TabIndex = 4;
        // 
        // LoginForm
        // 
        ClientSize = new Size(250, 180);
        Controls.Add(txtUsername);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnRegister);
        Controls.Add(lblMessage);
        Name = "LoginForm";
        ResumeLayout(false);
        PerformLayout();
    }

    // Dispose method to clean up resources
    protected override void Dispose(bool disposing) 
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
}