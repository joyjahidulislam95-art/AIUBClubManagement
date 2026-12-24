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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            lblerroremail.Text = "";
            lblerrorpassword.Text = "";

            bool valid = true;

            if (txtemail.Text.Trim() == "")
            {
                lblerroremail.Text = "Please enter your email";
                valid = false;
            }

            if (txtpassword.Text == "")
            {
                lblerrorpassword.Text = "Please enter your password";
                valid = false;
            }

            if (valid == false)
            {
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT UserID, FullName FROM Users WHERE Email = @Email AND Password = @Password AND RoleID = @RoleID", con);

                    cmd.Parameters.AddWithValue("@Email", txtemail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtpassword.Text);
                    cmd.Parameters.AddWithValue("@RoleID", 3);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int userid = Convert.ToInt32(reader["UserID"]);
                        string name = reader["FullName"].ToString();

                        reader.Close();

                        frmMemberDashboard dashboard = new frmMemberDashboard(userid, name);
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid email or password");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void linkregister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRegister register = new frmRegister();
            register.Show();
            this.Hide();
        }

        private void lblpassword_Click(object sender, EventArgs e)
        {

        }
    }
}
