using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WorldSkill
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            try
            {
                if (AuthenticateUser(username, password))
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ControlWindow controlForm = new ControlWindow();
                    controlForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static class DatabaseHelper
        {
            // Update these values to match your SQL Server setup
            private static string connectionString = "Data Source=DESKTOP-30G8BF7\\DATABASEO;Initial Catalog=2025_LH_Session2_Query_Create_Insert_Tables;Integrated Security=True;";



            public static SqlConnection GetConnection()
            {
                SqlConnection connection = new SqlConnection(connectionString);
                try
                {
                    connection.Open();
                    return connection;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error connecting to database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }

            public static bool TestConnection()
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        return true;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                if (conn == null) return false;

                string query = "SELECT COUNT(1) FROM Users WHERE Username = @Username AND Password = @Password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    try
                    {
                        int count = (int)cmd.ExecuteScalar();
                        return count == 1;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database query error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
          
            {
                ControlWindow controlwindow = new ControlWindow();
                controlwindow.Show();
                this.Hide();
            }
        }
    }

}