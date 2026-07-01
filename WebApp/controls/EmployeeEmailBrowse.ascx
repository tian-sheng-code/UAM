<%@ Control Language="VB" AutoEventWireup="false" CodeFile="EmployeeEmailBrowse.ascx.vb" Inherits="EmployeeEmailBrowse" %>
<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsEmployeeEmailBrowse" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployeeEmails" SortParameterName="rStrSort">
  <SelectParameters>
    <asp:ControlParameter Name="rStrEmployeeID"  ControlID="txtEmployeeID" DefaultValue="____________________" /> 
    <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
  </SelectParameters>
</asp:ObjectDataSource>


      
<asp:HiddenField runat="server" ID="txtEmployeeID" />
     
<%-- grid --%>
<asp:UpdatePanel ID="udpEmployeeEmailBrowse" runat="server">
<ContentTemplate> 
      
  <table>
    <tr>
      <td valign="top">
        <asp:label ID="lblEmail" runat="server" Text="Email" Width="150px"/>
      </td>
      <td>
     <%-- DataSourceID="dtsEmployeeEmailBrowse" --%>
        <UserDefined:CustomGridview id="gvwEmployeeEmailBrowse" runat="server" 
                  
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Email" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" Width="450px">            
        <Columns>
         <asp:TemplateField HeaderText="Primary" SortExpression="" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center">
           
          <ItemTemplate >
              <asp:HiddenField    ID="lblPrimary"     runat="server"  Value= '<%# Eval("Primary") %>'    />
              <asp:CheckBox ID="chkPrimary" runat="server"  Enabled='<%# Lock_Mode%>' OnCheckedChanged="_Changed" AutoPostBack="true"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Email" SortExpression="" ItemStyle-Width ="300px"> 
          <ItemTemplate >  
               <asp:TextBox ID="txtEmail"     runat="server"  Text='<%# Bind("Email") %>'  Width="300px" class="cssTextBoxMandatory" MaxLength ="50"  OnTextChanged="_Changed"   AutoPostBack="true"  />
              <%-- Conn Database Validation --%>
              <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter email" Display="None"  Enabled = "false" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail2" runat="Server" TargetControlID="revEmail" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"> 
          <ItemTemplate >
              <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" Visible='<%# Lock_Mode%>' />
          </ItemTemplate>
        </asp:TemplateField> 
 
        </Columns>  
        
      </UserDefined:CustomGridview> <%-- 
      <asp:Panel ID="pnlAddNewEmail" runat="server" Visible = "false"  >
        <table>
          <tr>
            <td style="width: 83px">
            <asp:label ID="Label1" runat="server" Text="Email" />
              
            </td>
            <td style="width: 303px">
              <asp:TextBox ID="txtEmailNew"         runat="server"  Text='<%# Bind("Email") %>'          Width="300px" class="cssTextBoxMandatory" MaxLength ="80" />
           
              
              <asp:CustomValidator ID="cvEmailNewDuplicate" runat="server" ControlToValidate="txtEmailNew" ErrorMessage="Duplicate Email Address" Display="None" OnServerValidate="cvEmailNewDuplicate_OnServerValidate" ValidationGroup="AddNew"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmailNewDuplicate" runat="Server" TargetControlID="cvEmailNewDuplicate" />

            </td>
            <td>
              <asp:ImageButton ID="btnAddNew" runat="server"    ImageUrl="~/images/gridview/add.png" OnClick="btnAddEmail_Click" ValidationGroup="AddNew"  />
              </td>
              <td>
              <asp:ImageButton ID="btnCancel" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancelEmail_Click" CausesValidation="false" />
            </td>
          </tr>
        </table>
      </asp:Panel> --%>
      </td>
      <td valign="top">
      <asp:Button ID="btnAddNewEmail" runat="server" Text="Add New" OnClick="btnAddNewEmail_Click" class="cssButton" Visible="false" CausesValidation="false" />        
      </td>
    </tr>
  </table>
  
        
</ContentTemplate>
</asp:UpdatePanel>              
