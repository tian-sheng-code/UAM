<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="CMSUserEntry.aspx.vb" Inherits="CMSUserEntry" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="CMS" TypeName="CMSManager"
       SelectMethod="GetUser"
       InsertMethod="InsertUpdateUser" 
       UpdateMethod="InsertUpdateUser" 
       DeleteMethod="DeleteUser">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="CMSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserGroupList" runat="server" SelectMethod="GetUserGroupList" TypeName="CMSManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
       <asp:QueryStringParameter Name="rStrType" DefaultValue="ALL"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
   <asp:ObjectDataSource ID="dtsUserGroupListLimited" runat="server" SelectMethod="GetUserGroupList" TypeName="CMSManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
       <asp:QueryStringParameter Name="rStrType" DefaultValue="LADMIN"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
 <asp:ObjectDataSource ID="dtsApprovalStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSAPPROVALSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
         
  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" style="width:100%;">

    <%-- insert item template --%>
    <InsertItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      
      
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/>

         <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveUser"        runat="server"                        CommandName="Insert"  Text="Save"       class="cssButtonMid" />
                    <asp:Button ID="btnSaveNewUser"     runat="server" Style="display: none"  CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                    <asp:Button ID="btnSubmit"        runat="server"                                                Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />      
                    <asp:Button ID="btnHelp"            runat="server"                                              Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                    <asp:Button ID="btnCloseUser"       runat="server"                        CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
                </div>

            </div>
      
      <table style="width: 100%;">
      
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel" >
              <asp:label width="180px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td class="col-12 col-md-4 col-sm-6" >
            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
            <div class="input-group">
                 <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxMandatory"  />
                <div class="input-group-append"> 
                    <UserDefined:GridPopup ID ="gppUser"
                      Popup_URL = "popup_pages/EmployeeList.aspx"
                      Popup_WindowName = "UserWindow"
                      Popup_Width = "790px"
                      Popup_Height = "485px"
                      Popup_Left = "100px"
                      Popup_Top = "100px"
                      Parameter_Value1 = "iFUND"
                      Button_CSS = "cssButtonPopUp"
                      AutoPostBack = "True"    
                      TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
                      runat = "server" />
                </div>
            </div>
 
            <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          </td> 
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />

            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
  
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
          </td>
          <td class="cssLabel col-12 col-sm-6 inlineLabel"></td> 
          <td ></td> 
        </tr>   
        <tr class="row trRow">   
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
            <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
        </tr>           
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
          <asp:label ID="lblDeleted" runat="server" Text="Deleted" Style="display:none;"/>

          </td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:CheckBox Height="22px" ID="chkDeleted" runat="server" Text="Deleted" Enabled="false" Checked='<%# Bind("Deleted") %>'  />
          </td>   
           

        </tr>
        </asp:Panel>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
            
            </asp:DropDownList>
          </td>  
        </tr>

      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Style="width: 100%; max-width: 200px;" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Department Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

         </td>
       
      </tr>   
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblUserGroup" runat="server" Text="User Group"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstUserGroup" runat="server" DataSourceID="dtsUserGroupList"  DataTextField="UserGroupName" DataValueField="UserGroupID" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Group_ID") %>' OnDataBound="lstUserGroup_DropDownCode_DataBound" OnPreRender="lstUserGroup_DropDownCode_PreRender" >
          </asp:DropDownList>
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserGroup" runat="server" ControlToValidate="lstUserGroup" ErrorMessage="Please select User Group" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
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


      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server"  />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtRequestDate"     runat="server" Value='<%# Bind("Creation_Date") %>' />
      <asp:HiddenField ID="txtRequestType"   runat="server" Value='<%# Bind("Request_Type") %>'/>

      <asp:Label ID="lblSystemCompanyName"  runat="server" Text="Text" Visible="false" />

        <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                  <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeUser_Click"/>
                  <asp:Button ID="btnSaveUser"      runat="server"                        CommandName="Update" Text="Save"            class="cssButtonMid"    />
                  <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update" Text="Save & New"     class="cssButtonMid"       CommandArgument="SaveNew"/>
                  <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"        class="cssButton"                               OnClick="btnSubmit_Click" />     
                  <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"    class="cssButtonMid"                               OnClick="btnDeleteUser_Click"/>      
                  <asp:Button ID="btnAcknowledge"   runat="server" Style="display: none"  Text="Acknowledge"   class="cssButtonMid"      OnClick="btnAcknowledge_Click" />     
                  <asp:Button ID="btnAddNewUser"    runat="server" Style="display: none"  Text="Add New"        class="cssButton"                               OnClick="btnAddNewUser_Click" />
                  <asp:Button ID="btnCopyProfile"   runat="server" Style="display: none"  Text="Copy Profile"   class="cssButtonMid"                            OnClick="btnCopyProfile_Click"/>
                  <asp:Button ID="btnReactivateUser" runat="server"                       Text="Reactivate User" class="cssButtonMid"                  OnClick="btnReactivateUser_Click"/>
                  <asp:Button ID="btnResetPassword" runat="server"                        Text="Reset Password" class="cssButtonMid"                            OnClick="btnResetPassword_Click"/>
                  <asp:Button ID="btnAuditUser"     runat="server" Style="display: none"  Text="Audit"          class="cssButton"                               OnClick="btnAuditUser_Click"/>
                  <asp:Button ID="btnPrintUser"     runat="server"                        Text="Print"          class="cssButtonMid"                               OnClick="btnPrintUser_Click"/>
                  <asp:Button ID="btnHelp"          runat="server"                        Text="Help"           class="cssButton"     CausesValidation="False" OnClick="btnHelp_Click" />
                  <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel"   Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUser_Click"  />
                </div>

            </div>

      <table style="width: 100%;">
        <asp:Panel ID="pnlRequestID" runat="server" Visible="false"> 
          <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                <asp:label ID="lblRequestID" runat="server" Text="Request ID" Width="180px"/></td>
            <td class="col-12 col-md-4 col-sm-6">
              <asp:TextBox ID="txtRequestID" runat="server" Text='<%# Bind("Request_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>

          </tr>
          <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblRequestDate" runat="server" Text="Request Date"/></td>
            <td class="col-12 col-md-4 col-sm-6">
              <asp:TextBox ID="txtRequestDateDisplay" runat="server" Text='<%# Bind("Creation_Date") %>' Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
          </tr>
        </asp:Panel>

      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel" >
            <asp:label width="180px" ID="lblUserID" runat="server" Text="User ID"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"  />
          </td>
      </tr>
        <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblUserName"  runat="server" Text="User Name"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
          <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
    
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
       <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblEmail" runat="server" Text="Email"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
          <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" visible="false" />
 
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
      </tr>   
      <tr class="row trRow">   
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
      </tr>      
          
      <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td>
          <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Width="200px" MaxLength="100" class="cssTextBoxMandatory" />
          <asp:Label ID="lblDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- Department Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

         </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>   
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserGroup" runat="server" Text="UserGroup"/></td>
        <td>
          <asp:DropDownList ID="lstUserGroup" runat="server" DataSourceID="dtsUserGroupList"  DataTextField="UserGroupName" DataValueField="UserGroupID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Group_ID") %>' >
          </asp:DropDownList>
          <asp:Label ID="lblUserGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserGroup" runat="server" ControlToValidate="lstUserGroup" ErrorMessage="Please select User Group" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>            
      </tr>

      <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
          <asp:label ID="lblDeleted" runat="server" Text="Deleted" Style="display:none;"/>

          </td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:CheckBox Height="22px" ID="chkDeleted" runat="server" Text="Deleted" Enabled="false" Checked='<%# Bind("Deleted") %>'  />
              <asp:Label ID="lblDeletedValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>   
           

        </tr>
        </asp:Panel>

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

        <tbody style="display:none">
       <asp:Panel ID="pnlApproval" runat="server" style="display:none" >
         <tr>
            <td class="cssLabel"><asp:label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true"/></td>
            <td></td>
            <td class="cssLabel" colspan="2">
                <asp:label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible ="false"/></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/></td>
          <td>
            <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible ="false"/></td> 
          <td >
            <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" Visible ="false" />
          </td> 
         
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalStatus" runat="server" Text="Approval Status"/></td>
          <td>
            <asp:HiddenField ID="txtApprovalStatus"   runat="server" Value='<%# Bind("Approval_Status") %>'/>
            <asp:TextBox ID="txtApprovalStatusDesc" runat="server" Text='<%# Bind("Approval_Status_Desc") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>            
          <td></td> 
          <td></td> 
        </tr>
          <tr>
            <td class="cssLabel" colspan="2"><asp:label ID="LblHODApprovalInfo" runat="server" Text="HOD Approval Information" Font-Bold="true"/></td>
            
            <td class="cssLabel" colspan="2"></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblHODApproverByName" runat="server" Text="HOD"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverByName" runat="server" Text='<%# Bind("HODApprover_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
         <td><asp:label ID="lblHODApproverID" runat="server" Text="HOD Approval" /></td> 
          <td>
            <asp:HiddenField ID="txtHODApproverID" runat="server" Value='<%# Bind("HODApprover_ID") %>' />
            <asp:TextBox ID="txtHODApproverIDName" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblHODApproverRemark" runat="server" Text="HOD Remark"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverRemark" runat="server" Text='<%# Bind("HODApprover_Remark") %>' Width="400px" class="cssTextBoxReadOnly"  Height="48px" TextMode="MultiLine" ReadOnly="true"/>
          </td>
          <td></td>
          <td></td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblHODApproverDate" runat="server" Text="HOD Approval Date"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverDate" runat="server" Text='<%# Bind("HODApprover_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>    
                     <tr>
            <td class="cssLabel" colspan="2"><asp:label ID="lblAppOwnerInfo" runat="server" Text="Application Owner Approval Information" Font-Bold="true"/></td>
            
            <td class="cssLabel" colspan="2"></td>
         </tr>     
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprover1ByName" runat="server" Text="Approver 1"/></td>
          <td>
            <asp:TextBox ID="txtApprover1ByName" runat="server" Text='<%# Bind("Approver1_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprover1ID" runat="server" Text="Approver 1"/></td> 
          <td >
            <asp:TextBox ID="txtApprover1ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>  
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprover1Remark" runat="server" Text="Approver 1 Remark"/></td>
          <td>
            <asp:TextBox ID="txtApprover1Remark" runat="server" Text='<%# Bind("Approver1_Remark") %>' Width="400px" class="cssTextBoxReadOnly"  Height="48px" TextMode="MultiLine" ReadOnly="true"/>
          </td>
          <td></td>
          <td></td>
        </tr>   
         <tr>
          <td class="cssLabel"><asp:label ID="lblApprover1Date" runat="server" Text="Approver 1 Date"/></td>
          <td>
            <asp:TextBox ID="txtApprover1Date" runat="server" Text='<%# Bind("Approver1_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
        <tr Style="display: none">
          <td class="cssLabel"><asp:label ID="lblApprover2ByName" runat="server" Text="Approver 2"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Byname" runat="server" Text='<%# Bind("Approver2_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprover2ID" runat="server" Text="Approver 2"  Style="display: none"/></td> 
          <td valign="top">
            <asp:TextBox ID="txtApprover2ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Style="display: none"/>
          </td> 
        </tr>
        <tr Style="display: none">
          <td class="cssLabel"><asp:label ID="lblApprover2Remark" runat="server" Text="Approver 2 Remark"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Remark" runat="server" Text='<%# Bind("Approver2_Remark") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" Height="48px" TextMode="MultiLine"/>
          </td>
          <td ></td> 
          <td ></td> 
        </tr>   
         <tr Style="display: none">
          <td class="cssLabel"><asp:label ID="lblApprover2Date" runat="server" Text="Approver 2 Date"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Date" runat="server" Text='<%# Bind("Approver2_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
      </asp:Panel>
          </tbody>
     </table>   
     <br />
     <asp:Panel ID="pnlGroupSetup" runat="server" Visible ="false"  >
      <table>
       <tr>
        <asp:Label  runat="server" ID="lblGroupSetup" Text="Group Setting" Font-Bold="true"></asp:Label>
        </tr>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaster" runat="server" Text="Master"  Font-Bold="true" Checked='<%# Bind("Menu_Master") %>' Enabled="false" />
            <asp:Label ID="lblMasterValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlMaster" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkBasis" runat="server" Text="Basis" Checked='<%# Bind("Form_Basis") %>' Enabled="false" />
              <asp:Label ID="lblBasisValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkBudget" runat="server" Text="Budget" Checked='<%# Bind("Form_Budget") %>' Enabled="false" />
              <asp:Label ID="lblBudgetValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkBusinessPartner" runat="server" Text="Business Partner" Checked='<%# Bind("Form_Business_Partner") %>' Enabled="false" />
              <asp:Label ID="lblBusinessPartnerValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkContractTerms" runat="server" Text="Contract Terms" Checked='<%# Bind("Form_Contract_Terms") %>' Enabled="false" />
              <asp:Label ID="lblContractTermsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCountry" runat="server" Text="Country" Checked='<%# Bind("Form_Country") %>' Enabled="false" />
              <asp:Label ID="lblCountryValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCurrency" runat="server" Text="Currency" Checked='<%# Bind("Form_Currency") %>' Enabled="false" />
              <asp:Label ID="lblCurrencyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPaymentTerms" runat="server" Text="Payment Terms" Checked='<%# Bind("Form_Payment_Terms") %>' Enabled="false" />
              <asp:Label ID="lblPaymentTermsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPort" runat="server" Text="Port" Checked='<%# Bind("Form_Port") %>' Enabled="false" />
              <asp:Label ID="lblPortValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProduct" runat="server" Text="Product" Checked='<%# Bind("Form_Product") %>' Enabled="false" />
              <asp:Label ID="lblProductValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTradeOffice" runat="server" Text="Trade Office" Checked='<%# Bind("Form_Trade_Office") %>' Enabled="false" />
              <asp:Label ID="lblTradeOfficeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTrader" runat="server" Text="Trader" Checked='<%# Bind("Form_Trader") %>' Enabled="false" />
              <asp:Label ID="lblTraderValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkVessel" runat="server" Text="Vessel" Checked='<%# Bind("Form_Vessel") %>' Enabled="false" />
              <asp:Label ID="lblVesselValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkWeightQuality" runat="server" Text="Weight Quality" Checked='<%# Bind("Form_Weight_Quality") %>' Enabled="false" />
              <asp:Label ID="lblWeightQualityValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkExchangeRate" runat="server" Text="Exchange Rate" Checked='<%# Bind("Form_Exchange_Rate") %>'  />
              <asp:Label ID="lblExchangeRateValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />

            </td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaintenance" runat="server" Text="Maintenance"  Font-Bold="true" Checked='<%# Bind("Menu_Maintenance") %>' Enabled="false" />
            <asp:Label ID="lblMaintenanceValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlMaintenance" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkTradeReportEnquiry" runat="server" Text="Trade Report Enquiry" Checked='<%# Bind("Form_Trade_Report_Enquiry") %>' Enabled="false"/>
              <asp:Label ID="lblTradeReportEnquiryValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkTradeReport" runat="server" Text="Trade Report" Checked='<%# Bind("Form_Trade_Report") %>' Enabled="false"/>
              <asp:Label ID="lblTradeReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkVesselRegister" runat="server" Text="Vessel Register" Checked='<%# Bind("Form_Vessel_Register") %>' Enabled="false"/>
              <asp:Label ID="lblVesselRegisterValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkFOREX" runat="server" Text="FOREX" Checked='<%# Bind("Form_Forex") %>' Enabled="false"/>
              <asp:Label ID="lblFOREXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>            </td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            
            <td>
              <asp:Label runat="server" ID="lblTradeReportAccessMode" Text="Trade Report Access Mode" Font-Bold="true"/>
              <asp:Label ID="lblTradeReportAccessModeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td></td>
            <td></td>
            
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateTR" runat="server" Text="Create/Update TR" Checked='<%# Bind("Function_Create_Update_TR") %>' Enabled="false"/>
              <asp:Label ID="lblCreateUpdateTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmTR" runat="server" Text="Confirm TR" Checked='<%# Bind("Function_Confirm_TR") %>' Enabled="false"/>
              <asp:Label ID="lblConfirmTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCopyTR" runat="server" Text="Copy TR" Checked='<%# Bind("Function_Copy_TR") %>' Enabled="false"/>
              <asp:Label ID="lblCopyTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
 
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDefaultTR" runat="server" Text="Default TR" Checked='<%# Bind("Function_Default_TR") %>' Enabled="false" />
              <asp:Label ID="lblDefaultTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteTR" runat="server" Text="Delete TR" Checked='<%# Bind("Function_Delete_TR") %>' Enabled="false" />
              <asp:Label ID="lblDeleteTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkSplitTR" runat="server" Text="Split TR" Checked='<%# Bind("Function_Split_TR") %>' Enabled="false" />
              <asp:Label ID="lblSplitTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAccessTROnly" runat="server" Text="Access TR Only" Checked='<%# Bind("Function_Access_TR_Only") %>' Enabled="false" />
              <asp:Label ID="lblAccessTROnlyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateTCPC" runat="server" Text="Create/Update TC/PC" Checked='<%# Bind("Function_Create_Update_TCPC") %>' Enabled="false"/>
              <asp:Label ID="lblCreateUpdateTCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCopyPC" runat="server" Text="Copy PC" Checked='<%# Bind("Function_Copy_PC") %>' Enabled="false"/>
              <asp:Label ID="lblCopyPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
          <td></td>
          <td>
              <asp:CheckBox Height="22px" ID="chkDeleteTCPC" runat="server" Text="Delete TC/PC" Checked='<%# Bind("Function_Delete_TCPC") %>' Enabled="false" />
              <asp:Label ID="lblDeleteTCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDefaultTCPC" runat="server" Text="Default TC/PC" Checked='<%# Bind("Function_Default_TCPC") %>' Enabled="false" />
              <asp:Label ID="lblDefaultTCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkSplitTCPC" runat="server" Text="Split TC/PC" Checked='<%# Bind("Function_Split_TCPC") %>' Enabled="false" />
              <asp:Label ID="lblSplitTCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
            <td></td>
            
            <td>
              <asp:CheckBox Height="22px" ID="chkGenerateDraftTC" runat="server" Text="Generate Draft PC" Checked='<%# Bind("Function_Generate_Draft_TC") %>' Enabled="false" />
              <asp:Label ID="lblGenerateDraftTCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkDraftTC" runat="server" Text="Link/Unlink Draft PC" Checked='<%# Bind("Function_Link_Unlink_Draft_TC") %>' Enabled="false" />
              <asp:Label ID="lblLinkUnlinkDraftTCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkTRTCPC" runat="server" Text="Link/Unlink Confirmed TR/TC/PC" Checked='<%# Bind("Function_Link_Unlink_TR_TCPC") %>' Enabled="false" />
              <asp:Label ID="lblLinkUnlinkTRTCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateGoldenRulesPrice" runat="server" Text="Update 5 Golden Rules, Supplier & Price" Checked='<%# Bind("Function_Update_Golden_Rules_Price") %>' Enabled="false" />
              <asp:Label ID="lblUpdateGoldenRulesPriceValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkMatchUnmatchedQty" runat="server" Text="Matching Sales & Purchase with Unmatched Qty" Checked='<%# Bind("Function_Match_Unmatched_Qty") %>' Enabled="false" />
              <asp:Label ID="lblMatchUnmatchedQtyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False"  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTRAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_TR_Audit") %>' Enabled="false" />
              <asp:Label ID="lblTRAuditValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblVesselRegisterAccessMode" Text="Vessel Register Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkVRAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_VR_Audit") %>' Enabled="false" />
              <asp:Label ID="lblVRAuditValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td></td>
            <td></td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblForexAccessMode" Text="Forex Access Mode" Font-Bold="true" />
            </td>
            <td></td>
            <td></td>
            
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateTRFOREX" runat="server" Text="Update TR FOREX" Checked='<%# Bind("Function_Update_TR_Forex") %>' Enabled="false" />
              <asp:Label ID="lblUpdateTRFOREXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAddRemoveTRFOREX" runat="server" Text="Add/Remove TR to/from Draft/Incomplete FOREX" Checked='<%# Bind("Function_Add_Remove_TR_Forex") %>' Enabled="false" />
              <asp:Label ID="lblAddRemoveTRFOREXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkAddRemoveTRFOREXConfirmed" runat="server" Text="Add/Remove TR to/from Confirmed FOREX" Checked='<%# Bind("Function_Add_Remove_TR_Forex_Confirmed") %>' Enabled="false" />
              <asp:Label ID="lblAddRemoveTRFOREXConfirmedValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUnlockTRFOREX" runat="server" Text="Unlock TR from FOREX" Checked='<%# Bind("Function_Unlock_TR_Forex") %>' Enabled="false" />
              <asp:Label ID="lblUnlockTRFOREXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmTRFOREX" runat="server" Text="Confirm TR FOREX" Checked='<%# Bind("Function_Confirm_TR_Forex") %>' Enabled="false"  />
              <asp:Label ID="lblConfirmTRFOREXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmFX" runat="server" Text="Confirm FX Trades Done With Bank" Checked='<%# Bind("Function_Confirm_FX") %>' Enabled="false" />
              <asp:Label ID="lblConfirmFXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td ></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDeleteFOREX" runat="server" Text="Delete FOREX" Checked='<%# Bind("Function_Delete_Forex") %>' Enabled="false" />
              <asp:Label ID="lblDeleteFOREXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCreateFOREXFX" runat="server" Text="Create FOREX and FX Trade Done" Checked='<%# Bind("Function_Create_Forex_FX") %>' Enabled="false" />
              <asp:Label ID="lblCreateFOREXFXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateFX" runat="server" Text="Update FX Trades Done With Bank" Checked='<%# Bind("Function_Update_FX") %>' Enabled="false" />
              <asp:Label ID="lblUpdateFXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
          <td></td>
          <td>
              <asp:CheckBox Height="22px" ID="chkDeleteFX" runat="server" Text="Delete FX Trades Done With Bank" Checked='<%# Bind("Function_Delete_FX") %>' Enabled="false" />
              <asp:Label ID="lblDeleteFXValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td></td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkTools" runat="server" Text="Tools"  Font-Bold="true" Checked='<%# Bind("Menu_Tools") %>' Enabled="false" />
            <asp:Label ID="lblToolsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlTools" runat="server">
          <tr>
              <td width="15px"> &nbsp;</td>
              <td  width="380px">
                <asp:CheckBox Height="22px" ID="chkBLUpdating" runat="server" Text="B/L Updating" Checked='<%# Bind("Form_BL_Updating") %>' Enabled="false" />
                <asp:Label ID="lblBLUpdatingValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
              </td>
              <td width="380px">
                <asp:CheckBox Height="22px" ID="chkDeclareTCPC" runat="server" Text="Declare Trade Confirmation / Purchase Contract" Checked='<%# Bind("Form_Declare_TCPC") %>' Enabled="false"/>
                <asp:Label ID="lblDeclareTCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
              </td>
              <td width="380px"></td>
              
            </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkReport" runat="server" Text="Report"  Font-Bold="true" Checked='<%# Bind("Menu_Reports") %>' Enabled="false"/>
            <asp:Label ID="lblReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
      </table>
      <table>
      <asp:Panel ID="pnlReport" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkTRReport" runat="server" Text="TR" Checked='<%# Bind("Form_TR_Report") %>' Enabled="false" />
              <asp:Label ID="lblTRReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkTCPCReport" runat="server" Text="TC/PC" Checked='<%# Bind("Form_TCPC_Report") %>' Enabled="false" />
              <asp:Label ID="lblTCPCReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkShipmentScheduleReport" runat="server" Text="Shipment Schedule (Export to FPS)" Checked='<%# Bind("Form_Shipment_Schedule_Report") %>' Enabled="false" />
              <asp:Label ID="lblShipmentScheduleReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkContractListing" runat="server" Text="Contract Listing" Checked='<%# Bind("Form_Contract_Listing") %>' Enabled="false" />
              <asp:Label ID="lblContractListingValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAuditReport" runat="server" Text="Audit Report" Checked='<%# Bind("Form_Audit_Report") %>' Enabled="false" />
              <asp:Label ID="lblAuditReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkOSFOREXTrade" runat="server" Text="Outstanding TRs Not Link to FOREX Trade" Checked='<%# Bind("Form_OSFOREX_Trade") %>' Enabled="false" />
              <asp:Label ID="lblOSFOREXTradeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
           
          </tr>
          <tr>
            <td></td>
              <td>
              <asp:CheckBox Height="22px" ID="chkThirdPartyPurchaseReport" runat="server" Text="Third Party Purchase Report" Checked='<%# Bind("Form_Third_Party_Purchase_Report") %>' Enabled="false" />
              <asp:Label ID="lblThirdPartyPurchaseReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTradeConcludedICOFSG" runat="server" Text="Trade Concluded For ICOF SG" Checked='<%# Bind("Form_Trade_Concluded_ICOF_SG") %>'  Enabled="false" />
              <asp:Label ID="lblTradeConcludedICOFSGValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkSetup" runat="server" Text="Setup"  Font-Bold="true" Checked='<%# Bind("Menu_Setup") %>' Enabled="false"/>
            <asp:Label ID="lblSetupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlSetup" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkDefaultValueSetup" runat="server" Text="Default Value Setup" Checked='<%# Bind("Form_Default_Value_Setup") %>' Enabled="false" />
              <asp:Label ID="lblDefaultValueSetupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkResetUserPassword" runat="server" Text="Reset User Password" Checked='<%# Bind("Form_Reset_User_Password") %>' Enabled="false" />
              <asp:Label ID="lblResetUserPasswordValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkUserGroupAccessRights" runat="server" Text="User Group Access Rights" Checked='<%# Bind("Form_User_Group_Access_Rights") %>' Enabled="false"  />
              <asp:Label ID="lblUserGroupAccessRightsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUserSetup" runat="server" Text="User Setup" Checked='<%# Bind("Form_User_Setup") %>' Enabled="false"  />
              <asp:Label ID="lblUserSetupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            
            <td>
              <asp:Label runat="server" ID="lblUserSetupAccessMode" Text="User Setup Access Mode" Font-Bold="true"/>
              <asp:Label ID="lblUserSetupAccessModeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td></td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:RadioButton Height="22px" ID="rdoAdmin" runat="server" Text="Admin" Checked='<%# Bind("Function_Admin") %>' GroupName="UserSetupAccessMode" Enabled="false" /> 
            </td>
            <td width="380px">
              <asp:RadioButton Height="22px" ID="rdoLimitedAdmin" runat="server" Text="Limited Admin" Checked='<%# Bind("Function_Limited_Admin") %>' GroupName="UserSetupAccessMode" Enabled="false" /> 
            </td>
            <td width="380px"></td>
            
          </tr>
        </asp:Panel>
      </table>
     </asp:Panel>
            <asp:Panel runat="server" ID="pnlStatus" Visible="true" > 
        
        <br />
        <div style="background-color:white!important;"><UserDefined:RequestStatus runat="server" Id="udcRequestStatus" /></div>
      </asp:Panel>
                   
      <div  class="buttons" >
      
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
        <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
          <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Expiration: Timer End --%>        
                
        <%-- Session Extension: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Extension: Timer End --%>        

      </div>
            
    </EditItemTemplate>
  
  </UserDefined:CustomFormView>

</asp:Content>







