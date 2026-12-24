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
    public partial class frmWithdrawMembership : Form
    {
        int userid;
        Form dashboard;
        public frmWithdrawMembership(int id, Form parent)
        {
            InitializeComponent();

            userid = id;
            dashboard = parent;

            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT M.MembershipID, C.ClubName, M.ApplicationDate, M.MembershipStatus FROM Memberships M INNER JOIN Clubs C ON M.ClubID = C.ClubID WHERE M.UserID = @UserID AND M.MembershipStatus = 'Pending'", con);

                    cmd.Parameters.AddWithValue("@UserID", userid);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvwithdraw.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnwithdraw_Click(object sender, EventArgs e)
        {
            if (dgvwithdraw.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an application");
                return;
            }

            int membershipid = Convert.ToInt32(
                dgvwithdraw.SelectedRows[0].Cells["MembershipID"].Value);

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Memberships WHERE MembershipID = @ID AND UserID = @UserID AND MembershipStatus = 'Pending'", con);

                    cmd.Parameters.AddWithValue("@ID", membershipid);
                    cmd.Parameters.AddWithValue("@UserID", userid);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Application withdrawn successfully!");

                    LoadApplications();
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

        private void frmWithdrawMembership_Load(object sender, EventArgs e)
        {

        }
    }
}
