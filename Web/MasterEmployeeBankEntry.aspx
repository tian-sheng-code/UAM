<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterEmployeeBankEntry.aspx.vb" Inherits="MasterEmployeeBankEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- main data --%>
    <asp:ObjectDataSource ID="dtsMaster" runat="server"
        DataObjectTypeName="Employee" TypeName="EmployeeManager"
        SelectMethod="GetMasterEmployeeBank"
        UpdateMethod="UpdateMasterEmployeeBank">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrBankCode" QueryStringField="bank" Type="String" />
            <asp:QueryStringParameter Name="rStrBranchCode" QueryStringField="branch" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ValidationSummary runat="server" Visible="false" />
    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" style="width:100%;">


        <%-- edit item template --%>
        <EditItemTemplate>

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButton" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false" />
                    <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew" Style="display: none" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" class="cssButton" CausesValidation="false" Style="display: none" />
                    <asp:Button ID="btnAddNew" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNew_Click" CausesValidation="false" Style="display: none" />
                    <asp:Button ID="btnAudit" runat="server" Text="Audit" class="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none" />
                    <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" class="cssButton" Style="display: none" />
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnClose_Click" />
                </div>

            </div>


            <div class="buttons">

                <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
                <asp:HiddenField ID="txtSaveNew" runat="server" />
                <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
                <asp:HiddenField ID="txtBankCode" runat="server" Value='<%# Bind("Bank_Account_BankCode") %>' />
                <asp:HiddenField ID="txtBranchCode" runat="server" Value='<%# Bind("Bank_Account_BranchCode") %>' />



            </div>

            <br />
            <br />

            <table style="width: 100%;">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="max-width:150px;">
                        <asp:Label ID="lblBankName" runat="server" Text="Bank Name" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtBankName" runat="server" Text='<%# Bind("Bank_Account_BankName")%>'
                            Style="width: 100%; max-width: 300px;" MaxLength="200" class="cssTextBoxMandatory" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvDescription" runat="server"
                            ControlToValidate="txtBankName" Display="None"
                            ErrorMessage="Please enter Bank Name" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="max-width:150px;">
                        <asp:Label ID="lblACHBankCode" runat="server" Text="ACH Bank Code" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:TextBox ID="txtACHBankCode" runat="server" Text='<%# Bind("Bank_Account_ACHBankCode")%>'
                            Style="width: 100%; max-width: 300px;" MaxLength="50" class="cssTextBoxMandatory" />
                        &nbsp;<asp:RequiredFieldValidator ID="rfvACHBankCode" runat="server"
                            ControlToValidate="txtACHBankCode" Display="None"
                            ErrorMessage="Please enter ACH Bank Code" InitialValue="" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceACHBankCode" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr> 

            </table>
            <br />
            <%-- Detail --%>
            <table width="100%">
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="max-width:150px;">
                        <asp:Label runat="server" ID="lblDetail" Style="font-weight: bold"
                            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.BranchList, "Bank Branch Details")%>' />
                    </td>
                    <td class="col-12 col-md-9">
                        <asp:Button runat="server" CssClass="cssButtonSemiLong" Style="margin-bottom: 5px" ID="btnDetailAddNew"
                            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNewBranchDetails, "Add New Branch") %>'
                            OnClick="btnDetailAddNew_Click" CausesValidation="false" />
                    </td>
                </tr>
                <tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel" style="max-width:150px;">

                    </td>
                    <td class="col-12 col-md-9">
                        <UserDefined:CustomGridview ID="gvwDetail"
                            runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            PageSize="10"
                            AllowSorting="false"
                            EmptyDataText="There is no record found"
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                            RowStyle-VerticalAlign="Top">
                            <Columns>

                                <asp:TemplateField HeaderText="Code" SortExpression="ACHBranch_Code" ItemStyle-Height="25px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblACHBranchCode" runat="server" Text='<%# Bind("ACHBranch_Code") %>' />
                                        <asp:TextBox ID="txtACHBranchCode" runat="server" Text='<%# Bind("ACHBranch_Code") %>' Width="100px" class="cssTextBoxMandatory" MaxLength="10" />
                                        <%-- Description Validation --%>
                                        <asp:RequiredFieldValidator ID="rfvACHBranchCode" runat="server" ControlToValidate="txtACHBranchCode" ErrorMessage="Please enter description" Display="None" Enabled="false" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceACHBranchCode" runat="Server" TargetControlID="rfvACHBranchCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Name" SortExpression="Branch_Name" ItemStyle-Height="25px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="lblBranchCodeDB" runat="server" Value='<%# Eval("BankBranch_New")%>' />
                                        <asp:HiddenField ID="lblBankCode" runat="server" Value='<%# Bind("Bank_Code")%>' />
                                        <asp:HiddenField ID="lblBranchCode" runat="server" Value='<%# Bind("Branch_Code")%>' />
                                        <asp:Label ID="lblBranchName" runat="server" Text='<%# Bind("Branch_Name") %>' />
                                        <asp:TextBox ID="txtBranchName" runat="server" Text='<%# Bind("Branch_Name") %>' Style="width: 100%;" class="cssTextBoxMandatory" MaxLength="200" />
                                        <%-- Description Validation --%>
                                        <asp:RequiredFieldValidator ID="rfvBranchName" runat="server" ControlToValidate="txtBranchName" ErrorMessage="Please enter description" Display="None" Enabled="false" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBranchName" runat="Server" TargetControlID="rfvBranchName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Bank" SortExpression="Swift_Code" ItemStyle-Height="25px" ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSwiftCode" runat="server" Text='<%# Bind("Swift_Code") %>' />
                                        <asp:TextBox ID="txtSwiftCode" runat="server" Text='<%# Bind("Swift_Code") %>' Style="width: 100%;" class="cssTextBoxMandatory" MaxLength="20" />
                                        <%-- Description Validation --%>
                                        <asp:RequiredFieldValidator ID="rfvSwiftCode" runat="server" ControlToValidate="txtSwiftCode" ErrorMessage="Please enter swift code" Display="None" Enabled="false" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceSwiftCode" runat="Server" TargetControlID="rfvSwiftCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Bind("BankBranch_StatusDesc") %>' Width="85px" />
                                        <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" Width="85px" DataValueField="Code" class="cssDropdownMandatory" SelectedValue='<%# Bind("BankBranch_Status") %>' />

                                        <asp:LinkButton ID="btnDeleteDetail" runat="server" Text="Delete" CommandName="Delete" OnClick="btnDeleteDetail_Click" CausesValidation="false" Font-Underline="true" ForeColor="Blue" Style="display: none" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </UserDefined:CustomGridview>


                    </td>
                </tr>
            </table>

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
                                <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Do you want to delete this record?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnDeleteOK" runat="server" Text="Delete" class="cssButton" CausesValidation="false" />
                                        <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>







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

    <script type="text/javascript">

        function ValidateEndDate(sender, args) {
            var txt1 = document.getElementById(sender.controltovalidate.replace("txtEnd", "txtStart"));
            var txt2 = document.getElementById(sender.controltovalidate);
            args.IsValid = (CompareDate(txt1.value, txt2.value) < 0);
        }

    </script>
</asp:Content>
