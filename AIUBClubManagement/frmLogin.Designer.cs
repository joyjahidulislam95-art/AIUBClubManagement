namespace AIUBClubManagement
{
    partial class frmLogin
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
            lblemail = new Label();
            txtemail = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            linkregister = new LinkLabel();
            lblerroremail = new Label();
            lblerrorpassword = new Label();
            lblpassword = new Label();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.BackColor = Color.DarkTurquoise;
            lblheading.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.ForeColor = Color.Black;
            lblheading.Location = new Point(-5, -1);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(874, 88);
            lblheading.TabIndex = 0;
            lblheading.Text = "Member Login";
            lblheading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.BackColor = Color.Transparent;
            lblemail.ForeColor = SystemColors.Desktop;
            lblemail.Location = new Point(272, 166);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(46, 20);
            lblemail.TabIndex = 1;
            lblemail.Text = "Email";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(387, 163);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(232, 27);
            txtemail.TabIndex = 3;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(387, 262);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '*';
            txtpassword.Size = new Size(232, 27);
            txtpassword.TabIndex = 4;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = SystemColors.ActiveCaption;
            btnlogin.ForeColor = SystemColors.ActiveCaptionText;
            btnlogin.Location = new Point(387, 378);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(94, 29);
            btnlogin.TabIndex = 5;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // linkregister
            // 
            linkregister.AutoSize = true;
            linkregister.LinkColor = Color.Blue;
            linkregister.Location = new Point(328, 410);
            linkregister.Name = "linkregister";
            linkregister.Size = new Size(221, 20);
            linkregister.TabIndex = 6;
            linkregister.TabStop = true;
            linkregister.Text = "Don't have an account? Register";
            linkregister.LinkClicked += linkregister_LinkClicked;
            // 
            // lblerroremail
            // 
            lblerroremail.AutoSize = true;
            lblerroremail.ForeColor = Color.Red;
            lblerroremail.Location = new Point(387, 193);
            lblerroremail.Name = "lblerroremail";
            lblerroremail.Size = new Size(0, 20);
            lblerroremail.TabIndex = 7;
            // 
            // lblerrorpassword
            // 
            lblerrorpassword.AutoSize = true;
            lblerrorpassword.ForeColor = Color.Red;
            lblerrorpassword.Location = new Point(387, 292);
            lblerrorpassword.Name = "lblerrorpassword";
            lblerrorpassword.Size = new Size(0, 20);
            lblerrorpassword.TabIndex = 8;
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.BackColor = Color.DarkCyan;
            lblpassword.ForeColor = SystemColors.ControlText;
            lblpassword.Location = new Point(272, 265);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(70, 20);
            lblpassword.TabIndex = 9;
            lblpassword.Text = "Password";
            lblpassword.Click += lblpassword_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(864, 506);
            Controls.Add(lblerrorpassword);
            Controls.Add(lblerroremail);
            Controls.Add(linkregister);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtemail);
            Controls.Add(lblemail);
            Controls.Add(lblheading);
            Controls.Add(lblpassword);
            DoubleBuffered = true;
            ForeColor = SystemColors.Control;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Member Login";
            Load += frmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblheading;
        private Label lblemail;
        private TextBox txtemail;
        private TextBox txtpassword;
        private Button btnlogin;
        private LinkLabel linkregister;
        private Label lblerroremail;
        private Label lblerrorpassword;
        private Label lblpassword;
        private PictureBox pictureBox1;
    }
}