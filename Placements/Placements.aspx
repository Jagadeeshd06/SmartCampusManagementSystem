<%@ Page Title="Placements" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Placements.aspx.cs" Inherits="SmartCampusSystem.Placements.Placements" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="mb-3">Placements</h4>

    <asp:Panel ID="pnlPostForm" runat="server" CssClass="card p-3 mb-4" Visible="false">
        <h5 class="mb-3">Post a New Placement Drive</h5>
        <asp:Literal ID="litMessage" runat="server" />
        <div class="row g-2 mb-2">
            <div class="col-md-4"><asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" placeholder="Company Name" /></div>
            <div class="col-md-4"><asp:TextBox ID="txtRole" runat="server" CssClass="form-control" placeholder="Role / Position" /></div>
            <div class="col-md-4"><asp:TextBox ID="txtPackage" runat="server" CssClass="form-control" placeholder="Package (e.g. 6 LPA)" /></div>
        </div>
        <div class="row g-2 mb-2">
            <div class="col-md-6"><asp:TextBox ID="txtEligibility" runat="server" CssClass="form-control" placeholder="Eligibility criteria" /></div>
            <div class="col-md-3"><asp:TextBox ID="txtDriveDate" runat="server" CssClass="form-control" TextMode="Date" /></div>
            <div class="col-md-3"><asp:Button ID="btnPost" runat="server" Text="Post Drive" CssClass="btn btn-primary w-100" OnClick="btnPost_Click" /></div>
        </div>
        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Additional details" />
    </asp:Panel>

    <asp:GridView ID="gvPlacements" runat="server" CssClass="table table-hover" AutoGenerateColumns="false"
        DataKeyNames="PlacementId" EmptyDataText="No placement drives posted yet.">
        <Columns>
            <asp:BoundField DataField="CompanyName" HeaderText="Company" />
            <asp:BoundField DataField="RoleTitle" HeaderText="Role" />
            <asp:BoundField DataField="PackageDetails" HeaderText="Package" />
            <asp:BoundField DataField="EligibilityCriteria" HeaderText="Eligibility" />
            <asp:BoundField DataField="DriveDate" HeaderText="Drive Date" DataFormatString="{0:d MMM yyyy}" />
            <asp:BoundField DataField="Description" HeaderText="Details" />
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkDeactivate" runat="server" Text="Remove" CssClass="btn btn-sm btn-outline-danger"
                        Visible="false" CommandName="Deactivate" CommandArgument='<%# Eval("PlacementId") %>' OnCommand="gv_Command" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
