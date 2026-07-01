<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="EmployeeAudit.aspx.vb" Inherits="EmployeeAudit" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsEmployee" runat="server" DataObjectTypeName="Employee" TypeName="EmployeeManager" SelectMethod="GetEmployeeCreationLastUpdated">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:FormView ID="frmEmployee" runat="server" DataSourceID="dtsEmployee" DefaultMode="ReadOnly">
    
    <ItemTemplate>

      <asp:HiddenField ID="txtCode" runat="server" />
      
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>
      
      <table>
      <tr>
        <td class="cssLabel" style="vertical-align:middle"><asp:label ID="lblCreatedBy" runat="server" Text="Created By"/></td>
        <td>
          <asp:TextBox ID="txtCreatedBy"     runat="server" Text='<%# Bind("Created_By") %>'      Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
          <asp:TextBox ID="txtCreatedByName" runat="server" Text='<%# Bind("Created_By_Name") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td style="width:250px; vertical-align:middle"><asp:Label ID="lblCreationDate" runat="server" Text="Creation Date"/></td>
        <td>
          <asp:TextBox ID="txtCreationDate" runat="server" Text='<%# Bind("Creation_Date") %>' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>      
      </tr>
      <tr>
        <td class="cssLabel" style="vertical-align:middle"><asp:label ID="lblLastUpdatedBy" runat="server" Text="Last Updated By"/></td>
        <td>
          <asp:TextBox ID="txtLastUpdatedBy"     runat="server" Text='<%# Bind("LastUpdated_By") %>'      Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
          <asp:TextBox ID="txtLastUpdatedByName" runat="server" Text='<%# Bind("LastUpdated_By_Name") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel" style="vertical-align:middle"><asp:Label ID="lblLastUpdatedDate" runat="server" Text="Last Updated Date"/></td>
        <td>
          <asp:TextBox ID="txtLastUpdatedDate" runat="server" Text='<%# Bind("LastUpdated_Date") %>' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>      
      </tr>
      </table>      
          
      <div style="text-align:right;" >
        <br>        
        <asp:Button ID="btnCloseEmployeeAudit" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseEmployeeAudit_Click" class="cssButton" />        
      </div>               
                  
    </ItemTemplate>

  </asp:FormView>

</asp:Content>

