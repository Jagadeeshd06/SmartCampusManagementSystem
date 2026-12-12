<%@ Page Title="Chief Executor Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CEDashboard.aspx.cs" Inherits="SmartCampusSystem.Dashboards.CEDashboard" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row g-3 mb-4">
        <div class="col-md-4"><div class="card p-3"><small class="text-muted">Awaiting My Action</small><h3><asp:Literal ID="litPending" runat="server" /></h3></div></div>
        <div class="col-md-4"><div class="card p-3"><small class="text-muted">Closed This Month</small><h3><asp:Literal ID="litClosedMonth" runat="server" /></h3></div></div>
        <div class="col-md-4"><div class="card p-3"><small class="text-muted">College-wide Resolved</small><h3><asp:Literal ID="litResolved" runat="server" /></h3></div></div>
    </div>

    <div class="card p-3">
        <h5 class="mb-3">College-wide Complaints - All Stages</h5>
        <p class="text-muted small">Track the process end to end. Open a complaint at the "CE" stage to upload proof of completed work and give final operational approval before it goes to Admin for verification.</p>
        <asp:GridView ID="gvComplaints" runat="server" CssClass="table table-hover" AutoGenerateColumns="false"
            DataKeyNames="ComplaintId" EmptyDataText="No complaints yet.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                <asp:BoundField DataField="Priority" HeaderText="Priority" />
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
