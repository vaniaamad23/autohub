namespace AutoHubApp.Forms
{
    partial class SearchForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.Label lblListingId;
        private System.Windows.Forms.TextBox txtListingId;
        private System.Windows.Forms.Button btnGetValuation;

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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblResults = new System.Windows.Forms.Label();
            this.lblListingId = new System.Windows.Forms.Label();
            this.txtListingId = new System.Windows.Forms.TextBox();
            this.btnGetValuation = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(100, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(400, 20);
            this.txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(520, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 25);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new System.Drawing.Point(12, 80);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.Size = new System.Drawing.Size(900, 300);
            this.dgvResults.TabIndex = 2;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 23);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(71, 13);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Search Term:";
            // 
            // lblResults
            // 
            this.lblResults.AutoSize = true;
            this.lblResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblResults.Location = new System.Drawing.Point(12, 60);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(0, 15);
            this.lblResults.TabIndex = 4;
            // 
            // lblListingId
            // 
            this.lblListingId.AutoSize = true;
            this.lblListingId.Location = new System.Drawing.Point(12, 400);
            this.lblListingId.Name = "lblListingId";
            this.lblListingId.Size = new System.Drawing.Size(60, 13);
            this.lblListingId.TabIndex = 5;
            this.lblListingId.Text = "Listing ID:";
            // 
            // txtListingId
            // 
            this.txtListingId.Location = new System.Drawing.Point(100, 397);
            this.txtListingId.Name = "txtListingId";
            this.txtListingId.Size = new System.Drawing.Size(150, 20);
            this.txtListingId.TabIndex = 6;
            // 
            // btnGetValuation
            // 
            this.btnGetValuation.Location = new System.Drawing.Point(270, 395);
            this.btnGetValuation.Name = "btnGetValuation";
            this.btnGetValuation.Size = new System.Drawing.Size(150, 25);
            this.btnGetValuation.TabIndex = 7;
            this.btnGetValuation.Text = "Get Valuation Range";
            this.btnGetValuation.UseVisualStyleBackColor = true;
            this.btnGetValuation.Click += new System.EventHandler(this.btnGetValuation_Click);
            // 
            // SearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 440);
            this.Controls.Add(this.btnGetValuation);
            this.Controls.Add(this.txtListingId);
            this.Controls.Add(this.lblListingId);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SearchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search Listings";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}


