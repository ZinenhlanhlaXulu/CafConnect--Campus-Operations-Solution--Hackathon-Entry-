using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafConnect
{
    public partial class frmCustomerLogin : Form
    {
        String firstName, lastName;
        public frmCustomerLogin()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (email == "" || email == "Enter your email")
            {
                MessageBox.Show("Enter your email.");
            }
            else if (password == "" || password == "Enter your password")
            {
                MessageBox.Show("Enter your password.");

            }
            else
            {

                if (ValidateUser(email, password))
                {
                    //Take to shopping form

                }
            }
        }

        private void btnHide_Click_1(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var homePage = new HomePage();
            homePage.Show();
            this.Hide(); 
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public bool ValidateUser(String email, String password)
        {
            string connectionString = "Data Source=DESKTOP-JRFIUQ3\\"
            + "SQLEXPRESS;Initial Catalog=CafConnectDB;Integrated "
            + "Security=True;Encrypt=false";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // join with Customer to also get CustomerID
                String query = @"SELECT u.FirstName, u.LastName, u.TypeOfUser, c.CustomerID 
                         FROM dbo.[User] u
                         INNER JOIN dbo.Customer c ON u.UserID = c.UserID
                         WHERE LOWER(u.Email) = LOWER(@Email) AND u.Password = @Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email.ToLower());
                cmd.Parameters.AddWithValue("@Password", password);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string firstName = reader["FirstName"].ToString();
                        string lastName = reader["LastName"].ToString();

                        string typeOfUser = reader["TypeOfUser"].ToString();
                        int customerId = Convert.ToInt32(reader["CustomerID"]);

                        if (typeOfUser.Equals("Customer", StringComparison.OrdinalIgnoreCase))
                        {
                            Globals.LoggedInCustomerID = customerId;
                            MessageBox.Show("Welcome back, " + firstName + " " + lastName);
                            this.Hide();
                            VendorSelection frm = new VendorSelection();
                            frm.Show();
                            return true;
                            

                        }
                        else
                        {
                            MessageBox.Show("You are not a customer. Please login as a " + typeOfUser);
                            return false;
                        }

                    }
                    else
                    {
                        MessageBox.Show("Invalid email or password.");
                        return false;
                    }
                }
            }
        }
    }
}
