using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BingoStockManagement.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.MaximizeBox = false;
        btnLogin.Click += (s, e) => checkLogin();
        chkShwPw.CheckedChanged += (s, e) =>
        {
            txtPassword.PasswordChar = chkShwPw.Checked ? '\0' : '*';
        };
    }

    private void checkLogin()
    {

        if (string.IsNullOrEmpty(txtUsername.Text.Trim()))
        {
            MessageBox.Show("Missing Username", "Logging", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        else if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
        {
            MessageBox.Show("Missing Password", "Logging", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (txtUsername.Text != "admin" && txtPassword.Text != "admin123")
        {
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        txtUsername.Text = "";
        txtPassword.Text = "";
        this.Hide();
        (new MainForm()).Show();

    }
}
