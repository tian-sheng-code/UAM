<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="UserBrowse.aspx.vb" Inherits="UserBrowse" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtsUsers" runat="server" TypeName="UserManager" DataObjectTypeName="User" SelectMethod="GetUsers" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchUserID"   Name="rStrUserID"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserName" Name="rStrUserName" Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"   Name="rStrStatus"   Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                      Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />

<%-- buttons --%>
<div class="buttons"> 
          <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnAddNewUser" runat="server" Text="Add New" OnClick="btnAddNewUser_Click" class="cssButton" />   
</div>
<br /><br />


  <%-- search --%>
  <asp:Panel ID="pnlSearch"  runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblUserID" runat="server" Text="User ID"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"></td>
        <td style="width:350px"></td>
        <td></td>
        <td></td>
        <td style="width:30px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td><asp:TextBox ID="txtSearchUserName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsUserListStatus" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchUser" runat="server" Text="Search"  OnClick="btnSearchUser_Click" class="cssButton" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
   <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="150"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br /> 
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpUser" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwUser" runat="server" 
                  DataSourceID="dtsUsers" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="User_ID" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID" DataNavigateUrlFormatString="~/UserEntry.aspx?id={0}" DataTextField="User_ID"     HeaderText="User ID"     ControlStyle-Width="200px"  SortExpression="User_ID"     HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID" DataNavigateUrlFormatString="~/UserEntry.aspx?id={0}" DataTextField="User_Name"   HeaderText="User Name ▲" ControlStyle-Width="400px" SortExpression="User_Name"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID" DataNavigateUrlFormatString="~/UserEntry.aspx?id={0}" DataTextField="Status_Desc" HeaderText="Status"      ControlStyle-Width="200px"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left"/>
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchUser" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpUser">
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