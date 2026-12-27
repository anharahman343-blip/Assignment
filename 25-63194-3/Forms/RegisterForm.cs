using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using BazaarHub.Data;
using BazaarHub.Utils;

namespace BazaarHub.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
            cmbLocation.SelectedIndex = 0;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOwner = cmbRole.Text == "ShopOwner";
            grpShop.Enabled = isOwner;
            errorProvider.Clear();
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            bool ok = true;

            if (!Validator.IsValidFullName(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Enter 3-100 letters, spaces or dots.");
                ok = false;
            }
            if (!Validator.IsValidUsername(txtUsername.Text))
            {
                errorProvider.SetError(txtUsername, "Use 3-50 letters, numbers, dots or underscores.");
                ok = false;
            }
            if (!Validator.IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email address (e.g. name@mail.com).");
                ok = false;
            }
            if (!Validator.IsValidBdPhone(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Optional: 11 digits starting with 01 (e.g. 01712345678).");
                ok = false;
            }
            if (txtPassword.Text.Length < 4)
            {
                errorProvider.SetError(txtPassword, "Password must be at least 4 characters.");
                ok = false;
            }
            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider.SetError(txtConfirmPassword, "Passwords do not match.");
                ok = false;
            }

            if (cmbRole.Text == "ShopOwner")
            {
                if (Validator.IsEmpty(txtShopName.Text))
                {
                    errorProvider.SetError(txtShopName, "Enter your shop name.");
                    ok = false;
                }
                if (cmbLocation.SelectedIndex < 0)
                {
                    errorProvider.SetError(cmbLocation, "Select your shop location.");
                    ok = false;
                }
            }

            return ok;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            bool isOwner = cmbRole.Text == "ShopOwner";

            try
            {
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(txtUsername, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(email))
                {
                    errorProvider.SetError(txtEmail, "This email is already registered.");
                    return;
                }

                userRepository.Register(
                    txtFullName.Text.Trim(),
                    username,
                    txtPassword.Text,
                    email,
                    txtPhone.Text.Trim(),
                    cmbRole.Text,
                    isOwner ? txtShopName.Text.Trim() : null,
                    isOwner ? cmbLocation.Text : null);

                RegisteredUsername = username;

                string msg = isOwner
                    ? "Shop owner account created!\nStatus: Pending — Super Admin must approve your shop before you can sign in."
                    : "Customer account created!\nStatus: Active — You can sign in right now.";

                MessageBox.Show(this, msg, "Registration Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(this, "Username or email is already registered.",
                    "Duplicate Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Database error (SQL " + ex.Number + "): " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
