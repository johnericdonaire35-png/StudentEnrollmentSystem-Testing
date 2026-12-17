using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, username, full_name, role FROM users WHERE username = @username AND password = @password LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session["UserId"] = reader["id"].ToString();
                                Session["Username"] = reader["username"].ToString();
                                Session["FullName"] = reader["full_name"].ToString();
                                Session["Role"] = reader["role"].ToString();

                                string role = Session["Role"].ToString();
                                if (role == "Admin")
                                {
                                    Response.Redirect("Admin.aspx", false);
                                }
                                else if (role == "Teacher")
                                {
                                    Response.Redirect("Teacher.aspx", false);
                                }
                                else
                                {
                                    Response.Redirect("Student.aspx", false);
                                }
                            }
                            else
                            {
                                lblMessage.Text = "Invalid username or password.";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Database error: " + ex.Message;
                }
            }
        }
    }
}