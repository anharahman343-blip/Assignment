using System;
using System.Windows.Forms;
using BazaarHub.Models;

namespace BazaarHub.Forms
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
        }

        internal CustomerForm(Customer customer) : this()
        {
            lblWelcome.Text = "Welcome, " + customer.FullName;
            lblSubHeader.Text = "Customer Dashboard  |  Role: " + customer.Role;
            lblNameValue.Text = customer.FullName;
            lblUsernameValue.Text = customer.Username;
            lblEmailValue.Text = customer.Email;
            lblRoleValue.Text = customer.Role;
            lblStatusValue.Text = "Active";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this, "Do you want to sign out?",
                "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                this.Close();
        }
    }
}
