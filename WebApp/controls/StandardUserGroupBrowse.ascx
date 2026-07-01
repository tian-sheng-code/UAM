<%@ Control Language="VB" AutoEventWireup="false" CodeFile="StandardUserGroupBrowse.ascx.vb" Inherits="StandardUserGroupBrowse" %>


<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsUserGroupBrowse" runat="server" TypeName="StandardUserManager" DataObjectTypeName="StandardUser" SelectMethod="GetUserGroups" SortParameterName="rStrSort">
  <SelectParameters>
    <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    <asp:ControlParameter Name="rStrUserID"  ControlID="txtUserID" DefaultValue="____________________" /> 
    <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
    <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
  </SelectParameters>
</asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterUserGroups" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
          <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERUSERGROUP" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>


<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpUserGroupBrowse" runat="server">
<ContentTemplate> 
        <table>
    <tr>
      <td valign="top" Width="200px">
        <asp:label ID="lblUserRole" runat="server" Text="User Role" />
        
      </td>
      <td>
  <UserDefined:CustomGridview id="gvwUserGroupBrowse" runat="server" 
                 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="True" 
                PageSize="10"
                DataKeyNames="Group_Code" 
                AllowSorting="true"
                EmptyDataText="There is no record found"                                           
                AutoGenerateColumns="false"                                                                                 
                CssClass="cssGridView" 
                HeaderStyle-CssClass="cssGridViewHeader" 
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                Width="400px">            
    <Columns>

       <asp:TemplateField HeaderText="Code" SortExpression="Group_Code" ItemStyle-Width ="100px" Visible="false" >
              <ItemTemplate >
                <asp:Label ID="lblUserGroupCode" runat="server" Text='<%# Bind("Group_Code")%>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Description" SortExpression="Group_Desc" ItemStyle-Width ="300px">
              <ItemTemplate >
                <asp:Label  ID="lblUserGroupDesc" runat="server" Text='<%# Bind("Group_Desc")%>' />
                <asp:DropDownList ID="lstUserGroup" runat="server" DataSourceID="dtsMasterUserGroups" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstUserGroup_DataBound"   OnSelectedIndexChanged="lstUserGroup_SelectedIndexChanged" AutoPostBack ="true"  />
                <asp:RequiredFieldValidator ID="rfvUserGroup" runat="server" ControlToValidate="lstUserGroup" ErrorMessage="Please select User Group" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
 
            </ItemTemplate>
            
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDeleteUserGroup" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteUserGroup_Click" CausesValidation="false" />
              </ItemTemplate>
            </asp:TemplateField> 
    </Columns>  
  </UserDefined:CustomGridview>
         </td>
      <td valign="top">
        <asp:Button ID="btnAddNewUserGroup" runat="server" Text="Add New" OnClick="btnAddNewUserGroup_Click" class="cssButton" Visible="false" CausesValidation="False" />        
         <asp:Label ID="lblUserGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
      </td>
    </tr>
  </table>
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