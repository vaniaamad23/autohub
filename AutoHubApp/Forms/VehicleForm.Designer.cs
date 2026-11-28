namespace AutoHubApp.Forms
{
    partial class VehicleForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvVehicles;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.TextBox txtMileage;
        private System.Windows.Forms.TextBox txtCreatedBy;
        private System.Windows.Forms.ComboBox cmbModelYear;
        private System.Windows.Forms.ComboBox cmbFuelType;
        private System.Windows.Forms.ComboBox cmbTransmission;
        private System.Windows.Forms.ComboBox cmbBodyType;
        private System.Windows.Forms.NumericUpDown nudCondition;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblVIN;
        private System.Windows.Forms.Label lblModelYear;
        private System.Windows.Forms.Label lblMileage;
        private System.Windows.Forms.Label lblFuelType;
        private System.Windows.Forms.Label lblTransmission;
        private System.Windows.Forms.Label lblBodyType;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCount;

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
            this.dgvVehicles = new System.Windows.Forms.DataGridView();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.txtMileage = new System.Windows.Forms.TextBox();
            this.txtCreatedBy = new System.Windows.Forms.TextBox();
            this.cmbModelYear = new System.Windows.Forms.ComboBox();
            this.cmbFuelType = new System.Windows.Forms.ComboBox();
            this.cmbTransmission = new System.Windows.Forms.ComboBox();
            this.cmbBodyType = new System.Windows.Forms.ComboBox();
            this.nudCondition = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblVIN = new System.Windows.Forms.Label();
            this.lblModelYear = new System.Windows.Forms.Label();
            this.lblMileage = new System.Windows.Forms.Label();
            this.lblFuelType = new System.Windows.Forms.Label();
            this.lblTransmission = new System.Windows.Forms.Label();
            this.lblBodyType = new System.Windows.Forms.Label();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCondition)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvVehicles
            // 
            this.dgvVehicles.AllowUserToAddRows = false;
            this.dgvVehicles.AllowUserToDeleteRows = false;
            this.dgvVehicles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehicles.Location = new System.Drawing.Point(12, 12);
            this.dgvVehicles.Name = "dgvVehicles";
            this.dgvVehicles.ReadOnly = true;
            this.dgvVehicles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVehicles.Size = new System.Drawing.Size(900, 250);
            this.dgvVehicles.TabIndex = 0;
            // 
            // txtVIN
            // 
            this.txtVIN.Location = new System.Drawing.Point(100, 280);
            this.txtVIN.MaxLength = 32;
            this.txtVIN.Name = "txtVIN";
            this.txtVIN.Size = new System.Drawing.Size(200, 20);
            this.txtVIN.TabIndex = 1;
            // 
            // txtMileage
            // 
            this.txtMileage.Location = new System.Drawing.Point(100, 310);
            this.txtMileage.Name = "txtMileage";
            this.txtMileage.Size = new System.Drawing.Size(200, 20);
            this.txtMileage.TabIndex = 2;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(100, 400);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Size = new System.Drawing.Size(200, 20);
            this.txtCreatedBy.TabIndex = 8;
            // 
            // cmbModelYear
            // 
            this.cmbModelYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModelYear.FormattingEnabled = true;
            this.cmbModelYear.Location = new System.Drawing.Point(100, 340);
            this.cmbModelYear.Name = "cmbModelYear";
            this.cmbModelYear.Size = new System.Drawing.Size(200, 21);
            this.cmbModelYear.TabIndex = 3;
            // 
            // cmbFuelType
            // 
            this.cmbFuelType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFuelType.FormattingEnabled = true;
            this.cmbFuelType.Items.AddRange(new object[] { "PETROL", "DIESEL", "ELECTRIC", "HYBRID" });
            this.cmbFuelType.Location = new System.Drawing.Point(400, 280);
            this.cmbFuelType.Name = "cmbFuelType";
            this.cmbFuelType.Size = new System.Drawing.Size(200, 21);
            this.cmbFuelType.TabIndex = 4;
            // 
            // cmbTransmission
            // 
            this.cmbTransmission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTransmission.FormattingEnabled = true;
            this.cmbTransmission.Items.AddRange(new object[] { "AUTO", "MANUAL", "CVT" });
            this.cmbTransmission.Location = new System.Drawing.Point(400, 310);
            this.cmbTransmission.Name = "cmbTransmission";
            this.cmbTransmission.Size = new System.Drawing.Size(200, 21);
            this.cmbTransmission.TabIndex = 5;
            // 
            // cmbBodyType
            // 
            this.cmbBodyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBodyType.FormattingEnabled = true;
            this.cmbBodyType.Items.AddRange(new object[] { "SEDAN", "SUV", "HATCHBACK", "COUPE", "TRUCK" });
            this.cmbBodyType.Location = new System.Drawing.Point(400, 340);
            this.cmbBodyType.Name = "cmbBodyType";
            this.cmbBodyType.Size = new System.Drawing.Size(200, 21);
            this.cmbBodyType.TabIndex = 6;
            // 
            // nudCondition
            // 
            this.nudCondition.Location = new System.Drawing.Point(400, 370);
            this.nudCondition.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudCondition.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCondition.Name = "nudCondition";
            this.nudCondition.Size = new System.Drawing.Size(200, 20);
            this.nudCondition.TabIndex = 7;
            this.nudCondition.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(650, 280);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Add Vehicle";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(650, 320);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblVIN
            // 
            this.lblVIN.AutoSize = true;
            this.lblVIN.Location = new System.Drawing.Point(12, 283);
            this.lblVIN.Name = "lblVIN";
            this.lblVIN.Size = new System.Drawing.Size(28, 13);
            this.lblVIN.TabIndex = 11;
            this.lblVIN.Text = "VIN:";
            // 
            // lblModelYear
            // 
            this.lblModelYear.AutoSize = true;
            this.lblModelYear.Location = new System.Drawing.Point(12, 343);
            this.lblModelYear.Name = "lblModelYear";
            this.lblModelYear.Size = new System.Drawing.Size(65, 13);
            this.lblModelYear.TabIndex = 12;
            this.lblModelYear.Text = "Model Year:";
            // 
            // lblMileage
            // 
            this.lblMileage.AutoSize = true;
            this.lblMileage.Location = new System.Drawing.Point(12, 313);
            this.lblMileage.Name = "lblMileage";
            this.lblMileage.Size = new System.Drawing.Size(47, 13);
            this.lblMileage.TabIndex = 13;
            this.lblMileage.Text = "Mileage:";
            // 
            // lblFuelType
            // 
            this.lblFuelType.AutoSize = true;
            this.lblFuelType.Location = new System.Drawing.Point(320, 283);
            this.lblFuelType.Name = "lblFuelType";
            this.lblFuelType.Size = new System.Drawing.Size(58, 13);
            this.lblFuelType.TabIndex = 14;
            this.lblFuelType.Text = "Fuel Type:";
            // 
            // lblTransmission
            // 
            this.lblTransmission.AutoSize = true;
            this.lblTransmission.Location = new System.Drawing.Point(320, 313);
            this.lblTransmission.Name = "lblTransmission";
            this.lblTransmission.Size = new System.Drawing.Size(72, 13);
            this.lblTransmission.TabIndex = 15;
            this.lblTransmission.Text = "Transmission:";
            // 
            // lblBodyType
            // 
            this.lblBodyType.AutoSize = true;
            this.lblBodyType.Location = new System.Drawing.Point(320, 343);
            this.lblBodyType.Name = "lblBodyType";
            this.lblBodyType.Size = new System.Drawing.Size(61, 13);
            this.lblBodyType.TabIndex = 16;
            this.lblBodyType.Text = "Body Type:";
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(320, 373);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(54, 13);
            this.lblCondition.TabIndex = 17;
            this.lblCondition.Text = "Condition:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Location = new System.Drawing.Point(12, 403);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(65, 13);
            this.lblCreatedBy.TabIndex = 18;
            this.lblCreatedBy.Text = "Created By:";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblCount.Location = new System.Drawing.Point(650, 360);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 15);
            this.lblCount.TabIndex = 19;
            // 
            // VehicleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 440);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.lblBodyType);
            this.Controls.Add(this.lblTransmission);
            this.Controls.Add(this.lblFuelType);
            this.Controls.Add(this.lblMileage);
            this.Controls.Add(this.lblModelYear);
            this.Controls.Add(this.lblVIN);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.nudCondition);
            this.Controls.Add(this.cmbBodyType);
            this.Controls.Add(this.cmbTransmission);
            this.Controls.Add(this.cmbFuelType);
            this.Controls.Add(this.cmbModelYear);
            this.Controls.Add(this.txtCreatedBy);
            this.Controls.Add(this.txtMileage);
            this.Controls.Add(this.txtVIN);
            this.Controls.Add(this.dgvVehicles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VehicleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vehicle Management";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}


