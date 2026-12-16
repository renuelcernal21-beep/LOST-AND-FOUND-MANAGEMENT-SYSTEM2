using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static WinFormsApp1.CampusStore;

namespace WinFormsApp1
{
    public partial class Item_table : Form
    {
        public Item_table()


        {
            InitializeComponent();

            LoadSampleItems();

        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                LoadSampleItems();
            }
        }


        private void button2_Click_Click(object sender, EventArgs e)
        {
            LostAndFoundForm lostFoundForm = new LostAndFoundForm();
            lostFoundForm.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }
        private void LoadSampleItems()
        {
            dataGridView1.Rows.Clear();
            foreach (var item in CampusStore.Items)
            {
                int i = dataGridView1.Rows.Add(item.ItemName, item.Category, item.Type,
                    item.Location, item.DateReported, item.Status);
                dataGridView1.Rows[i].Tag = item;
               
            }
        }

        private void FilterItems()
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                bool match = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(keyword))
                    {
                        match = true;
                        break;
                    }
                }

                row.Visible = string.IsNullOrEmpty(keyword) || match;
            }
        }

        private void DeleteSelectedItem()
        {
            if (dataGridView1.CurrentRow?.Tag is not CampusItem item)
            {
                MessageBox.Show("Pumili muna ng row na ide-delete.");
                return;
            }

            if (!AppSettings.ConfirmDelete || MessageBox.Show("I-delete ang napiling item?",
    "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CampusStore.Items.Remove(item);
                LoadSampleItems();
                FilterItems();
            }
        }


        private void ToggleSelectedStatus()
        {
            if (dataGridView1.CurrentRow?.Tag is not CampusItem item)
            {
                MessageBox.Show("Pumili muna ng row.");
                return;
            }

            item.Status = item.Status == "Claimed" ? "Unclaimed" : "Claimed";
            LoadSampleItems();
            FilterItems();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show();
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

        private void Item_table_Load(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            FilterItems();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteSelectedItem();
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            ToggleSelectedStatus();
        }
    }
}
