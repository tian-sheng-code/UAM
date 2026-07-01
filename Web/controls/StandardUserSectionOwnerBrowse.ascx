<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="StandardUserSectionOwnerBrowse.ascx.vb" Inherits="StandardUserSectionOwnerBrowse" %>

<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsUserSectionOwnerBrowse" runat="server" TypeName="StandardUserManager" DataObjectTypeName="StandardUser" SelectMethod="GetUserSectionOwners" SortParameterName="rStrSort">
  <SelectParameters>
    <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    <asp:ControlParameter Name="rStrUserID"  ControlID="txtUserID" DefaultValue="____________________" /> 
    <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
    <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
  </SelectParameters>
</asp:ObjectDataSource>

<%--<br />

<br />--%>

<%-- buttons --%>
<table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
<tr style="height:30px">
  <td style="width:100%; vertical-align:bottom">
    <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle" style="display:none"/>
    <asp:Label ID="lblUserSectionOwnerValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" style="display:none"/>
  </td>
  <td style="text-align:right">
    <asp:Button ID="btnAddNewUserSectionOwner" runat="server" Text="Add New" OnClick="btnAddNewUserSectionOwner_Click" class="cssButtonDisabled" Enabled="false" style="display:none" />        
  </td>
  <td style="width:100px; text-align:center">      
  </td>
</tr>
</table>
      
<asp:HiddenField runat="server" ID="txtUserID" />
     
<%-- grid --%>
<asp:UpdatePanel ID="udpUserSectionOwnerBrowse" runat="server">
<ContentTemplate> 
      
  <UserDefined:CustomGridview id="gvwUserSectionOwnerBrowse" runat="server" 
                DataSourceID="dtsUserSectionOwnerBrowse" 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="True" 
                PageSize="10"
                DataKeyNames="Section_ID" 
                AllowSorting="true"
                EmptyDataText="There is no record found"                                           
                AutoGenerateColumns="false"                                                                                 
                CssClass="table table-bordered table-condensed table-hover" 
                HeaderStyle-CssClass="cssGridViewHeader" 
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                 Style="display:none"  >            
    <Columns>
      <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Section_ID, System_Code, Source_Table_Type" DataNavigateUrlFormatString="~/StandardUserSectionOwnerEntry.aspx?uid={0}&mid={1}&t={2}&sourceTable={3}" DataTextField="Section_ID"   HeaderText="Section ID"            ControlStyle-Width="330px" SortExpression="Section_ID"   HeaderStyle-HorizontalAlign="Left"/>               
      <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Section_ID, System_Code, Source_Table_Type" DataNavigateUrlFormatString="~/StandardUserSectionOwnerEntry.aspx?uid={0}&mid={1}&t={2}&sourceTable={3}" DataTextField="Section_Desc" HeaderText="Section Description ▲" ControlStyle-Width="800px" SortExpression="Section_Desc" HeaderStyle-HorizontalAlign="Left"/>
    </Columns>  
  </UserDefined:CustomGridview>
        
</ContentTemplate>
</asp:UpdatePanel>              

<%-- animation 
<ajaxToolkit:UpdatePanelAnimationExtender runat="server" TargetControlID="udpSecurityUserSectionOwner">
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
