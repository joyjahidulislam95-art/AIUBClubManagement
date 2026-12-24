namespace AIUBClubManagement
{
    partial class frmUpdateProfile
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
            lblheading = new Label();
            lblname = new Label();
            lblemail = new Label();
            lblstudentid = new Label();
            lblphone = new Label();
            lblpassword = new Label();
            txtname = new TextBox();
            txtemail = new TextBox();
            txtstudentid = new TextBox();
            txtphone = new TextBox();
            txtpassword = new TextBox();
            btnupdate = new Button();
            btnback = new Button();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.BackColor = Color.DarkTurquoise;
            lblheading.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.Location = new Point(-3, -1);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(875, 106);
            lblheading.TabIndex = 0;
            lblheading.Text = "Update My Profile";
            lblheading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Location = new Point(230, 150);
            lblname.Name = "lblname";
            lblname.Size = new Size(49, 20);
            lblname.TabIndex = 1;
            lblname.Text = "Name";
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.Location = new Point(230, 205);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(46, 20);
            lblemail.TabIndex = 2;
            lblemail.Text = "Email";
            // 
            // lblstudentid
            // 
            lblstudentid.AutoSize = true;
            lblstudentid.Location = new Point(230, 253);
            lblstudentid.Name = "lblstudentid";
            lblstudentid.Size = new Size(79, 20);
            lblstudentid.TabIndex = 3;
            lblstudentid.Text = "Student ID";
            // 
            // lblphone
            // 
            lblphone.AutoSize = true;
            lblphone.Location = new Point(230, 306);
            lblphone.Name = "lblphone";
            lblphone.Size = new Size(108, 20);
            lblphone.TabIndex = 4;
            lblphone.Text = "Phone Number";
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Location = new Point(230, 358);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(70, 20);
            lblpassword.TabIndex = 5;
            lblpassword.Text = "Password";
            // 
            // txtname
            // 
            txtname.Location = new Point(375, 147);
            txtname.Name = "txtname";
            txtname.Size = new Size(224, 27);
            txtname.TabIndex = 6;
            // 
            // txtemail
            // 
            txtemail.Location = new Point(375, 198);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(224, 27);
            txtemail.TabIndex = 7;
            // 
            // txtstudentid
            // 
            txtstudentid.Location = new Point(375, 250);
            txtstudentid.Name = "txtstudentid";
            txtstudentid.Size = new Size(224, 27);
            txtstudentid.TabIndex = 8;
            // 
            // txtphone
            // 
            txtphone.Location = new Point(375, 303);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(224, 27);
            txtphone.TabIndex = 9;
            txtphone.TextChanged += textBox4_TextChanged;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(375, 355);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '*';
            txtpassword.Size = new Size(224, 27);
            txtpassword.TabIndex = 10;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveCaption;
            btnupdate.Location = new Point(365, 431);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(125, 29);
            btnupdate.TabIndex = 11;
            btnupdate.Text = "Update Profile";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // btnback
            // 
            btnback.BackColor = SystemColors.ActiveCaption;
            btnback.Location = new Point(27, 456);
            btnback.Name = "btnback";
            btnback.Size = new Size(78, 29);
            btnback.TabIndex = 12;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = false;
            btnback.Click += btnback_Click;
            // 
            // frmUpdateProfile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(864, 506);
            Controls.Add(btnback);
            Controls.Add(btnupdate);
            Controls.Add(txtpassword);
            Controls.Add(txtphone);
            Controls.Add(txtstudentid);
            Controls.Add(txtemail);
            Controls.Add(txtname);
            Controls.Add(lblpassword);
            Controls.Add(lblphone);
            Controls.Add(lblstudentid);
            Controls.Add(lblemail);
            Controls.Add(lblname);
            Controls.Add(lblheading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmUpdateProfile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Update Profile";
            Load += frmUpdateProfile_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblheading;
        private Label lblname;
        private Label lblemail;
        private Label lblstudentid;
        private Label lblphone;
        private Label lblpassword;
        private TextBox txtname;
        private TextBox txtemail;
        private TextBox txtstudentid;
        private TextBox txtphone;
        private TextBox txtpassword;
        private Button btnupdate;
        private Button btnback;
    }
}