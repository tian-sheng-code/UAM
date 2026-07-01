<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="OrgStructDeptMultipleEntry.aspx.vb" Inherits="popup_pages_OrgStructDeptMultipleEntry"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsDepartments" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructDepts" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrOrgStructCode"                 Type="String" />
      <asp:QueryStringParameter Name="rStrSystemCode"                 Type="String" QueryStringField="t" />
      <asp:ControlParameter     ControlID="txtSearchOrgStructName"   Name="rStrOrgStructName"     Type="String"  />
      <asp:ControlParameter     ControlID="txtSearchDepartmentName"   Name="rStrDepartmentName"     Type="String"  />
      <asp:QueryStringParameter Name="rStrStatus"               Type="String" DefaultValue="A"  />
      <asp:Parameter                                            Name="rObjMessage"      Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
      
  <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "Department Selection Browse" /><br><br>
    
  <%-- search --%>
  
  <div style="text-align:left">
  
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanelNoWidth" BorderWidth="1">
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
        <td style="width:100px"><asp:Label ID="lblOrgStructName" runat="server" Text="Company"/></td>
        <td><asp:TextBox ID="txtSearchOrgStructName" runat="server" class="cssTextBox" Width="180px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td style="width:100px"><asp:Label ID="lblDepartmentName" runat="server" Text="Department"/></td>
        <td><asp:TextBox ID="txtSearchDepartmentName" runat="server" class="cssTextBox" Width="180px" MaxLength="50" /></td>
        <td style="width:10px"></td>
        <td><asp:Button ID="btnSearchDepartment" runat="server" Text="Search"  OnClick="btnSearchDepartment_Click" class="cssButton" /></td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
      
  <br />
  <UserDefined:CustomGridview id="gvwDepartments" runat="server" 
    DataSourceID="dtsDepartments" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
    DataKeyNames="OrgStruct_Code, Department_Code" 
    AllowSorting="true"
    EmptyDataText="There is no record found"                                           
    AutoGenerateColumns="false"                                                                                 
    CssClass="cssGridView" 
    HeaderStyle-CssClass="cssGridViewHeader" 
    RowStyle-CssClass="cssGridViewRow"
    PagerStyle-CssClass="cssGridPager"
    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
    <Columns>
      <asp:TemplateField ItemStyle-Width="100px" SortExpression ="Short_Name" >
        <ItemTemplate>
          <asp:Label ID="lblOrgStructNameGrid" runat="server" Text='<%# Bind("Short_Name") %>' Width ="100px"/>
          <asp:HiddenField runat="server" ID="lblOrgStructCodeGrid" Value='<%# Bind("OrgStruct_Code") %>'/>            
        </ItemTemplate>
      </asp:TemplateField> 
      <asp:TemplateField ItemStyle-Width="450px" SortExpression ="Department_Desc" >
        <ItemTemplate>
           <asp:Label ID="lblDepartmentNameGrid" runat="server" Text='<%# Bind("Department_Desc") %>' Width ="450px"/>
          <asp:HiddenField runat="server" ID="lblDepartmentCodeGrid" Value='<%# Bind("Department_Code") %>'/>            
        </ItemTemplate>
      </asp:TemplateField> 
      <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
          <asp:Button ID="btnSelect" runat="server" Text="Select" CommandName ="Select"  class='<%# DataBinder.Eval(Container.DataItem,("CSS_Type")) %>' Enabled ='<%# Bind("Exist_Flag") %>' />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>  
  </UserDefined:CustomGridview>
  
  <br />
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom">
        <asp:Label ID="lblSelectedItem" runat="server"  CssClass="cssScreenTitle" Text = "Selected Item" />      
      </td>
      <td>
        <asp:Button ID="btnAddNewDepartment" runat="server" Text="Insert All" OnClick="btnAddNewDepartment_Click" class="cssButton" CausesValidation ="false"  />                
      </td>
      <td></td>
    </tr>
  </table>
  
  <UserDefined:CustomGridview id="gvwTemp" runat="server" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="False" 
    DataKeyNames="OrgStruct_Code, Department_Code" 
    AllowSorting="true"
    EmptyDataText="There is no record found"                                           
    AutoGenerateColumns="false"                                                                                 
    CssClass="cssGridView" 
    HeaderStyle-CssClass="cssGridViewHeader" 
    RowStyle-CssClass="cssGridViewRow"
    PagerStyle-CssClass="cssGridPager"
    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
    <Columns>
      <asp:TemplateField>
        <ItemTemplate>
          <asp:Label ID="lblOrgStructNameGrid" runat="server" Text='<%# Bind("Short_Name") %>' Width ="100px"/>
          <asp:HiddenField runat="server" ID="lblOrgStructCodeGrid" Value='<%# Bind("OrgStruct_Code") %>'/>            
        </ItemTemplate>
      </asp:TemplateField> 
     <asp:TemplateField>
        <ItemTemplate>
          <asp:Label ID="lblDepartmentNameGrid" runat="server" Text='<%# Bind("Department_Desc") %>' Width ="450px"/>
          <asp:HiddenField runat="server" ID="lblDepartmentCodeGrid" Value='<%# Bind("Department_Code") %>'/>            
        </ItemTemplate>
      </asp:TemplateField> 
       <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
          <asp:Button ID="btnRemove" runat="server" Text="Remove" CommandName ="Delete"  class="cssButton" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>  
  </UserDefined:CustomGridview>
  
  </div>
    
</asp:Content>
