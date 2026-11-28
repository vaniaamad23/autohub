using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoHubApp.Data;
using AutoHubApp.Interfaces;
using AutoHubApp.Models;

namespace AutoHubApp.Forms
{
    public partial class ListingForm : Form
    {
        private IBusinessLogic _businessLogic;
        private List<Listing> _listings;
        private List<User> _users;
        private List<Vehicle> _vehicles;
        private List<Part> _parts;

        public ListingForm(IBusinessLogic businessLogic)
        {
            InitializeComponent();
            _businessLogic = businessLogic;
            LoadUsers();
            LoadVehicles();
            LoadParts();
            LoadListings();
        }

        private void LoadUsers()
        {
            try
            {
                _users = _businessLogic.GetAllUsers();
                cmbSeller.DataSource = _users;
                cmbSeller.DisplayMember = "FullName";
                cmbSeller.ValueMember = "UserId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadVehicles()
        {
            try
            {
                _vehicles = _businessLogic.GetAllVehicles().Take(1000).ToList(); // Limit for performance
                cmbVehicle.DataSource = _vehicles;
                cmbVehicle.DisplayMember = "VehicleId";
                cmbVehicle.ValueMember = "VehicleId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading vehicles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadParts()
        {
            try
            {
                _parts = _businessLogic.GetAllParts().Take(1000).ToList(); // Limit for performance
                cmbPart.DataSource = _parts;
                cmbPart.DisplayMember = "Name";
                cmbPart.ValueMember = "PartId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading parts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadListings()
        {
            try
            {
                _listings = _businessLogic.GetActiveListings();
                dgvListings.DataSource = _listings;
                dgvListings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblCount.Text = $"Active Listings: {_listings.Count:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading listings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var listing = new Listing
                {
                    SellerId = (int)cmbSeller.SelectedValue,
                    ItemType = cmbItemType.SelectedItem?.ToString(),
                    Title = txtTitle.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                    PriceDecimal = decimal.Parse(txtPrice.Text),
                    Currency = txtCurrency.Text.Trim(),
                    Quantity = int.Parse(txtQuantity.Text),
                    Status = cmbStatus.SelectedItem?.ToString() ?? "ACTIVE"
                };

                if (cmbItemType.SelectedItem?.ToString() == "VEHICLE")
                {
                    listing.VehicleId = (int)cmbVehicle.SelectedValue;
                    listing.PartId = null;
                }
                else if (cmbItemType.SelectedItem?.ToString() == "PART")
                {
                    listing.PartId = (int)cmbPart.SelectedValue;
                    listing.VehicleId = null;
                }

                if (_businessLogic.CreateListing(listing))
                {
                    MessageBox.Show("Listing created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadListings();
                }
                else
                {
                    MessageBox.Show("Failed to create listing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating listing: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // Title validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (txtTitle.Text.Length > 160)
            {
                MessageBox.Show("Title must be 160 characters or less.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            // Price validation
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Price is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Price must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            // Quantity validation
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Quantity is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 1)
            {
                MessageBox.Show("Quantity must be a positive number (at least 1).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            // Item type validation
            if (cmbItemType.SelectedItem == null)
            {
                MessageBox.Show("Please select an item type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbItemType.Focus();
                return false;
            }

            // Currency validation
            if (string.IsNullOrWhiteSpace(txtCurrency.Text) || txtCurrency.Text.Length != 3)
            {
                MessageBox.Show("Currency must be a 3-character code (e.g., USD).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrency.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtCurrency.Text = "USD";
            cmbItemType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadListings();
        }

        private void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isVehicle = cmbItemType.SelectedItem?.ToString() == "VEHICLE";
            lblVehicle.Visible = isVehicle;
            cmbVehicle.Visible = isVehicle;
            lblPart.Visible = !isVehicle;
            cmbPart.Visible = !isVehicle;
        }
    }
}


