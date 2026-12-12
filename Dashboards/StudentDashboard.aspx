<%@ Page Title="Student Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="StudentDashboard.aspx.cs" Inherits="SmartCampusSystem.Dashboards.StudentDashboard" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row g-3 mb-4">
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Attendance</small><h3><asp:Literal ID="litAttendance" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">CGPA</small><h3><asp:Literal ID="litCgpa" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Open Complaints</small><h3><asp:Literal ID="litOpenComplaints" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Resolved</small><h3><asp:Literal ID="litResolved" runat="server" /></h3></div></div>
    </div>

    <div class="card p-3 mb-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 class="mb-0">My Complaints</h5>
            <a href="~/Complaints/NewComplaint.aspx" runat="server" class="btn btn-primary btn-sm">+ New Complaint</a>
        </div>
        <asp:GridView ID="gvComplaints" runat="server" CssClass="table table-hover" AutoGenerateColumns="false"
            DataKeyNames="ComplaintId" EmptyDataText="No complaints submitted yet.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="Stage" HeaderText="Current Stage" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Submitted" DataFormatString="{0:d MMM yyyy}" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <a class="btn btn-sm btn-outline-secondary" href='<%# "~/Complaints/ComplaintDetails.aspx?id=" + Eval("ComplaintId") + "#description" %>' runat="server">Show Description</a>
                        <a class="btn btn-sm btn-outline-secondary" href='<%# "~/Complaints/ComplaintDetails.aspx?id=" + Eval("ComplaintId") + "#tracking" %>' runat="server">Show Tracking</a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Rate">
                    <ItemTemplate>
                        <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-select form-select-sm"
                            Visible='<%# Eval("Status").ToString() == "Resolved" && Eval("Rating") == DBNull.Value %>'>
                            <asp:ListItem Text="Rate..." Value="" />
                            <asp:ListItem Text="1" Value="1" /><asp:ListItem Text="2" Value="2" />
                            <asp:ListItem Text="3" Value="3" /><asp:ListItem Text="4" Value="4" />
                            <asp:ListItem Text="5" Value="5" />
                        </asp:DropDownList>
                        <asp:LinkButton ID="lnkRate" runat="server" Text="Submit"
                            Visible='<%# Eval("Status").ToString() == "Resolved" && Eval("Rating") == DBNull.Value %>'
                            CommandName="Rate" CommandArgument='<%# Eval("ComplaintId") %>' OnCommand="lnkRate_Command"
                            CssClass="btn btn-sm btn-outline-secondary" />
                        <asp:Literal runat="server" Text='<%# Eval("Rating") != DBNull.Value ? Eval("Rating") + " / 5" : "" %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="card p-3">
        <h5>Notifications</h5>
        <asp:Repeater ID="rptNotifications" runat="server">
            <ItemTemplate>
                <div class="border-bottom py-2"><%# Server.HtmlEncode(Convert.ToString(Eval("Message"))) %>
                    <small class="text-muted d-block"><%# Eval("CreatedAt", "{0:d MMM, h:mm tt}") %></small>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
