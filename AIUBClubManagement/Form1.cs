using Microsoft.Data.SqlClient;
namespace AIUBClubManagement
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            lblerrorname.Text = "";
            lblerroremail.Text = "";
            lblerrorpassword.Text = "";
            lblerrorstudentid.Text = "";
            lblerrorphone.Text = "";

            bool valid = true;

            if (txtname.Text.Trim() == "")
            {
                lblerrorname.Text = "Please enter your name";
                valid = false;
            }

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

            if (txtstudentid.Text.Trim() == "")
            {
                lblerrorstudentid.Text = "Please enter your student ID";
                valid = false;
            }

            if (txtphone.Text.Trim() == "")
            {
                lblerrorphone.Text = "Please enter your phone number";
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

                    SqlCommand checkemail = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Email = @Email", con);

                    checkemail.Parameters.AddWithValue("@Email", txtemail.Text.Trim());

                    int emailcount = (int)checkemail.ExecuteScalar();

                    if (emailcount > 0)
                    {
                        lblerroremail.Text = "Email already exists";
                        return;
                    }

                    SqlCommand checkstudent = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE StudentID = @StudentID", con);

                    checkstudent.Parameters.AddWithValue("@StudentID", txtstudentid.Text.Trim());

                    int studentcount = (int)checkstudent.ExecuteScalar();

                    if (studentcount > 0)
                    {
                        lblerrorstudentid.Text = "Student ID already exists";
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Users (FullName, Email, Password, StudentID, Phone, RoleID) " +
                        "VALUES (@FullName, @Email, @Password, @StudentID, @Phone, @RoleID)", con);

                    cmd.Parameters.AddWithValue("@FullName", txtname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtpassword.Text);
                    cmd.Parameters.AddWithValue("@StudentID", txtstudentid.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtphone.Text.Trim());
                    cmd.Parameters.AddWithValue("@RoleID", 3);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registration Successful!");

                    txtname.Clear();
                    txtemail.Clear();
                    txtpassword.Clear();
                    txtstudentid.Clear();
                    txtphone.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void linklogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}
