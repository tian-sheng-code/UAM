<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="TelephoneNumberAudit.aspx.vb" Inherits="TelephoneNumberAudit" ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select master --%>
  
      <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="TelephoneNumber" TypeName="TelephoneNumberManager"
       SelectMethod="GetTelephoneNumber" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:FormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" DefaultMode="ReadOnly">
    
    <ItemTemplate>

      <asp:HiddenField ID="txtExtNo" runat="server" />
        <%-- buttons --%>
     <div class="buttons">
     
      <asp:Label ID="lblPageTitle" runat="server" Text="Telephone Number Information Audit Screen" CssClass="cssScreenTitle"/> 
      <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click" class="cssButton" />      
   
           </div>
         <br /><br />

      <table>
      <tr>
        <td class="cssLabel" style="vertical-align:middle"><asp:label ID="lblCreatedBy" runat="server" Text="Created By"/></td>
        <td>
          <asp:TextBox ID="txtCreatedBy"     runat="server" Text='<%# Bind("Created_By") %>'      Width="130px" class="cssTextBoxReadOnly" ReadOnly="true" />
          <asp:TextBox ID="txtCreatedByName" runat="server" Text='<%# Bind("Created_By_Name") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td style="width:30px; vertical-align:middle"><asp:Label ID="lblCreationDate" runat="server" Text="Creation Date"/></td>
        <td>
          <asp:TextBox ID="txtCreationDate" runat="server" Text='<%# CDate(Eval("Creation_Date")).ToString(GeneralManager.GetDateTimeReadOnlyFormatConfig()) %>' Width="130px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>      
      </tr>
      <tr>
        <td class="cssLabel" style="vertical-align:middle"><asp:label ID="lblLastUpdatedBy" runat="server" Text="Last Updated By"/></td>
        <td>
          <asp:TextBox ID="txtLastUpdatedBy"     runat="server" Text='<%# Bind("LastUpdated_By") %>'      Width="130px" class="cssTextBoxReadOnly" ReadOnly="true" />
          <asp:TextBox ID="txtLastUpdatedByName" runat="server" Text='<%# Bind("LastUpdated_By_Name") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td style="width:30px; vertical-align:middle"><asp:Label ID="lblLastUpdatedDate" runat="server" Text="Last Updated Date"/></td>
        <td>
          <asp:TextBox ID="txtLastUpdatedDate" runat="server" Text='<%# CDate(Eval("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeReadOnlyFormatConfig())  %>' Width="130px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>      
      </tr>
      </table>      
          
            
                  
    </ItemTemplate>

  </asp:FormView>

</asp:Content>
 
