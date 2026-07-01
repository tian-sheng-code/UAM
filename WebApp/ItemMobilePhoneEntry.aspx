<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ItemMobilePhoneEntry.aspx.vb" Inherits="ItemMobilePhoneEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/HandoverList.ascx" TagName="HandoverList" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- Code Validation --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="ItemMobilePhone" TypeName="ItemMobilePhoneManager"
       SelectMethod="GetItemMobilePhone"
       InsertMethod="InsertUpdateItemMobilePhone" 
       UpdateMethod="InsertUpdateItemMobilePhone" 
       DeleteMethod="DeleteItemMobilePhone">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- Description Validation --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPHONEHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- insert item template --%>
  <asp:ObjectDataSource ID="dtsMobilePhoneBrand" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERMOBILEPHONEBRAND" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- Code Validation --%>
  <asp:ObjectDataSource ID="dtsMobileProvider" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERMOBILEPROVIDER" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- Description Validation --%>
  <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

      <%-- buttons --%>
     <div class="buttons">
           
      <asp:Label ID="lblPageTitle" runat="server" Text="Item Mobile Phone Information Entry Screen" CssClass="cssScreenTitle"/> 
      <asp:Button ID="btnSave"    runat="server" CommandName="Insert"   Text="Save"       class="cssButton" />
      <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
      <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False"  OnClick="btnClose_Click" />
     </div>      
         
         <br /><br />
             
      <table>
      <tr>
        <td class="cssLabel"><asp:label width="250px" ID="lblItem" runat="server" 
            Text="Item"/></td>
        <td>
          <asp:TextBox ID="txtItem" runat="server" Text='Mobile Phone' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Item_Code") %>' 
            Width="200px" MaxLength="12" CssClass="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
        <td>
          <%-- Description Validation --%><asp:DropDownList ID="lstCompany" 
            runat="server" class="cssDropdownMandatory" 
            DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("OwnedCompany_Code") %>' Width="200px" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
            ControlToValidate="lstCompany" Display="None" 
            ErrorMessage="Please select Company information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvCompany" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblIMEI" runat="server" Text="IMEI#"/></td>
        <td>
          <asp:TextBox ID="txtIMEI" runat="server" Text='<%# Bind("IMEI_Number") %>' 
            Width="200px" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvIMEI" runat="server" 
            ControlToValidate="txtIMEI" Display="None" 
            ErrorMessage="Please enter IMEI# information" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvIMEI_ValidatorCalloutExtender" 
            runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
            HighlightCssClass="cssTextBoxError" TargetControlID="rfvIMEI" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblPIN" runat="server" Text="PIN#"/></td>
        <td>
          <asp:TextBox ID="txtPIN" runat="server" Text='<%# Bind("PIN_Number") %>' 
            Width="200px" MaxLength="20" class="cssTextBox" />
        </td>
      </tr>
      
      <tr>
        <td class="cssLabel"><asp:label ID="lblBrand" runat="server" Text="Brand"/></td>
        <td>
          <asp:DropDownList ID="lstBrand" runat="server" 
            DataSourceID="dtsMobilePhoneBrand" DataTextField="Description" 
            DataValueField="Code" Width="200px" class="cssDropdownMandatory" 
            ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Brand_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvBrand" runat="server" 
            ControlToValidate="lstBrand" ErrorMessage="Please select Brand information" Display="None" 
            InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvBrand_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvBrand" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>            
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblModel" runat="server" Text="Model No"/></td>
        <td>
          <%-- Validation --%><asp:TextBox ID="txtModel" runat="server" 
            class="cssTextBox" CssClass="cssTextBoxMandatory" MaxLength="100" 
            Text='<%# Bind("Model") %>' Width="200px" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvModel" runat="server" 
            ControlToValidate="txtModel" ErrorMessage="Please enter Model No information" 
            Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvModel_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvModel" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>            
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblSerial" runat="server" Text="Serial No"/></td>
        <td>
          <%-- Validation --%><asp:TextBox ID="txtSerial" runat="server" 
            class="cssTextBox" MaxLength="50" Text='<%# Bind("Serial_Number") %>' 
            Width="200px" />
          &nbsp;</td>            
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblProvider" runat="server" Text="Provider"/></td>
        <td>
          <asp:DropDownList ID="lstProvider" runat="server" DataSourceID="dtsMobileProvider" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("ItemMobileProvider_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvProvider" runat="server" 
            ControlToValidate="lstProvider" ErrorMessage="Please select Provider information" 
            Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvProvider_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvProvider" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" />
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
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblRemark" runat="server" Text="Remark" />
          </td>
          <td>
            <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" 
              MaxLength="2000" Text='<%# Bind("Remark") %>' 
              Width="400px" Height="100px" Rows="4" TextMode="MultiLine" />
            <asp:RegularExpressionValidator ID="revRemark" runat="server" ErrorMessage="Please enter text not more than 2000 characters." Display= "None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />            
          </td>
        </tr>
      </table>      
 
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSysNo"       runat="server" Value='<%# Bind("MobilePhone_SysNo") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <%-- buttons --%>
     <div class="buttons">
               
          <asp:Label ID="lblPageTitle" runat="server" Text="Item Mobile Phone Information Entry Screen" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View"  OnClick="btnLockMode_Click" CausesValidation="false" />
          <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
          <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
          <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>      
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButtonLong" OnClick="btnAddNew_Click" CausesValidation="false"/>
          <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
          <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
          <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close"   CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" />
    </div>      

<br /><br />
      <table>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblItem" runat="server" Text="Item" width="250px" />
          </td>
          <td>
            <asp:TextBox ID="txtItem" runat="server" class="cssTextBoxReadOnly" 
              ReadOnly="true" Text="Mobile Phone" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblCode" runat="server" Text="Code" />
          </td>
          <td>
            <asp:TextBox ID="txtCode" runat="server" CssClass="cssTextBoxReadOnly" 
              MaxLength="12" ReadOnly="True" Text='<%# Bind("Item_Code") %>' Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblCompany" runat="server" Text="Company" />
          </td>
          <td>
            <asp:HiddenField runat="server" ID="txtlstCompany" Value='<%# Bind("OwnedCompany_Code") %>' />            
            <asp:DropDownList ID="lstCompany" runat="server" 
              class="cssDropdownMandatory" DataSourceID="dtsOrgStruct" 
              DataTextField="Short_Name" DataValueField="OrgStruct_Code" 
              ondatabound="lst_DataBound" Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
              ControlToValidate="lstCompany" Display="None" 
              ErrorMessage="Please select Company information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvCompany" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblIMEI" runat="server" Text="IMEI#" />
          </td>
          <td>
            <asp:TextBox ID="txtIMEI" runat="server" class="cssTextBox" 
              CssClass="cssTextBoxMandatory" MaxLength="50" Text='<%# Bind("IMEI_Number") %>' 
              Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvIMEI" runat="server" 
              ControlToValidate="txtIMEI" Display="None" 
              ErrorMessage="Please enter IMEI# information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvIMEI_ValidatorCalloutExtender" 
              runat="Server" CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvIMEI" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblPIN" runat="server" Text="PIN#" />
          </td>
          <td>
            <asp:TextBox ID="txtPIN" runat="server" class="cssTextBox" MaxLength="20" 
              Text='<%# Bind("PIN_Number") %>' Width="200px" />
            <%-- Validation --%>
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblBrand" runat="server" Text="Brand" />
          </td>
          <td>
            <asp:HiddenField runat="server" ID="txtlstBrand" Value='<%# Bind("Brand_Code") %>' />
            <asp:DropDownList ID="lstBrand" runat="server" class="cssDropdownMandatory" 
              DataSourceID="dtsMobilePhoneBrand" DataTextField="Description" 
              DataValueField="Code" ondatabound="lst_DataBound" Width="200px" />
            <asp:RequiredFieldValidator ID="rfvBrand" runat="server" 
              ControlToValidate="lstBrand" Display="None" ErrorMessage="Please select Brand information" 
              InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvBrand_ValidatorCalloutExtender" runat="Server" 
              CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvBrand" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblModel" runat="server" Text="Model No" />
          </td>
          <td>
            <asp:TextBox ID="txtModel" runat="server" 
              class="cssTextBox" CssClass="cssTextBoxMandatory" MaxLength="100" 
              Text='<%# Bind("Model") %>' Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvModel" runat="server" 
              ControlToValidate="txtModel" Display="None" 
              ErrorMessage="Please enter Model No information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvModel_ValidatorCalloutExtender" runat="Server" 
              CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvModel" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblSerial" runat="server" Text="Serial No" />
          </td>
          <td>
            <asp:TextBox ID="txtSerial" runat="server" 
              class="cssTextBox" MaxLength="50" Text='<%# Bind("Serial_Number") %>' 
              Width="200px" />
            &nbsp;</td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblProvider" runat="server" Text="Provider" />
          </td>
          <td>
            <asp:HiddenField runat="server" ID="txtlstProvider" Value='<%# Bind("ItemMobileProvider_Code") %>' />
            <asp:DropDownList ID="lstProvider" runat="server" class="cssDropdownMandatory" 
              DataSourceID="dtsMobileProvider" DataTextField="Description" DataValueField="Code" 
              ondatabound="lst_DataBound" Width="200px" />
            <asp:RequiredFieldValidator ID="rfvProvider" runat="server" 
              ControlToValidate="lstProvider" Display="None" 
              ErrorMessage="Please select Provider information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvProvider_ValidatorCalloutExtender" runat="Server" 
              CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvProvider" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblStatus" runat="server" Text="Status" />
          </td>
          <td>
            <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdownMandatory" 
              DataSourceID="dtsItemStatus" DataTextField="Description" DataValueField="Code" 
              ondatabound="lst_DataBound" Width="200px" />
            &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
              ControlToValidate="lstStatus" Display="None" 
              ErrorMessage="Please select Status information" InitialValue="" />
            <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
              CloseImageUrl="~/images/icons/iconclose.gif" 
              HighlightCssClass="cssTextBoxError" TargetControlID="rfvStatus" 
              WarningIconImageUrl="~/images/icons/iconwarning.gif" Width="200px" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel">
            <asp:Label ID="lblRemark" runat="server" Text="Remark" />
          </td>
          <td>
            <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" Height="100px" 
              MaxLength="2000" Rows="4" Text='<%# Bind("Remark") %>' 
              TextMode="MultiLine" Width="400px" />
            <asp:RegularExpressionValidator ID="revRemark" runat="server" ErrorMessage="Please enter text not more than 2000 characters." Display= "None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />            
          </td>
        </tr>
      </table>

      <UserDefined:HandoverList runat="server" ID="ucHandover" /> 
                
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
  
</asp:Content>
