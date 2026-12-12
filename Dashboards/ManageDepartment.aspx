<%@ Page Title="Manage Department" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ManageDepartment.aspx.cs" Inherits="SmartCampusSystem.Dashboards.ManageDepartment" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-3">Manage Department</h4>
    <asp:Literal ID="litMessage" runat="server" />

    <div class="card p-3 mb-4">
        <h5 class="mb-3">Students</h5>
        <p class="text-muted small">Update attendance % and CGPA — these show on each student's own dashboard.</p>
        <asp:GridView ID="gvStudents" runat="server" CssClass="table table-hover" AutoGenerateColumns="false"
            DataKeyNames="StudentId" OnRowEditing="gvStudents_RowEditing" OnRowCancelingEdit="gvStudents_RowCancelingEdit"
            OnRowUpdating="gvStudents_RowUpdating" EmptyDataText="No students in your department yet.">
            <Columns>
                <asp:BoundField DataField="RollNumber" HeaderText="Roll Number" ReadOnly="true" />
                <asp:BoundField DataField="FullName" HeaderText="Name" ReadOnly="true" />
                <asp:BoundField DataField="Year" HeaderText="Year" ReadOnly="true" />
                <asp:TemplateField HeaderText="Attendance %">
                    <ItemTemplate><%# Eval("AttendancePct") ?? "-" %></ItemTemplate>
                    <EditItemTemplate><asp:TextBox ID="txtAttendance" runat="server" CssClass="form-control form-control-sm" Text='<%# Eval("AttendancePct") %>' /></EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CGPA">
                    <ItemTemplate><%# Eval("CGPA") ?? "-" %></ItemTemplate>
                    <EditItemTemplate><asp:TextBox ID="txtCgpa" runat="server" CssClass="form-control form-control-sm" Text='<%# Eval("CGPA") %>' /></EditItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ShowEditButton="true" ButtonType="Button"
                    ControlStyle-CssClass="btn btn-sm btn-outline-secondary" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="card p-3">
        <h5 class="mb-3">Faculty in Your Department</h5>
        <asp:GridView ID="gvFaculty" runat="server" CssClass="table table-sm" AutoGenerateColumns="false" EmptyDataText="No other faculty in your department yet.">
            <Columns>
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="RoleName" HeaderText="Role" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
