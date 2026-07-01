<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ACMSUserEntry.aspx.vb" Inherits="ACMSUserEntry" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="ACMS" TypeName="ACMSManager"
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
  
   <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="ACMSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsUserGroupList" runat="server" SelectMethod="GetUserGroupList" TypeName="ACMSManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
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
       
      
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/><br /><br />
      
      <table>
      
      <tr>
        <td class="cssLabel" ><asp:label width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
        <td width="450px" >
          <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
          <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory"  />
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
            runat = "server"              />
          <%-- User ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="200" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>   
      <tr>   
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     

        </td>
      </tr>    
      <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
      <tr>
        <td class="cssLabel"><asp:label ID="lblDeleted" runat="server" Text="Deleted"/></td>
        <td>
          <asp:CheckBox Height="22px" ID="chkDeleted" runat="server" Text="" Enabled="false" Checked='<%# Bind("Deleted") %>'  />
        </td>
        <td></td> 
        <td ></td> 
      </tr>
      </asp:Panel>      
      <tr>
        <td class="cssLabel"><asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
        <td>
          <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
          
          </asp:DropDownList>
        </td>  
      </tr>
 
      <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td>
          <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Width="200px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Department Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

         </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>   
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserGroup" runat="server" Text="User Group"/></td>
        <td>
          <asp:DropDownList ID="lstUserGroup" runat="server" DataSourceID="dtsUserGroupList"  DataTextField="UserGroupName" DataValueField="UserGroupID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Group_ID") %>' OnDataBound="lstUserGroup_DropDownCode_DataBound" OnPreRender="lstUserGroup_DropDownCode_PreRender" >
          </asp:DropDownList>
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserGroup" runat="server" ControlToValidate="lstUserGroup" ErrorMessage="Please select User Group" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>            
      </tr>
      <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
              <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
              <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                CultureName="en-us" />
              <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr> 
          <tr>
            <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks"/></td>
            <td colspan="3">
              <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" maxlength="500" Width="675px" Height="40px" textmode="MultiLine" />
              <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
             </td>
          </tr>
       
        </asp:Panel>
      </table>      

      <div  class="buttons" >
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnSaveUser"        runat="server"                        CommandName="Insert"  Text="Save"       class="cssButtonMid" />
        <asp:Button ID="btnSaveNewUser"     runat="server" Style="display: none"  CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnSubmit"        runat="server"                                                Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />     
        <asp:Button ID="btnHelp"            runat="server"                                              Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
        <asp:Button ID="btnCloseUser"       runat="server"                        CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
      </div>
      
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

      <asp:Label ID="lblSystemCompanyName"  runat="server" Text="Text"  Visible="false"/><br><br>

      <table>
        <asp:Panel ID="pnlRequestID" runat="server" Visible="false"> 
          <tr>
            <td class="cssLabel"><asp:label ID="lblRequestID" runat="server" Text="Request ID"/></td>
            <td>
              <asp:TextBox ID="txtRequestID" runat="server" Text='<%# Bind("Request_ID") %>' Width="100px" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr>
          <tr>
            <td class="cssLabel"><asp:label ID="lblRequestDate" runat="server" Text="Request Date"/></td>
            <td>
              <asp:TextBox ID="txtRequestDateDisplay" runat="server" Text='<%# Bind("Creation_Date") %>' Width="204px" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr>

        </asp:Panel>


        <tr>
          <td width="200px" class="cssLabel" ><asp:label width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td width="450px">
            <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
          <td width="40px"></td> 
          <td ></td> 
        </tr>
        <tr>
        <td class="cssLabel"><asp:label ID="lblUserName"  runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="200" class="cssTextBoxMandatory" />
          <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
        <td></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="100" class="cssTextBoxMandatory" />
          <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>   
      <tr>   
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
      </tr>           
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
      <tr>
        <td class="cssLabel"><asp:label ID="lblDeleted" runat="server" Text="Deleted"/></td>
        <td>
          <asp:CheckBox Height="22px" ID="chkDeleted" runat="server" Text="" Enabled="false" Checked='<%# Bind("Deleted") %>'  />
          <asp:Label ID="lblDeletedValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
        <td></td> 
        <td ></td> 
      </tr>
          </asp:Panel>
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
          <asp:DropDownList ID="lstUserGroup" runat="server" DataSourceID="dtsUserGroupList"  DataTextField="UserGroupName" DataValueField="UserGroupID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Group_ID") %>' OnDataBound="lstUserGroup_DropDownCode_DataBound" OnPreRender="lstUserGroup_DropDownCode_PreRender" >
          </asp:DropDownList>
          <asp:Label ID="lblUserGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserGroup" runat="server" ControlToValidate="lstUserGroup" ErrorMessage="Please select User Group" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>            
      </tr>
      <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
              <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
              <asp:Label ID="lblEffectiveDateValueChanged" runat="server" Text="*" CssClass="cssLabelOK" Visible="False" />
              <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                CultureName="en-us" />
              <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr> 
          <tr>
            <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks"/></td>
            <td colspan="3">
              <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" maxlength="500" Width="675px" Height="40px" textmode="MultiLine" />
              <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" Text="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
             </td>
          </tr>       
        </asp:Panel>

    
          <tbody style="display:none">
        <asp:Panel ID="pnlApproval" runat="server" style="display:none" >
         <tr>
            <td class="cssLabel"><asp:label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true"/></td>
            <td></td>
            <td class="cssLabel" colspan="2"><asp:label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible ="false" /></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/></td>
          <td>
            <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel">
              <asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible ="false" /></td> 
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
        <asp:Panel ID="pnlApproval2Info" runat="server" >
          <tr Style="display: none">
            <td class="cssLabel"><asp:label ID="lblApprover2ByName" runat="server" Text="Approver 2"/></td>
            <td>
              <asp:TextBox ID="txtApprover2Byname" runat="server" Text='<%# Bind("Approver2_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
            </td>
         <td class="cssLabel"><asp:label ID="lblApprover2ID" runat="server" Text="Approver 2" Style="display: none"/></td> 
          <td valign="top">
            <asp:TextBox ID="txtApprover2ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" Style="display: none"/>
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
      </asp:Panel>
            </tbody>
    <br />
     <asp:Panel ID="pnlGroupSetup" runat="server" Visible ="false"  >
     <table>
        <tr>
        <asp:Label runat="server"  ID="lblGroupSetup" Text="Group Setting" Font-Bold="true"></asp:Label>
        </tr>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaster" runat="server" Text="Master"  Font-Bold="true" Checked='<%# Bind("Menu_Master") %>' Enabled="false"/>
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
              <asp:CheckBox Height="22px" ID="chkBusinessPartner" runat="server" Text="Business Partner" Checked='<%# Bind("Form_Business_Partner") %>' Enabled="false" />
              <asp:Label ID="lblBusinessPartnerValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContainerSize" runat="server" Text="Container's Size" Checked='<%# Bind("Form_Container_Size") %>'  Enabled="false"/>
              <asp:Label ID="lblContainerSizeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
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
              <asp:CheckBox Height="22px" ID="chkPacking" runat="server" Text="Packing" Checked='<%# Bind("Form_Packing") %>' Enabled="false" />
              <asp:Label ID="lblPackingValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPaymentTerms" runat="server" Text="Payment Terms" Checked='<%# Bind("Form_Payment_Terms") %>' Enabled="false" />
              <asp:Label ID="lblPaymentTermsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkPort" runat="server" Text="Port" Checked='<%# Bind("Form_Port") %>' Enabled="false" />
              <asp:Label ID="lblPortValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProduct" runat="server" Text="Product" Checked='<%# Bind("Form_Product") %>' Enabled="false" />
              <asp:Label ID="lblProductValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkProductGroup" runat="server" Text="Product Group" Checked='<%# Bind("Form_Product_Group") %>' Enabled="false" />
              <asp:Label ID="lblProductGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkProductGroupPacking" runat="server" Text="Product Group - Packing" Checked='<%# Bind("Form_Product_Group_Packing") %>' Enabled="false" />
              <asp:Label ID="lblProductGroupPackingValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProductGroupUOM" runat="server" Text="Product Group - Unit of Measurement" Checked='<%# Bind("Form_Product_Group_UOM") %>' Enabled="false" />
              <asp:Label ID="lblProductGroupUOMValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTradeOffice" runat="server" Text="Trade Office" Checked='<%# Bind("Form_Trade_Office") %>' Enabled="false" />
              <asp:Label ID="lblTradeOfficeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUOM" runat="server" Text="Unit of Measurement" Checked='<%# Bind("Form_Unit_of_Measurement") %>' Enabled="false" />
              <asp:Label ID="lblUOMValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkVessel" runat="server" Text="Vessel" Checked='<%# Bind("Form_Vessel") %>' Enabled="false" />
              <asp:Label ID="lblVesselValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkWeightQuality" runat="server" Text="Weight Quality" Checked='<%# Bind("Form_Weight_Quality") %>' Enabled="false" />
              <asp:Label ID="lblWeightQualityValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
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
              <asp:CheckBox Height="22px" ID="chkContractEnquiry" runat="server" Text="Trade Report Enquiry" Checked='<%# Bind("Form_Contract_Enquiry") %>' Enabled="false"/>
              <asp:Label ID="lblContractEnquiryValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContract" runat="server" Text="Trade Report" Checked='<%# Bind("Form_Contract") %>' Enabled="false"/>
              <asp:Label ID="lblContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td width="380px"></td>
    
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblContractAccessMode" Text="Contract Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
  
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateContract" runat="server" Text="Create/Update Contract" Checked='<%# Bind("Function_Create_Update_Contract") %>' Enabled="false" />
              <asp:Label ID="lblCreateUpdateContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCopyContract" runat="server" Text="Copy Contract" Checked='<%# Bind("Function_Copy_Contract") %>' Enabled="false" />
              <asp:Label ID="lblCopyContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDefaultContract" runat="server" Text="Default Contract" Checked='<%# Bind("Function_Default_Contract") %>' Enabled="false" />
              <asp:Label ID="lblDefaultContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDeleteContract" runat="server" Text="Delete Contract" Checked='<%# Bind("Function_Delete_Contract") %>' Enabled="false" />
              <asp:Label ID="lblDeleteContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkSplitContract" runat="server" Text="Split Contract" Checked='<%# Bind("Function_Split_Contract") %>' Enabled="false" />
              <asp:Label ID="lblSplitContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkContract" runat="server" Text="Link/Unlink Contract" Checked='<%# Bind("Function_Link_Unlink_Contract") %>' Enabled="false" />
              <asp:Label ID="lblLinkUnlinkContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkGenerateDraftContract" runat="server" Text="Generate Draft Contract" Checked='<%# Bind("Function_Generate_Draft_Contract") %>'  Enabled="false" />
              <asp:Label ID="lblGenerateDraftContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkUpdateGoldenRulesPrice" runat="server" Text="Update 5 Golden Rules, Supplier & Price" Checked='<%# Bind("Function_Update_Golden_Rules_Price") %>' Enabled="false" />
              <asp:Label ID="lblUpdateGoldenRulesPriceValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkMatchUnmatchedQty" runat="server" Text="Matching Sales & Purchase with Unmatched Qty" Checked='<%# Bind("Function_Match_Unmatched_Qty") %>' Enabled="false" />
              <asp:Label ID="lblMatchUnmatchedQtyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkContractAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_Contract_Audit") %>' Enabled="false" />
              <asp:Label ID="lblContractAuditValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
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
                <asp:CheckBox Height="22px" ID="chkConfirmSCPC" runat="server" Text="Confirm SC/PC" Checked='<%# Bind("Form_Confirm_SCPC") %>' Enabled="false" />
                <asp:Label ID="lblConfirmSCPCValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
              </td>
              <td width="380px">
                <asp:CheckBox Height="22px" ID="chkExportFPS" runat="server" Text="Export Purchase to Excel (FPS-Butterfly)" Checked='<%# Bind("Form_Export_FPS") %>' Enabled="false" />
                <asp:Label ID="lblExportFPSValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
              </td>
              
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
              <asp:CheckBox Height="22px" ID="chkContractReport" runat="server" Text="Contract Report" Checked='<%# Bind("Form_Contract_Report") %>' Enabled="false" />
              <asp:Label ID="lblContractReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContractListing" runat="server" Text="Contract Listing" Checked='<%# Bind("Form_Contract_Listing") %>' Enabled="false" />
              <asp:Label ID="lblContractListingValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td width="380px"></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkSetup" runat="server" Text="Setup"  Font-Bold="true" Checked='<%# Bind("Menu_Setup") %>' Enabled="false" />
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
              <asp:CheckBox Height="22px" ID="chkUserGroupAccessRights" runat="server" Text="User Group Access Rights" Checked='<%# Bind("Form_User_Group_Access_Rights") %>' Enabled="false" />
              <asp:Label ID="lblUserGroupAccessRightsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUserSetup" runat="server" Text="User Setup" Checked='<%# Bind("Form_User_Setup") %>' Enabled="false" />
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
     </table>   

      
     <asp:Panel runat="server" ID="pnlStatus" Visible="true" > 
        
        <br />
        <div style="background-color:white!important;"><UserDefined:RequestStatus runat="server" Id="udcRequestStatus" /></div>
      </asp:Panel>
                   
      <div  class="buttons" >
         <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
          <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeUser_Click"/>
          <asp:Button ID="btnSaveUser"      runat="server"                        CommandName="Update" Text="Save"            class="cssButtonMid"    />
          <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update" Text="Save & New"     class="cssButtonMid"       CommandArgument="SaveNew"/>
          <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"        class="cssButton"                               OnClick="btnSubmit_Click" />     
          <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"         class="cssButtonMid"                               OnClick="btnDeleteUser_Click"/>      
          <asp:Button ID="btnAcknowledge"   runat="server" Style="display: none"  Text="Acknowledge"   class="cssButtonMid"                               OnClick="btnAcknowledge_Click" />     
          <asp:Button ID="btnAddNewUser"    runat="server" Style="display: none"  Text="Add New"        class="cssButton"                               OnClick="btnAddNewUser_Click" />
          <asp:Button ID="btnCopyProfile"   runat="server" Style="display: none"  Text="Copy Profile"   class="cssButtonMid"                            OnClick="btnCopyProfile_Click"/>
          <asp:Button ID="btnReactivateUser" runat="server"                       Text="Reactivate User" class="cssButtonMid"                  OnClick="btnReactivateUser_Click"/>
          <asp:Button ID="btnResetPassword" runat="server"                        Text="Reset Password" class="cssButtonMid"                            OnClick="btnResetPassword_Click"/>
          <asp:Button ID="btnAuditUser"     runat="server" Style="display: none"  Text="Audit"          class="cssButton"                               OnClick="btnAuditUser_Click"/>
          <asp:Button ID="btnPrintUser"     runat="server"                        Text="Print"          class="cssButtonMid"                               OnClick="btnPrintUser_Click"/>
          <asp:Button ID="btnHelp"          runat="server"                        Text="Help"           class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
          <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel"   Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUser_Click"  />
   
          <!-- Delete user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUser" DisplayModalPopupID="mpeDeleteUser"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteUser"  runat="server" TargetControlID="btnDeleteUser" PopupControlID="pnlDeleteUser" OkControlID="btnDeleteUserOK" CancelControlID="btnDeleteUserCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteUser" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteUserTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteUserConfirmation" Text="Do you want to deactivate this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteUserOK"     runat="server" Text="OK" class="cssButtonMid" CausesValidation="false"  />
              <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid"  CausesValidation="false" />
            </div>
          </asp:Panel>  
          
          <!-- Reactivate user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmReactivate" runat="server" TargetControlID="btnReactivateUser" DisplayModalPopupID="mpeReactivateUser"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeReactivateUser"  runat="server" TargetControlID="btnReactivateUser" PopupControlID="pnlReactivateUser" OkControlID="btnReactivateUserOK" CancelControlID="btnReactivateUserCancel" BackgroundCssClass="cssPopupModalBackground" />
            
          
          <asp:Panel ID="pnlReactivateUser" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgReactivateUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblReactivateUserTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litReactivateUserConfirmation" Text="Do you want to reactivate this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnReactivateUserOK"     runat="server" Text="Reactivate" class="cssButtonMid" />
              <asp:Button ID="btnReactivateUserCancel" runat="server" Text="Cancel" class="cssButtonMid" />
            </div>
          </asp:Panel>              
          
          
          <!-- Reset password popup confirmation -->
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmResetPassword" runat="server" TargetControlID="btnResetPassword" DisplayModalPopupID="mpeResetPassword"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeResetPassword"  runat="server" TargetControlID="btnResetPassword" PopupControlID="pnlResetPassword" OkControlID="btnResetPasswordOK" CancelControlID="btnResetPasswordCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlResetPassword" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgResetPasswordIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblResetPasswordTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litResetPasswordConfirmation" Text="Do you want to reset password for this user?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnResetPasswordOK"     runat="server" Text="OK"     class="cssButton" />
              <asp:Button ID="btnResetPasswordCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>
          
          <!-- Reset password success popup -->
          <asp:Button runat="server" ID="btnPopupHiddenForModal" style="display: none" />
          <ajaxtoolkit:ModalPopupExtender ID="mpeResetDone"  runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlResetPasswordDone" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlResetPasswordDone" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image ID="Image1" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
              <td><asp:Label runat="server" ID="lblResetPasswordDoneTitle" Text="Information"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center>
              <asp:Literal runat="server" ID="litResetPasswordDone" Text="Password has been reset and emailed to the user."/>
              <br />
              <asp:Label runat="server" ID="lblUserPassword"/>
            </center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnResetDoneOK" runat="server" Text="OK" class="cssButton" />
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
