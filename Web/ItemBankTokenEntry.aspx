<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ItemBankTokenEntry.aspx.vb" Inherits="ItemBankTokenEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/HandoverList.ascx" TagName="HandoverList" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- main data --%>
    <asp:ObjectDataSource ID="dtsMaster" runat="server"
        DataObjectTypeName="ItemBankToken" TypeName="ItemBankTokenManager"
        SelectMethod="GetItemBankToken"
        InsertMethod="InsertUpdateItemBankToken"
        UpdateMethod="InsertUpdateItemBankToken"
        DeleteMethod="DeleteItemBankToken">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- status --%>
    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterListByParameter" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
            <asp:Parameter Name="rStrParameterField" DefaultValue="AllowUpdate" Type="String" />
            <asp:Parameter Name="rStrParameterValue" DefaultValue="Y" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- bank token group --%>
    <asp:ObjectDataSource ID="dtsGroup" runat="server" TypeName="MasterBankTokenEntityGroupManager"
        DataObjectTypeName="MasterBankTokenEntityGroup" SelectMethod="GetMasterBankTokenEntityGroupList">
        <SelectParameters>
            <asp:Parameter DefaultValue="" Name="rStrGroupCode" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrGroupDescription" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrBankCode" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrLocationCode" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrOrgStructCode" Type="String" />
            <asp:Parameter DefaultValue="A" Name="rStrStatus" Type="String" />
            <asp:Parameter DefaultValue="" Name="rObjMessage" Type="Object" Direction="ReturnValue" />
            <asp:Parameter DefaultValue="" Name="rStrSort" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>



    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" style="width: 100%;">

        <%-- insert item template --%>
        <insertitemtemplate> 
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSysNo" runat="server" Value='@@@@@@@@' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       <asp:HiddenField ID="txtCode" runat="server" Value='<%# Bind("Item_Code")%>'/>

            <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

            <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

               <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
        <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
     

        </div>

    </div>

 
<table style="width:100%;" >
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label  ID="lblItem" runat="server"   Text="Item"/>
        
        </td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtItem" runat="server" Text='Bank Token' Style="width: 100%; max-width: 200px;" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
          
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblEntityGroup" runat="server" Text="Company Group"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
            <div class="input-group" Style="width: 100%; max-width: 300px;">
              <asp:DropDownList ID="lstEntityGroup" 
                runat="server" class="cssDropdownMandatory" DataSourceID="dtsGroup"
                DataTextField="Description"
                DataValueField="Code" OnDataBound="lst_DataBound" 
                Width="200px" OnSelectedIndexChanged="lstEntityGroup_OnSelectedIndexChanged" AutoPostBack="true" />
              <asp:RequiredFieldValidator ID="rfvEntityGroup" runat="server" 
                ControlToValidate="lstEntityGroup" Display="None" 
                ErrorMessage="Please select Company Group information" InitialValue="" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEntityGroup" 
                runat="Server" TargetControlID="rfvEntityGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   
            
                <asp:TextBox ID="txtEntityGroup" runat="server" text=""   OnTextChanged ="txtEntityGroup_OnValueChanged" style="display:none;"  /> 
                <div class="input-group-append">
                    <UserDefined:GridPopup ID ="gppEntityGroup"
                        Popup_URL = "popup_pages/bankTokenGroupList.aspx"
                        Popup_WindowName = "UserWindow"
                        Popup_Width = "790px"
                        Popup_Height = "485px"
                        Popup_Left = "100px"
                        Popup_Top = "100px"
                        Parameter_Value1 = "System"
                        Button_CSS = "cssButtonPopUp"
                        AutoPostBack = "True"    
                        TargetControlID = "ctl00_cphBody_frmMaster_txtEntityGroup"  
                        runat = "server"              />
                    </div>
             </div>
             
        </td>
      </tr>       
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblBankTokenRefNo" runat="server" Text="Serial No"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtBankTokenRefNo" runat="server" Text='<%# Bind("BankToken_RefNo") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvBankTokenRefNo" runat="server" 
            ControlToValidate="txtBankTokenRefNo" Display="None" 
            ErrorMessage="Please enter Car Plate# information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceBankTokenRefNo" 
            runat="Server" TargetControlID="rfvBankTokenRefNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   

            <div style="width:150px;">
                <asp:CheckBox ID="chkPassword" CausesValidation ="false"  runat="server" onclick="chkPassword_Click(this)" Text ="Password"/>
            </div>
        </td>
      </tr>

    <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="Label1" runat="server" Text="Bank Token Type"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
             <asp:DropDownList ID="lsBankTokenType" runat="server" Enabled="true"   Style="width: 100%; max-width: 200px;" class="cssDropdown" SelectedValue='<%# Bind("Banktoken_type") %>' /> 
        </td>            
      </tr>

      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;"
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
          <asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   
        </td>            
      </tr>
      </table>
