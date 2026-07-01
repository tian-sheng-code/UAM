<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="TopManagementApprovalEntry.aspx.vb" Inherits="TopManagementApprovalEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<%@ Register Src="~/controls/HandoverList.ascx" TagName="HandoverList" TagPrefix="UserDefined" %>


<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

           <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSave" runat="server" Text="Save" class="cssButton" OnClick="btnSave_Click" />
                </div>

            </div>



    <table style="width: 100%;">
        <tr>
            <td></td>
            <td align="right">
                <asp:Button runat="server" CssClass="cssButtonLong" Style="margin-bottom: 5px" ID="btnDetailAddNew"
                    Text='Add New'
                    OnClick="btnDetailAddNew_Click" CausesValidation="false" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
                    GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="false" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                    AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                    OnRowDataBound="gvwDetail_RowDataBound" RowStyle-VerticalAlign="Top">
                    <Columns>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80" ItemStyle-Wrap="false">
                            <HeaderTemplate>
                                Management Approval Code
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%# Eval("ItemApprovalMgt_Code") %>
                                <asp:TextBox Width="80px" runat="server" ID="lblItemApprovalMgt_Code" Text='<%# Eval("ItemApprovalMgt_Code") %>' Style="display: none;" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox Width="80px" runat="server" ID="txtItemApprovalMgt_Code" Text='<%# Eval("ItemApprovalMgt_Code") %>'
                                    CssClass="cssTextBoxMandatory" />
                            </EditItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                            <HeaderTemplate>
                                Management Approval Description
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%#HttpUtility.HtmlEncode(Eval("Description"))%>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox Width="180px" runat="server" ID="txtDescription" Text='<%# Eval("Description") %>'
                                    CssClass="cssTextBoxMandatory" />
                            </EditItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100">
                            <HeaderTemplate>
                                Employee ID
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%#HttpUtility.HtmlEncode(Eval("User_ID"))%>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox Width="100px" runat="server" ID="txtUser_ID" Text='<%# Eval("User_ID") %>'
                                    CssClass="cssTextBoxMandatory" />
                            </EditItemTemplate>
                        </asp:TemplateField>



                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="130">
                            <HeaderTemplate>
                                Type
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%#HttpUtility.HtmlEncode(Eval("Type"))%>
                                <asp:TextBox Width="80px" runat="server" ID="lblItemApprovalMgt_Type" Text='<%#HttpUtility.HtmlEncode(Eval("Type"))%>' Style="display: none;" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddType" class="cssDropdown" runat="server" Width="200px" SelectedValue='<%# Bind("Type") %>'>
                                    <asp:ListItem Enabled="true" Text="" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Non-Payroll" Value="Non-Payroll"></asp:ListItem>
                                    <asp:ListItem Text="Payroll" Value="Payroll"></asp:ListItem>
                                </asp:DropDownList>
                            </EditItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>'
                                    OnClick="btnDetailEdit_Click" CausesValidation="false" />
                                <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>'
                                    OnClick="btnDetailDelete_Click" CausesValidation="false" />
                                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete"
                                    DisplayModalPopupID="mpeDelete" />
                                <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete"
                                    PopupControlID="pnlDelete" OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
                                    BackgroundCssClass="cssPopupModalBackground" />



                                <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                                    <div class="modal-content rounded-0">
                                        <div class="modal-body p-4 px-5">
                                            <div class="main-content text-center">
                                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                                </a>
                                                <div class="warp-icon mb-4">
                                                    <asp:Image runat="server" Height="36" ID="imgDeleteIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                                </div>
                                                <div>
                                                    <asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                                    <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?" />


                                                    <div class="d-flex modal-btn-panel">
                                                        <div class="mx-auto">
                                                            <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>'
                                                                class="cssButton" CausesValidation="false" />
                                                            <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>'
                                                                class="cssButton" CausesValidation="false" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>

                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>'
                                    OnClick="btnDetailAdd_Click" ValidationGroup="detail" />
                                <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>'
                                    OnClick="btnDetailUpdate_Click" ValidationGroup="detail" />
                                <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>'
                                    OnClick="btnDetailCancel_Click" CausesValidation="false" />
                            </EditItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </UserDefined:CustomGridview>
            </td>
        </tr>
    </table>


</asp:Content>
