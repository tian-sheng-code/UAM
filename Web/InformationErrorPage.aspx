<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="InformationErrorPage.aspx.vb" Inherits="InformationErrorPage" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" Runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />
  
  <asp:Panel runat="server" CssClass="cssMessagePanel">
    <div style="text-align:justify">

 
            <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>
 
      <asp:Label runat="server" ID="lblLine01" Text="Sorry, you may have difficulty to access the system due to one of these possibilities:"/><br /><br />
      <asp:Label runat="server" ID="lblLine02" Text="There may be a timeout due to high traffic" Font-Bold="true"/><br />
      <asp:Label runat="server" ID="lblLine03" Text="Resolution: Please try again later"/><br />
      <br />
      <asp:Label runat="server" ID="lblLine04" Text="Your session has been expired" Font-Bold="true"/><br />
      <asp:Label runat="server" ID="lblLine05" Text="Resolution: Please re-login to the system"/><br />
      <br />
      <asp:Label runat="server" ID="lblLine06" Text="Improper page navigation" Font-Bold="true"/><br />
      <asp:Label runat="server" ID="lblLine07" Text="Resolution: Please navigate between pages in a proper way"/><br />
      <br />
      <asp:Label runat="server" ID="lblLine08" Text="An unexpected error occured" Font-Bold="true"/><br />
      <asp:Label runat="server" ID="lblLine09" Text="Resolution: Please report to us"/><br />
      <br />
      <asp:Label runat="server" ID="lblLine10" Text="Should the problem still exists after a few rounds of trying, we would appreciate if you could report this issue to us."/><br />      
      <br />
    </div>
  </asp:Panel>

</asp:Content>
