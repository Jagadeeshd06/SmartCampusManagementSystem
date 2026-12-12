<%@ Page Title="Complaint Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ComplaintDetails.aspx.cs" Inherits="SmartCampusSystem.Complaints.ComplaintDetails" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-3">
        <a href="javascript:history.back()" class="btn btn-sm btn-outline-secondary">&larr; Back</a>
    </div>

    <div class="row g-3">
        <div class="col-lg-6">
            <div class="card p-3 mb-3" id="description">
                <h5 class="mb-3">Description</h5>
                <asp:Literal ID="litHeader" runat="server" />
                <hr />
                <asp:Literal ID="litDescription" runat="server" />
                <div class="mt-3">
                    <asp:Image ID="imgPhoto" runat="server" CssClass="img-fluid rounded border" Visible="false" />
                </div>
                <div class="mt-3" runat="server" id="workProofSection">
                    <asp:Literal ID="litWorkProofLabel" runat="server" Visible="false" />
                    <asp:Image ID="imgWorkProof" runat="server" CssClass="img-fluid rounded border mt-2" Visible="false" />
                </div>
            </div>

            <asp:Panel ID="pnlActions" runat="server" CssClass="card p-3">
                <h5 class="mb-3">Action</h5>
                <asp:Literal ID="litActionMessage" runat="server" />

                <!-- Faculty / HOD / Principal: advance or reject -->
                <asp:Panel ID="pnlAdvanceReject" runat="server" Visible="false">
                    <div class="mb-2">
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Remarks" />
                    </div>
                    <asp:Button ID="btnAdvance" runat="server" CssClass="btn btn-success btn-sm" OnClick="btnAdvance_Click" />
                    <asp:Button ID="btnReject" runat="server" Text="Reject" CssClass="btn btn-outline-danger btn-sm" OnClick="btnReject_Click" />
                </asp:Panel>

                <!-- CE: upload work proof + forward to Admin -->
                <asp:Panel ID="pnlCEUpload" runat="server" Visible="false">
                    <div class="mb-2">
                        <label>Photo of completed work</label>
                        <asp:FileUpload ID="fuWorkProof" runat="server" CssClass="form-control" />
                    </div>
                    <div class="mb-2">
                        <asp:TextBox ID="txtCERemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Work notes" />
                    </div>
                    <asp:Button ID="btnUploadAndForward" runat="server" Text="Upload Proof &amp; Forward to Admin"
                        CssClass="btn btn-success btn-sm" OnClick="btnUploadAndForward_Click" />
                </asp:Panel>

                <!-- Admin: final verification -->
                <asp:Panel ID="pnlAdminVerify" runat="server" Visible="false">
                    <div class="mb-2">
                        <asp:TextBox ID="txtAdminRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Verification notes" />
                    </div>
                    <asp:Button ID="btnVerifyComplete" runat="server" Text="Verified / Completed"
                        CssClass="btn btn-success btn-sm" OnClick="btnVerifyComplete_Click" />
                </asp:Panel>

                <!-- Student: rate once resolved -->
                <asp:Panel ID="pnlRate" runat="server" Visible="false">
                    <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-select form-select-sm d-inline-block w-auto">
                        <asp:ListItem Text="Rate..." Value="" />
                        <asp:ListItem Text="1" Value="1" /><asp:ListItem Text="2" Value="2" />
                        <asp:ListItem Text="3" Value="3" /><asp:ListItem Text="4" Value="4" />
                        <asp:ListItem Text="5" Value="5" />
                    </asp:DropDownList>
                    <asp:Button ID="btnRate" runat="server" Text="Submit Rating" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnRate_Click" />
                </asp:Panel>
            </asp:Panel>
        </div>

        <div class="col-lg-6">
            <div class="card p-3" id="tracking">
                <h5 class="mb-3">Tracking</h5>
                <p class="text-muted small">Shows completed stages and the current ongoing stage only - future stages aren't shown until they happen.</p>
                <asp:Repeater ID="rptTimeline" runat="server">
                    <ItemTemplate>
                        <div class='<%# (bool)Eval("IsOngoing") ? "border-start border-3 border-primary ps-3 mb-3" : "border-start border-3 border-success ps-3 mb-3" %>'>
                            <div class="d-flex justify-content-between">
                                <strong><%# Server.HtmlEncode(Convert.ToString(Eval("Stage"))) %> <%# (bool)Eval("IsOngoing") ? "<span class='badge bg-primary ms-1'>Ongoing</span>" : "<span class='badge bg-success ms-1'>Completed</span>" %></strong>
                                <small class="text-muted"><%# Eval("UpdatedAt", "{0:d MMM, h:mm tt}") %></small>
                            </div>
                            <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("ActedByName") ?? "-")) %></div>
                            <div class="small"><%# Server.HtmlEncode(Convert.ToString(Eval("Remarks"))) %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
