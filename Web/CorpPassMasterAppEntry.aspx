<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="CorpPassMasterAppEntry.aspx.vb" Inherits="CorpPassMasterAppEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, update, delete master --%>
    <asp:ObjectDataSource ID="dtsMasterApp" runat="server" DataObjectTypeName="CorpPass" TypeName="CorpPassManager"
        SelectMethod="GetMasterApplication"
        InsertMethod="InsertUpdateMasterApplication"
        UpdateMethod="InsertUpdateMasterApplication"
        DeleteMethod="DeleteMasterApplication">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterAgencyList" runat="server" SelectMethod="GetMasterAgencyList" TypeName="CorpPassManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsDSEmployeeList" runat="server" SelectMethod="GetDSEmployeeList" TypeName="CorpPassManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- master status --%>
    <asp:ObjectDataSource ID="dtsMasterStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:ObjectDataSource ID="dtsMasterSystemGroup" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERSYSTEMGROUP" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMasterApp" Style="width: 100%;">

        <%-- insert item template --%>
        <InsertItemTemplate>

            <asp:HiddenField ID="txtSaveNew" runat="server" />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveMaster" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNewMaster" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnCloseMaster" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnCloseMaster_Click" />
                </div>

            </div>



            <table style="width: 100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblCode" runat="server" Text="Code" Visible="false" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("App_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="50" class="cssTextBoxMandatory" Visible="false" />
                        <%-- Code Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator ID="revCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter the following valid range of characters: a to z, A to Z, 0 to 9, -, _" Display="None" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblAgency" runat="server" Text="Agency" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstAgency" runat="server" DataSourceID="dtsMasterAgencyList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 450px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Agency_ID")%>' />
                        <%-- Agency Validation --%>
                        <asp:RequiredFieldValidator ID="rfvAgency" runat="server" ControlToValidate="lstAgency" ErrorMessage="Please select Agency information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceAgency" runat="Server" TargetControlID="rfvAgency" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblDescription" runat="server" Text="Description" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("App_Desc")%>' Style="width: 100%; max-width: 450px;" MaxLength="200" class="cssTextBoxMandatory" />
                        <%-- Description Validation --%>
                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("App_Remarks")%>' Style="width: 100%; max-width: 450px;" MaxLength="500" class="cssTextBox" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblStatus" runat="server" Text="Status" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status")%>' />
                    </td>
                </tr>
            </table>


        </InsertItemTemplate>

        <%-- edit item template --%>
        <EditItemTemplate>

            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Bind("System_Code") %>' />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockModeMaster" runat="server" Text="Edit Mode" class="cssButton" CommandArgument="View" OnClick="btnLockModeMaster_Click" />
                    <asp:Button ID="btnSaveMaster" runat="server" CommandName="Update" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNewMaster" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnDeleteMaster" runat="server" CommandName="Delete" Text="Delete" class="cssButton" Style="display: none" />
                    <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNewMaster_Click" />
                    <asp:Button ID="btnCloseMaster" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMaster_Click" class="cssButton" />
                </div>

            </div>

            <table style="width: 100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblCode" runat="server" Text="Code" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("App_ID") %>' Style="width: 100%; max-width: 100px;" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblAgency" runat="server" Text="Agency" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtAgency" runat="server" Value='<%# Bind("Agency_ID") %>' />
                        <asp:DropDownList ID="lstAgency" runat="server" DataSourceID="dtsMasterAgencyList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 450px;" class="cssDropdownMandatory" Enabled="false" AutoPostBack="true" OnDataBound="lstAgency_DataBound" OnSelectedIndexChanged="lstAgency_SelectedIndexChanged" />
                        <%-- Agency Validation --%>
                        <asp:RequiredFieldValidator ID="rfvAgency" runat="server" ControlToValidate="lstAgency" ErrorMessage="Please select Agency information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceAgency" runat="Server" TargetControlID="rfvAgency" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblDescription" runat="server" Text="Description" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("App_Desc") %>' Style="width: 100%; max-width: 450px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <%-- Description Validation --%>
                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("App_Remarks")%>' Style="width: 100%; max-width: 450px;" MaxLength="500" class="cssTextBox" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="width: 200px">
                        <asp:Label ID="lblStatus" runat="server" Text="Status" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtStatus" runat="server" Value='<%# Bind("status") %>' />
                        <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSystemType" runat="server" Text="System Type" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstSystemType" runat="server" Style="width: 100%; max-width: 300px;" class="cssDropdown" SelectedValue='<%# Bind("System_Type")%>'>
                            <asp:ListItem Text="" Value=""></asp:ListItem>
                            <asp:ListItem Text="WEB" Value="WEB"></asp:ListItem>
                            <asp:ListItem Text="EXE" Value="EXE"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSystemAdd" runat="server" Text="System URL" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtSystemAdd" runat="server" Text='<%# Bind("System_Address")%>' Style="width: 100%; max-width: 450px;" MaxLength="255" class="cssTextBox" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSystemGroup" runat="server" Text="System Group" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField runat="server" ID="txtMasterSystemGroup" Value='<%# Bind("System_GroupCode")%>' />
                        <asp:DropDownList ID="lstMasterSystemGroup" runat="server" Style="width: 100%; max-width: 300px;" class="cssDropdown" DataSourceID="dtsMasterSystemGroup" DataTextField="Description" DataValueField="Code" OnDataBound="lstMasterSystemGroup_DataBound">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSystemIcon" runat="server" Text="System Icon" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtSystemIcon" runat="server" Text='<%# Bind("System_Icon")%>' Style="width: 100%; max-width: 450px;" MaxLength="255" class="cssTextBox" />
                    </td>
                </tr>

            </table>

            <br />
            <br />

            <div style="text-align: right; width: 100%;">


                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMaster" DisplayModalPopupID="mpeDeleteMaster" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDeleteMaster" runat="server" TargetControlID="btnDeleteMaster" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />


                <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteMasterIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteMasterTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteMasterOK" runat="server" Text="Delete" class="cssButton" />
                                            <asp:Button ID="btnDeleteMasterCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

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

            <br />
            <div style="width: 100%;">




                <asp:Label ID="lblDSEEmployeeList" runat="server" Text="Employee List of Digital Service" />:
                <br />
                <UserDefined:CustomGridview ID="gvwDSEmployeeList" runat="server"
                    DataSourceID="dtsDSEmployeeList"
                    CellPadding="4"
                    PagerSettings-Position="Top"
                    GridLines="Both"
                    AllowPaging="False"
                    AllowSorting="False"
                    EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                    AutoGenerateColumns="false"
                    CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                    <Columns>
                        <asp:BoundField DataField="User_ID" HeaderText="User ID" ControlStyle-Width="150px" HeaderStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="User_Name" HeaderText="User Name" HeaderStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="Email" HeaderText="Email" HeaderStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="role_desc" HeaderText="Role" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />
                        <asp:BoundField DataField="Company" HeaderText="Company" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />
                        <asp:BoundField DataField="Digital_Services" HeaderText="Digital Services" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />


                    </Columns>
                </UserDefined:CustomGridview>


                <div class="buttons">

                    <div class="btn-group-customize btn-group">
                        <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" OnClick="btnExportToExcel_Click" class="cssButtonMid" />
                    </div>

                </div>



            </div>
        </EditItemTemplate>

    </UserDefined:CustomFormView>



</asp:Content>


