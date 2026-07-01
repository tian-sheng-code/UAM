<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="OrgStructBrowse.aspx.vb" Inherits="OrgStructBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select OrgStruct --%>
  <asp:ObjectDataSource ID="dtsOrgStructs" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructs" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchCode"        Name="rStrCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrStatus"      Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsOrgStructListStatus" runat="server" SelectMethod="GetSYS_OrgStructHeadStatusList" TypeName="OrgStructManager">
 
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />

<%-- buttons --%>
<div class="buttons">  
    <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
   <asp:Button ID="btnAddNewOrgStruct" runat="server" Text="Add New" OnClick="btnAddNewOrgStruct_Click" class="cssButton" />  
    
</div>
<br /><br />
  
  <%-- search --%>
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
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
        <td style="width:150px"><asp:Label ID="lblCode" runat="server" Text="Code"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="300px" MaxLength="6" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"></td>
        <td style="width:350px"></td>
        <td style="width:10px">&nbsp;</td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      <tr>
        <td style="width:100px"><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td style="width:30px"></td>
        <td style="width:100px"><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" /></td>
        <td style="width:10px"></td>
        <td><asp:Button ID="btnSearchOrgStruct" runat="server" Text="Search"  OnClick="btnSearchOrgStruct_Click" class="cssButton" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
  
  <br />
 
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpOrgStruct" runat="server" >
  <ContentTemplate> 
     
    <UserDefined:CustomGridview id="gvwOrgStruct" runat="server" 
                  DataSourceID="dtsOrgStructs" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="OrgStruct_Code" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="OrgStruct_Code"         HeaderText="Code"         ControlStyle-Width="100px"  SortExpression="OrgStruct_Code"         HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="Short_Name"             HeaderText="Short Name ▲" ControlStyle-Width="200px"  SortExpression="Short_Name"             HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="OrgStruct_Desc"         HeaderText="Description"  ControlStyle-Width="400px"  SortExpression="OrgStruct_Description"  HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="Status_Desc"            HeaderText="Status"       ControlStyle-Width="100px"  SortExpression="Status_Desc"            HeaderStyle-HorizontalAlign="Left"/>
        
      </Columns>  
    </UserDefined:CustomGridview>
 
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchOrgStruct" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpOrgStruct">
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

