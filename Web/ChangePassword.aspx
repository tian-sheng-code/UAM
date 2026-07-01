<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ChangePassword.aspx.vb" Inherits="ChangePassword"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
  
  <%-- Forgot Password --%>

  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br><br>
  
  <asp:Panel ID="pnlChangePassword" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
             
      <table style="margin-top:10px">
      <tr>
        <td style="width:250px"><asp:Label ID="lblPassword" runat="server" Text="Password"/></td>
        <td><asp:TextBox ID="txtPassword" TextMode="Password" runat="server" class="cssTextBoxMandatory" Width="300px" />
          <%-- Password Validation --%>
          <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Please enter Password" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePassword" runat="Server" TargetControlID="rfvPassword" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
        </td>
        <td style="width:30px"></td>
        <td></td>
      </tr>
      <tr>
        <td><asp:Label ID="lblNewPassword" runat="server" Text="New Password"/></td>
        <td><asp:TextBox ID="txtNewPassword" TextMode="Password" runat="server" class="cssTextBoxMandatory" Width="300px" />
          <%-- New Password Validation --%>
          <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword" ErrorMessage="Please enter New Password" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceNewPassword" runat="Server" TargetControlID="rfvNewPassword" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <%-- Password Expression Validation --%>
          <asp:RegularExpressionValidator runat="server" ID="revNewPassword" ControlToValidate="txtNewPassword" ErrorMessage="Password must be between 6 and 12 characters and consists the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceNewPassword2" runat="Server" TargetControlID="revNewPassword" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>
        <td></td>
        <td></td>
      </tr> 
      <tr>
        <td><asp:Label ID="lnkCfmPassword" runat="server" Text="Confirm New Password"/></td>
        <td><asp:TextBox ID="txtCfmPassword" TextMode="Password" runat="server" class="cssTextBoxMandatory" Width="300px"/>
          <%-- Confirm Password Validation --%>
          <asp:RequiredFieldValidator ID="rfvCfmPassword" runat="server" ControlToValidate="txtCfmPassword" ErrorMessage="Please confirm New Password" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCfmPassword" runat="server" TargetControlID="rfvCfmPassword" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          
          <%-- Compare Password Validation --%>
          <asp:CompareValidator id="cmpPassword" runat="server" ControlToValidate="txtCfmPassword" ErrorMessage="Confirm Password must match the New Password" ControlToCompare="txtNewPassword" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcePasswordCompare" TargetControlID="cmpPassword" />             
        </td>
        <td></td>
        <td>
          <asp:Button ID="btnChangePassword" runat="server" Text="Change Password"  class="cssButtonMid" />
          <asp:Button ID="btnCancel"         runat="server" Text="Cancel"           class="cssButton" CausesValidation="False" />
        </td>
      </tr>           
      </table>    
    </div>
  </asp:Panel>

</asp:Content>