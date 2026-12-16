using System;
using System.Windows.Forms;
using static WinFormsApp1.CampusStore;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text.Trim();
            string pass = textBox2.Text;

            if (UserStore.Users.TryGetValue(user, out var saved) && saved == pass)
            {
                MessageBox.Show("Login Successful! Welcome, Admin!");
                Dashboard dashboardForm = new Dashboard();
                dashboardForm.Show();
                this.Hide();
                MessageBox.Show($"Login Successful! Welcome to {AppSettings.SystemName}!");
            }
            else
            {
                MessageBox.Show("Invalid username or password. default:admin/1234");
            }
        }


        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}