using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace CafConnect
{
    public partial class frmCustomerSignUp : Form
    {
        String firstName, lastName, email, password;
        private int OTPcode;  // store OTP here

        public frmCustomerSignUp()
        {
            InitializeComponent();
        }
        private void frmCustomerSignUp_Load(object sender, EventArgs e)
        {
            // Example: initialize form defaults or hide OTP controls
            lblOTP.Visible = false;
            txtOTP.Visible = false;
            btnVerifyOTP.Visible = false;

            // You can also set focus to the first textbox
            txtFirstName.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var homePage = new HomePage();
            homePage.Show();
            this.Hide(); 
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            firstName = txtFirstName.Text.Trim();
            lastName = txtLastName.Text.Trim();
            email = txtEmail.Text.Trim();
            password = txtPassword.Text.Trim();

            // validate first name
            if (string.IsNullOrWhiteSpace(firstName) ||
             !Regex.IsMatch(firstName, @"^[A-Za-z]+([ -][A-Za-z]+)*$"))
            {
                MessageBox.Show("Please enter a valid first name (letters only).");
                txtFirstName.Focus();
                return;
            }
            // validate last name
            if (string.IsNullOrWhiteSpace(lastName) ||
                !Regex.IsMatch(lastName, @"^[A-Za-z]+([ -][A-Za-z]+)*$"))
            {
                MessageBox.Show("Please enter a valid last name (letters only).");
                txtLastName.Focus();
                return;
            }

            // validate email
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your email.");
                txtEmail.Focus();
                return;
            }
            else if (!Regex.IsMatch(email, @"^[^@\s]+@(ukzn\.ac\.za|stu\.ukzn\.ac\.za)$", RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Only UKZN staff (@ukzn.ac.za) or student (@stu.ukzn.ac.za) emails are allowed.");
                txtEmail.Focus();
                return;
            }

            // validate password
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.");
                txtPassword.Focus();
                return;
            }
            else if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                txtPassword.Focus();
                return;
            }
            else if (!password.Any(char.IsDigit) || !password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain at least one number and one uppercase letter.");
                txtPassword.Focus();
                return;
            }

            // Send OTP to email
            try
            {
                Random rand = new Random();
                OTPcode = rand.Next(100000, 999999); // generate 6-digit OTP

                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();

                message.From = new MailAddress("CafConnect2025@gmail.com");
                message.To.Add(email);
                message.Subject = "Your CafConnect OTP Code";
                message.Body = "Hello " + firstName + ",\n\nYour OTP code is: " + OTPcode.ToString();

                smtp.Port = 587;
                smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("CafConnect2025@gmail.com", "zcvv iaxt esfj vuog");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);

                MessageBox.Show("An OTP has been sent to your email. Please enter it below to verify.");
                lblOTP.Visible = true;
                txtOTP.Visible = true;    // make OTP textbox visible
                btnVerifyOTP.Visible = true; // make Verify button visible

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending OTP: " + ex.Message);
            }
        }

        private void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            string userOtp = txtOTP.Text.Trim();

            if (string.IsNullOrWhiteSpace(userOtp))
            {
                MessageBox.Show("OTP cannot be empty.");
                return;
            }

            if (!Regex.IsMatch(userOtp, @"^\d+$"))
            {
                MessageBox.Show("OTP must contain numbers only.");
                return;
            }

            if (userOtp == OTPcode.ToString())
            {
                MessageBox.Show("Email verified successfully!");

                string connectionString = "Data Source=DESKTOP-JRFIUQ3\\"
            + "SQLEXPRESS;Initial Catalog=CafConnectDB;Integrated "
            + "Security=True;Encrypt=false";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();

                        //checks if email already exists
                        string checkQuery = "SELECT COUNT(*) FROM dbo.[User] WHERE LOWER(Email) = LOWER(@Email)";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@Email", email.ToLower());

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("This email is already registered. Please log in or use another email.");
                            return; // stop here
                        }

                        //insert new user if email is not used
                        string query = "INSERT INTO dbo.[User] (FirstName, LastName, Email, Password, TypeOfUser) " +
                                       "VALUES (@FirstName, @LastName, @Email, @Password, @TypeOfUser)";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@Email", email.ToLower());
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@TypeOfUser", "Customer");

                        int rows = cmd.ExecuteNonQuery();


                      

                        if (rows > 0)
                        {
                            // Get the newly inserted UserID
                            string getUserIdQuery = "SELECT UserID FROM dbo.[User] WHERE Email = @Email";
                            SqlCommand getUserIdCmd = new SqlCommand(getUserIdQuery, con);
                            getUserIdCmd.Parameters.AddWithValue("@Email", email.ToLower());

                            int newUserId = (int)getUserIdCmd.ExecuteScalar();

                            // Insert into Customer table
                            string insertCustomerQuery = @"INSERT INTO dbo.Customer
                                   (UserID, AmountOwing, Role, NumberOfOrders, StudentNumber, StaffNumber, isBanned)
                                   VALUES (@UserID, @AmountOwing, @Role, @NumberOfOrders, @StudentNumber, @StaffNumber, @isBanned)";

                            SqlCommand insertCustomerCmd = new SqlCommand(insertCustomerQuery, con);
                            insertCustomerCmd.Parameters.AddWithValue("@UserID", newUserId);
                            insertCustomerCmd.Parameters.AddWithValue("@AmountOwing", 0.00m); // default
                            insertCustomerCmd.Parameters.AddWithValue("@Role", "Customer");   // matches your design
                            insertCustomerCmd.Parameters.AddWithValue("@NumberOfOrders", 0);  // default new account
                            insertCustomerCmd.Parameters.AddWithValue("@StudentNumber", DBNull.Value); // optional, null if not applicable
                            insertCustomerCmd.Parameters.AddWithValue("@StaffNumber", DBNull.Value);   // optional, null if not applicable
                            insertCustomerCmd.Parameters.AddWithValue("@isBanned", false);   // default not banned

                            int customerRows = insertCustomerCmd.ExecuteNonQuery();

                            if (customerRows > 0)
                            {
                                // Get the new CustomerID based on the UserID
                                string getCustomerIdQuery = "SELECT CustomerID FROM dbo.Customer WHERE UserID = @UserID";
                                SqlCommand getCustomerIdCmd = new SqlCommand(getCustomerIdQuery, con);
                                getCustomerIdCmd.Parameters.AddWithValue("@UserID", newUserId);

                                int newCustomerId = (int)getCustomerIdCmd.ExecuteScalar();

                                // Store in global variables
                                Globals.LoggedInCustomerID = newCustomerId;


                                MessageBox.Show("Sign-up successful! You can now log in.");
                                this.Hide();
                                VendorSelection frm = new VendorSelection();
                                frm.Show();
                            }
                            else
                            {
                                MessageBox.Show("Sign-up failed when creating customer profile. Please try again.");
                            }
                        }//if rows >0
                        else
                        {
                            MessageBox.Show("Sign-up failed. Please try again.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database error: " + ex.Message);
                    }//catch

                }
            }






        }

        private void txtOTP_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only control keys (like Backspace) and digits
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            //{
            //    e.Handled = true; // block non-digit input
            //    MessageBox.Show("Please enter numbers only.");
            //}

            //// Limit to 10 digits
            //if (!char.IsControl(e.KeyChar) && txtOTP.Text.Length != 6)
            //{
            //    e.Handled = true; // block extra input
            //    MessageBox.Show("OTP code is 6 digits.");
            //}
        }//keypress
    }
}
