<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeFile="MasterItemCategoryBrowse.aspx.vb" Inherits="MasterItemCategoryBrowse" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select master Item Category --%>
  <asp:ObjectDataSource ID="dtsMasterItemCategory" runat="server" TypeName="ItemManager" SelectMethod="GetItemCategorys" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchCode"        Name="rStrCode"        Type="String" />
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      
      <asp:ControlParameter ControlID="lstSearchProvider"    Name="rStrProvider"    Type="String" />
      <asp:ControlParameter ControlID="lstSearchForm"        Name="rStrForm"        Type="String"  />
      <asp:ControlParameter ControlID="lstSearchColumn"      Name="rStrColumn"      Type="String"  />
      <asp:ControlParameter ControlID="lstSearchControlType" Name="rStrControlType" Type="String"  />
      <asp:ControlParameter ControlID="lstSearchStatus"      Name="rStrStatus"      Type="String"  />      
      
      <asp:Parameter                                         Name="rObjMessage"     Type="Object" Direction="ReturnValue" />
      
    
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- select Status --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Provider --%>
  <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Form --%>
  <asp:ObjectDataSource ID="dtsMasterItemForm" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMFORM" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Column --%>
  <asp:ObjectDataSource ID="dtsMasterItemColumn" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMCOLUMN" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Control Type --%>
  <asp:ObjectDataSource ID="dtsControlType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSCONTROLTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <%-- buttons --%>
     <div class="buttons">

     <asp:Label ID="lblPageTitle" runat="server" Text="Item Category Browse" CssClass="cssScreenTitle"/>
     <asp:Button ID="btnAddNewMasterItemCategory" runat="server" Text="Add New Item Category" OnClick="btnAddNewMasterItemCategory_Click" class="cssButton" /> 
     </div>      
        
         <br /><br />

  <asp:HiddenField ID="txtUserID" runat="server" />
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
        <td style="width:350px"><asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="350px" MaxLength="0" /></td>          
        <td style="width:30px"></td>
        
        <td style="width:150px"></td>
        
        <td style="width:350px"></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>
      
      <tr>
        <td><asp:Label ID="lblDescription" runat="server" Text="Description"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="350px" MaxLength="0" /></td>
        <td></td>
        
        <td><asp:Label ID="lblProvider" runat="server" Text="Item Provider"/></td>
        <td><asp:DropDownList ID="lstSearchProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" Width="350px" class="cssDropdown" /></td>
        
        <td></td>
        <td></td>
        <td></td>
      </tr>      
      
      <tr> 
        <td><asp:Label ID="lblForm" runat="server" Text="Item Form"/></td>
        <td><asp:DropDownList ID="lstSearchForm" runat="server" DataSourceID="dtsMasterItemForm" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblColumn" runat="server" Text="Item Column"/></td>
        <td><asp:DropDownList ID="lstSearchColumn" runat="server" DataSourceID="dtsMasterItemColumn" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdown" /></td>
        
        <td></td>
        <td></td>
        <td></td>
      </tr>
      
      <tr> 
      
        <td><asp:Label ID="lblControlType" runat="server" Text="Control Type"/></td>
        <td><asp:DropDownList ID="lstSearchControlType" runat="server" DataSourceID="dtsControlType" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdown" /></td>
        <td></td>
        <td><asp:Button ID="btnSearchMasterItemCategory" runat="server" Text="Search"  OnClick="btnSearchMasterItemCategory_Click" class="cssButton" /></td>
      
      </tr>
      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="220"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
  
 
            
    
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpMasterItemCategory" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwMasterItemCategory" runat="server" 
                  DataSourceID="dtsMasterItemCategory" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Code"     HeaderText="Code ▲"          ControlStyle-Width="90px"  SortExpression="Code"            HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Desc"     HeaderText="Description"     ControlStyle-Width="200px" SortExpression="Description"     HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Remark_External"   HeaderText="Remark External" ControlStyle-Width="65px"  SortExpression="Remark_External" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Remark_Internal"   HeaderText="Remark Internal" ControlStyle-Width="65px"  SortExpression="Remark_Internal" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ItemProvider_Desc" HeaderText="Provider"        ControlStyle-Width="80px"  SortExpression="Provider"        HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ItemForm_Desc"     HeaderText="Form"            ControlStyle-Width="80px"  SortExpression="Form"            HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ItemColumn_Desc"   HeaderText="Column"          ControlStyle-Width="65px"  SortExpression="Column"          HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ControlType_Desc"  HeaderText="Control Type"    ControlStyle-Width="65px"  SortExpression="ControlType"     HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Sequence"       HeaderText="Sequence"          ControlStyle-Width="50px"  SortExpression="Sequence"          HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Status_Desc"       HeaderText="Status"          ControlStyle-Width="65px"  SortExpression="Status"          HeaderStyle-HorizontalAlign="Left"/>
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchMasterItemCategory" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMasterItemCategory">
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