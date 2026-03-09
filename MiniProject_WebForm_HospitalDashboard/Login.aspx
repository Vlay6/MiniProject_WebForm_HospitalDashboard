<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MiniProject_WebForm_HospitalDashboard.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>DHS Dashboard - Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { 
            background: linear-gradient(rgba(44, 62, 80, 0.7), rgba(44, 62, 80, 0.7)), url('Images/web.jpg');
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
            height: 100vh; 
            display: flex; 
            align-items: center; 
            justify-content: center; 
            margin: 0;
        }
        .login-card {
            background: white;
            padding: 40px;
            border-radius: 10px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
            width: 100%;
            max-width: 400px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <h2 class="text-center mb-4" style="color: #2c3e50; font-weight: bold;">DHS Secure Login</h2>
            
            <div class="mb-3">
                <label class="form-label fw-bold">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control form-control-lg" Required="true" placeholder="Enter username"></asp:TextBox>
            </div>
            
            <div class="mb-4">
                <label class="form-label fw-bold">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control form-control-lg" Required="true" placeholder="Enter password"></asp:TextBox>
            </div>
            
            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary btn-lg w-100" OnClick="btnLogin_Click" />
            
            <div class="text-center mt-3">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger fw-bold"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>