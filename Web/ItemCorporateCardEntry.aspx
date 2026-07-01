<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ItemCorporateCardEntry.aspx.vb" Inherits="ItemCorporateCardEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/HandoverList.ascx" TagName="HandoverList" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- main data --%>
    <asp:ObjectDataSource ID="dtsMaster" runat="server"
        DataObjectTypeName="ItemCorporateCard" TypeName="ItemCorporateCardManager"
        SelectMethod="GetItemCorporateCard"
        InsertMethod="InsertUpdateItemCorporateCard"
        UpdateMethod="InsertUpdateItemCorporateCard"
        DeleteMethod="DeleteItemCorporateCard">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- item status --%>
    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterListByParameter" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMCORPORATECARDHEADSTATUS" Type="String" />
            <asp:Parameter Name="rStrParameterField" DefaultValue="AllowUpdate" Type="String" />
            <asp:Parameter Name="rStrParameterValue" DefaultValue="Y" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- company --%>
    <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager"></asp:ObjectDataSource>
    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" style="width: 100%;">
        <%-- insert item template --%>
        <insertitemtemplate>
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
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
                    <asp:Button ID="btnClose"   runat="server" CommandName="Cancel"   Text="Close"      class="cssButton" CausesValidation="False"  OnClick="btnClose_Click" />
                </div>
            </div>
            <table style="width:100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblItem" runat="server" 
            Text="Item"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtItem" runat="server" Text='Mobile Phone' Style="width: 100%; max-width: 200px;" class="cssTextBoxReadOnly" ReadOnly="true" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCode" runat="server" Text="Code"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Item_Code") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="12" CssClass="cssTextBoxMandatory" />
                        <%-- Code Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCompany" runat="server" Text="Company"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6"><%-- Description Validation --%>
                        <asp:DropDownList ID="lstCompany" 
            runat="server" class="cssDropdownMandatory" 
            DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("OwnedCompany_Code") %>' Style="width: 100%; max-width: 200px;"/>
          &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
            ControlToValidate="lstCompany" Display="None" 
            ErrorMessage="Please select Company information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
            runat="Server" TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBank" runat="server" Text="Bank"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBank" runat="server" Text='<%# Bind("Bank") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvBank" runat="server" 
            ControlToValidate="txtBank" Display="None" 
            ErrorMessage="Please enter Bank information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" 
            runat="Server"  TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardNo" runat="server" Text="Card No"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCardNo" runat="server" Text='<%# Bind("Card_No") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
                        <asp:RequiredFieldValidator ID="rfvCardNo" runat="server" 
            ControlToValidate="txtCardNo" Display="None" 
            ErrorMessage="Please enter Card No information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardNo" 
            runat="Server" TargetControlID="rfvCardNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator ID="revCardNo" runat="server" 
            ControlToValidate="txtCardNo" Display="None" Enabled="false"
            ErrorMessage="Please enter valid Card No information" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardNo2" 
            runat="Server" TargetControlID="revCardNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardType" runat="server" Text="Card Type"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstCardType" runat="server" 
            Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" 
            ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Card_Type") %>'>
                            <asp:ListItem Value="Corporate Visa" Text="Corporate Visa" />
                            <asp:ListItem Value="Purchasing Card" Text="Purchasing Card" />
                            <asp:ListItem Value="Cab Charge" Text="Cab Charge" />
                        </asp:DropDownList>
                        <%-- Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCardType" runat="server" 
            ControlToValidate="lstCardType" ErrorMessage="Please select Card Type information" Display="None" 
            InitialValue=""/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardType" runat="Server" 
            TargetControlID="rfvCardType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblDisplayedName" runat="server" Text="Name Displayed in Card"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDisplayedName" runat="server" Text='<%# Bind("Displayed_Name") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvDisplayedName" runat="server" 
            ControlToValidate="txtDisplayedName" Display="None" 
            ErrorMessage="Please enter Name Displayed in Card information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDisplayedName" 
            runat="Server" TargetControlID="rfvDisplayedName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardHolderName" runat="server" Text="Card Holder Name"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCardHolderName" runat="server" Text='<%# Bind("CardHolder_Name") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCardHolderName" runat="server" 
            ControlToValidate="txtCardHolderName" Display="None" 
            ErrorMessage="Please enter Card Holder Name information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardHolderName" 
            runat="Server" TargetControlID="rfvCardHolderName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardIssuanceDate" runat="server" Text="Card Issuance Date"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtIssuedFromBankDate" runat="server" Text='<%# Bind("Issued_From_Bank_Date") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="50" 
            CssClass="cssTextBoxMandatory datetimepicker" />
                        <ajaxToolkit:CalendarExtender ID="cexIssuedFromBankDate" runat="server" PopupButtonID="ImgIssuedFromBankDate"
            TargetControlID="txtIssuedFromBankDate" CssClass="cssCal" 
            Format="dd-MMM-yyyy" />
                        <asp:Image ID="ImgIssuedFromBankDate" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvIssuedFromBankDate" runat="server" 
            ControlToValidate="txtIssuedFromBankDate" Display="None" 
            ErrorMessage="Please enter Issued From Bank Date information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" 
            runat="Server" TargetControlID="rfvIssuedFromBankDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblExpiryDate" runat="server" Text="Expiry Date"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtExpiryDate" runat="server" Text='<%# Bind("Expiry_Date_Display") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="50" 
            CssClass="cssTextBoxMandatory datetimepicker_mmyy" />
                        <ajaxToolkit:CalendarExtender ID="cexExpiryDate" runat="server" PopupButtonID="imgExpiryDate"
            TargetControlID="txtExpiryDate" CssClass="cssCal" 
            Format="MMM-yyyy" />
                        <asp:Image ID="imgExpiryDate" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvExpiryDate" runat="server" 
            ControlToValidate="txtExpiryDate" Display="None" 
            ErrorMessage="Please enter Expiry Date information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceExpiryDate" 
            runat="Server"  TargetControlID="rfvExpiryDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCreditLimit" runat="server" Text="Credit Limit"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCreditLimit" runat="server" Text='<%# Bind("Credit_Limit") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="15" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCreditLimit" runat="server" 
            ControlToValidate="txtCreditLimit" Display="None" 
            ErrorMessage="Please enter Credit Limit information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCreditLimit" 
            runat="Server"  TargetControlID="rfvCreditLimit" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:CompareValidator ID="cfvCreditLimit" runat="server" Operator="DataTypeCheck"
            ControlToValidate="txtCreditLimit" Display="None" Type="Currency" 
            ErrorMessage="Please enter currency value of Credit Limit information"  />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCreditLimit2" 
            runat="Server" TargetControlID="cfvCreditLimit" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RangeValidator ID="rgvCreditLimit" runat="server" Type="Currency" 
            ControlToValidate="txtCreditLimit" Display="None" MinimumValue="1" MaximumValue="9999999999" 
            ErrorMessage="Please enter valid amount of Credit Limit information"  />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" 
            runat="Server"  TargetControlID="rgvCreditLimit" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCurrency" runat="server" Text="Currency"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCurrency" runat="server" Text='<%# Bind("Currency") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="3" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCurrency" runat="server" 
            ControlToValidate="txtCurrency" Display="None" 
            ErrorMessage="Please enter Currency information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCurrency" 
            runat="Server" TargetControlID="rfvCurrency" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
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
            />
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemark" runat="server" Text="Remark" />
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" 
              MaxLength="2000" Text='<%# Bind("Remark") %>' 
              Style="width: 100%; max-width: 400px;" Height="100px" Rows="4" TextMode="MultiLine" />
                        <asp:RegularExpressionValidator ID="revRemark" runat="server" 
              ErrorMessage="Please enter text not more than 2000 characters." Display= "None" 
              ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" 
              TargetControlID="revRemark" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
            </table>
        </insertitemtemplate>
        <%-- edit item template --%>
        <edititemtemplate>
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSysNo"       runat="server" Value='<%# Bind("CorporateCard_SysNo") %>' />
            <asp:HiddenField ID="txtSaveNew"     runat="server" />
            <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>
            <div class="buttons" style="margin-bottom: 7px;">
                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View"  OnClick="btnLockMode_Click" CausesValidation="false" />
                    <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton"/>
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false"/>
                    <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButtonLong" OnClick="btnAddNew_Click" CausesValidation="false"/>
                    <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none"/>
                    <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton"/>
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close"  CausesValidation="False" OnClick="btnClose_Click"  class="cssButton" />
                </div>
            </div>
            <table runat="server" id="tblNoneEdit" style="width:100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblItem" runat="server" 
            Text="Item"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtItem" runat="server" Text='Mobile Phone' Style="width: 100%; max-width: 200px;" class="cssTextBoxReadOnly" ReadOnly="true" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCode" runat="server" Text="Code"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Item_Code") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="12" CssClass="cssTextBoxReadOnly" ReadOnly="true" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCompany" runat="server" Text="Company"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField runat="server" ID="txtlstCompany" Value='<%# Bind("OwnedCompany_Code") %>' />
                        <asp:DropDownList ID="lstCompany" 
            runat="server" class="cssDropdownMandatory" 
            DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" ondatabound="lst_DataBound" Style="width: 100%; max-width: 200px;" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server" 
            ControlToValidate="lstCompany" Display="None" 
            ErrorMessage="Please select Company information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender" 
            runat="Server"  TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblBank" runat="server" Text="Bank"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBank" runat="server" Text='<%# Bind("Bank") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvBank" runat="server" 
            ControlToValidate="txtBank" Display="None" 
            ErrorMessage="Please enter Bank information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" 
            runat="Server"  TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardNo" runat="server" Text="Card No"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCardNo" runat="server" Text='<%# Bind("Card_No") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
                        <asp:RequiredFieldValidator ID="rfvCardNo" runat="server" 
            ControlToValidate="txtCardNo" Display="None" 
            ErrorMessage="Please enter Card No information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardNo" 
            runat="Server" TargetControlID="rfvCardNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator ID="revCardNo" runat="server" 
            ControlToValidate="txtCardNo" Display="None" Enabled="false"
            ErrorMessage="Please enter valid Card No information" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardNo2" 
            runat="Server" TargetControlID="revCardNo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardType" runat="server" Text="Card Type"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstCardType" runat="server" 
            Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" 
            ondatabound="lst_DataBound" 
            SelectedValue='<%# Bind("Card_Type") %>'>
                            <asp:ListItem Value="Corporate Visa" Text="Corporate Visa" />
                            <asp:ListItem Value="Purchasing Card" Text="Purchasing Card" />
                            <asp:ListItem Value="Cab Charge" Text="Cab Charge" />
                        </asp:DropDownList>
                        <%-- Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCardType" runat="server" 
            ControlToValidate="lstCardType" ErrorMessage="Please select Card Type information" Display="None" 
            InitialValue=""/>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardType" runat="Server" 
            TargetControlID="rfvCardType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblDisplayedName" runat="server" Text="Name Displayed in Card"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDisplayedName" runat="server" Text='<%# Bind("Displayed_Name") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvDisplayedName" runat="server" 
            ControlToValidate="txtDisplayedName" Display="None" 
            ErrorMessage="Please enter Name Displayed in Card information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDisplayedName" 
            runat="Server" TargetControlID="rfvDisplayedName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardHolderName" runat="server" Text="Card Holder Name"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCardHolderName" runat="server" Text='<%# Bind("CardHolder_Name") %>' 
            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCardHolderName" runat="server" 
            ControlToValidate="txtCardHolderName" Display="None" 
            ErrorMessage="Please enter Card Holder Name information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCardHolderName" 
            runat="Server" TargetControlID="rfvCardHolderName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCurrency" runat="server" Text="Currency"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCurrency" runat="server" Text='<%# Bind("Currency") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="3" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCurrency" runat="server" 
            ControlToValidate="txtCurrency" Display="None" 
            ErrorMessage="Please enter Currency information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCurrency" 
            runat="Server" TargetControlID="rfvCurrency" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblStatus" runat="server" Text="Status"/>
                        <asp:HiddenField runat="server" ID="txtDisposalSourceCode" Value='<%# Bind("Disposal_Source_Code")%>' />
                        <asp:HiddenField runat="server" ID="txtDisposalDate" Value='<%# Bind("Disposal_Date")%>' />
                        <asp:HiddenField runat="server" ID="txtDisposalRemark" Value='<%# Bind("Disposal_Remark")%>' />
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
                        <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;"
            class="cssDropdownMandatory" ondatabound="lst_DataBound" 
            />
          &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
            ControlToValidate="lstStatus" Display="None" 
            ErrorMessage="Please select Status information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" 
            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
            </table>
            <table runat="server" id="tblEdit" style="width:100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCardIssuanceDate" runat="server" Text="Card Issuance Date"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtIssuedFromBankDate" runat="server" Text='<%# Bind("Issued_From_Bank_Date") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="50" 
            CssClass="cssTextBoxMandatory datetimepicker" />
                        <ajaxToolkit:CalendarExtender ID="cexIssuedFromBankDate" runat="server" PopupButtonID="ImgIssuedFromBankDate"
            TargetControlID="txtIssuedFromBankDate" CssClass="cssCal" 
            Format="dd-MMM-yyyy" />
                        <asp:Image ID="ImgIssuedFromBankDate" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvIssuedFromBankDate" runat="server" 
            ControlToValidate="txtIssuedFromBankDate" Display="None" 
            ErrorMessage="Please enter Issued From Bank Date information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" 
            runat="Server" TargetControlID="rfvIssuedFromBankDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblExpiryDate" runat="server" Text="Expiry Date"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtExpiryDate" runat="server" Text='<%# Bind("Expiry_Date_Display") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="50" 
            CssClass="cssTextBoxMandatory datetimepicker_mmyy" />
                        <ajaxToolkit:CalendarExtender ID="cexExpiryDate" runat="server" PopupButtonID="imgExpiryDate"
            TargetControlID="txtExpiryDate" CssClass="cssCal" 
            Format="MMM-yyyy" />
                        <asp:Image ID="imgExpiryDate" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvExpiryDate" runat="server" 
            ControlToValidate="txtExpiryDate" Display="None" 
            ErrorMessage="Please enter Expiry Date information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceExpiryDate" 
            runat="Server" TargetControlID="rfvExpiryDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:label ID="lblCreditLimit" runat="server" Text="Credit Limit"/>
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCreditLimit" runat="server" Text='<%# Bind("Credit_Limit") %>' 
            Style="width: 100%; max-width: 100px;" MaxLength="15" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          &nbsp;<asp:RequiredFieldValidator ID="rfvCreditLimit" runat="server" 
            ControlToValidate="txtCreditLimit" Display="None" 
            ErrorMessage="Please enter Credit Limit information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCreditLimit" 
            runat="Server" TargetControlID="rfvCreditLimit" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:CompareValidator ID="cfvCreditLimit" runat="server" Operator="DataTypeCheck"
            ControlToValidate="txtCreditLimit" Display="None" Type="Currency" 
            ErrorMessage="Please enter currency value of Credit Limit information"  />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCreditLimit2" 
            runat="Server" TargetControlID="cfvCreditLimit" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RangeValidator ID="rgvCreditLimit" runat="server" Type="Currency" 
            ControlToValidate="txtCreditLimit" Display="None" MinimumValue="1" MaximumValue="9999999999" 
            ErrorMessage="Please enter valid amount of Credit Limit information"  />
                        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" 
            runat="Server" TargetControlID="rgvCreditLimit" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemark" runat="server" Text="Remark" />
                    </td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" 
              MaxLength="2000" Text='<%# Bind("Remark") %>' 
              Style="width: 100%; max-width: 400px;" Height="100px" Rows="4" TextMode="MultiLine" />
                        <asp:RegularExpressionValidator ID="revRemark" runat="server" 
              ErrorMessage="Please enter text not more than 2000 characters." Display= "None" 
              ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" 
              TargetControlID="revRemark" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
            </table>
            <UserDefined:HandoverList runat="server" ID="ucHandover" />
            <div style="text-align:right;">
                <br><%-- 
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
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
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
        --%><%-- Session Expiration: Timer Start --%>
                <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
                        <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
                        <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Expiration: Timer End --%><%-- Session Extension: Timer Start --%>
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
