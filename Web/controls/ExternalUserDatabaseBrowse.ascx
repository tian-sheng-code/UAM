<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="ExternalUserDatabaseBrowse.ascx.vb" Inherits="ExternalUserDatabaseBrowse" %>

<%-- select Master UserDatabase --%>
<asp:ObjectDataSource ID="dtsUserDatabaseList" runat="server" SelectMethod="GetMasterUserDatabaseList" TypeName="ExternalManager">
  <SelectParameters>
    <asp:ControlParameter     Name="rStrSystemCode"     DefaultValue="*"                      ControlID="txtSystemCode" /> 
  </SelectParameters>    
</asp:ObjectDataSource>

<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpUserDatabaseBrowse" runat="server">
<ContentTemplate> 
  <table>
    <tr>
      <td valign="top" Width="180px">
        <asp:label ID="lblUserDatabase" runat="server" Text="User Database" />
        
      </td>
      <td>
        <UserDefined:CustomGridview id="gvwUserDatabaseBrowse" runat="server" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="UserDatabase_Code" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  Width="400px">            
          <Columns>
            <asp:TemplateField HeaderText="Code" SortExpression="UserDatabase_Code" ItemStyle-Width ="100px">
              <ItemTemplate >
                <asp:Label ID="lblUserDatabaseCode" runat="server" Text='<%# Bind("UserDatabase_Code") %>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Description" SortExpression="UserDatabase_Desc" ItemStyle-Width ="300px">
              <ItemTemplate >
                <asp:Label  ID="lblUserDatabaseDesc" runat="server" Text='<%# Bind("UserDatabase_Desc") %>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDeleteUserDatabase" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteUserDatabase_Click" />
              </ItemTemplate>
            </asp:TemplateField> 
          </Columns>  
        </UserDefined:CustomGridview>
      
        <asp:Panel ID="pnlAddNewUserDatabase" runat="server" Visible="False"  >
          <table>
            <tr>
              <td>
                <asp:DropDownList ID="lstUserDatabase" runat="server" DataSourceID="dtsUserDatabaseList" DataTextField="Description" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstUserDatabase_DataBound"/>
                <asp:RequiredFieldValidator ID="rfvUserDatabase" runat="server" ControlToValidate="lstUserDatabase" ErrorMessage="Please select User Database" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserDatabase" runat="Server" TargetControlID="rfvUserDatabase" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                <asp:CustomValidator ID="cvUserDatabaseNewDuplicate" runat="server" ControlToValidate="lstUserDatabase" ErrorMessage="Duplicate User Database" Display="None" OnServerValidate="cvUserDatabaseNewDuplicate_OnServerValidate"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceUserDatabaseNewDuplicate" runat="Server" TargetControlID="cvUserDatabaseNewDuplicate" />
              </td>
              <td>
                <asp:ImageButton ID="btnAddUserDatabase" runat="server"    ImageUrl="~/images/gridview/add.png"    OnClick="btnAddUserDatabase_Click" />
                <asp:ImageButton ID="btnCancelUserDatabase" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick="btnCancelUserDatabase_Click"  CausesValidation="False" />
              </td>
            </tr>
          </table>
        </asp:Panel>
      </td>
      <td valign="top">
        <asp:Button ID="btnAddNewUserDatabase" runat="server" Text="Add New" OnClick="btnAddNewUserDatabase_Click" class="cssButtonDisabled" Enabled="false" CausesValidation="False" />        
         <asp:Label ID="lblUserDatabaseValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
      </td>
    </tr>
  </table>
</ContentTemplate>
</asp:UpdatePanel>              
