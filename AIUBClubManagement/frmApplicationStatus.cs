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
    public partial class frmApplicationStatus : Form
    {
        int userid;
        Form dashboard;

        public frmApplicationStatus(int id, Form parent)
        {
            InitializeComponent();

            userid = id;
            dashboard = parent;

            LoadStatus();
        }
        private void LoadStatus()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT C.ClubName, M.ApplicationDate, M.MembershipStatus FROM Memberships M INNER JOIN Clubs C ON M.ClubID = C.ClubID WHERE M.UserID = @UserID", con);

                    cmd.Parameters.AddWithValue("@UserID", userid);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvstatus.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmApplicationStatus_Load(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            dashboard.Show();
            this.Close();
        }
    }
}
