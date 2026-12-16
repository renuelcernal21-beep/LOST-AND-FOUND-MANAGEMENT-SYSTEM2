namespace WinFormsApp1
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2_Click = new Button();
            button1 = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label13 = new Label();
            dataGridView1 = new DataGridView();
            Column = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            dateTimePicker1 = new DateTimePicker();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            lblTotal = new Label();
            lblLost = new Label();
            lblFound = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Teal;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2_Click);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(197, 531);
            panel1.TabIndex = 0;
            // 
            // button5
            // 
            button5.Location = new Point(26, 410);
            button5.Name = "button5";
            button5.Size = new Size(155, 32);
            button5.TabIndex = 7;
            button5.Text = "Logout";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(26, 227);
            button4.Name = "button4";
            button4.Size = new Size(155, 32);
            button4.TabIndex = 6;
            button4.Text = "Admin Panel";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(26, 174);
            button3.Name = "button3";
            button3.Size = new Size(155, 32);
            button3.TabIndex = 5;
            button3.Text = "Item Table";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2_Click
            // 
            button2_Click.Location = new Point(26, 124);
            button2_Click.Name = "button2_Click";
            button2_Click.Size = new Size(155, 32);
            button2_Click.TabIndex = 4;
            button2_Click.Text = "Lost and Found Form";
            button2_Click.UseVisualStyleBackColor = true;
            button2_Click.Click += button2_Click_Click;
            // 
            // button1
            // 
            button1.Location = new Point(26, 73);
            button1.Name = "button1";
            button1.Size = new Size(155, 32);
            button1.TabIndex = 3;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Arial Rounded MT Bold", 15F);
            label1.Location = new Point(26, 24);
            label1.Name = "label1";
            label1.Size = new Size(155, 23);
            label1.TabIndex = 1;
            label1.Text = "CAMPUS FIND ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(197, 531);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22F);
            label2.Location = new Point(218, 10);
            label2.Name = "label2";
            label2.Size = new Size(253, 41);
            label2.TabIndex = 1;
            label2.Text = "Welcome, Admin!";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(228, 51);
            label3.Name = "label3";
            label3.Size = new Size(190, 15);
            label3.TabIndex = 2;
            label3.Text = "Here's the summary of the system.";
            label3.Click += label3_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F);
            label13.Location = new Point(204, 290);
            label13.Name = "label13";
            label13.Size = new Size(104, 19);
            label13.TabIndex = 11;
            label13.Text = "Recent Reports:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column, Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.Location = new Point(204, 325);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(639, 170);
            dataGridView1.TabIndex = 12;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // Column
            // 
            Column.HeaderText = "#";
            Column.Name = "Column";
            Column.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.HeaderText = "Item Name";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Type";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Location";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Date Reported";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Status";
            Column5.Name = "Column5";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(623, 12);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(207, 23);
            dateTimePicker1.TabIndex = 13;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(689, 98);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(141, 117);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(243, 98);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(141, 117);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(463, 98);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(141, 117);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F);
            lblTotal.Location = new Point(243, 235);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(100, 21);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "Total Items: 0";
            // 
            // lblLost
            // 
            lblLost.AutoSize = true;
            lblLost.BackColor = Color.Red;
            lblLost.Font = new Font("Segoe UI", 12F);
            lblLost.Location = new Point(463, 235);
            lblLost.Name = "lblLost";
            lblLost.Size = new Size(122, 21);
            lblLost.TabIndex = 20;
            lblLost.Text = "Missing Items: 0";
            // 
            // lblFound
            // 
            lblFound.AutoSize = true;
            lblFound.BackColor = Color.Green;
            lblFound.Font = new Font("Segoe UI", 12F);
            lblFound.Location = new Point(689, 235);
            lblFound.Name = "lblFound";
            lblFound.Size = new Size(112, 21);
            lblFound.TabIndex = 21;
            lblFound.Text = "Found Items: 0";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(855, 529);
            Controls.Add(lblFound);
            Controls.Add(lblLost);
            Controls.Add(lblTotal);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox4);
            Controls.Add(dateTimePicker1);
            Controls.Add(dataGridView1);
            Controls.Add(label13);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2_Click;
        private Button button1;
        private Label label3;
        private Label label13;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DateTimePicker dateTimePicker1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label lblTotal;
        private Label lblLost;
        private Label lblFound;
    }
}