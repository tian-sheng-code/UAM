<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="StandardUserEntry.aspx.vb" Inherits="StandardUserEntry" ValidateRequest="false"  %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/StandardUserGroupBrowse.ascx"        TagName="StandardUserGroupBrowse"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/StandardUserSectionOwnerBrowse.ascx" TagName="StandardUserSectionOwnerBrowse" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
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

  <%-- insert item template --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="StandardUser" TypeName="StandardUserManager"
       SelectMethod="GetUser"
       InsertMethod="InsertUpdateUser" 
       UpdateMethod="InsertUpdateUser" 
       DeleteMethod="UpdateUserStatus">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
       <asp:Parameter            Name="rStrConnString"  Type="String" DefaultValue=""/>
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="StandardUserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
    <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  
   <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/><br /><br />
  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" style="width:100%;">

    <%-- insert item template --%>
    <InsertItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
     
          <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveUser"    runat="server" CommandName="Insert" Text="Save"       class="cssButtonMid" />
                    <asp:Button ID="btnSaveNewUser" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" Style="display: none" />
                    <asp:Button ID="btnSubmit"        runat="server"                                                Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />     
                    <asp:Button ID="btnHelp"            runat="server"                                              Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                    <asp:Button ID="btnCloseUser"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
                </div>

            </div>
      
        <table style="width: 100%;">
      
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel" >
            <asp:label Width="200px" ID="lblUserID" runat="server" Text="User ID"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
          <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 200px;" MaxLength="12" class="cssTextBoxMandatory" />
          <UserDefined:GridPopup ID ="gppUser"
            Popup_URL = "popup_pages/EmployeeList.aspx"
            Popup_WindowName = "UserWindow"
            Popup_Width = "790px"
            Popup_Height = "485px"
            Popup_Left = "100px"
            Popup_Top = "100px"
            Parameter_Value1 = "Standard"
            Button_CSS = "cssButtonPopUp"
            AutoPostBack = "True"    
            TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
            runat = "server" />
          &nbsp;&nbsp;<asp:label ID="lblAuto" runat="server" Text="(auto)" Visible="false"/>
          <%-- User ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>
      </tr>
      <asp:Panel ID="pnlLoginUserID" runat ="server" >
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblLoginUserID" runat="server" Text="Login ID"/>

          </td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtLoginUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBox" />
          <asp:RequiredFieldValidator ID="rfvLoginUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter Login ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLoginUserUser" runat="Server" TargetControlID="rfvLoginUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
        </tr>      
      </asp:Panel>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblUserName" runat="server" Text="User Name"/>
        </td>
        <td  class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
      </tr>      
       <asp:Panel ID="pnlEmailAuthentication" runat ="server" >
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmailAuthentication" runat="server" Text="Email for Authentication"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmailAuthentication" runat="server" Text='<%# Bind("Email_Authentication") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBox" />

            <asp:RegularExpressionValidator ID="revEmailAuthentication" runat="server" ControlToValidate="txtEmailAuthentication" ErrorMessage="Please enter a valid email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmailAuthentication" runat="Server" TargetControlID="revEmailAuthentication" />
          </td>
        </tr>      
        </asp:Panel>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
        </td>
      </tr>    
      <asp:Panel ID="pnlPhoneNo" runat="server" Visible="false" >
          <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblPhoneNo" runat="server" Text="Phone No"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server" ControlToValidate="txtPhoneNo" ErrorMessage="Please enter Phone No" Display="None" Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePhoneNo" runat="Server" TargetControlID="rfvPhoneNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
              </tr>
      </asp:Panel>
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsUserListStatus" Enabled="false" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status") %>'  />
        </td>            
      </tr>
          </asp:Panel>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
          
          </asp:DropDownList>
        </td>  
      </tr>
     <tr  class="row trRow" style="display: none;">
        <td  class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox datetimepicker"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          &nbsp;&nbsp;
          <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
          &nbsp;&nbsp;
          <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox datetimepicker"/>             
          <%-- Active Until Validation --%>
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>   
      <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="System Effective Date" />
                        </td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />
                    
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
                            <asp:Label ID="lblRemarks" runat="server" Text="Reason for system access request" />
                        </td>
                        <td class="col-12 col-md-9">
                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" MaxLength="500" Style="width: 100%; max-width: 600px;" Height="40px" TextMode="MultiLine" />
                            <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>
      </table>  
      
      <UserDefined:StandardUserGroupBrowse        id="ctrUserGroupBrowse"        runat="server"/>    


      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtRequestDate"     runat="server" Value='<%# Bind("Creation_Date") %>' />
      <asp:HiddenField ID="txtRequestType"   runat="server" Value='<%# Bind("Request_Type") %>'/>

          <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                     <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeUser_Click" CausesValidation="false"/>
                  <asp:Button ID="btnAccessRight"   runat="server" Style="display: none"  Text="Access Rights"       class="cssButtonMid" OnClick="btnAccessRights_Click"/>
                  <asp:Button ID="btnSaveUser"      runat="server" CommandName="Update"   Text="Save"           class="cssButtonMid"/>
                  <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update" Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew"/>
                  <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"        class="cssButton"                               OnClick="btnSubmit_Click" />     
                  <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"         class="cssButtonMid" OnClick="btnDeleteUser_Click"/>      
                  <asp:Button ID="btnAcknowledge"   runat="server" Style="display: none"  Text="Acknowledge"   class="cssButtonMid"                               OnClick="btnAcknowledge_Click" />     
                  <asp:Button ID="btnAddNewUser"    runat="server" Style="display: none"  Text="Add New"        class="cssButton"                               OnClick="btnAddNewUser_Click" />
                  <asp:Button ID="btnCopyProfile"   runat="server" Style="display: none"  Text="Copy Profile"   class="cssButtonMid"                            OnClick="btnCopyProfile_Click"/>
                  <asp:Button ID="btnReactivateUser" runat="server"                       Text="Reactivate User" class="cssButtonMid"                            OnClick="btnReactivateUser_Click"/>
                  <asp:Button ID="btnResetPassword" runat="server"                        Text="Reset Password" class="cssButtonMid"                            OnClick="btnResetPassword_Click"/>
                  <asp:Button ID="btnAuditUser"     runat="server" Style="display: none"  Text="Audit"          class="cssButton"                               OnClick="btnAuditUser_Click"/>
                  <asp:Button ID="btnPrintUser"     runat="server"                        Text="Print"          class="cssButtonMid"                               OnClick="btnPrintUser_Click"/>
                  <asp:Button ID="btnHelp"          runat="server"                        Text="Help"           class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                  <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel"   Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUser_Click"  />
                </div>

            </div>

      <table style="width: 100%;">
        <asp:Panel ID="pnlRequestID" runat="server" Visible="false"> 
          <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblRequestID" runat="server" Text="Request ID"/></td>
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
          <td class="cssLabel col-12 col-sm-6 inlineLabel" ><asp:label width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
              <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 100px;" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
        </tr>
        <asp:Panel ID="pnlLoginUserID" runat ="server" >
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblLoginUserID" runat="server" Text="Login ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtLoginUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Style="width: 100%; max-width: 400px;" MaxLength="50"  class="cssTextBox"/>
          <asp:RequiredFieldValidator ID="rfvLoginUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter Login ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLoginUserUser" runat="Server" TargetControlID="rfvLoginUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
        </tr>      
      </asp:Panel>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxMandatory" />
            <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />            
          </td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
            <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- Email Validation --%>
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
          </td>
        </tr>   
           <asp:Panel ID="pnlEmailAuthentication" runat="server" >
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmailAuthentication" runat="server" Text="Email for Authentication"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmailAuthentication" runat="server" Text='<%# Bind("Email_Authentication") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBox" />
            <asp:Label ID="lblEmailAuthenticationValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <asp:RegularExpressionValidator ID="revEmailAuthentication" runat="server" ControlToValidate="txtEmailAuthentication" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmailAuthentication" runat="Server" TargetControlID="revEmailAuthentication" />
          </td>
        </tr>   
               </asp:Panel>
        <tr class="row trRow">   
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
             <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
         </td>
        </tr>           
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsUserListStatus" Enabled="false" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status") %>'/>
            <asp:Label ID="lblStatusValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>            
        </tr>
        <asp:Panel ID="pnlPhoneNo" runat="server" Visible="false" >
            <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblPhoneNo" runat="server" Text="Phone No"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBoxMandatory" />
            <asp:Label ID="lblPhoneNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server" ControlToValidate="txtPhoneNo" ErrorMessage="Please enter Phone No" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vcePhoneNo" runat="Server" TargetControlID="rfvPhoneNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
                </tr>
        </asp:Panel>
        <tr  class="row trRow" style="display: none;">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox datetimepicker"/>
            <asp:Label ID="lblActiveFromValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
            <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            &nbsp;&nbsp;
            <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
            &nbsp;&nbsp;
            <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox datetimepicker"/>             
            <asp:Label ID="lblActiveUntilValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- Active Until Validation --%>
            <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
            <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>  
        <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="System Effective Date" />
                        </td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />
                    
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
                            <asp:Label ID="lblRemarks" runat="server" Text="Reason for system access request" />
                        </td>
                        <td class="col-12 col-md-9">
                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" MaxLength="500" Style="width: 100%; max-width: 600px;" Height="40px" TextMode="MultiLine" />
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
                 
      <UserDefined:StandardUserGroupBrowse        id="ctrUserGroupBrowse"        runat="server"/>      
      <UserDefined:StandardUserSectionOwnerBrowse id="ctrUserSectionOwnerBrowse" runat="server"/>
       <asp:Panel runat="server" ID="pnlStatus" Visible="true" > 
        
        <br />
        <div style="background-color:white!important;"><UserDefined:RequestStatus runat="server" Id="udcRequestStatus" /></div>
      </asp:Panel>
               
      <div  class="buttons">
        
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



