namespace WinFormsApp1
{
    partial class Item_table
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Item_table));
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2_Click = new Button();
            button1 = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            lblShowing = new Label();
            btnDelete = new Button();
            btnStatus = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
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
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(201, 558);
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
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(201, 561);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F);
            lblTitle.Location = new Point(224, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(155, 41);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Item Table";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(224, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(231, 15);
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Text = "View and manage all lost and found items.";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(491, 124);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(171, 23);
            txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(693, 124);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(63, 23);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dataGridView1.Location = new Point(208, 174);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(587, 200);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Item Name";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Category";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Type";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Location";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Date Reported";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Status";
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "Action";
            Column7.Name = "Column7";
            // 
            // lblShowing
            // 
            lblShowing.AutoSize = true;
            lblShowing.Location = new Point(224, 452);
            lblShowing.Name = "lblShowing";
            lblShowing.Size = new Size(146, 15);
            lblShowing.TabIndex = 7;
            lblShowing.Text = "Showing 1 to 5 of 25 items";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(451, 439);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 46);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnStatus
            // 
            btnStatus.Location = new Point(619, 439);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(122, 46);
            btnStatus.TabIndex = 9;
            btnStatus.Text = "Change Status";
            btnStatus.UseVisualStyleBackColor = true;
            btnStatus.Click += btnStatus_Click;
            // 
            // Item_table
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(827, 559);
            Controls.Add(btnStatus);
            Controls.Add(btnDelete);
            Controls.Add(lblShowing);
            Controls.Add(dataGridView1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(panel1);
            Name = "Item_table";
            Text = "Item_table";
            Load += Item_table_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2_Click;
        private Button button1;
        private Label label1;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private Label lblShowing;
        private PictureBox pictureBox1;
        private Button btnDelete;
        private Button btnStatus;
    }
}