<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Enroll.aspx.cs" Inherits="Enrollment.Enroll" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Enrollment - Transaction</title>
    <style>
        * { box-sizing: border-box; }
        body {
            margin: 0;
            font-family: "Segoe UI", Roboto, Arial, sans-serif;
            background-color: #f1f5f9;
            color: #0f172a;
        }
        .topbar {
            background-color: #0f172a;
            color: #ffffff;
            padding: 15px 32px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 2px 8px rgba(15, 23, 42, 0.18);
        }
        .brand {
            font-size: 18px;
            font-weight: 700;
            letter-spacing: 0.3px;
        }
        .nav-links {
            display: flex;
            gap: 12px;
            align-items: center;
        }
        .nav-links a {
            color: #cbd5e1;
            text-decoration: none;
            font-size: 14px;
            font-weight: 500;
            padding: 8px 14px;
            border-radius: 6px;
            transition: all 0.15s ease;
        }
        .nav-links a:hover,
        .nav-links a.active {
            background-color: #1e293b;
            color: #ffffff;
        }
        .nav-links a.logout-link {
            color: #fca5a5;
        }
        .nav-links a.logout-link:hover {
            background-color: #7f1d1d;
            color: #ffffff;
        }
        .page-container {
            max-width: 1080px;
            margin: 30px auto;
            padding: 0 20px;
        }
        .page-header {
            margin-bottom: 20px;
        }
        .page-header h1 {
            margin: 0 0 4px 0;
            font-size: 24px;
            color: #0f172a;
        }
        .page-header p {
            margin: 0;
            font-size: 14px;
            color: #64748b;
        }
        .card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 24px 28px;
            margin-bottom: 24px;
            box-shadow: 0 4px 16px rgba(15, 23, 42, 0.04);
        }
        .card h3 {
            margin: 0 0 18px 0;
            font-size: 17px;
            color: #0f172a;
            border-bottom: 1px solid #f1f5f9;
            padding-bottom: 12px;
        }
        .form-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
            gap: 18px;
            margin-bottom: 18px;
        }
        .form-group {
            display: flex;
            flex-direction: column;
            gap: 6px;
        }
        .form-group label {
            font-size: 13px;
            font-weight: 600;
            color: #334155;
        }
        .input-control {
            width: 100%;
            padding: 10px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            background-color: #f8fafc;
        }
        .input-control:focus {
            outline: none;
            background-color: #ffffff;
            border-color: #2563eb;
            box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.14);
        }
        .btn-primary {
            padding: 10px 18px;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            background-color: #2563eb;
            color: #ffffff;
            transition: background-color 0.15s ease;
        }
        .btn-primary:hover {
            background-color: #1d4ed8;
        }
        .alert {
            display: block;
            margin-top: 14px;
            font-size: 13px;
            font-weight: 600;
        }
        .alert-error { color: #dc2626; }
        .alert-success { color: #15803d; }
        .grid-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }
        .grid-table th,
        .grid-table td {
            padding: 12px 14px;
            border-bottom: 1px solid #e2e8f0;
            text-align: left;
        }
        .grid-table th {
            background-color: #f8fafc;
            color: #475569;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            font-weight: 700;
        }
        .grid-table tr:hover td {
            background-color: #f8fafc;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="topbar">
            <div class="brand">Enrollment System</div>
            <div class="nav-links">
                <a href="Courses.aspx">Courses (CRUD)</a>
                <a href="Enroll.aspx" class="active">Enrollment Transaction</a>
                <asp:LinkButton ID="lnkLogout" runat="server" CssClass="logout-link" OnClick="lnkLogout_Click">Logout</asp:LinkButton>
            </div>
        </div>

        <div class="page-container">
            <div class="page-header">
                <h1>Course Enrollment Transaction</h1>
                <p>Assign a student to a course and automatically update available seat counts</p>
            </div>

            <div class="card">
                <h3>New Enrollment (Student &amp; Course)</h3>

                <div class="form-grid">
                    <div class="form-group">
                        <label>Student (Actor 1)</label>
                        <asp:DropDownList ID="ddlStudents" runat="server" CssClass="input-control" />
                    </div>
                    <div class="form-group">
                        <label>Course (Actor 2)</label>
                        <asp:DropDownList ID="ddlCourses" runat="server" CssClass="input-control" />
                    </div>
                </div>

                <asp:Button ID="btnEnroll" runat="server" Text="Confirm Enrollment" CssClass="btn-primary" OnClick="btnEnroll_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="alert" />
            </div>

            <div class="card">
                <h3>Enrollment Records</h3>
                <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="false"
                    CssClass="grid-table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="id" HeaderText="ID" />
                        <asp:BoundField DataField="student_name" HeaderText="Student" />
                        <asp:BoundField DataField="course_info" HeaderText="Course" />
                        <asp:BoundField DataField="enrolled_at" HeaderText="Enrolled At" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>s