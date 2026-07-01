<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeFile="MasterItemBrowse.aspx.vb" Inherits="MasterItemBrowse" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select master Item --%>
  <asp:ObjectDataSource ID="dtsMasterItem" runat="server" TypeName="ItemManager" SelectMethod="GetItems" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchCode"            Name="rStrCode"            Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription"     Name="rStrDescription"     Type="String" />
      
      <asp:ControlParameter ControlID="lstSearchItemCategory"    Name="rStrItemCategory"    Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"          Name="rStrStatus"          Type="String" />      
      
      <asp:Parameter                                             Name="rObjMessage"         Type="Object"     Direction="ReturnValue" />
      
    
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- select Status  --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Category --%>
  <asp:ObjectDataSource ID="dtsItemCategory" runat="server" SelectMethod="GetItemCategoriesForDropdown" TypeName="ItemManager">
  </asp:ObjectDataSource>

 <%-- buttons --%>
     <div class="buttons">
  
          <asp:Label ID="lblPageTitle" runat="server" Text="Item Browse" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnAddNewMasterItem" runat="server" Text="Add New" OnClick="btnAddNewMasterItem_Click" class="cssButton" />        
     </div>      
         
         <br /><br />

  <%-- search --%>
  <asp:Panel  ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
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
        <td style="width:350px"><asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="300px" MaxLength="0" /></td>          
        
        <td style="width:30px"></td>
        <td style="width:150px">
        <td style="width:350px"></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>
      
      <tr>
        <td><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="0" /></td>
        
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>      
      
      <tr> 
      
        <td><asp:Label ID="lblItemCategory" runat="server" Text="Item Category"/></td>
        <td><asp:DropDownList ID="lstSearchItemCategory" runat="server" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchMasterItem" runat="server" Text="Search"  OnClick="btnSearchMasterItem_Click" class="cssButton" /></td>
      
      </tr>
      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="155"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
  
 
      
 
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMasterItem" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwMasterItem" runat="server" 
                  DataSourceID="dtsMasterItem" 
                  ShowHeaderWhenEmpty = "true"
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Code" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Code"                 HeaderText="Code ▲"           ControlStyle-Width="90px"  SortExpression="Code"             HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Desc"                 HeaderText="Description"      ControlStyle-Width="180px" SortExpression="Description"      HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Remark_External"      HeaderText="Remark External"  ControlStyle-Width="150px" SortExpression="Remark_External"  HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Remark_Internal"      HeaderText="Remark Internal"  ControlStyle-Width="75px"  SortExpression="Remark_Internal"  HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Category_Desc"        HeaderText="Category Desc"    ControlStyle-Width="75px"  SortExpression="Category_Desc"    HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="ItemApprovalMgt_Desc" HeaderText="Approval Manager" ControlStyle-Width="75px"  SortExpression="Approval_Manager" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Total_Quantity"       HeaderText="Total Quantity"   ControlStyle-Width="65px"  SortExpression="Total_Quantity"   HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Sequence"             HeaderText="Sequence"         ControlStyle-Width="40px"  SortExpression="Sequence"         HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Status_Desc"          HeaderText="Status"           ControlStyle-Width="50px"  SortExpression="Status"           HeaderStyle-HorizontalAlign="Left"/>        
        
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchMasterItem" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMasterItem">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.001"><FadeOut MinimumOpacity=".7" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.001"><FadeIn MinimumOpacity=".7" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>