<%@ Control Language="VB" AutoEventWireup="false" CodeFile="IfundCompanyBrowse.ascx.vb" Inherits="IfundCompanyBrowse" %>

 
<%-- select Master UserRole --%>
<asp:ObjectDataSource ID="dtsCompanyGroupList" runat="server" SelectMethod="GetGroupNameList" TypeName="IfundManager">
  <SelectParameters>
    <asp:ControlParameter     Name="rStrSystemCode"     DefaultValue="*"                        ControlID="txtSystemCode" /> 
  </SelectParameters>    
</asp:ObjectDataSource>


<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpControl" runat="server">
<ContentTemplate> 
  <table>
    <tr>
      <td valign="top" Width="200px">
        <asp:label ID="lblTitle" runat="server" Text="Related Company Setting" />
        
      </td>
      <td>
        <UserDefined:CustomGridview id="gvwData" runat="server" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Group_ID" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  Width="500px">            
          <Columns> 
            <asp:TemplateField HeaderText="Group Name" SortExpression="Group_Name" ItemStyle-Width ="220px">
              <ItemTemplate >
                <asp:Label  ID="lblCompanyGroupName" runat="server" Text='<%# Bind("Group_Name")%>' />
                <asp:HiddenField  ID="txtCompanyGroupID" runat="server" Value='<%# Bind("Group_ID")%>' />
                <asp:DropDownList ID="lstCompanyGroup" runat="server" DataSourceID="dtsCompanyGroupList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory"   OnSelectedIndexChanged="lstCompanyGroup_SelectedIndexChanged" OnDataBound="lstCompanyGroup_DataBound"  AutoPostBack ="true"  />
                <asp:RequiredFieldValidator ID="rfvCompanyGroup" runat="server" ControlToValidate="lstCompanyGroup" ErrorMessage="Please select Company Group" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceCompanyGroup" runat="Server" TargetControlID="rfvCompanyGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Company Name" SortExpression="Company_Name" ItemStyle-Width ="350px"> 
             <ItemTemplate >
                <asp:Label  ID="lblCompanyName" runat="server" Text='<%# Bind("Company_Name")%>'  Width="350px" Height="80" Style="overflow-y:scroll"/> 
            </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" CausesValidation="false" />
              </ItemTemplate>
            </asp:TemplateField> 
          </Columns>  
        </UserDefined:CustomGridview>
 
      </td>
      <td valign="top">
        <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" Visible="false" CausesValidation="False" />        
         <asp:Label ID="lblUserValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
      </td>
    </tr>
  </table>
</ContentTemplate>
</asp:UpdatePanel>  