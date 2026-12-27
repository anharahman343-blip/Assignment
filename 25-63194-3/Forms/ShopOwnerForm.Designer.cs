namespace BazaarHub.Forms
{
    partial class ShopOwnerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.lblEmailValue = new System.Windows.Forms.Label();
            this.lblEmailCaption = new System.Windows.Forms.Label();
            this.lblUsernameValue = new System.Windows.Forms.Label();
            this.lblUsernameCaption = new System.Windows.Forms.Label();
            this.lblLocationValue = new System.Windows.Forms.Label();
            this.lblLocationCaption = new System.Windows.Forms.Label();
            this.lblShopValue = new System.Windows.Forms.Label();
            this.lblShopCaption = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(92)))));
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblSubHeader);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(540, 74);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(100)))), ((int)(((byte)(20)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(424, 20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(92, 34);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Sign Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblSubHeader
            // 
            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.lblSubHeader.Location = new System.Drawing.Point(24, 44);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Size = new System.Drawing.Size(137, 15);
            this.lblSubHeader.TabIndex = 1;
            this.lblSubHeader.Text = "Shop Owner Dashboard";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(22, 12);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(222, 28);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Shop Owner";
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblStatusValue);
            this.grpInfo.Controls.Add(this.lblStatusCaption);
            this.grpInfo.Controls.Add(this.lblEmailValue);
            this.grpInfo.Controls.Add(this.lblEmailCaption);
            this.grpInfo.Controls.Add(this.lblUsernameValue);
            this.grpInfo.Controls.Add(this.lblUsernameCaption);
            this.grpInfo.Controls.Add(this.lblLocationValue);
            this.grpInfo.Controls.Add(this.lblLocationCaption);
            this.grpInfo.Controls.Add(this.lblShopValue);
            this.grpInfo.Controls.Add(this.lblShopCaption);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpInfo.Location = new System.Drawing.Point(26, 98);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(488, 178);
            this.grpInfo.TabIndex = 1;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Active Session & Shop Profile";
            // 
            // lblShopCaption
            // 
            this.lblShopCaption.AutoSize = true;
            this.lblShopCaption.Location = new System.Drawing.Point(20, 32);
            this.lblShopCaption.Name = "lblShopCaption";
            this.lblShopCaption.Size = new System.Drawing.Size(81, 17);
            this.lblShopCaption.TabIndex = 0;
            this.lblShopCaption.Text = "Shop Name:";
            // 
            // lblShopValue
            // 
            this.lblShopValue.AutoSize = true;
            this.lblShopValue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblShopValue.Location = new System.Drawing.Point(130, 32);
            this.lblShopValue.Name = "lblShopValue";
            this.lblShopValue.Size = new System.Drawing.Size(14, 17);
            this.lblShopValue.TabIndex = 1;
            this.lblShopValue.Text = "-";
            // 
            // lblLocationCaption
            // 
            this.lblLocationCaption.AutoSize = true;
            this.lblLocationCaption.Location = new System.Drawing.Point(20, 60);
            this.lblLocationCaption.Name = "lblLocationCaption";
            this.lblLocationCaption.Size = new System.Drawing.Size(65, 17);
            this.lblLocationCaption.TabIndex = 2;
            this.lblLocationCaption.Text = "Location:";
            // 
            // lblLocationValue
            // 
            this.lblLocationValue.AutoSize = true;
            this.lblLocationValue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocationValue.Location = new System.Drawing.Point(130, 60);
            this.lblLocationValue.Name = "lblLocationValue";
            this.lblLocationValue.Size = new System.Drawing.Size(14, 17);
            this.lblLocationValue.TabIndex = 3;
            this.lblLocationValue.Text = "-";
            // 
            // lblUsernameCaption
            // 
            this.lblUsernameCaption.AutoSize = true;
            this.lblUsernameCaption.Location = new System.Drawing.Point(20, 88);
            this.lblUsernameCaption.Name = "lblUsernameCaption";
            this.lblUsernameCaption.Size = new System.Drawing.Size(74, 17);
            this.lblUsernameCaption.TabIndex = 4;
            this.lblUsernameCaption.Text = "Username:";
            // 
            // lblUsernameValue
            // 
            this.lblUsernameValue.AutoSize = true;
            this.lblUsernameValue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUsernameValue.Location = new System.Drawing.Point(130, 88);
            this.lblUsernameValue.Name = "lblUsernameValue";
            this.lblUsernameValue.Size = new System.Drawing.Size(14, 17);
            this.lblUsernameValue.TabIndex = 5;
            this.lblUsernameValue.Text = "-";
            // 
            // lblEmailCaption
            // 
            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.Location = new System.Drawing.Point(20, 116);
            this.lblEmailCaption.Name = "lblEmailCaption";
            this.lblEmailCaption.Size = new System.Drawing.Size(45, 17);
            this.lblEmailCaption.TabIndex = 6;
            this.lblEmailCaption.Text = "Email:";
            // 
            // lblEmailValue
            // 
            this.lblEmailValue.AutoSize = true;
            this.lblEmailValue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmailValue.Location = new System.Drawing.Point(130, 116);
            this.lblEmailValue.Name = "lblEmailValue";
            this.lblEmailValue.Size = new System.Drawing.Size(14, 17);
            this.lblEmailValue.TabIndex = 7;
            this.lblEmailValue.Text = "-";
            // 
            // lblStatusCaption
            // 
            this.lblStatusCaption.AutoSize = true;
            this.lblStatusCaption.Location = new System.Drawing.Point(20, 144);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(50, 17);
            this.lblStatusCaption.TabIndex = 8;
            this.lblStatusCaption.Text = "Status:";
            // 
            // lblStatusValue
            // 
            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(147)))), ((int)(((byte)(111)))));
            this.lblStatusValue.Location = new System.Drawing.Point(130, 144);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(47, 17);
            this.lblStatusValue.TabIndex = 9;
            this.lblStatusValue.Text = "Active";
            // 
            // lblNote
            // 
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblNote.ForeColor = System.Drawing.Color.Gray;
            this.lblNote.Location = new System.Drawing.Point(26, 290);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(488, 34);
            this.lblNote.TabIndex = 2;
            this.lblNote.Text = "Lab 09 Role Dashboard — Opened polymorphically via ShopOwner.CreateDashboard().\r\nSigning out clears Session.CurrentUser and returns to LoginForm.";
            // 
            // ShopOwnerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(540, 338);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ShopOwnerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BazaarHub - Shop Owner Dashboard";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblShopCaption;
        private System.Windows.Forms.Label lblShopValue;
        private System.Windows.Forms.Label lblLocationCaption;
        private System.Windows.Forms.Label lblLocationValue;
        private System.Windows.Forms.Label lblUsernameCaption;
        private System.Windows.Forms.Label lblUsernameValue;
        private System.Windows.Forms.Label lblEmailCaption;
        private System.Windows.Forms.Label lblEmailValue;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Label lblNote;
    }
}
