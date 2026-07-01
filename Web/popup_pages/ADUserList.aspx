<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="ADUserList.aspx.vb" Inherits="popup_pages_ADUserList"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsADUser" runat="server" TypeName="UserManager" DataObjectTypeName="User" SelectMethod="GetActiveDirectoryUsers" SortParameterName="rStrSort">
   <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchEmployeeID"     Name="rStrEmployeeID"     Type="String"  />
      <asp:ControlParameter ControlID="txtSearchUserName"     Name="rStrUserName"     Type="String"  />
      <asp:ControlParameter ControlID="txtSearchUserAccount"     Name="rStrUserAccount"     Type="String"  />
      <asp:ControlParameter ControlID="txtSearchEmail"     Name="rStrEmail"     Type="String"  />
      <asp:Parameter                                          Name="rObjMessage"      Type="Object" Direction="ReturnValue" />
 </SelectParameters>
  </asp:ObjectDataSource>
      
  <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "User Selection Browse" /><br /><br />
    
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
        <td style="width:180px"><asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID"/></td>
        <td><asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox" Width="180px" MaxLength="10" /></td>
        <td style="width:30px"></td>
        <td style="width:100px"><asp:Label ID="lblSearchUserName" runat="server" Text="Employee Name"/></td>
        <td><asp:TextBox ID="txtSearchUserName" runat="server" class="cssTextBox" Width="180px" MaxLength="100" /></td>
        <td style="width:10px"></td>
        <td></td>
      </tr>      
      <tr>
        <td style="width:180px"><asp:Label ID="lblSearchUserAccount" runat="server" Text="User Account"/></td>
        <td><asp:TextBox ID="txtSearchUserAccount" runat="server" class="cssTextBox" Width="180px" MaxLength="100" /></td>
        <td style="width:30px"></td>
        <td style="width:100px"><asp:Label ID="lblSearchEmail" runat="server" Text="Email"/></td>
        <td><asp:TextBox ID="txtSearchEmail" runat="server" class="cssTextBox" Width="180px" MaxLength="100" /></td>
        <td style="width:10px"></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
      
  <br />
  <UserDefined:CustomGridview id="gvwUsers" runat="server" 
    DataSourceID="dtsADUser" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
    DataKeyNames="User_ID" 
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
      <asp:HyperLinkField Target="_self"  DataTextField="User_ID"     HeaderText="Employee ID"      ControlStyle-Width="150px"  SortExpression="User_ID"    HeaderStyle-HorizontalAlign="Left"/>               
      <asp:HyperLinkField Target="_self" DataTextField="User_Name"    HeaderText="Employee Name ▲"  ControlStyle-Width="180px"  SortExpression="User_Name"  HeaderStyle-HorizontalAlign="Left"/>
      <asp:HyperLinkField Target="_self" DataTextField="Status_Desc"  HeaderText="AD Account"   ControlStyle-Width="150px"  SortExpression="Account"    HeaderStyle-HorizontalAlign="Left"/>
      <asp:HyperLinkField Target="_self" DataTextField="Email"        HeaderText="Email"        ControlStyle-Width="180px"  SortExpression="Email"      HeaderStyle-HorizontalAlign="Left"/>

     <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
          <asp:Button ID="btnSelect" runat="server" Text="Select" class="cssButton" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>  
  </UserDefined:CustomGridview>
  
  </div>
    
</asp:Content>

