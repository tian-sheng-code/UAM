<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="SharePointMasterAccessRightEntry.aspx.vb" Inherits="SharePointMasterAccessRightEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, update, delete master --%>
  <asp:ObjectDataSource ID="dtsMasterAccessRight" runat="server" DataObjectTypeName="SharePoint" TypeName="SharePointManager"
       SelectMethod="GetMasterAccessRight"
       InsertMethod="InsertUpdateMasterAccessRight" 
       UpdateMethod="InsertUpdateMasterAccessRight"
       DeleteMethod="DeleteMasterAccessRight">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"                   Type="String" />
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"                  Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue"                Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsMasterGroupList" runat="server" SelectMethod="GetMasterGroupList" TypeName="SharePointManager">
    <SelectParameters>
        <asp:QueryStringParameter  Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
  <%-- master status --%>
  <asp:ObjectDataSource ID="dtsMasterStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    
  <asp:ObjectDataSource ID="dtsMasterSystemGroup" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERSYSTEMGROUP" Type="String" />
      <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMasterAccessRight">
  
    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>
      
      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblCode" runat="server" Text="Code" Visible="false"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("AccessRight_ID") %>' Width="100px" MaxLength="50" class="cssTextBoxMandatory" Visible="false"  />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"  Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator ID="revCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter the following valid range of characters: a to z, A to Z, 0 to 9, -, _" Display="None"  Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
        </td>
      </tr>
      <tr>
        <td class="cssLabel"   style="width:200px"><asp:label ID="lblGroup" runat="server" Text="Group"/></td>
        <td>
          <asp:DropDownList ID="lstGroup" runat="server" DataSourceID="dtsMasterGroupList" DataTextField="Description" DataValueField="Code" Width="450px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Group_ID")%>'/>
                      <%-- Group Validation --%>
          <asp:RequiredFieldValidator ID="rfvGroup" runat="server" ControlToValidate="lstGroup" ErrorMessage="Please select Group information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceGroup" runat="Server" TargetControlID="rfvGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

        </td>            
      </tr>
     
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("AccessRight_Desc")%>' Width="450px" MaxLength="200" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
                              <tr>
        <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks" /></td>
        <td>
          <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("AccessRight_Remarks")%>' Width="450px" MaxLength="255" class="cssTextBox" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status")%>'/>
        </td>            
      </tr>
      </table>      
     
      <div style="text-align:right;" >
        <table width="100%">
          <tr></tr>
          <tr>
            <td>
              <asp:Button ID="btnSaveMaster"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
              <asp:Button ID="btnSaveNewMaster" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnCloseMaster"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseMaster_Click" />
            </td>
          </tr>
          <tr></tr>
        </table>
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtSaveNew"      runat="server" />
      <asp:HiddenField ID="txtSystemCode"   runat="server" Value='<%# Bind("System_Code") %>'/>
      <asp:HiddenField ID="txtSectionID"    runat="server" Value='<%# Bind("Section_ID") %>'/>
      
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>

      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td><asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("AccessRight_ID") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr>
        <td class="cssLabel"   style="width:200px"><asp:label ID="lblGroup" runat="server" Text="Group"/></td>
        <td>
             <asp:HiddenField ID="txtGroup" runat="server"  Value='<%# Bind("Group_ID") %>' />
          <asp:DropDownList ID="lstGroup" runat="server" DataSourceID="dtsMasterGroupList" DataTextField="Description" DataValueField="Code" Width="450px" class="cssDropdownMandatory" Enabled="false" AutoPostBack="true" OnDataBound="lstGroup_DataBound" OnSelectedIndexChanged="lstGroup_SelectedIndexChanged"/>
                      <%-- Group Validation --%>
          <asp:RequiredFieldValidator ID="rfvGroup" runat="server" ControlToValidate="lstGroup" ErrorMessage="Please select Group information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceGroup" runat="Server" TargetControlID="rfvGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

        </td>            
      </tr>
       <tr>
        <td class="cssLabel"   style="width:200px"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("AccessRight_Desc") %>' Width="450px" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />            
        </td>
      </tr>

      <tr>
        <td class="cssLabel"   style="width:200px"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status")%>'/>
        </td>            
      </tr>


      </table>
        
      <br />
      <br />
 
      <div style="text-align:right;" >
        <table width="100%">
          <tr></tr>
          <tr>
            <td>
              <asp:Button ID="btnLockModeMaster" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeMaster_Click"/>
              <asp:Button ID="btnSaveMaster"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
              <asp:Button ID="btnSaveNewMaster"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnDeleteMaster"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton" style="display:none" />      
              <asp:Button ID="btnAddNewMaster"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMaster_Click" />
              <asp:Button ID="btnCloseMaster"    runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMaster_Click" class="cssButton" />
            </td>
          </tr>
        </table>
              
        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMaster" DisplayModalPopupID="mpeDeleteMaster"/>                   
        <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteMaster"  runat="server" TargetControlID="btnDeleteMaster" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />

        <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup" Style="display: none">
          <table style="width:100%; text-align:left">
          <tr>
            <td style="width:50px"><asp:Image runat="server" ID="imgDeleteMasterIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
            <td><asp:Label runat="server" ID="lblDeleteMasterTitle" Text="Confirmation"/></td>
          </tr>
          </table>
          .............................................................................................................................
          <br /><br />
          <center><asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?"/></center>
          <div style="text-align: center;">
            <br><br>
            <asp:Button ID="btnDeleteMasterOK"     runat="server" Text="Delete" class="cssButton" />
            <asp:Button ID="btnDeleteMasterCancel" runat="server" Text="Cancel" class="cssButton" />
          </div>
        </asp:Panel>                  
                 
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


