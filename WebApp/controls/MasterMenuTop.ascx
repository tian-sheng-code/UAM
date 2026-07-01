<%@ Control Language="VB" AutoEventWireup="false" CodeFile="MasterMenuTop.ascx.vb" Inherits="MasterMenuTop" %>


  
<asp:Panel runat="server" ID="pnl" BorderWidth="0" Height="60px">
 <asp:ObjectDataSource ID="dtsMenuList" runat="server" SelectMethod="GetPopulateMenusTop" TypeName="MenuManager">
    <SelectParameters>
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
<table width="100%" style="height:100%" >


   

<tr >
    <td style ="text-align:left" rowspan ="2"> <asp:Image runat="server" ID="imgLogo" Height="40px"  />  </td> 
    <td style="text-align:right"><asp:Label ID="lblWelcome" runat="server" Text="Welcome"></asp:Label></td>
</tr>    
<tr>    
  <td style="text-align:right"> 
    <asp:LinkButton ID="lnkChangePassword"          runat="server" CausesValidation="false">Change Password</asp:LinkButton>
    |
    <asp:LinkButton ID="lnkLogout"                  runat="server" CausesValidation="false">Logout</asp:LinkButton> 
  </td> 
</tr>
<tr   > 
  <td  colspan="4" style="text-align:right; vertical-align:bottom; ">
        <div id="divTopMenuBar">
        <asp:Menu ID="mnuMain" runat="server" Orientation="Horizontal" CssClass="cssMenuBox"
            StaticPopOutImageUrl="~/images/arrow_down.gif"
            DynamicPopOutImageUrl="~/images/arrow_down.gif"
            EnableViewState="true" RenderingMode="Table"
            StaticMenuItemStyle-CssClass="cssStaticMenu"
            DynamicMenuItemStyle-CssClass="cssDynamicMenu"
            StaticHoverStyle-CssClass="cssStaticMenuHover"
            DynamicHoverStyle-CssClass="cssDynamicMenuHover" >
          <DynamicHoverStyle CssClass="cssDynamicMenuHover" />
          <DynamicMenuItemStyle CssClass="cssDynamicMenu" />
          <DynamicMenuStyle BorderColor="#F4B86A" BorderStyle="Solid" BorderWidth="1px"   />
          <StaticHoverStyle CssClass="cssStaticMenuHover" />
          <StaticMenuItemStyle CssClass="cssStaticMenu" />
        </asp:Menu>
    </div>

    <asp:Repeater runat="server" ID="rptMenuList" DataSourceID="dtsMenuList" Visible="false">
    <ItemTemplate>
      <asp:HyperLink ID="lnkMenu" style="white-space:nowrap" runat="server" CausesValidation="false" NavigateUrl='<%# Bind("Navigate_URL") %>'><%#Eval("Description")%></asp:HyperLink>&nbsp;|&nbsp;
    </ItemTemplate>
    </asp:Repeater>
  </td>
 
</tr>
</table>
</asp:Panel>