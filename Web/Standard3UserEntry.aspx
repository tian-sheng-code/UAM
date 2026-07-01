<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="Standard3UserEntry.aspx.vb" Inherits="Standard3UserEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <style>
        .inlineLabel {
            max-width: 250px;
        }

        .trRow {
            padding-bottom: 5px;
        }
    </style>

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update user --%>
    <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="Standard3" TypeName="Standard3Manager"
        SelectMethod="GetUser"
        InsertMethod="InsertUpdateUser"
        UpdateMethod="InsertUpdateUser"
        DeleteMethod="UpdateUserStatus">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrUserID" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrSourceTableType" QueryStringField="sourceTable" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="Standard3Manager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrRequesterID" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserStatusList" runat="server" SelectMethod="GetMasterList" TypeName="Standard3Manager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYS_Code" Type="String" />
            <asp:Parameter Name="rStrSectionCode" DefaultValue="ACTIVE_INACTIVE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsLanguageList" runat="server" SelectMethod="GetMasterList" TypeName="Standard3Manager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYS_Code" Type="String" />
            <asp:Parameter Name="rStrSectionCode" DefaultValue="CULTURE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserGroupList" runat="server" SelectMethod="GetUserRoles" TypeName="Standard3Manager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrDescription" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="1" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserAssetGroupList" runat="server" SelectMethod="GetAssetGroups" TypeName="Standard3Manager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrDescription" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="1" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserCompGroupList" runat="server" SelectMethod="GetCompGroups" TypeName="Standard3Manager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrDescription" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="1" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserItemGroupList" runat="server" SelectMethod="GetItemGroups" TypeName="Standard3Manager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrDescription" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="1" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserAssetCategoryList" runat="server" SelectMethod="GetAssetCategories" TypeName="Standard3Manager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrDescription" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="1" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserCompanyList" runat="server" SelectMethod="GetCompanies" TypeName="Standard3Manager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrDescription" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="1" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- yes no --%>
    <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetSupervisorList" TypeName="UserManager"></asp:ObjectDataSource>

    <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" /><br />
    <br />

    <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" Style="width: 100%;">

        <%-- insert item template --%>
        <InsertItemTemplate>
            <asp:HiddenField ID="txtSourceTable" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtOrgStructDept" runat="server" />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtReportingTo" runat="server" />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveUser" runat="server" CommandName="Insert" Text="Save" class="cssButtonMid" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="cssButton" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnHelp" runat="server" Text="Help" class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                    <asp:Button ID="btnCloseUser" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
                </div>

            </div>



            <table style="width: 100%;">


                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="200px" ID="lblUserID" runat="server" Text="User ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" />
                        <asp:HiddenField ID="txtUserID" runat="server" Value='<%# Bind("User_ID") %>' />
                        <asp:HiddenField ID="txtDeptApproverEmpID" runat="server" Value='<%# Bind("Dept_Approver_Emp_ID") %>' />
                        <div class="input-group">
                            <asp:TextBox ID="txtLoginUserID" runat="server" Text='<%# Bind("User_Login_ID")%>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBoxMandatory" />
                            <div class="input-group-append">
                                <UserDefined:GridPopup ID="gppUser"
                                    Popup_URL="popup_pages/EmployeeList.aspx"
                                    Popup_WindowName="UserWindow"
                                    Popup_Width="790px"
                                    Popup_Height="485px"
                                    Popup_Left="100px"
                                    Popup_Top="100px"
                                    Parameter_Value1="Standard"
                                    Button_CSS="cssButtonPopUp"
                                    AutoPostBack="True"
                                    TargetControlID="ctl00_cphBody_frmUser_txtSelectedUserID"
                                    runat="server" />
                            </div>
                        </div>
                        <asp:Label ID="lblAuto" runat="server" Text="(auto)" Visible="false" />

                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtLoginUserID" ErrorMessage="Please enter User ID information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtLoginUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>


                <asp:Panel ID="pnlUserStatus" runat="server" Visible="false">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblStatus" runat="server" Text="Account Status" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:HiddenField ID="hdnddlStatus" runat="server" Value='<%# Bind("Is_Active") %>' OnValueChanged="hdnddlStatus_OnValueChanged" />
                            <asp:DropDownList ID="ddlStatus" runat="server" Enabled="false" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" />
                        </td>
                    </tr>
                </asp:Panel>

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
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserName" runat="server" Text="User Name" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 450px;" MaxLength="100" class="cssTextBoxMandatory" />
                        <%-- User Name Validation --%>
                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmail" runat="server" Text="Email" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 450px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <%-- Email Validation --%>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
                    </td>
                </tr>
                <asp:Panel ID="pnlEmailAuthentication" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEmailAuthentication" runat="server" Text="Email for Authentication" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtEmailAuthentication" runat="server" Text='<%# Bind("Email_Authentication") %>' Style="width: 100%; max-width: 450px;" MaxLength="50" class="cssTextBox" />

                            <asp:RegularExpressionValidator ID="revEmailAuthentication" runat="server" ControlToValidate="txtEmailAuthentication" ErrorMessage="Please enter a valid email" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmailAuthentication" runat="Server" TargetControlID="revEmailAuthentication" />
                        </td>
                    </tr>
                </asp:Panel>
                <asp:Panel ID="pnlPhoneNo" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblPhoneNo" runat="server" Text="Phone No" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" />
                        </td>
                    </tr>
                </asp:Panel>
                <asp:Panel ID="pnlMobileNo" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblMobileNo" runat="server" Text="Mobile No" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtMobileNo" runat="server" Text='<%# Bind("Mobile_No")%>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" />
                        </td>
                    </tr>
                </asp:Panel>
                <asp:Panel ID="pnlJobTitle" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblJobTitle" runat="server" Text="Job Title" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtJobTitle" runat="server" Text='<%# Bind("Job_Title")%>' Style="width: 100%; max-width: 200px;" MaxLength="80" class="cssTextBox" />
                        </td>
                    </tr>
                </asp:Panel>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblLanguage" runat="server" Text="Language" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlLanguage" runat="server" Value='<%# Bind("Culture_Code")%>' />
                        <asp:DropDownList ID="ddlLanguage" runat="server" DataSourceID="dtsLanguageList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" OnDataBound="ddl_DataBound" />
                        <asp:RequiredFieldValidator ID="rfvLanguage" runat="server" ControlToValidate="ddlLanguage" ErrorMessage="Please select Language information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceLanguage" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblLanguageValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr style="display: none" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblActiveFrom" runat="server" Text="Active From" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" Text='<%# Bind("Active_From") %>' class="cssTextBox datetimepicker" />
                        <%-- Active From Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal" />
                        <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format" OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        &nbsp;&nbsp;
            <asp:Label ID="lblActiveUntil" runat="server" Text="Active Until" />
                        &nbsp;&nbsp;
            <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" Text='<%# Bind("Active_Until") %>' class="cssTextBox datetimepicker" />
                        <%-- Active Until Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal" />
                        <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format" OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr style="display: none;" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSameAccess" runat="server" Text="Same Access as" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr runat="server" id="trReportingTo" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdfReportingTo" runat="server" Value='<%# Bind("Dept_Approver_Emp_ID")%>' />
                        <asp:DropDownList ID="lstReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" class="cssDropdown" />
                    </td>
                </tr>
                <tr runat="server" id="trUserGrp" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="Label1" runat="server" Text="User Role" />
                    </td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnAddUserGrp" Text="Add" CausesValidation="false" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeUserGroup" runat="server" TargetControlID="btnAddUserGrp" PopupControlID="pnlUserGroup"
                            OkControlID="btnUserGroupOK" CancelControlID="btnUserGroupCancel"
                            BackgroundCssClass="cssPopupModalBackground" />

                        <asp:Panel ID="pnlUserGroup" runat="server" CssClass="cssModalPopup ModalPopup-custom">
                            <div class="modal-content rounded-0" style="height: 100%;">

                                <div class="modal-header">

                                    <h2 class="modal-title">Select Role</h2>

                                </div>
                                <div class="modal-body modal-scroll">
                                    <div class="container-fluid">
                                        <UserDefined:CustomGridview ID="gvwUserGroup" runat="server"
                                            DataSourceID="dtsUserGroupList"
                                            CellPadding="4"
                                            PagerSettings-Position="Top"
                                            GridLines="Both"
                                            AllowPaging="False"
                                            PageSize="10"
                                            DataKeyNames="Code"
                                            AllowSorting="true"
                                            EmptyDataText="There is no record found"
                                            AutoGenerateColumns="false"
                                            CssClass="table table-bordered table-condensed table-hover"
                                            HeaderStyle-CssClass="cssGridViewHeader"
                                            RowStyle-CssClass="cssGridViewRow"
                                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                            PagerStyle-CssClass="cssGridPager"
                                            OnRowDataBound="gvwUserGroup_RowDataBound"
                                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                            <Columns>
                                                <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" Width="20px" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Role">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription_gvwUserGroup" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                        <asp:HiddenField ID="txtDescription_gvwUserGroup" runat="server" Value='<%# Bind("Description") %>' />
                                                        <asp:HiddenField ID="txtCode_gvwUserGroup" runat="server" Value='<%# Bind("Code") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Description">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemark_gvwUserGroup" Width="450px" runat="server" Text='<%# Bind("Remark") %>' />
                                                        <asp:HiddenField ID="txtRemark_gvwUserGroup" runat="server" Value='<%# Bind("Remark") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </UserDefined:CustomGridview>

                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="mx-auto">

                                        <asp:Button ID="btnUserGroupOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" OnClick="btnUserGroupOK_Click" UseSubmitBehavior="false" />
                                        <asp:Button ID="btnUserGroupCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <UserDefined:CustomGridview ID="gvwUserGroupSelected" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            DataKeyNames="Code"
                            AllowSorting="false"
                            EmptyDataText=""
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            OnRowDataBound="gvwUserGroupSelected_RowDataBound"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                            <Columns>
                                <asp:TemplateField HeaderText="Role">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription_gvwUserGroupSelected" runat="server" Text='<%# Bind("Description") %>' />
                                        <asp:HiddenField ID="txtDescription_gvwUserGroupSelected" runat="server" Value='<%# Bind("Description") %>' />
                                        <asp:HiddenField ID="txtCode_gvwUserGroupSelected" runat="server" Value='<%# Bind("Code") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRemark_gvwUserGroupSelected" runat="server" Text='<%# Bind("Remark") %>' />
                                        <asp:HiddenField ID="txtRemark_gvwUserGroupSelected" runat="server" Value='<%# Bind("Remark") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUserGroupSelectedDelete" Text="Remove" OnClick="btnUserGroupSelectedDelete_Click" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr runat="server" id="trUserGroup" style="display: none" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserGroup" runat="server" Text="User Group" /></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwDetail" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwDetail_RowDataBound"
                            RowStyle-VerticalAlign="Top" Width="620">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="450">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.UserGroup, "User Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Width="400" ID="ddlUserGroup" DataSourceID="dtsUserGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvUserGroup" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detail" ID="rfvUserGroup2" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup2" runat="Server" TargetControlID="rfvUserGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detail" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEdit_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAdd_Click" ValidationGroup="detail" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdate_Click" ValidationGroup="detail" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancel_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr runat="server" id="trUserCompGroup" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserCompGroup" runat="server" Text="Company Group" /></td>
                    <td colspan="3" class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewCompGroup" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewCompGroup_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserCompGroup" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserCompGroup_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.CompGroup, "Company Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%" ID="ddlUserCompGroup" DataSourceID="dtsUserCompGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailCompGroup" ID="rfvUserCompGroup" runat="server" ControlToValidate="ddlUserCompGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompGroup" runat="Server" TargetControlID="rfvUserCompGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailCompGroup" ID="rfvUserCompGroup2" runat="server" ControlToValidate="ddlUserCompGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserCompGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompGroup2" runat="Server" TargetControlID="rfvUserCompGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailCompGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditCompGroup_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteCompGroup_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>



                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddCompGroup_Click" ValidationGroup="detailCompGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateCompGroup_Click" ValidationGroup="detailCompGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelCompGroup_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>
                <tr runat="server" id="trUserAssetGroup" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserAssetGroup" runat="server" Text="Asset Group" /></td>
                    <td colspan="3" class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewAssetGroup" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewAssetGroup_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserAssetGroup" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserAssetGroup_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.AssetGroup, "Asset Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserAssetGroup" DataSourceID="dtsUserAssetGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailAssetGroup" ID="rfvUserAssetGroup" runat="server" ControlToValidate="ddlUserAssetGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetGroup" runat="Server" TargetControlID="rfvUserAssetGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailAssetGroup" ID="rfvUserAssetGroup2" runat="server" ControlToValidate="ddlUserAssetGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserAssetGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetGroup2" runat="Server" TargetControlID="rfvUserAssetGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailAssetGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditAssetGroup_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteAssetGroup_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddAssetGroup_Click" ValidationGroup="detailAssetGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateAssetGroup_Click" ValidationGroup="detailAssetGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelAssetGroup_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>
                <tr runat="server" id="trUserItemGroupAll" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserItemGroupAll" runat="server" Text="Include All Purchase Item Groups under Granted Companies" /></td>
                    <td colspan="3" class="col-sm-auto">
                        <asp:HiddenField ID="hdnddlItemGroupAll" runat="server" Value='<%# Bind("Is_All_Groups")%>' OnValueChanged="hdnddlItemGroupAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlItemGroupAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" OnDataBound="ddlItemGroupAll_DataBound" OnSelectedIndexChanged="ddlItemGroupAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvItemGroupAll" runat="server" ControlToValidate="ddlItemGroupAll" ErrorMessage="Please select Group information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceItemGroupAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblItemGroupAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr runat="server" id="trUserItemGroup" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserItemGroup" runat="server" Text="Purchase Item Group" /></td>
                    <td colspan="3" class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewItemGroup" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewItemGroup_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserItemGroup" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserItemGroup_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ItemGroup, "Purchase Item Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserItemGroup" DataSourceID="dtsUserItemGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailItemGroup" ID="rfvUserItemGroup" runat="server" ControlToValidate="ddlUserItemGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserItemGroup" runat="Server" TargetControlID="rfvUserItemGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailItemGroup" ID="rfvUserItemGroup2" runat="server" ControlToValidate="ddlUserItemGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserItemGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserItemGroup2" runat="Server" TargetControlID="rfvUserItemGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailItemGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailItemGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailItemGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditItemGroup_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteItemGroup_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddItemGroup_Click" ValidationGroup="detailItemGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateItemGroup_Click" ValidationGroup="detailItemGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelItemGroup_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr runat="server" id="trUserAssetCategoryAll" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserAssetCategoryAll" runat="server" Text="Include All Asset Categories" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlAssetCategoryAll" runat="server" Value='<%# Bind("Is_All_AssetCategories")%>' OnValueChanged="hdnddlAssetCategoryAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlAssetCategoryAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 80px;" class="cssDropdown" OnDataBound="ddlAssetCategoryAll_DataBound" OnSelectedIndexChanged="ddlAssetCategoryAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvAssetCategoryAll" runat="server" ControlToValidate="ddlAssetCategoryAll" ErrorMessage="Please select Asset Category information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceAssetCategoryAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblAssetCategoryAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>

                <tr runat="server" id="trUserAssetCategory" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserAssetCategory" runat="server" Text="Asset Category" /></td>
                    <td colspan="3" class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewAssetCategory" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewAssetCategory_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserAssetCategory" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserAssetCategory_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.AssetCategory, "Asset Category")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserAssetCategory" DataSourceID="dtsUserAssetCategoryList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailAssetCategory" ID="rfvUserAssetCategory" runat="server" ControlToValidate="ddlUserAssetCategory" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetCategory" runat="Server" TargetControlID="rfvUserAssetCategory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailAssetCategory" ID="rfvUserAssetCategory2" runat="server" ControlToValidate="ddlUserAssetCategory" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserAssetCategory2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetCategory2" runat="Server" TargetControlID="rfvUserAssetCategory2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailAssetCategory" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetCategory" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetCategory" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditAssetCategory_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteAssetCategory_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddAssetCategory_Click" ValidationGroup="detailAssetCategory" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateAssetCategory_Click" ValidationGroup="detailAssetCategory" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelAssetCategory_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr runat="server" id="trUserLocationAll" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserLocationAll" runat="server" Text="Include All Locations" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlLocationAll" runat="server" Value='<%# Bind("Is_All_Locations")%>' OnValueChanged="hdnddlLocationAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlLocationAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" OnDataBound="ddlLocationAll_DataBound" OnSelectedIndexChanged="ddlLocationAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvLocationAll" runat="server" ControlToValidate="ddlLocationAll" ErrorMessage="Please select Group information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceLocationAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblLocationAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>

                <tr runat="server" id="trUserLocation" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserLocation" runat="server" Text="Location" /></td>
                    <td colspan="3" class="col-12 col-md-9">
                        <asp:UpdatePanel ID="udpTree" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:HiddenField runat="server" ID="hdnAccessCheck" Value="" />
                                <asp:TreeView runat="server" ID="tvUserLocation"
                                    PopulateNodesFromClient="true" EnableClientScript="true"
                                    ShowCheckBoxes="All" EnableViewState="true" ShowExpandCollapse="true"
                                    OnTreeNodePopulate="treAccess_TreeNodePopulate"
                                    OnTreeNodeCollapsed="treAccess_TreeNodeCollapsed"
                                    OnTreeNodeExpanded="treAccess_TreeNodeExpanded"
                                    OnTreeNodeCheckChanged="treAccess_TreeNodeCheckChanged">
                                </asp:TreeView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnCheck" EventName="click" />
                            </Triggers>
                        </asp:UpdatePanel>

                        <asp:Button ID="btnCheck" runat="server" CausesValidation="false" Style="display: none" />

                    </td>
                </tr>

                <tr runat="server" id="trUserCompanyAll" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserCompanyAll" runat="server" Text="Include All Companies" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlCompanyAll" runat="server" Value='<%# Bind("Is_All_Companies")%>' OnValueChanged="hdnddlCompanyAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlCompanyAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 80px;" class="cssDropdownMandatory" OnDataBound="ddlCompanyAll_DataBound" OnSelectedIndexChanged="ddlCompanyAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvCompanyAll" runat="server" ControlToValidate="ddlCompanyAll" ErrorMessage="Please select Group information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCompanyAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblCompanyAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>

                <tr runat="server" id="trUserCompany" class="row">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserCompany" runat="server" Text="Company"></asp:Label></td>
                    <td colspan="3" class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewCompany" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewCompany_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserCompany" runat="server" Style="min-width: 400px;"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserCompany_RowDataBound"
                            RowStyle-VerticalAlign="Top">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.Company, "Company")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" ID="ddlUserCompany" DataSourceID="dtsUserCompanyList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" Style="width: 100%;" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailCompany" ID="rfvUserCompany" runat="server" ControlToValidate="ddlUserCompany" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select Company information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompany" runat="Server" TargetControlID="rfvUserCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailCompany" ID="rfvUserCompany2" runat="server" ControlToValidate="ddlUserCompany" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyDuplicate, "Company information already exist")%>' Display="None" OnServerValidate="rfvUserCompany2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompany2" runat="Server" TargetControlID="rfvUserCompany2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailCompany" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompany" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompany" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditCompany_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteCompany_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddCompany_Click" ValidationGroup="detailCompany" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateCompany_Click" ValidationGroup="detailCompany" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelCompany_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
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

                   
                </asp:Panel>
                <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                            <td colspan="3" class="col-12 col-sm-6">
                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                                <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            </td>
                 </tr>
            </table>



        </InsertItemTemplate>

        <%-- edit item template --%>
        <EditItemTemplate>
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSourceTable" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
            <asp:HiddenField ID="txtRequestDate" runat="server" Value='<%# Bind("Creation_Date") %>' />
            <asp:HiddenField ID="txtOrgStructDept" runat="server" />
            <asp:HiddenField ID="txtReportingTo" runat="server" />
            <asp:HiddenField ID="txtRequestType" runat="server" Value='<%# Bind("Request_Type") %>' />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">

                    <asp:Button ID="btnLockModeUser" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockModeUser_Click" CausesValidation="false" />
                    <asp:Button ID="btnAccessRight" runat="server" Style="display: none" Text="Access Rights" class="cssButtonMid" OnClick="btnAccessRights_Click" />
                    <asp:Button ID="btnSaveUser" runat="server" CommandName="Update" Text="Save" class="cssButtonMid" />
                    <asp:Button ID="btnSaveNewUser" runat="server" Style="display: none" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="cssButton" OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnDeleteUser" runat="server" Text="Deactivate User" class="cssButtonMid" OnClick="btnDeleteUser_Click" CausesValidation="false" />
                    <asp:Button ID="btnAcknowledge" runat="server" Style="display: none" Text="Acknowledge" class="cssButtonMid" OnClick="btnAcknowledge_Click" />
                    <asp:Button ID="btnAddNewUser" runat="server" Style="display: none" Text="Add New" class="cssButton" OnClick="btnAddNewUser_Click" />
                    <asp:Button ID="btnCopyProfile" runat="server" Style="display: none" Text="Copy Profile" class="cssButtonMid" OnClick="btnCopyProfile_Click" />
                    <asp:Button ID="btnReactivateUser" runat="server" Text="Reactivate User" class="cssButtonMid" OnClick="btnReactivateUser_Click" />
                    <asp:Button ID="btnResetPassword" runat="server" Style="display: none;" Text="Reset Password" class="cssButtonMid" OnClick="btnResetPassword_Click" />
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
                            <asp:Label ID="lblRequestID" runat="server" Text="Request ID" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtRequestID" runat="server" Text='<%# Bind("Request_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true" />
                        </td>

                    </tr>
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRequestDate" runat="server" Text="Request Date" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtRequestDateDisplay" runat="server" Text='<%# Bind("Creation_Date") %>' Style="width: 100%; max-width: 120px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true" />
                        </td>

                    </tr>
                </asp:Panel>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="200px" ID="lblUserID" runat="server" Text="User ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtUserID" runat="server" Value='<%# Bind("User_ID") %>' />
                        <asp:HiddenField ID="txtDeptApproverEmpID" runat="server" Value='<%# Bind("Dept_Approver_Emp_ID") %>' />

                        <asp:TextBox ID="txtLoginUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Style="width: 100%; max-width: 200px;" ReadOnly="true" class="cssTextBoxReadOnly" />
                    </td>
                </tr>

                <asp:Panel ID="pnlUserStatus" runat="server" Visible="false">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblStatus" runat="server" Text="Account Status" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:HiddenField ID="hdnddlStatus" runat="server" Value='<%# Bind("Is_Active")%>' OnValueChanged="hdnddlStatus_OnValueChanged" />
                            <asp:DropDownList ID="ddlStatus" runat="server" Enabled="false" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" OnDataBound="ddl_DataBound" />
                            <asp:Label ID="lblStatusValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        </td>
                    </tr>
                </asp:Panel>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />
                        <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserName" runat="server" Text="User Name" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 450px;" MaxLength="100" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />

                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmail" runat="server" Text="Email" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 450px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Email Validation --%>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
                    </td>
                </tr>
                <asp:Panel ID="pnlEmailAuthentication" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEmailAuthentication" runat="server" Text="Email for Authentication" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtEmailAuthentication" runat="server" Text='<%# Bind("Email_Authentication") %>' Style="width: 100%; max-width: 450px;" MaxLength="50" class="cssTextBox" />
                            <asp:Label ID="lblEmailAuthenticationValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                            <asp:RegularExpressionValidator ID="revEmailAuthentication" runat="server" ControlToValidate="txtEmailAuthentication" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmailAuthentication" runat="Server" TargetControlID="revEmailAuthentication" />
                        </td>
                    </tr>
                </asp:Panel>
                <asp:Panel ID="pnlPhoneNo" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblPhoneNo" runat="server" Text="Phone No" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" />
                            <asp:Label ID="lblPhoneNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        </td>
                    </tr>
                </asp:Panel>
                <asp:Panel ID="pnlMobileNo" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblMobileNo" runat="server" Text="Mobile No" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtMobileNo" runat="server" Text='<%# Bind("Mobile_No")%>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" />
                            <asp:Label ID="lblMobileNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        </td>
                    </tr>
                </asp:Panel>

                <asp:Panel ID="pnlJobTitle" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblJobTitle" runat="server" Text="Job Title" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtJobTitle" runat="server" Text='<%# Bind("Job_Title")%>' Style="width: 100%; max-width: 200px;" MaxLength="80" class="cssTextBox" />
                            <asp:Label ID="lblJobTitleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        </td>
                    </tr>
                </asp:Panel>

                <tr class="row trRow" runat="server" id="trReportingTo">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdfReportingTo" runat="server" Value='<%# Bind("Dept_Approver_Emp_ID")%>' />
                        <asp:DropDownList ID="lstReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" Style="width: 100%; max-width: 450px;" DataValueField="User_ID" class="cssDropdown" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblLanguage" runat="server" Text="Language" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlLanguage" runat="server" Value='<%# Bind("Culture_Code")%>' />
                        <asp:DropDownList ID="ddlLanguage" runat="server" DataSourceID="dtsLanguageList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" OnDataBound="ddl_DataBound" />
                        <asp:RequiredFieldValidator ID="rfvLanguage" runat="server" ControlToValidate="ddlLanguage" ErrorMessage="Please select Language information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceLanguage" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblLanguageValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr class="row trRow" style="display: none">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblActiveFrom" runat="server" Text="Active From" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" Text='<%# Bind("Active_From") %>' class="cssTextBox datetimepicker" />
                        <asp:Label ID="lblActiveFromValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Active From Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal" />
                        <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format" OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        &nbsp;&nbsp;
            <asp:Label ID="lblActiveUntil" runat="server" Text="Active Until" />
                        &nbsp;&nbsp;
            <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" Text='<%# Bind("Active_Until") %>' class="cssTextBox datetimepicker" />
                        <asp:Label ID="lblActiveUntilValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Active Until Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal" />
                        <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format" OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <!-- Edit -->


                <tr class="row trRow" runat="server" id="trUserGrp">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="Label1" runat="server" Text="User Role" />
                    </td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnAddUserGrp" Text="Add" CausesValidation="false" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeUserGroup" runat="server" TargetControlID="btnAddUserGrp" PopupControlID="pnlUserGroup"
                            OkControlID="btnUserGroupOK" CancelControlID="btnUserGroupCancel"
                            BackgroundCssClass="cssPopupModalBackground" />

                        <asp:Panel ID="pnlUserGroup" runat="server" CssClass="cssModalPopup ModalPopup-custom">
                            <div class="modal-content rounded-0" style="height: 100%;">

                                <div class="modal-header">

                                    <h2 class="modal-title">Select Role</h2>

                                </div>
                                <div class="modal-body modal-scroll">
                                    <div class="container-fluid">
                                        <UserDefined:CustomGridview ID="gvwUserGroup" runat="server"
                                            DataSourceID="dtsUserGroupList"
                                            CellPadding="4"
                                            PagerSettings-Position="Top"
                                            GridLines="Both"
                                            AllowPaging="False"
                                            PageSize="10"
                                            DataKeyNames="Code"
                                            AllowSorting="true"
                                            EmptyDataText="There is no record found"
                                            AutoGenerateColumns="false"
                                            CssClass="table table-bordered table-condensed table-hover"
                                            HeaderStyle-CssClass="cssGridViewHeader"
                                            RowStyle-CssClass="cssGridViewRow"
                                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                            PagerStyle-CssClass="cssGridPager"
                                            OnRowDataBound="gvwUserGroup_RowDataBound"
                                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                            <Columns>
                                                <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" Width="20px" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Role">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription_gvwUserGroup" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                        <asp:HiddenField ID="txtDescription_gvwUserGroup" runat="server" Value='<%# Bind("Description") %>' />
                                                        <asp:HiddenField ID="txtCode_gvwUserGroup" runat="server" Value='<%# Bind("Code") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Description">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemark_gvwUserGroup" Width="450px" runat="server" Text='<%# Bind("Remark") %>' />
                                                        <asp:HiddenField ID="txtRemark_gvwUserGroup" runat="server" Value='<%# Bind("Remark") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </UserDefined:CustomGridview>

                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <div class="mx-auto">

                                        <asp:Button ID="btnUserGroupOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" OnClick="btnUserGroupOK_Click" UseSubmitBehavior="false" />
                                        <asp:Button ID="btnUserGroupCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <UserDefined:CustomGridview ID="gvwUserGroupSelected" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            DataKeyNames="Code"
                            AllowSorting="false"
                            EmptyDataText=""
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            OnRowDataBound="gvwUserGroupSelected_RowDataBound"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                            <Columns>
                                <asp:TemplateField HeaderText="Role">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription_gvwUserGroupSelected" runat="server" Text='<%# Bind("Description") %>' />
                                        <asp:HiddenField ID="txtDescription_gvwUserGroupSelected" runat="server" Value='<%# Bind("Description") %>' />
                                        <asp:HiddenField ID="txtCode_gvwUserGroupSelected" runat="server" Value='<%# Bind("Code") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRemark_gvwUserGroupSelected" runat="server" Text='<%# Bind("Remark") %>' />
                                        <asp:HiddenField ID="txtRemark_gvwUserGroupSelected" runat="server" Value='<%# Bind("Remark") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUserGroupSelectedDelete" Text="Remove" OnClick="btnUserGroupSelectedDelete_Click" CausesValidation="false" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr class="row trRow" runat="server" id="trUserGroup" style="display: none">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserGroup" runat="server" Text="User Group" /></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwDetail" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwDetail_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.UserGroup, "User Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserGroup" DataSourceID="dtsUserGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvUserGroup" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detail" ID="rfvUserGroup2" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup2" runat="Server" TargetControlID="rfvUserGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detail" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEdit_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAdd_Click" ValidationGroup="detail" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdate_Click" ValidationGroup="detail" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancel_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr class="row trRow" runat="server" id="trUserCompGroup">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserCompGroup" runat="server" Text="Company Group" /></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewCompGroup" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewCompGroup_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserCompGroup" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserCompGroup_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.CompGroup, "Asset Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%" ID="ddlUserCompGroup" DataSourceID="dtsUserCompGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailCompGroup" ID="rfvUserCompGroup" runat="server" ControlToValidate="ddlUserCompGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompGroup" runat="Server" TargetControlID="rfvUserCompGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailCompGroup" ID="rfvUserCompGroup2" runat="server" ControlToValidate="ddlUserCompGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserCompGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompGroup2" runat="Server" TargetControlID="rfvUserCompGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailCompGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditCompGroup_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteCompGroup_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddCompGroup_Click" ValidationGroup="detailCompGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateCompGroup_Click" ValidationGroup="detailCompGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelCompGroup_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>


                <tr class="row trRow" runat="server" id="trUserAssetGroup">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserAssetGroup" runat="server" Text="Asset Group" /></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewAssetGroup" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewAssetGroup_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserAssetGroup" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserAssetGroup_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.AssetGroup, "Asset Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserAssetGroup" DataSourceID="dtsUserAssetGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailAssetGroup" ID="rfvUserAssetGroup" runat="server" ControlToValidate="ddlUserAssetGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetGroup" runat="Server" TargetControlID="rfvUserAssetGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailAssetGroup" ID="rfvUserAssetGroup2" runat="server" ControlToValidate="ddlUserAssetGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserAssetGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetGroup2" runat="Server" TargetControlID="rfvUserAssetGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailAssetGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditAssetGroup_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteAssetGroup_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddAssetGroup_Click" ValidationGroup="detailAssetGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateAssetGroup_Click" ValidationGroup="detailAssetGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelAssetGroup_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>


                <tr class="row trRow" runat="server" id="trUserItemGroupAll">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserItemGroupAll" runat="server" Text="Include All Purchase Item Groups under Granted Companies" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlItemGroupAll" runat="server" Value='<%# Bind("Is_All_Groups")%>' OnValueChanged="hdnddlItemGroupAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlItemGroupAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 80px;" class="cssDropdownMandatory" OnDataBound="ddlItemGroupAll_DataBound" OnSelectedIndexChanged="ddlItemGroupAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvItemGroupAll" runat="server" ControlToValidate="ddlItemGroupAll" ErrorMessage="Please select Group information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceItemGroupAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblItemGroupAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr class="row trRow" runat="server" id="trUserItemGroup">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserItemGroup" runat="server" Text="Purchase Item Group" /></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewItemGroup" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewItemGroup_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserItemGroup" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserItemGroup_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ItemGroup, "Purchase Item Group")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserItemGroup" DataSourceID="dtsUserItemGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailItemGroup" ID="rfvUserItemGroup" runat="server" ControlToValidate="ddlUserItemGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserItemGroup" runat="Server" TargetControlID="rfvUserItemGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailItemGroup" ID="rfvUserItemGroup2" runat="server" ControlToValidate="ddlUserItemGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserItemGroup2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserItemGroup2" runat="Server" TargetControlID="rfvUserItemGroup2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailItemGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailItemGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailItemGroup" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditItemGroup_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteItemGroup_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddItemGroup_Click" ValidationGroup="detailItemGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateItemGroup_Click" ValidationGroup="detailItemGroup" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelItemGroup_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>



                <tr class="row trRow" runat="server" id="trUserAssetCategoryAll">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserAssetCategoryAll" runat="server" Text="Include All Asset Categories" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlAssetCategoryAll" runat="server" Value='<%# Bind("Is_All_AssetCategories")%>' OnValueChanged="hdnddlAssetCategoryAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlAssetCategoryAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 80px;" class="cssDropdown" OnDataBound="ddlAssetCategoryAll_DataBound" OnSelectedIndexChanged="ddlAssetCategoryAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvAssetCategoryAll" runat="server" ControlToValidate="ddlAssetCategoryAll" ErrorMessage="Please select Asset Category information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceAssetCategoryAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblAssetCategoryAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>

                <tr class="row trRow" runat="server" id="trUserAssetCategory">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserAssetCategory" runat="server" Text="Asset Category" /></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewAssetCategory" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewAssetCategory_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserAssetCategory" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserAssetCategory_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.AssetCategory, "Asset Category")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserAssetCategory" DataSourceID="dtsUserAssetCategoryList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailAssetCategory" ID="rfvUserAssetCategory" runat="server" ControlToValidate="ddlUserAssetCategory" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Group information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetCategory" runat="Server" TargetControlID="rfvUserAssetCategory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailAssetCategory" ID="rfvUserAssetCategory2" runat="server" ControlToValidate="ddlUserAssetCategory" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserAssetCategory2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserAssetCategory2" runat="Server" TargetControlID="rfvUserAssetCategory2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailAssetCategory" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetCategory" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailAssetCategory" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditAssetCategory_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteAssetCategory_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddAssetCategory_Click" ValidationGroup="detailAssetCategory" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateAssetCategory_Click" ValidationGroup="detailAssetCategory" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelAssetCategory_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>

                <tr class="row trRow" runat="server" id="trUserLocationAll">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserLocationAll" runat="server" Text="Include All Locations" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlLocationAll" runat="server" Value='<%# Bind("Is_All_Locations")%>' OnValueChanged="hdnddlLocationAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlLocationAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 80px;" class="cssDropdown" OnDataBound="ddlLocationAll_DataBound" OnSelectedIndexChanged="ddlLocationAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvLocationAll" runat="server" ControlToValidate="ddlLocationAll" ErrorMessage="Please select Group information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceLocationAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblLocationAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>


                <tr class="row trRow" runat="server" id="trUserLocation">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserLocation" runat="server" Text="Location" /></td>
                    <td class="col-12 col-md-9">
                        <asp:UpdatePanel ID="udpTree" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:HiddenField runat="server" ID="hdnAccessCheckUpdate" Value="" />
                                <asp:TreeView runat="server" ID="tvUserLocationUpdate"
                                    PopulateNodesFromClient="true" EnableClientScript="true"
                                    ShowCheckBoxes="All" EnableViewState="true" ShowExpandCollapse="true"
                                    OnTreeNodePopulate="treAccess_TreeNodePopulate"
                                    OnTreeNodeCollapsed="treAccess_TreeNodeCollapsed"
                                    OnTreeNodeExpanded="treAccess_TreeNodeExpanded"
                                    OnTreeNodeCheckChanged="treAccess_TreeNodeCheckChanged">
                                </asp:TreeView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnCheck" EventName="click" />
                            </Triggers>
                        </asp:UpdatePanel>

                        <asp:Button ID="btnCheck" runat="server" CausesValidation="false" Style="display: none" />
                    </td>
                </tr>

                <tr class="row trRow" runat="server" id="trUserCompanyAll">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserCompanyAll" runat="server" Text="Include All Companies" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="hdnddlCompanyAll" runat="server" Value='<%# Bind("Is_All_Companies")%>' OnValueChanged="hdnddlCompanyAll_OnValueChanged" />
                        <asp:DropDownList ID="ddlCompanyAll" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 80px;" class="cssDropdownMandatory" OnDataBound="ddlCompanyAll_DataBound" OnSelectedIndexChanged="ddlCompanyAll_SelectedIndexChanged" AutoPostBack="true" />
                        <asp:RequiredFieldValidator ID="rfvCompanyAll" runat="server" ControlToValidate="ddlCompanyAll" ErrorMessage="Please select Group information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCompanyAll" runat="Server" TargetControlID="rfvLanguage" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:Label ID="lblCompanyAllValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>

                <tr class="row trRow" runat="server" id="trUserCompany">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblUserCompany" runat="server" Text="Company"></asp:Label></td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNewCompany" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNewCompany_Click" CausesValidation="false" />
                        <UserDefined:CustomGridview ID="gvwUserCompany" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            OnRowDataBound="gvwUserCompany_RowDataBound"
                            RowStyle-VerticalAlign="Top" Style="min-width: 400px;">
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.Company, "Company")%></HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="height: 20px;"><%# Eval("Description")%></div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList runat="server" Style="width: 100%;" ID="ddlUserCompany" DataSourceID="dtsUserCompanyList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                                            <asp:ListItem />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ValidationGroup="detailCompany" ID="rfvUserCompany" runat="server" ControlToValidate="ddlUserCompany" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select Company information")%>' Display="None" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompany" runat="Server" TargetControlID="rfvUserCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ValidationGroup="detailCompany" ID="rfvUserCompany2" runat="server" ControlToValidate="ddlUserCompany" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyDuplicate, "Company information already exist")%>' Display="None" OnServerValidate="rfvUserCompany2_ServerValidate" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserCompany2" runat="Server" TargetControlID="rfvUserCompany2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Caption.ActiveFrom, "Active From")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                                            TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveFrom" ValidationGroup="detailCompany" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false" Visible="false">
                                    <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                                    <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox datetimepicker" />
                                        <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                                            TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                                        <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                        <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompany" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display="None" ControlToValidate="txtActiveUntil" ValidationGroup="detailCompany" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonEdit, "Edit") %>' OnClick="btnDetailEditCompany_Click" CausesValidation="false" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonDelete, "Delete") %>' OnClick="btnDetailDeleteCompany_Click" CausesValidation="false" />
                                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                                        <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
                                            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel"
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
                                                            <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?") %>' />

                                                            <div class="d-flex modal-btn-panel">
                                                                <div class="mx-auto">
                                                                    <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                                                    <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAdd, "Add") %>' OnClick="btnDetailAddCompany_Click" ValidationGroup="detailCompany" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonUpdate, "Update") %>' OnClick="btnDetailUpdateCompany_Click" ValidationGroup="detailCompany" />
                                        <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' OnClick="btnDetailCancelCompany_Click" CausesValidation="false" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>
                    </td>
                </tr>


                <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory input datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />

                            <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal" />
                            <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                            <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE" Width="60px" class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                            <asp:Label ID="lblEffectiveDateValueChanged" runat="server" Text="*" CssClass="cssLabelOK" Visible="False" />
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
                   
                </asp:Panel>

                <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" MaxLength="500" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                            <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>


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

                <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
                --%>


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
    <script type="text/javascript">
        function ValidateEndDate(sender, args) {
            var txt1 = document.getElementById(sender.controltovalidate.replace("txtActiveUntil", "txtActiveFrom"));
            var txt2 = document.getElementById(sender.controltovalidate);
            args.IsValid = txt1.value == "" || (CompareDate(txt1.value, txt2.value) <= 0);
        }

        function selectAll(sender, mode) {
            try {
                var parent = sender.parentNode.parentNode;
                var chk = parent.getElementsByTagName("input");
                for (var i = 0; i < chk.length; i++) {
                    chk[i].checked = mode == 0 ? false : (mode == 1 ? true : !chk[i].checked);
                }
            } catch (e) {
                alert(e.message);
            }
        }



        function checkboxRefresh() {
            var btnSave = document.getElementById("<%= CType(frmUser.FindControl("btnSaveUser"), Button).ClientID%>");
            var tree
            try {
                tree = document.getElementById("<%=CType(IIf(frmUser.FindControl("tvUserLocation") Is Nothing, frmUser.FindControl("tvUserLocationUpdate"), frmUser.FindControl("tvUserLocation")), TreeView).ClientID%>");

            }
            catch (Error) {
                //srcElement is failing, objElement is null.
            }

            if (tree != null) {
                var inputs = tree.getElementsByTagName("input");

                for (var i = 0; i < inputs.length; i++) {
                    inputs[i].disabled = btnSave.disabled;
                }
            }

        }

        function TreeViewCheckBoxClicked(btnCheckId, Check_Event) {
            var objElement;
            var btnCheck = document.getElementById(btnCheckId);
            var hdnAccessCheck
            try {
                hdnAccessCheck = document.getElementById("<%= IIf(frmUser.FindControl("hdnAccessCheck") Is Nothing, frmUser.FindControl("hdnAccessCheckUpdate"), frmUser.FindControl("hdnAccessCheck")).ClientID %>");
            }
            catch (Error) {
                //srcElement is failing, objElement is null.
            }


            try {
                // Get the element which fired the event.
                objElement = window.event.srcElement;
            }
            catch (Error) {
                //srcElement is failing, objElement is null.
            }
            if (objElement != null) {
                // If the element is a checkbox do postback.
                if (objElement.tagName == "INPUT" && objElement.type == "checkbox") {
                    //__doPostBack("", "");
                    hdnAccessCheck.value = "1";
                    btnCheck.click();
                }
            }
            else {
                //    If the srcElement is failing due to browser incompatibility determine 
                // whether the element is and HTML input element and do postback.
                if (Check_Event != null) {
                    if (Check_Event.target.toString() == "[object HTMLInputElement]") {
                        //__doPostBack("", "");
                        hdnAccessCheck.value = "1";
                        btnCheck.click();
                    }
                }
            }
        }

        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(checkboxRefresh);
        Sys.Application.add_init(checkboxRefresh);


    </script>
</asp:Content>



