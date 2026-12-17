<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Student.aspx.cs" Inherits="Enrollment.Student" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Enrollment - Student Portal</title>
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
        .container { max-width: 1100px; margin: 28px auto; padding: 0 20px; }
        .card {
            background: #fff; border: 1px solid #e2e8f0; border-radius: 12px;
            padding: 24px 28px; margin-bottom: 24px; box-shadow: 0 4px 16px rgba(15,23,42,0.04);
        }
        .card-header { display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #f1f5f9; padding-bottom: 10px; margin-bottom: 16px; }
        .card-header h3 { margin: 0; font-size: 17px; }
        .units-badge { background: #eff6ff; color: #2563eb; font-size: 13px; font-weight: 700; padding: 5px 12px; border-radius: 999px; }
        .grid-table { width: 100%; border-collapse: collapse; font-size: 14px; }
        .grid-table th, .grid-table td { padding: 11px 12px; border-bottom: 1px solid #e2e8f0; text-align: left; }
        .grid-table th { background: #f8fafc; color: #475569; font-size: 12px; text-transform: uppercase; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="topbar">
            <div class="brand">Enrollment System &mdash; Student</div>
            <div class="user-meta">
                <asp:Label ID="lblWelcome" runat="server" />
                <asp:LinkButton ID="lnkLogout" runat="server" CssClass="logout-link" OnClick="lnkLogout_Click">Logout</asp:LinkButton>
            </div>
        </div>

        <div class="container">
            <!-- 1. STUDY LOAD -->
            <div class="card">
                <div class="card-header">
                    <h3>1. My Study Load</h3>
                    <asp:Label ID="lblTotalUnits" runat="server" CssClass="units-badge" />
                </div>
                <asp:GridView ID="gvStudyLoad" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None" EmptyDataText="No enrolled subjects yet.">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Code" />
                        <asp:BoundField DataField="course_title" HeaderText="Course Title" />
                        <asp:BoundField DataField="units" HeaderText="Units" />
                        <asp:BoundField DataField="schedule_time" HeaderText="Schedule" />
                        <asp:BoundField DataField="room" HeaderText="Room" />
                        <asp:BoundField DataField="teacher_name" HeaderText="Instructor" />
                    </Columns>
                </asp:GridView>
            </div>

            <!-- 2. ACTIVITIES FROM TEACHERS -->
            <div class="card">
                <div class="card-header">
                    <h3>2. Class Activities</h3>
                </div>
                <asp:GridView ID="gvActivities" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None" EmptyDataText="No activities posted yet.">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Subject" />
                        <asp:BoundField DataField="title" HeaderText="Activity Title" />
                        <asp:BoundField DataField="description" HeaderText="Instructions" />
                        <asp:BoundField DataField="due_date" HeaderText="Due Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="max_score" HeaderText="Max Score" />
                        <asp:BoundField DataField="teacher_name" HeaderText="Teacher" />
                    </Columns>
                </asp:GridView>
            </div>

            <!-- 3. GRADES INPUT BY TEACHERS -->
            <div class="card">
                <div class="card-header">
                    <h3>3. My Grades</h3>
                </div>
                <asp:GridView ID="gvGrades" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None" EmptyDataText="No grades recorded yet.">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Code" />
                        <asp:BoundField DataField="course_title" HeaderText="Course Title" />
                        <asp:BoundField DataField="midterm" HeaderText="Midterm" />
                        <asp:BoundField DataField="final_grade" HeaderText="Final Grade" />
                        <asp:BoundField DataField="remarks" HeaderText="Remarks" />
                        <asp:BoundField DataField="teacher_name" HeaderText="Instructor" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html> 