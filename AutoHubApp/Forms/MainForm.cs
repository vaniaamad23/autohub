using System;
using System.Windows.Forms;
using AutoHubApp.Factory;
using AutoHubApp.Interfaces;

namespace AutoHubApp.Forms
{
    public partial class MainForm : Form
    {
        private IBusinessLogic _businessLogic;
        private BLLType _currentBLLType = BLLType.LINQ;

        public MainForm()
        {
            InitializeComponent();
            InitializeBLL();
            UpdateStatusLabel();
        }

        private void InitializeBLL()
        {
            _businessLogic = BusinessLogicFactory.CreateBusinessLogic(_currentBLLType);
        }

        private void UpdateStatusLabel()
        {
            lblBLLStatus.Text = $"Current BLL: {_currentBLLType}";
            lblBLLStatus.ForeColor = _currentBLLType == BLLType.LINQ ? System.Drawing.Color.Blue : System.Drawing.Color.Green;
        }

        private void btnSwitchBLL_Click(object sender, EventArgs e)
        {
            // Switch between LINQ and SP
            _currentBLLType = _currentBLLType == BLLType.LINQ ? BLLType.StoredProcedure : BLLType.LINQ;
            InitializeBLL();
            UpdateStatusLabel();
            MessageBox.Show($"Switched to {_currentBLLType} Business Logic Layer", "BLL Switched", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            var userForm = new UserForm(_businessLogic);
            userForm.ShowDialog();
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            var vehicleForm = new VehicleForm(_businessLogic);
            vehicleForm.ShowDialog();
        }

        private void btnListings_Click(object sender, EventArgs e)
        {
            var listingForm = new ListingForm(_businessLogic);
            listingForm.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var searchForm = new SearchForm(_businessLogic);
            searchForm.ShowDialog();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            try
            {
                int totalUsers = _businessLogic.GetTotalUsers();
                int totalVehicles = _businessLogic.GetTotalVehicles();
                int totalListings = _businessLogic.GetTotalListings();
                int activeListings = _businessLogic.GetActiveListingsCount();

                string message = $"Database Statistics ({_currentBLLType}):\n\n" +
                               $"Total Users: {totalUsers:N0}\n" +
                               $"Total Vehicles: {totalVehicles:N0}\n" +
                               $"Total Listings: {totalListings:N0}\n" +
                               $"Active Listings: {activeListings:N0}";

                MessageBox.Show(message, "Database Statistics", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving statistics: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Load initial statistics
            try
            {
                int totalUsers = _businessLogic.GetTotalUsers();
                int totalVehicles = _businessLogic.GetTotalVehicles();
                int totalListings = _businessLogic.GetTotalListings();
                lblStats.Text = $"Users: {totalUsers:N0} | Vehicles: {totalVehicles:N0} | Listings: {totalListings:N0}";
            }
            catch
            {
                lblStats.Text = "Unable to load statistics";
            }
        }
    }
}