<br />
      <%-- Company Detail --%>
      <table width="100%">
      <tr class="row trRow">
        <td class="col-12">
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.CompanySettings,"Company Settings") %>' />
        </td>
      </tr>
      <tr class="row trRow">
        <td class="col-12">
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
            AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" 
            RowStyle-VerticalAlign="Top"   Width ="100%" OnRowDataBound="gvwDetail_RowDataBound">
            <Columns>
              <asp:BoundField DataField="OrgStruct_Desc" SortExpression="OrgStruct_Desc" HeaderText="Company"  HeaderStyle-Width ="300px"/>
              <asp:BoundField DataField="Bank_Desc" SortExpression="Bank_Desc" HeaderText="Bank" HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="Location_Desc" SortExpression="Location_Desc" HeaderText="Bank Location"  HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="AccessRight_Desc" SortExpression="AccessRight_Desc" HeaderText="Access"  HeaderStyle-Width ="200px"/>
            </Columns>
          </UserDefined:CustomGridview>
        </td>        
      </tr>    
      </table>
             
     
      
    </insertitemtemplate>

        <%-- edit item template --%>
        <edititemtemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSysNo" runat="server" Value='<%# Bind("BankToken_SysNo") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtCode" runat="server" Value='<%# Bind("Item_Code")%>'/>

                <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

            <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

                      <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false"/>
          <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
          <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
          <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false"/>
          <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
          <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
          <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" />
        </div>

    </div>

 

      <%-- buttons --%>

 

        <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label width="250px" ID="lblItem" runat="server" Text="Item"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtItem" runat="server" Text='Bank Token' Style="width: 100%; max-width: 200px;" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
           
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblEntityGroup" runat="server" Text="Company Group"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:HiddenField runat="server" ID="txtlstEntityGroup" Value='<%# Bind("EntityGroup_Code")%>' />
            <div class="input-group" Style="width: 100%; max-width: 300px;">
              <asp:DropDownList ID="lstEntityGroup" DataSourceID="dtsGroup"
                runat="server" class="cssDropdownMandatory" OnSelectedIndexChanged="lstEntityGroup_OnSelectedIndexChanged" 
                DataTextField="Description"  AutoPostBack="true"
                DataValueField="Code" ondatabound="lst_DataBound" Width="200px" />
              <asp:RequiredFieldValidator ID="rfvEntityGroup" runat="server" 
                ControlToValidate="lstEntityGroup" Display="None" 
                ErrorMessage="Please select Entity Group information" InitialValue="" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEntityGroup" 
                runat="Server" TargetControlID="rfvEntityGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   
            
                <asp:TextBox ID="txtEntityGroup" runat="server" text=""   OnTextChanged ="txtEntityGroup_OnValueChanged" style="display:none;"  /> 
                <div class="input-group-append">
                    <UserDefined:GridPopup ID ="gppEntityGroup" 
                        Popup_URL = "popup_pages/bankTokenGroupList.aspx"
                        Popup_WindowName = "UserWindow"
                        Popup_Width = "790px"
                        Popup_Height = "485px"
                        Popup_Left = "100px"
                        Popup_Top = "100px"
                        Parameter_Value1 = "System"
                        Button_CSS = "cssButtonPopUp"
                        AutoPostBack = "True"    
                        TargetControlID = "ctl00_cphBody_frmMaster_txtEntityGroup"  
                        runat = "server"              />
                </div>
            </div>
        </td>
      </tr>             
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblBankTokenRefNo" runat="server" Text="Serial No"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtBankTokenRefNo" runat="server" Text='<%# Bind("BankToken_RefNo")%>' 
            Style="width: 100%; max-width: 200px;" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvBankTokenRefNo" runat="server" 
            ControlToValidate="txtBankTokenRefNo" Display="None" 
            ErrorMessage="Please enter Serial Number information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceBankTokenRefNo" 
            runat="Server" TargetControlID="rfvBankTokenRefNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                <asp:CheckBox ID="chkPassword" CausesValidation ="false"  runat="server" onclick="chkPassword_Click(this)" Text ="Password" />
        
        </td>
      </tr>
                <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="Label2" runat="server" Text="Bank Token Type"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
             <asp:DropDownList ID="lsBankTokenType" runat="server" Enabled="true"   Style="width: 100%; max-width: 200px;" class="cssDropdown" /> 
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
                  <asp:HiddenField runat="server" ID="txtBanktoken_type" Value='<%# Bind("Banktoken_type") %>' />
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;"
            class="cssDropdownMandatory" ondatabound="lst_DataBound" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblIssuedTo" runat="server" Text="Issued To"/>

        </td>
        <td class="col-12 col-md-4 col-sm-6"> 
           <asp:TextBox ID="txtIssuedTo" runat="server" Text='<%# Eval("Emp_ID") & " - " & Eval("Emp_Name")%>' 
            Style="width: 100%; max-width: 200px;" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
        </td>            
      </tr>
      </table>
<br />
      <%-- Company Detail --%>
      <table width="100%">
      <tr class="row trRow">
        <td class="col-12">
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.CompanySettings,"Company Settings") %>' />
        </td>
      </tr>
      <tr class="row trRow">
        <td class="col-12">
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
            AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            RowStyle-VerticalAlign="Top"    Width ="100%" OnRowDataBound="gvwDetail_RowDataBound">
            <Columns>
              <asp:BoundField DataField="OrgStruct_Desc" SortExpression="OrgStruct_Desc" HeaderText="Company"  HeaderStyle-Width ="300px"/>
              <asp:BoundField DataField="Bank_Desc" SortExpression="Bank_Desc" HeaderText="Bank" HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="Location_Desc" SortExpression="Location_Desc" HeaderText="Bank Location"  HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="AccessRight_Desc" SortExpression="AccessRight_Desc" HeaderText="Access"  HeaderStyle-Width ="200px"/>
            </Columns>
          </UserDefined:CustomGridview>
        </td>        
      </tr>    
      </table>
                                          
      <div style="text-align:right;">
   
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
            
    </edititemtemplate>

    </UserDefined:CustomFormView>

    <script type="text/javascript">

        function chkPassword_Click(chk) {
            if (chk.checked) {
                document.getElementById('cphBody_frmMaster_lblBankTokenRefNo').innerHTML = '<%=IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.BankAccessCode, "Bank Access Code")%>';
            }
            else {
                document.getElementById('cphBody_frmMaster_lblBankTokenRefNo').innerHTML = '<%=IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.TokenNumber, "Token Number")%>';
            }
        }
    </script>

</asp:Content>


