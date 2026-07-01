<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="UserSectionOwnerAudit.aspx.vb" Inherits="UserSectionOwnerAudit" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select user --%>
  <asp:ObjectDataSource ID="dtsUserSectionOwner" runat="server" DataObjectTypeName="User" TypeName="UserManager" SelectMethod="GetUserSectionOwnerCreationLastUpdated">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserID"    QueryStringField="uid"  Type="String" />
      <asp:QueryStringParameter Name="rStrSectionID" QueryStringField="mid"  Type="String" />
      <asp:Parameter            Name="rObjMessage"   Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:FormView ID="frmUserSectionOwner" runat="server" DataSourceID="dtsUserSectionOwner" DefaultMode="ReadOnly">
    
    <ItemTemplate>

      <asp:HiddenField ID="txtUserID"   runat="server" />
      <asp:HiddenField ID="txtSectionID" runat="server" />
      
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
        <td style="width:30px; vertical-align:middle"><asp:Label ID="lblLastUpdatedDate" runat="server" Text="Last Updated Date"/></td>
        <td>
          <asp:TextBox ID="txtLastUpdatedDate" runat="server" Text='<%# Bind("LastUpdated_Date") %>' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>      
      </tr>
      </table>      
          
      <div style="text-align:right;">
        <br>        
        <asp:Button ID="btnCloseUserSectionOwnerAudit" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseUserSectionOwnerAudit_Click" class="cssButton" />        
      </div>               
                  
    </ItemTemplate>

  </asp:FormView>

</asp:Content>
