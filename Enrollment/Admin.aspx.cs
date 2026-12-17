using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

namespace Enrollment
{
    public partial class Admin : System.Web.UI.Page
    {
        private string ConnStr => ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                lblWelcome.Text = "Signed in as: " + Session["FullName"];
                RefreshAll();
            }
        }

        private void RefreshAll()
        {
            LoadTeachers();
            LoadStudents();
            BindSchedules();
            BindEnrollments();
        }

        private void LoadTeachers()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = "SELECT id, full_name FROM users WHERE role = 'Teacher' ORDER BY full_name";
                using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlTeachers.DataSource = dt;
                    ddlTeachers.DataTextField = "full_name";
                    ddlTeachers.DataValueField = "id";
                    ddlTeachers.DataBind();
                }
            }
        }

        private void LoadStudents()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = "SELECT id, CONCAT(full_name, ' (', username, ')') AS display_name FROM users WHERE role = 'Student' ORDER BY full_name";
                using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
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

        private void BindSchedules()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"
                    SELECT cs.id, cs.course_code, cs.course_title, cs.schedule_time, cs.room,
                           u.full_name AS teacher_name,
                           CONCAT(cs.enrolled_count, ' / ', cs.capacity) AS slots,
                           CONCAT(cs.course_code, ' - ', cs.course_title, ' (', cs.schedule_time, ') [', cs.enrolled_count, '/', cs.capacity, ']') AS dropdown_label
                    FROM class_schedules cs
                    INNER JOIN users u ON cs.teacher_id = u.id
                    ORDER BY cs.course_code";

                using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvSchedules.DataSource = dt;
                    gvSchedules.DataBind();

                    ddlEnrollSchedule.DataSource = dt;
                    ddlEnrollSchedule.DataTextField = "dropdown_label";
                    ddlEnrollSchedule.DataValueField = "id";
                    ddlEnrollSchedule.DataBind();
                }
            }
        }

        private void BindEnrollments()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                string sql = @"
                    SELECT s.full_name AS student_name,
                           CONCAT(cs.course_code, ' - ', cs.course_title) AS course_info,
                           cs.schedule_time,
                           t.full_name AS teacher_name
                    FROM enrollments e
                    INNER JOIN users s ON e.student_id = s.id
                    INNER JOIN class_schedules cs ON e.schedule_id = cs.id
                    INNER JOIN users t ON cs.teacher_id = t.id
                    ORDER BY e.enrolled_at DESC";

                using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvEnrollments.DataSource = dt;
                    gvEnrollments.DataBind();
                }
            }
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string fullName = txtUserFullName.Text.Trim();
            string username = txtUserUsername.Text.Trim();
            string password = txtUserPassword.Text.Trim();
            string role = ddlUserRole.SelectedValue;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                SetAlert(lblUserMsg, "Please fill in all account fields.", false);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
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
                            SetAlert(lblUserMsg, "Username already exists.", false);
                            return;
                        }
                    }

                    string insertSql = "INSERT INTO users (username, password, full_name, role) VALUES (@username, @password, @full_name, @role)";
                    using (MySqlCommand cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@full_name", fullName);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.ExecuteNonQuery();
                    }

                    txtUserFullName.Text = "";
                    txtUserUsername.Text = "";
                    txtUserPassword.Text = "";
                    SetAlert(lblUserMsg, role + " account created successfully.", true);
                    RefreshAll();
                }
                catch (Exception ex)
                {
                    SetAlert(lblUserMsg, "Database error: " + ex.Message, false);
                }
            }
        }

        protected void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            string code = txtCourseCode.Text.Trim();
            string title = txtCourseTitle.Text.Trim();
            string schedTime = txtScheduleTime.Text.Trim();
            string room = txtRoom.Text.Trim();
            int units, capacity;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(title) || string.IsNullOrEmpty(schedTime) ||
                string.IsNullOrEmpty(room) || ddlTeachers.SelectedItem == null ||
                !int.TryParse(txtUnits.Text.Trim(), out units) || !int.TryParse(txtCapacity.Text.Trim(), out capacity) ||
                units <= 0 || capacity <= 0)
            {
                SetAlert(lblScheduleMsg, "Please fill in all class schedule fields properly.", false);
                return;
            }

            int teacherId = int.Parse(ddlTeachers.SelectedValue);
            int scheduleId = int.Parse(hfScheduleId.Value);

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                try
                {
                    conn.Open();
                    if (scheduleId == 0)
                    {
                        string sql = @"INSERT INTO class_schedules (course_code, course_title, schedule_time, room, units, capacity, teacher_id)
                                       VALUES (@code, @title, @time, @room, @units, @cap, @tid)";
                        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@code", code);
                            cmd.Parameters.AddWithValue("@title", title);
                            cmd.Parameters.AddWithValue("@time", schedTime);
                            cmd.Parameters.AddWithValue("@room", room);
                            cmd.Parameters.AddWithValue("@units", units);
                            cmd.Parameters.AddWithValue("@cap", capacity);
                            cmd.Parameters.AddWithValue("@tid", teacherId);
                            cmd.ExecuteNonQuery();
                        }
                        SetAlert(lblScheduleMsg, "Class schedule created.", true);
                    }
                    else
                    {
                        string sql = @"UPDATE class_schedules
                                       SET course_code=@code, course_title=@title, schedule_time=@time, room=@room, units=@units, capacity=@cap, teacher_id=@tid
                                       WHERE id=@id";
                        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@code", code);
                            cmd.Parameters.AddWithValue("@title", title);
                            cmd.Parameters.AddWithValue("@time", schedTime);
                            cmd.Parameters.AddWithValue("@room", room);
                            cmd.Parameters.AddWithValue("@units", units);
                            cmd.Parameters.AddWithValue("@cap", capacity);
                            cmd.Parameters.AddWithValue("@tid", teacherId);
                            cmd.Parameters.AddWithValue("@id", scheduleId);
                            cmd.ExecuteNonQuery();
                        }
                        SetAlert(lblScheduleMsg, "Class schedule updated.", true);
                    }

                    ResetScheduleForm();
                    RefreshAll();
                }
                catch (Exception ex)
                {
                    SetAlert(lblScheduleMsg, "Error: " + ex.Message, false);
                }
            }
        }

        protected void gvSchedules_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditSched")
            {
                using (MySqlConnection conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    string sql = "SELECT * FROM class_schedules WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hfScheduleId.Value = r["id"].ToString();
                                txtCourseCode.Text = r["course_code"].ToString();
                                txtCourseTitle.Text = r["course_title"].ToString();
                                txtScheduleTime.Text = r["schedule_time"].ToString();
                                txtRoom.Text = r["room"].ToString();
                                txtUnits.Text = r["units"].ToString();
                                txtCapacity.Text = r["capacity"].ToString();
                                ddlTeachers.SelectedValue = r["teacher_id"].ToString();

                                litScheduleTitle.Text = "Update Class Schedule";
                                btnSaveSchedule.Text = "Update Class Schedule";
                                btnCancelEdit.Visible = true;
                            }
                        }
                    }
                }
            }
            else if (e.CommandName == "DeleteSched")
            {
                using (MySqlConnection conn = new MySqlConnection(ConnStr))
                {
                    conn.Open();
                    string sql = "DELETE FROM class_schedules WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                SetAlert(lblScheduleMsg, "Class schedule deleted.", true);
                RefreshAll();
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetScheduleForm();
        }

        private void ResetScheduleForm()
        {
            hfScheduleId.Value = "0";
            txtCourseCode.Text = "";
            txtCourseTitle.Text = "";
            txtScheduleTime.Text = "";
            txtRoom.Text = "";
            txtUnits.Text = "3";
            txtCapacity.Text = "40";
            litScheduleTitle.Text = "2. Organize Class Schedule & Assign Teacher (Add / Update / Delete)";
            btnSaveSchedule.Text = "Save Class Schedule";
            btnCancelEdit.Visible = false;
        }

        protected void btnEnrollStudent_Click(object sender, EventArgs e)
        {
            if (ddlStudents.SelectedItem == null || ddlEnrollSchedule.SelectedItem == null)
            {
                SetAlert(lblEnrollMsg, "Select both a student and a class schedule.", false);
                return;
            }

            int studentId = int.Parse(ddlStudents.SelectedValue);
            int scheduleId = int.Parse(ddlEnrollSchedule.SelectedValue);

            using (MySqlConnection conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                MySqlTransaction tx = conn.BeginTransaction();

                try
                {
                    string dupSql = "SELECT COUNT(*) FROM enrollments WHERE student_id = @sid AND schedule_id = @scid";
                    using (MySqlCommand dupCmd = new MySqlCommand(dupSql, conn, tx))
                    {
                        dupCmd.Parameters.AddWithValue("@sid", studentId);
                        dupCmd.Parameters.AddWithValue("@scid", scheduleId);
                        if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                        {
                            tx.Rollback();
                            SetAlert(lblEnrollMsg, "Student is already enrolled in this class.", false);
                            return;
                        }
                    }

                    int cap = 0, enrolled = 0;
                    string capSql = "SELECT capacity, enrolled_count FROM class_schedules WHERE id = @scid FOR UPDATE";
                    using (MySqlCommand capCmd = new MySqlCommand(capSql, conn, tx))
                    {
                        capCmd.Parameters.AddWithValue("@scid", scheduleId);
                        using (MySqlDataReader r = capCmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                r.Close();
                                tx.Rollback();
                                SetAlert(lblEnrollMsg, "Class schedule not found.", false);
                                return;
                            }
                            cap = Convert.ToInt32(r["capacity"]);
                            enrolled = Convert.ToInt32(r["enrolled_count"]);
                        }
                    }

                    if (enrolled >= cap)
                    {
                        tx.Rollback();
                        SetAlert(lblEnrollMsg, "Class has reached full capacity. Rolled back.", false);
                        return;
                    }

                    string insSql = "INSERT INTO enrollments (student_id, schedule_id) VALUES (@sid, @scid)";
                    using (MySqlCommand insCmd = new MySqlCommand(insSql, conn, tx))
                    {
                        insCmd.Parameters.AddWithValue("@sid", studentId);
                        insCmd.Parameters.AddWithValue("@scid", scheduleId);
                        insCmd.ExecuteNonQuery();
                    }

                    string updSql = "UPDATE class_schedules SET enrolled_count = enrolled_count + 1 WHERE id = @scid";
                    using (MySqlCommand updCmd = new MySqlCommand(updSql, conn, tx))
                    {
                        updCmd.Parameters.AddWithValue("@scid", scheduleId);
                        updCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    SetAlert(lblEnrollMsg, "Student enrolled and class slot updated.", true);
                    RefreshAll();
                }
                catch (Exception ex)
                {
                    try { tx.Rollback(); } catch { }
                    SetAlert(lblEnrollMsg, "Transaction failed: " + ex.Message, false);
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