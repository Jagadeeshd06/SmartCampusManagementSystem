<%@ Page Title="Forgot Password" Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="SmartCampusSystem.ForgotPassword" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Forgot Password</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.2.3/css/bootstrap.min.css" />
    <link rel="manifest" href="/manifest.json" />
    <link rel="apple-touch-icon" href="/Images/icons/icon-192.png" />
    <meta name="theme-color" content="#3D5A80" />
    <script src="/Scripts/pwa.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="max-width:420px; margin-top:80px;">
            <h3 class="mb-4">Reset Password</h3>
            <asp:Literal ID="litMessage" runat="server" />

            <asp:Panel ID="pnlEmail" runat="server">
                <div class="mb-3">
                    <label>Registered Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                </div>
                <asp:Button ID="btnSendOtp" runat="server" Text="Send OTP" CssClass="btn btn-primary w-100" OnClick="btnSendOtp_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlReset" runat="server" Visible="false">
                <div class="mb-3">
                    <label>OTP</label>
                    <asp:TextBox ID="txtOtp" runat="server" CssClass="form-control" />
                </div>
                <div class="mb-3">
                    <label>New Password</label>
                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" />
                </div>
                <asp:Button ID="btnReset" runat="server" Text="Reset Password" CssClass="btn btn-success w-100" OnClick="btnReset_Click" />
            </asp:Panel>
        </div>
    </form>
</body>
</html>
