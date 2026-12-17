<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Enrollment.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Enrollment - Login</title>
    <style>
        * { box-sizing: border-box; }
        body {
            margin: 0;
            font-family: "Segoe UI", Roboto, Arial, sans-serif;
            background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
            color: #0f172a;
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 24px;
        }
        .auth-card {
            width: 100%;
            max-width: 400px;
            background: #ffffff;
            border-radius: 12px;
            padding: 36px;
            box-shadow: 0 20px 40px rgba(0, 0, 0, 0.25);
        }
        .auth-badge {
            display: inline-block;
            background: #eff6ff;
            color: #2563eb;
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 0.8px;
            text-transform: uppercase;
            padding: 4px 10px;
            border-radius: 999px;
            margin-bottom: 10px;
        }
        .auth-card h2 {
            margin: 0 0 6px 0;
            font-size: 24px;
            color: #0f172a;
        }
        .auth-subtitle {
            margin: 0 0 24px 0;
            font-size: 13px;
            color: #64748b;
        }
        .form-group {
            display: flex;
            flex-direction: column;
            gap: 6px;
            margin-bottom: 16px;
        }
        .form-group label {
            font-size: 13px;
            font-weight: 600;
            color: #334155;
        }
        .input-control {
            width: 100%;
            padding: 11px 13px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            background-color: #f8fafc;
            transition: all 0.15s ease;
        }
        .input-control:focus {
            outline: none;
            background-color: #ffffff;
            border-color: #2563eb;
            box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.15);
        }
        .btn-primary {
            width: 100%;
            padding: 12px;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            background-color: #2563eb;
            color: #ffffff;
            margin-top: 4px;
            transition: background-color 0.15s ease;
        }
        .btn-primary:hover {
            background-color: #1d4ed8;
        }
        .alert-error {
            display: block;
            margin-top: 14px;
            font-size: 13px;
            font-weight: 500;
            text-align: center;
            color: #dc2626;
        }
        .auth-footer {
            margin-top: 20px;
            padding-top: 16px;
            border-top: 1px solid #e2e8f0;
            text-align: center;
            font-size: 13px;
            color: #64748b;
        }
        .auth-footer a {
            color: #2563eb;
            text-decoration: none;
            font-weight: 600;
        }
        .auth-footer a:hover { text-decoration: underline; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-card">
            <span class="auth-badge">Academic System</span>
            <h2>Enrollment Portal</h2>
            <p class="auth-subtitle">Sign in to manage courses and enrollments</p>

            <div class="form-group">
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="input-control" placeholder="Enter your username" required="required" />
            </div>

            <div class="form-group">
                <label>Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="input-control" placeholder="Enter your password" required="required" />
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn-primary" OnClick="btnLogin_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="alert-error" />

            <div class="auth-footer">
                New user? <a href="Register.aspx">Create an account</a>
            </div>
        </div>
    </form>
</body>
</html>