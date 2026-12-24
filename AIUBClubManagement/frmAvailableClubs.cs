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
    public partial class frmAvailableClubs : Form
    {
        Form dashboard;

        public frmAvailableClubs(Form parent)
        {
            InitializeComponent();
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
                        "SELECT ClubID, ClubName, Category, Description FROM Clubs WHERE Status = 'Active'", con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvclubs.DataSource = dt;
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
    }
}
