using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Teacher : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                lblWelcome.Text = "Signed in as: " + Session["FullName"];
                LoadMySchedules();
                LoadStudentsForSelectedClass();
                BindActivities();
                BindGrades();
            }
        }

        private void LoadMySchedules()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT id, course_code, course_title, schedule_time, room, units, enrolled_count,
                                      CONCAT(course_code, ' - ', course_title, ' (', schedule_time, ')') AS label
                               FROM class_schedules
                               WHERE teacher_id = @tid
                               ORDER BY course_code";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tid", teacherId);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvMySchedules.DataSource = dt;
                        gvMySchedules.DataBind();

                        ddlActivityClass.DataSource = dt;
                        ddlActivityClass.DataTextField = "label";
                        ddlActivityClass.DataValueField = "id";
                        ddlActivityClass.DataBind();

                        ddlGradeClass.DataSource = dt;
                        ddlGradeClass.DataTextField = "label";
                        ddlGradeClass.DataValueField = "id";
                        ddlGradeClass.DataBind();
                    }
                }
            }
        }

        protected void ddlGradeClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentsForSelectedClass();
        }

        private void LoadStudentsForSelectedClass()
        {
            ddlClassStudents.Items.Clear();
            if (ddlGradeClass.SelectedItem == null) return;

            int scheduleId = int.Parse(ddlGradeClass.SelectedValue);

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT u.id, u.full_name
                               FROM enrollments e
                               INNER JOIN users u ON e.student_id = u.id
                               WHERE e.schedule_id = @scid
                               ORDER BY u.full_name";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@scid", scheduleId);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlClassStudents.DataSource = dt;
                        ddlClassStudents.DataTextField = "full_name";
                        ddlClassStudents.DataValueField = "id";
                        ddlClassStudents.DataBind();
                    }
                }
            }
        }

        protected void btnPostActivity_Click(object sender, EventArgs e)
        {
            if (ddlActivityClass.SelectedItem == null)
            {
                SetAlert(lblActMsg, "No class selected.", false);
                return;
            }

            string title = txtActTitle.Text.Trim();
            string desc = txtActDesc.Text.Trim();
            DateTime dueDate;
            int maxScore;

            if (string.IsNullOrEmpty(title) || !DateTime.TryParse(txtDueDate.Text.Trim(), out dueDate) ||
                !int.TryParse(txtMaxScore.Text.Trim(), out maxScore) || maxScore <= 0)
            {
                SetAlert(lblActMsg, "Please enter a valid title, due date, and max score.", false);
                return;
            }

            int scheduleId = int.Parse(ddlActivityClass.SelectedValue);

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = "INSERT INTO activities (schedule_id, title, description, due_date, max_score) VALUES (@scid, @title, @desc, @due, @max)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@scid", scheduleId);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@due", dueDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@max", maxScore);
                    cmd.ExecuteNonQuery();
                }
            }

            txtActTitle.Text = "";
            txtActDesc.Text = "";
            SetAlert(lblActMsg, "Activity posted to class.", true);
            BindActivities();
        }

        private void BindActivities()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT cs.course_code, a.title, a.description, a.due_date, a.max_score
                               FROM activities a
                               INNER JOIN class_schedules cs ON a.schedule_id = cs.id
                               WHERE cs.teacher_id = @tid
                               ORDER BY a.due_date DESC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tid", teacherId);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvActivities.DataSource = dt;
                        gvActivities.DataBind();
                    }
                }
            }
        }

        protected void btnSaveGrade_Click(object sender, EventArgs e)
        {
            if (ddlGradeClass.SelectedItem == null || ddlClassStudents.SelectedItem == null)
            {
                SetAlert(lblGradeMsg, "Please select a class and an enrolled student.", false);
                return;
            }

            decimal midterm, finalGrade;
            if (!decimal.TryParse(txtMidterm.Text.Trim(), out midterm) || !decimal.TryParse(txtFinal.Text.Trim(), out finalGrade))
            {
                SetAlert(lblGradeMsg, "Enter valid numeric midterm and final grades.", false);
                return;
            }

            int scheduleId = int.Parse(ddlGradeClass.SelectedValue);
            int studentId = int.Parse(ddlClassStudents.SelectedValue);
            string remarks = ddlRemarks.SelectedValue;

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"INSERT INTO student_grades (student_id, schedule_id, midterm, final_grade, remarks)
                               VALUES (@sid, @scid, @mid, @fin, @rem)
                               ON DUPLICATE KEY UPDATE midterm = @mid, final_grade = @fin, remarks = @rem";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    cmd.Parameters.AddWithValue("@scid", scheduleId);
                    cmd.Parameters.AddWithValue("@mid", midterm);
                    cmd.Parameters.AddWithValue("@fin", finalGrade);
                    cmd.Parameters.AddWithValue("@rem", remarks);
                    cmd.ExecuteNonQuery();
                }
            }

            txtMidterm.Text = "";
            txtFinal.Text = "";
            SetAlert(lblGradeMsg, "Student grade saved.", true);
            BindGrades();
        }

        private void BindGrades()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT cs.course_code, u.full_name AS student_name, g.midterm, g.final_grade, g.remarks
                               FROM student_grades g
                               INNER JOIN class_schedules cs ON g.schedule_id = cs.id
                               INNER JOIN users u ON g.student_id = u.id
                               WHERE cs.teacher_id = @tid
                               ORDER BY cs.course_code, u.full_name";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tid", teacherId);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvClassGrades.DataSource = dt;
                        gvClassGrades.DataBind();
                    }
                }
            }
        }

        private void SetAlert(Label lbl, string msg, bool success)
        {
            lbl.CssClass = success ? "alert alert-success" : "alert alert-error";
            lbl.Text = msg;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }
    }
}