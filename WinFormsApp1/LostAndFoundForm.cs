using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class LostAndFoundForm : Form
    {
        public LostAndFoundForm()
        {
            InitializeComponent();
            LoadComboBoxOptions();
        }

        private void LostAndFoundForm_Load(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void LoadComboBoxOptions()
        {
            if (cmbType.Items.Count == 0)
            {
                cmbType.Items.AddRange(new object[] { "Lost", "Found" });
            }

            if (cmbCategory.Items.Count == 0)
            {
                cmbCategory.Items.AddRange(new object[]
                {
                    "Personal Belongings",
                    "Electronics",
                    "Bags",
                    "IDs / Documents",
                    "Keys",
                    "Others"
                });
            }

            if (cmbStatus.Items.Count == 0)
            {
                cmbStatus.Items.AddRange(new object[] { "Unclaimed", "Claimed" });
            }
        }

        private void ResetFormFields()
        {
            LoadComboBoxOptions();

            txtItemName.Clear();
            txtLocation.Clear();
            txtDescription.Clear();

            cmbCategory.SelectedIndex = -1;
            cmbType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            dtpDateReported.Value = DateTime.Today;
        }


        private void SubmitItemReport()
        {

            string itemName = txtItemName.Text.Trim();
            string location = txtLocation.Text.Trim();
            string description = txtDescription.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString() ?? "";
            string type = cmbType.SelectedItem?.ToString() ?? "";
            string status = cmbStatus.SelectedItem?.ToString() ?? "";
            string dateReported = dtpDateReported.Value.ToString("yyyy-MM-dd");

            if (string.IsNullOrWhiteSpace(itemName) ||
       string.IsNullOrWhiteSpace(location) ||
       string.IsNullOrWhiteSpace(type) ||
       string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Kumpletuhin muna ang Item Name, Location, Type, at Status.",
                    "Missing Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }   

            CampusStore.AddItem(new CampusItem
            {
                ItemName = itemName,
                Type = type,
                Category = category,
                Location = location,
                DateReported = dateReported,
                Status = status,
                Description = description
            });

            MessageBox.Show(
                $"Na-record ang item:\nItem: {itemName}\nType: {type}\nCategory: {category}\nLocation: {location}\nDate: {dateReported}\nStatus: {status}\nNotes: {description}",
                "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ResetFormFields();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SubmitItemReport();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            SubmitItemReport();
          
        }


        private void btnReset_Click_1(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Item_table itemTableForm = new Item_table();
            itemTableForm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ADMIN_PANEL admin = new ADMIN_PANEL();
            admin.Show();
            this.Hide();
        }
    }
}