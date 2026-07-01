<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="ExternalUserRoleBrowse.ascx.vb" Inherits="ExternalUserRoleBrowse" %>

<%-- select Master UserRole --%>
<asp:ObjectDataSource ID="dtsUserRoleList" runat="server" SelectMethod="GetMasterUserRoleList" TypeName="ExternalManager">
    <SelectParameters>
        <asp:ControlParameter Name="rStrSystemCode" DefaultValue="*" ControlID="txtSystemCode" />
    </SelectParameters>
</asp:ObjectDataSource>

<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpUserRoleBrowse" runat="server">
    <contenttemplate> 
  <table style="width:100%;">
    <tr class="row trRow">
      <td class="cssLabel col-12 col-sm-6 inlineLabel">
        <asp:label ID="lblUserRole" runat="server" Text="User Role" />
        
      </td>
      <td class="col-12 col-md-6">
        <UserDefined:CustomGridview id="gvwUserRoleBrowse" runat="server" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="UserRole_Code" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
          <Columns>
            <asp:TemplateField HeaderText="Code" SortExpression="UserRole_Code" ItemStyle-Width ="100px" Visible="false" >
              <ItemTemplate >
                <asp:Label ID="lblUserRoleCode" runat="server" Text='<%# Bind("UserRole_Code") %>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Description" SortExpression="UserRole_Desc" >
              <ItemTemplate >
                <asp:Label  ID="lblUserRoleDesc" runat="server" Text='<%# Bind("UserRole_Desc") %>' />
                <asp:DropDownList ID="lstUserRole" runat="server" DataSourceID="dtsUserRoleList" DataTextField="Description" DataValueField="Code" style="width:100%;"  class="cssDropdownMandatory" OnDataBound="lstUserRole_DataBound"   OnSelectedIndexChanged="lstUserRole_SelectedIndexChanged" AutoPostBack ="true"  />
                <asp:RequiredFieldValidator ID="rfvUserRole" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Please select User Role" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRole" runat="Server" TargetControlID="rfvUserRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
               <%--   <asp:CustomValidator ID="cvUserRoleNewDuplicate" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Duplicate User Role" Display="None" OnServerValidate="cvUserRoleNewDuplicate_OnServerValidate"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRoleNewDuplicate" runat="Server" TargetControlID="cvUserRoleNewDuplicate" />
              --%>
            </ItemTemplate>
            
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDeleteUserRole" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteUserRole_Click" CausesValidation="false"  />
              </ItemTemplate>
            </asp:TemplateField> 
          </Columns>  
        </UserDefined:CustomGridview>
      <%--
        <asp:Panel ID="pnlAddNewUserRole" runat="server" Visible="False"  >
          <table>
            <tr>
              <td>
                <asp:DropDownList ID="lstUserRole" runat="server" DataSourceID="dtsUserRoleList" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstUserRole_DataBound"/>
                <asp:RequiredFieldValidator ID="rfvUserRole" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Please select User Role" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRole" runat="Server" TargetControlID="rfvUserRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                <asp:CustomValidator ID="cvUserRoleNewDuplicate" runat="server" ControlToValidate="lstUserRole" ErrorMessage="Duplicate User Role" Display="None" OnServerValidate="cvUserRoleNewDuplicate_OnServerValidate"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRoleNewDuplicate" runat="Server" TargetControlID="cvUserRoleNewDuplicate" />
              </td>
              <td>
                <asp:ImageButton ID="btnAddUserRole" runat="server"    ImageUrl="~/images/gridview/add.png"    OnClick="btnAddUserRole_Click" />
                <asp:ImageButton ID="btnCancelUserRole" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick="btnCancelUserRole_Click"  CausesValidation="False" />
              </td>
            </tr>
          </table>
        </asp:Panel> --%>
      </td>
    
    </tr>
      <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel">
   
        
      </td>
               <td class="col-12 col-md-6">
                           <asp:Button ID="btnAddNewUserRole" runat="server" Text="Add New" OnClick="btnAddNewUserRole_Click" class="cssButton" Visible="false" CausesValidation="False" />        
        
               </td>

      </tr>
            <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel">
   
        
      </td>
               <td class="col-12 col-md-6">
         <asp:Label ID="lblUserRoleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
               </td>

      </tr>
  </table>
</contenttemplate>
</asp:UpdatePanel>
