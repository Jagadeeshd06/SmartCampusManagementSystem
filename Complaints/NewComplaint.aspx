<%@ Page Title="New Complaint" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="NewComplaint.aspx.cs" Inherits="SmartCampusSystem.Complaints.NewComplaint" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="card p-4" style="max-width:600px;">
        <h4 class="mb-3">Report a Campus Issue</h4>
        <asp:Literal ID="litMessage" runat="server" />

        <div class="mb-3">
            <label>Category</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"
                DataTextField="CategoryName" DataValueField="CategoryId" />
        </div>
        <div class="mb-3">
            <label>Title</label>
            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ErrorMessage="Required" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="mb-3">
            <label>Description</label>
            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
        </div>
        <div class="row mb-3">
            <div class="col"><label>Building</label><asp:TextBox ID="txtBuilding" runat="server" CssClass="form-control" /></div>
            <div class="col"><label>Room</label><asp:TextBox ID="txtRoom" runat="server" CssClass="form-control" /></div>
        </div>
        <div class="mb-3">
            <label>Priority</label>
            <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                <asp:ListItem Text="Low" Value="Low" />
                <asp:ListItem Text="Medium" Value="Medium" Selected="True" />
                <asp:ListItem Text="High" Value="High" />
            </asp:DropDownList>
        </div>
        <div class="mb-3">
            <label>Photo (optional)</label>
            <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control" />
        </div>

        <asp:Button ID="btnSubmit" runat="server" Text="Submit Complaint" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
        <a href="~/Dashboards/StudentDashboard.aspx" runat="server" class="btn btn-link">Cancel</a>
    </div>
</asp:Content>
