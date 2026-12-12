<%@ Page Title="Principal Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="PrincipalDashboard.aspx.cs" Inherits="SmartCampusSystem.Dashboards.PrincipalDashboard" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="row g-3 mb-4">
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">Awaiting Final Approval</small><h3><asp:Literal ID="litPending" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">College-wide Submitted</small><h3><asp:Literal ID="litSubmitted" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">College-wide In Review</small><h3><asp:Literal ID="litInReview" runat="server" /></h3></div></div>
        <div class="col-md-3"><div class="card p-3"><small class="text-muted">College-wide Resolved</small><h3><asp:Literal ID="litResolved" runat="server" /></h3></div></div>
    </div>

    <div class="card p-3">
        <h5 class="mb-3">College-wide Complaint Monitoring</h5>
        <p class="text-muted small">Every complaint across every department, from submission through resolution.</p>
        <asp:GridView ID="gvComplaints" runat="server" CssClass="table table-hover" AutoGenerateColumns="false"
            DataKeyNames="ComplaintId" EmptyDataText="No complaints yet.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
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
