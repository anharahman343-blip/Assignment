using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BazaarHub.Data;
using BazaarHub.Models;
using BazaarHub.Utils;

namespace BazaarHub.Forms
{
    /// <summary>
    /// Lab 09 educational form comparing unsafe concatenated SQL (illustration only,
    /// not executed against the real DB) vs. safe parameterized SQL (live query).
    /// </summary>
    public partial class InjectionDemoForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        public InjectionDemoForm()
        {
            InitializeComponent();
        }

        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            string u = txtUsername.Text;
            string hash = PasswordHasher.Hash(txtPassword.Text);
            string unsafeSql =
                "SELECT FullName, Role FROM dbo.Users WHERE Username = '" + u +
                "' AND PasswordHash = '" + hash + "';";

            txtSql.Text = unsafeSql;
            lblResult.ForeColor = Color.FromArgb(192, 57, 43);

            if (u.Contains("'"))
            {
                lblResult.Text =
                    "UNSAFE SQL (illustration): The quote (') breaks out of the string literal! " +
                    "With input like  admin' --  the password check is commented out and bypassed.";
            }
            else
            {
                lblResult.Text =
                    "UNSAFE SQL (illustration): String concatenation mixes data with SQL code. " +
                    "Never use this pattern in real applications.";
            }
        }

        private void btnSafe_Click(object sender, EventArgs e)
        {
            string u = txtUsername.Text.Trim();
            string hash = PasswordHasher.Hash(txtPassword.Text);

            txtSql.Text =
                "SELECT u.UserId, u.FullName, u.Username, u.Role, u.Status\r\n" +
                "FROM dbo.Users u\r\n" +
                "WHERE u.Username = @username AND u.PasswordHash = @hash;\r\n\r\n" +
                "@username = " + u + "\r\n" +
                "@hash     = " + hash;

            try
            {
                string error;
                User user = userRepository.Login(u, txtPassword.Text, out error);
                if (user == null)
                {
                    lblResult.ForeColor = Color.FromArgb(26, 147, 111);
                    lblResult.Text = "SAFE (live parameterized query): Refused — " + error;
                }
                else
                {
                    lblResult.ForeColor = Color.FromArgb(15, 76, 92);
                    lblResult.Text = "SAFE (live parameterized query): Matched " +
                                     user.FullName + " (" + user.Role + "). No session opened.";
                }
            }
            catch (SqlException ex)
            {
                lblResult.ForeColor = Color.FromArgb(192, 57, 43);
                lblResult.Text = "Database error (SQL " + ex.Number + "): Check App.config & Schema.sql.";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
