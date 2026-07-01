<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="HDPTechnicianRoleEntry.aspx.vb" Inherits="HDPTechnicianUserRoleEntry" ValidateRequest="false"  %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update usergroup --%>
  <asp:ObjectDataSource ID="dtsTechnicianRole" runat="server" DataObjectTypeName="HDP" TypeName="HDPManager"
       SelectMethod="GetTechnicianRole"
       InsertMethod="InsertTechnicianRole" 
       UpdateMethod="InsertTechnicianRole" 
       DeleteMethod="DeleteTechnicianRole">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"   QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"       QueryStringField="uid"  Type="String" />
      <asp:QueryStringParameter Name="rStrRoleID"       QueryStringField="gcd"  Type="String" />
       <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter            Name="rObjMessage"   Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterTechnicianRoles" runat="server" SelectMethod="GetTechnicianRoleList" TypeName="HDPManager">
    <SelectParameters>
          <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <UserDefined:CustomFormView ID="frmUserGroup" runat="server" DataSourceID="dtsTechnicianRole">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Bind("System_Code") %>' />  
      <asp:HiddenField ID="txtUserID"      runat="server" Value='<%# Bind("User_ID") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />
      
      <table>
      <tr>
        <td class="cssLabel" style="width:250px"><asp:label ID="lblRole" runat="server" Text="Role"/></td>
        <td>
          <asp:DropDownList ID="lstRole" runat="server" DataSourceID="dtsMasterTechnicianRoles" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Role_ID") %>' OnDataBound="lstRole_DataBound"/>
          <%-- UserGroup ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="lstRole" ErrorMessage="Please enter Role information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRole" runat="Server" TargetControlID="rfvRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                    
        </td>
      </tr>
      </table>      

      <div style="text-align:right;">
        <br>
        <asp:Button ID="btnSaveTechnicianRole"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewTechnicianRole" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseTechnicianRole"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseTechnicianRole_Click" />
      </div>
      
        <%-- Session Expiration: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExpirationInsert" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExpirationInsert" OnTick="tmrSessionExpirationInsert_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExpirationPopupInsert" runat="server"/>
          <asp:HiddenField runat="server" ID="txtStartSessionExpirationInsert" />
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Expiration: Timer End --%>        
                
        <%-- Session Extension: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExtensionInsert" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExtensionInsert" OnTick="tmrSessionExtensionInsert_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExtensionPopupInsert" runat="server"/>
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Extension: Timer End --%>        
    
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Bind("System_Code") %>' />
      <asp:HiddenField ID="txtUserID"      runat="server" Value='<%# Bind("User_ID") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtRoleID"   runat="server" Value='<%# Bind("Role_ID") %>'/>
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />

      <table>

        <tr>
          <td class="cssLabel" style="width:250px"><asp:label ID="lblRole" runat="server" Text="Role"/></td>
          <td>
            <asp:TextBox ID="txtRole" runat="server" Text='<%# Bind("Role_Name") %>' Width="300px" ReadOnly="true" class="cssTextBoxReadOnly" />
          </td>
        </tr>
            
       </table>
                
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUserGroup" runat="server">
        <ContentTemplate> 
        --%>
          
          <asp:Button ID="btnSaveTechnicianRole"     runat="server" Style="display: none" CommandName="Update" Text="Save"       class="cssButton"/>
          <asp:Button ID="btnSaveNewTechnicianRole"  runat="server" Style="display: none" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
          <asp:Button ID="btnDeleteTechnicianRole"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"/>      
          <asp:Button ID="btnAddNewTechnicianRole"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewTechnicianRole_Click" />
          <asp:Button ID="btnAuditTechnicianRole"    runat="server" Style="display: none"  Text="Audit"      class="cssButton"                        OnClick="btnAuditTechnicianRole_Click"/>
              
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteTechnicianRole" DisplayModalPopupID="mpeDeleteTechnicianRole"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteTechnicianRole"  runat="server" TargetControlID="btnDeleteTechnicianRole" PopupControlID="pnlDeleteTechnicianRole" OkControlID="btnDeleteTechnicianRoleOK" CancelControlID="btnDeleteTechnicianRoleCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteTechnicianRole" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteTechnicianRoleIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteTechnicianRoleTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteTechnicianRoleConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteTechnicianRoleOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteTechnicianRoleCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>                  
          <asp:Button ID="btnCloseTechnicianRole" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseTechnicianRole_Click" class="cssButton" />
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


