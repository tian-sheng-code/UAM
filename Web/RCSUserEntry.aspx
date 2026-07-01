<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RCSUserEntry.aspx.vb" Inherits="RCSUserEntry" ValidateRequest="false" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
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

    <%-- User ID Validation --%>
    <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="RCS" TypeName="RCSManager"
        SelectMethod="GetUser"
        InsertMethod="InsertUpdateUser"
        UpdateMethod="InsertUpdateUser"
        DeleteMethod="DeleteUser">        
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrUserID" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrSourceTableType" QueryStringField="sourceTable" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
            <asp:Parameter Name="rStrConnString" Type="String" DefaultValue="" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="RCSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsRoleList" runat="server" SelectMethod="GetRoleList" TypeName="RCSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- User Name Validation --%>
    <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptList" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrOrgStructCode" QueryStringField="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsCompanyList" runat="server" SelectMethod="GetCompanyList" TypeName="RCSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODUserList" TypeName="RCSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsUserRole" runat="server" SelectMethod="GetRoleList" TypeName="RCSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" style="width: 100%;">
        <%-- insert item template --%>
        <insertitemtemplate>
            <asp:HiddenField ID="txtSourceTable" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" />
            <asp:HiddenField ID="txtSaveNew"     runat="server" />
            <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
            <asp:HiddenField ID="txtEmpGroup"    runat="server" Value='<%# Bind("Employee_Group") %>' />
            <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/>
            
          <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>

        <div class="buttons" style="margin-bottom: 7px;">
            <div class="btn-group-customize btn-group">
                <asp:Button ID="btnSaveUser" runat="server" CommandName="Insert" Text="Save" class="cssButtonMid" />
                <asp:Button ID="btnSaveNewUser" runat="server" Style="display: none" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="cssButton" OnClick="btnSubmit_Click" />      
                <asp:Button ID="btnHelp" runat="server" Text="Help" class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                <asp:Button ID="btnCloseUser" runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
            </div>
        </div>


            <table style="width:100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="200px" ID="lblUserID" runat="server" Text="User ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                    <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
                               
                        <div class="input-group">
                            <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory"  />
                                <div class="input-group-append">
                                    <UserDefined:GridPopup ID="gppUser"
                                    Popup_URL="popup_pages/EmployeeList.aspx"
                                    Popup_WindowName="UserWindow"
                                    Popup_Width="790px"
                                    Popup_Height="485px"
                                    Popup_Left="100px"
                                    Popup_Top="100px"
                                    Parameter_Value1="RCS"
                                    Button_CSS="cssButtonPopUp"
                                    AutoPostBack="True"
                                    TargetControlID="ctl00_cphBody_frmUser_txtSelectedUserID"
                                    runat="server" />
                                </div>
                            </div>
                        <asp:Label ID="lblAuto" runat="server" Text="(auto)" Visible="false" />
                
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
                        <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxMandatory" />
                  
                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblFullName" runat="server" Text="Bank Account Name"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtFullName" runat="server" Text='<%# Bind("Full_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxMandatory" />
                    
                        <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName" ErrorMessage="Please enter Full Name information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceFullName" runat="Server" TargetControlID="rfvFullName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow" runat="server" id="trBankAccountNo">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBank_Account_No" runat="server" Text="Bank Account No"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBank_Account_No" runat="server" Text='<%# Bind("Bank_Account_No") %>' Style="width: 100%; max-width: 300px;" MaxLength="30" class="cssTextBoxMandatory" />
                        <asp:RequiredFieldValidator ID="rfvBank_Account_No" runat="server" ControlToValidate="txtBank_Account_No" ErrorMessage="Please enter Bank Account No information" Display="none"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_No" runat="Server" TargetControlID="rfvBank_Account_No" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow" runat="server" id="trBankCode">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBankCode" runat="server" Text="Bank Code"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBank_Code" runat="server" Text='<%# Bind("Bank_Code") %>' Style="width: 100%; max-width: 300px;" MaxLength="30" class="cssTextBoxMandatory" />
                        <asp:RequiredFieldValidator ID="rfvBank_Code" runat="server" ControlToValidate="txtBank_Code" ErrorMessage="Please enter Bank Code information" Display="none"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Code" runat="Server" TargetControlID="rfvBank_Code" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow" runat="server" id="trBranchCode">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBranchCode" runat="server" Text="Branch Code"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBranch_Code" runat="server" Text='<%# Bind("Branch_Code") %>' Style="width: 100%; max-width: 300px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <asp:RequiredFieldValidator ID="rfvBranch_Code" runat="server" ControlToValidate="txtBranch_Code" ErrorMessage="Please enter Branch Code information" Display="none"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBranch_Code" runat="Server" TargetControlID="rfvBranch_Code" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblEmail" runat="server" Text="Email" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
                     
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
                    </td>
                </tr>
                <tr style ="display:none">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblADAccount" runat="server" Text="AD Account"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtADAccount" runat="server" Text='<%# Bind("Account_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory"  />
                        <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account information" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount1" runat="Server" TargetControlID="rfvADAccount" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revADAccount" ControlToValidate="txtADAccount" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount2" runat="Server" TargetControlID="revADAccount" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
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
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblActive" runat="server" Text="Active" style="display:none;"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:CheckBox ID="chkActive" runat="server" Text="Active" Checked='<%# Bind("Status_User") %>' Enabled="false"  />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblPhoneNo" runat="server" Text="Phone No" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBox" Visible="false"/>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblMobileNo" runat="server" Text="Mobile No" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtMobileNo" runat="server" Text='<%# Bind("Mobile_No") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBox" Visible="false"/>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr style="display:none">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblRole" runat="server" Text="Role"/>
                    </td>
                    <td>
                        <asp:DropDownList ID="lstRole" runat="server" DataSourceID="dtsRoleList"  DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Role_ID") %>' OnDataBound="lstRole_DropDownCode_DataBound" >
                        </asp:DropDownList>
                  
                        <asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="lstRole" ErrorMessage="Please select Role" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRole" runat="Server" TargetControlID="rfvRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                    <td class="cssLabel col-12 col-sm-6 inlineLabel"></td>
                    <td ></td>
                </tr>
                <tr class="row trRow" runat="server" id="trUserGrp">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="Label1" runat="server" Text="User Role" />
                    </td>
                    <td class="col-12 col-md-9">
                           
                                         <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnUserRoleAdd" Text="Add/Change" CausesValidation="false" />
                                            <ajaxToolkit:ModalPopupExtender ID="mpeCompany" runat="server" TargetControlID="btnUserRoleAdd" PopupControlID="pnlUserRole"
                                            OkControlID="btnUserRoleOK" CancelControlID="btnUserRoleCancel"
                                            BackgroundCssClass="cssPopupModalBackground" />
                                        <asp:Panel ID="pnlUserRole" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                                            <div class="modal-content rounded-0" style="height: 100%;">
                                               <div class="modal-header">
                                                   <h2 class="modal-title">Select User Role</h2>
                                               </div>
                                               <div class="modal-body modal-scroll">
                                                   <div class="container-fluid">
                                                    <UserDefined:CustomGridview ID="gvwUserRole" runat="server"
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
                                                        OnRowDataBound="gvwUserRole_RowDataBound"
                                                        DataSourceID="dtsUserRole"
                                                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" runat="server" Width="20px" onclick ="SingleCheckboxCheck(this)" />

                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Role">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRoleName_gvwUserRole" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                                    <asp:HiddenField ID="txtRoleID_gvwUserRole" runat="server" Value='<%# Bind("Code") %>' />
                                              
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRoleDscpt_gvwUserRole"  runat="server" Text='<%# Bind("Remark") %>'/>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </UserDefined:CustomGridview>
                                                   </div>
                                                    <div class="modal-footer">
                                                        <div class="mx-auto">
                                                            <asp:Button ID="btnUserRoleOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" OnClick="btnUserRoleOK_Click" UseSubmitBehavior="false" />
                                                            <asp:Button ID="btnUserRoleCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" UseSubmitBehavior="false" />
                                                        </div>
                                                    </div>
                                                </div> 
                                            </div>
                                        </asp:Panel>
                                      
                                          <UserDefined:CustomGridview id="gvwUserRoleSelected" runat="server" 
                                  CellPadding="4"  
                                  PagerSettings-Position="Top"                   
                                  GridLines="Both" 
                                  AllowPaging="False" 
                                  PageSize="10"
                                  AllowSorting="False"
                                  DataKeyNames="Code"
                                  EmptyDataText="There is no record found"                                           
                                  AutoGenerateColumns="False"                                                                                 
                                  CssClass="table table-bordered table-condensed table-hover" 
                                  HeaderStyle-CssClass="cssGridViewHeader" 
                                  RowStyle-CssClass="cssGridViewRow"
                                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                  PagerStyle-CssClass="cssGridPager"
                                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                  OnRowDataBound="gvwUserRoleSelected_RowDataBound">            
                                        <Columns> 
                                            <asp:TemplateField HeaderText="Role">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbRoleName_gvwUserRoleSelected" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                    <asp:HiddenField ID="hdRoleID_gvwUserRoleSelected" runat="server" Value='<%# Bind("Code") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbRoleDscpt_gvwUserRoleSelected" runat="server" Text='<%# Bind("Remark") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                      </Columns>  
                                    </UserDefined:CustomGridview>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblJobTitle" runat="server" Text="Job Title" Visible="false" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtJobTitle" runat="server" Text='<%# Bind("Job_Title") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBox" Visible="false"/>
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblDepartment" runat="server" Text="Role"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstDepartment" runat="server" DataSourceID="dtsDepartmentList"  DataTextField="Dept_Description" DataValueField="Dept_Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" OnDataBound="lstDepartment_DropDownCode_DataBound" Enabled="false">
                        </asp:DropDownList>
                  
                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please select Department" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
               
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblJoinedDate" runat="server" Text="Joined Date" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtJoinedDate" runat="server" Width="100px" MaxLength="11"  class="datetimepicker cssTextBox" OnTextChanged="txtJoinedDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Joined_Date") %>' Visible="false"/>
                  
                        <ajaxToolkit:CalendarExtender ID="cexJoinedDate" runat="server" PopupButtonID="imgCalJoinedDate" TargetControlID="txtJoinedDate" CssClass="cssCal"/>
                        <asp:Image ID="imgCalJoinedDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible="false" Style="display: none;"/>
                        <asp:CustomValidator ID="cvJoinedDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvJoinedDate_OnServerValidate" Display="None" ControlToValidate="txtJoinedDate" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDate" runat="Server" TargetControlID="cvJoinedDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblConfirmationDate" runat="server" Text="Confirmation" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:CheckBox ID="chkConfirmation" runat="server" Text="" Checked='<%# Bind("Confirmation") %>'  Visible="false"/>
                        <asp:TextBox ID="txtConfirmationDate" runat="server" Width="100px" MaxLength="11"  class="datetimepicker cssTextBox" OnTextChanged="txtConfirmationDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Confirmation_Date") %>' Visible="false"/>
                  
                        <ajaxToolkit:CalendarExtender ID="cexConfirmationDate" runat="server" PopupButtonID="imgCalConfirmationDate" TargetControlID="txtConfirmationDate" CssClass="cssCal"/>
                        <asp:Image ID="imgCalConfirmationDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible="false" Style="display: none;"/>
                        <asp:CustomValidator ID="cvConfirmationDate" runat="server" ErrorMessage="Please enter Confirmation Date in dd/mmm/yyyy format"  OnServerValidate="cvConfirmationDate_OnServerValidate" Display="None" ControlToValidate="txtConfirmationDate" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceConfirmationDate" runat="Server" TargetControlID="cvConfirmationDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblResignationDate" runat="server" Text="Resignation Date" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtResignationDate" runat="server" Width="100px" MaxLength="11"  class="datetimepicker cssTextBox" OnTextChanged="txtResignationDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Resignation_Date") %>' Visible="false"/>
                 
                        <ajaxToolkit:CalendarExtender ID="cexResignationDate" runat="server" PopupButtonID="imgCalResignationDate" TargetControlID="txtResignationDate" CssClass="cssCal"/>
                        <asp:Image ID="imgCalResignationDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible="false" Style="display: none;"/>
                        <asp:CustomValidator ID="cvResignationDate" runat="server" ErrorMessage="Please enter Resignation Date in dd/mmm/yyyy format"  OnServerValidate="cvResignationDate_OnServerValidate" Display="None" ControlToValidate="txtResignationDate" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceResignationDate" runat="Server" TargetControlID="cvResignationDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                    <td class="cssLabel col-12 col-sm-6 inlineLabel"></td>
                    <td ></td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblAllowLogin" runat="server" Text="Allow Login" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:CheckBox ID="chkAllowLogin" runat="server" Text="" Checked='<%# Bind("Allow_Login") %>'  Visible="false" />
                    </td>
                    <td class="cssLabel col-12 col-sm-6 inlineLabel"></td>
                    <td ></td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCompany" runat="server" Text="Company" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsCompanyList"  DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Company_ID") %>' OnDataBound="lstCompany_DropDownCode_DataBound" Visible="false" >
                        </asp:DropDownList>
               
                        <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="lstCompany" ErrorMessage="Please select Company" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCompany" runat="Server" TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblHOD" runat="server" Text="HOD" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList"  DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown"  OnDataBound="lstHOD_DropDownCode_DataBound" Visible="false" >
                        </asp:DropDownList>
              
                        <asp:RequiredFieldValidator ID="rfvHOD" runat="server" ControlToValidate="lstHOD" ErrorMessage="Please select HOD" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceHOD" runat="Server" TargetControlID="rfvHOD" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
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
            </table>
        
        </insertitemtemplate>
        <%-- edit item template --%>
        <edititemtemplate>
            <asp:HiddenField ID="txtSourceTable" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server"  />
            <asp:HiddenField ID="txtSaveNew"     runat="server" />
            <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
            <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
            <asp:HiddenField ID="txtRequestDate"     runat="server" Value='<%# Bind("Creation_Date") %>' />
            <asp:HiddenField ID="txtRequestType"   runat="server" Value='<%# Bind("Request_Type") %>'/>
            <asp:HiddenField ID="txtEmpGroup"    runat="server" Value='<%# Bind("Employee_Group") %>' />
            <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/>
            
          <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>

        <div class="buttons" style="margin-bottom: 7px;">
            <div class="btn-group-customize btn-group">
                <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"        class="cssButton"    CommandArgument="View"         OnClick="btnLockModeUser_Click" CausesValidation="false"/>
                <asp:Button ID="btnSaveUser"      runat="server"                           Text="Save"          class="cssButtonMid"     OnClick="btnSaveUser_Click" />
                <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update"    Text="Save & New"    class="cssButtonMid"           CommandArgument="SaveNew"/>
                <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"           class="cssButton"                                   OnClick="btnSubmit_Click" />
                <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"  class="cssButtonMid"                                OnClick="btnDeleteUser_Click"  />
                <asp:Button ID="btnAcknowledge"   runat="server" Style="display: none"  Text="Acknowledge"      class="cssButtonMid"                                OnClick="btnAcknowledge_Click" />
                <asp:Button ID="btnAddNewUser"    runat="server" Style="display: none"  Text="Add New"          class="cssButton"                                   OnClick="btnAddNewUser_Click" />
                <asp:Button ID="btnCopyProfile"   runat="server" Style="display: none"  Text="Copy Profile"     class="cssButtonMid"                                OnClick="btnCopyProfile_Click"/>
                <asp:Button ID="btnReactivateUser" runat="server"                       Text="Reactivate User"  class="cssButtonMid"                                OnClick="btnReactivateUser_Click" CausesValidation="false"/>
                <asp:Button ID="btnResetPassword" runat="server" Style="display: none"  Text="Reset Password"   class="cssButtonMid"                                OnClick="btnResetPassword_Click"/>
                <asp:Button ID="btnAuditUser"     runat="server" Style="display: none"  Text="Audit"            class="cssButton"                                   OnClick="btnAuditUser_Click"/>
                <asp:Button ID="btnPrintUser"     runat="server"                        Text="Print"            class="cssButtonMid"                                   OnClick="btnPrintUser_Click"/>
                <asp:Button ID="btnHelp"          runat="server"                        Text="Help"             class="cssButton"     CausesValidation="False"      OnClick="btnHelp_Click" />
                <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel"   Text="Close"            class="cssButton"     CausesValidation="False"      OnClick="btnCloseUser_Click"  />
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
                        <asp:label width="180px" ID="lblUserID" runat="server" Text="User ID"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Style="width: 100%; max-width: 120px;" MaxLength="12" class="cssTextBoxMandatory" ReadOnly="false"  />
                        <asp:HiddenField ID="txtUserIDO"   runat="server" Value='<%# Bind("User_ID") %>'/>
                   
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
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
                        <asp:label ID="lblFullName" runat="server" Text="Bank Account Name"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtFullName" runat="server" Text='<%# Bind("Full_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblFullNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    
                        <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName" ErrorMessage="Please enter Full Name information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceFullName" runat="Server" TargetControlID="rfvFullName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                    <td class="cssLabel col-12 col-sm-6 inlineLabel"></td>
                    <td ></td>
                </tr>
                <tr class="row trRow" runat="server" id="trBankAccountNo">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBank_Account_No" runat="server" Text="Bank Account No"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBank_Account_No"  runat="server" Text='<%# Bind("Bank_Account_No") %>' Style="width: 100%; max-width: 300px;" MaxLength="30" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblBankAccountNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <asp:RequiredFieldValidator ID="rfvBank_Account_No" runat="server" ControlToValidate="txtBank_Account_No" ErrorMessage="Please enter Bank Account No information" Display="none"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_No" runat="Server" TargetControlID="rfvBank_Account_No" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr runat="server"  class="row trRow" id="trBankCode">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBank_Code" runat="server" Text="Bank Code"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBank_Code"  runat="server" Text='<%# Bind("Bank_Code") %>' Style="width: 100%; max-width: 300px;" MaxLength="30" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblBankCodeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <asp:RequiredFieldValidator ID="rfvBank_Code" runat="server" ControlToValidate="txtBank_Code" ErrorMessage="Please enter Bank Code information" Display="none"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Code" runat="Server" TargetControlID="rfvBank_Code" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr runat="server" class="row trRow" id="trBranchCode">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBranch_Code" runat="server" Text="Branch Code"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBranch_Code"  runat="server" Text='<%# Bind("Branch_Code") %>' Style="width: 100%; max-width: 300px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblBranchCodeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <asp:RequiredFieldValidator ID="rfvBranch_Code" runat="server" ControlToValidate="txtBranch_Code" ErrorMessage="Please enter Branch Code information" Display="none"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBranch_Code" runat="Server" TargetControlID="rfvBranch_Code" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblEmail" runat="server" Text="Email"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 300px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Email Validation --%>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
                    </td>
                </tr>
                <tr style="display:none"  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblADAccount" runat="server" Text="AD Account"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtADAccount" runat="server" Text='<%# Bind("Account_Name") %>' Style="width: 100%; max-width: 100px;" MaxLength="50" class="cssTextBoxReadOnly" readonly="true" />
      
                        <asp:Label ID="lblADAccountValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxMandatory" ReadOnly="false" />
                        <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
               
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblActive" runat="server" Text="Active" style="display:none;"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:CheckBox ID="chkActive" runat="server" Text="Active" Checked='<%# Bind("Status_User") %>' Enabled="false"  />
                        <asp:Label ID="lblActiveValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblPhoneNo" runat="server" Text="Phone No" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBox" Visible="false"/>
                        <asp:Label ID="lblPhoneNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblMobileNo" runat="server" Text="Mobile No" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtMobileNo" runat="server" Text='<%# Bind("Mobile_No") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBox"  Visible="false"/>
                        <asp:Label ID="lblMobileNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr class="row trRow" style="display:none">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblRole" runat="server" Text="Role"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtRole" runat="server" Value='<%# Bind("Role_ID") %>' OnValueChanged="txtRole_OnValueChanged"  />
                        <asp:DropDownList ID="lstRole" runat="server" DataSourceID="dtsRoleList"  DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" OnDataBound="lstRole_DropDownCode_DataBound" >
                        </asp:DropDownList>
                        <asp:Label ID="lblRoleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    
                        <asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="lstRole" ErrorMessage="Please select Role" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRole" runat="Server" TargetControlID="rfvRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow" runat="server" id="trUserGrp">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="Label1" runat="server" Text="User Role" />
                    </td>
                    <td class="col-12 col-md-9">
                           
                                         <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnUserRoleAdd" Text="Add/Change" CausesValidation="false" />
                                            <ajaxToolkit:ModalPopupExtender ID="mpeCompany" runat="server" TargetControlID="btnUserRoleAdd" PopupControlID="pnlUserRole"
                                            OkControlID="btnUserRoleOK" CancelControlID="btnUserRoleCancel"
                                            BackgroundCssClass="cssPopupModalBackground" />
                                        <asp:Panel ID="pnlUserRole" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                                            <div class="modal-content rounded-0" style="height: 100%;">
                                               <div class="modal-header">
                                                   <h2 class="modal-title">Select User Role</h2>
                                               </div>
                                               <div class="modal-body modal-scroll">
                                                   <div class="container-fluid">
                                                    <UserDefined:CustomGridview ID="gvwUserRole" runat="server"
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
                                                        OnRowDataBound="gvwUserRole_RowDataBound"
                                                        DataSourceID="dtsUserRole"
                                                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" runat="server" Width="20px" onclick ="SingleCheckboxCheck(this)" />

                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Role">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRoleName_gvwUserRole" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                                    <asp:HiddenField ID="txtRoleID_gvwUserRole" runat="server" Value='<%# Bind("Code") %>' />
                                              
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRoleDscpt_gvwUserRole"  runat="server" Text='<%# Bind("Remark") %>'/>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </UserDefined:CustomGridview>
                                                   </div>
                                                    <div class="modal-footer">
                                                        <div class="mx-auto">
                                                            <asp:Button ID="btnUserRoleOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" OnClick="btnUserRoleOK_Click" UseSubmitBehavior="false" />
                                                            <asp:Button ID="btnUserRoleCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" UseSubmitBehavior="false" />
                                                        </div>
                                                    </div>
                                                </div> 
                                            </div>
                                        </asp:Panel>
                                      
                                          <UserDefined:CustomGridview id="gvwUserRoleSelected" runat="server" 
                                  CellPadding="4"  
                                  PagerSettings-Position="Top"                   
                                  GridLines="Both" 
                                  AllowPaging="False" 
                                  PageSize="10"
                                  AllowSorting="False"
                                  DataKeyNames="Code"
                                  EmptyDataText="There is no record found"                                           
                                  AutoGenerateColumns="False"                                                                                 
                                  CssClass="table table-bordered table-condensed table-hover" 
                                  HeaderStyle-CssClass="cssGridViewHeader" 
                                  RowStyle-CssClass="cssGridViewRow"
                                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                  PagerStyle-CssClass="cssGridPager"
                                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                  OnRowDataBound="gvwUserRoleSelected_RowDataBound">            
                                        <Columns> 
                                            <asp:TemplateField HeaderText="Role">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbRoleName_gvwUserRoleSelected" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                                    <asp:HiddenField ID="hdRoleID_gvwUserRoleSelected" runat="server" Value='<%# Bind("Code") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbRoleDscpt_gvwUserRoleSelected" runat="server" Text='<%# Bind("Remark") %>'/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                      </Columns>  
                                    </UserDefined:CustomGridview>
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblJobTitle" runat="server" Text="Job Title" Visible="false" />
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtJobTitle" runat="server" Text='<%# Bind("Job_Title") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBox"  Visible="false" />
                        <asp:Label ID="lblJobTitleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblDepartment" runat="server" Text="Role"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtDepartment" runat="server" Value='<%# Bind("Department_ID") %>' OnValueChanged="txtDepartment_OnValueChanged"  />
                        <asp:DropDownList ID="lstDepartment" runat="server" DataSourceID="dtsDepartmentList"  DataTextField="Dept_Description" DataValueField="Dept_Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" OnDataBound="lstDepartment_DropDownCode_DataBound" Enabled="false"  >
                        </asp:DropDownList>
                        <asp:Label ID="lblDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- UserGroup Validation --%>
                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please select Department" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblJoinedDate" runat="server" Text="Joined Date" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtJoinedDate" runat="server"  Width="100px" MaxLength="11"  class="datetimepicker cssTextBox" OnTextChanged="txtJoinedDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Joined_Date") %>'  Visible="false"/>
                        <asp:Label ID="lblJoinedDateValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Active From Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexJoinedDate" runat="server" PopupButtonID="imgCalJoinedDate" TargetControlID="txtJoinedDate" CssClass="cssCal"/>
                        <asp:Image ID="imgCalJoinedDate" ImageUrl="~/images/calendar/calendar.jpg" Style="display:none;"  runat="server" Visible="false"/>
                        <asp:CustomValidator ID="cvJoinedDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvJoinedDate_OnServerValidate" Display="None" ControlToValidate="txtJoinedDate" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDate" runat="Server" TargetControlID="cvJoinedDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblConfirmationDate" runat="server" Text="Confirmation" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:CheckBox ID="chkConfirmation" runat="server" Text="" Checked='<%# Bind("Confirmation") %>'  Visible="false" />
                        <asp:TextBox ID="txtConfirmationDate" runat="server"  Width="100px" MaxLength="11"  class="cssTextBox datetimepicker" OnTextChanged="txtConfirmationDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Confirmation_Date") %>' Visible="false"/>
                        <asp:Label ID="lblConfirmationDateValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Active From Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexConfirmationDate" runat="server" PopupButtonID="imgCalConfirmationDate" TargetControlID="txtConfirmationDate" CssClass="cssCal"/>
                        <asp:Image ID="imgCalConfirmationDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display:none;"  Visible="false"/>
                        <asp:CustomValidator ID="cvConfirmationDate" runat="server" ErrorMessage="Please enter Confirmation Date in dd/mmm/yyyy format"  OnServerValidate="cvConfirmationDate_OnServerValidate" Display="None" ControlToValidate="txtConfirmationDate" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceConfirmationDate" runat="Server" TargetControlID="cvConfirmationDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblResignationDate" runat="server" Text="Resignation Date" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtResignationDate" runat="server"  Width="100px" MaxLength="11"  class="cssTextBox datetimepicker" OnTextChanged="txtResignationDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Resignation_Date") %>' Visible="false"/>
                        <asp:Label ID="lblResignationDateValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- Active From Validation --%>
                        <ajaxToolkit:CalendarExtender ID="cexResignationDate" runat="server" PopupButtonID="imgCalResignationDate" TargetControlID="txtResignationDate" CssClass="cssCal"/>
                        <asp:Image ID="imgCalResignationDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible="false" Style="display:none;" />
                        <asp:CustomValidator ID="cvResignationDate" runat="server" ErrorMessage="Please enter Resignation Date in dd/mmm/yyyy format"  OnServerValidate="cvResignationDate_OnServerValidate" Display="None" ControlToValidate="txtResignationDate" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceResignationDate" runat="Server" TargetControlID="cvResignationDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblAllowLogin" runat="server" Text="Allow Login" Visible="false" style="display:none;" />
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:CheckBox ID="chkAllowLogin" runat="server" Text="Allow Login" Checked='<%# Bind("Allow_Login") %>' Visible="false" />
                        <asp:Label ID="lblAllowLoginValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                    </td>
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCompany" runat="server" Text="Company" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtCompany" runat="server" Value='<%# Bind("Company_ID") %>' OnValueChanged="txtCompany_OnValueChanged"  />
                        <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsCompanyList"  DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" OnDataBound="lstCompany_DropDownCode_DataBound" Visible="false">
                        </asp:DropDownList>
                        <asp:Label ID="lblCompanyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- UserGroup Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="lstCompany" ErrorMessage="Please select Company" Display="None" />
                        <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceCompany" runat="Server" TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          --%></td>
                   
                </tr>
                <tr  class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblHOD" runat="server" Text="HOD" Visible="false"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtHOD" runat="server" Value='<%# Bind("Department_Head_ID") %>' OnValueChanged="txtHOD_OnValueChanged"  />
                        <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList"  DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" OnDataBound="lstHOD_DropDownCode_DataBound" Visible="false" >
                        </asp:DropDownList>
                        <asp:Label ID="lblHODValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                        <%-- UserGroup Validation --%>
                        <asp:RequiredFieldValidator ID="rfvHOD" runat="server" ControlToValidate="lstHOD" ErrorMessage="Please select HOD" Display="None" Enabled="false"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceHOD" runat="Server" TargetControlID="rfvHOD" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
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
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" MaxLength="500" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                            <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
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

          <asp:Panel runat="server" ID="pnlStatus" Visible="true" >
                <br />
                <div style="background-color:white!important;">
                    <UserDefined:RequestStatus runat="server" Id="udcRequestStatus" />
                </div>
            </asp:Panel>
            <div  class="buttons">
                <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>                
                <!-- Delete user popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUser" DisplayModalPopupID="mpeDeleteUser"/>
                <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteUser"  runat="server" TargetControlID="btnDeleteUser" PopupControlID="pnlDeleteUser" OkControlID="btnDeleteUserOK" CancelControlID="btnDeleteUserCancel" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlDeleteUser" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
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
                                            <asp:Button ID="btnDeleteUserOK" runat="server" Text="OK" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" CausesValidation="false" />
                                            <%--<asp:Button ID="btnDeleteUserOK"     runat="server" Text="OK"     class="cssButtonMid" CausesValidation="false"   />
                                            <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid" CausesValidation="false"/>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <!-- RCS HOD replacement confirmation -->
                <asp:Button runat="server" ID="btnHODReplacementPopupHidden" style="display: none" />
                <ajaxtoolkit:ModalPopupExtender    ID="mpeHODReplacement"  runat="server" TargetControlID="btnHODReplacementPopupHidden" PopupControlID="pnlHODReplacement" CancelControlID="btnHODReplacementCancel" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlHODReplacement" runat="server" CssClass="cssModalPopup" Style="display: none">
              
                    <div class="modal-content rounded-0" style="height: 100%;">
                        <div class="modal-header">
                            <asp:Label ID="lblHODReplacementTitle" runat="server" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' />
                            <div class="modal-icon-wrap">
                                <asp:Image runat="server" ID="imgHODReplacement" ImageUrl="~/images/icons/iconConfirmation.gif" />
                            </div>

                        </div>
                        <div class="modal-body modal-scroll">
                            <div class="container-fluid">

                                    <center>
                                             <asp:Literal runat="server" ID="litHODReplacementConfirmation" Text="Head of Department (Replacement) "/>
                                          &nbsp;
                                                <asp:DropDownList ID="lstHODReplacement" runat="server" DataSourceID="dtsHODList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" OnDataBound="lstHODReplacement_DropDownCode_DataBound" >
                                                </asp:DropDownList>
                                    </center>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="mx-auto">
                                <asp:Button ID="btnHODReplacementOK"     runat="server" Text="OK"     class="cssButton" OnClick="btnHODReplacementOK_Click" />
                                <asp:Button ID="btnHODReplacementCancel" runat="server" Text="Cancel" class="cssButton" />
                     <%--           <asp:Button ID="Button1" runat="server" Text="OK" class="cssButton" OnClick="btnHODReplacementOK_Click" />
                                <asp:Button ID="Button2" runat="server" Text="Cancel" class="cssButton" OnClick="btnHODReplacementCancel_Click" />--%>
                            </div>
                        </div>
                </div>
                </asp:Panel>
                <!-- Reactivate user popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmReactivate" runat="server" TargetControlID="btnReactivateUser" DisplayModalPopupID="mpeReactivateUser"/>
                <ajaxtoolkit:ModalPopupExtender    ID="mpeReactivateUser"  runat="server" TargetControlID="btnReactivateUser" PopupControlID="pnlReactivateUser" OkControlID="btnReactivateUserOK" CancelControlID="btnReactivateUserCancel" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlReactivateUser" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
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
                                            <%--<asp:Button ID="btnReactivateUserOK"     runat="server" Text="Reactivate" class="cssButtonMid" CausesValidation="false"/>
                                            <asp:Button ID="btnReactivateUserCancel" runat="server" Text="Cancel" class="cssButtonMid" />--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </asp:Panel>
                <!-- Reset password popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmResetPassword" runat="server" TargetControlID="btnResetPassword" DisplayModalPopupID="mpeResetPassword"/>
                <ajaxtoolkit:ModalPopupExtender    ID="mpeResetPassword"  runat="server" TargetControlID="btnResetPassword" PopupControlID="pnlResetPassword" OkControlID="btnResetPasswordOK" CancelControlID="btnResetPasswordCancel" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlResetPassword" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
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
                                            <asp:Button ID="btnResetPasswordOK"     runat="server" Text="OK"     class="cssButton" />
                                            <asp:Button ID="btnResetPasswordCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <!-- Reset password success popup -->
                <asp:Button runat="server" ID="btnPopupHiddenForModal" style="display: none" />
                <ajaxtoolkit:ModalPopupExtender ID="mpeResetDone"  runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlResetPasswordDone" BackgroundCssClass="cssPopupModalBackground" />
                <asp:Panel ID="pnlResetPasswordDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="Image1" ImageUrl="~/Images/icons/tick_green.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblResetPasswordDoneTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litResetPasswordDone" Text="Password has been reset and emailed to the user." />
                                    <br />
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
        --%><%-- Session Expiration: Timer Start --%>
                <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
                        <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
                        <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Expiration: Timer End --%><%-- Session Extension: Timer Start --%>
                <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
                        <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Extension: Timer End --%>
            </div>
        </edititemtemplate>
    </UserDefined:CustomFormView>
    <script type="text/javascript">    

        function SingleCheckboxCheck(ob) {


            var gridvalue = ob.parentNode.parentNode.parentNode.parentNode.parentNode;
            var inputs = gridvalue.getElementsByTagName("input");

            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].type == "checkbox") {
                    if (ob.checked && inputs[i] != ob && inputs[i].checked) {
                        inputs[i].checked = false;
                    }
                }
            }
        }

    </script>
</asp:Content>
