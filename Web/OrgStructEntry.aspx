<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="OrgStructEntry.aspx.vb" Inherits="OrgStructEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/OrgStructDeptBrowse.ascx" TagName="OrgStructDeptBrowse" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/OrgStructDefaultSysBrowse.ascx" TagName="OrgStructDefaultSysBrowse" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/OrgStructDeptNotificationBrowse.ascx" TagName="OrgStructDeptNotificationBrowse" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update OrgStruct --%>
    <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" DataObjectTypeName="OrgStruct" TypeName="OrgStructManager"
        SelectMethod="GetOrgStruct"
        InsertMethod="InsertUpdateOrgStruct"
        UpdateMethod="InsertUpdateOrgStruct"
        DeleteMethod="DeleteOrgStruct">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsLocation" runat="server" DataObjectTypeName="EmployeeLocation" TypeName="EmployeeLocationManager"
        SelectMethod="GetEmployeeLocationList_byType">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrType" Type="String" DefaultValue="COUNTRY" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- OrgStruct status --%>
    <asp:ObjectDataSource ID="dtsOrgStructListStatus" runat="server" SelectMethod="GetSYS_OrgStructHeadStatusList" TypeName="OrgStructManager"></asp:ObjectDataSource>

    <UserDefined:CustomFormView ID="frmOrgStruct" runat="server" DataSourceID="dtsOrgStruct" style="width: 100%;">

        <%-- insert item template --%>
        <insertitemtemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       

            <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>
        <div class="buttons" style="margin-bottom: 7px;">

            <div class="btn-group-customize btn-group">
    
                <asp:Button ID="btnSaveOrgStruct"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
                <asp:Button ID="btnSaveNewOrgStruct" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                <asp:Button ID="btnCloseOrgStruct"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseOrgStruct_Click" />   
            </div>  

        </div>

   <div  class="row">

         <div class="col-12 col-md-6">

             <div class="row">
                 <div class="col-6">
                      <asp:label ID="lblCode" runat="server" Text="Code"/>
     
                      <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("OrgStruct_Code") %>'  MaxLength="6" class="cssTextBoxMandatory form-control input" />
                      <%-- Code Validation --%>
                      <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
                      <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
                      <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     

  
                 </div>
                 <div class="col-6">
                      <asp:label ID="lblStatus" runat="server" Text="Status"/>
                      <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code"  class="cssDropdownMandatory form-control input" SelectedValue='<%# Bind("Status") %>'/>


                 </div>

             </div>

             <div class="row">
                 <div class="col-12">
                      <asp:label ID="lblShortName" runat="server" Text="Short Name"/>
                      <asp:TextBox ID="txtShortName" runat="server" Text='<%# Bind("Short_Name") %>' MaxLength="12" class="cssTextBoxMandatory form-control input" />
                    <%-- Description Validation --%>
                        <asp:RequiredFieldValidator ID="rfvShortName" runat="server" ControlToValidate="txtShortName" ErrorMessage="Please enter Short Name information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceShortName" runat="Server" TargetControlID="rfvShortName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                 </div>
             </div>

             <div class="row">
                 <div class="col-12">
                    <asp:label ID="lblDescription" runat="server" Text="Description"/>
                    <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("OrgStruct_Desc") %>'  MaxLength="100" class="cssTextBoxMandatory form-control input" />
                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
  
                 </div>
             </div>
            
             <div class="row">
                 <div class="col-12 col-md-6">
                     <asp:label ID="lblUEN" runat="server" Text="UEN"/>
                     <asp:TextBox ID="txtUEN" runat="server" Text='<%# Bind("UEN") %>'  MaxLength="12" class="cssTextBox form-control input" />
    
                 </div>
                   <div class="col-12 col-md-6">
                        <asp:label ID="lblProcCustCode" runat="server" Text="Procurement Customer Code"/>      
                        <asp:TextBox ID="txtProcCustCode" runat="server" Text='<%# Bind("ProcCust_Code") %>'  MaxLength="12" class="cssTextBox form-control input" />

                 </div>
             </div>

               <div class="row">
                 <div class="col-12 col-md-6">

                        <asp:label ID="lblParentOrgStruct" runat="server" Text="Country" />
     
                        <asp:TextBox ID="txtParentOrgStruct" runat="server" Text='<%# Bind("Parent_OrgStruct_Code") %>'  MaxLength="0" class="cssTextBox form-control input" style="display:none"/>
 
                        <asp:DropDownList ID="lsParentOrgStruct" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Location_ID"  class="cssDropdownMandatory form-control input" SelectedValue='<%# Bind("Parent_OrgStruct_Code") %>' AppendDataBoundItems="true">
                            <asp:ListItem Text="Select" Value="" />
                        </asp:DropDownList>

                                  <asp:RequiredFieldValidator ID="rfvParentOrgStruct" runat="server" ControlToValidate="lsParentOrgStruct" ErrorMessage="Please enter Short Name information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceParentOrgStruct" runat="Server" TargetControlID="rfvParentOrgStruct" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />      

                 
                 </div>
                   <div class="col-12 col-md-6">
                          <asp:label ID="lblLevelCode" runat="server" Text="Level" style="display:none"/>
  
                          <asp:TextBox ID="txtLevelCode" runat="server" Text='<%# Bind("OrgStruct_Level_Code") %>'  MaxLength="3" class="cssTextBoxMandatory form-control input"  style="display:none"/>
                          <%-- Description Validation --%>
                          <asp:RequiredFieldValidator ID="rfvLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter Level information" Display="none"/>
                          <asp:RangeValidator ID="rvdLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter Level between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
                          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode1" runat="Server" TargetControlID="rfvLevelCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode2" runat="Server" TargetControlID="rvdLevelCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
    
                 </div>
             </div>

             <div class="row">
                 <div class="col-12">

                    <asp:label ID="lblEmailNotification" runat="server" Text="Email Notification" style="display:none;" />
     
                    <asp:HiddenField ID="txtEmailNotification" runat="server" Value='<%# Bind("Email_Notification") %>' />   
                    <asp:CheckBox ID="chkEmailNotification" runat="server" Text="Email Notification" Checked="true"/>
                    </div>
                    <div class="col-12">

                    <asp:label ID="lblEmployeeCompany" runat="server" Text="Employee Company List" style="display:none;" />
      
                    <asp:HiddenField ID="txtEmployeeCompany" runat="server" Value='<%# Bind("Employee_Company")%>' />   
                    <asp:CheckBox ID="chkEmployeeCompany" runat="server" Text="Employee Company List" Checked="true"/>
        
                 </div>
                   <div class="col-12">
                         <asp:label ID="lblBankTokenCompany" runat="server" Text="Bank Token Company List" style="display:none;" />
    
                         <asp:HiddenField ID="txtBankTokenCompany" runat="server" Value='<%# Bind("BankToken_Company")%>' />   
                         <asp:CheckBox ID="chkBankTokenCompany" runat="server" Text="Bank Token Company List" Checked="true"/>
     
                </div>
                    <div class="col-12">

                        <asp:label ID="lblLocalOperationCompany" runat="server" Text="Local Operation Company List" style="display:none;" />
      
                        <asp:HiddenField ID="txtLocalOperationCompany" runat="server" Value='<%# Bind("LocalOperation_Company")%>' />   
                        <asp:CheckBox ID="chkLocalOperationCompany" runat="server" Text="Local Operation Company List" Checked="true"/>

                 </div>
             </div>
   







     </div>
            
 </div>
      

   
      
    </insertitemtemplate>

        <%-- edit item template --%>
        <edititemtemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      
          
                    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">


          <asp:Button ID="btnLockModeOrgStruct" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeOrgStruct_Click" CausesValidation="false"/>
          <asp:Button ID="btnSaveOrgStruct"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
          <asp:Button ID="btnSaveNewOrgStruct"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
          <asp:Button ID="btnDeleteOrgStruct"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton" style="display:none"/>      
          <asp:Button ID="btnAddNewOrgStruct"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewOrgStruct_Click" />
          <asp:Button ID="btnAuditOrgStruct"    runat="server"                      Text="Audit"      class="cssButton"   Style="display: none"   OnClick="btnAuditOrgStruct_Click"/>
          <asp:Button ID="btnPrintOrgStruct" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintOrgStruct_Click" class="cssButton"/>
          <asp:Button ID="btnCloseOrgStruct" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseOrgStruct_Click" class="cssButton" />
          </div>

    </div>


 
        <div  class="row">

         <div class="col-12 col-md-6">

             <div class="row">
                 <div class="col-6">
           
  <asp:label ID="lblCode" runat="server" Text="Code" Width="250px"/>
       <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("OrgStruct_Code") %>'  ReadOnly="true" class="cssTextBoxReadOnly form-control input" />
    
                 </div>
                 <div class="col-6">
         <asp:label ID="lblStatus" runat="server" Text="Status"/>
       
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code"  class="cssDropdownMandatory form-control input" SelectedValue='<%# Bind("Status") %>'/>
   

                 </div>

             </div>

             <div class="row">
                 <div class="col-12">
      <asp:label ID="lblShortName" runat="server" Text="Short Name"/>
    
          <asp:TextBox ID="txtShortName" runat="server" Text='<%# Bind("Short_Name") %>' MaxLength="12" class="cssTextBoxMandatory form-control input" />
          <%-- Description Validation --%>
         <asp:RequiredFieldValidator ID="rfvShortName" runat="server" ControlToValidate="txtShortName" ErrorMessage="Please enter Short Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceShortName" runat="Server" TargetControlID="rfvShortName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          

                 </div>
             </div>

             <div class="row">
                 <div class="col-12">
         <asp:label ID="lblDescription" runat="server" Text="Description"/>
        
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("OrgStruct_Desc") %>'  MaxLength="100" class="cssTextBox form-control input" />
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
    
    
                 </div>
             </div>
            
             <div class="row">
                 <div class="col-12 col-md-6">
             <asp:label ID="lblUEN" runat="server" Text="UEN"/>
       
          <asp:TextBox ID="txtUEN" runat="server" Text='<%# Bind("UEN") %>'  MaxLength="12" class="cssTextBox form-control input" />
  
                 </div>
                   <div class="col-12 col-md-6">
     <asp:label ID="lblProcCustCode" runat="server" Text="Procurement Customer Code"/>
      
          <asp:TextBox ID="txtProcCustCode" runat="server" Text='<%# Bind("ProcCust_Code") %>'  MaxLength="12" class="cssTextBox form-control input" />
     
                 </div>
             </div>

               <div class="row">
                 <div class="col-12 col-md-6">

                    <asp:label ID="lblParentOrgStruct" runat="server" Text="Country" />
     
                    <asp:TextBox ID="txtParentOrgStruct" runat="server" Text='<%# Bind("Parent_OrgStruct_Code") %>'  MaxLength="0" class="cssTextBox  form-control input" style="display:none"/>
                     <asp:DropDownList ID="lsParentOrgStruct" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Location_ID"  class="cssDropdownMandatory form-control input" SelectedValue='<%# Bind("Parent_OrgStruct_Code") %>' AppendDataBoundItems="true">
                            <asp:ListItem Text="Select" Value="" />
                        </asp:DropDownList>
                                                       <asp:RequiredFieldValidator ID="rfvParentOrgStruct" runat="server" ControlToValidate="lsParentOrgStruct" ErrorMessage="Please enter Short Name information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceParentOrgStruct" runat="Server" TargetControlID="rfvParentOrgStruct" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />      
                 </div>
                   <div class="col-12 col-md-6">
                 <asp:label ID="lblLevelCode" runat="server" Text="Level" style="display:none"/>
       
          <asp:TextBox ID="txtLevelCode" runat="server" Text='<%# Bind("OrgStruct_Level_Code") %>'  MaxLength="0" class="cssTextBoxMandatory form-control input" style="display:none"/>
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter LevelCode information" Display="none"/>
          <asp:RangeValidator ID="rvdLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter LevelCode between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode1" runat="Server" TargetControlID="rfvLevelCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode2" runat="Server" TargetControlID="rvdLevelCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
     

                 </div>
             </div>

             <div class="row">
                 <div class="col-12">
                         <asp:label ID="lblEmailNotification" runat="server" Text="Email Notification" style="display:none;" />
        
          <asp:HiddenField ID="txtEmailNotification" runat="server" Value='<%# Bind("Email_Notification") %>' />   
          <asp:CheckBox ID="chkEmailNotification" runat="server" Text="Email Notification" />
     
    
                    </div>
                    <div class="col-12">

         <asp:label ID="lblEmployeeCompany" runat="server" Text="Employee Company List" style="display:none;" />
     
          <asp:HiddenField ID="txtEmployeeCompany" runat="server" Value='<%# Bind("Employee_Company")%>' />   
          <asp:CheckBox ID="chkEmployeeCompany" runat="server" Text="Employee Company List" Checked="true"/>
                 </div>
                   <div class="col-12">
               <asp:label ID="lblBankTokenCompany" runat="server" Text="Bank Token Company List" style="display:none;" />
      
          <asp:HiddenField ID="txtBankTokenCompany" runat="server" Value='<%# Bind("BankToken_Company")%>' />   
          <asp:CheckBox ID="chkBankTokenCompany" runat="server" Text="Bank Token Company List" Checked="true"/>
                </div>
                    <div class="col-12">
                                    
  <asp:label ID="lblLocalOperationCompany" runat="server" Text="Local Operation Company List" style="display:none;" />
       
          <asp:HiddenField ID="txtLocalOperationCompany" runat="server" Value='<%# Bind("LocalOperation_Company")%>' />   
          <asp:CheckBox ID="chkLocalOperationCompany" runat="server" Text="Local Operation Company List" Checked="true"/>
          


        
                 </div>
             </div>


     </div>

           <div class="col-12 col-md-6">
                  <UserDefined:OrgStructDefaultSysBrowse id="ctrOrgStructDefaultSysBrowse"         runat="server"/>  
            </div>
            
        </div>

            <div class="row">
                  <div class="col-12 col-md-6">
                            <UserDefined:OrgStructDeptBrowse                id="ctrOrgStructDeptBrowse"               runat="server"/>  
                
            </div>

                  <div class="col-12 col-md-6">
                 <UserDefined:OrgStructDeptNotificationBrowse    id="ctrOrgStructDeptNotificationBrowse"      runat="server"/>  

            </div>
            </div>
      

     
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpOrgStruct" runat="server">
        <ContentTemplate> 
        --%>
          
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteOrgStruct" DisplayModalPopupID="mpeDeleteOrgStruct"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteOrgStruct"  runat="server" TargetControlID="btnDeleteOrgStruct" PopupControlID="pnlDeleteOrgStruct" OkControlID="btnDeleteOrgStructOK" CancelControlID="btnDeleteOrgStructCancel" BackgroundCssClass="cssPopupModalBackground" />


               <asp:Panel ID="pnlDeleteOrgStruct" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" height="36" ID="imgDeleteOrgStructIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblDeleteOrgStructTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                               <asp:Literal runat="server" ID="litDeleteOrgStructConfirmation" Text="Do you want to delete this record?"/>

                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                             <asp:Button ID="btnDeleteOrgStructOK"     runat="server" Text="Delete" class="cssButton" />
                                             <asp:Button ID="btnDeleteOrgStructCancel" runat="server" Text="Cancel" class="cssButton" />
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
            
    </edititemtemplate>

    </UserDefined:CustomFormView>

</asp:Content>


