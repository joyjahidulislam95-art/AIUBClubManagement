using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace AIUBClubManagement
{
    public partial class frmApplyMembership : Form
    {
        public int userid;

        Form dashboard;

        public frmApplyMembership(int id, Form parent)
        {
            InitializeComponent();
            userid = id;
            dashboard = parent;
            LoadClubs();
        }
        private void LoadClubs()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT ClubID, ClubName FROM Clubs WHERE Status = 'Active'", con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmbclub.DataSource = dt;
                    cmbclub.DisplayMember = "ClubName";
                    cmbclub.ValueMember = "ClubID";
                    cmbclub.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnapply_Click(object sender, EventArgs e)
        {
            if (cmbclub.SelectedIndex == -1)
            {
                lblerror.Text = "Please select a club";
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Memberships (ApplicationDate, MembershipStatus, UserID, ClubID) VALUES (@Date, @Status, @UserID, @ClubID)", con);

                    cmd.Parameters.AddWithValue("@Date", DateTime.Today);
                    cmd.Parameters.AddWithValue("@Status", "Pending");
                    cmd.Parameters.AddWithValue("@UserID", userid);
                    cmd.Parameters.AddWithValue("@ClubID", cmbclub.SelectedValue);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Application submitted successfully!");

                    cmbclub.SelectedIndex = -1;
                    lblerror.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnback_Click(object sender, EventArgs e)
        {
            dashboard.Show();
            this.Close();
        }

        private void frmApplyMembership_Load(object sender, EventArgs e)
        {

        }
    }
}
