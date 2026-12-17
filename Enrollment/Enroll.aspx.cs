using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Enroll : System.Web.UI.Page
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
                LoadStudents();
                LoadCourses();
                BindEnrollments();
            }
        }

        private void LoadStudents()
        {
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT id, CONCAT(full_name, ' (', username, ')') AS display_name FROM users WHERE role = 'Student' ORDER BY full_name";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlStudents.DataSource = dt;
                    ddlStudents.DataTextField = "display_name";
                    ddlStudents.DataValueField = "id";
                    ddlStudents.DataBind();
                }
            }
        }

        private void LoadCourses()
        {
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT id, CONCAT(course_code, ' - ', course_title, ' (', enrolled_count, '/', capacity, ')') AS course_label FROM courses ORDER BY course_code";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlCourses.DataSource = dt;
                    ddlCourses.DataTextField = "course_label";
                    ddlCourses.DataValueField = "id";
                    ddlCourses.DataBind();
                }
            }
        }

        private void BindEnrollments()
        {
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"
                    SELECT e.id,
                           u.full_name AS student_name,
                           CONCAT(c.course_code, ' - ', c.course_title) AS course_info,
                           e.enrolled_at
                    FROM enrollments e
                    INNER JOIN users u ON e.student_id = u.id
                    INNER JOIN courses c ON e.course_id = c.id
                    ORDER BY e.enrolled_at DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvEnrollments.DataSource = dt;
                    gvEnrollments.DataBind();
                }
            }
        }

        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            if (ddlStudents.SelectedItem == null || ddlCourses.SelectedItem == null)
            {
                SetMessage("Please select both a student and a course.", false);
                return;
            }

            int studentId = int.Parse(ddlStudents.SelectedValue);
            int courseId = int.Parse(ddlCourses.SelectedValue);
            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction tx = conn.BeginTransaction();

                try
                {
                    // 1. Check duplicate enrollment
                    string dupSql = "SELECT COUNT(*) FROM enrollments WHERE student_id = @student_id AND course_id = @course_id";
                    using (MySqlCommand dupCmd = new MySqlCommand(dupSql, conn, tx))
                    {
                        dupCmd.Parameters.AddWithValue("@student_id", studentId);
                        dupCmd.Parameters.AddWithValue("@course_id", courseId);
                        if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                        {
                            tx.Rollback();
                            SetMessage("This student is already enrolled in the selected course.", false);
                            return;
                        }
                    }

                    // 2. Check seat availability on course
                    string capSql = "SELECT capacity, enrolled_count FROM courses WHERE id = @course_id FOR UPDATE";
                    int capacity = 0, enrolledCount = 0;
                    using (MySqlCommand capCmd = new MySqlCommand(capSql, conn, tx))
                    {
                        capCmd.Parameters.AddWithValue("@course_id", courseId);
                        using (MySqlDataReader reader = capCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();
                                tx.Rollback();
                                SetMessage("Selected course does not exist.", false);
                                return;
                            }
                            capacity = Convert.ToInt32(reader["capacity"]);
                            enrolledCount = Convert.ToInt32(reader["enrolled_count"]);
                        }
                    }

                    if (enrolledCount >= capacity)
                    {
                        tx.Rollback();
                        SetMessage("Course has reached full capacity. Transaction rolled back.", false);
                        return;
                    }

                    // 3. Insert enrollment record
                    string insertSql = "INSERT INTO enrollments (student_id, course_id) VALUES (@student_id, @course_id)";
                    using (MySqlCommand insertCmd = new MySqlCommand(insertSql, conn, tx))
                    {
                        insertCmd.Parameters.AddWithValue("@student_id", studentId);
                        insertCmd.Parameters.AddWithValue("@course_id", courseId);
                        insertCmd.ExecuteNonQuery();
                    }

                    // 4. Increment course enrolled count
                    string updateCourseSql = "UPDATE courses SET enrolled_count = enrolled_count + 1 WHERE id = @course_id";
                    using (MySqlCommand updateCmd = new MySqlCommand(updateCourseSql, conn, tx))
                    {
                        updateCmd.Parameters.AddWithValue("@course_id", courseId);
                        updateCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    SetMessage("Enrollment transaction committed successfully.", true);

                    LoadCourses();
                    BindEnrollments();
                }
                catch (Exception ex)
                {
                    try { tx.Rollback(); } catch { }
                    SetMessage("Transaction failed and rolled back: " + ex.Message, false);
                }
            }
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