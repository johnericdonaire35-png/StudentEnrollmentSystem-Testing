<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Enrollment.Register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Enrollment - Register</title>
    <style>
        * { box-sizing: border-box; }
        body {
            margin: 0; font-family: "Segoe UI", Roboto, Arial, sans-serif;
            background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
            min-height: 100vh; display: flex; justify-content: center; align-items: center; padding: 24px;
        }
        .auth-card {
            width: 100%; max-width: 420px; background: #fff; border-radius: 12px;
            padding: 36px; box-shadow: 0 20px 40px rgba(0,0,0,0.25);
        }
        .badge {
            display: inline-block; background: #eff6ff; color: #2563eb; font-size: 11px;
            font-weight: 700; letter-spacing: 0.8px; text-transform: uppercase;
            padding: 4px 10px; border-radius: 999px; margin-bottom: 10px;
        }
        h2 { margin: 0 0 6px 0; font-size: 24px; color: #0f172a; }
        .subtitle { margin: 0 0 22px 0; font-size: 13px; color: #64748b; }
        .form-group { display: flex; flex-direction: column; gap: 6px; margin-bottom: 15px; }
        .form-group label { font-size: 13px; font-weight: 600; color: #334155; }
        .input-control {
            width: 100%; padding: 11px 13px; border: 1px solid #cbd5e1; border-radius: 8px;
            font-size: 14px; background: #f8fafc;
        }
        .input-control:focus { outline: none; background: #fff; border-color: #2563eb; box-shadow: 0 0 0 3px rgba(37,99,235,0.15); }
        .btn-primary {
            width: 100%; padding: 12px; border: none; border-radius: 8px; font-size: 14px;
            font-weight: 600; cursor: pointer; background: #2563eb; color: #fff; margin-top: 4px;
        }
        .btn-primary:hover { background: #1d4ed8; }
        .alert { display: block; margin-top: 14px; font-size: 13px; font-weight: 600; text-align: center; }
        .alert-error { color: #dc2626; }
        .alert-success { color: #15803d; }
        .footer { margin-top: 20px; padding-top: 16px; border-top: 1px solid #e2e8f0; text-align: center; font-size: 13px; color: #64748b; }
        .footer a { color: #2563eb; text-decoration: none; font-weight: 600; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-card">
            <span class="badge">Enrollment Portal</span>
            <h2>Create Account</h2>
            <p class="subtitle">Register a new portal account</p>

            <div class="form-group">
                <label>Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="input-control" placeholder="e.g., Juan Dela Cruz" required="required" />
            </div>
            <div class="form-group">
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="input-control" placeholder="Choose a username" required="required" />
            </div>
            <div class="form-group">
                <label>Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="input-control" placeholder="Create a password" required="required" />
            </div>
            <div class="form-group">
                <label>Role</label>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="input-control">
                    <asp:ListItem Value="Student">Student</asp:ListItem>
                    <asp:ListItem Value="Teacher">Teacher</asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn-primary" OnClick="btnRegister_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="alert" />

            <div class="footer">Already have an account? <a href="Login.aspx">Sign in</a></div>
        </div>
    </form>
</body>
</html>