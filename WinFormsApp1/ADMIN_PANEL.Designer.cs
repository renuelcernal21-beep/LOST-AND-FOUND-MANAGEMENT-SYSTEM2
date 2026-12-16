namespace WinFormsApp1
{
    partial class ADMIN_PANEL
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ADMIN_PANEL));
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label7 = new Label();
            label9 = new Label();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Teal;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(197, 531);
            panel1.TabIndex = 2;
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
            // button2
            // 
            button2.Location = new Point(26, 124);
            button2.Name = "button2";
            button2.Size = new Size(155, 32);
            button2.TabIndex = 4;
            button2.Text = "Lost and Found Form";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(26, 73);
            button1.Name = "button1";
            button1.Size = new Size(155, 32);
            button1.TabIndex = 3;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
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
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(197, 531);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22F);
            label2.Location = new Point(231, 24);
            label2.Name = "label2";
            label2.Size = new Size(184, 41);
            label2.TabIndex = 3;
            label2.Text = "Admin Panel";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(231, 73);
            label3.Name = "label3";
            label3.Size = new Size(233, 15);
            label3.TabIndex = 4;
            label3.Text = "Manage system settings and user accounts";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(466, 165);
            label5.Name = "label5";
            label5.Size = new Size(203, 15);
            label5.TabIndex = 6;
            label5.Text = "Add, edit or remove admin accounts.";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(466, 287);
            label7.Name = "label7";
            label7.Size = new Size(256, 15);
            label7.TabIndex = 8;
            label7.Text = "Configure system information and preferences.";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(466, 419);
            label9.Name = "label9";
            label9.Size = new Size(172, 15);
            label9.TabIndex = 10;
            label9.Text = "Backup or restore the database.";
            // 
            // button6
            // 
            button6.BackColor = Color.Silver;
            button6.Font = new Font("Segoe UI", 11F);
            button6.ForeColor = SystemColors.ControlText;
            button6.Location = new Point(243, 138);
            button6.Name = "button6";
            button6.Size = new Size(158, 68);
            button6.TabIndex = 11;
            button6.Text = "Manage Users";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.Silver;
            button7.Font = new Font("Segoe UI", 11F);
            button7.Location = new Point(243, 260);
            button7.Name = "button7";
            button7.Size = new Size(158, 68);
            button7.TabIndex = 12;
            button7.Text = "System Settings";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.Silver;
            button8.Font = new Font("Segoe UI", 11F);
            button8.Location = new Point(243, 393);
            button8.Name = "button8";
            button8.Size = new Size(158, 65);
            button8.TabIndex = 13;
            button8.Text = "Database Backup";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // ADMIN_PANEL
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(905, 529);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(label9);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "ADMIN_PANEL";
            Text = "ADMIN_PANEL";
            Load += ADMIN_PANEL_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label7;
        private Label label9;
        private Button button6;
        private Button button7;
        private Button button8;
        private PictureBox pictureBox1;
    }
}