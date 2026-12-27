using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BazaarHub.Data;
using BazaarHub.Models;
using BazaarHub.Utils;

namespace BazaarHub.Forms
{
    public partial class SuperAdminForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private bool loading = true;

        public SuperAdminForm()
        {
            InitializeComponent();
        }

        internal SuperAdminForm(SuperAdmin admin) : this()
        {
            lblWelcome.Text = "Welcome, " + admin.FullName;
            lblSubHeader.Text = "Super Admin Dashboard  |  Signed in as " + admin.Username;
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            loading = false;
            LoadUsers();
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            if (!loading) LoadUsers();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            loading = true;
            txtSearch.Clear();
            cmbRole.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            loading = false;
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (!(Session.CurrentUser is SuperAdmin)) return;

            try
            {
                DataTable table = userRepository.GetUsers(
                    txtSearch.Text.Trim(), cmbRole.Text, cmbStatus.Text);
                dgvUsers.DataSource = table;

                if (dgvUsers.Columns.Contains("UserId"))
                {
                    dgvUsers.Columns["UserId"].HeaderText = "ID";
                    dgvUsers.Columns["UserId"].FillWeight = 40;
                }
                if (dgvUsers.Columns.Contains("FullName"))
                    dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                if (dgvUsers.Columns.Contains("ShopName"))
                    dgvUsers.Columns["ShopName"].HeaderText = "Shop";
                if (dgvUsers.Columns.Contains("CreatedAt"))
                {
                    dgvUsers.Columns["CreatedAt"].HeaderText = "Joined";
                    dgvUsers.Columns["CreatedAt"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                }
                if (dgvUsers.Columns.Contains("Email"))
                    dgvUsers.Columns["Email"].FillWeight = 145;

                int pending = table.Select("Status = 'Pending'").Length;
                int active = table.Select("Status = 'Active'").Length;
                lblStats.Text = "Users shown: " + table.Rows.Count +
                                "   |   Active: " + active +
                                "   |   Pending approval: " + pending;

                dgvUsers.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Database error (SQL " + ex.Number + "): " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvUsers.Columns.Contains("Status")) return;
            string status = Convert.ToString(dgvUsers.Rows[e.RowIndex].Cells["Status"].Value);
            if (status == "Pending")
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 196);
            else if (status == "Suspended")
                e.CellStyle.BackColor = Color.FromArgb(255, 224, 224);
        }

        private void ChangeSelectedStatus(string newStatus)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Please select a user row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvUsers.SelectedRows[0];
            string role = Convert.ToString(row.Cells["Role"].Value);
            string username = Convert.ToString(row.Cells["Username"].Value);
            string currentStatus = Convert.ToString(row.Cells["Status"].Value);
            int userId = Convert.ToInt32(row.Cells["UserId"].Value);

            if (role == "SuperAdmin")
            {
                MessageBox.Show(this, "The Super Admin account is protected and cannot be modified.",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentStatus == newStatus)
            {
                MessageBox.Show(this, username + " is already " + newStatus + ".",
                    "No Change", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                "Change status of '" + username + "' from " + currentStatus + " to " + newStatus + "?",
                "Confirm Status Change",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (userRepository.ChangeStatus(userId, newStatus))
                    LoadUsers();
                else
                    MessageBox.Show(this, "Status could not be updated.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Database error (SQL " + ex.Number + "): " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ChangeSelectedStatus("Active");
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            ChangeSelectedStatus("Suspended");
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
