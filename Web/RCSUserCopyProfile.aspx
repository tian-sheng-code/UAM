<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RCSUserCopyProfile.aspx.vb" Inherits="RCSUserCopyProfile" ValidateRequest="false"%>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="RCS" TypeName="RCSManager"  SelectMethod="GetUser">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
       <asp:QueryStringParameter Name="rStrSourceTableType"  DefaultValue=""  Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
           
<asp:FormView ID="frmUser" runat="server" DefaultMode="ReadOnly" DataSourceID="dtsUser">
    <ItemTemplate>
    
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />  
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />
      
      <asp:Label ID="lblExistingUser" runat="server" Text="Existing User" Font-Bold="true" />
      <table>
      <tr>
        <td class="cssLabel" ><asp:label width="180px" ID="lblExistingUserID" runat="server" Text="User ID"/></td>
        <td width="450px" >
          <asp:TextBox ID="txtExistingUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"  Visible="false" />
          <asp:TextBox ID="txtAccountAD" runat="server" Text='<%# Bind("User_Login_ID") %>' Width="100px" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true"  />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblExistingUserName" runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtExistingUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblExistingEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtExistingEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
      </table>
      <asp:Label ID="lblNewUser" runat="server" Text="New User Information" Font-Bold="true" />
      <table>
        <tr>
          <td class="cssLabel" ><asp:label width="180px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td width="450px" >
            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
            <asp:TextBox ID="txtUserID" runat="server" Text="" Width="100px" MaxLength="50" class="cssTextBoxMandatory"  />
            <UserDefined:GridPopup ID ="gppUser"
              Popup_URL = "popup_pages/EmployeeList.aspx"
              Popup_WindowName = "UserWindow"
              Popup_Width = "790px"
              Popup_Height = "485px"
              Popup_Left = "100px"
              Popup_Top = "100px"
              Parameter_Value1 = "RMI"
              Button_CSS = "cssButtonPopUp"
              AutoPostBack = "True"    
              TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
              runat = "server" />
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
            <asp:TextBox ID="txtUserName" runat="server" Text="" Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblFullName" runat="server" Text="Full Name"/></td>
          <td>
            <asp:TextBox ID="txtFullName" runat="server" Text="" Width="400px" MaxLength="100" class="cssTextBoxMandatory" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName" ErrorMessage="Please enter Full Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceFullName" runat="Server" TargetControlID="rfvFullName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>        <tr>
          <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td>
            <asp:TextBox ID="txtEmail" runat="server" Text="" Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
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
          <td class="cssLabel"><asp:label ID="lblADAccount" runat="server" Text="AD Account"/></td>
          <td>
            <asp:TextBox ID="txtADAccount" runat="server" Text="" Width="100px" MaxLength="50" class="cssTextBoxMandatory"  />          
            <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount1" runat="Server" TargetControlID="rfvADAccount" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            <asp:RegularExpressionValidator runat="server" ID="revADAccount" ControlToValidate="txtADAccount" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount2" runat="Server" TargetControlID="revADAccount" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>   
        <tr>   
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text="" Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
        </tr>      
            
        <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBox" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
              <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBox" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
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
       
        </asp:Panel>
      </table>      

      <div style="text-align:right;">
        <br>
        <asp:Button ID="btnSaveUser"        runat="server"                        Text="Save"       class="cssButton" OnClick="btnSaveUser_Click" />
        <asp:Button ID="btnCloseUser"       runat="server"                        Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
      </div>
      
      <!-- Save user popup confirmation -->    
      <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmSave" runat="server" TargetControlID="btnSaveUser" DisplayModalPopupID="mpeSaveUser"/>                   
      <ajaxtoolkit:ModalPopupExtender    ID="mpeSaveUser"  runat="server" TargetControlID="btnSaveUser" PopupControlID="pnlSaveUser" OkControlID="btnSaveUserOK" CancelControlID="btnSaveUserCancel" BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlSaveUser" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgSaveUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="lblSaveUserTitle" Text="Confirmation"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Literal runat="server" ID="litSaveUserConfirmation" Text="Do you want to make a copy for this profile?"/></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnSaveUserOK"     runat="server" Text="Delete" class="cssButton" />
          <asp:Button ID="btnSaveUserCancel" runat="server" Text="Cancel" class="cssButton" />
        </div>
      </asp:Panel>  
      
      <!-- User Exist popup confirmation -->    
      <asp:Button runat="server" ID="btnHiddenUserExistPopup" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeUserExist"  runat="server" TargetControlID="btnHiddenUserExistPopup" PopupControlID="pnlUserExist" CancelControlID="btnUserExistCancel" BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlUserExist" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgUserExist" ImageUrl="~/images/icons/iconWarning.gif" /></td>
          <td><asp:Label runat="server" ID="lblUserExistTitle" Text="Warning"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Literal runat="server" ID="litUserExist" Text="Duplication of Record - User ID exists in the system <br />Do you want to check the existing user setup?" /></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnUserExistOK"     runat="server" Text="Delete" class="cssButton" OnClick="btnUserExistOK_Click" />
          <asp:Button ID="btnUserExistCancel" runat="server" Text="Cancel" class="cssButton" />
        </div>
      </asp:Panel> 
      
      
       <!-- Admin Error popup Warning -->    
      <asp:Button runat="server" ID="btnHiddenAdminCopy" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeAdminCopy"  runat="server" TargetControlID="btnHiddenAdminCopy" PopupControlID="pnlAdminCopy" CancelControlID="btnAdminCopyCancel" BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlAdminCopy" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgAdminCopy" ImageUrl="~/images/icons/iconWarning.gif" /></td>
          <td><asp:Label runat="server" ID="lblAdminCopyTitle" Text="Warning"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Literal runat="server" ID="litAdminCopyWarning" Text="Admin / Limited Admin user profile cannot be used for Copy Profile function" /></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnAdminCopyOK"     runat="server" Text="OK" class="cssButton" OnClick="btnAdminCopyOK_Click" CausesValidation="false" />
          <asp:Button ID="btnAdminCopyCancel" runat="server" Text="Cancel" class="cssButton" style="display: none"  />
        </div>
      </asp:Panel> 
      
    </ItemTemplate>
</asp:FormView>

</asp:Content>