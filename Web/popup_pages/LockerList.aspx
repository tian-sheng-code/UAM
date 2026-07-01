<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/PopupMasterPage.master" CodeBehind="LockerList.aspx.vb" Inherits="LockerList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsLockers" runat="server" TypeName="LockerManager" DataObjectTypeName="Locker" SelectMethod="GetLockerListByStatus" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:Parameter Name="rStrLockerCode" Type="String" DefaultValue="" />
      <asp:ControlParameter ControlID="txtFloor"     Name="rStrFloor"     Type="String" />
      <asp:ControlParameter ControlID="txtLocation" Name="rStrLocation" Type="String" />
      <asp:Parameter                                  Name="rStrStatus"    Type="String" DefaultValue="A"   />
      <asp:Parameter                                  Name="rObjMessage"    Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
    
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br/><br/>
    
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
        <td style="width:100px"><asp:Label ID="lblFloor" runat="server" Text="Floor"/></td>
        <td><asp:TextBox ID="txtFloor" runat="server" class="cssTextBox" Width="180px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td style="width:100px"><asp:Label ID="lblLocation" runat="server" Text="Location"/></td>
        <td><asp:TextBox ID="txtLocation" runat="server" class="cssTextBox" Width="180px" MaxLength="50" /></td>
        <td style="width:10px"></td>
        <td><asp:Button ID="btnSearchLocker" runat="server" Text="Search"  OnClick="btnSearchLocker_Click" class="cssButton" /></td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
      
  <br />
  <UserDefined:CustomGridview id="gvwLocker" runat="server" 
    DataSourceID="dtsLockers" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
    DataKeyNames="Locker_SysNo" 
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
      <asp:TemplateField ItemStyle-Width="300px" SortExpression ="Short_Name" >
        <ItemTemplate>
          <asp:Label ID="lblLockerCode" runat="server" Text='<%# Bind("Locker_Code") %>' Width ="100px"/>
          <asp:HiddenField runat="server" ID="txtLockerSysNo" Value='<%# Bind("Locker_SysNo") %>'/>            
        </ItemTemplate>
      </asp:TemplateField> 
     
      <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
          <%--<asp:Button ID="btnSelect" runat="server" Text="Select" CommandName ="Select"  class='<%# DataBinder.Eval(Container.DataItem,("CSS_Type")) %>' Enabled ='<%# Bind("Exist_Flag") %>' />--%>
            <asp:Button ID="btnSelect" runat="server" Text="Select" CommandName ="Select"  class="cssButton"  />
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
        <asp:Button ID="btnAddNewLocker" runat="server" Text="Insert All" OnClick="btnAddNewLocker_Click" class="cssButton" CausesValidation ="false"  />                
      </td>
      <td></td>
    </tr>
  </table>
  
  <UserDefined:CustomGridview id="gvwTemp" runat="server" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="False" 
    DataKeyNames="Locker_SysNo" 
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
      <asp:TemplateField ItemStyle-Width="300px" SortExpression ="Short_Name" >
        <ItemTemplate>
          <asp:Label ID="lblLockerCode" runat="server" Text='<%# Bind("Locker_Code") %>' Width ="100px"/>
          <asp:HiddenField runat="server" ID="txtLockerSysNo" Value='<%# Bind("Locker_SysNo") %>'/>            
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
