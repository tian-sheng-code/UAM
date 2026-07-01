<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="MasterMenuTop.ascx.vb" Inherits="MasterMenuTop" %>



<asp:Panel runat="server" ID="pnl" BorderWidth="0" Height="60px">
    <asp:ObjectDataSource ID="dtsMenuList" runat="server" SelectMethod="GetPopulateMenusTop" TypeName="MenuManager">
        <SelectParameters>
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <nav id="menu-top" class="navbar navbar-expand-md navbar-dark bg-dark">
        <a class="navbar-brand" href="#" style="padding:0;">
            <img class="navbarlogo" src="Images/logo/footer-logo.svg" alt="...">
        </a>
        <button class="navbar-toggler collapsed" type="button" data-toggle="collapse" data-target="#navbar" aria-controls="navbar" aria-expanded="false" aria-label="Toggle navigation">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div id="navbar" class="navbar-collapse collapse">

            <div style="float: left">
                <asp:Menu ID="mnuMain" runat="server"
                    Orientation="Horizontal"
                    EnableViewState="false"
                    CssClass="nav navbar-fix-top"
                    StaticMenuStyle-CssClass="navbar "
                    StaticSelectedStyle-CssClass="active"
                    RenderingMode="List"
                    DynamicMenuStyle-CssClass="dropdown-menu"
                    DynamicMenuItemStyle-CssClass="dropdown"
                    StaticMenuItemStyle-HorizontalPadding="17"
                    DynamicEnableDefaultPopOutImage="true"
                    StaticEnableDefaultPopOutImage="false"
                    StaticMenuItemStyle-BackColor="#F5F5F5"
                    StaticMenuItemStyle-ForeColor="Black"
                    StaticMenuItemStyle-BorderStyle="Ridge"
                    StaticMenuItemStyle-BorderWidth="1"
                    StaticMenuItemStyle-BorderColor="LightGray"
                    StaticMenuStyle-VerticalPadding="5">
                </asp:Menu>
            </div>

            <asp:Repeater runat="server" ID="rptMenuList" DataSourceID="dtsMenuList">
                <ItemTemplate>
                    <li class="nav-item dropdown">
                        <a id="lnkMenu" class="nav-link dropdown-toggle" runat="server" onclick="overlay('show');" href='<%# Bind("Navigate_URL") %>'><%# Eval("Description") %></a>
                    </li>
                </ItemTemplate>
            </asp:Repeater>

        </div>
        <!–/.nav-collapse –>
    </nav>

    <div class="d-flex">
        <div class="mainTitle-container">
            <asp:Label runat="server" ID="lblApplicationTitle" CssClass="cssApplicationTitle" />
        </div>
        <div class="ml-auto b-welcome" style="padding-right: 10px;">
            <div style="text-align: right;">
                <asp:Label ID="lblWelcome" runat="server" Text="Welcome"></asp:Label>
            </div>
            <div>
                <asp:LinkButton ID="lnkChangePassword" runat="server" CausesValidation="false">Change Password</asp:LinkButton>
                |
    <asp:LinkButton ID="lnkLogout" runat="server" CausesValidation="false">Logout</asp:LinkButton>
            </div>


        </div>
    </div>

</asp:Panel>
