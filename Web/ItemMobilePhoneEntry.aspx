<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ItemMobilePhoneEntry.aspx.vb" Inherits="ItemMobilePhoneEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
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
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Description Validation --%>
    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterListByParameter" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPHONEHEADSTATUS" Type="String" />
            <asp:Parameter Name="rStrParameterField" DefaultValue="AllowUpdate" Type="String" />
            <asp:Parameter Name="rStrParameterValue" DefaultValue="Y" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- insert item template --%>
    <asp:ObjectDataSource ID="dtsMobilePhoneBrand" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERMOBILEPHONEBRAND" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Code Validation --%>
    <asp:ObjectDataSource ID="dtsMobileProvider" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="MASTERMOBILEPROVIDER" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Description Validation --%>
    <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager"></asp:ObjectDataSource>

    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" Style="width: 100%;">

        <%-- insert item template --%>
        <InsertItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />

            <%-- buttons --%>




            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
                </div>

            </div>



            <table>
                <tr>
                    <td class="cssLabel">
                        <asp:Label Width="180px" ID="lblItem" runat="server"
                            Text="Item" /></td>
                    <td>
                        <asp:TextBox ID="txtItem" runat="server" Text='Mobile Phone' Style="width: 100%; max-width: 200px;" class="cssTextBoxReadOnly" ReadOnly="true" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblCode" runat="server" Text="Code" /></td>
                    <td>
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Item_Code") %>'
                            Style="width: 100%; max-width: 200px;" MaxLength="12" CssClass="cssTextBoxMandatory" />
                        <%-- Code Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblCompany" runat="server" Text="Company" /></td>
                    <td>
                        <%-- Description Validation --%><asp:DropDownList ID="lstCompany"
                            runat="server" class="cssDropdown"
                            DataSourceID="dtsOrgStruct" DataTextField="Short_Name"
                            DataValueField="OrgStruct_Code" OnDataBound="lst_DataBound"
                            SelectedValue='<%# Bind("OwnedCompany_Code") %>' Style="width: 100%; max-width: 200px;" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server"
                            ControlToValidate="lstCompany" Display="None"
                            ErrorMessage="Please select Company information" InitialValue="" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender"
                            runat="Server" TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png"/>
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblIMEI" runat="server" Text="IMEI#" /></td>
                    <td>
                        <asp:TextBox ID="txtIMEI" runat="server" Text='<%# Bind("IMEI_Number") %>'
                            Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBox"
                            CssClass="cssTextBoxMandatory" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvIMEI" runat="server"
                            ControlToValidate="txtIMEI" Display="None"
                            ErrorMessage="Please enter IMEI# information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvIMEI_ValidatorCalloutExtender"
                            runat="Server" TargetControlID="rfvIMEI" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png"/>
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblPIN" runat="server" Text="PIN#" /></td>
                    <td>
                        <asp:TextBox ID="txtPIN" runat="server" Text='<%# Bind("PIN_Number") %>'
                            Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBox" />
                    </td>
                </tr>

                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblBrand" runat="server" Text="Brand" /></td>
                    <td>
                        <asp:DropDownList ID="lstBrand" runat="server"
                            DataSourceID="dtsMobilePhoneBrand" DataTextField="Description"
                            DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory"
                            OnDataBound="lst_DataBound"
                            SelectedValue='<%# Bind("Brand_Code") %>' />
                        <%-- Validation --%>
                        <asp:RequiredFieldValidator ID="rfvBrand" runat="server"
                            ControlToValidate="lstBrand" ErrorMessage="Please select Brand information" Display="None"
                            InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvBrand_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvBrand" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png"/>
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblModel" runat="server" Text="Model No" /></td>
                    <td>
                        <%-- Validation --%><asp:TextBox ID="txtModel" runat="server"
                            class="cssTextBox" CssClass="cssTextBoxMandatory" MaxLength="100"
                            Text='<%# Bind("Model") %>' Style="width: 100%; max-width: 200px;" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvModel" runat="server"
                            ControlToValidate="txtModel" ErrorMessage="Please enter Model No information"
                            Display="None" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvModel_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvModel" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSerial" runat="server" Text="Serial No" /></td>
                    <td>
                        <%-- Validation --%><asp:TextBox ID="txtSerial" runat="server"
                            class="cssTextBox" MaxLength="50" Text='<%# Bind("Serial_Number") %>'
                            Style="width: 100%; max-width: 200px;" />
                     </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblProvider" runat="server" Text="Provider" /></td>
                    <td>
                        <asp:DropDownList ID="lstProvider" runat="server" DataSourceID="dtsMobileProvider"
                            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;"
                            class="cssDropdownMandatory" OnDataBound="lst_DataBound"
                            SelectedValue='<%# Bind("ItemMobileProvider_Code") %>' />
                        <%-- Validation --%>
                        <asp:RequiredFieldValidator ID="rfvProvider" runat="server"
                            ControlToValidate="lstProvider" ErrorMessage="Please select Provider information"
                            Display="None" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvProvider_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvProvider" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="Label1" runat="server" Text="Default Location" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtDefaultLocation" runat="server" class="cssTextBoxMandatory"
                            MaxLength="1000" Text='<%# Bind("defaultLocation") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                            <asp:RequiredFieldValidator ID="rfvDefaultLocation" runat="server"
                            ControlToValidate="txtDefaultLocation" ErrorMessage="Please input DefaultLocation"
                            Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="rfvDefaultLocation_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvDefaultLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="Label2" runat="server" Text="Current Location" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtCurrLocation" runat="server" class="cssTextBox"
                            MaxLength="1000" Text='<%# Bind("Location") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                    </td>
                </tr>

                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblStatus" runat="server" Text="Status" /></td>
                    <td>
                        <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus"
                            DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;"
                            class="cssDropdownMandatory" OnDataBound="lst_DataBound"
                            SelectedValue='<%# Bind("Status") %>' />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server"
                            ControlToValidate="lstStatus" Display="None"
                            ErrorMessage="Please select Status information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblRemark" runat="server" Text="Remark" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox"
                            MaxLength="2000" Text='<%# Bind("Remark") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                        <asp:RegularExpressionValidator ID="revRemark" runat="server" ErrorMessage="Please enter text not more than 2000 characters." Display="None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr style="display:none;">
                    <td class="cssLabel">
                        <asp:Label ID="lblRemarkDispose" runat="server" Text="Disposal RefNo" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtRemarkDispose" runat="server" class="cssTextBox"
                            MaxLength="2000" Text='<%# Bind("Disposal_Remark") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                        <asp:RegularExpressionValidator ID="revRemarkDispose" runat="server" ErrorMessage="Please enter text not more than 2000 characters." Display="None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarkDispose" runat="Server" TargetControlID="revRemarkDispose" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

            </table>

        </InsertItemTemplate>

        <%-- edit item template --%>
        <EditItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSysNo" runat="server" Value='<%# Bind("MobilePhone_SysNo") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
            <%-- buttons --%>


            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false" />
                    <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false" />
                    <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButtonLong" OnClick="btnAddNew_Click" CausesValidation="false" />
                    <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none" />
                    <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" class="cssButton" />
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click" class="cssButton" />
                </div>

            </div>


            <table>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblItem" runat="server" Text="Item" Width="180px" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtItem" runat="server" class="cssTextBoxReadOnly"
                            ReadOnly="true" Text="Mobile Phone" Style="width: 100%; max-width: 200px;" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblCode" runat="server" Text="Code" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtCode" runat="server" CssClass="cssTextBoxReadOnly"
                            MaxLength="12" ReadOnly="True" Text='<%# Bind("Item_Code") %>' Style="width: 100%; max-width: 200px;" />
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
                            OnDataBound="lst_DataBound" Style="width: 100%; max-width: 200px;" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvCompany" runat="server"
                            ControlToValidate="lstCompany" Display="None"
                            ErrorMessage="Please select Company information" InitialValue="" Enabled="false" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvCompany_ValidatorCalloutExtender"
                            runat="Server"  TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblIMEI" runat="server" Text="IMEI#" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtIMEI" runat="server" class="cssTextBox"
                            CssClass="cssTextBoxMandatory" MaxLength="50" Text='<%# Bind("IMEI_Number") %>'
                            Style="width: 100%; max-width: 200px;" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvIMEI" runat="server"
                            ControlToValidate="txtIMEI" Display="None"
                            ErrorMessage="Please enter IMEI# information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvIMEI_ValidatorCalloutExtender"
                            runat="Server"  TargetControlID="rfvIMEI" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblPIN" runat="server" Text="PIN#" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtPIN" runat="server" class="cssTextBox" MaxLength="20"
                            Text='<%# Bind("PIN_Number") %>' Style="width: 100%; max-width: 200px;" />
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
                            DataValueField="Code" OnDataBound="lst_DataBound" Style="width: 100%; max-width: 200px;" />
                        <asp:RequiredFieldValidator ID="rfvBrand" runat="server"
                            ControlToValidate="lstBrand" Display="None" ErrorMessage="Please select Brand information"
                            InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvBrand_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvBrand" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblModel" runat="server" Text="Model No" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtModel" runat="server"
                            class="cssTextBox" CssClass="cssTextBoxMandatory" MaxLength="100"
                            Text='<%# Bind("Model") %>' Style="width: 100%; max-width: 200px;" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvModel" runat="server"
                            ControlToValidate="txtModel" Display="None"
                            ErrorMessage="Please enter Model No information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvModel_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvModel" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblSerial" runat="server" Text="Serial No" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtSerial" runat="server"
                            class="cssTextBox" MaxLength="50" Text='<%# Bind("Serial_Number") %>'
                            Style="width: 100%; max-width: 200px;" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblProvider" runat="server" Text="Provider" />
                    </td>
                    <td>
                        <asp:HiddenField runat="server" ID="txtlstProvider" Value='<%# Bind("ItemMobileProvider_Code") %>' />
                        <asp:DropDownList ID="lstProvider" runat="server" class="cssDropdownMandatory"
                            DataSourceID="dtsMobileProvider" DataTextField="Description" DataValueField="Code"
                            OnDataBound="lst_DataBound" Style="width: 100%; max-width: 200px;" />
                        <asp:RequiredFieldValidator ID="rfvProvider" runat="server"
                            ControlToValidate="lstProvider" Display="None"
                            ErrorMessage="Please select Provider information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvProvider_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvProvider" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
              <tr>
                    <td class="cssLabel">
                        <asp:Label ID="Label1" runat="server" Text="Default Location" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtDefaultLocation" runat="server" class="cssTextBoxMandatory"
                            MaxLength="1000" Text='<%# Bind("defaultLocation") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                            <asp:RequiredFieldValidator ID="rfvDefaultLocation" runat="server"
                            ControlToValidate="txtDefaultLocation" ErrorMessage="Please input DefaultLocation"
                            Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="rfvDefaultLocation_ValidatorCalloutExtender" runat="Server"
                            TargetControlID="rfvDefaultLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="Label2" runat="server" Text="Current Location" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtCurrLocation" runat="server" class="cssTextBox"
                            MaxLength="1000" Text='<%# Bind("Location") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblStatus" runat="server" Text="Status" />
                    </td>
                    <td>
                        <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
                        <asp:HiddenField runat="server" ID="txtDisposalSourceCode" Value='<%# Bind("Disposal_Source_Code")%>' />
                        <asp:HiddenField runat="server" ID="txtDisposalDate" Value='<%# Bind("Disposal_Date")%>' />
                        <asp:HiddenField runat="server" ID="txtDisposalRemark" Value='<%# Bind("Disposal_Remark")%>' />
                        <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdownMandatory"
                            DataSourceID="dtsItemStatus" DataTextField="Description" DataValueField="Code"
                            OnDataBound="lst_DataBound" Style="width: 100%; max-width: 200px;" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvStatus" runat="server"
                            ControlToValidate="lstStatus" Display="None"
                            ErrorMessage="Please select Status information" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server"
                             TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblRemark" runat="server" Text="Remark" />
                    </td>
                    <td>
                        <asp:HiddenField runat="server" ID="hdRemark" Value='<%# Bind("Remark")%>' />
                        <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" Height="100px"
                            MaxLength="2000" Rows="4" Text='<%# Bind("Remark") %>'
                            TextMode="MultiLine" Style="width: 100%;" />

                        <asp:RegularExpressionValidator ID="revRemark" runat="server" ErrorMessage="Please enter text not more than 2000 characters." Display="None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="revRemark" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel">
                        <asp:Label ID="lblRemarkDispose" runat="server" Text="Disposal RefNo" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtRemarkDispose" runat="server" class="cssTextBox"
                            MaxLength="2000" Text='<%# Bind("Disposal_Remark") %>'
                            Style="width: 100%;" Height="100px" Rows="4" TextMode="MultiLine" />
                        <asp:RegularExpressionValidator ID="revRemarkDispose" runat="server" ErrorMessage="Please enter text not more than 2000 characters." Display="None" ControlToValidate="txtRemark" ValidationExpression="^[\s\S]{0,2000}$" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarkDispose" runat="Server" TargetControlID="revRemarkDispose" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
            </table>

            <UserDefined:HandoverList runat="server" ID="ucHandover" />

            <div style="text-align: right;">
                <br>
                <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
                --%>



                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete"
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
                                    <asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DeleteConfirmation, "Do you want to delete this record?")%>' />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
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
                <asp:UpdatePanel runat="server" ID="udpTimerSessionExpiration" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" ID="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false" />
                        <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server" />
                        <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Expiration: Timer End --%>

                <%-- Session Extension: Timer Start --%>
                <asp:UpdatePanel runat="server" ID="udpTimerSessionExtension" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Timer runat="server" ID="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false" />
                        <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%-- Session Extension: Timer End --%>
            </div>

        </EditItemTemplate>

    </UserDefined:CustomFormView>

</asp:Content>
