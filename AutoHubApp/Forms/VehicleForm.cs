using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoHubApp.Interfaces;
using AutoHubApp.Models;

namespace AutoHubApp.Forms
{
    public partial class VehicleForm : Form
    {
        private IBusinessLogic _businessLogic;
        private List<Vehicle> _vehicles;
        private List<ModelYear> _modelYears;

        public VehicleForm(IBusinessLogic businessLogic)
        {
            InitializeComponent();
            _businessLogic = businessLogic;
            LoadModelYears();
            LoadVehicles();
        }

        private void LoadModelYears()
        {
            try
            {
                // Get model years from database
                using (var context = new Data.AutoHubDbContext())
                {
                    _modelYears = context.ModelYears.OrderByDescending(m => m.Year).ToList();
                    cmbModelYear.DataSource = _modelYears;
                    cmbModelYear.DisplayMember = "Year";
                    cmbModelYear.ValueMember = "ModelyearId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading model years: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadVehicles()
        {
            try
            {
                _vehicles = _businessLogic.GetAllVehicles();
                dgvVehicles.DataSource = _vehicles;
                dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblCount.Text = $"Total Vehicles: {_vehicles.Count:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading vehicles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var vehicle = new Vehicle
                {
                    Vin = string.IsNullOrWhiteSpace(txtVIN.Text) ? null : txtVIN.Text.Trim(),
                    ModelyearId = (int)cmbModelYear.SelectedValue,
                    MileageKm = int.Parse(txtMileage.Text),
                    FuelType = cmbFuelType.SelectedItem?.ToString() ?? "PETROL",
                    Transmission = cmbTransmission.SelectedItem?.ToString() ?? "AUTO",
                    BodyType = cmbBodyType.SelectedItem?.ToString() ?? "SEDAN",
                    ConditionGrade = byte.Parse(nudCondition.Value.ToString()),
                    CreatedBy = int.Parse(txtCreatedBy.Text)
                };

                if (_businessLogic.CreateVehicle(vehicle))
                {
                    MessageBox.Show("Vehicle created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadVehicles();
                }
                else
                {
                    MessageBox.Show("Failed to create vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating vehicle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // VIN validation (optional but if provided, check length)
            if (!string.IsNullOrWhiteSpace(txtVIN.Text) && txtVIN.Text.Length > 32)
            {
                MessageBox.Show("VIN must be 32 characters or less.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVIN.Focus();
                return false;
            }

            // Mileage validation
            if (string.IsNullOrWhiteSpace(txtMileage.Text))
            {
                MessageBox.Show("Mileage is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMileage.Focus();
                return false;
            }

            if (!int.TryParse(txtMileage.Text, out int mileage) || mileage < 0 || mileage > 1000000)
            {
                MessageBox.Show("Mileage must be a number between 0 and 1,000,000 km.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMileage.Focus();
                return false;
            }

            // Condition grade validation
            if (nudCondition.Value < 1 || nudCondition.Value > 5)
            {
                MessageBox.Show("Condition grade must be between 1 and 5.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCondition.Focus();
                return false;
            }

            // Created by validation
            if (string.IsNullOrWhiteSpace(txtCreatedBy.Text))
            {
                MessageBox.Show("Created By (User ID) is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCreatedBy.Focus();
                return false;
            }

            if (!int.TryParse(txtCreatedBy.Text, out int createdBy) || createdBy < 1)
            {
                MessageBox.Show("Created By must be a valid User ID (positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCreatedBy.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtVIN.Clear();
            txtMileage.Clear();
            txtCreatedBy.Clear();
            cmbModelYear.SelectedIndex = 0;
            cmbFuelType.SelectedIndex = 0;
            cmbTransmission.SelectedIndex = 0;
            cmbBodyType.SelectedIndex = 0;
            nudCondition.Value = 3;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadVehicles();
        }
    }
}

