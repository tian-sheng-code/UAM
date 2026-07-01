<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ServerEntry.aspx.vb" Inherits="SystemEntryScreen" ValidateRequest="false" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/SystemDeptBrowse.ascx" TagName="SystemDeptBrowse" TagPrefix="UserDefined" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update System --%>
    <asp:ObjectDataSource ID="dtsSystem" runat="server" DataObjectTypeName="SystemAccess" TypeName="SystemAccessManager"
        SelectMethod="GetServer"
        UpdateMethod="UpdateServer">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterSystemGroup" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERSYSTEMGROUP" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <UserDefined:CustomFormView ID="frmSystem" runat="server" DataSourceID="dtsSystem" Style="width: 100%;">


        <%-- edit item template --%>
        <EditItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />

            <%-- Module Title --%>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">

                    <asp:Button ID="btnLockModeSystem" runat="server" Text="Edit Mode" class="cssButton" CommandArgument="View" OnClick="btnLockModeSystem_Click" CausesValidation="false" />
                    <asp:Button ID="btnSaveSystem" runat="server" CommandName="Update" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNewSystem" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" Style="display: none" />
                    <asp:Button ID="btnDeleteSystem" runat="server" CommandName="Delete" Text="Delete" class="cssButton" Style="display: none" />
                    <asp:Button ID="btnAddNewSystem" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNewSystem_Click" Style="display: none" />
                    <asp:Button ID="btnAuditSystem" runat="server" Text="Audit" class="cssButton" OnClick="btnAuditSystem_Click" Style="display: none" />
                    <asp:Button ID="btnPrintSystem" runat="server" Style="display: none" Text="Print" OnClick="btnPrintSystem_Click" class="cssButton" />
                    <asp:Button ID="btnCloseSystem" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseSystem_Click" class="cssButton" />
                </div>
            </div>



            <table>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemCode" runat="server" Text="System Code" /></td>
                    <td>
                        <asp:TextBox ID="txtSystemCode" runat="server" Text='<%# Bind("System_Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
                </tr>

                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemName" runat="server" Text="System Name" /></td>
                    <td>
                        <asp:TextBox ID="txtSystemName" runat="server" Text='<%# Bind("System_Description") %>' Width="450px" MaxLength="12" ReadOnly="true" class="cssTextBoxReadOnly" />

                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemDescription" runat="server" Text="System Description" /></td>
                    <td>
                        <asp:TextBox ID="txtSystemDescription" runat="server" Text='<%# Bind("System_CompanyName") %>' Width="450px" MaxLength="80" ReadOnly="true" class="cssTextBoxReadOnly" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemOwner" runat="server" Text="System Owner" /></td>
                    <td>
                        <asp:TextBox ID="txtSystemOwner" runat="server" Text='<%# Bind("System_Owner") %>' Width="450px" MaxLength="100" class="cssTextBox" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSummary" runat="server" Text="Summary" /></td>
                    <td>
                        <asp:TextBox ID="txtSummary" runat="server" Text='<%# Bind("Summary") %>' Width="450px" MaxLength="8000" Height="100px" class="cssTextBox" TextMode="MultiLine" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblTemplateURL" runat="server" Text="Template URL" /></td>
                    <td>
                        <asp:TextBox ID="txtTemplateURL" runat="server" Text='<%# Bind("Template_URL") %>' Width="450px" MaxLength="255" class="cssTextBox" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblMultipleRole" runat="server" Text="Multiple Role" /></td>
                    <td>
                        <asp:DropDownList ID="lstMultipleRole" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" SelectedValue='<%# Bind("MultipleRole")%>' />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemType" runat="server" Text="System Type" /></td>
                    <td>
                        <asp:DropDownList ID="lstSystemType" runat="server" Width="300px" class="cssDropdown" SelectedValue='<%# Bind("System_Type")%>'>
                            <asp:ListItem Text="" Value=""></asp:ListItem>
                            <asp:ListItem Text="WEB" Value="WEB"></asp:ListItem>
                            <asp:ListItem Text="EXE" Value="EXE"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemAdd" runat="server" Text="System URL" /></td>
                    <td>
                        <asp:TextBox ID="txtSystemAdd" runat="server" Text='<%# Bind("System_Address")%>' Width="450px" MaxLength="255" class="cssTextBox" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemGroup" runat="server" Text="System Group" /></td>
                    <td>
                        <asp:HiddenField runat="server" ID="txtMasterSystemGroup" Value='<%# Bind("System_GroupCode")%>' />
                        <asp:DropDownList ID="lstMasterSystemGroup" runat="server" Width="300px" class="cssDropdown" DataSourceID="dtsMasterSystemGroup" DataTextField="Description" DataValueField="Code" OnDataBound="lstMasterSystemGroup_DataBound">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSystemIcon" runat="server" Text="System Icon" /></td>
                    <td>
                        <asp:TextBox ID="txtSystemIcon" runat="server" Text='<%# Bind("System_Icon")%>' Width="450px" MaxLength="255" class="cssTextBox" />
                    </td>
                </tr>
            </table>

            <UserDefined:SystemDeptBrowse ID="ctrSystemDeptBrowse" runat="server" />

            <div style="text-align: right;">
                <br>
                <%-- 
        <asp:UpdatePanel ID="udpSystem" runat="server">
        <ContentTemplate> 
                --%>


                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteSystem" DisplayModalPopupID="mpeDeleteSystem" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDeleteSystem" runat="server" TargetControlID="btnDeleteSystem" PopupControlID="pnlDeleteSystem" OkControlID="btnDeleteSystemOK" CancelControlID="btnDeleteSystemCancel" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlDeleteSystem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteSystemIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteSystemTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteSystemConfirmation" Text="Do you want to delete this record?" />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteSystemOK" runat="server" Text="Delete" class="cssButton" />
                                            <asp:Button ID="btnDeleteSystemCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <%--
        </ContentTemplate>
        </asp:UpdatePanel>
                --%>


                <%-- Session Expiration: Timer Start --%>
                <asp:UpdatePanel runat="server" ID="udpTimerSessionExpiration" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" ID="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false" />
                        <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server" />
                        <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Expiration: Timer End --%>

                <%-- Session Extension: Timer Start --%>
                <asp:UpdatePanel runat="server" ID="udpTimerSessionExtension" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" ID="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false" />
                        <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Extension: Timer End --%>
            </div>

        </EditItemTemplate>

    </UserDefined:CustomFormView>

</asp:Content>

