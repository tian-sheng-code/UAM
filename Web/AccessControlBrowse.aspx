<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="AccessControlBrowse.aspx.vb" Inherits="AccessControlBrowse" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsAccessControl" runat="server"  TypeName="AccessControlObjectManager" DataObjectTypeName="User" SelectMethod="GetUserAccessList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="lstSearchType"         Name="rStrUserGroupType" Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtSearchUserGroupName"  Name="rStrUserGroupName"   Type="String" />
      <asp:Parameter                                          Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- Datasource: Type --%>
  <asp:ObjectDataSource ID="dtsAccessControlUserGroupTypeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSACCESSCONTROLUSERGROUPTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>


  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br><br>
  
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
        <td style="width:150px"><asp:Label ID="lblType" runat="server" Text="Type"/></td>
        <td style="width:350px">
          <asp:DropDownList ID="lstSearchType" runat="server" DataSourceID="dtsAccessControlUserGroupTypeList" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lstSearchType_DataBound" />
        </td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblUserGroupName" runat="server" Text="User / Group Name"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserGroupName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td style="width:10px"></td>
        <td><asp:Button ID="btnSearchAccessControl" runat="server" Text="Search"  class="cssButton" OnClick="btnSearchAccessControl_Click" /></td>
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
      <asp:Button ID="btnAddNewAccessControl" runat="server" Text="Add New" OnClick="btnAddNewAccessControl_Click" class="cssButton" />        
    </td>
    <td style="width:100px; text-align:center">      
    </td>
  </tr>
  </table>
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpAccessControl" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwAccessControl" runat="server" 
                  DataSourceID="dtsAccessControl" 
                  ShowHeaderWhenEmpty = "true"
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="UserGroup_ID" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="UserGroup_ID, UserGroup_Type" DataNavigateUrlFormatString="~/AccessControlEntry.aspx?id={0}&t={1}" DataTextField="UserGroup_Type_Desc"  HeaderText="Type"                 ItemStyle-Width="250px" SortExpression="UserGroup_Type_Desc"  HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="UserGroup_ID, UserGroup_Type" DataNavigateUrlFormatString="~/AccessControlEntry.aspx?id={0}&t={1}" DataTextField="UserGroup_ID"         HeaderText="User / Group ID"      ItemStyle-Width="550px" SortExpression="UserGroup_ID"    HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="UserGroup_ID, UserGroup_Type" DataNavigateUrlFormatString="~/AccessControlEntry.aspx?id={0}&t={1}" DataTextField="UserGroup_Name"       HeaderText="User / Group Name ▲"  ItemStyle-Width="150px" SortExpression="UserGroup_Name"  HeaderStyle-HorizontalAlign="Left"/>
        
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchAccessControl" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpAccessControl">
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

