<%@ Page Title="HOD Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="HODDashboard.aspx.cs" Inherits="SmartCampusSystem.Dashboards.HODDashboard" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-end mb-3">
        <a href="~/Dashboards/ManageDepartment.aspx" runat="server" class="btn btn-outline-primary btn-sm">Manage Students &amp; Faculty</a>
    </div>
    <div class="row g-3 mb-4">
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Awaiting HOD Approval</small><h3><asp:Literal ID="litPending" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Dept Submitted</small><h3><asp:Literal ID="litSubmitted" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Dept In Review</small><h3><asp:Literal ID="litInReview" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Dept Resolved</small><h3><asp:Literal ID="litResolved" runat="server" /></h3></div></div>
    </div>

    <div class="card p-3">
        <h5 class="mb-3">Department Complaints - All Stages</h5>
        <p class="text-muted small">Every complaint from your department, from submission through resolution.</p>
        <asp:GridView ID="gvComplaints" runat="server" CssClass="table table-hover" AutoGenerateColumns="false"
            DataKeyNames="ComplaintId" EmptyDataText="No complaints from your department yet.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="SubmittedByName" HeaderText="Student" />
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
