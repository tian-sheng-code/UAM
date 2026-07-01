<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Login" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
  <title>System Name</title>
  <link href="~/css/basic.css" rel="stylesheet" type="text/css"/>
  <link href="~/css/textbox.css" rel="stylesheet" type="text/css"/>
  <link href="~/css/button.css" rel="stylesheet" type="text/css"/>
  <link href="~/css/panel.css" rel="stylesheet" type="text/css"/>
</head>

<body style="margin-top:15px; height:550px">
  <center>
    <form id="frmLogin" runat="server">
                    
      <ajaxToolkit:ToolkitScriptManager runat="server" />
       
      <%-- login --%>
      <div id="cssPageWrapper" style="width:800px; height:500px; background-color:#FAFA7A;">
        <asp:Panel runat="server" ID="pnlLoginBox" Width="100%" BorderStyle="None" HorizontalAlign="Left" Height="100%">
         
        <div style="margin-top:15px; margin-bottom:15px; margin-left:15px; margin-right:15px">
          <table>
          <tr>
            <td valign="top">
              <asp:Image runat="server" ID="imgLogoApp" ImageUrl="images/logo/logo_app.png"/>
            </td>
            <td valign="top">
              <br />
              <br />
              <br />
              <br />
              <br />
              <br />
              <br />
              <asp:Label runat="server" ID="lblLoginTitle"   class="cssLoginTitle"   Text="User Access Management"/><br />
              <asp:Label runat="server" ID="lblLoginVersion" class="cssLoginVersion" Text="Version x.x"/>         
            </td>
          </tr>
          </table>          
        </div>        
       <table>
          <tr style="vertical-align:bottom">
          <td style="width:100%">         
          </td>
          <td style="width:400px; text-align:right">   
            <div style="width:300px; border: 1px solid #f4b86a; text-align:left; margin-top:10px; margin-right:10px; margin-bottom:20px">
              <table style="width:95%; margin-left:8px; margin-right:10px; margin-bottom:10px">
              <tr>
                <td>            
                  <table>
                  <tr>
                    <td width="150px"></td>
                    <td width="150px" style="text-align:right"><asp:LinkButton ID="lnkForgotPassword" runat="server" Text="Forgot Password" CausesValidation="false" style="color:Blue" /></td>
                  </tr>            
                  </table><br />                                           
                  <table style="margin-top:10px">   
                                
                  <tr>
                    <td style="width:170px"><asp:Label ID="lblUserID" runat="server" Text="User ID"/></td>
                    <td style="width:200px; text-align:right">
                      <asp:TextBox ID="txtUserID" runat="server" class="cssTextBoxMandatory" Width="170px" MaxLength="12" EnableViewState="true" />                  
                      <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID" Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
                    </td>
                  </tr>
                  <tr>
                    <td><asp:Label ID="lblPassword" runat="server" Text="Password"/></td>
                    <td style="text-align:right">
                      <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" class="cssTextBoxMandatory" Width="170px" EnableViewState="true" />                  
                      <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Please enter Password" Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vcePassword" runat="Server" TargetControlID="rfvPassword" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
                    </td>
                  </tr> 
                  <tr>
                    <td><asp:Label ID="lblLanguage" runat="server" Text="Language"/></td>
                    <td style="text-align:right" >
                      <asp:DropDownList ID="lstLanguage" runat="server" Width="175px" EnableViewState="true" >                       
                      </asp:DropDownList>                    
                    </td>
                  </tr>                   
                  </table>
                  <table style="margin-top:10px">
                  <tr>
                    <td style="width:370px">
                      <asp:Button ID="btnLogin" runat="server" Text="Login" class="cssButtonLogin" Width="100%" Height="50px" />
                    </td>
                  </tr>
                  </table>
                </td>
              </tr>
              </table>
            </div>
         </td>
        </tr>
        </table>       
           </asp:Panel>
      </div>
            
      <%-- Others --%>
      <UserDefined:ShowPopup ID="popShowPopup" runat="server" />
            
    </form>
  </center>


</body>

</html>