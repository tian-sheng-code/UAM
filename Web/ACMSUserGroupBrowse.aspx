<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ACMSUserGroupBrowse.aspx.vb" Inherits="ACMSUserGroupBrowse" ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">
 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtsUserGroups" runat="server" TypeName="ACMSManager" DataObjectTypeName="ACMS" SelectMethod="GetUserGroups" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"    Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserGroupID"       Name="rStrUserGroupID"       Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserGroupName"     Name="rStrUserGroupName"     Type="String" />
      <asp:Parameter                                      Name="rObjMessage"  Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:HiddenField ID="txtSourceTable" runat="server" />
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br>
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text"/><br><br>
    
  <%-- search --%>
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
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
        <td style="width:150px"><asp:Label ID="lblUserGroupID" runat="server" Text="User Group ID"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserGroupID" runat="server" class="cssTextBox" Width="300px" MaxLength="20" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblUserGroupName" runat="server" Text="User Group Name"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchUserGroupName" runat="server" class="cssTextBox" Width="300px" MaxLength="200" /></td>        
        <td></td>
        <td><asp:Button ID="btnSearchUserGroup" runat="server" Text="Search"  OnClick="btnSearchUserGroup_Click" class="cssButton" /></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
      
      </table>    
    </div>
  </asp:Panel>
  
  <br />

  <%-- buttons --%>
  <table  cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom"></td>
      <td style="text-align:right">
        <asp:Button ID="btnAddNewUserGroup" runat="server" Text="Add New" OnClick="btnAddNewUserGroup_Click" class="cssButton" />        
        </td>
        <td style="width:10px;"> &nbsp;</td>
        <td style="text-align:right">
        <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" class="cssButton" />        
      </td>
    </tr>
  </table>
     
  <%-- grid --%>
  <asp:UpdatePanel ID="udpUserGroup" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwUserGroup" runat="server" 
                  DataSourceID="dtsUserGroups" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="User_Group_ID" 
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
      <asp:TemplateField>
      <ItemTemplate>
           <asp:HyperLink ID="idCustomerPONo" Width ="300px" Target="_self" runat ="server" navigateurl='<%# String.Format("~/ACMSUserGroupEntry.aspx?id={0}&t={1}", Eval("User_Group_ID"), Eval("System_Code").ToString() ) %>' text='<%# Eval("User_Group_ID")%>'/> 
      </ItemTemplate>
      </asp:TemplateField>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_Group_ID,System_Code" DataNavigateUrlFormatString="~/ACMSUserGroupEntry.aspx?id={0}&t={1}" DataTextField="User_Group_Name"   HeaderText="User Group Name ▲" ControlStyle-Width="600px" SortExpression="User_Group_Name"   HeaderStyle-HorizontalAlign="Left"/>
        <asp:CheckBoxField  DataField="Deleted"     HeaderText="Deleted"      HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" ControlStyle-Width="50px" />
      </Columns>  
    </UserDefined:CustomGridview>
        
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchUserGroup" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpUserGroup">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>

