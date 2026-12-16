using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            ConfigureDashboardStyle();
            LoadDashboardRows();
        }

        private void ConfigureDashboardStyle()
        {

        }

        private void SetCardText(Control titleControl, Control valueControl, string title, string value)
        {
            if (titleControl != null)
            {
                titleControl.Text = title;
                titleControl.ForeColor = Color.White;
                titleControl.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            }

            if (valueControl != null)
            {
                valueControl.Text = value;
                valueControl.ForeColor = Color.White;
                valueControl.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            }
        }

        private void LoadDashboardRows()
        {
            lblTotal.Text = $"Total Items: {CampusStore.Items.Count}";
            lblLost.Text = $"Missing Items: {CampusStore.Items.Count(x => x.Type == "Lost")}";
            lblFound.Text = $"Found Items: {CampusStore.Items.Count(x => x.Type == "Found")}";

            if (dataGridView1.Columns.Count == 0) return;
            dataGridView1.Rows.Clear();

            int no = 1;
            foreach (var item in CampusStore.Items)
            {
                dataGridView1.Rows.Add(no++, item.ItemName, item.Type,
                    item.Location, item.DateReported, item.Status);
            }
        }

        private void UpdateLiveDate()
        {
            label1.Text = DateTime.Now.ToString("MMMM d, yyyy");
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            ConfigureDashboardStyle();
            LoadDashboardRows();
        }

        private void Dashboard_Load_1(object sender, EventArgs e)
        {
            ConfigureDashboardStyle();
            LoadDashboardRows();
        }

        private void UpdateSummaryCounts()
        {
            int total = 0;
            int lost = 0;
            int found = 0;
            int claimed = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                total++;
                string type = row.Cells[2].Value?.ToString() ?? "";
                string status = row.Cells[5].Value?.ToString() ?? "";

                if (type.Equals("Lost", StringComparison.OrdinalIgnoreCase)) lost++;
                if (type.Equals("Found", StringComparison.OrdinalIgnoreCase)) found++;
                if (status.Equals("Claimed", StringComparison.OrdinalIgnoreCase)) claimed++;
            }


        }

        private void RemoveSelectedReportRow()
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Pumili muna ng item row na aalisin.");
                return;
            }

            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);

            int number = 1;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells[0].Value = number.ToString();
                    number++;
                }
            }

            UpdateSummaryCounts();
        }




        private void button2_Click_Click(object sender, EventArgs e)
        {
            LostAndFoundForm laf = new LostAndFoundForm();
            laf.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Item_table itemTableForm = new Item_table();
            itemTableForm.Show();
            this.Hide();
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                LoadDashboardRows();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ADMIN_PANEL admin = new ADMIN_PANEL();
            admin.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
       
    }
 
}