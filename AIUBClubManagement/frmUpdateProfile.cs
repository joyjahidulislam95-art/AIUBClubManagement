using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace AIUBClubManagement
{
    public partial class frmUpdateProfile : Form
    {
        int userid;
        string oldname, oldemail, oldstudentid, oldphone, oldpassword;
        Form dashboard;

        public frmUpdateProfile(int id, Form parent)
        {
            InitializeComponent();

            userid = id;
            dashboard = parent;

            LoadProfile();
        }
        private void LoadProfile()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT FullName, Email, StudentID, Phone, Password FROM Users WHERE UserID = @UserID", con);

                    cmd.Parameters.AddWithValue("@UserID", userid);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtname.Text = reader["FullName"].ToString();
                        txtemail.Text = reader["Email"].ToString();
                        txtstudentid.Text = reader["StudentID"].ToString();
                        txtphone.Text = reader["Phone"].ToString();
                        txtpassword.Text = reader["Password"].ToString();
                        oldname = txtname.Text;
                        oldemail = txtemail.Text;
                        oldstudentid = txtstudentid.Text;
                        oldphone = txtphone.Text;
                        oldpassword = txtpassword.Text;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtname.Text == "")
                txtname.Text = oldname;

            if (txtemail.Text == "")
                txtemail.Text = oldemail;

            if (txtstudentid.Text == "")
                txtstudentid.Text = oldstudentid;

            if (txtphone.Text == "")
                txtphone.Text = oldphone;

            if (txtpassword.Text == "")
                txtpassword.Text = oldpassword;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET FullName = @Name, Email = @Email, StudentID = @StudentID, Phone = @Phone, Password = @Password WHERE UserID = @UserID", con);

                    cmd.Parameters.AddWithValue("@Name", txtname.Text);
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text);
                    cmd.Parameters.AddWithValue("@StudentID", txtstudentid.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtphone.Text);
                    cmd.Parameters.AddWithValue("@Password", txtpassword.Text);
                    cmd.Parameters.AddWithValue("@UserID", userid);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Profile updated successfully!");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) /*jahid - 2627 means a duplicate value violates a UNIQUE constraint.
                    -2601 means a duplicate value violates a unique index.*/
                {
                    MessageBox.Show("This information is already registered by someone.");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            dashboard.Show();
            this.Close();
        }
        private void frmUpdateProfile_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
