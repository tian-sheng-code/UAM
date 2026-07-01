<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="StandardUserListBrowse.ascx.vb" Inherits="StandardUserListBrowse" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsUserBrowse" runat="server" TypeName="StandardUserManager" DataObjectTypeName="User" SelectMethod="GetUsersByUserGroup" SortParameterName="rStrSort">
  <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    <asp:ControlParameter Name="rStrUserGroupID"  ControlID="txtUserGroupID" DefaultValue="____________________" /> 
    <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
  </SelectParameters>
</asp:ObjectDataSource>

<br />

<br>

<%-- buttons --%>
<table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
<tr style="height:30px">
  <td style="width:100%; vertical-align:bottom">
    <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
  </td>
  <td style="width:100px; text-align:center">      
  </td>
</tr>
</table>
      
<asp:HiddenField runat="server" ID="txtUserGroupID" />
     
<%-- grid --%>
<asp:UpdatePanel ID="udpUserBrowse" runat="server">
<ContentTemplate> 
      
  <UserDefined:CustomGridview id="gvwUserBrowse" runat="server" 
                DataSourceID="dtsUserBrowse"
                ShowHeaderWhenEmpty = "true" 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="True" 
                PageSize="10"
                DataKeyNames="User_ID" 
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
            <asp:HyperLinkField Target="_self" DataTextField="User_ID"    HeaderText="User ID"          ControlStyle-Width="200px" SortExpression="User_ID" HeaderStyle-HorizontalAlign="Left"/>               
            <asp:HyperLinkField Target="_self" DataTextField="User_Name" HeaderText="User Name ▲" ControlStyle-Width="550px" SortExpression="User_Name" HeaderStyle-HorizontalAlign="Left"/>
    </Columns>  
  </UserDefined:CustomGridview>
        
</ContentTemplate>
</asp:UpdatePanel>              
