<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="ProcStatusTrackList.aspx.vb" Inherits="ProcStatusTrackList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsStatusTrackList" runat="server" TypeName="PRManager" SelectMethod="GetStatusTrackList">
    <SelectParameters>
      <asp:QueryStringParameter  Name="rStrPRNo"    Type="String" QueryStringField="prno" />
      <asp:Parameter             Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>  
      
  <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "Item Selection Browse" /><br /><br />
    
  <asp:HiddenField ID="txtUserID" runat="server" />
    
  <%-- search --%>
  
  <div style="text-align:left">  
  
  <br />
  <UserDefined:CustomGridview id="gvwStatusTrack" runat="server" 
    DataSourceID="dtsStatusTrackList" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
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
     <asp:BoundField DataField="Title" SortExpression="Title" HeaderText="Module"  HeaderStyle-Width ="150px"/>  
     <asp:BoundField DataField="Ref_Own_No" SortExpression="Ref_Own_No" HeaderText="Reference No"  HeaderStyle-Width ="150px"/>  
     <asp:BoundField DataField="Created_By"  SortExpression="Created_By" HeaderText="Created By"  HeaderStyle-Width ="150px"/>  
     <asp:BoundField DataField="Creation_Date"  SortExpression="Creation_Date" HeaderText="Creation Date"  HeaderStyle-Width ="150px"/>  
    </Columns>  
  </UserDefined:CustomGridview>  
  </div>    
</asp:Content>


