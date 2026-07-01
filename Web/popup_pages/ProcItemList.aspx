<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="ProcItemList.aspx.vb" Inherits="ProcItemList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsItemList" runat="server" TypeName="PRManager" DataObjectTypeName="ProcurementItem" SelectMethod="GetItems" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchItemCode"    Name="rStrItemCode"        Type="String"  />
      <asp:ControlParameter ControlID="txtSearchItemName"    Name="rStrItemName"        Type="String"  />
      <asp:ControlParameter ControlID="lstSearchGroupName"   Name="rStrGroupName"       Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstSearchCategory"    Name="rStrCategoryID"      Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                         Name="rObjMessage"         Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsGroupList" runat="server" SelectMethod="GetGroupList" TypeName="PRManager">
    <SelectParameters>
      <asp:Parameter  Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsCategory" runat="server" SelectMethod="GetCategoryList" TypeName="PRManager">
    <SelectParameters>
      <asp:Parameter  Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>    
  </asp:ObjectDataSource>  
      
  <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "Item Selection Browse" /><br /><br />
    
  <asp:HiddenField ID="txtUserID" runat="server" />
    
  <%-- search --%>
  
  <div style="text-align:left">
  
  <asp:Panel ID="pnlSearchItem" runat="server" CssClass="cssSearchPanelNoWidth" BorderWidth="1">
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
        <td class="cssLabel"><asp:Label ID="lblSearchItemCode" runat="server" Text="Item Code"/></td>
        <td><asp:TextBox ID="txtSearchItemCode" runat="server" class="cssTextBox" Width="200px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td class="cssLabel"><asp:Label ID="lblSearchItemName" runat="server" Text="Item Name"/></td>
        <td><asp:TextBox ID="txtSearchItemName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
      </tr>      
      <tr>
        <td><asp:Label ID="lblSearchGroupName" runat="server" Text="Group Name"/></td>
        <td><asp:DropDownList ID="lstSearchGroupName" runat="server" datasourceid="dtsgrouplist" DataTextField="Description" DataValueField="ID" Width="200px" class="cssDropdown" OnDataBound="lst_DataBound"/></td>
        <td  style="width:30px"></td>
      </tr> 
      <tr>
        <td><asp:Label ID="lblSearchCategory" runat="server" Text="Category"/></td>
        <td><asp:DropDownList ID="lstSearchCategory" runat="server" DataSourceID="dtsCategory" DataTextField="Description" DataValueField="ID" Width="200px" class="cssDropdown" AutoPostBack="true" OnDataBound="lst_DataBound"/></td>
        <td  style="width:30px"></td>
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
      </tr>          
      </table>    
    </div>
  </asp:Panel>
  <asp:HiddenField ID="hdnUAMItemCode" runat="server" Value="" />
  <asp:HiddenField ID="hdnUAMSeq" runat="server" Value="" />    
  <br />
  <UserDefined:CustomGridview id="gvwItems" runat="server" 
    DataSourceID="dtsItemList" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
    DataKeyNames="Item_Code" 
    AllowSorting="true"
    EmptyDataText="There is no record found"                                           
    AutoGenerateColumns="false"                                                                                 
    CssClass="table table-bordered table-condensed table-hover" 
    HeaderStyle-CssClass="cssGridViewHeader" 
    RowStyle-CssClass="cssGridViewRow"
    PagerStyle-CssClass="cssGridPager"
    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
    <Columns>
     <asp:BoundField DataField="Item_Code" SortExpression="Item_Code" HeaderText="Item Code"  HeaderStyle-Width ="100px"/>  
     <asp:BoundField DataField="Item_Name" SortExpression="Item_Name" HeaderText="Item Name"  HeaderStyle-Width ="300px"/>  
     <asp:BoundField DataField="UOM_Code"  SortExpression="UOM" HeaderText="UOM"  HeaderStyle-Width ="100px"/>  
     <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
          <asp:Button ID="btnSelect" runat="server" Text="Select" class="cssButton" />
        </ItemTemplate>
      </asp:TemplateField>      
    </Columns>  
  </UserDefined:CustomGridview>  
  </div>    
</asp:Content>


