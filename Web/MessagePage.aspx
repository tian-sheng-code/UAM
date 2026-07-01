<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MessagePage.aspx.vb" Inherits="MessagePage" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" Runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />
  
  <asp:Panel ID="pnlMessage" runat="server" CssClass="cssMessagePanel">

    <div style="text-align:justify">
      <asp:Label runat="server" ID="lblPageTitle" Text="Issue" CssClass="cssScreenTitle"/><br /><br />      
      <br />
      <asp:Label runat="server" ID="lblLine01" /><br /><br />
      <asp:Label runat="server" ID="lblLine02" /><br />
      <br />
    </div>
  </asp:Panel>

</asp:Content>
