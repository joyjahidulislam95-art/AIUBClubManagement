namespace AIUBClubManagement
{
    partial class frmRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblheading = new Label();
            lblsubheading = new Label();
            lblname = new Label();
            lblemail = new Label();
            lblpassword = new Label();
            lblstudentid = new Label();
            lblphone = new Label();
            txtname = new TextBox();
            txtemail = new TextBox();
            txtpassword = new TextBox();
            txtstudentid = new TextBox();
            txtphone = new TextBox();
            btnregister = new Button();
            linklogin = new LinkLabel();
            lblerrorname = new Label();
            lblerroremail = new Label();
            lblerrorpassword = new Label();
            lblerrorstudentid = new Label();
            lblerrorphone = new Label();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.BackColor = Color.MediumTurquoise;
            lblheading.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.ForeColor = SystemColors.ActiveCaptionText;
            lblheading.Location = new Point(-1, 1);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(886, 67);
            lblheading.TabIndex = 0;
            lblheading.Text = "AIUB CLUB MANAGEMENT SYSTEM";
            lblheading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblsubheading
            // 
            lblsubheading.AutoSize = true;
            lblsubheading.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsubheading.ForeColor = SystemColors.Control;
            lblsubheading.Location = new Point(323, 78);
            lblsubheading.Name = "lblsubheading";
            lblsubheading.Size = new Size(241, 31);
            lblsubheading.TabIndex = 1;
            lblsubheading.Text = "Member Registration";
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Location = new Point(179, 134);
            lblname.Name = "lblname";
            lblname.Size = new Size(49, 20);
            lblname.TabIndex = 2;
            lblname.Text = "Name";
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.Location = new Point(179, 194);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(46, 20);
            lblemail.TabIndex = 3;
            lblemail.Text = "Email";
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Location = new Point(179, 260);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(70, 20);
            lblpassword.TabIndex = 4;
            lblpassword.Text = "Password";
            // 
            // lblstudentid
            // 
            lblstudentid.AutoSize = true;
            lblstudentid.Location = new Point(179, 325);
            lblstudentid.Name = "lblstudentid";
            lblstudentid.Size = new Size(79, 20);
            lblstudentid.TabIndex = 5;
            lblstudentid.Text = "Student ID";
            // 
            // lblphone
            // 
            lblphone.AutoSize = true;
            lblphone.Location = new Point(179, 389);
            lblphone.Name = "lblphone";
            lblphone.Size = new Size(108, 20);
            lblphone.TabIndex = 6;
            lblphone.Text = "Phone Number";
            // 
            // txtname
            // 
            txtname.Location = new Point(312, 131);
            txtname.Name = "txtname";
            txtname.Size = new Size(295, 27);
            txtname.TabIndex = 7;
            // 
            // txtemail
            // 
            txtemail.Location = new Point(312, 191);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(295, 27);
            txtemail.TabIndex = 8;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(312, 257);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '*';
            txtpassword.Size = new Size(295, 27);
            txtpassword.TabIndex = 9;
            // 
            // txtstudentid
            // 
            txtstudentid.Location = new Point(312, 322);
            txtstudentid.Name = "txtstudentid";
            txtstudentid.Size = new Size(295, 27);
            txtstudentid.TabIndex = 10;
            // 
            // txtphone
            // 
            txtphone.Location = new Point(312, 386);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(295, 27);
            txtphone.TabIndex = 11;
            // 
            // btnregister
            // 
            btnregister.BackColor = SystemColors.ActiveCaption;
            btnregister.ForeColor = SystemColors.ActiveCaptionText;
            btnregister.Location = new Point(360, 461);
            btnregister.Name = "btnregister";
            btnregister.Size = new Size(119, 32);
            btnregister.TabIndex = 12;
            btnregister.Text = "Register";
            btnregister.UseVisualStyleBackColor = false;
            btnregister.Click += btnregister_Click;
            // 
            // linklogin
            // 
            linklogin.AutoSize = true;
            linklogin.Location = new Point(312, 507);
            linklogin.Name = "linklogin";
            linklogin.Size = new Size(219, 20);
            linklogin.TabIndex = 13;
            linklogin.TabStop = true;
            linklogin.Text = "Already have an account? Login";
            linklogin.LinkClicked += linklogin_LinkClicked;
            // 
            // lblerrorname
            // 
            lblerrorname.AutoSize = true;
            lblerrorname.ForeColor = Color.Red;
            lblerrorname.Location = new Point(312, 161);
            lblerrorname.Name = "lblerrorname";
            lblerrorname.Size = new Size(0, 20);
            lblerrorname.TabIndex = 14;
            // 
            // lblerroremail
            // 
            lblerroremail.AutoSize = true;
            lblerroremail.ForeColor = Color.Red;
            lblerroremail.Location = new Point(312, 221);
            lblerroremail.Name = "lblerroremail";
            lblerroremail.Size = new Size(0, 20);
            lblerroremail.TabIndex = 15;
            // 
            // lblerrorpassword
            // 
            lblerrorpassword.AutoSize = true;
            lblerrorpassword.ForeColor = Color.Red;
            lblerrorpassword.Location = new Point(312, 287);
            lblerrorpassword.Name = "lblerrorpassword";
            lblerrorpassword.Size = new Size(0, 20);
            lblerrorpassword.TabIndex = 16;
            // 
            // lblerrorstudentid
            // 
            lblerrorstudentid.AutoSize = true;
            lblerrorstudentid.ForeColor = Color.Red;
            lblerrorstudentid.Location = new Point(312, 352);
            lblerrorstudentid.Name = "lblerrorstudentid";
            lblerrorstudentid.Size = new Size(0, 20);
            lblerrorstudentid.TabIndex = 17;
            // 
            // lblerrorphone
            // 
            lblerrorphone.AutoSize = true;
            lblerrorphone.ForeColor = Color.Red;
            lblerrorphone.Location = new Point(312, 416);
            lblerrorphone.Name = "lblerrorphone";
            lblerrorphone.Size = new Size(0, 20);
            lblerrorphone.TabIndex = 18;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(882, 553);
            Controls.Add(lblerrorphone);
            Controls.Add(lblerrorstudentid);
            Controls.Add(lblerrorpassword);
            Controls.Add(lblerroremail);
            Controls.Add(lblerrorname);
            Controls.Add(linklogin);
            Controls.Add(btnregister);
            Controls.Add(txtphone);
            Controls.Add(txtstudentid);
            Controls.Add(txtpassword);
            Controls.Add(txtemail);
            Controls.Add(txtname);
            Controls.Add(lblphone);
            Controls.Add(lblstudentid);
            Controls.Add(lblpassword);
            Controls.Add(lblemail);
            Controls.Add(lblname);
            Controls.Add(lblsubheading);
            Controls.Add(lblheading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Member Registration";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblheading;
        private Label lblsubheading;
        private Label lblname;
        private Label lblemail;
        private Label lblpassword;
        private Label lblstudentid;
        private Label lblphone;
        private TextBox txtname;
        private TextBox txtemail;
        private TextBox txtpassword;
        private TextBox txtstudentid;
        private TextBox txtphone;
        private Button btnregister;
        private LinkLabel linklogin;
        private Label lblerrorname;
        private Label lblerroremail;
        private Label lblerrorpassword;
        private Label lblerrorstudentid;
        private Label lblerrorphone;
    }
}
