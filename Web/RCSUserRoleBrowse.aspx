<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RCSUserRoleBrowse.aspx.vb" Inherits="RCSUserRoleBrowse" ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">
 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtsUserRoles" runat="server" TypeName="RCSManager" DataObjectTypeName="RCS" SelectMethod="GetRoles" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchRoleName"   Name="rStrRoleName"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchRoleDesc"   Name="rStrRoleDesc"   Type="String" />
      <asp:Parameter                                        Name="rObjMessage"    Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br>
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br><br>
    
  <%-- search --%>
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table>
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblRoleName" runat="server" Text="Role Name"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchRoleName" runat="server" class="cssTextBox" Width="300px" MaxLength="20" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblRoleDesc" runat="server" Text="Role Description"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchRoleDesc" runat="server" class="cssTextBox" Width="300px" MaxLength="400" /></td>        
        <td></td>
        <td><asp:Button ID="btnSearchUserRole" runat="server" Text="Search"  OnClick="btnSearchUserRole_Click" class="cssButton" /></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      
      </table>    
    </div>
  </asp:Panel>
  
  <br />

  <%-- buttons --%>
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom"></td>
      <td style="text-align:right">
        <asp:Button ID="btnAddNewUserRole" runat="server" Text="Add New" OnClick="btnAddNewUserRole_Click" class="cssButton" />        
        </td>
        <td style="width:10px;"> &nbsp;</td>
        <td style="text-align:right">
        <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" class="cssButton" />        
      </td>
    </tr>
  </table>
     
  <%-- grid --%>
  <asp:UpdatePanel ID="udpUserRole" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwUserRole" runat="server" 
                  DataSourceID="dtsUserRoles" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Role_ID" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>

        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Role_ID,System_Code" DataNavigateUrlFormatString="~/RCSUserRoleEntry.aspx?id={0}&t={1}" DataTextField="Role_Name"   HeaderText="Role Name ▲" ControlStyle-Width="350px" SortExpression="Role_Name"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Role_ID,System_Code" DataNavigateUrlFormatString="~/RCSUserRoleEntry.aspx?id={0}&t={1}" DataTextField="Role_Desc"   HeaderText="Role Description" ControlStyle-Width="750px" SortExpression="Role_Desc"   HeaderStyle-HorizontalAlign="Left"/>
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchUserRole" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpUserRole">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>



