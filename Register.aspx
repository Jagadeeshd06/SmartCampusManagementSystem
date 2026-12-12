<%@ Page Title="Register" Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SmartCampusSystem.Register" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Smart Campus - Register</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.2.3/css/bootstrap.min.css" />
    <link rel="manifest" href="/manifest.json" />
    <link rel="apple-touch-icon" href="/Images/icons/icon-192.png" />
    <meta name="theme-color" content="#3D5A80" />
    <script src="/Scripts/pwa.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="max-width:460px; margin-top:60px;">

            <asp:Panel ID="pnlForm" runat="server">
                <h3 class="mb-4">Student Registration</h3>
                <asp:Literal ID="litMessage" runat="server" />

                <div class="mb-3">
                    <label>Full Name</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ErrorMessage="Required" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="mb-3">
                    <label>Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Required" CssClass="text-danger" Display="Dynamic" />
                    <small class="text-muted">We'll send a verification code here before your account is created.</small>
                </div>
                <div class="mb-3">
                    <label>Roll Number</label>
                    <asp:TextBox ID="txtRollNumber" runat="server" CssClass="form-control" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRollNumber" ErrorMessage="Required" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="mb-3">
                    <label>Department</label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select" DataTextField="DepartmentName" DataValueField="DepartmentId" AppendDataBoundItems="true">
                        <asp:ListItem Text="-- Select Department --" Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlDepartment" InitialValue=""
                        ErrorMessage="Please select a department" CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="mb-3">
                    <label>Year</label>
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select">
                        <asp:ListItem Text="1" Value="1" />
                        <asp:ListItem Text="2" Value="2" />
                        <asp:ListItem Text="3" Value="3" />
                        <asp:ListItem Text="4" Value="4" />
                    </asp:DropDownList>
                </div>
                <div class="mb-3">
                    <label>Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Required" CssClass="text-danger" Display="Dynamic" />
                </div>

                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary w-100" OnClick="btnRegister_Click" />
                <div class="mt-3 text-center"><a href="Login.aspx">Back to login</a></div>
            </asp:Panel>

            <asp:Panel ID="pnlVerify" runat="server" Visible="false" CssClass="card p-4">
                <h4 class="mb-3 text-center">Email Verification</h4>
                <p class="text-muted text-center">We sent a 6-digit code to <asp:Literal ID="litVerifyEmail" runat="server" /></p>
                <asp:Literal ID="litVerifyMessage" runat="server" />
                <div class="mb-3">
                    <asp:TextBox ID="txtOtp" runat="server" CssClass="form-control text-center" placeholder="Enter OTP" />
                </div>
                <asp:Button ID="btnVerifyOtp" runat="server" Text="Verify OTP" CssClass="btn btn-primary w-100 mb-2" OnClick="btnVerifyOtp_Click" />
                <asp:LinkButton ID="lnkResendOtp" runat="server" Text="Resend code" CssClass="btn btn-link w-100" OnClick="lnkResendOtp_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="card p-4 text-center">
                <h4 class="mb-3">Email Verified</h4>
                <p>Your account has been created. You can log in now.</p>
                <a href="Login.aspx" class="btn btn-primary">Go to Login</a>
            </asp:Panel>

        </div>
    </form>
</body>
</html>
