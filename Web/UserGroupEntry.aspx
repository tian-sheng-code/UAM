<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="UserGroupEntry.aspx.vb" Inherits="UserGroupEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select, insert, delete, update usergroup --%>
  <asp:ObjectDataSource ID="dtsUserGroup" runat="server" DataObjectTypeName="User" TypeName="UserManager"
       SelectMethod="GetUserGroup"
       InsertMethod="InsertUpdateUserGroup" 
       UpdateMethod="InsertUpdateUserGroup" 
       DeleteMethod="DeleteUserGroup">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserID"    QueryStringField="uid"  Type="String" />
      <asp:QueryStringParameter Name="rStrGroupCode" QueryStringField="gcd"  Type="String" />
      <asp:Parameter            Name="rObjMessage"   Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsMasterUserGroups" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERUSERGROUP" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <UserDefined:CustomFormView ID="frmUserGroup" runat="server" DataSourceID="dtsUserGroup" style="width:100%;">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />  
      <asp:HiddenField ID="txtUserID"      runat="server" Value='<%# Bind("User_ID") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
        <asp:Button ID="btnSaveUserGroup"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewUserGroup" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseUserGroup"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUserGroup_Click" />
        </div>

    </div>

       

      <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblGroup" runat="server" Text="Group"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstGroupCode" runat="server" DataSourceID="dtsMasterUserGroups" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 300px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Group_Code") %>' OnDataBound="lstGroupCode_DataBound"/>
          <%-- UserGroup ID Validation --%>
          <asp:RequiredFieldValidator ID="rfvGroupCode" runat="server" ControlToValidate="lstGroupCode" ErrorMessage="Please enter Group information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceGroupCode" runat="Server" TargetControlID="rfvGroupCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                   
        </td>
      </tr>
      
     <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblActiveFrom" runat="server" Text="Active From"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtActiveFrom" runat="server" Style="width: 100%; max-width: 100px;" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox datetimepicker"/>
          
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" style="display:none;"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
           <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
        </td>
        <td class="col-12 col-md-4 col-sm-6"> 
     
          <asp:TextBox ID="txtActiveUntil" runat="server" Style="width: 100%; max-width: 100px;" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox datetimepicker"/>             
         
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>                             
      
      </table>      


      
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

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtUserID"      runat="server" Value='<%# Bind("User_ID") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
          <asp:Button ID="btnSaveUserGroup"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
          <asp:Button ID="btnSaveNewUserGroup"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
          <asp:Button ID="btnDeleteUserGroup"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"/>      
          <asp:Button ID="btnAddNewUserGroup"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewUserGroup_Click" />
          <asp:Button ID="btnAuditUserGroup"    runat="server"                      Text="Audit"      class="cssButton"                        OnClick="btnAuditUserGroup_Click"/>
           
        </div>

    </div>

     <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblGroupCode" runat="server" Text="Group Code"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtGroupCode" runat="server" Text='<%# Bind("Group_Code") %>' Style="width: 100%; max-width: 150px;" ReadOnly="true" class="cssTextBoxReadOnly" />
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblGroupDescription" runat="server" Text="Group Description"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtGroupDesc" runat="server" Text='<%# Bind("Group_Desc") %>' Style="width: 100%; max-width: 300px;" ReadOnly="true" class="cssTextBoxReadOnly" />
        </td>
      </tr>
            
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblActiveFrom" runat="server" Text="Active From"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtActiveFrom" runat="server" Style="width: 100%; max-width: 100px;" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox datetimepicker"/>
          
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" style="display:none;"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
           <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
        </td>
        <td class="col-12 col-md-4 col-sm-6"> 
     
          <asp:TextBox ID="txtActiveUntil" runat="server" Style="width: 100%; max-width: 100px;" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox datetimepicker"/>             
         
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>   
      </table>
                
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUserGroup" runat="server">
        <ContentTemplate> 
        --%>
          
  
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUserGroup" DisplayModalPopupID="mpeDeleteUserGroup"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteUserGroup"  runat="server" TargetControlID="btnDeleteUserGroup" PopupControlID="pnlDeleteUserGroup" OkControlID="btnDeleteUserGroupOK" CancelControlID="btnDeleteUserGroupCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteUserGroup" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteUserGroupIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteUserGroupTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteUserGroupConfirmation" Text="Do you want to delete this record?" />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteUserGroupOK" runat="server" Text="OK" class="cssButtonMid" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteUserGroupCancel" runat="server" Text="Cancel" class="cssButtonMid" CausesValidation="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                            
          <asp:Button ID="btnCloseUserGroup" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseUserGroup_Click" class="cssButton" />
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
