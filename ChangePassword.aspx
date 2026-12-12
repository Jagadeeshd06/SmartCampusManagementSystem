<%@ Page Title="Change Password" Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="SmartCampusSystem.ChangePassword" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Change Password</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.2.3/css/bootstrap.min.css" />
    <link rel="manifest" href="/manifest.json" />
    <link rel="apple-touch-icon" href="/Images/icons/icon-192.png" />
    <meta name="theme-color" content="#3D5A80" />
    <script src="/Scripts/pwa.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="max-width:420px; margin-top:80px;">
            <h3 class="mb-4">Set a New Password</h3>
            <asp:Literal ID="litMessage" runat="server" />
            <div class="mb-3">
                <label>New Password</label>
                <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewPassword" ErrorMessage="Required" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label>Confirm Password</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" />
                <asp:CompareValidator runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword"
                    ErrorMessage="Passwords do not match" CssClass="text-danger" Display="Dynamic" />
            </div>
            <asp:Button ID="btnSubmit" runat="server" Text="Update Password" CssClass="btn btn-primary w-100" OnClick="btnSubmit_Click" />
        </div>
    </form>
</body>
</html>
