using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoHubApp.Interfaces;
using AutoHubApp.Models;

namespace AutoHubApp.Forms
{
    public partial class UserForm : Form
    {
        private IBusinessLogic _businessLogic;
        private List<User> _users;

        public UserForm(IBusinessLogic businessLogic)
        {
            InitializeComponent();
            _businessLogic = businessLogic;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                _users = _businessLogic.GetAllUsers();
                dgvUsers.DataSource = _users;
                dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                lblCount.Text = $"Total Users: {_users.Count:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var user = new User
                {
                    Email = txtEmail.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                    Status = cmbStatus.SelectedItem?.ToString() ?? "ACTIVE",
                    PasswordHash = System.Text.Encoding.UTF8.GetBytes("default_password_hash")
                };

                if (_businessLogic.CreateUser(user))
                {
                    MessageBox.Show("User created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show("Failed to create user. Email might already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // Email validation
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Full name validation
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (txtFullName.Text.Length < 2 || txtFullName.Text.Length > 120)
            {
                MessageBox.Show("Full name must be between 2 and 120 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Phone validation (optional but if provided, check format)
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                if (txtPhone.Text.Length > 32)
                {
                    MessageBox.Show("Phone number must be 32 characters or less.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return false;
                }
            }

            return true;
        }

        private void ClearForm()
        {
            txtEmail.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            cmbStatus.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                var user = (User)dgvUsers.SelectedRows[0].DataBoundItem;
                txtEmail.Text = user.Email;
                txtFullName.Text = user.FullName;
                txtPhone.Text = user.Phone ?? "";
                cmbStatus.Text = user.Status;
            }
        }
    }
}


