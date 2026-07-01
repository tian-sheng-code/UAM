<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="SystemDeactivateEntry.aspx.vb" Inherits="SystemDeactivateEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsData" runat="server" DataObjectTypeName="SystemDeactivate" TypeName="SystemDeactivateManager"
       SelectMethod="GetSystemDeactivate"
       InsertMethod="InsertUpdateSystemDeactivate" 
       UpdateMethod="InsertUpdateSystemDeactivate" 
       DeleteMethod="DeleteSystemDeactivate">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 

  

  <UserDefined:CustomFormView ID="frmData" runat="server" DataSourceID="dtsData">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
         <%-- buttons --%>
     <div class="buttons">
    
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
      <asp:Button ID="btnSave"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnClose"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
     </div>      
         
         <br /><br />

      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblSystemCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtSystemCode" runat="server" Text='<%# Bind("System_Code")%>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemDescription" runat="server" Text="System Description"/></td>
        <td>
          <asp:TextBox ID="txtSystemDescription" runat="server" Text='<%# Bind("System_Description")%>' Width="450px" MaxLength="80" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvSystemDescription" runat="server" ControlToValidate="txtSystemDescription" ErrorMessage="Please enter System Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDescription" runat="Server" TargetControlID="rfvSystemDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnServerName" runat="server" Text="Server Name"/></td>
        <td>
          <asp:TextBox ID="txtConnServerName" runat="server" Text='<%# Bind("Conn_ServerName")%>' Width="450px" MaxLength="80" class="cssTextBox" />
        </td>
      </tr>      
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnDatabaseName" runat="server" Text="Database Name"/></td>
        <td>
          <asp:TextBox ID="txtConnDatabaseName" runat="server" Text='<%# Bind("Conn_DatabaseName")%>' Width="450px" MaxLength="80" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnUserID" runat="server" Text="User ID"/></td>
        <td>
          <asp:TextBox ID="txtConnUserID" runat="server" Text='<%# Bind("Conn_UserID")%>' Width="300px" MaxLength="30" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnPassword" runat="server" Text="Password"/></td>
        <td>
          <asp:TextBox ID="txtConnPassword" runat="server" Text='<%# Bind("Conn_Password")%>' Width="300px" MaxLength="30" class="cssTextBox" TextMode="Password" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemTemplate" runat="server" Text="System Template"/></td>
        <td>
          <asp:TextBox ID="txtSystemTemplate" runat="server" Text='<%# Bind("System_Template")%>' Width="200px" MaxLength="20" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblRemark" runat="server" Text="Remark"/></td>
        <td>
          <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark")%>' Width="450px" Height="100px" MaxLength="4000" class="cssTextBox" TextMode="MultiLine" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      </table>      

      
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       <%-- buttons --%>
     <div class="buttons">
   
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnLockMode"  runat="server"                      Text="Edit Mode"      class="cssButtonMid"     CommandArgument="View"    OnClick="btnLockMode_Click"/>
        <asp:Button ID="btnSave"      runat="server" CommandName="Update" Text="Save"           class="cssButton"/>
        <asp:Button ID="btnSaveNew"   runat="server" CommandName="Update" Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew"/>
        <asp:Button ID="btnDelete"    runat="server" CommandName="Delete" Text="Delete"         class="cssButton"/>      
        <asp:Button ID="btnAddNew"    runat="server"                      Text="Add New"        class="cssButton"                               OnClick="btnAddNew_Click" />
        <asp:Button ID="btnAudit"     runat="server"                      Text="Audit"          class="cssButton"                               OnClick="btnAudit_Click" Style="display: none"/>
        <asp:Button ID="btnPrint"     runat="server" Style="display: none" Text="Print"          class="cssButton"                               OnClick="btnPrint_Click"/>
        <asp:Button ID="btnClose"     runat="server" CommandName="Cancel" Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnClose_Click"  />
      </div>      
        
         <br /><br />
          
      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblSystemCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtSystemCode" runat="server" Text='<%# Bind("System_Code")%>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemDescription" runat="server" Text="System Description"/></td>
        <td>
          <asp:TextBox ID="txtSystemDescription" runat="server" Text='<%# Bind("System_Description")%>' Width="450px" MaxLength="80" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvSystemDescription" runat="server" ControlToValidate="txtSystemDescription" ErrorMessage="Please enter System Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSystemDescription" runat="Server" TargetControlID="rfvSystemDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnServerName" runat="server" Text="Server Name"/></td>
        <td>
          <asp:TextBox ID="txtConnServerName" runat="server" Text='<%# Bind("Conn_ServerName")%>' Width="450px" MaxLength="80" class="cssTextBox" />
        </td>
      </tr>      
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnDatabaseName" runat="server" Text="Database Name"/></td>
        <td>
          <asp:TextBox ID="txtConnDatabaseName" runat="server" Text='<%# Bind("Conn_DatabaseName")%>' Width="450px" MaxLength="80" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnUserID" runat="server" Text="User ID"/></td>
        <td>
          <asp:TextBox ID="txtConnUserID" runat="server" Text='<%# Bind("Conn_UserID")%>' Width="300px" MaxLength="30" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblConnPassword" runat="server" Text="Password"/></td>
        <td>
          <asp:TextBox ID="txtConnPassword" runat="server" Text='<%# Bind("Conn_Password")%>' Width="300px" MaxLength="30" class="cssTextBox" TextMode="Password" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemTemplate" runat="server" Text="System Template"/></td>
        <td>
          <asp:TextBox ID="txtSystemTemplate" runat="server" Text='<%# Bind("System_Template")%>' Width="200px" MaxLength="20" class="cssTextBox" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblRemark" runat="server" Text="Remark"/></td>
        <td>
          <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark")%>' Width="450px" Height="100px" MaxLength="4000" class="cssTextBox" TextMode="MultiLine" />          
        </td>
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      </table>      
        
         
                        
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>
       
          <!-- Delete user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>              
          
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
