<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ItemBankTokenEntry.aspx.vb" Inherits="ItemBankTokenEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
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
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
     

  <%-- status --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    
  <%-- bank token group --%>
  <asp:ObjectDataSource ID="dtsGroup" runat="server" TypeName="MasterBankTokenEntityGroupManager" 
    DataObjectTypeName="MasterBankTokenEntityGroup" SelectMethod="GetMasterBankTokenEntityGroupList" >
    <SelectParameters>
      <asp:Parameter   DefaultValue =""            Name="rStrGroupCode"        Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrGroupDescription" Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrBankCode"         Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrLocationCode"     Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrOrgStructCode"    Type="String" />
      <asp:Parameter   DefaultValue ="A"           Name="rStrStatus"           Type="String"/>
      <asp:Parameter   DefaultValue =""            Name="rObjMessage"          Type="Object" Direction="ReturnValue" />
      <asp:Parameter   DefaultValue =""           Name="rStrSort"             Type="String"/>
    </SelectParameters>
  </asp:ObjectDataSource>



  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster">

    <%-- insert item template --%>
    <InsertItemTemplate> 
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSysNo" runat="server" Value='@@@@@@@@' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       <asp:HiddenField ID="txtCode" runat="server" Value='<%# Bind("Item_Code")%>'/>

 <%-- buttons --%>
     <div class="buttons">
      
        <asp:Label ID="lblPageTitle" runat="server" Text="Item Car Park Information Entry Screen" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
        <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
     
    </div> <br /><br />     

<table >
      <tr>
        <td class="cssLabel"><asp:label width="250px" ID="lblItem" runat="server"   Text="Item"/>
        
        </td>
        <td> 
          <asp:TextBox ID="txtItem" runat="server" Text='Bank Token' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
          
      <tr>
        <td class="cssLabel"><asp:label ID="lblEntityGroup" runat="server" Text="Company Group"/></td>
        <td>
          <asp:DropDownList ID="lstEntityGroup" 
            runat="server" class="cssDropdownMandatory" DataSourceID="dtsGroup"
            DataTextField="Description"
            DataValueField="Code" OnDataBound="lst_DataBound" 
            Width="200px" OnSelectedIndexChanged="lstEntityGroup_OnSelectedIndexChanged" AutoPostBack="true" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvEntityGroup" runat="server" 
            ControlToValidate="lstEntityGroup" Display="None" 
            ErrorMessage="Please select Company Group information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEntityGroup" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvEntityGroup" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
            
            <asp:TextBox ID="txtEntityGroup" runat="server" text=""   OnTextChanged ="txtEntityGroup_OnValueChanged" style="display:none;"  /> 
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
             
        </td>
      </tr>       
      <tr>
        <td class="cssLabel"><asp:label ID="lblBankTokenRefNo" runat="server" Text="Serial No"/></td>
        <td>
          <asp:TextBox ID="txtBankTokenRefNo" runat="server" Text='<%# Bind("BankToken_RefNo") %>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvBankTokenRefNo" runat="server" 
            ControlToValidate="txtBankTokenRefNo" Display="None" 
            ErrorMessage="Please enter Car Plate# information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceBankTokenRefNo" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvBankTokenRefNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />

            
            <asp:CheckBox ID="chkPassword" CausesValidation ="false"  runat="server" onclick="chkPassword_Click(this)" Text ="Password"/>
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Status") %>'/>
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>            
      </tr>
      </table>
<br />
      <%-- Company Detail --%>
      <table width="100%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.CompanySettings,"Company Settings") %>' />
        </td>
      </tr>
      <tr>
        <td>
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
            AutoGenerateColumns="false" CssClass="cssGridView" HeaderStyle-CssClass="cssGridViewHeader"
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
             
     
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSysNo" runat="server" Value='<%# Bind("BankToken_SysNo") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtCode" runat="server" Value='<%# Bind("Item_Code")%>'/>
      <%-- buttons --%>
     <div class="buttons">
     
          <asp:Label ID="lblPageTitle" runat="server" Text="Item Car Park Information Entry Screen" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false"/>
          <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
          <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
          <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false"/>
          <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
          <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
          <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" />
      </div>      
 
         <br /><br />
        
        <table>
      <tr>
        <td class="cssLabel"><asp:label width="250px" ID="lblItem" runat="server" Text="Item"/></td>
        <td>
          <asp:TextBox ID="txtItem" runat="server" Text='Bank Token' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
           
      <tr>
        <td class="cssLabel"><asp:label ID="lblEntityGroup" runat="server" Text="Company Group"/></td>
        <td>
          <asp:HiddenField runat="server" ID="txtlstEntityGroup" Value='<%# Bind("EntityGroup_Code")%>' />
          <asp:DropDownList ID="lstEntityGroup" DataSourceID="dtsGroup"
            runat="server" class="cssDropdownMandatory" OnSelectedIndexChanged="lstEntityGroup_OnSelectedIndexChanged" 
            DataTextField="Description"  AutoPostBack="true"
            DataValueField="Code" ondatabound="lst_DataBound" Width="200px" />
          <asp:RequiredFieldValidator ID="rfvEntityGroup" runat="server" 
            ControlToValidate="lstEntityGroup" Display="None" 
            ErrorMessage="Please select Entity Group information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEntityGroup" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvEntityGroup" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />

            <asp:TextBox ID="txtEntityGroup" runat="server" text=""   OnTextChanged ="txtEntityGroup_OnValueChanged" style="display:none;"  /> 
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
        </td>
      </tr>             
      <tr>
        <td class="cssLabel"><asp:label ID="lblBankTokenRefNo" runat="server" Text="Serial No"/></td>
        <td>
          <asp:TextBox ID="txtBankTokenRefNo" runat="server" Text='<%# Bind("BankToken_RefNo")%>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvBankTokenRefNo" runat="server" 
            ControlToValidate="txtBankTokenRefNo" Display="None" 
            ErrorMessage="Please enter Serial Number information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceBankTokenRefNo" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvBankTokenRefNo" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />

          <asp:CheckBox ID="chkPassword" CausesValidation ="false"  runat="server" onclick="chkPassword_Click(this)" Text ="Password" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>            
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblIssuedTo" runat="server" Text="Issued To"/></td>
        <td> 
           <asp:TextBox ID="txtIssuedTo" runat="server" Text='<%# Eval("Emp_ID") & " - " & Eval("Emp_Name")%>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
        </td>            
      </tr>
      </table>
<br />
      <%-- Company Detail --%>
      <table width="100%">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.CompanySettings,"Company Settings") %>' />
        </td>
      </tr>
      <tr>
        <td>
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
            AutoGenerateColumns="false" CssClass="cssGridView" HeaderStyle-CssClass="cssGridViewHeader"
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
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
        --%>
          
          
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
          <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
            OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
            BackgroundCssClass="cssPopupModalBackground" />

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
              <asp:Button ID="btnDeleteOK"     runat="server" Text="Delete" class="cssButton" CausesValidation="false" />
              <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" />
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
 
<script type="text/javascript">

    function chkPassword_Click(chk) { 
        if (chk.checked) {
            document.getElementById('ctl00_cphBody_frmMaster_lblBankTokenRefNo').innerHTML  = '<%=IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.BankAccessCode, "Bank Access Code")%>';
        }
        else {
            document.getElementById('ctl00_cphBody_frmMaster_lblBankTokenRefNo').innerHTML = '<%=IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.TokenNumber, "Token Number")%>';
        }
    }
</script>
     
</asp:Content>


