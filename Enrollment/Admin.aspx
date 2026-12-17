l<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="Enrollment.Admin" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Enrollment - Admin Dashboard</title>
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
        .container { max-width: 1140px; margin: 28px auto; padding: 0 20px; }
        .card {
            background: #fff; border: 1px solid #e2e8f0; border-radius: 12px;
            padding: 24px 28px; margin-bottom: 24px; box-shadow: 0 4px 16px rgba(15,23,42,0.04);
        }
        .card h3 { margin: 0 0 16px 0; font-size: 17px; border-bottom: 1px solid #f1f5f9; padding-bottom: 10px; }
        .form-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 14px; margin-bottom: 16px; }
        .form-group { display: flex; flex-direction: column; gap: 6px; }
        .form-group label { font-size: 12px; font-weight: 700; color: #475569; text-transform: uppercase; }
        .input-control { width: 100%; padding: 10px 12px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 14px; background: #f8fafc; }
        .input-control:focus { outline: none; background: #fff; border-color: #2563eb; }
        .btn { padding: 9px 16px; border: none; border-radius: 7px; font-size: 13px; font-weight: 600; cursor: pointer; text-decoration: none; display: inline-block; }
        .btn-primary { background: #2563eb; color: #fff; }
        .btn-primary:hover { background: #1d4ed8; }
        .btn-secondary { background: #e2e8f0; color: #1e293b; }
        .btn-danger { background: #dc2626; color: #fff; margin-left: 6px; }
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
            <div class="brand">Enrollment System &mdash; Admin</div>
            <div class="user-meta">
                <asp:Label ID="lblWelcome" runat="server" />
                <asp:LinkButton ID="lnkLogout" runat="server" CssClass="logout-link" OnClick="lnkLogout_Click">Logout</asp:LinkButton>
            </div>
        </div>

        <div class="container">
            <!-- 1. CREATE ACCOUNT -->
            <div class="card">
                <h3>1. Create User Account (Teacher / Student / Admin)</h3>
                <div class="form-grid">
                    <div class="form-group">
                        <label>Full Name</label>
                        <asp:TextBox ID="txtUserFullName" runat="server" CssClass="input-control" placeholder="Full Name" />
                    </div>
                    <div class="form-group">
                        <label>Username</label>
                        <asp:TextBox ID="txtUserUsername" runat="server" CssClass="input-control" placeholder="Username" />
                    </div>
                    <div class="form-group">
                        <label>Password</label>
                        <asp:TextBox ID="txtUserPassword" runat="server" TextMode="Password" CssClass="input-control" placeholder="Password" />
                    </div>
                    <div class="form-group">
                        <label>Role</label>
                        <asp:DropDownList ID="ddlUserRole" runat="server" CssClass="input-control">
                            <asp:ListItem Value="Student">Student</asp:ListItem>
                            <asp:ListItem Value="Teacher">Teacher</asp:ListItem>
                            <asp:ListItem Value="Admin">Admin</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <asp:Button ID="btnCreateAccount" runat="server" Text="Create Account" CssClass="btn btn-primary" OnClick="btnCreateAccount_Click" />
                <asp:Label ID="lblUserMsg" runat="server" CssClass="alert" />
            </div>

            <!-- 2. CLASS SCHEDULE CRUD (DATA ENTRY, DISPLAY, UPDATE, DELETE) -->
            <div class="card">
                <asp:HiddenField ID="hfScheduleId" runat="server" Value="0" />
                <h3><asp:Literal ID="litScheduleTitle" runat="server" Text="2. Organize Class Schedule & Assign Teacher (Add / Update / Delete)" /></h3>
                <div class="form-grid">
                    <div class="form-group">
                        <label>Course Code</label>
                        <asp:TextBox ID="txtCourseCode" runat="server" CssClass="input-control" placeholder="e.g., IT-ELDNET1" />
                    </div>
                    <div class="form-group">
                        <label>Course Title</label>
                        <asp:TextBox ID="txtCourseTitle" runat="server" CssClass="input-control" placeholder="e.g., Enterprise Networking" />
                    </div>
                    <div class="form-group">
                        <label>Schedule Time</label>
                        <asp:TextBox ID="txtScheduleTime" runat="server" CssClass="input-control" placeholder="MWF 10:00 AM - 11:00 AM" />
                    </div>
                    <div class="form-group">
                        <label>Room</label>
                        <asp:TextBox ID="txtRoom" runat="server" CssClass="input-control" placeholder="Lab 302" />
                    </div>
                    <div class="form-group">
                        <label>Units</label>
                        <asp:TextBox ID="txtUnits" runat="server" TextMode="Number" CssClass="input-control" Text="3" />
                    </div>
                    <div class="form-group">
                        <label>Capacity</label>
                        <asp:TextBox ID="txtCapacity" runat="server" TextMode="Number" CssClass="input-control" Text="40" />
                    </div>
                    <div class="form-group">
                        <label>Assigned Teacher</label>
                        <asp:DropDownList ID="ddlTeachers" runat="server" CssClass="input-control" />
                    </div>
                </div>
                <asp:Button ID="btnSaveSchedule" runat="server" Text="Save Class Schedule" CssClass="btn btn-primary" OnClick="btnSaveSchedule_Click" />
                <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" CssClass="btn btn-secondary" Visible="false" OnClick="btnCancelEdit_Click" />
                <asp:Label ID="lblScheduleMsg" runat="server" CssClass="alert" />

                <asp:GridView ID="gvSchedules" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None" OnRowCommand="gvSchedules_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="course_code" HeaderText="Code" />
                        <asp:BoundField DataField="course_title" HeaderText="Course Title" />
                        <asp:BoundField DataField="schedule_time" HeaderText="Schedule" />
                        <asp:BoundField DataField="room" HeaderText="Room" />
                        <asp:BoundField DataField="teacher_name" HeaderText="Teacher" />
                        <asp:BoundField DataField="slots" HeaderText="Enrolled / Cap" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditSched" CommandArgument='<%# Eval("id") %>' CssClass="btn btn-secondary">Edit</asp:LinkButton>
                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteSched" CommandArgument='<%# Eval("id") %>' CssClass="btn btn-danger" OnClientClick="return confirm('Delete this class schedule?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <!-- 3. 2-ACTOR TRANSACTION: ASSIGN STUDENT TO CLASS SCHEDULE -->
            <div class="card">
                <h3>3. Enroll Student into Class Schedule (2-Actor Transaction)</h3>
                <div class="form-grid">
                    <div class="form-group">
                        <label>Student (Actor 1)</label>
                        <asp:DropDownList ID="ddlStudents" runat="server" CssClass="input-control" />
                    </div>
                    <div class="form-group">
                        <label>Class Schedule (Actor 2)</label>
                        <asp:DropDownList ID="ddlEnrollSchedule" runat="server" CssClass="input-control" />
                    </div>
                </div>
                <asp:Button ID="btnEnrollStudent" runat="server" Text="Enroll Student (Commit Transaction)" CssClass="btn btn-primary" OnClick="btnEnrollStudent_Click" />
                <asp:Label ID="lblEnrollMsg" runat="server" CssClass="alert" />

                <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="false" CssClass="grid-table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="student_name" HeaderText="Student" />
                        <asp:BoundField DataField="course_info" HeaderText="Class" />
                        <asp:BoundField DataField="schedule_time" HeaderText="Schedule" />
                        <asp:BoundField DataField="teacher_name" HeaderText="Teacher" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>