<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="EmployeeBankBrowse.aspx.vb" Inherits="EmployeeBankBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Employee --%>
    <asp:ObjectDataSource ID="dtsEmployees" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployees" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtEmpID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtEmpName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtPseudoID" Name="rStrPseudoID" Type="String" />
            <asp:ControlParameter ControlID="lstSearchBankAcctStatus" Name="rStrBankAccountStatus" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchJoinedDateFrom" Name="rStrJoinedDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchJoinedDateTo" Name="rStrJoinedDateTo" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchBankName" Name="rStrBankAccountName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchBranchName" Name="rStrBankAccountBranch" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsEmployeeListStatus" runat="server" SelectMethod="GetSYS_EmployeeHeadStatusList" TypeName="EmployeeManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetSupervisorList" TypeName="UserManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODList" TypeName="UserManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsPositionTypeList" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSPOSITIONTYPE" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>






    <asp:HiddenField ID="txtSourceTable" runat="server" />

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
                    <asp:Button ID="btnSearchEmployee" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchEmployee_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmpID" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtEmpID" runat="server" class="form-control input cssTextBox" MaxLength="12" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmpName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtEmpName" runat="server" class="form-control input cssTextBox" MaxLength="100" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Employee Status" />
                            <%--<asp:TextBox ID="txtOrgStructShortName" runat="server" class="cssTextBox"  MaxLength="0" />--%>
                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" class="form-control input cssDropdown" OnDataBound="Dropdown_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDepartmentName" runat="server" Text="Department Name" />
                            <asp:DropDownList ID="lstSearchDepartment" runat="server" class="form-control input" OnDataBound="Dropdown_DataBound" />
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblJoinedDateFrom" runat="server" Text="Joined Date From" />

                            <asp:TextBox ID="txtSearchJoinedDateFrom" runat="server" class="form-control input datetimepicker" MaxLength="11" autocomplete="off" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateFrom" runat="server" PopupButtonID="imgCalendarImage4" TargetControlID="txtSearchJoinedDateFrom" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImage4" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                            <asp:CustomValidator ID="cvSearchJoinedDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchJoinedDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchJoinedDateFrom" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateFrom3" runat="Server" TargetControlID="cvSearchJoinedDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblJoinedDateTo" runat="server" Text="Joined Date To" />

                            <asp:TextBox ID="txtSearchJoinedDateTo" runat="server" class="cssTextBox datetimepicker form-control datetimepicker" MaxLength="11" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateTo" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtSearchJoinedDateTo" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                            <asp:CustomValidator ID="cvSearchJoinedDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchJoinedDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchJoinedDateTo" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateTo3" runat="Server" TargetControlID="cvSearchJoinedDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchBranchName" runat="server" Text="Branch Name" />

                            <asp:TextBox ID="txtSearchBranchName" runat="server" class="cssTextBox form-control input" MaxLength="100" />
                            <asp:TextBox ID="txtPseudoID" runat="server" class="cssTextBox form-control input" MaxLength="12" Style="display: none" />

                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchBankName" runat="server" Text="Bank Name" />

                            <asp:TextBox ID="txtSearchBankName" runat="server" class="cssTextBox form-control input" MaxLength="100" />
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchBankAcctStatus" runat="server" Text="Bank Account Status" />

                            <asp:DropDownList ID="lstSearchBankAcctStatus" AppendDataBoundItems="true" class="form-control input cssDropdown" runat="server">
                                <asp:ListItem Text="All" Value="" />
                                <asp:ListItem Text="Pending Confirmation" Value="P" />
                                <asp:ListItem Text="Confirmed" Value="C" />
                                <asp:ListItem Text="Rejected" Value="R" Selected />
                            </asp:DropDownList>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>


    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" ScrollBars="None" Style="display: none;">
        <div class="cssSearchPanelDiv">
            <table class="cssSearchPanelTitle">
            </table>

        </div>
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


    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewEmployee" runat="server" Text="Add New" OnClick="btnAddNewEmployee_Click" class="cssButton" Visible="false" />
            <asp:Button ID="btnMassUpdate" runat="server" Text="Mass Update" class="cssButtonMid" Visible="false" />
            <asp:Button ID="btnPrint" runat="server" Text="Print Preview" OnClick="btnPrint_Click" class="cssButtonMid" Visible="false" />
            <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" OnClick="btnExportToExcel_Click" class="cssButtonMid" />
        </div>

    </div>


    <%-- grid --%>
    <asp:UpdatePanel ID="udpEmployee" runat="server">
        <ContentTemplate>
            <div id="divMain">
                <UserDefined:CustomGridview ID="gvwEmployee" runat="server"
                    DataSourceID="dtsEmployees"
                    CellPadding="4"
                    PagerSettings-Position="Top"
                    GridLines="Both"
                    AllowPaging="True"
                    PageSize="10"
                    DataKeyNames="Employee_ID"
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

                        <asp:TemplateField HeaderText="Employee ID" SortExpression="Employee_ID">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("Employee_ID")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Employee Name" SortExpression="Employee_Name">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("Employee_Name")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Joined Date" SortExpression="Joined_Date">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("Joined_Date")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Employee Status" SortExpression="Status_Desc">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("Status_Desc")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="BankAccount Status" SortExpression="BankAccount_Status">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("BankAccount_Status_Desc")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Bank Name" SortExpression="Bank_Account_BankName">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("Bank_Account_BankName") + " (" + Eval("Bank_Account_BankCode") + ")"%>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Branch Name" SortExpression="Bank_Account_BranchName">
                            <ItemTemplate>
                                <asp:HyperLink runat="server" Target="_self" NavigateUrl='<%# String.Format("~/EmployeeEntry.aspx?id={0}&review={1}&navigate=EmployeeBankBrowse", Eval("Employee_ID"), IIf(Request.QueryString("review") Is Nothing, "0", Request.QueryString("review")))%>' Text='<%# Eval("Bank_Account_BranchName") + " (" + Eval("Bank_Account_BranchCode") + ")" %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </UserDefined:CustomGridview>



            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchEmployee" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- Mass Update Popup   --%>
    <ajaxToolkit:ModalPopupExtender ID="mpeMassUpdateData" runat="server" TargetControlID="btnMassUpdate" PopupControlID="pnlMassUpdateData" CancelControlID="btnMassUpdateCancel" BackgroundCssClass="cssPopupModalBackground" />

    <asp:Panel ID="pnlMassUpdateData" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
        <div class="modal-content rounded-0" style="height: 100%;">
            <div class="modal-header">
                <asp:Label class="modal-title" runat="server" ID="lblMassUpdateDataTitle" Text="Mass Update" />
            </div>
            <div class="modal-body modal-scroll">
                <div class="container-fluid">

                    <table style="width: 100%; text-align: left">
                        <tr>
                            <td>
                                <asp:Label runat="server" ID="lblSelectEmployee" Text="Selected employee:" />&nbsp;<asp:LinkButton ID="lnkSelectAll" runat="server" OnClientClick="javascript:return SelectCheckbox(true);">All</asp:LinkButton>&nbsp;|<asp:LinkButton ID="lnkSelectNone" runat="server" OnClientClick="javascript:return SelectCheckbox(false);">None</asp:LinkButton></td>
                            <td>
                                <asp:Label runat="server" ID="lblInforToUpdate" Text="Information to update:" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="udpSelectEmployee" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div style="overflow-y: scroll; width: 300px; height: 200px; border: 1px solid black;">
                                            <asp:CheckBoxList ID="chklstEmployee" runat="server" DataSourceID="dtsEmployees" DataValueField="Employee_ID" DataTextField="EmployeeNameAndID"></asp:CheckBoxList>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnSearchEmployee" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td style="vertical-align: top">
                                <table style="width: 100%; text-align: left;">
                                    <tr>
                                        <td colspan="2">
                                            <asp:UpdatePanel ID="udpErrorMassUpdateInfo" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label runat="server" ID="lblErrorMassUpdate" Text="" CssClass="cssLabelError" />
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkMassUpdateReportingTo" runat="server" />
                                            <asp:Label runat="server" ID="lblMassUpdateReportingTo" Text="Supervisor" />:
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="lstMassUpdateReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" Width="300px" class="cssDropdown" OnDataBound="Dropdown_DataBound" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkMassUpdateHOD" runat="server" />
                                            <asp:Label runat="server" ID="lblMassUpdateHOD" Text="HOD" />:
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="lstMassUpdateHOD" runat="server" DataSourceID="dtsHODList" DataTextField="UserNameAndID" DataValueField="User_ID" Width="300px" class="cssDropdown" OnDataBound="Dropdown_DataBound" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkMassUpdateRemarks" runat="server" />
                                            <asp:Label runat="server" ID="lblMassUpdateRemarks" Text="Remarks" />:
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtMassUpdateRemarks" runat="server" Width="300px" MaxLength="2000" class="cssTextBox" TextMode="MultiLine" Height="50px" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>


                </div>
                <div class="modal-footer">
                    <div class="mx-auto">
                        <asp:Button ID="btnMassUpdateOK" runat="server" Text="Update Data" class="cssButtonMid" OnClientClick="javascript:return CheckEmployee();" OnClick="btnMassUpdateOK_Click" />
                        <asp:Button ID="btnMassUpdateCancel" runat="server" Text="Cancel" class="cssButton" OnClientClick="javascript:return CancelMassUpdate();" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- Mass Update success popup -->
    <asp:Button runat="server" ID="btnPopupHiddenMassUpdateDone" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeMassUpdateDone" runat="server" TargetControlID="btnPopupHiddenMassUpdateDone" PopupControlID="pnlMassUpdateDone" BackgroundCssClass="cssPopupModalBackground" />

        <asp:Panel ID="pnlMassUpdateDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgMassUpdateDone" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblMassUpdateDoneTitle" Text="Information" CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litMassUpdateDone" Text="Mass Update has been done successfully for selected user." />
                                 

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnMassUpdateDoneOK" runat="server" Text="OK" class="cssButton" OnClick="btnMassUpdateDoneOK_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

    


    <script type="text/javascript">

        function CheckEmployee() {
            var element = document.getElementById("<%=chklstEmployee.ClientID%>");
            var inputList = element.getElementsByTagName("input");
            var found = false;
            for (var i = 0; i < inputList.length; i++) {
                if (inputList[i].checked) {
                    found = true
                    break;
                }
            }
            if (!found) alert('<%= Resources.Message.SelectEmployee%>');
            return found;
        }

        function SelectCheckbox(value) {
            var element = document.getElementById("<%=chklstEmployee.ClientID%>");
            var inputList = element.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                inputList[i].checked = value;
            }
            return false;
        }

        function CancelMassUpdate() {
            SelectCheckbox(false);
            document.getElementById("<%=lstMassUpdateReportingTo.ClientID%>").selectedIndex = -1;
            document.getElementById("<%=lstMassUpdateHOD.ClientID%>").selectedIndex = -1;
            document.getElementById("<%=chkMassUpdateReportingTo.ClientID%>").checked = false;
            document.getElementById("<%=chkMassUpdateHOD.ClientID%>").checked = false;
            document.getElementById("<%=chkMassUpdateRemarks.ClientID%>").checked = false;
            document.getElementById("<%=txtMassUpdateRemarks.ClientID%>").innerText = "";
        }
    </script>


    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpEmployee">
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

