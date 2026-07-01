<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="ApprovalHistoryList.aspx.vb" Inherits="popup_pages_ApprovalHistoryList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsApprovalRequest" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetRequestActions" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrRequestID"  QueryStringField="id"   Type="String" />
      <asp:Parameter                                     Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>


  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br/><br/>
    
  
 
  <%-- grid --%>

     
    <UserDefined:CustomGridview id="gvwApprovalRequest" runat="server" 
                  DataSourceID="dtsApprovalRequest" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Action_Date" 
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
                  <asp:BoundField DataField="Action_Date" HeaderText="Date" ItemStyle-Width="120px"  SortExpression="action_date"      /> 
                  <asp:BoundField DataField="Action_ByName" HeaderText="Action By" ItemStyle-Width="130px"  SortExpression="action_by_name"      /> 
                  <asp:BoundField DataField="Action_Description" HeaderText="Description" ItemStyle-Width="200px"  SortExpression="action_description"      /> 
                  <asp:BoundField DataField="Action_Remarks" HeaderText="Remarks"   SortExpression=""       /> 
         
                </Columns>  
              </UserDefined:CustomGridview>
 
           


  
</asp:Content>
