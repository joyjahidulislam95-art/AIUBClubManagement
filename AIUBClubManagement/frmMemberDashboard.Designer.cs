using System.Drawing;
using System.Windows.Forms;

namespace AIUBClubManagement
{
    partial class frmMemberDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblheading = new Label();
            lblname = new Label();
            btnclubs = new Button();
            btnapply = new Button();
            btnstatus = new Button();
            btnprofile = new Button();
            btnlogout = new Button();
            btnwithdraw = new Button();
            SuspendLayout();
            // 
            // lblheading
            // 
            lblheading.BackColor = Color.DarkTurquoise;
            lblheading.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblheading.Location = new Point(-4, -1);
            lblheading.Name = "lblheading";
            lblheading.Size = new Size(873, 103);
            lblheading.TabIndex = 0;
            lblheading.Text = "Welcome to AIUB Club Management";
            lblheading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblname.Location = new Point(320, 135);
            lblname.Name = "lblname";
            lblname.Size = new Size(215, 31);
            lblname.TabIndex = 1;
            lblname.Text = "Welcome, Member";
            // 
            // btnclubs
            // 
            btnclubs.BackColor = Color.FromArgb(192, 255, 255);
            btnclubs.Location = new Point(117, 197);
            btnclubs.Name = "btnclubs";
            btnclubs.Size = new Size(304, 67);
            btnclubs.TabIndex = 2;
            btnclubs.Text = "View Available Clubs";
            btnclubs.UseVisualStyleBackColor = false;
            btnclubs.Click += btnclubs_Click;
            // 
            // btnapply
            // 
            btnapply.BackColor = Color.FromArgb(192, 255, 255);
            btnapply.Location = new Point(117, 270);
            btnapply.Name = "btnapply";
            btnapply.Size = new Size(304, 67);
            btnapply.TabIndex = 3;
            btnapply.Text = "Apply for Club Membership";
            btnapply.UseVisualStyleBackColor = false;
            btnapply.Click += btnapply_Click;
            // 
            // btnstatus
            // 
            btnstatus.BackColor = Color.FromArgb(192, 255, 255);
            btnstatus.Location = new Point(117, 343);
            btnstatus.Name = "btnstatus";
            btnstatus.Size = new Size(304, 67);
            btnstatus.TabIndex = 4;
            btnstatus.Text = "Application Status";
            btnstatus.UseVisualStyleBackColor = false;
            btnstatus.Click += btnstatus_Click;
            // 
            // btnprofile
            // 
            btnprofile.BackColor = Color.FromArgb(192, 255, 255);
            btnprofile.Location = new Point(427, 270);
            btnprofile.Name = "btnprofile";
            btnprofile.Size = new Size(305, 67);
            btnprofile.TabIndex = 7;
            btnprofile.Text = "Update Profile";
            btnprofile.UseVisualStyleBackColor = false;
            btnprofile.Click += btnprofile_Click;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.FromArgb(192, 255, 255);
            btnlogout.Location = new Point(427, 343);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(304, 67);
            btnlogout.TabIndex = 8;
            btnlogout.Text = "Logout";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // btnwithdraw
            // 
            btnwithdraw.BackColor = Color.FromArgb(192, 255, 255);
            btnwithdraw.Location = new Point(427, 197);
            btnwithdraw.Name = "btnwithdraw";
            btnwithdraw.Size = new Size(304, 67);
            btnwithdraw.TabIndex = 9;
            btnwithdraw.Text = "Withdraw Membership Application";
            btnwithdraw.UseVisualStyleBackColor = false;
            btnwithdraw.Click += btnwithdraw_Click;
            // 
            // frmMemberDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(864, 506);
            Controls.Add(btnwithdraw);
            Controls.Add(lblheading);
            Controls.Add(lblname);
            Controls.Add(btnclubs);
            Controls.Add(btnapply);
            Controls.Add(btnstatus);
            Controls.Add(btnprofile);
            Controls.Add(btnlogout);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmMemberDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Member Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblheading;
        private Label lblname;
        private Button btnclubs;
        private Button btnapply;
        private Button btnstatus;
        private Button btnprofile;
        private Button btnlogout;
        private Button btnwithdraw;
    }
}