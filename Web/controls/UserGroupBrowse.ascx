<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="UserGroupBrowse.ascx.vb" Inherits="UserGroupBrowse" %>

<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsUserGroupBrowse" runat="server" TypeName="UserManager" DataObjectTypeName="User" SelectMethod="GetUserGroups" SortParameterName="rStrSort">
  <SelectParameters>
    <asp:ControlParameter Name="rStrUserID"  ControlID="txtUserID" DefaultValue="____________________" /> 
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
  <td style="text-align:right">
    <asp:Button ID="btnAddNewUserGroup" runat="server" Text="Add New" OnClick="btnAddNewUserGroup_Click" class="cssButtonLongDisabled" Visible="false" />        
  </td>
  <td style="width:100px; text-align:center">      
  </td>
</tr>
</table>
      
<asp:HiddenField runat="server" ID="txtUserID" />
     
<%-- grid --%>
<asp:UpdatePanel ID="udpUserGroupBrowse" runat="server">
<ContentTemplate> 
      
  <UserDefined:CustomGridview id="gvwUserGroupBrowse" runat="server" 
                DataSourceID="dtsUserGroupBrowse" 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="True" 
                PageSize="10"
                DataKeyNames="Group_Code" 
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
      <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Group_Code" DataNavigateUrlFormatString="~/UserGroupEntry.aspx?uid={0}&gcd={1}" DataTextField="Group_Code" HeaderText="Group Code" ControlStyle-Width="200px" SortExpression="Group_Code" HeaderStyle-HorizontalAlign="Left"/>               
      <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Group_Code" DataNavigateUrlFormatString="~/UserGroupEntry.aspx?uid={0}&gcd={1}" DataTextField="Group_Desc" HeaderText="Group Description ▲" SortExpression="Group_Desc" HeaderStyle-HorizontalAlign="Left"/>
    </Columns>  
  </UserDefined:CustomGridview>
        
</ContentTemplate>
</asp:UpdatePanel>              

<%-- animation 
<ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpSecurityUserGroup">
<Animations>
  <OnUpdating>
    <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
  </OnUpdating>
  <OnUpdated>
    <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
  </OnUpdated>
</Animations>          
</ajaxToolkit:UpdatePanelAnimationExtender>
--%>      