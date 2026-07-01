<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="TelephoneNumberEntry.aspx.vb" Inherits="TelephoneNumberEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">
<ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- TelephoneNumber --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="TelephoneNumber" TypeName="TelephoneNumberManager"
       SelectMethod="GetTelephoneNumber"
       InsertMethod="InsertUpdateTelephoneNumber" 
       UpdateMethod="InsertUpdateTelephoneNumber" 
       DeleteMethod="DeleteTelephoneNumber">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- Status --%>
  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERTELPNOHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
      <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" style="width:100%;">

     <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# HttpUtility.HtmlEncode(Eval("Company_Code"))%>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

     <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnSave"    runat="server" CommandName="Insert"  Text="Save"       class="cssButton" />
            <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
            <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False"  OnClick="btnClose_Click" />
        </div>

    </div>



   <table width="100%">
       
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblExtNo" runat="server" Text="Ext"/></td>
      <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtExtNo" runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("Ext_No"))%>' 
            style="width:100%;max-width:200px;" MaxLength="20" CssClass="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvExtNo" runat="server" ControlToValidate="txtExtNo" ErrorMessage="Please enter Ext No" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceExtNo" runat="Server" TargetControlID="rfvExtNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator ID="rfvExtNo2" runat="server" 
            ControlToValidate="txtExtNo" Display="None"  
            ErrorMessage="Please enter valid Card Ext No" Enabled="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceExtNo2" 
            runat="Server" TargetControlID="rfvExtNo2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
            
             </td>
      </tr>
          <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblDIDNo" runat="server" Text="DID"/></td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtDIDNo" runat="server" Text='<%# Bind("DID_No")%>' 
            Style="width: 100%; max-width: 200px;" MaxLength="20" CssClass="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvDIDNo" runat="server" ControlToValidate="txtDIDNo" ErrorMessage="Please enter DID No" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDIDNo" runat="Server" TargetControlID="rfvDIDNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
           </td>
      </tr>
          <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
     <td class="col-12 col-md-4 col-sm-6"> 
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsStatus" 
            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;"
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
    </table> 

   
 </InsertItemTemplate>


 
<%-- edit item template --%>
<EditItemTemplate>
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" /> 
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
    
         <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View"   OnClick="btnLockMode_Click" CausesValidation="false" />
            <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
            <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
            <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
            <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false"/>
            <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
            <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
            <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close"  CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" />
        </div>

    </div>


   <table width="100%">
       
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblExtNo" runat="server" Text="Ext"/></td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtExtNo" runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("Ext_No"))%>' 
            Style="width: 100%; max-width: 200px;" MaxLength="20" ReadOnly="true" class="cssTextBoxReadOnly"  />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvExtNo" runat="server" ControlToValidate="txtExtNo" ErrorMessage="Please enter Ext No" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceExtNo" runat="Server" TargetControlID="rfvExtNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
           </td>
      </tr>
          <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblDIDNo" runat="server" Text="DID"/></td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtDIDNo" runat="server" Text='<%# HttpUtility.HtmlEncode(Eval("DID_No"))%>'  
            Style="width: 100%; max-width: 200px;" MaxLength="20"  CssClass="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvDIDNo" runat="server" ControlToValidate="txtDIDNo" ErrorMessage="Please enter DID No" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDIDNo" runat="Server" TargetControlID="rfvDIDNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
           </td>
      </tr>
          <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsStatus" 
            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
    </table> 

         <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
        --%>
          
          

          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
          <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
            BackgroundCssClass="cssPopupModalBackground" />
             
          <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?" />
                                 

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                          <asp:Button ID="btnDeleteOK"     runat="server" Text="Delete" class="cssButton" CausesValidation="false" />
                                          <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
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
 

