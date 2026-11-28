namespace AutoHubApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnListings;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnStatistics;
        private System.Windows.Forms.Button btnSwitchBLL;
        private System.Windows.Forms.Label lblBLLStatus;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblTitle;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnVehicles = new System.Windows.Forms.Button();
            this.btnListings = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnStatistics = new System.Windows.Forms.Button();
            this.btnSwitchBLL = new System.Windows.Forms.Button();
            this.lblBLLStatus = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AutoHub Database";
            // 
            // btnUsers
            // 
            this.btnUsers.Location = new System.Drawing.Point(17, 60);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(150, 40);
            this.btnUsers.TabIndex = 1;
            this.btnUsers.Text = "Manage Users";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnVehicles
            // 
            this.btnVehicles.Location = new System.Drawing.Point(17, 110);
            this.btnVehicles.Name = "btnVehicles";
            this.btnVehicles.Size = new System.Drawing.Size(150, 40);
            this.btnVehicles.TabIndex = 2;
            this.btnVehicles.Text = "Manage Vehicles";
            this.btnVehicles.UseVisualStyleBackColor = true;
            this.btnVehicles.Click += new System.EventHandler(this.btnVehicles_Click);
            // 
            // btnListings
            // 
            this.btnListings.Location = new System.Drawing.Point(17, 160);
            this.btnListings.Name = "btnListings";
            this.btnListings.Size = new System.Drawing.Size(150, 40);
            this.btnListings.TabIndex = 3;
            this.btnListings.Text = "Manage Listings";
            this.btnListings.UseVisualStyleBackColor = true;
            this.btnListings.Click += new System.EventHandler(this.btnListings_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(17, 210);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(150, 40);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search Listings";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnStatistics
            // 
            this.btnStatistics.Location = new System.Drawing.Point(17, 260);
            this.btnStatistics.Name = "btnStatistics";
            this.btnStatistics.Size = new System.Drawing.Size(150, 40);
            this.btnStatistics.TabIndex = 5;
            this.btnStatistics.Text = "View Statistics";
            this.btnStatistics.UseVisualStyleBackColor = true;
            this.btnStatistics.Click += new System.EventHandler(this.btnStatistics_Click);
            // 
            // btnSwitchBLL
            // 
            this.btnSwitchBLL.BackColor = System.Drawing.Color.LightBlue;
            this.btnSwitchBLL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSwitchBLL.Location = new System.Drawing.Point(200, 60);
            this.btnSwitchBLL.Name = "btnSwitchBLL";
            this.btnSwitchBLL.Size = new System.Drawing.Size(200, 40);
            this.btnSwitchBLL.TabIndex = 6;
            this.btnSwitchBLL.Text = "Switch BLL Mode";
            this.btnSwitchBLL.UseVisualStyleBackColor = false;
            this.btnSwitchBLL.Click += new System.EventHandler(this.btnSwitchBLL_Click);
            // 
            // lblBLLStatus
            // 
            this.lblBLLStatus.AutoSize = true;
            this.lblBLLStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblBLLStatus.Location = new System.Drawing.Point(200, 110);
            this.lblBLLStatus.Name = "lblBLLStatus";
            this.lblBLLStatus.Size = new System.Drawing.Size(120, 17);
            this.lblBLLStatus.TabIndex = 7;
            this.lblBLLStatus.Text = "Current BLL: LINQ";
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Location = new System.Drawing.Point(200, 140);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(0, 13);
            this.lblStats.TabIndex = 8;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 320);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.lblBLLStatus);
            this.Controls.Add(this.btnSwitchBLL);
            this.Controls.Add(this.btnStatistics);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnListings);
            this.Controls.Add(this.btnVehicles);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutoHub - Main Menu";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}


