<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="UserEntry.aspx.vb" Inherits="UserEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/UserGroupBrowse.ascx"        TagName="UserGroupBrowse"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/UserSectionOwnerBrowse.ascx" TagName="UserSectionOwnerBrowse" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/UserItemProvider.ascx"       TagName="UserItemProvider"       TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="User" TypeName="UserManager"
       SelectMethod="GetUser"
       InsertMethod="InsertUpdateUser" 
       UpdateMethod="InsertUpdateUser" 
       DeleteMethod="DeleteUser">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 

  

  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
         <%-- buttons --%>
     <div class="buttons">
    
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
      <asp:Button ID="btnSaveUser"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewUser" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseUser"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
     </div>      
         
         <br /><br />

      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblUserID" runat="server" Text="User ID"/></td>
        <td>
          <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
          &nbsp;&nbsp;<asp:label ID="lblAuto" runat="server" Text="(auto)" Visible="false"/>
          <%-- User ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="450px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="450px" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender runat="Server" TargetControlID="revEmail" />
        </td>
      </tr>      
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      <tr>
        <td valign="bottom"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
        <td>
          <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          &nbsp;&nbsp;
          <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
          &nbsp;&nbsp;
          <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox"/>             
          <%-- Active Until Validation --%>
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>   
      </table>      

      
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
       <%-- buttons --%>
     <div class="buttons">
   
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnLockModeUser"  runat="server"                      Text="Edit Mode"      class="cssButtonMid"     CommandArgument="View"    OnClick="btnLockModeUser_Click"/>
        <asp:Button ID="btnAccessRight"   runat="server" Style="display: none" Text="Access Rights"       class="cssButtonMid" OnClick="btnAccessRights_Click"/>
        <asp:Button ID="btnSaveUser"      runat="server" CommandName="Update" Text="Save"           class="cssButton"/>
        <asp:Button ID="btnSaveNewUser"   runat="server" CommandName="Update" Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew"/>
        <asp:Button ID="btnDeleteUser"    runat="server" CommandName="Delete" Text="Delete"         class="cssButton"/>      
        <asp:Button ID="btnAddNewUser"    runat="server"                      Text="Add New"        class="cssButton"                               OnClick="btnAddNewUser_Click" />
        <asp:Button ID="btnResetPassword" runat="server"                      Text="Reset Password" class="cssButtonMid"                  OnClick="btnResetPassword_Click"/>
        <asp:Button ID="btnAuditUser"     runat="server"                      Text="Audit"          class="cssButton"                               OnClick="btnAuditUser_Click" Style="display: none"/>
        <asp:Button ID="btnPrintUser"     runat="server" Style="display: none" Text="Print"          class="cssButton"                               OnClick="btnPrintUser_Click"/>
        <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel" Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUser_Click"  />
      </div>      
        
         <br /><br />
          
      <table>
      <tr>
        <td class="cssLabel" style="width:200px"><asp:label ID="lblUserID" runat="server" Text="User ID"/></td>
        <td><asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="450px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />            
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="450px" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
      </tr>      
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      <tr>
        <td valign="bottom"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
        <td>
          <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          &nbsp;&nbsp;
          <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
          &nbsp;&nbsp;
          <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox"/>             
          <%-- Active Until Validation --%>
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>       
      </table>
                 
      <UserDefined:UserGroupBrowse        id="ctrUserGroupBrowse"        runat="server"/>      
      <UserDefined:UserSectionOwnerBrowse id="ctrUserSectionOwnerBrowse" runat="server"/>   
      <UserDefined:UserItemProvider       id="ctrUserItemProvider"       runat="server"     Visible ="false" /> 
        
         
                        
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>
       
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
            <center><asp:Literal runat="server" ID="litDeleteUserConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteUserOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButton" />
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
              <td style="width:50px"><asp:Image runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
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
