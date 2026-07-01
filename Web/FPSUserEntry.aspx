<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="FPSUserEntry.aspx.vb" Inherits="FPSUserEntry" ValidateRequest="false" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>



<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <style>
        .systemAccesswrap {
            border: 1px solid #ced4da;
            padding: 15px;
            margin: 10px;
        }

            .systemAccesswrap table {
                margin-top: 10px;
                width: 100%;
            }

        .cssLabel.cssLabel2 {
            width: 220px;
        }
    </style>

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update user --%>
    <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="FPS" TypeName="FPSManager"
        SelectMethod="GetUser"
        InsertMethod="InsertUpdateUser"
        UpdateMethod="InsertUpdateUser"
        DeleteMethod="DeleteUser">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrUserID" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrSourceTableType" QueryStringField="sourceTable" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="FPSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsApprovalStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSAPPROVALSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsAccessType" runat="server" SelectMethod="GetAccessType" TypeName="FPSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" Style="width: 100%;">



        <%-- insert item template --%>
        <InsertItemTemplate>



            <asp:HiddenField ID="txtSourceTable" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtOrgStructDept" runat="server" />


            <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" /><br />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveUser" runat="server" CommandName="Insert" Text="Save" class="cssButtonMid" />
                    <asp:Button ID="btnSaveNewUser" runat="server" Style="display: none" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="cssButton" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnHelp" runat="server" Text="Help" class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                    <asp:Button ID="btnCloseUser" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
                </div>

            </div>

            <table style="width: 100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserID" runat="server" Text="User ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <div class="input-group">
                            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" />
                            <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxMandatory" />

                            <div class="input-group-append">
                                <UserDefined:GridPopup ID="gppUser"
                                    Popup_URL="popup_pages/EmployeeList.aspx"
                                    Popup_WindowName="UserWindow"
                                    Popup_Width="790px"
                                    Popup_Height="485px"
                                    Popup_Left="100px"
                                    Popup_Top="100px"
                                    Parameter_Value1="FPS"
                                    Button_CSS="cssButtonPopUp"
                                    AutoPostBack="True"
                                    TargetControlID="ctl00_cphBody_frmUser_txtSelectedUserID"
                                    runat="server" />
                            </div>
                        </div>

                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserName" runat="server" Text="User Name" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />

                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmail" runat="server" Text="Email" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />

                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />
                        <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <asp:Panel ID="pnlUserStatus" runat="server" Visible="false">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                        </td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstStatusCode" runat="server" Enabled="false" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status_User") %>' />
                        </td>
                    </tr>
                </asp:Panel>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSameAccess" runat="server" Text="Same Access as" />

                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblDepartment" runat="server" Text="Department" />

                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />

                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:CustomValidator ID="cvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please do not create [Admin/Limited Admin] Department" Display="None" OnServerValidate="cvDepartment_OnServerValidate" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="cvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />

                            <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal" />
                            <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE" Width="60px" class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                                CultureName="en-us" />
                            <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
                        </td>
                        </tr>

                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                            <td colspan="3" class="col-12 col-sm-6">
                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                                <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            </td>
                        </tr>
                </asp:Panel>

                <asp:Panel ID="pnlSystemSetup" runat="server">
                    <tr class="row trRow">
                        <td class="col-12 col-md-4 col-sm-6">
                            <div class="systemAccesswrap">
                                <div style="text-align: center;">
                                    <asp:Label ID="lblOperation" runat="server" Text="Shipment Operation" Style="font-weight: bold; font-size: 15px;" />
                                </div>

                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblBankMaster" runat="server" Text="Bank Master" Style="display: none" />

                                        </td>
                                        <td>
                                            <asp:Label ID="lblBankMasterValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" Style="display: none" />
                                            <asp:DropDownList ID="lstBankMaster" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Bank_Master") %>' Style="display: none" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblShipmentSupplier" runat="server" Text="Shipment Supplier" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstShipmentSupplier" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Supplier") %>' />
                                            <asp:Label ID="lblShipmentSupplierValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblShipmentImportExport" runat="server" Text="Shipment Import/Export" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstShipmentImportExport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Import_Export") %>' />
                                            <asp:Label ID="lblShipmentImportExportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblProvisionalInvoice" runat="server" Text="Provisional Invoice" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstProvisionalInvoice" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Provisional_Invoice") %>' />
                                            <asp:Label ID="lblProvisionalInvoiceValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblFinalInvoice" runat="server" Text="Final Invoice" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstFinalInvoice" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Final_Invoice") %>' />
                                            <asp:Label ID="lblFinalInvoiceValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblTRDetails" runat="server" Text="TR Details" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstTRDetails" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Details") %>' />
                                            <asp:Label ID="lblTRDetailsValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblTRRedemption" runat="server" Text="TR Redemption" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstTRRedemption" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Redemption") %>' />
                                            <asp:Label ID="lblTRRedemptionValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblExportSettlement" runat="server" Text="Export Settlement" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstExportSettlement" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Export_Settlement") %>' />
                                            <asp:Label ID="lblExportSettlementValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblBrokerSettlement" runat="server" Text="Broker Settlement" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstBrokerSettlement" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Broker_Settlement") %>' />
                                            <asp:Label ID="lblBrokerSettlementValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblReverseTR" runat="server" Text="Reverse TR" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstReverseTR" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Reverse_TR") %>' />
                                            <asp:Label ID="lblReverseTRValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblClaimBillEdit" runat="server" Text="Claim Bill Edit" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstClaimBillEdit" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Edit") %>' />
                                            <asp:Label ID="lblClaimBillEditValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblClaimBillVerify" runat="server" Text="Claim Bill Verify" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstClaimBillVerify" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Verify") %>' />
                                            <asp:Label ID="lblClaimBillVerifyValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblShipmentSchedule" runat="server" Text="Shipment Schedule" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstShipmentSchedule" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule") %>' />
                                            <asp:Label ID="lblShipmentScheduleValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr style="display: none">
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblExternal" runat="server" Text="External" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstExternal" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Gold_Hill") %>' />
                                            <asp:Label ID="lblExternalValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>

                                    <asp:Panel ID="pnlAdditionalField" runat="server">
                                        <tr id="trSIKOFReceipt">
                                            <td class="cssLabel cssLabel2">
                                                <asp:Label ID="lblSIKOFReceipt" runat="server" Text="SIKOF Receipt" /></td>
                                            <td>
                                                <asp:DropDownList ID="lstSIKOFReceipt" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("SIKOF_Receipt") %>' />
                                                <asp:Label ID="lblSIKOFReceiptValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                            </td>


                                        </tr>
                                        <tr>
                                            <td class="cssLabel cssLabel2">
                                                <asp:Label ID="lblImportSupplier" runat="server" Text="Import Supplier" /></td>
                                            <td>
                                                <asp:DropDownList ID="lstImportSupplier" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Import_Supplier") %>' />
                                                <asp:Label ID="lblImportSupplierValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                            </td>
                                        </tr>

                                    </asp:Panel>



                                </table>
                            </div>
                        </td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <div class="row">
                                <div class="col-12">


                                    <div class="systemAccesswrap">
                                        <div style="text-align: center;">
                                            <asp:Label ID="Label2" runat="server" Text="Report" Style="font-weight: bold; font-size: 15px;" />
                                        </div>
                                        <table>
                                            <tr>

                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label Width="200px" ID="lblOutstandingPayableReport" runat="server" Text="Outstanding Payable Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstOutstandingPayableReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Payable_Report") %>' />
                                                    <asp:Label ID="lblOutstandingPayableReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>

                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblICOFPositionReport" runat="server" Text="ICOF PositionReport" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstICOFPositionReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ICOF_Position_Report") %>' />
                                                    <asp:Label ID="lblICOFPositionReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>

                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblLoanPositionReport" runat="server" Text="Loan Position Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstLoanPositionReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Loan_Position_Report") %>' />
                                                    <asp:Label ID="lblLoanPositionReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblMonthlyShipmentPL" runat="server" Text="Monthly Shipment P/L" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstMonthlyShipmentPL" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Shipment_PL") %>' />
                                                    <asp:Label ID="lblMonthlyShipmentPLValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblDailyTransactionReport" runat="server" Text="Daily Transaction Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstDailyTransactionReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Daily_Transaction_Report") %>' />
                                                    <asp:Label ID="lblDailyTransactionReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblPurchasesReport" runat="server" Text="Purchases Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstPurchasesReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Purchases_Report") %>' />
                                                    <asp:Label ID="lblPurchasesReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblMonthlyExportReport" runat="server" Text="Monthly Export Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstMonthlyExportReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Export_Report") %>' />
                                                    <asp:Label ID="lblMonthlyExportReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblLCNegoBankReport" runat="server" Text="LC/Nego Bank Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstLCNegoBankReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("LC_Nego_Bank_Report") %>' />
                                                    <asp:Label ID="lblLCNegoBankReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblBudgetedFreightReport" runat="server" Text="Budgeted Freight Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstBudgetedFreightReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Budgeted_Freight_Report") %>' />
                                                    <asp:Label ID="lblBudgetedFreightReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr style="display: none">
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblShipmentSchedule3Columns" runat="server" Text="Shipment Schedule (3 Columns)" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstShipmentSchedule3Columns" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule_3_Columns") %>' />
                                                    <asp:Label ID="lblShipmentSchedule3ColumnsValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblInsuranceReport" runat="server" Text="Insurance Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstInsuranceReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Insurance_Report") %>' />
                                                    <asp:Label ID="lblInsuranceReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblOutstandingReceivableReport" runat="server" Text="Outstanding Receivable Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstOutstandingReceivableReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Receivable_Report") %>' />
                                                    <asp:Label ID="lblOutstandingReceivableReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblShortWeightClaimReport" runat="server" Text="Short Weight Claim Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstShortWeightClaimReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Short_Weight_Claim_Report") %>' />
                                                    <asp:Label ID="lblShortWeightClaimReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-12">
                                    <div class="systemAccesswrap">
                                        <div style="text-align: center;">
                                            <asp:Label ID="Label1" runat="server" Text="Master Configuration" Style="font-weight: bold; font-size: 15px;" />
                                        </div>
                                        <table>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblVessel" runat="server" Text="Vessel" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstVessel" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Vessel") %>' />
                                                    <asp:Label ID="lblVesselValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">

                                                    <asp:Label ID="lblUserAccount" runat="server" Text="User Account" />
                                                </td>
                                                <td>


                                                    <asp:DropDownList ID="lstUserAccount" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Account") %>' />
                                                    <asp:Label ID="lblUserAccountValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblMasterData" runat="server" Text="Master Data" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstMasterData" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Master_Data") %>' />
                                                    <asp:Label ID="lblMasterDataValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>

                        </td>
                        <td class="col-12 col-md-4 col-sm-6"></td>


                    </tr>

                </asp:Panel>

            </table>



        </InsertItemTemplate>

        <%-- edit item template --%>
        <EditItemTemplate>


            <asp:HiddenField ID="txtSourceTable" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
            <asp:HiddenField ID="txtOrgStructDept" runat="server" />
            <asp:HiddenField ID="txtRequestDate" runat="server" Value='<%# Bind("Creation_Date") %>' />
            <asp:HiddenField ID="txtRequestType" runat="server" Value='<%# Bind("Request_Type") %>' />

            <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" /><br>
            <br>

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockModeUser" runat="server" Text="Edit Mode" class="cssButton" CommandArgument="View" OnClick="btnLockModeUser_Click" />
                    <asp:Button ID="btnSaveUser" runat="server" CommandName="Update" Text="SaveMid" class="cssButton" />
                    <asp:Button ID="btnSaveNewUser" runat="server" Style="display: none" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="cssButton" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnDeleteUser" runat="server" Text="Deactivate User" class="cssButtonMid" OnClick="btnDeleteUser_Click" />
                    <asp:Button ID="btnAcknowledge" runat="server" Style="display: none" Text="Acknowledge" class="cssButtonMid" OnClick="btnAcknowledge_Click" />
                    <asp:Button ID="btnAddNewUser" runat="server" Style="display: none" Text="Add New" class="cssButton" OnClick="btnAddNewUser_Click" />
                    <asp:Button ID="btnCopyProfile" runat="server" Style="display: none" Text="Copy Profile" class="cssButtonMid" OnClick="btnCopyProfile_Click" />
                    <asp:Button ID="btnReactivateUser" runat="server" Text="Reactivate User" class="cssButtonMid" OnClick="btnReactivateUser_Click" />
                    <asp:Button ID="btnResetPassword" runat="server" Text="Reset Password" class="cssButtonMid" OnClick="btnResetPassword_Click" />
                    <asp:Button ID="btnAuditUser" runat="server" Style="display: none" Text="Audit" class="cssButton" OnClick="btnAuditUser_Click" />
                    <asp:Button ID="btnPrintUser" runat="server" Text="Print" class="cssButtonMid" OnClick="btnPrintUser_Click" />
                    <asp:Button ID="btnHelp" runat="server" Text="Help" class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                    <asp:Button ID="btnCloseUser" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />

                </div>

            </div>

            <table style="width:100%;">
                <asp:Panel ID="pnlRequestID" runat="server" Visible="false">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRequestID" runat="server" Text="Request ID" />

                        </td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtRequestID" runat="server" Text='<%# Bind("Request_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true" />
                        </td>

                    </tr>
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRequestDate" runat="server" Text="Request Date" />

                        </td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtRequestDateDisplay" runat="server" Text='<%# Bind("Creation_Date") %>' Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true" />
                        </td>

                    </tr>

                </asp:Panel>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="230px" ID="lblUserID" runat="server" Text="User ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" ReadOnly="true" class="cssTextBoxReadOnly" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserName" runat="server" Text="User Name" />

                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />

                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmail" runat="server" Text="Email" />

                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="60" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />

                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" />

                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />
                        <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <asp:Panel ID="pnlUserStatus" runat="server" Visible="false">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                        </td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstStatusCode" runat="server" Enabled="false" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status_User") %>' />
                            <asp:Label ID="lblStatusValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        </td>
                    </tr>
                </asp:Panel>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblDepartment" runat="server" Text="Department" />

                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />

                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:CustomValidator ID="cvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please do not create [Admin/Limited Admin] Department" Display="None" OnServerValidate="cvDepartment_OnServerValidate" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="cvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>


                <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />

                            <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal" />
                            <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE" Width="60px" class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                                CultureName="en-us" />
                            <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
                        </td>
                        </tr>

                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                            <td colspan="3" class="col-12 col-sm-6">
                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                                <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            </td>
                        </tr>
                </asp:Panel>

                <asp:Panel ID="pnlSystemSetup" runat="server">
                    <tr class="row trRow">
                        <td class="col-12 col-md-4 col-sm-6">
                            <div class="systemAccesswrap">
                                <div style="text-align: center;">
                                    <asp:Label ID="lblOperation" runat="server" Text="Shipment Operation" Style="font-weight: bold; font-size: 15px;" />
                                </div>

                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblBankMaster" runat="server" Text="Bank Master" Style="display: none" />

                                        </td>
                                        <td>
                                            <asp:Label ID="lblBankMasterValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" Style="display: none" />
                                            <asp:DropDownList ID="lstBankMaster" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Bank_Master") %>' Style="display: none" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblShipmentSupplier" runat="server" Text="Shipment Supplier" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstShipmentSupplier" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Supplier") %>' />
                                            <asp:Label ID="lblShipmentSupplierValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblShipmentImportExport" runat="server" Text="Shipment Import/Export" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstShipmentImportExport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Import_Export") %>' />
                                            <asp:Label ID="lblShipmentImportExportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblProvisionalInvoice" runat="server" Text="Provisional Invoice" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstProvisionalInvoice" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Provisional_Invoice") %>' />
                                            <asp:Label ID="lblProvisionalInvoiceValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblFinalInvoice" runat="server" Text="Final Invoice" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstFinalInvoice" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Final_Invoice") %>' />
                                            <asp:Label ID="lblFinalInvoiceValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblTRDetails" runat="server" Text="TR Details" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstTRDetails" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Details") %>' />
                                            <asp:Label ID="lblTRDetailsValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblTRRedemption" runat="server" Text="TR Redemption" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstTRRedemption" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Redemption") %>' />
                                            <asp:Label ID="lblTRRedemptionValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblExportSettlement" runat="server" Text="Export Settlement" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstExportSettlement" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Export_Settlement") %>' />
                                            <asp:Label ID="lblExportSettlementValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblBrokerSettlement" runat="server" Text="Broker Settlement" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstBrokerSettlement" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Broker_Settlement") %>' />
                                            <asp:Label ID="lblBrokerSettlementValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblReverseTR" runat="server" Text="Reverse TR" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstReverseTR" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Reverse_TR") %>' />
                                            <asp:Label ID="lblReverseTRValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblClaimBillEdit" runat="server" Text="Claim Bill Edit" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstClaimBillEdit" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Edit") %>' />
                                            <asp:Label ID="lblClaimBillEditValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblClaimBillVerify" runat="server" Text="Claim Bill Verify" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstClaimBillVerify" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Verify") %>' />
                                            <asp:Label ID="lblClaimBillVerifyValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblShipmentSchedule" runat="server" Text="Shipment Schedule" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstShipmentSchedule" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule") %>' />
                                            <asp:Label ID="lblShipmentScheduleValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>

                                    </tr>
                                    <tr style="display: none">
                                        <td class="cssLabel cssLabel2">
                                            <asp:Label ID="lblExternal" runat="server" Text="External" /></td>
                                        <td>
                                            <asp:DropDownList ID="lstExternal" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Gold_Hill") %>' />
                                            <asp:Label ID="lblExternalValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                        </td>
                                    </tr>

                                    <asp:Panel ID="pnlAdditionalField" runat="server">
                                        <tr id="trSIKOFReceipt">
                                            <td class="cssLabel cssLabel2">
                                                <asp:Label ID="lblSIKOFReceipt" runat="server" Text="SIKOF Receipt" /></td>
                                            <td>
                                                <asp:DropDownList ID="lstSIKOFReceipt" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("SIKOF_Receipt") %>' />
                                                <asp:Label ID="lblSIKOFReceiptValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                            </td>


                                        </tr>
                                        <tr>
                                            <td class="cssLabel cssLabel2">
                                                <asp:Label ID="lblImportSupplier" runat="server" Text="Import Supplier" /></td>
                                            <td>
                                                <asp:DropDownList ID="lstImportSupplier" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Import_Supplier") %>' />
                                                <asp:Label ID="lblImportSupplierValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                            </td>
                                        </tr>

                                    </asp:Panel>



                                </table>
                            </div>
                        </td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <div class="row">
                                <div class="col-12">


                                    <div class="systemAccesswrap">
                                        <div style="text-align: center;">
                                            <asp:Label ID="Label2" runat="server" Text="Report" Style="font-weight: bold; font-size: 15px;" />
                                        </div>
                                        <table>
                                            <tr>

                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label Width="200px" ID="lblOutstandingPayableReport" runat="server" Text="Outstanding Payable Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstOutstandingPayableReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Payable_Report") %>' />
                                                    <asp:Label ID="lblOutstandingPayableReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>

                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblICOFPositionReport" runat="server" Text="ICOF PositionReport" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstICOFPositionReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ICOF_Position_Report") %>' />
                                                    <asp:Label ID="lblICOFPositionReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>

                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblLoanPositionReport" runat="server" Text="Loan Position Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstLoanPositionReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Loan_Position_Report") %>' />
                                                    <asp:Label ID="lblLoanPositionReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblMonthlyShipmentPL" runat="server" Text="Monthly Shipment P/L" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstMonthlyShipmentPL" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Shipment_PL") %>' />
                                                    <asp:Label ID="lblMonthlyShipmentPLValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblDailyTransactionReport" runat="server" Text="Daily Transaction Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstDailyTransactionReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Daily_Transaction_Report") %>' />
                                                    <asp:Label ID="lblDailyTransactionReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblPurchasesReport" runat="server" Text="Purchases Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstPurchasesReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Purchases_Report") %>' />
                                                    <asp:Label ID="lblPurchasesReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblMonthlyExportReport" runat="server" Text="Monthly Export Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstMonthlyExportReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Export_Report") %>' />
                                                    <asp:Label ID="lblMonthlyExportReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblLCNegoBankReport" runat="server" Text="LC/Nego Bank Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstLCNegoBankReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("LC_Nego_Bank_Report") %>' />
                                                    <asp:Label ID="lblLCNegoBankReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblBudgetedFreightReport" runat="server" Text="Budgeted Freight Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstBudgetedFreightReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Budgeted_Freight_Report") %>' />
                                                    <asp:Label ID="lblBudgetedFreightReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr style="display: none">
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblShipmentSchedule3Columns" runat="server" Text="Shipment Schedule (3 Columns)" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstShipmentSchedule3Columns" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule_3_Columns") %>' />
                                                    <asp:Label ID="lblShipmentSchedule3ColumnsValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblInsuranceReport" runat="server" Text="Insurance Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstInsuranceReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Insurance_Report") %>' />
                                                    <asp:Label ID="lblInsuranceReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblOutstandingReceivableReport" runat="server" Text="Outstanding Receivable Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstOutstandingReceivableReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Receivable_Report") %>' />
                                                    <asp:Label ID="lblOutstandingReceivableReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblShortWeightClaimReport" runat="server" Text="Short Weight Claim Report" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstShortWeightClaimReport" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Short_Weight_Claim_Report") %>' />
                                                    <asp:Label ID="lblShortWeightClaimReportValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-12">
                                    <div class="systemAccesswrap">
                                        <div style="text-align: center;">
                                            <asp:Label ID="Label1" runat="server" Text="Master Configuration" Style="font-weight: bold; font-size: 15px;" />
                                        </div>
                                        <table>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblVessel" runat="server" Text="Vessel" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstVessel" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Vessel") %>' />
                                                    <asp:Label ID="lblVesselValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">

                                                    <asp:Label ID="lblUserAccount" runat="server" Text="User Account" />
                                                </td>
                                                <td>


                                                    <asp:DropDownList ID="lstUserAccount" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Account") %>' />
                                                    <asp:Label ID="lblUserAccountValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="cssLabel cssLabel2">
                                                    <asp:Label ID="lblMasterData" runat="server" Text="Master Data" /></td>
                                                <td>
                                                    <asp:DropDownList ID="lstMasterData" runat="server" DataSourceID="dtsAccessType" DataTextField="Type" DataValueField="AccessID" Width="100px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Master_Data") %>' />
                                                    <asp:Label ID="lblMasterDataValueChanged" runat="server" Text="*" CssClass="cssLabel cssLabel2Error" Visible="False" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>

                        </td>
                        <td class="col-12 col-md-4 col-sm-6"></td>


                    </tr>

                </asp:Panel>


                <tbody style="display: none">
                    <asp:Panel ID="pnlApproval" runat="server" Style="display: none">
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true" /></td>
                            <td></td>
                            <td class="cssLabel" colspan="2">
                                <asp:Label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible="false" /></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprovalRequesterBy" runat="server" Text="Request By" /></td>
                            <td>
                                <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible="false" /></td>
                            <td>
                                <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
                            </td>

                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprovalStatus" runat="server" Text="Approval Status" /></td>
                            <td>
                                <asp:HiddenField ID="txtApprovalStatus" runat="server" Value='<%# Bind("Approval_Status") %>' />
                                <asp:TextBox ID="txtApprovalStatusDesc" runat="server" Text='<%# Bind("Approval_Status_Desc") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="LblHODApprovalInfo" runat="server" Text="HOD Approval Information" Font-Bold="true" /></td>

                            <td class="cssLabel" colspan="2"></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblHODApproverByName" runat="server" Text="HOD" /></td>
                            <td>
                                <asp:TextBox ID="txtHODApproverByName" runat="server" Text='<%# Bind("HODApprover_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblHODApproverID" runat="server" Text="HOD Approval" /></td>
                            <td>
                                <asp:HiddenField ID="txtHODApproverID" runat="server" Value='<%# Bind("HODApprover_ID") %>' />
                                <asp:TextBox ID="txtHODApproverIDName" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblHODApproverRemark" runat="server" Text="HOD Remark" /></td>
                            <td>
                                <asp:TextBox ID="txtHODApproverRemark" runat="server" Text='<%# Bind("HODApprover_Remark") %>' Width="400px" class="cssTextBoxReadOnly" Height="48px" TextMode="MultiLine" ReadOnly="true" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblHODApproverDate" runat="server" Text="HOD Approval Date" /></td>
                            <td>
                                <asp:TextBox ID="txtHODApproverDate" runat="server" Text='<%# Bind("HODApprover_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblAppOwnerInfo" runat="server" Text="Application Owner Approval Information" Font-Bold="true" /></td>

                            <td class="cssLabel" colspan="2"></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover1ByName" runat="server" Text="Approver 1" /></td>
                            <td>
                                <asp:TextBox ID="txtApprover1ByName" runat="server" Text='<%# Bind("Approver1_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover1ID" runat="server" Text="Approver 1" /></td>
                            <td>
                                <asp:TextBox ID="txtApprover1ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover1Remark" runat="server" Text="Approver 1 Remark" /></td>
                            <td>
                                <asp:TextBox ID="txtApprover1Remark" runat="server" Text='<%# Bind("Approver1_Remark") %>' Width="400px" class="cssTextBoxReadOnly" Height="48px" TextMode="MultiLine" ReadOnly="true" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover1Date" runat="server" Text="Approver 1 Date" /></td>
                            <td>
                                <asp:TextBox ID="txtApprover1Date" runat="server" Text='<%# Bind("Approver1_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr style="display: none">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover2ByName" runat="server" Text="Approver 2" /></td>
                            <td>
                                <asp:TextBox ID="txtApprover2Byname" runat="server" Text='<%# Bind("Approver2_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover2ID" runat="server" Text="Approver 2" Style="display: none" /></td>
                            <td valign="top">
                                <asp:TextBox ID="txtApprover2ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" Style="display: none" />
                            </td>
                        </tr>
                        <tr style="display: none">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover2Remark" runat="server" Text="Approver 2 Remark" /></td>
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:TextBox ID="txtApprover2Remark" runat="server" Text='<%# Bind("Approver2_Remark") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" Height="48px" TextMode="MultiLine" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                        <tr style="display: none">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblApprover2Date" runat="server" Text="Approver 2 Date" /></td>
                            <td>
                                <asp:TextBox ID="txtApprover2Date" runat="server" Text='<%# Bind("Approver2_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                    </asp:Panel>
                </tbody>
            </table>


            <asp:Panel runat="server" ID="pnlStatus" Visible="true">

                <br />
                <div style="background-color: white!important;">
                    <UserDefined:RequestStatus runat="server" ID="udcRequestStatus" />
                </div>
            </asp:Panel>


            <div class="buttons">


                <!-- Delete user popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUser" DisplayModalPopupID="mpeDeleteUser" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDeleteUser" runat="server" TargetControlID="btnDeleteUser" PopupControlID="pnlDeleteUser" OkControlID="btnDeleteUserOK" CancelControlID="btnDeleteUserCancel" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlDeleteUser" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteUserIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteUserTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteUserConfirmation" Text="Do you want to deactivate this record?" />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteUserOK" runat="server" Text="OK" class="cssButtonMid" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid" CausesValidation="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Reactivate user popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmReactivate" runat="server" TargetControlID="btnReactivateUser" DisplayModalPopupID="mpeReactivateUser" />
                <ajaxToolkit:ModalPopupExtender ID="mpeReactivateUser" runat="server" TargetControlID="btnReactivateUser" PopupControlID="pnlReactivateUser" OkControlID="btnReactivateUserOK" CancelControlID="btnReactivateUserCancel" BackgroundCssClass="cssPopupModalBackground" />




                <asp:Panel ID="pnlReactivateUser" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgReactivateUserIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblReactivateUserTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litReactivateUserConfirmation" Text="Do you want to reactivate this record?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnReactivateUserOK" runat="server" Text="OK" class="cssButton" />
                                            <asp:Button ID="btnReactivateUserCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Reset password popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmResetPassword" runat="server" TargetControlID="btnResetPassword" DisplayModalPopupID="mpeResetPassword" />
                <ajaxToolkit:ModalPopupExtender ID="mpeResetPassword" runat="server" TargetControlID="btnResetPassword" PopupControlID="pnlResetPassword" OkControlID="btnResetPasswordOK" CancelControlID="btnResetPasswordCancel" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlResetPassword" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgResetPasswordIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblResetPasswordTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litResetPasswordConfirmation" Text="Do you want to reset password for this user?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnResetPasswordOK" runat="server" Text="OK" class="cssButton" />
                                            <asp:Button ID="btnResetPasswordCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Reset password success popup -->
                <asp:Button runat="server" ID="btnPopupHiddenForModal" Style="display: none" />
                <ajaxToolkit:ModalPopupExtender ID="mpeResetDone" runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlResetPasswordDone" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlResetPasswordDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="Image2" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblResetPasswordDoneTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litResetPasswordDone" Text="Password has been reset and emailed to the user." />
                                    <asp:Label runat="server" ID="lblUserPassword" />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnResetDoneOK" runat="server" Text="OK" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>



                <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
                --%>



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

