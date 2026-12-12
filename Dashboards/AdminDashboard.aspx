<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs" Inherits="SmartCampusSystem.Dashboards.AdminDashboard" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row g-3 mb-4">
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Total Users</small><h3><asp:Literal ID="litTotalUsers" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Awaiting Final Verification</small><h3><asp:Literal ID="litAwaitingVerification" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">In Review</small><h3><asp:Literal ID="litInReview" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Resolved</small><h3><asp:Literal ID="litResolved" runat="server" /></h3></div></div>
    </div>

    <div class="card p-3 mb-4">
        <h5 class="mb-3">Create Staff Account (Faculty / HOD / Principal / CE / Admin)</h5>
        <asp:Literal ID="litMessage" runat="server" />
        <div class="row g-2">
            <div class="col-md-3"><asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Full Name" /></div>
            <div class="col-md-3"><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" /></div>
            <div class="col-md-2">
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Department In-charge (Faculty)" Value="Faculty" />
                    <asp:ListItem Text="HOD" Value="HOD" />
                    <asp:ListItem Text="Principal" Value="Principal" />
                    <asp:ListItem Text="Chief Executor (CE)" Value="CE" />
                    <asp:ListItem Text="Admin" Value="Admin" />
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select"
                    DataTextField="DepartmentName" DataValueField="DepartmentId" AppendDataBoundItems="true">
                    <asp:ListItem Text="-- No Department (CE / Admin) --" Value="" />
                </asp:DropDownList>
            </div>
            <div class="col-md-2"><asp:Button ID="btnCreate" runat="server" Text="Create" CssClass="btn btn-primary w-100" OnClick="btnCreate_Click" /></div>
        </div>
        <small class="text-muted d-block mt-2">A temporary password is generated and the user must change it on first login.</small>
    </div>

    <div class="card p-3 mb-4">
        <h5 class="mb-3">All Users</h5>
        <asp:GridView ID="gvUsers" runat="server" CssClass="table table-sm" AutoGenerateColumns="false"
            DataKeyNames="UserId" EmptyDataText="No users yet.">
            <Columns>
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="RoleName" HeaderText="Role" />
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                <asp:BoundField DataField="IsActive" HeaderText="Active" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkToggleActive" runat="server"
                            Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>'
                            CssClass='<%# (bool)Eval("IsActive") ? "btn btn-sm btn-outline-danger" : "btn btn-sm btn-outline-success" %>'
                            CommandName="ToggleActive" CommandArgument='<%# Eval("UserId") %>' OnCommand="gvUsers_Command" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="card p-3">
        <h5 class="mb-3">College-wide Complaint Monitoring</h5>
        <p class="text-muted small">Admin has full visibility and final say - open any complaint at the "Admin" stage to click Verified / Completed once the Chief Executor's work proof checks out.</p>
        <asp:GridView ID="gvComplaints" runat="server" CssClass="table table-sm" AutoGenerateColumns="false"
            DataKeyNames="ComplaintId" EmptyDataText="No complaints yet.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="Stage" HeaderText="Current Stage" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Submitted" DataFormatString="{0:d MMM yyyy}" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <a class="btn btn-sm btn-outline-secondary" href='<%# "~/Complaints/ComplaintDetails.aspx?id=" + Eval("ComplaintId") + "#description" %>' runat="server">Show Description</a>
                        <a class="btn btn-sm btn-outline-secondary" href='<%# "~/Complaints/ComplaintDetails.aspx?id=" + Eval("ComplaintId") + "#tracking" %>' runat="server">Show Tracking</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
