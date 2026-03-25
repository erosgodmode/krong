using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CLEARANCE_WITH_DB
{
    public partial class Form2 : Form
    {
        string connString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=INFO_DB;Integrated Security=True;TrustServerCertificate=True";

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // 1. Updated query: Removed the deleted 'Number of Register Clien' column.
                    // Now it only has the 5 columns currently in your database.
                    string query = "INSERT INTO dbo.SALON_DB (FullName, ContactNumber, Email, Username, Password) " +
                                   "VALUES (@Name, @Contact, @Email, @User, @Pass)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // 2. Mapping the 5 remaining parameters
                        // Note: Ensure your TextBox names (FullNameTXT, etc.) match your Design view names
                        cmd.Parameters.AddWithValue("@Name", FullNameTXT.Text);
                        cmd.Parameters.AddWithValue("@Contact", ContactTXT.Text);
                        cmd.Parameters.AddWithValue("@Email", EmailTXT.Text);
                        cmd.Parameters.AddWithValue("@User", USERNAMETXT.Text);
                        cmd.Parameters.AddWithValue("@Pass", PASSWORDTXT.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            ContactTXT.Clear();
            EmailTXT.Clear();
            FullNameTXT.Clear();
            USERNAMETXT.Clear();
            PASSWORDTXT.Clear();
        }

        private void Form2_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void txtFirstName_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}