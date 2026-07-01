 
<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterUserItemProviderEntry.aspx.vb" Inherits="MasterUserItemProviderEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %> 
<%@ Register Src="~/controls/UserItemProvider.ascx"       TagName="UserItemProvider"       TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="User" TypeName="UserManager"
       SelectMethod="GetUser">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" style="width:100%;">

    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>

      <table>
      <tr>
        <td class="cssLabel" style="width:200px"><asp:label ID="lblUserID" runat="server" Text="User ID"/></td>
        <td><asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="450px" MaxLength="100"   ReadOnly="true" class="cssTextBoxReadOnly"   />
       </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12"    ReadOnly="true" class="cssTextBoxReadOnly"  />          
        </td>
      </tr>
      </table>
                  
      <UserDefined:UserItemProvider       id="ctrUserItemProvider"       runat="server"     Visible ="true" /> 
        
         
                        
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>
          <asp:Button ID="btnLockModeUser"  runat="server"                          Text="Edit Mode"      class="cssButton"     CommandArgument="View"      OnClick="btnLockModeUser_Click"/>
          <asp:Button ID="btnAccessRight"   runat="server"  Style="display: none"   Text="Access Rights"  class="cssButtonMid"                              OnClick="btnAccessRights_Click"/>
          <asp:Button ID="btnSaveUser"      runat="server"                          Text="Save"           class="cssButton"                                 OnClick="btnLockModeUser_Click"/>
          <asp:Button ID="btnSaveNewUser"   runat="server"                          Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew"                                       Visible ="false" />
          <asp:Button ID="btnAuditUser"     runat="server"                          Text="Audit"          class="cssButton"                                 OnClick="btnAuditUser_Click"        Visible ="false" />
          <asp:Button ID="btnCloseUser"     runat="server"  CommandName="Cancel"    Text="Close"          class="cssButton"     CausesValidation="False"    OnClick="btnCloseUser_Click"/>
    
        <%--
        </ContentTemplate>
        </asp:UpdatePanel>
        --%>
        
        
        <%-- Session Expiration: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
          <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Expiration: Timer End --%>        
                
        <%-- Session Extension: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Extension: Timer End --%>        

      </div>
            
    </EditItemTemplate>

  </UserDefined:CustomFormView>

</asp:Content>