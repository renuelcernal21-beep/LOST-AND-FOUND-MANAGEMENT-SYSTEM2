using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static WinFormsApp1.CampusStore;

namespace WinFormsApp1
{
    public partial class ADMIN_PANEL : Form
    {
        public ADMIN_PANEL()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ADMIN_PANEL_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            using var f = new Form
            {
                Text = "Manage Users",
                ClientSize = new Size(300, 300),
                StartPosition = FormStartPosition.CenterParent
            };
            var list = new ListBox { Left = 20, Top = 20, Width = 260, Height = 130 };
            var user = new TextBox { Left = 20, Top = 160, Width = 260, PlaceholderText = "Username" };
            var pass = new TextBox
            {
                Left = 20,
                Top = 195,
                Width = 260,
                PlaceholderText = "Password",
                UseSystemPasswordChar = true
            };
            var save = new Button { Left = 20, Top = 240, Width = 125, Height = 35, Text = "Add / Update" };
            var remove = new Button { Left = 155, Top = 240, Width = 125, Height = 35, Text = "Remove" };

            void Reload()
            {
                list.Items.Clear();
                foreach (var name in UserStore.Users.Keys) list.Items.Add(name);
            }

            list.SelectedIndexChanged += (s, a) => user.Text = list.SelectedItem?.ToString() ?? user.Text;

            save.Click += (s, a) =>
            {
                if (user.Text.Trim() == "" || pass.Text == "")
                {
                    MessageBox.Show("Ilagay ang username at password.");
                    return;
                }
                UserStore.Users[user.Text.Trim()] = pass.Text;
                pass.Clear();
                Reload();
                MessageBox.Show("Na-save ang account.");
            };

            remove.Click += (s, a) =>
            {
                if (UserStore.Users.Count == 1)
                {
                    MessageBox.Show("Hindi puwedeng burahin ang huling account.");
                    return;
                }
                if (UserStore.Users.Remove(user.Text.Trim())) Reload();
            };

            f.Controls.AddRange(new Control[] { list, user, pass, save, remove });
            Reload();
            f.ShowDialog(this);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            {
                using var f = new Form
                {
                    Text = "System Settings",
                    ClientSize = new Size(300, 160),
                    StartPosition = FormStartPosition.CenterParent
                };
                var label = new Label { Left = 20, Top = 15, Width = 260, Text = "System Name" };
                var name = new TextBox { Left = 20, Top = 40, Width = 260, Text = AppSettings.SystemName };
                var confirm = new CheckBox
                {
                    Left = 20,
                    Top = 75,
                    Width = 260,
                    Text = "Magtanong bago mag-delete",
                    Checked = AppSettings.ConfirmDelete
                };
                var save = new Button
                {
                    Left = 155,
                    Top = 110,
                    Width = 125,
                    Height = 35,
                    Text = "Save",
                    DialogResult = DialogResult.OK
                };
                f.Controls.AddRange(new Control[] { label, name, confirm, save });

                if (f.ShowDialog(this) != DialogResult.OK) return;

                if (name.Text.Trim() != "") AppSettings.SystemName = name.Text.Trim();
                AppSettings.ConfirmDelete = confirm.Checked;
                MessageBox.Show("Na-save ang settings.");
            }
        }
    }
}
