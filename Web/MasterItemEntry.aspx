<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterItemEntry.aspx.vb" Inherits="MasterItemEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- select, insert, delete, update master --%>
    <asp:ObjectDataSource ID="dtsMasterItem" runat="server" DataObjectTypeName="Item" TypeName="ItemManager"
        SelectMethod="GetItem"
        InsertMethod="InsertUpdateItem"
        UpdateMethod="InsertUpdateItem"
        DeleteMethod="DeleteItem">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- master status --%>
    <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Item Category --%>
    <asp:ObjectDataSource ID="dtsItemCategory" runat="server" SelectMethod="GetItemCategoriesForDropdown" TypeName="ItemManager"></asp:ObjectDataSource>

    <%-- select Item Approval Mgt --%>
    <asp:ObjectDataSource ID="dtsApprovalMgt" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMAPPROVALMGT" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Bank Token Company --%>
    <asp:ObjectDataSource ID="dtsCompany" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMCORPSECCOMPANY" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Bank Token Bank --%>
    <asp:ObjectDataSource ID="dtsBank" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMCORPSECBANK" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Bank Token Rights --%>
    <asp:ObjectDataSource ID="dtsRights" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMCORPSECTOKENRIGHT" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- select Cabinet Key Location --%>
    <asp:ObjectDataSource ID="dtsLocation" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMKEYLOCATION" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Cabinet Key Type --%>
    <asp:ObjectDataSource ID="dtsType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMKEYTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Cabinet Key Name --%>
    <asp:ObjectDataSource ID="dtsName" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMKEYNAME" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select system --%>
    <asp:ObjectDataSource ID="dtsMasterSystem" runat="server" SelectMethod="GetMasterSystemForDropdown" TypeName="SystemAccessManager"></asp:ObjectDataSource>



    <UserDefined:CustomFormView ID="frmItemEntry" runat="server" DataSourceID="dtsMasterItem" Style="width: 100%;">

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
                    <asp:Button ID="btnSaveMasterItem" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNewMasterItem" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnCloseMasterItem" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMasterItem_Click" class="cssButton" />

                </div>

            </div>


            <table style="width: 100%;">

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="250px" ID="lblItemCategory" runat="server" Text="Item Category" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstItemCategory" runat="server" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstItemCategory_DataBound" OnSelectedIndexChanged="lstItemCategory_SelectedIndexChanged" SelectedValue='<%# Bind("Category_Code") %>' AutoPostBack="True" />
                        <%-- Validation --%>
                        <asp:RequiredFieldValidator ID="rfvItemCategory" runat="server" ControlToValidate="lstItemCategory" ErrorMessage="Please select Item Category" Display="None" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceItemCategory" runat="Server" TargetControlID="rfvItemCategory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblCode" runat="server" Text="Code" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
                        <%-- Code Validation --%>
                        <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblDescription" runat="server" Text="Description" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Desc") %>' Width="450px" MaxLength="50" class="cssTextBox" />
                        <%-- Description Validation
            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />           --%>
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemarkExternal" runat="server" Text="Remark External" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemarkExternal" runat="server" Text='<%# Bind("Remark_External") %>' Width="450px" MaxLength="0" class="cssTextBox" />
                        <%-- Remark_External Validation
            <asp:RequiredFieldValidator ID="rfvRemark_External" runat="server" ControlToValidate="txtRemarkExternal" ErrorMessage="Please enter External Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_External" runat="Server" TargetControlID="rfvRemark_External" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   --%>        
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemarkInternal" runat="server" Text="Remark Internal" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemarkInternal" runat="server" Text='<%# Bind("Remark_Internal") %>' Width="450px" MaxLength="0" class="cssTextBox" />
                        <%-- Remark_Internal Validation 
            <asp:RequiredFieldValidator ID="rfvRemark_Internal" runat="server" ControlToValidate="txtRemarkInternal" ErrorMessage="Please enter Internal Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_Internal" runat="Server" TargetControlID="rfvRemark_Internal" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> --%>         
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblItemApprovalMgt" runat="server" Text="Item Approval Manager" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstItemApprovalMgt" runat="server" DataSourceID="dtsApprovalMgt" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown" OnDataBound="lstItemApprovalMgt_DataBound" SelectedValue='<%# Bind("ItemApprovalMgt_Code") %>' />
                        <%-- Validation
            <asp:RequiredFieldValidator ID="rfvItemApprovalMgt" runat="server" ControlToValidate="lstItemApprovalMgt" ErrorMessage="Please select Item Approval Manager" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemApprovalMgt" runat="Server" TargetControlID="rfvItemApprovalMgt" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> --%>
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblTotalQuantity" runat="server" Text="Total Quantity" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtTotalQuantity" runat="server" Text='<%# Bind("Total_Quantity") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
                        <%-- Sequence Validation  --%>
                        <asp:RequiredFieldValidator ID="rfvTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity" Display="none" />
                        <asp:RangeValidator ID="rvdTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="0" Type="Integer" Display="none" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity1" runat="Server" TargetControlID="rfvTotalQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity2" runat="Server" TargetControlID="rvdTotalQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSystem" runat="server" Text="System" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstSystem" runat="server" DataSourceID="dtsMasterSystem" DataTextField="System_Description" DataValueField="System_Code" Width="200px" class="cssDropdown" OnDataBound="lstSystem_DataBound" SelectedValue='<%# Bind("System_Code") %>' CssClass="cssDropdownReadOnly" Enabled="false" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblStatus" runat="server" Text="Status" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstStatusCode_DataBound" SelectedValue='<%# Bind("Status") %>' />
                        <%-- Validation --%>
                        <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatusCode" ErrorMessage="Please select Status" Display="None" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <asp:Panel ID="pnlNewCustomDown" runat="server" Visible="false">


                    <tr class="row trRow" style="padding-top: 10px; padding-bottom: 10px;">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblBankToken" runat="server" Text="Bank Token" Style="font-size: 20px;" />
                        </td>
                        <td class="col-12 col-md-4 col-sm-6"></td>
                    </tr>



                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label Width="250px" ID="lblCompany" runat="server" Text="Company" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsCompany" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstCompany_DataBound" SelectedValue='<%# Bind("ItemCustom_Company_Value") %>' OnSelectedIndexChanged="SetBankTokenDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="lstCompany" ErrorMessage="Please select Company" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceCompany" runat="Server" TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblBank" runat="server" Text="Bank" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstBank_DataBound" SelectedValue='<%# Bind("ItemCustom_Bank_Value") %>' OnSelectedIndexChanged="SetBankTokenDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRights" runat="server" Text="Rights" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstRights" runat="server" DataSourceID="dtsRights" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstRights_DataBound" SelectedValue='<%# Bind("ItemCustom_Rights_Value") %>' OnSelectedIndexChanged="SetBankTokenDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvRights" runat="server" ControlToValidate="lstRights" ErrorMessage="Please select Rights" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceRights" runat="Server" TargetControlID="rfvRights" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>


                </asp:Panel>

                <asp:Panel ID="pnlCustomCabKey" runat="server" Visible="false">

                    <tr class="row trRow" style="padding-top: 10px; padding-bottom: 10px;">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblCabinetKey" runat="server" Text="Key" Style="font-size: 20px;" />
                        </td>
                        <td class="col-12 col-md-4 col-sm-6"></td>
                    </tr>



                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblName" runat="server" Text="Name" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstName" runat="server" DataSourceID="dtsName" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstName_DataBound" SelectedValue='<%# Bind("ItemCustom_Name_Value") %>' OnSelectedIndexChanged="SetCabinetKeyDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="lstName" ErrorMessage="Please select Name" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceName" runat="Server" TargetControlID="rfvName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>

                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblType" runat="server" Text="Type" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstType" runat="server" DataSourceID="dtsType" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstType_DataBound" SelectedValue='<%# Bind("ItemCustom_Type_Value") %>' OnSelectedIndexChanged="SetCabinetKeyDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvType" runat="server" ControlToValidate="lstType" ErrorMessage="Please select Type" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceType" runat="Server" TargetControlID="rfvType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>

                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label Width="250px" ID="lblLocation" runat="server" Text="Location" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstLocation_DataBound" SelectedValue='<%# Bind("ItemCustom_Location_Value") %>' OnSelectedIndexChanged="SetCabinetKeyDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>

                </asp:Panel>
            </table>







        </InsertItemTemplate>

        <%-- edit item template --%>
        <EditItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtItemCategoryCode" runat="server" Value='<%# Bind("Category_Code") %>' />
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
                    <asp:Button ID="btnLockModeMasterItem" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockModeMasterItem_Click" CausesValidation="false" />
                    <asp:Button ID="btnSaveMasterItem" runat="server" CommandName="Update" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNewMasterItem" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" />
                    <asp:Button ID="btnDeleteMasterItem" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false" />
                    <asp:Button ID="btnAddNewMasterItem" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNewMasterItem_Click" />
                    <asp:Button ID="btnAttachmentAdd" runat="server" Text="Add/Edit Attachment" class="cssButtonLong" />
                    <asp:Button ID="btnAttachmentDelete" runat="server" Text="Delete Attachment" class="cssButtonSemiLong" />
                    <asp:Button ID="btnAuditMasterItem" runat="server" Text="Audit" class="cssButton" OnClick="btnAuditMasterItem_Click" Style="display: none" />
                    <asp:Button ID="btnPrintMasterItem" runat="server" Style="display: none" Text="Print" OnClick="btnPrintMasterItem_Click" class="cssButton" />
                    <asp:Button ID="btnCloseMasterItem" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMasterItem_Click" class="cssButton" />
                </div>

            </div>


            <table style="width: 100%;">

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="250px" ID="lblItemCategory" runat="server" Text="Item Category" /></td>

                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtItemCategory" runat="server" Text='<%# Bind("Category_Desc") %>' Width="200px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
                    <%--
          <td><asp:DropDownList ID="lstItemCategory" runat="server" ReadOnly="true" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownReadOnly" ondatabound="lstItemCategory_DataBound" OnSelectedIndexChanged="lstItemCategory_SelectedIndexChanged" SelectedValue='<%# Bind("Category_Code") %>' AutoPostBack="True" /></td>
                    --%>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblCode" runat="server" Text="Code" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblDescription" runat="server" Text="Description" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Desc") %>' Width="450px" MaxLength="50" class="cssTextBox" />
                        <%-- Description Validation 
            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />  --%>          
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemarkExternal" runat="server" Text="Remark External" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemarkExternal" runat="server" Text='<%# Bind("Remark_External") %>' Width="450px" MaxLength="0" class="cssTextBox" />
                        <%-- Remark_External Validation
            <asp:RequiredFieldValidator ID="rfvRemark_External" runat="server" ControlToValidate="txtRemarkExternal" ErrorMessage="Please enter External Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_External" runat="Server" TargetControlID="rfvRemark_External" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />    --%>       
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblRemarkInternal" runat="server" Text="Remark Internal" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtRemarkInternal" runat="server" Text='<%# Bind("Remark_Internal") %>' Width="450px" MaxLength="0" class="cssTextBox" />
                        <%-- Remark_Internal Validation 
            <asp:RequiredFieldValidator ID="rfvRemark_Internal" runat="server" ControlToValidate="txtRemarkInternal" ErrorMessage="Please enter Internal Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_Internal" runat="Server" TargetControlID="rfvRemark_Internal" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   --%>       
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblItemApprovalMgt" runat="server" Text="Item Approval Manager" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtItemApprovalMgt" runat="server" Value='<%# Bind("ItemApprovalMgt_Code") %>' OnValueChanged="txtItemApprovalMgt_OnValueChanged" />
                        <asp:DropDownList ID="lstItemApprovalMgt" runat="server" DataSourceID="dtsApprovalMgt" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown" OnDataBound="lstItemApprovalMgt_DataBound" OnSelectedIndexChanged="lstItemApprovalMgt_SelectedIndexChanged" AutoPostBack="true" />
                        <%-- Validation
            <asp:RequiredFieldValidator ID="rfvItemApprovalMgt" runat="server" ControlToValidate="lstItemApprovalMgt" ErrorMessage="Please select Item Approval Manager" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemApprovalMgt" runat="Server" TargetControlID="rfvItemApprovalMgt" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> --%>
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblTotalQuantity" runat="server" Text="Total Quantity" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtTotalQuantity" runat="server" Text='<%# Bind("Total_Quantity") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
                        <%-- Sequence Validation  --%>
                        <asp:RequiredFieldValidator ID="rfvTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity" Display="none" />
                        <asp:RangeValidator ID="rvdTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="0" Type="Integer" Display="none" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity1" runat="Server" TargetControlID="rfvTotalQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity2" runat="Server" TargetControlID="rvdTotalQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSystem" runat="server" Text="System" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtSystem" runat="server" Value='<%# Bind("System_Code") %>' OnValueChanged="txtSystem_OnValueChanged" />
                        <asp:DropDownList ID="lstSystem" runat="server" DataSourceID="dtsMasterSystem" DataTextField="System_Description" DataValueField="System_Code" Width="200px" class="cssDropdown" OnDataBound="lstSystem_DataBound" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblSequence" runat="server" Text="Sequence" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Sequence") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
                        <%-- Sequence Validation  --%>
                        <asp:RequiredFieldValidator ID="rfvSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence information" Display="none" />
                        <asp:RangeValidator ID="rvdSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence1" runat="Server" TargetControlID="rfvSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence2" runat="Server" TargetControlID="rvdSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblStatus" runat="server" Text="Status" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>' />
                        <%-- Validation  --%>
                        <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatusCode" ErrorMessage="Please select Status" Display="None" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label ID="lblItemAttachment" runat="server" Text="Attachment" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <%--  <asp:LinkButton ID="btnAttachmentView" runat="server" Text ="View"  css="link"> </asp:LinkButton> --%>
                        <%= ItemAttachmentPopupPage.GenerateFileAttachmentUrl(ItemAttachment)%>
                    </td>
                </tr>

                <asp:Panel ID="pnlCustomDown" runat="server" Visible="false">



                    <tr class="row trRow" style="padding-top: 10px; padding-bottom: 10px;">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblBankToken" runat="server" Text="Bank Token" Style="font-size: 20px;" />
                        </td>
                        <td class="col-12 col-md-4 col-sm-6"></td>
                    </tr>

                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label Width="250px" ID="lblCompany" runat="server" Text="Company" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:HiddenField ID="txtCompany" runat="server" Value='<%#Bind("ItemCustom_Company_Value") %>' OnValueChanged="txtCompany_OnValueChanged" />
                            <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsCompany" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstCompany_DataBound" OnSelectedIndexChanged="SetBankTokenDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="lstCompany" ErrorMessage="Please select Company" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceCompany" runat="Server" TargetControlID="rfvCompany" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblBank" runat="server" Text="Bank" /></td>
                        <td class="col-12 col-md-4 col-sm-6">

                            <asp:HiddenField ID="txtBank" runat="server" Value='<%#Bind("ItemCustom_Bank_Value") %>' OnValueChanged="txtBank_OnValueChanged" />
                            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstBank_DataBound" OnSelectedIndexChanged="SetBankTokenDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblRights" runat="server" Text="Rights" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:HiddenField ID="txtRights" runat="server" Value='<%#Bind("ItemCustom_Rights_Value") %>' OnValueChanged="txtRights_OnValueChanged" />
                            <asp:DropDownList ID="lstRights" runat="server" DataSourceID="dtsRights" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstRights_DataBound" OnSelectedIndexChanged="SetBankTokenDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvRights" runat="server" ControlToValidate="lstRights" ErrorMessage="Please select Rights" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceRights" runat="Server" TargetControlID="rfvRights" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>


                </asp:Panel>


                <asp:Panel ID="pnlCustomCabKey" runat="server" Visible="false">

                    <tr class="row trRow" style="padding-top: 10px; padding-bottom: 10px;">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblCabinetKey" runat="server" Text="Key" Style="font-size: 20px;" />
                        </td>
                        <td class="col-12 col-md-4 col-sm-6"></td>
                    </tr>

                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblName" runat="server" Text="Name" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:HiddenField ID="txtName" runat="server" Value='<%#Bind("ItemCustom_Name_Value") %>' OnValueChanged="txtName_OnValueChanged" />
                            <asp:DropDownList ID="lstName" runat="server" DataSourceID="dtsName" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstName_DataBound" OnSelectedIndexChanged="SetCabinetKeyDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="lstName" ErrorMessage="Please select Name" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceName" runat="Server" TargetControlID="rfvName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>

                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblType" runat="server" Text="Type" /></td>
                        <td class="col-12 col-md-4 col-sm-6">

                            <asp:HiddenField ID="txtType" runat="server" Value='<%#Bind("ItemCustom_Type_Value") %>' OnValueChanged="txtType_OnValueChanged" />
                            <asp:DropDownList ID="lstType" runat="server" DataSourceID="dtsType" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstType_DataBound" OnSelectedIndexChanged="SetCabinetKeyDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvType" runat="server" ControlToValidate="lstType" ErrorMessage="Please select Type" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceType" runat="Server" TargetControlID="rfvType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>

                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label Width="250px" ID="lblLocation" runat="server" Text="Location" /></td>
                        <td class="col-12 col-md-4 col-sm-6">
                            <asp:HiddenField ID="txtLocation" runat="server" Value='<%#Bind("ItemCustom_Location_Value") %>' OnValueChanged="txtLocation_OnValueChanged" />
                            <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstLocation_DataBound" OnSelectedIndexChanged="SetCabinetKeyDescription" AutoPostBack="true" />
                            <%-- Validation --%>
                            <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                    </tr>



                </asp:Panel>

            </table>




            <div>
                <br>
                <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
                --%>


                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMasterItem" DisplayModalPopupID="mpeDeleteMaster" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDeleteMaster" runat="server" TargetControlID="btnDeleteMasterItem" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />

                <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteMasterIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteMasterTitle" Text="Information" CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteMasterOK" runat="server" Text="Delete" class="cssButton" />
                                            <asp:Button ID="btnDeleteMasterCancel" runat="server" Text="Cancel" class="cssButton" />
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
