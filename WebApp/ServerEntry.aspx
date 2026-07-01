<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ServerEntry.aspx.vb" Inherits="SystemEntryScreen" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx"          TagName="ShowPopup"         TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/SystemDeptBrowse.ascx"   TagName="SystemDeptBrowse"  TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update System --%>
  <asp:ObjectDataSource ID="dtsSystem" runat="server" DataObjectTypeName="SystemAccess" TypeName="SystemAccessManager"
       SelectMethod="GetServer"
       UpdateMethod="UpdateServer">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  <UserDefined:CustomFormView ID="frmSystem" runat="server" DataSourceID="dtsSystem">

    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
    <div class ="buttons">
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnLockModeSystem" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeSystem_Click" CausesValidation="false"/>
        <asp:Button ID="btnSaveSystem"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
        <asp:Button ID="btnSaveNewSystem"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" style="display:none"/>
        <asp:Button ID="btnDeleteSystem"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton" style="display:none"/>      
        <asp:Button ID="btnAddNewSystem"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewSystem_Click" style="display:none"/>
        <asp:Button ID="btnAuditSystem"    runat="server"                      Text="Audit"      class="cssButton" OnClick="btnAuditSystem_Click" style="display:none"/>
        <asp:Button ID="btnPrintSystem" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintSystem_Click" class="cssButton"/>
        <asp:Button ID="btnCloseSystem" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseSystem_Click" class="cssButton" />
    </div>          
        
        <br><br>

      <table>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemCode" runat="server" Text="System Code"/></td>
        <td><asp:TextBox ID="txtSystemCode" runat="server" Text='<%# Bind("System_Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
     
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemName" runat="server" Text="System Name"/></td>
        <td>
          <asp:TextBox ID="txtSystemName" runat="server" Text='<%# Bind("System_Description") %>' Width="450px" MaxLength="12" ReadOnly="true" class="cssTextBoxReadOnly" />
          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemDescription" runat="server" Text="System Description"/></td>
        <td>
          <asp:TextBox ID="txtSystemDescription" runat="server" Text='<%# Bind("System_CompanyName") %>' Width="450px" MaxLength="80" ReadOnly="true" class="cssTextBoxReadOnly" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystemOwner" runat="server" Text="System Owner" /></td>
        <td>
          <asp:TextBox ID="txtSystemOwner" runat="server" Text='<%# Bind("System_Owner") %>' Width="450px" MaxLength="100" class="cssTextBox" />
        </td>
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblTemplateURL" runat="server" Text="Template URL" /></td>
        <td>
          <asp:TextBox ID="txtTemplateURL" runat="server" Text='<%# Bind("Template_URL") %>' Width="450px" MaxLength="255" class="cssTextBox" />
        </td>
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblMultipleRole" runat="server" Text="Multiple Role" /></td>
        <td> 
            <asp:DropDownList ID="lstMultipleRole" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" SelectedValue='<%# Bind("MultipleRole")%>'/>
        </td>
      </tr>              
      </table>   
      
      <UserDefined:SystemDeptBrowse        id="ctrSystemDeptBrowse"        runat="server"/>  
     
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpSystem" runat="server">
        <ContentTemplate> 
        --%>
          
          
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteSystem" DisplayModalPopupID="mpeDeleteSystem"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteSystem"  runat="server" TargetControlID="btnDeleteSystem" PopupControlID="pnlDeleteSystem" OkControlID="btnDeleteSystemOK" CancelControlID="btnDeleteSystemCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteSystem" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteSystemIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteSystemTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteSystemConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteSystemOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteSystemCancel" runat="server" Text="Cancel" class="cssButton" />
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

