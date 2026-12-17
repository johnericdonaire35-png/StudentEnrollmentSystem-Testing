using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Courses : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                BindCourses();
            }
        }

        private void BindCourses()
        {
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT id, course_code, course_title, units, capacity, enrolled_count FROM courses ORDER BY course_code";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvCourses.DataSource = dt;
                    gvCourses.DataBind();
                }
            }
        }

        protected void btnSaveCourse_Click(object sender, EventArgs e)
        {
            string code = txtCourseCode.Text.Trim();
            string title = txtCourseTitle.Text.Trim();
            int units, capacity;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(title) ||
                !int.TryParse(txtUnits.Text.Trim(), out units) ||
                !int.TryParse(txtCapacity.Text.Trim(), out capacity) ||
                units <= 0 || capacity <= 0)
            {
                SetMessage("Please provide valid course code, title, positive units, and positive capacity.", false);
                return;
            }

            int courseId = int.Parse(hfCourseId.Value);
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    if (courseId == 0)
                    {
                        string insertSql = "INSERT INTO courses (course_code, course_title, units, capacity) VALUES (@code, @title, @units, @capacity)";
                        using (MySqlCommand cmd = new MySqlCommand(insertSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@code", code);
                            cmd.Parameters.AddWithValue("@title", title);
                            cmd.Parameters.AddWithValue("@units", units);
                            cmd.Parameters.AddWithValue("@capacity", capacity);
                            cmd.ExecuteNonQuery();
                        }
                        SetMessage("Course added successfully.", true);
                    }
                    else
                    {
                        string updateSql = "UPDATE courses SET course_code = @code, course_title = @title, units = @units, capacity = @capacity WHERE id = @id";
                        using (MySqlCommand cmd = new MySqlCommand(updateSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@code", code);
                            cmd.Parameters.AddWithValue("@title", title);
                            cmd.Parameters.AddWithValue("@units", units);
                            cmd.Parameters.AddWithValue("@capacity", capacity);
                            cmd.Parameters.AddWithValue("@id", courseId);
                            cmd.ExecuteNonQuery();
                        }
                        SetMessage("Course updated successfully.", true);
                    }

                    ResetForm();
                    BindCourses();
                }
                catch (Exception ex)
                {
                    SetMessage("Database error: " + ex.Message, false);
                }
            }
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int courseId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditCourse")
            {
                LoadCourseForEdit(courseId);
            }
            else if (e.CommandName == "DeleteCourse")
            {
                DeleteCourse(courseId);
            }
        }

        private void LoadCourseForEdit(int courseId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT id, course_code, course_title, units, capacity FROM courses WHERE id = @id";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", courseId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfCourseId.Value = reader["id"].ToString();
                            txtCourseCode.Text = reader["course_code"].ToString();
                            txtCourseTitle.Text = reader["course_title"].ToString();
                            txtUnits.Text = reader["units"].ToString();
                            txtCapacity.Text = reader["capacity"].ToString();

                            litFormTitle.Text = "Update Course";
                            btnSaveCourse.Text = "Update Course";
                            btnCancelEdit.Visible = true;
                        }
                    }
                }
            }
        }

        private void DeleteCourse(int courseId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string sql = "DELETE FROM courses WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", courseId);
                        cmd.ExecuteNonQuery();
                    }
                    if (hfCourseId.Value == courseId.ToString())
                    {
                        ResetForm();
                    }
                    SetMessage("Course deleted.", true);
                    BindCourses();
                }
                catch (Exception ex)
                {
                    SetMessage("Error deleting course: " + ex.Message, false);
                }
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            hfCourseId.Value = "0";
            txtCourseCode.Text = "";
            txtCourseTitle.Text = "";
            txtUnits.Text = "3";
            txtCapacity.Text = "40";
            litFormTitle.Text = "Add New Course";
            btnSaveCourse.Text = "Save Course";
            btnCancelEdit.Visible = false;
        }

        private void SetMessage(string text, bool success)
        {
            lblMessage.CssClass = success ? "alert alert-success" : "alert alert-error";
            lblMessage.Text = text;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }
    }
}