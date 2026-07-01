<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="UserGroupAccessControlEntry.aspx.vb" Inherits="UserGroupAccessControlEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/UserListBrowse.ascx"        TagName="UserListBrowse"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update master --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" DataObjectTypeName="Master" TypeName="MasterManager"
       SelectMethod="GetMaster"
       InsertMethod="InsertUpdateMaster" 
       UpdateMethod="InsertUpdateMaster" 
       DeleteMethod="DeleteMaster">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" QueryStringField="t"    Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- master status --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsUserBrowse" runat="server" TypeName="UserManager" DataObjectTypeName="User" SelectMethod="GetAllUsersByUserGroup" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserGroupID"  QueryStringField="id" Type="String" /> 
      <asp:QueryStringParameter Name="rStsStatus"  DefaultValue="A" Type="String" /> 
      <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- master common dropdown --%>
  <asp:Panel ID="pnlCommon_DropDownCodeDataSource" runat="server">
    <asp:ObjectDataSource ID="dtsMasterCommon_DropDownCodeList" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
      <SelectParameters>
        <asp:QueryStringParameter Name="rStrSourceTable" Type="String" />
        <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
      </SelectParameters>    
    </asp:ObjectDataSource>
  </asp:Panel>
  
  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtSourceTable" runat="server" Value='<%# Bind("Source_Table") %>' />  
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <%-- buttons --%>
     <div class="buttons">
    
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnSaveMaster"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewMaster" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseMaster"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseMaster_Click" />
     </div>      
  
         <br /><br />

      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Width="100px" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following valid range of characters: a to z, A to Z, 0 to 9, -, _" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description") %>' Width="450px" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td>
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Description_Local") %>' Width="450px" MaxLength="0" class="cssTextBox" />
        </td>
      </tr>
      <asp:Panel runat="server" ID="pnlCommon_DropDownCode" Visible="false">
        <tr>
          <td class="cssLabel"><asp:label ID="lblCommon_DropDownCode" runat="server" Text="Common DropDown Code"/></td>
          <td>
            <asp:HiddenField ID="txtCommon_DropDownCode" runat="server" Value='<%# Bind("Common1_DropDown_Code") %>' />
            <asp:DropDownList ID="lstCommon_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon_DropDownCodeList" DataTextField="Description" DataValueField="Code" Width="450px" class="cssDropdownMandatory" OnDataBound="lstCommon_DropDownCode_DataBound" OnPreRender="lblCommon_DropDownCode_PreRender" AppendDataBoundItems="true"></asp:DropDownList> 
            <%--<asp:DropDownList ID="lstCommon_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon_DropDownCodeList" DataTextField="Description" DataValueField="Code" Width="450px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Common1_DropDown_Code") %>' OnDataBound="lstCommon_DropDownCode_DataBound"/>--%>
            
            <asp:HiddenField  ID="txtCommon_DropDownCodeTable" runat="server" Value='<%# Bind("Common1_DropDown_Code_Table") %>' />
            <asp:HiddenField  ID="txtCommon_DropDownCodeField" runat="server" Value='<%# Bind("Common1_DropDown_Code_Field") %>' />
            <asp:HiddenField  ID="txtCommon_DropDownCodeFlag"  runat="server" Value='<%# Bind("Common1_DropDown_Code_Flag") %>' />
            <%-- Common Drop Down Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon_DropDownCode" runat="server" ControlToValidate="lstCommon_DropDownCode" ErrorMessage="Please enter Common DropDown Code information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon_DropDownCode" runat="Server" TargetControlID="rfvCommon_DropDownCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>            
        </tr>
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon_TextBox" Visible="false">
        <tr>
          <td class="cssLabel"><asp:label ID="lblCommon_TextBox" runat="server" Text="Common_TextBox"/></td>
          <td>
            <asp:TextBox     ID="txtCommon_TextBox"      runat="server" Text='<%# Bind("Common1_TextBox") %>' Width="100px" MaxLength="0" class="cssTextBox" />
            <asp:HiddenField ID="txtCommon_TextBoxField" runat="server" Value='<%# Bind("Common1_TextBox_Field") %>' />
            <asp:HiddenField ID="txtCommon_TextBoxFlag"  runat="server" Value='<%# Bind("Common1_TextBox_Flag") %>' />
            <%-- Common_TextBox Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon_TextBox" runat="server" ControlToValidate="txtCommon_TextBox" ErrorMessage="Please enter Free Text information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon_TextBox" runat="Server" TargetControlID="rfvCommon_TextBox" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      </table>      
 
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtSourceTable" runat="server" Value='<%# Bind("Source_Table") %>'/>
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
       <%-- buttons --%>
     <div class="buttons">
    
              <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>  
            <asp:Button ID="btnLockModeMaster" runat="server"                      Text="Edit Mode"  class="cssButtonMid" CommandArgument="View" OnClick="btnLockModeMaster_Click"/>
            <asp:Button ID="btnAccessRight"     runat="server"                     Text="Access Rights"       class="cssButtonMid" OnClick="btnAccessRights_Click"/>
            <asp:Button ID="btnSaveMaster"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
            <asp:Button ID="btnSaveNewMaster"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
            <asp:Button ID="btnDeleteMaster"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"/>      
            <asp:Button ID="btnAddNewMaster"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMaster_Click" />
            <asp:Button ID="btnAuditMaster"    runat="server"                      Text="Audit"      class="cssButton"                        OnClick="btnAuditMaster_Click" Style="display: none"/>
            <asp:Button ID="btnPrintMaster" runat="server"  style="display:none"                    Text="Print"                          OnClick="btnPrintMaster_Click" class="cssButton"/>
            <asp:Button ID="btnCloseMaster" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMaster_Click" class="cssButton" />
      </div>      

         <br /><br />        
      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td><asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description") %>' Width="450px" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />            
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td>
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Description_Local") %>' Width="450px" MaxLength="0" class="cssTextBox" />
        </td>
      </tr>
      <asp:Panel runat="server" ID="pnlCommon_DropDownCode" Visible="false">
        <tr>
          <td class="cssLabel"><asp:label ID="lblCommon_DropDownCode" runat="server" Text="Common Drop Down Code"/></td>
          <td>
            <asp:HiddenField ID="txtCommon_DropDownCode" runat="server" Value='<%# Bind("Common1_DropDown_Code") %>' />
            <asp:DropDownList ID="lstCommon_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon_DropDownCodeList" DataTextField="Description" DataValueField="Code" Width="450px" class="cssDropdownMandatory" OnDataBound="lstCommon_DropDownCode_DataBound" OnPreRender="lblCommon_DropDownCode_PreRender" AppendDataBoundItems="true"></asp:DropDownList> 
            <%--<asp:DropDownList ID="lstCommon_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon_DropDownCodeList" DataTextField="Description" DataValueField="Code" Width="450px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Common1_DropDown_Code") %>' OnDataBound="lstCommon_DropDownCode_DataBound" OnPreRender="lblCommon_DropDownCode_PreRender" AppendDataBoundItems="true">--%>
              <%--<asp:ListItem Value="" Text=""/>--%>
            <%--</asp:DropDownList>--%>
            <asp:HiddenField  ID="txtCommon_DropDownCodeTable" runat="server" Value='<%# Bind("Common1_DropDown_Code_Table") %>' />
            <asp:HiddenField  ID="txtCommon_DropDownCodeField" runat="server" Value='<%# Bind("Common1_DropDown_Code_Field") %>' />
            <asp:HiddenField  ID="txtCommon_DropDownCodeFlag"  runat="server" Value='<%# Bind("Common1_DropDown_Code_Flag") %>' />
            <%-- Common Drop Down Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon_DropDownCode" runat="server" ControlToValidate="lstCommon_DropDownCode" ErrorMessage="Please enter Common Drop Down Code information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon_DropDownCode" runat="Server" TargetControlID="rfvCommon_DropDownCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                    
          </td>            
        </tr>
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon_TextBox" Visible="false">
        <tr>
          <td class="cssLabel"><asp:label ID="lblCommon_TextBox" runat="server" Text="Common_TextBox"/></td>
          <td>
            <asp:TextBox     ID="txtCommon_TextBox"      runat="server" Text='<%# Bind("Common1_TextBox") %>' Width="100px" MaxLength="0" class="cssTextBox" />
            <asp:HiddenField ID="txtCommon_TextBoxField" runat="server" Value='<%# Bind("Common1_TextBox_Field") %>' />
            <asp:HiddenField ID="txtCommon_TextBoxFlag"  runat="server" Value='<%# Bind("Common1_TextBox_Flag") %>' />
            <%-- Common_TextBox Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon_TextBox" runat="server" ControlToValidate="txtCommon_TextBox" ErrorMessage="Please enter Free Text information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon_TextBox" runat="Server" TargetControlID="rfvCommon_TextBox" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSequence" runat="server" Text="Sequence"/></td>
        <td>
          <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Sequence") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
          <%-- Sequence Validation --%>
          <asp:RequiredFieldValidator ID="rfvSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence information" Display="none"/>
          <asp:RangeValidator ID="rvdSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence1" runat="Server" TargetControlID="rfvSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence2" runat="Server" TargetControlID="rvdSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
 
      </table>
      
        <UserDefined:UserListBrowse        id="ctrUserBrowse"        runat="server"/> 
     
      <br />
      <br />
  
 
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
