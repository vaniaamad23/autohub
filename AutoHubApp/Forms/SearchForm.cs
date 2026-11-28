using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AutoHubApp.Interfaces;
using AutoHubApp.Models;

namespace AutoHubApp.Forms
{
    public partial class SearchForm : Form
    {
        private IBusinessLogic _businessLogic;

        public SearchForm(IBusinessLogic businessLogic)
        {
            InitializeComponent();
            _businessLogic = businessLogic;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearch.Focus();
                return;
            }

            try
            {
                // Uses stored procedure sp_SearchActiveListings (which uses CTE)
                List<Listing> results = _businessLogic.SearchListings(txtSearch.Text.Trim());
                
                dgvResults.DataSource = results;
                dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblResults.Text = $"Found {results.Count} listing(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGetValuation_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtListingId.Text))
            {
                MessageBox.Show("Please enter a Listing ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtListingId.Focus();
                return;
            }

            if (!int.TryParse(txtListingId.Text, out int listingId) || listingId < 1)
            {
                MessageBox.Show("Listing ID must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtListingId.Focus();
                return;
            }

            try
            {
                // Uses stored procedure sp_GetValuationRange (which uses CTE)
                decimal minPrice, maxPrice;
                decimal medianPrice = _businessLogic.GetValuationRange(listingId, out minPrice, out maxPrice);

                string message = $"Valuation for Listing #{listingId}:\n\n" +
                               $"Minimum Price: ${minPrice:N2}\n" +
                               $"Median Price: ${medianPrice:N2}\n" +
                               $"Maximum Price: ${maxPrice:N2}\n" +
                               $"Price Range: ${maxPrice - minPrice:N2}";

                MessageBox.Show(message, "Valuation Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting valuation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


