using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Student : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                lblWelcome.Text = "Signed in as: " + Session["FullName"];
                LoadStudyLoad();
                LoadActivities();
                LoadGrades();
            }
        }

        private void LoadStudyLoad()
        {
            int studentId = int.Parse(Session["UserId"].ToString());

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT cs.course_code, cs.course_title, cs.units, cs.schedule_time, cs.room, t.full_name AS teacher_name
                               FROM enrollments e
                               INNER JOIN class_schedules cs ON e.schedule_id = cs.id
                               INNER JOIN users t ON cs.teacher_id = t.id
                               WHERE e.student_id = @sid
                               ORDER BY cs.course_code";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvStudyLoad.DataSource = dt;
                        gvStudyLoad.DataBind();

                        int totalUnits = 0;
                        foreach (DataRow row in dt.Rows)
                            totalUnits += Convert.ToInt32(row["units"]);

                        lblTotalUnits.Text = "Total Units: " + totalUnits;
                    }
                }
            }
        }

        private void LoadActivities()
        {
            int studentId = int.Parse(Session["UserId"].ToString());

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT cs.course_code, a.title, a.description, a.due_date, a.max_score, t.full_name AS teacher_name
                               FROM activities a
                               INNER JOIN class_schedules cs ON a.schedule_id = cs.id
                               INNER JOIN enrollments e ON e.schedule_id = cs.id
                               INNER JOIN users t ON cs.teacher_id = t.id
                               WHERE e.student_id = @sid
                               ORDER BY a.due_date ASC";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", studentId);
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

        private void LoadGrades()
        {
            int studentId = int.Parse(Session["UserId"].ToString());

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"SELECT cs.course_code, cs.course_title, g.midterm, g.final_grade, g.remarks, t.full_name AS teacher_name
                               FROM student_grades g
                               INNER JOIN class_schedules cs ON g.schedule_id = cs.id
                               INNER JOIN users t ON cs.teacher_id = t.id
                               WHERE g.student_id = @sid
                               ORDER BY cs.course_code";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvGrades.DataSource = dt;
                        gvGrades.DataBind();
                    }
                }
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }
    }
}