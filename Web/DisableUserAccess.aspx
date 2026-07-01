<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="DisableUserAccess.aspx.vb" Inherits="DisableUserAccess" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select System Access --%>
    <asp:ObjectDataSource ID="dtsSystemAccess" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetSystemAccessS" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchUserID" Name="rStrUserID" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODUserList" TypeName="RCSManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtHiddenSystemCode" Name="rStrSystemCode" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsEmployeeHODList" runat="server" SelectMethod="GetHODList" TypeName="UserManager"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>
    <asp:UpdatePanel ID="udpSystemAccess" runat="server">
        <ContentTemplate>

            <%-- Module Title --%>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnUpdateConnStatus" runat="server" Text="User Account Status" OnClick="btnUpdateConnStatus_Click" class="cssButtonLong" CausesValidation="false" />
                    <asp:Button ID="btnPrintClearance" runat="server" Text="Print Clearance Report" OnClick="btnPrintClearance_Click" class="cssButtonLong" CausesValidation="false" />
                    <asp:Button ID="btnDisable" runat="server" Text="Disable Account(s)" OnClick="btnDisable_Click" class="cssButtonLong" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete Account(s)" OnClick="btnDelete_Click" class="cssButtonLong" Style="display: none" />
                </div>

            </div>

            <asp:HiddenField ID="txtHiddenSystemCode" runat="server" />
            <%-- search --%>

            <div class="accordion">
                <div class="card">
                    <div class="card-header" id="headingOne">
                        <h5 class="mb-0">
                            <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                                <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                            </button>

                        </h5>
                        <div class="btn_search_panel_wrap">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" Style="display: inline-block;" class="btn btn-accordion" />
                            <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                        </div>

                    </div>

                    <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                        <div class="card-body">

                            <div class="row">
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblSearchUserID" runat="server" Text="Employee ID" />

                                    <asp:TextBox ID="txtSearchUserID" runat="server" class="cssTextBoxMandatory form-control input" MaxLength="12" />
                                    <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtSearchUserID" ErrorMessage="Please enter Employee ID information" Display="None" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                </div>
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" />
                                    <asp:DropDownList ID="lstSearchEmployee" runat="server" class="cssDropdownMandatory form-control input" OnTextChanged="lstSearchEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lstSearchEmployee_DataBound" />

                                </div>


                            </div>


                        </div>
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" DefaultButton="btnSearch" Style="display: none;">
            </asp:Panel>

            <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
                TargetControlID="pnlSearch"
                CollapsedSize="0"
                ExpandedSize="0"
                Collapsed="false" ScrollContents="false"
                ExpandControlID="lblSearchPanel"
                CollapseControlID="lblSearchPanel"
                TextLabelID="lblSearchPanel"
                CollapsedText="Search Panel [+]"
                ExpandedText="Search Panel [-]"
                ExpandDirection="Vertical" />

            <div style="float: right; padding-bottom: 10px;">
                <asp:Label ID="lblWarning" runat="server" Text="" CssClass="cssLabelError" />
            </div>
            <div class="form-inline" style="float: right; padding-bottom: 10px;">
                <div class="form-group">
                    <asp:Label ID="lblEffectiveDate" runat="server" Text="Effective Date For Disable Account(s)" CssClass="form-label" Style="padding-right: 5px;" />

                    <asp:TextBox ID="txtEffectiveDate" runat="server" Width="120px" MaxLength="11" class="cssTextBox form-control input datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' autocomplete="off" />
                    <%-- Active From Validation --%>
                    <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal" />
                    <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                    <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE" Width="70px" class="cssTextBox cssTextBox form-control input" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                    <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                        Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                        CultureName="en-us" />
                    <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                        ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                        ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                        InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />

                </div>
            </div>


            <!-- Disable Account confirmation -->
            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDisable" runat="server" TargetControlID="btnDisable" DisplayModalPopupID="mpeDisable" />
            <ajaxToolkit:ModalPopupExtender ID="mpeDisable" runat="server" TargetControlID="btnDisable" PopupControlID="pnlDisable" OkControlID="btnDisableOK" CancelControlID="btnDisableCancel" BackgroundCssClass="cssPopupModalBackground" />


            <asp:Panel ID="pnlDisable" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="imgDisableIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblDisableTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litDisableConfirmation" Text="Do you want to disable selected account(s)?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnDisableOK" runat="server" Text="Disable" class="cssButton" />
                                        <asp:Button ID="btnDisableCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


            <!-- Delete Account confirmation -->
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
                                <asp:Literal runat="server" ID="litDeleteConfirmation" Text="Selected account(s) will be permanently deleted from the application. You won't be able to undo the changes. " />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnDeleteOK" runat="server" Text="Delete" class="cssButton" CausesValidation="true" />
                                        <asp:Button ID="btnDeleteCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <%-- grid --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdatePanel ID="udpSystemAccessGrid" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <UserDefined:CustomGridview ID="gvwSystemAccess" runat="server"
                DataSourceID="dtsSystemAccess"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="False"
                PageSize="10"
                DataKeyNames="System_Code"
                AllowSorting="true"
                EmptyDataText="There is no record found"
                AutoGenerateColumns="false"
                CssClass="table table-bordered table-condensed table-hover"
                HeaderStyle-CssClass="cssGridViewHeader"
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                <Columns>
                    <asp:TemplateField HeaderText="User ID" SortExpression="User_ID_Value" ItemStyle-Width="180px">
                        <ItemTemplate>
                            <asp:Label ID="lblUserID" runat="server" Text='<%# Bind("User_ID_Value") %>' />
                            <asp:HiddenField ID="txtUserID" runat="server" Value='<%# Bind("User_ID_Value") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description">
                        <ItemTemplate>
                            <asp:Label ID="lblSystemDesc" runat="server" Text='<%# Bind("System_Description") %>' />
                            <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Bind("System_Code") %>' />
                            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
                            <asp:HiddenField ID="txtUserType" runat="server" Value='<%# Bind("User_Type") %>' />
                             <asp:HiddenField ID="HdExternalUserStatus" runat="server" Value='<%# Bind("ExternalUserStatus") %>' />
                             <asp:HiddenField ID="HdSourceUserStatus" runat="server" Value='<%# Bind("SourceUserStatus") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Company" SortExpression="System_CompanyName">
                        <ItemTemplate>
                            <asp:Label ID="lblSystemCompany" runat="server" Text='<%# Bind("System_CompanyName") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Conn Status" ItemStyle-Width="130px">
                        <ItemTemplate>
                            <asp:Label ID="lblConnStatus" runat="server" Text='<%# Bind("Conn_Status") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkSelectAll" runat="server" Width="20px" OnCheckedChanged="chkSelectAll_CheckedChanged" AutoPostBack="true" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkDefaultValue" runat="server" Width="20px" OnCheckedChanged="chkDefaultValue_CheckedChanged" AutoPostBack="true" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!-- Print popup confirmation -->
    <asp:Button runat="server" ID="btnPrintReportPopupHidden" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpePrintReport" runat="server" TargetControlID="btnPrintReportPopupHidden" PopupControlID="pnlPrintReport" CancelControlID="btnPrintReportHidden" BackgroundCssClass="cssPopupModalBackground" />


    <asp:Panel ID="pnlPrintReport" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
        <div class="modal-content rounded-0">
            <div class="modal-body p-4 px-5">
                <div class="main-content text-center">
                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                    </a>
                    <div class="warp-icon mb-4">
                        <asp:Image runat="server" Height="36" ID="imgResetPasswordIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                    </div>
                    <div>
                        <asp:Label runat="server" ID="lblPrintReportTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                        <asp:Literal runat="server" ID="litPrintReportConfirmation" Text="Do you want to print Employee Access Rights Clearance report for this user?" />
                        <div class="d-flex modal-btn-panel">
                            <div class="mx-auto">
                                <asp:Button ID="btnPrintReportOK" runat="server" Text="OK" class="cssButton" OnClick="btnPrintReportOK_Click" />
                                <asp:Button ID="btnPrintReportCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnPrintReportCancel_Click" />
                                <asp:Button ID="btnPrintReportHidden" runat="server" Text="Cancel" class="cssButton" Style="display: none" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- Print popup confirmation -->
    <asp:Button runat="server" ID="btnPrintClearancePopupHidden" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpePrintClearance" runat="server" TargetControlID="btnPrintClearancePopupHidden" PopupControlID="pnlPrintClearance" CancelControlID="btnPrintClearanceCancel" BackgroundCssClass="cssPopupModalBackground" />


    <asp:Panel ID="pnlPrintClearance" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
        <div class="modal-content rounded-0">
            <div class="modal-body p-4 px-5">
                <div class="main-content text-center">
                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                    </a>
                    <div class="warp-icon mb-4">
                        <asp:Image runat="server" Height="36" ID="imgIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                    </div>
                    <div>
                        <asp:Label runat="server" ID="lblPrintClearanceTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                        <asp:Literal runat="server" ID="litPrintClearanceConfirmation" Text="Do you want to print Employee Access Rights Clearance report for this user?" />

                        <div class="d-flex modal-btn-panel">
                            <div class="mx-auto">
                                <asp:Button ID="btnPrintClearanceOK" runat="server" Text="OK" class="cssButton" OnClick="btnPrintClearanceOK_Click" />
                                <asp:Button ID="btnPrintClearanceCancel" runat="server" Text="Cancel" class="cssButton" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- RCS HOD replacement confirmation -->
    <asp:Button runat="server" ID="btnRefreshHODList" Style="display: none" />
    <asp:Button runat="server" ID="btnHODReplacementPopupHidden" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeHODReplacement" runat="server" TargetControlID="btnHODReplacementPopupHidden" PopupControlID="pnlHODReplacement" CancelControlID="btnHODReplacementCancel" BackgroundCssClass="cssPopupModalBackground" />


    <asp:Panel ID="pnlHODReplacement" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
        <asp:UpdatePanel ID="udpHODReplacement" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Label ID="lblHODReplacementTitle" runat="server" CssClass="modal-title" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' />
                        <div class="modal-icon-wrap">
                            <asp:Image runat="server" ID="imgHODReplacement" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </div>

                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid">
                            <asp:HiddenField ID="txtRCSHODReplacementList" runat="server" />
                            <asp:HiddenField ID="txtRCSSystemList" runat="server" />
                            <asp:HiddenField ID="txtRCSHODReplacement" runat="server" />

                            <center>
                                <asp:Literal runat="server" ID="litHODInfo" Text="Deactivate User" />
                                <br />
                                <center>
                                    <asp:Literal runat="server" ID="litHODReplacementConfirmation" Text="Head of Department (Replacement)      " />
                                    <asp:DropDownList ID="lstHODReplacement" runat="server" DataSourceID="dtsHODList" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" OnDataBound="lstHODReplacement_DropDownCode_DataBound">
                                    </asp:DropDownList>
                                </center>
                            </center>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="mx-auto">
                            <asp:Button ID="btnHODReplacementOK" runat="server" Text="OK" class="cssButton" OnClick="btnHODReplacementOK_Click" />
                            <asp:Button ID="btnHODReplacementCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnHODReplacementCancel_Click" />
                        </div>
                    </div>

                </div>

            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefreshHODList" />
            </Triggers>
        </asp:UpdatePanel>



    </asp:Panel>

    <!-- Employee ReportingTo and HOD replacement confirmation -->
    <asp:Button runat="server" ID="btnRefreshReplacementList" Style="display: none" />
    <asp:Button runat="server" ID="btnEmployeeReplacementPopupHidden" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeEmployeeReplacement" runat="server" TargetControlID="btnEmployeeReplacementPopupHidden" PopupControlID="pnlEmployeeReplacement" CancelControlID="btnEmployeeReplacementCancel" BackgroundCssClass="cssPopupModalBackground" />


    <asp:Panel ID="pnlEmployeeReplacement" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
        <asp:UpdatePanel ID="udpEmployeeReplacement" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Label ID="lblEmployeeReplacementTitle" Text="Confirmation" runat="server" CssClass="modal-title" />
                        <div class="modal-icon-wrap">
                            <asp:Image runat="server" ID="imgEmployeeReplacement" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </div>

                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid">

                            <asp:Panel ID="pnlEmployeeHODReplacement" runat="server">
                                <center>
                                    <table>
                                        <tr>
                                            <td style="width: 300px">
                                                <asp:Literal runat="server" ID="litEmployeeHODInfo" Text="Head of Department (Replacement) :" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="lstEmployeeHODReplacement" runat="server" DataSourceID="dtsEmployeeHODList" DataTextField="UserNameAndID" DataValueField="User_ID" Width="204px" class="cssDropdown" OnDataBound="lstEmployeeHODReplacement_DropDownCode_DataBound">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </center>
                            </asp:Panel>
                            <asp:Panel ID="pnlEmployeeReportingToReplacement" runat="server">
                                <center>
                                    <table>
                                        <tr>
                                            <td style="width: 300px">
                                                <asp:Literal runat="server" ID="litEmployeeReportingToInfo" Text="Supervisor (Replacement)       :" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="lstEmployeeReportingToReplacement" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" Width="204px" class="cssDropdown" OnDataBound="lstEmployeeReportingToReplacement_DropDownCode_DataBound">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </center>
                            </asp:Panel>

                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="mx-auto">
                            <asp:Button ID="btnEmployeeReplacementOK" runat="server" Text="OK" class="cssButton" OnClick="btnEmployeeReplacementOK_Click" />
                            <asp:Button ID="btnEmployeeReplacementCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnEmployeeReplacementCancel_Click" />
                        </div>
                    </div>

                </div>

            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefreshReplacementList" />
            </Triggers>
        </asp:UpdatePanel>




    </asp:Panel>


    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpSystemAccess">
        <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="udpSystemAccessGrid">
        <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
</asp:Content>

