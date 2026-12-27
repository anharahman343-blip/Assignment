using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using BazaarHub.Data;
using BazaarHub.Models;
using BazaarHub.Utils;

namespace BazaarHub.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private int failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (Validator.IsEmpty(txtUsername.Text) || Validator.IsEmpty(txtPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                if (Validator.IsEmpty(txtUsername.Text)) txtUsername.Focus();
                else txtPassword.Focus();
                return;
            }

            try
            {
                string error;
                User user = userRepository.Login(txtUsername.Text.Trim(), txtPassword.Text, out error);

                if (user == null)
                {
                    failedAttempts++;
                    lblMessage.Text = error + " (attempt " + failedAttempts + " of 3)";
                    txtPassword.Clear();
                    txtPassword.Focus();

                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text = "Too many failed attempts. Please restart the app.";
                    }
                    return;
                }

                // Success: store user in Session and open role dashboard polymorphically
                failedAttempts = 0;
                Session.CurrentUser = user;

                Form dashboard = user.CreateDashboard();
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this,
                    "Could not reach SQL Server (Error " + ex.Number + ").\n" +
                    "Check App.config and run Database\\Schema.sql first.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            chkShowPassword.Checked = false;
            lblMessage.Text = "";
            this.Show();
            txtUsername.Focus();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm regForm = new RegisterForm())
            {
                if (regForm.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = regForm.RegisteredUsername;
                    txtPassword.Clear();
                    lblMessage.Text = "";
                    txtPassword.Focus();
                }
            }
        }

        private void lnkTestConnection_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string message;
            bool ok = DbHelper.TestConnection(out message);
            MessageBox.Show(this, message,
                ok ? "Connection Successful" : "Connection Failed",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void lnkInjectionDemo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (InjectionDemoForm demo = new InjectionDemoForm())
            {
                demo.ShowDialog(this);
            }
        }
    }
}
