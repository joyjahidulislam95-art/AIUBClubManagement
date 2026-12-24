using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AIUBClubManagement
{
    public partial class frmMemberDashboard : Form
    {
        public int userid;

        public frmMemberDashboard(int id, string name)
        {
            InitializeComponent();
            userid = id;
            lblname.Text = "Welcome, " + name;
        }

        private void lblheading_Click(object sender, EventArgs e)
        {

        }

        private void lblname_Click(object sender, EventArgs e)
        {

        }

        private void btnclubs_Click(object sender, EventArgs e)
        {
            frmAvailableClubs clubs = new frmAvailableClubs(this);
            clubs.Show();
            this.Hide();
        }

        private void btnapply_Click(object sender, EventArgs e)
        {
            frmApplyMembership apply = new frmApplyMembership(userid, this);
            apply.Show();
            this.Hide();
        }
        private void btnstatus_Click(object sender, EventArgs e)
        {
            frmApplicationStatus status = new frmApplicationStatus(userid, this);
            status.Show();
            this.Hide();
        }
        private void btnevents_Click(object sender, EventArgs e)
        {

        }
        private void btnannouncements_Click(object sender, EventArgs e)
        {

        }
        private void btnwithdraw_Click(object sender, EventArgs e)
        {
            frmWithdrawMembership withdraw = new frmWithdrawMembership(userid, this);
            withdraw.Show();
            this.Hide();
        }
        private void btnprofile_Click(object sender, EventArgs e)
        {
            frmUpdateProfile profile = new frmUpdateProfile(userid, this);
            profile.Show();
            this.Hide();
        }
        private void btnlogout_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Close();
        }
    }
}
