<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="LockerMasterEntry.aspx.vb" Inherits="LockerMasterEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- main data --%>
    <asp:ObjectDataSource ID="dtsMaster" runat="server"
        DataObjectTypeName="Locker" TypeName="LockerManager"
        SelectMethod="GetLocker"
        DeleteMethod="DeleteLocker">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrLockerSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- status --%>
    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterListByParameter" TypeName="MasterManager">
        <SelectParameters>
            <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSLOCKERHEADSTATUS" Type="String" />

        </SelectParameters>
    </asp:ObjectDataSource>


    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" Style="width: 100%;">

        <%-- insert item template --%>
        <InsertItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />

            <%-- Module Title --%>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <%-- buttons --%>
            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSave" runat="server" CommandName="Insert" Text="Save" CssClass="cssButton" OnClick="btnSave_Click" />
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Insert" Text="Save & New" CssClass="cssButtonMid" CommandArgument="SaveNew" Style="display: none" />
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CssClass="cssButton" CausesValidation="False" OnClick="btnClose_Click" />


                </div>

            </div>


            <div class="row">
                <div class="col-sm-6 col-lg-3">
                    <asp:Label Width="250px" ID="lblFloor" runat="server" Text="Floor" CssClass="form-label" />
                    <asp:TextBox ID="txtFloor" runat="server" Text='<%# Bind("Floor") %>' CssClass="cssTextBoxMandatory form-control input" />
                    <asp:RequiredFieldValidator ID="rfvFloor" runat="server" ControlToValidate="txtFloor" ErrorMessage="Please Enter Floor Information" Display="None" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceFloor" runat="Server" TargetControlID="rfvFloor" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                </div>
                <div class="col-sm-6 col-lg-3">
                    <asp:Label Width="250px" ID="lblLocation" runat="server" Text="Location" CssClass="form-label" />
                    <asp:TextBox ID="txtLocation" runat="server" Text='<%# Bind("Location") %>' CssClass="cssTextBoxMandatory form-control input" />
                    <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" ErrorMessage="Please Enter Location Information" Display="None" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                </div>


            </div>
            <div class="row">
                <div class="col-12">
                    <asp:Label Width="250px" ID="lblDetails" runat="server" Text="Details" CssClass="form-label" />

                    <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
                        GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="false" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                        AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
                        RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        OnRowDataBound="gvwDetail_RowDataBound" RowStyle-VerticalAlign="Top">
                        <Columns>

                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="250">
                                <HeaderTemplate>
                                    <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Locker, "Locker")%>
                                </HeaderTemplate>
                                <ItemTemplate>

                                    <asp:TextBox runat="server" MaxLength="30" ID="txtLockerCode"
                                        Text='<%# Eval("Locker_Code") %>' CssClass="cssTextBoxMandatory form-control input" OnTextChanged="txtLockerCode_TextChanged" />
                                    <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvLockerCode" runat="server"
                                        ControlToValidate="txtLockerCode"
                                        ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.LockerCodeRequired, "Please enter Locker Code information") %>'
                                        Display="None" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceLockerCode" runat="Server" TargetControlID="rfvLockerCode"
                                        CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remark" SortExpression="Remark">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark") %>' class="cssTextBox form-control input" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnDeleteLocker" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteLocker_Click" CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </UserDefined:CustomGridview>

                    <asp:Button ID="btnAddNewLocker" runat="server" Text="Add New" OnClick="btnAddNewLocker_Click" CssClass="cssButtonMid" CausesValidation="False" />
                    <asp:Label ID="lblLockerValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                </div>
            </div>





        </InsertItemTemplate>

        <EditItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSysNo" runat="server" Value='<%# Bind("Locker_SysNo") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />

            <%-- Module Title --%>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <%-- buttons --%>
            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" CssClass="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" CausesValidation="false" />
                    <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" CssClass="cssButton" OnClick="btnSave_Click" />
                    <asp:Button ID="btnSaveNew" runat="server" CommandName="Update" Text="Save & New" CssClass="cssButtonMid" CommandArgument="SaveNew" Style="display: none" />
                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" CssClass="cssButton" CausesValidation="false" Style="display: none" />
                    <asp:Button ID="btnAddNew" runat="server" Text="Add New" CssClass="cssButton" OnClick="btnAddNew_Click" CausesValidation="false" />
                    <asp:Button ID="btnAudit" runat="server" Text="Audit" CssClass="cssButton" OnClick="btnAudit_Click" CausesValidation="false" Style="display: none" />
                    <asp:Button ID="btnPrint" runat="server" Style="display: none" Text="Print" OnClick="btnPrint_Click" CssClass="cssButton" />
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click" CssClass="cssButton" />


                </div>

            </div>


            <div class="row">
                <div class="col-sm-6 col-lg-3">

                    <asp:Label ID="lblFloor" runat="server" Text="Floor" CssClass="form-label" />
                    <asp:TextBox ID="txtFloor" runat="server" Text='<%# Bind("Floor") %>' CssClass="cssTextBoxMandatory form-control input" />
                    <asp:RequiredFieldValidator ID="rfvFloor" runat="server" ControlToValidate="txtFloor" ErrorMessage="Please Enter Floor Information" Display="None" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceFloor" runat="Server" TargetControlID="rfvFloor" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                </div>
                <div class="col-sm-6 col-lg-3">
                    <asp:Label ID="lblLocation" runat="server" Text="Location" CssClass="form-label" />

                    <asp:TextBox ID="txtLocation" runat="server" Text='<%# Bind("Location") %>' CssClass="cssTextBoxMandatory form-control input" />
                    <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" ErrorMessage="Please Enter Location Information" Display="None" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                </div>


            </div>
            <div class="row">
                <div class="col-12">
                    <asp:Label Width="250px" ID="lblDetails" runat="server" Text="Details" CssClass="form-label" />

                    <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
                        GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="false" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                        AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
                        RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        OnRowDataBound="gvwDetail_RowDataBound" RowStyle-VerticalAlign="Top">
                        <Columns>

                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="250">
                                <HeaderTemplate>
                                    <%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Locker, "Locker")%>
                                </HeaderTemplate>
                                <ItemTemplate>

                                    <asp:HiddenField runat="server" ID="lblLockerCode" Value='<%# Bind("Locker_SysNo") %>' />
                                    <asp:TextBox runat="server" MaxLength="30" ID="txtLockerCode"
                                        Text='<%# Eval("Locker_Code") %>' CssClass="cssTextBoxMandatory form-control input" OnTextChanged="txtLockerCode_TextChanged" />
                                    <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvLockerCode" runat="server"
                                        ControlToValidate="txtLockerCode"
                                        ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.LockerCodeRequired, "Please enter Locker Code information") %>'
                                        Display="None" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceLockerCode" runat="Server" TargetControlID="rfvLockerCode"
                                        CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    <asp:HiddenField runat="server" ID="txtLockerStatus" Value='<%# Bind("Status") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remark" SortExpression="Remark">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark") %>' class="cssTextBox form-control input" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnDeleteLocker" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteLocker_Click" CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </UserDefined:CustomGridview>

                    <asp:Button ID="btnAddNewLocker" runat="server" Text="Add New" OnClick="btnAddNewLocker_Click" CssClass="cssButtonMid" Visible="false" CausesValidation="False" />
                    <asp:Label ID="lblLockerValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
                </div>
            </div>





            <div style="text-align: right;">
                <br>
                <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
                --%>



                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDelete" runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" BackgroundCssClass="cssPopupModalBackground" />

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
                                            <asp:Button ID="btnDeleteOK" runat="server" Text="Delete" CssClass="cssButton" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" CssClass="cssButton" CausesValidation="false" />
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
