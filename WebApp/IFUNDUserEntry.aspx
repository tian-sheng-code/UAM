<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="IFUNDUserEntry.aspx.vb" Inherits="IFUNDUserEntry" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>
<%@ Register Src="~/controls/IfundCompanyBrowse.ascx"   TagName="IfundCompanyBrowse"        TagPrefix="UserDefined" %> 

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="IFUND" TypeName="IFUNDManager"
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
  
   <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="IFUNDManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
 <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
   <asp:ObjectDataSource ID="dtsApprovalStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSAPPROVALSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
 <asp:ObjectDataSource ID="dtsGroupName" runat="server" SelectMethod="GetGroupNameList" TypeName="IFUNDManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
   <asp:ObjectDataSource ID="dtsCompanyList" runat="server" SelectMethod="GetGroupCompanyNameList" TypeName="IFUNDManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="txtSelectedGroupID" Name="rIntGroupID" Type="Int32" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    <asp:ObjectDataSource ID="dtsCompanyUserList" runat="server" SelectMethod="GetGroupLinkCompUserList" TypeName="IFUNDManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
   <asp:HiddenField ID="txtSelectedGroupID" runat="server" Value="0" />
         
  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser">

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
            runat = "server" />
          <%-- User ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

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
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
       </td>
      </tr>  
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">         
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsUserListStatus" Enabled="false" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownReadOnly" OnDataBound="lstStatusCode_DataBound" >
          
          </asp:DropDownList>
        </td>            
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
        <td class="cssLabel"><asp:label ID="lblUserRole" runat="server" Text="User Role"/></td>
        <td>
          <asp:DropDownList ID="lstUserRole" runat="server" Width="204px" class="cssDropdownMandatory" OnDataBound="lstUserRole_DataBound">
          <asp:ListItem Text="1 - Normal User" Value="1" />
          <asp:ListItem Text="2 - Verification Supervisor" Value="2" />
          <asp:ListItem Text="3 - Approval Officer" Value="3" />
          <asp:ListItem Text="4 - Invoice Approval Officer" Value="4" />
          <asp:ListItem Text="5 - Super User" Value="5" />
          </asp:DropDownList>
        </td>            
      </tr>
      <asp:Panel ID="pnlAdminSetup" runat="server"> 
      <tr>  
        <td class="cssLabel"><asp:label ID="lblAdminRole" runat="server" Text="Admin Role"/></td>
        <td>
          <asp:CheckBox ID="chkAdminRole" Height="22px" runat="server" Text="" Checked='<%# Bind("Admin_Check") %>' AutoPostBack="true" OnCheckedChanged="chkAdminRole_CheckedChanged" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
     
      </asp:Panel>
       <asp:Panel ID="pnlLimitedAdminSetup" runat="server"> 
      <tr>  
        <td class="cssLabel"><asp:label ID="lblLimitedAdmin" runat="server" Text="Limited Admin"/></td>
        <td>
          <asp:CheckBox ID="chkLimitedAdmin" Height="22px" runat="server" Text="" Checked='<%# Bind("Limited_Admin") %>' AutoPostBack="true" OnCheckedChanged="chkLimitedAdmin_CheckedChanged" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
      </asp:Panel>
      <asp:Panel ID="pnlSetting" runat="server">
        <tr>
          <td class="cssLabel"><asp:label ID="lblFD" runat="server" Text="Involve in FD/Loan"/></td>
          <td>
            <asp:CheckBox ID="chkFD" Height="22px" runat="server" Text="" Checked='<%# Bind("FD_Check") %>'  />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblContract" runat="server" Text="Involve in Contract"/></td>
          <td>
            <asp:CheckBox ID="chkContract" Height="22px" runat="server" Text="" Checked='<%# Bind("Contract_Check") %>' AutoPostBack="true" OnCheckedChanged="chkContract_CheckedChanged"  />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
         <tr>
          <td class="cssLabel"><asp:label ID="lblContractAdmin" runat="server" Text="Contract Admin"/></td>
          <td>
            <asp:CheckBox ID="chkContractAdmin" Height="22px" runat="server" Text="" Checked='<%# Bind("ContractAdmin_Check") %>'  Enabled ="false"  />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
      </asp:Panel>
      <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
             <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
              <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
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
              <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" Text="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

             </td>
          </tr>
      
        </asp:Panel>

      </table>      
    <UserDefined:IfundCompanyBrowse id="ctrIfundCompanyBrowse" runat="server"/> 

      <div  class="buttons">
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnSaveUser"        runat="server"                        CommandName="Insert"  Text="Save"       class="cssButtonMid" />
        <asp:Button ID="btnSaveNewUser"     runat="server" Style="display: none"  CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
         <asp:Button ID="btnSubmit"        runat="server"                                                Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />      
        <asp:Button ID="btnHelp"            runat="server"                                              Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
        <asp:Button ID="btnCloseUser"       runat="server"                        CommandName="Cancel"  Text="Cancel"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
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
      
      <asp:Label ID="lblSystemCompanyName"  runat="server" Text="Text" /><br><br>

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
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="100" class="cssTextBoxMandatory" />
          <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
        <td></td> 
        <td ></td> 
      </tr>
       <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
          <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
        <td ></td> 
        <td ></td> 
      </tr>   
      <tr>   
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"/>          
          <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
      </tr>       
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">    
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsUserListStatus" Enabled="false" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownReadOnly" OnDataBound="lstStatusCode_DataBound" >
          
          </asp:DropDownList>
          <asp:Label ID="lblStatusValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>            
      </tr>
          </asp:Panel>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserRole" runat="server" Text="User Role"/></td>
        <td>
          <asp:DropDownList ID="lstUserRole" runat="server" Width="204px" class="cssDropdownMandatory" OnDataBound="lstUserRole_DataBound" >
          <asp:ListItem Text="1 - Normal User" Value="1" />
          <asp:ListItem Text="2 - Verification Supervisor" Value="2" />
          <asp:ListItem Text="3 - Approval Officer" Value="3" />
          <asp:ListItem Text="4 - Invoice Approval Officer" Value="4" />
          <asp:ListItem Text="5 - Super User" Value="5" />
          </asp:DropDownList>
          <asp:Label ID="lblUserRoleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>            
      </tr>
      <asp:Panel ID="pnlAdminSetup" runat="server"> 
      <tr>  
        <td class="cssLabel"><asp:label ID="lblAdminRole" runat="server" Text="Admin Role"/></td>
        <td>
          <asp:CheckBox ID="chkAdminRole" Height="22px" runat="server" Text="" Checked='<%# Bind("Admin_Check") %>' AutoPostBack="true" OnCheckedChanged="chkAdminRole_CheckedChanged" />
          <asp:Label ID="lblAdminRoleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
     
      </asp:Panel>
       <asp:Panel ID="pnlLimitedAdminSetup" runat="server"> 
      <tr>  
        <td class="cssLabel"><asp:label ID="lblLimitedAdmin" runat="server" Text="Limited Admin"/></td>
        <td>
          <asp:CheckBox ID="chkLimitedAdmin" Height="22px" runat="server" Text="" Checked='<%# Bind("Limited_Admin") %>' AutoPostBack="true" OnCheckedChanged="chkLimitedAdmin_CheckedChanged" />
          <asp:Label ID="lblLimitedAdminValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
      </asp:Panel>
      <asp:Panel ID="pnlSetting" runat="server">
        <tr>
          <td class="cssLabel"><asp:label ID="lblFD" runat="server" Text="Involve in FD/Loan"/></td>
          <td>
            <asp:CheckBox ID="chkFD" Height="22px" runat="server" Text="" Checked='<%# Bind("FD_Check") %>'  />
            <asp:Label ID="lblFDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblContract" runat="server" Text="Involve in Contract"/></td>
          <td>
            <asp:CheckBox ID="chkContract" Height="22px" runat="server" Text="" Checked='<%# Bind("Contract_Check") %>' AutoPostBack="true" OnCheckedChanged="chkContract_CheckedChanged"   />
            <asp:Label ID="lblContractValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
          <tr>
          <td class="cssLabel"><asp:label ID="lblContractAdmin" runat="server" Text="Contract Admin"/></td>
          <td>
            <asp:CheckBox ID="chkContractAdmin" Height="22px" runat="server" Text="" Checked='<%# Bind("ContractAdmin_Check") %>'    />
            <asp:Label ID="lblContractAdminValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
      </asp:Panel>
      <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
             <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
              <asp:Label ID="lblEffectiveDateValueChanged" runat="server" Text="*" CssClass="cssLabelOK" Visible="False" />
              <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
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
              <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" Text="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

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
          <td class="cssLabel"><asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible ="false" /></td> 
          <td >
            <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Visible ="false" />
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
          <td class="cssLabel"><asp:label ID="lblApprover2ID" runat="server" Text="Approver 2" Style="display: none"/></td> 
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
    <table>
   
    <UserDefined:IfundCompanyBrowse id="ctrIfundCompanyBrowse" runat="server"/> 
     <%--
    <asp:Panel ID="pnlRelatedCompany" runat="server"> 
       
       <tr>
       <td class="cssLabel"><asp:label ID="lblRelatedCompany" runat="server" Text="Related Company Setting" Font-Bold="true"/></td>
       
       </tr> 
       <tr>
       
        <td>
          <asp:label ID="lblGroup" runat="server" Text="Group"/>
          <br />
          <asp:DropDownList id="lstGroupName" runat="server"  DataSourceID="dtsGroupName" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" autopostback="True" OnSelectedIndexChanged="lstGroupName_SelectedIndexChanged" OnDataBound="lstGroupName_DropDownCode_DataBound" OnPreRender="lstGroupName_DropDownCode_PreRender" />
          <br />
          <asp:label ID="lblCompany" runat="server" Text="Companies"/>
          <br />
          <asp:ListBox ID="lstGroupCompanyName" runat="server" DataSourceID="dtsCompanyList" DataTextField="CompanyName" DataValueField="CompanyID" Width="300px" Height="150px" ></asp:ListBox>
        </td>
        <td valign="top" style="text-align:center" width="80px">
         <br />
          <asp:ImageButton ID = "btnAddCompany"  runat="server"  ImageUrl="~/images/gridview/add.png"    OnClick ="btnAddCompany_Click"  />
          <asp:ImageButton ID = "btnDeleteCompany"    runat="server"  ImageUrl="~/images/gridview/delete.png"      OnClick ="btnDeleteCompany_Click"  />
        </td> 
        <td valign="top" >
          <asp:label ID="lblRelatedCompanyGroup" runat="server" Text="Related Company Group"/>
          <asp:Label ID="lblRelatedCompanyGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <br />
          <asp:ListBox ID="lstCompanyUser" runat="server" DataSourceID="dtsCompanyUserList" DataTextField="Description" DataValueField="Code" Width="300px" Height="190px" ></asp:ListBox>
        </td> 
       </tr>      
      </asp:Panel>
   --%>
              </table>   
 <br />
     <asp:Panel runat="server" ID="pnlStatus" Visible="true" > 
        
        <br />
        <div style="background-color:white!important;"><UserDefined:RequestStatus runat="server" Id="udcRequestStatus" /></div>
      </asp:Panel>                   
      <div  class="buttons">
        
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
              <asp:Button ID="btnDeleteUserOK"     runat="server" Text="OK" class="cssButtonMid" />
              <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid" />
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
           <!-- Delete Company popup confirmation -->
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDeleteCompany" runat="server" TargetControlID="btnDeleteCompany" DisplayModalPopupID="mpeDeleteCompany"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteCompany"  runat="server" TargetControlID="btnDeleteCompany" PopupControlID="pnlDeleteCompany" OkControlID="btnDeleteCompanyOK" CancelControlID="btnDeleteCompanyCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteCompany" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="Image2" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteGroupTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteGroup" Text="Do you want to unlink selected group from this user?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteCompanyOK"     runat="server" Text="OK"     class="cssButton" />
              <asp:Button ID="btnDeleteCompanyCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>
          
       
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






