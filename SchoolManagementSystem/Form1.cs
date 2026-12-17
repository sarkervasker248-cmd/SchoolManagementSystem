
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class Form1 : Form
    {
        string connectionString =
            @"Data Source=.\SQLEXPRESS07;
              Initial Catalog=Schooldb1;
              Integrated Security=True;
              TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;

            textBoxPassword.UseSystemPasswordChar = true;
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT COUNT(*) FROM Admin WHERE Username=@username";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", "admin");

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 0)
                        {
                            string newHash =
                                BCrypt.Net.BCrypt.HashPassword("Admin@123");

                            string insertQuery = @"
                                INSERT INTO Admin
                                (Username, PasswordHash, FullName)
                                VALUES
                                (@username, @hash, @name)";

                            using (SqlCommand insertCmd =
                                new SqlCommand(insertQuery, con))
                            {
                                insertCmd.Parameters.AddWithValue("@username", "admin");
                                insertCmd.Parameters.AddWithValue("@hash", newHash);
                                insertCmd.Parameters.AddWithValue("@name", "System Administrator");

                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Error: " + ex.Message);
            }
        }

        

        private void login_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT AdminID, PasswordHash
                        FROM Admin
                        WHERE Username = @username";

                    int adminID = 0;
                    string hash = null;
                    bool userFound = false;

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userFound = true;
                                adminID = Convert.ToInt32(reader["AdminID"]);
                                hash = reader["PasswordHash"].ToString();
                            }
                        }
                    }

                    if (!userFound)
                    {
                        SaveLoginHistory(null, "Failed");
                        MessageBox.Show("Username not found!");
                        return;
                    }

                    bool passwordOk;

                    try
                    {
                        passwordOk = BCrypt.Net.BCrypt.Verify(password, hash);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show(
                            "Saved password hash is not in BCrypt format. " +
                            "Delete this user and recreate it.");
                        return;
                    }

                    if (passwordOk)
                    {
                        SaveLoginHistory(adminID, "Success");

                        Form2 home = new Form2();

                        home.FormClosed += (s, args) =>
                        {
                            this.Close();
                        };

                        home.Show();

                        this.Hide();
                    }
                    else
                    {
                        SaveLoginHistory(adminID, "Failed");
                        MessageBox.Show("Incorrect Password!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
            }
        }

       

        private void SaveLoginHistory(int? adminID, string status)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO LoginHistory
                        (AdminID, Status)
                        VALUES (@id, @status)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            adminID.HasValue
                                ? (object)adminID.Value
                                : DBNull.Value);

                        cmd.Parameters.AddWithValue("@status", status);

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                
            }
        }

       

        private void label1_Click(object sender, EventArgs e) { }

        private void username_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void guna2PictureBox1_Click(object sender, EventArgs e) { }

        private void userframe_Click(object sender, EventArgs e) { }

        private void passwordIcon_Click(object sender, EventArgs e) { }

        private void textBoxPassword_TextChanged(object sender, EventArgs e) { }

        private void rememberMe_CheckedChanged(object sender, EventArgs e) { }

        private void createNewAccount_LinkClicked(
            object sender, LinkLabelLinkClickedEventArgs e)
        { }

        private void pictureBox1_Click_1(object sender, EventArgs e) { }
    }
}