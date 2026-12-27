using System;
using System.Windows.Forms;
using BazaarHub.Models;

namespace BazaarHub.Forms
{
    public partial class ShopOwnerForm : Form
    {
        public ShopOwnerForm()
        {
            InitializeComponent();
        }

        internal ShopOwnerForm(ShopOwner owner) : this()
        {
            lblWelcome.Text = "Welcome, " + owner.FullName;
            lblSubHeader.Text = "Shop Owner Dashboard  |  Role: " + owner.Role;
            lblShopValue.Text = owner.ShopName;
            lblLocationValue.Text = owner.Location;
            lblUsernameValue.Text = owner.Username;
            lblEmailValue.Text = owner.Email;
            lblStatusValue.Text = "Active (Approved by Super Admin)";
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
