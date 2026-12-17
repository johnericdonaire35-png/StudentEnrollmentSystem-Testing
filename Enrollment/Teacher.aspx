<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Teacher.aspx.cs" Inherits="Enrollment.Teacher" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Enrollment - Teacher Dashboard</title>
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; font-family: "Segoe UI", Roboto, Arial, sans-serif; background: #f1f5f9; color: #0f172a; }
        .topbar {
            background: #0f172a; color: #fff; padding: 15px 32px;
            display: flex; justify-content: space-between; align-items: center;
        }
        .brand { font-size: 18px; font-weight: 700; }
        .user-meta { display: flex; align-items: center; gap: 16px; font-size: 13px; color: #cbd5e1; }
        .logout-link { color: #fca5a5; text-decoration: none; font-weight: 600; padding: 6px 12px; border-radius: 6px; background: rgba(220,38,38,0.18); }
        .container { max-width: 1120px; margin: 28px auto; padding: 0 20px; }
        .card {
            background: #fff; border: 1px solid #e2e8f0; border-radius: 12px;
            padding: 24px 28px; margin-bottom: 24px; box-shadow: 0 4px 16px rgba(15,23,42,0.04);
        }
        .card h3 { margin: 0 0 16px 0; font-size: 17px; border-bottom: 1px solid #f1f5f9; padding-bottom: 10px; }
        .form-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 14px; margin-bottom: 16px; }
        .form-group { display: flex; flex-direction: column; gap: 6px; }
        .form-group label { font-size: 12px; font-weight: 700; color: #475569; text-transform: uppercase; }
        .input-control { width: 100%; padding: 10px 12px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 14px; background: #f8fafc; }
        .input-control:focus { outline: none; background: #fff; border-color: #2563eb; }
        .btn-primary { padding: 10px 16px; border: none; border-radius: 7px; font-size: 13px; font-weight: 600; cursor: pointer; background: #2563eb; color: #fff; }
        .btn-primary:hover { background: #1d4ed8; }
        .alert { display: block; margin-top: 12px; font-size: 13px; font-weight: 600; }
        .alert-error { color: #dc2626; }
        .alert-success { color: #15803d; }
        .grid-table { width: 100%; border-collapse: collapse; font-size: 14px; margin-top: 12px; }
        .grid-table th, .grid-table td { padding: 11px 12px; border-bottom: 1px solid #e2e8f0; text-align: left; }
        .grid-table th { background: #f8fafc; color: #475569; font-size: 12px; text-transform: uppercase; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="topbar">
            <div class="brand">Enrollment System &mdash; Teacher</div>
            <div class="user-meta">
                <asp:Label ID="lblWelcome" runat="server" />
                <asp:LinkButton ID="lnkLogout" runat="server" CssClass="logout-link" OnClick="lnkLogout_Click">Logout</asp:LinkButton>
            </div>
        </div>

        <div class="container">
            <!-- 1. MY CLASS SCHEDULE -->
            <div class="card">
                <h3>1. My Class Schedule</h3>
                <asp:GridView ID="gvMySchedules" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None" EmptyDataText="No classes assigned to you yet.">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Code" />
                        <asp:BoundField DataField="course_title" HeaderText="Course Title" />
                        <asp:BoundField DataField="schedule_time" HeaderText="Schedule" />
                        <asp:BoundField DataField="room" HeaderText="Room" />
                        <asp:BoundField DataField="units" HeaderText="Units" />
                        <asp:BoundField DataField="enrolled_count" HeaderText="Enrolled Students" />
                    </Columns>
                </asp:GridView>
            </div>

            <!-- 2. GIVE ACTIVITIES TO CLASS -->
            <div class="card">
                <h3>2. Give Activity to Class</h3>
                <div class="form-grid">
                    <div class="form-group">
                        <label>Select Class</label>
                        <asp:DropDownList ID="ddlActivityClass" runat="server" CssClass="input-control" />
                    </div>
                    <div class="form-group">
                        <label>Activity Title</label>
                        <asp:TextBox ID="txtActTitle" runat="server" CssClass="input-control" placeholder="e.g., Lab Exercise 1" />
                    </div>
                    <div class="form-group">
                        <label>Due Date</label>
                        <asp:TextBox ID="txtDueDate" runat="server" TextMode="Date" CssClass="input-control" />
                    </div>
                    <div class="form-group">
                        <label>Max Score</label>
                        <asp:TextBox ID="txtMaxScore" runat="server" TextMode="Number" CssClass="input-control" Text="100" />
                    </div>
                </div>
                <div class="form-group" style="margin-bottom:14px;">
                    <label>Instructions / Description</label>
                    <asp:TextBox ID="txtActDesc" runat="server" CssClass="input-control" placeholder="Activity details for students" />
                </div>
                <asp:Button ID="btnPostActivity" runat="server" Text="Post Activity" CssClass="btn-primary" OnClick="btnPostActivity_Click" />
                <asp:Label ID="lblActMsg" runat="server" CssClass="alert" />

                <asp:GridView ID="gvActivities" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Course" />
                        <asp:BoundField DataField="title" HeaderText="Activity" />
                        <asp:BoundField DataField="description" HeaderText="Description" />
                        <asp:BoundField DataField="due_date" HeaderText="Due Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="max_score" HeaderText="Max Score" />
                    </Columns>
                </asp:GridView>
            </div>

            <!-- 3. INPUT / UPDATE STUDENT GRADES -->
            <div class="card">
                <h3>3. Input Student Grades</h3>
                <div class="form-grid">
                    <div class="form-group">
                        <label>Select Class</label>
                        <asp:DropDownList ID="ddlGradeClass" runat="server" CssClass="input-control" AutoPostBack="true" OnSelectedIndexChanged="ddlGradeClass_SelectedIndexChanged" />
                    </div>
                    <div class="form-group">
                        <label>Enrolled Student</label>
                        <asp:DropDownList ID="ddlClassStudents" runat="server" CssClass="input-control" />
                    </div>
                    <div class="form-group">
                        <label>Midterm Grade</label>
                        <asp:TextBox ID="txtMidterm" runat="server" CssClass="input-control" placeholder="e.g., 1.50" />
                    </div>
                    <div class="form-group">
                        <label>Final Grade</label>
                        <asp:TextBox ID="txtFinal" runat="server" CssClass="input-control" placeholder="e.g., 1.25" />
                    </div>
                    <div class="form-group">
                        <label>Remarks</label>
                        <asp:DropDownList ID="ddlRemarks" runat="server" CssClass="input-control">
                            <asp:ListItem Value="Passed">Passed</asp:ListItem>
                            <asp:ListItem Value="Failed">Failed</asp:ListItem>
                            <asp:ListItem Value="Incomplete">Incomplete</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <asp:Button ID="btnSaveGrade" runat="server" Text="Save Student Grade" CssClass="btn-primary" OnClick="btnSaveGrade_Click" />
                <asp:Label ID="lblGradeMsg" runat="server" CssClass="alert" />

                <asp:GridView ID="gvClassGrades" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Course" />
                        <asp:BoundField DataField="student_name" HeaderText="Student" />
                        <asp:BoundField DataField="midterm" HeaderText="Midterm" />
                        <asp:BoundField DataField="final_grade" HeaderText="Final" />
                        <asp:BoundField DataField="remarks" HeaderText="Remarks" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>s