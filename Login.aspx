<%@ Page Title="Login" Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SmartCampusSystem.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Smart Campus - Login</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.2.3/css/bootstrap.min.css" />
    <link rel="manifest" href="/manifest.json" />
    <link rel="apple-touch-icon" href="/Images/icons/icon-192.png" />
    <meta name="theme-color" content="#3D5A80" />
    <script src="/Scripts/pwa.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="max-width:420px; margin-top:80px;">
            <h3 class="mb-4">Smart Campus Login</h3>

            <div class="mb-3">
                <label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic" />
            </div>

            <div class="mb-3">
                <label>Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword"
                    ErrorMessage="Password is required" CssClass="text-danger" Display="Dynamic" />
            </div>

            <div class="mb-3">
                <label><asp:Literal ID="litCaptchaQuestion" runat="server" /></label>
                <asp:TextBox ID="txtCaptchaAnswer" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCaptchaAnswer"
                    ErrorMessage="Please answer the CAPTCHA" CssClass="text-danger" Display="Dynamic" />
            </div>

            <asp:Literal ID="litError" runat="server" />

            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary w-100"
                OnClick="btnLogin_Click" />

            <div class="mt-3 d-flex justify-content-between">
                <a href="ForgotPassword.aspx">Forgot password?</a>
                <a href="Register.aspx">Create student account</a>
            </div>
        </div>
    </form>
</body>
</html>
