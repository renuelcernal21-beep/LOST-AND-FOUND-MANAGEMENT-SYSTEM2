namespace WinFormsApp1
{
    partial class LostAndFoundForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LostAndFoundForm));
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtItemName = new TextBox();
            label5 = new Label();
            cmbCategory = new ComboBox();
            label6 = new Label();
            txtLocation = new TextBox();
            label7 = new Label();
            cmbType = new ComboBox();
            label8 = new Label();
            dtpDateReported = new DateTimePicker();
            label9 = new Label();
            txtDescription = new TextBox();
            label10 = new Label();
            cmbStatus = new ComboBox();
            btnSubmit = new Button();
            btnReset = new Button();
            pictureBox1 = new PictureBox();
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
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(197, 531);
            panel1.TabIndex = 1;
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
            // button2
            // 
            button2.Location = new Point(26, 124);
            button2.Name = "button2";
            button2.Size = new Size(155, 32);
            button2.TabIndex = 4;
            button2.Text = "Lost and Found Form";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(26, 73);
            button1.Name = "button1";
            button1.Size = new Size(155, 32);
            button1.TabIndex = 3;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnDashboard_Click;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22F);
            label2.Location = new Point(228, 11);
            label2.Name = "label2";
            label2.Size = new Size(301, 41);
            label2.TabIndex = 2;
            label2.Text = "Lost and Found Form";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(250, 56);
            label3.Name = "label3";
            label3.Size = new Size(156, 15);
            label3.TabIndex = 3;
            label3.Text = "Fill in the details of the item.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(250, 113);
            label4.Name = "label4";
            label4.Size = new Size(66, 15);
            label4.TabIndex = 4;
            label4.Text = "Item Name";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(250, 147);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(194, 23);
            txtItemName.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(250, 207);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 6;
            label5.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(250, 236);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(194, 23);
            cmbCategory.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(252, 307);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 8;
            label6.Text = "Location";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(250, 337);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(194, 23);
            txtLocation.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(561, 113);
            label7.Name = "label7";
            label7.Size = new Size(32, 15);
            label7.TabIndex = 10;
            label7.Text = "Type";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(561, 147);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(192, 23);
            cmbType.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(252, 400);
            label8.Name = "label8";
            label8.Size = new Size(82, 15);
            label8.TabIndex = 12;
            label8.Text = "Date Reported";
            // 
            // dtpDateReported
            // 
            dtpDateReported.Location = new Point(252, 431);
            dtpDateReported.Name = "dtpDateReported";
            dtpDateReported.Size = new Size(192, 23);
            dtpDateReported.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(561, 207);
            label9.Name = "label9";
            label9.Size = new Size(67, 15);
            label9.TabIndex = 14;
            label9.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(561, 225);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(192, 71);
            txtDescription.TabIndex = 15;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(561, 307);
            label10.Name = "label10";
            label10.Size = new Size(39, 15);
            label10.TabIndex = 16;
            label10.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(561, 337);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(192, 23);
            cmbStatus.TabIndex = 17;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(529, 428);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(138, 56);
            btnSubmit.TabIndex = 18;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click_1;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(692, 428);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(138, 56);
            btnReset.TabIndex = 19;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(197, 531);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // LostAndFoundForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(856, 530);
            Controls.Add(btnReset);
            Controls.Add(btnSubmit);
            Controls.Add(cmbStatus);
            Controls.Add(label10);
            Controls.Add(txtDescription);
            Controls.Add(label9);
            Controls.Add(dtpDateReported);
            Controls.Add(label8);
            Controls.Add(cmbType);
            Controls.Add(label7);
            Controls.Add(txtLocation);
            Controls.Add(label6);
            Controls.Add(cmbCategory);
            Controls.Add(label5);
            Controls.Add(txtItemName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "LostAndFoundForm";
            Text = "LostAndFoundForm";
            Load += LostAndFoundForm_Load;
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
        private Label label4;
        private TextBox txtItemName;
        private Label label5;
        private ComboBox cmbCategory;
        private Label label6;
        private TextBox txtLocation;
        private Label label7;
        private ComboBox cmbType;
        private Label label8;
        private DateTimePicker dtpDateReported;
        private Label label9;
        private TextBox txtDescription;
        private Label label10;
        private ComboBox cmbStatus;
        private Button btnSubmit;
        private Button btnReset;
        private PictureBox pictureBox1;
    }
}