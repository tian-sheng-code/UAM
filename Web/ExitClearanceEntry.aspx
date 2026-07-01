<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ExitClearanceEntry.aspx.vb" Inherits="ExitClearanceEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<script runat="server">

</script>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update Employee --%>
    <asp:ObjectDataSource ID="dtsExitClearance" runat="server" DataObjectTypeName="ExitClearance" TypeName="ExitClearanceManager"
        SelectMethod="GetExitClearance">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrExitClearanceSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsExitClearanceRemarks" runat="server" SelectMethod="GetExitClearanceRemarks" DataObjectTypeName="ExitClearanceRemark" TypeName="ExitClearanceRemarkManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrExitClearanceSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsExitClearanceDetail" runat="server" SelectMethod="GetExitClearanceDetails" DataObjectTypeName="ExitClearanceDetail" TypeName="ExitClearanceDetailManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrExitClearanceSysNo" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrExitClearancehandlercode" DefaultValue="IMMSUP" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsCustomDropDownListCompany" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrItemCode" DefaultValue="CSBNKTOK" Type="String" />
            <asp:QueryStringParameter Name="rStrCustomCode" DefaultValue="COMPANY" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>

    <UserDefined:CustomFormView ID="frmExitClearance" runat="server" DataSourceID="dtsExitClearance" Style="width:100%;">

        <%-- edit item template --%>
        <EditItemTemplate>

            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
            <asp:HiddenField ID="txtExitClearanceSysNo" runat="server" Value='<%# Bind("ExitClearance_SysNo") %>' />
            <asp:HiddenField ID="txtExitClearanceStatus" runat="server" Value='<%# Bind("Status") %>' />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <%-- buttons --%>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockMode" runat="server" Text="Edit Mode" class="cssButtonMid" CommandArgument="View" OnClick="btnLockMode_Click" />
                    <asp:Button ID="btnPrint" runat="server" Text="Print Preview" OnClick="btnPrint_Click" class="cssButtonMid" CausesValidation="False" />
                    <asp:Button ID="btnClose" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click" class="cssButton" />

                </div>

            </div>


            <div style="padding: 10px; border: 1px solid #dce0e4; margin-bottom: 15px; box-shadow: 0 15px 12px -12px rgb(0 0 0 / 60%);">

                <div class="row">
                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" class="form-label" />
                        <asp:TextBox ID="txtEmployeeName" runat="server" Text='<%# Bind("Employee_Name") %>' MaxLength="100" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />

                    </div>

                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblLastDayofService" runat="server" Text="Physical Last Date" class="form-label" />

                        <asp:TextBox ID="txtLastDayofService" runat="server" Text='<%# Bind("LastPhysicalDay_Date") %>' MaxLength="100" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />

                    </div>
                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblCompany" runat="server" Text="Company" class="form-label" />

                        <asp:TextBox ID="txtCompanyName" runat="server" Text='<%# Bind("Company_Name") %>' MaxLength="100" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                    </div>

                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" class="form-label" />

                        <asp:TextBox ID="txtReportingToName" runat="server" Text='<%# Bind("ReportingTo_Name") %>' MaxLength="100" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                        <asp:HiddenField ID="txtReportingToID" runat="server" Value='<%# Bind("ReportingTo_ID") %>' />

                    </div>
                </div>
                <div class="row">
                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblEmployeeID" runat="server" Text="EmployeeID" class="form-label" />
                        <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' MaxLength="12" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                    </div>

                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblOfficialLastDate" runat="server" Text="Official Last Date" class="form-label" />

                        <asp:TextBox ID="txtOfficialLastDate" runat="server" Text='<%# Bind("LastOfficialday_Date")%>' MaxLength="100" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />

                    </div>

                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblDepartment" runat="server" Text="Department" class="form-label" />

                        <asp:TextBox ID="txtDepartmentName" runat="server" Text='<%# Bind("Department") %>' MaxLength="50" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />

                    </div>

                    <div class="col-12 col-md-3 col-sm-6">
                        <asp:Label ID="lblHOD" runat="server" Text="HOD" class="form-label" />

                        <asp:TextBox ID="txtHODName" runat="server" Text='<%# Bind("HOD_Name") %>' MaxLength="100" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                        <asp:HiddenField ID="txtHODID" runat="server" Value='<%# Bind("HOD_ID") %>' />

                    </div>
                </div>
            </div>
















            <UserDefined:CustomGridview ID="gvwExitClearanceRemark" runat="server"
                DataSourceID="dtsExitClearanceRemarks"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="ExitClearance_SysNo, ExitClearanceHandler_Code"
                AllowSorting="true"
                EmptyDataText="There is no record found"
                AutoGenerateColumns="false"
                CssClass="table table-bordered table-condensed"
                HeaderStyle-CssClass="cssGridViewHeader"
                RowStyle-CssClass="cssGridViewRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                OnDataBound="gvwExitClearanceRemark_RowDataBound" OnRowDataBound="gvwExitClearanceRemark_RowDataBound1">
                <Columns>
                    <asp:TemplateField HeaderText="Department" SortExpression="">
                        <ItemTemplate>
                            <asp:Label ID="lblDepartment" Text='<%# Eval("ExitClearanceHandler_Desc") %>' runat="server" Width="130px" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="" ControlStyle-Width="60px">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" Text='<%# Eval("Status_Desc") %>' runat="server" Width="60px" />
                            <br />
                            <asp:HyperLink ID="hlkPendingItem" runat="server" Font-Underline="true" ForeColor="Blue" />
                            <br />
                            <asp:HyperLink ID="hlkMassUserAccess" runat="server" Font-Underline="true" ForeColor="Blue" Visible="false" Target="_blank" />
                            <asp:HyperLink ID="hlkLockerList" runat="server" Font-Underline="true" ForeColor="Blue" Visible="false" Target="_blank" />
                            <asp:HiddenField ID="txtTotalPendingItems" Value='<%# Eval("TotalPendingItems") %>' runat="server" />
                            <asp:HiddenField ID="txtHandOverSysNo" Value='<%# Eval("HandOver_SysNo") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Check List" SortExpression="" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <UserDefined:CustomGridview ID="gvwExitClearanceDetail" runat="server"
                                BorderStyle="None"
                                CellPadding="0"
                                PagerSettings-Position="Top"
                                GridLines="None"
                                AllowPaging="False"
                                PageSize="10"
                                DataKeyNames="ExitClearance_SysNo, ExitClearanceChecklist_Code, ExitClearanceHandler_Code"
                                AllowSorting="true"
                                EmptyDataText=""
                                ShowHeader="false"
                                AutoGenerateColumns="false"
                                OnDataBound="gvwExitClearanceDetail_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Panel runat="server" ID="pnlExitClearanceDesc">
                                                <asp:CheckBox ID="chkRequest" runat="server" />
                                                <asp:Label ID="lblExitClearanceCheckListDesc" runat="server" Text='<%# Bind("ExitClearanceChecklist_Desc") %>' />
                                                <asp:Label ID="lblMandatory" runat="server" Text=' *' ForeColor="Red" Visible="false" />
                                            </asp:Panel>
                                            <asp:HiddenField ID="txtExitClearanceChecklistValue" runat="server" Value='<%# Bind("ExitClearanceChecklist_Value") %>' />
                                            <asp:HiddenField ID="txtExitClearanceChecklistCode" runat="server" Value='<%# Bind("ExitClearanceChecklist_Code") %>' />
                                            <asp:HiddenField ID="txtExitClearanceMandatory" runat="server" Value='<%# Bind("Mandatory") %>' />
                                            <asp:Panel runat="server" ID="pnlForwardEmail" enable="false" Visible="false">
                                                <asp:CheckBox ID="chkForwardedEmail" runat="server" />
                                                <asp:Label ID="lblForwardedEmail" runat="server" Width="150px" Text="Email to be forwarded to" />
                                                <asp:TextBox ID="txtForwardedEmail" runat="server" Text="" Width="400px" MaxLength="50" OnTextChanged="txtForwardedEmail_OnTextChanged" AutoPostBack="true" />
                                                <asp:Label ID="lblForwardedFrom" runat="server" Text="from" />
                                                <asp:TextBox ID="txtForwardedFrom" runat="server" Width="90px" MaxLength="11" Text="" class="cssTextBox input datetimepicker" OnTextChanged="txtForwardedFrom_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                                <ajaxToolkit:CalendarExtender ID="cexForwardedFrom" runat="server" PopupButtonID="imgCalForwardedFrom" TargetControlID="txtForwardedFrom" CssClass="cssCal" />
                                                <asp:Image ID="imgCalForwardedFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                                                <asp:CustomValidator ID="cvForwardedFrom" runat="server" ErrorMessage="Please enter Date in dd/mmm/yyyy format" OnServerValidate="cvForwardedFrom_OnServerValidate" Display="None" ControlToValidate="txtForwardedFrom" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedFrom" runat="Server" TargetControlID="cvForwardedFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:RequiredFieldValidator ID="rfvForwardedFrom" runat="server" ControlToValidate="txtForwardedFrom" ErrorMessage="Please enter Date" Display="none" Enabled="false" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedFromRequired" runat="Server" TargetControlID="rfvForwardedFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:CustomValidator ID="cvForwardedFrom2" runat="server" ErrorMessage="The Start Date of Email Forwarding Period must be earlier or same as End Date" OnServerValidate="cvForwardedFrom2_OnServerValidate" Display="None" ControlToValidate="txtForwardedFrom" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedFrom2" runat="Server" TargetControlID="cvForwardedFrom2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 


                                                <asp:Label ID="lblForwardedUntil" runat="server" Text="until" />
                                                <asp:TextBox ID="txtForwardedUntil" runat="server" Width="90px" MaxLength="11" Text="" class="cssTextBox input datetimepicker" OnTextChanged="txtForwardedUntil_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                                <%-- Active From Validation --%>
                                                <ajaxToolkit:CalendarExtender ID="cexForwardedUntil" runat="server" PopupButtonID="imgCalForwardedUntil" TargetControlID="txtForwardedUntil" CssClass="cssCal" />
                                                <asp:Image ID="imgCalForwardedUntil" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                                                <asp:CustomValidator ID="cvForwardedUntil" runat="server" ErrorMessage="Please enter Date in dd/mmm/yyyy format" OnServerValidate="cvForwardedUntil_OnServerValidate" Display="None" ControlToValidate="txtForwardedUntil" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedUntil" runat="Server" TargetControlID="cvForwardedUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:RequiredFieldValidator ID="rfvForwardedUntil" runat="server" ControlToValidate="txtForwardedUntil" ErrorMessage="Please enter Date" Display="none" Enabled="false" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedUntilRequired" runat="Server" TargetControlID="rfvForwardedUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:CustomValidator ID="cvForwardedUntil2" runat="server" ErrorMessage="Email only can be forwarded until 3 months of last official date" OnServerValidate="cvForwardedUntil2_OnServerValidate" Display="None" ControlToValidate="txtForwardedUntil" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedUntil2" runat="Server" TargetControlID="cvForwardedUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 

                                            </asp:Panel>

                                            <asp:Panel runat="server" ID="pnlForwardITEmail" enable="false" Visible="false">
                                                <asp:CheckBox ID="chkForwardedITEmail" runat="server" />
                                                <asp:Label ID="lblForwardedITEmail" runat="server" Width="270px" Text="Employee email address has been forwarded to" />
                                                <asp:TextBox ID="txtForwardedITEmail" runat="server" Text="" Width="400px" MaxLength="50" OnTextChanged="txtForwardedITEmail_OnTextChanged" AutoPostBack="true" />
                                                <asp:Label ID="lblForwardedITFrom" runat="server" Text="from" />
                                                <asp:TextBox ID="txtForwardedITFrom" runat="server" Width="90px" MaxLength="11" Text="" class="cssTextBox input datetimepicker" OnTextChanged="txtForwardedITFrom_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                                <ajaxToolkit:CalendarExtender ID="cexForwardedITFrom" runat="server" PopupButtonID="imgCalForwardedITFrom" TargetControlID="txtForwardedITFrom" CssClass="cssCal" />
                                                <asp:Image ID="imgCalForwardedITFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                                                <asp:CustomValidator ID="cvForwardedITFrom" runat="server" ErrorMessage="Please enter Date in dd/mmm/yyyy format" OnServerValidate="cvForwardedITFrom_OnServerValidate" Display="None" ControlToValidate="txtForwardedITFrom" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedITFrom" runat="Server" TargetControlID="cvForwardedITFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:RequiredFieldValidator ID="rfvForwardedITFrom" runat="server" ControlToValidate="txtForwardedITFrom" ErrorMessage="Please enter Date" Display="none" Enabled="false" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedITFromRequired" runat="Server" TargetControlID="rfvForwardedITFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:CustomValidator ID="cvForwardedITFrom2" runat="server" ErrorMessage="The Start Date of Email Forwarding Period must be earlier or same as End Date" OnServerValidate="cvForwardedITFrom2_OnServerValidate" Display="None" ControlToValidate="txtForwardedITFrom" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedITFrom2" runat="Server" TargetControlID="cvForwardedITFrom2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 


                                                <asp:Label ID="lblForwardedITUntil" runat="server" Text="until" />
                                                <asp:TextBox ID="txtForwardedITUntil" runat="server" Width="90px" MaxLength="11" Text="" class="cssTextBox input datetimepicker" OnTextChanged="txtForwardedUntil_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                                <%-- Active From Validation --%>
                                                <ajaxToolkit:CalendarExtender ID="cexForwardedITUntil" runat="server" PopupButtonID="imgCalForwardedITUntil" TargetControlID="txtForwardedITUntil" CssClass="cssCal" />
                                                <asp:Image ID="imgCalForwardedITUntil" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                                                <asp:CustomValidator ID="cvForwardedITUntil" runat="server" ErrorMessage="Please enter Date in dd/mmm/yyyy format" OnServerValidate="cvForwardedUntil_OnServerValidate" Display="None" ControlToValidate="txtForwardedITUntil" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardeITdUntil" runat="Server" TargetControlID="cvForwardedITUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:RequiredFieldValidator ID="rfvForwardedITUntil" runat="server" ControlToValidate="txtForwardedITUntil" ErrorMessage="Please enter Date" Display="none" Enabled="false" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedITUntilRequired" runat="Server" TargetControlID="rfvForwardedITUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                <asp:CustomValidator ID="cvForwardedITUntil2" runat="server" ErrorMessage="Email only can be forwarded until 3 months of last official date" OnServerValidate="cvForwardedUntil2_OnServerValidate" Display="None" ControlToValidate="txtForwardedITUntil" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceForwardedITUntil2" runat="Server" TargetControlID="cvForwardedITUntil2" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 

                                            </asp:Panel>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </UserDefined:CustomGridview>


                            <asp:Panel runat="server" ID="pnlReplacement" enable="false" Visible="false">
                                <asp:Label ID="lblReplacement" runat="server" Text="Replacement: " />
                                <asp:DropDownList ID="lstReplacement" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" Width="204px" class="cssDropdown" OnDataBound="lstReplacement_DropDownCode_DataBound" OnSelectedIndexChanged="lstReplacement_OnSelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvReplacement" runat="server" ControlToValidate="lstReplacement" ErrorMessage="Please enter Replacement" Display="none" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceReplacement" runat="Server" TargetControlID="rfvReplacement" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                <asp:HiddenField runat="server" ID="txtReplacement"></asp:HiddenField>
                            </asp:Panel>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark" Width="50px" />
                            <asp:TextBox ID="txtRemark" runat="server" Text='<%# Bind("Remark") %>' Width="300px" Height="50px" TextMode="MultiLine" />
                            <asp:Button ID="btnSetClear" runat="server" Text="SET AS CLEAR" CssClass="cssButton" Width="100px" Style="margin-top: 5px;" CommandArgument='<%# Bind("ExitClearanceHandler_Code")%>' OnCommand="btnSetClear_Command" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>
            <br />
            <asp:Label runat="server" ID="LblLegend" Text="*" ForeColor="Red" Visible="false" /><asp:Label runat="server" ID="LblLegend1" Text=" Mandatory" Visible="false" />

            <div style="text-align: right;">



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

            <asp:HiddenField ID="txtSaveExitClearanceHandlerCode" runat="server" />
            <asp:Button runat="server" ID="btnPopupSaveExitClearance" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeSaveExitClearance" runat="server" TargetControlID="btnPopupSaveExitClearance" PopupControlID="pnlSaveExitClearance" CancelControlID="btnSaveExitClearanceCancel" BackgroundCssClass="cssPopupModalBackground" />



            <asp:Panel ID="pnlSaveExitClearance" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="imgSaveExitClearanceIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblSaveExitClearanceTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litExitClearance" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ExitClearanceConfirmation, "Do you want to set as CLEAR ?")%>' />

                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnSaveExitClearanceOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButtonMid" OnClick="btnSaveExitClearanceOK_Click" />
                                        <asp:Button ID="btnSaveExitClearanceCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButtonMid" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

        </EditItemTemplate>

    </UserDefined:CustomFormView>

</asp:Content>



