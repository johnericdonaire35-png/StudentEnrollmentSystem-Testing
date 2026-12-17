using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Register : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = ddlRole.SelectedValue;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = "All fields are required.";
                return;
            }

            if (role != "Student" && role != "Teacher")
            {
                lblMessage.CssClass = "alert alert-error";
                lblMessage.Text = "Invalid role selected.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string checkSql = "SELECT COUNT(*) FROM users WHERE username = @username";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            lblMessage.CssClass = "alert alert-error";
                            lblMessage.Text = "Username already exists.";
                            return;
                        }
                    }

                    string insertSql = "INSERT INTO users (username, password, full_name, role) VALUES (@username, @password, @full_name, @role)";
                    using (MySqlCommand insertCmd = new MySqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@username", username);
                        insertCmd.Parameters.AddWithValue("@password", password);
                        insertCmd.Parameters.AddWithValue("@full_name", fullName);
                        insertCmd.Parameters.AddWithValue("@role", role);
                        insertCmd.ExecuteNonQuery();
                    }

                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Text = "Registration successful. You can now sign in.";
                    txtFullName.Text = "";
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                }
                catch (Exception ex)
                {
                    lblMessage.CssClass = "alert alert-error";
                    lblMessage.Text = "Database error: " + ex.Message;
                }
            }
        }
    }
}