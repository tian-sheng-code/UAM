<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="EmployeeEntry.aspx.vb" Inherits="EmployeeEntry" ValidateRequest="false" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/EmployeeEmailBrowse.ascx" TagName="EmployeeEmailBrowse" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/EmployeeLockerBrowse.ascx" TagName="EmployeeLockerBrowse" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/Card.ascx" TagPrefix="UserDefined" TagName="Card" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <style>
        .cssLabel {
            vertical-align: top;
            width: 150px;
        }

        .tblBank .cssLabel {
            vertical-align: top;
            width: 120px;
        }

        .tblBank .lblBank {
            width: 150px;
        }

        .autowidth {
            width: auto !important;
        }
    </style>
    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update Employee --%>
    <asp:ObjectDataSource ID="dtsEmployee" runat="server" DataObjectTypeName="Employee" TypeName="EmployeeManager"
        SelectMethod="GetEmployeeByReportingTo"
        DeleteMethod="DeleteEmployee">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Employee status --%>
    <asp:ObjectDataSource ID="dtsEmployeeListStatus" runat="server" SelectMethod="GetSYS_EmployeeHeadStatusList" TypeName="EmployeeManager"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsEmployeeGroups" runat="server" SelectMethod="GetEmployeeGroups" TypeName="EmployeeManager"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsOrgStructList" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="true" Type="Boolean" />
            <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="IsLocalOperationCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptList" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsPositionTypeList" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSPOSITIONTYPE" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>



    <%--  Item --%>
    <asp:ObjectDataSource ID="dtsItemITHD" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
        SelectMethod="GetEmployeeItemStatus">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrEmployeeID" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rStrItemProviderCode" DefaultValue="ITHD" Type="String" />
            <asp:Parameter Name="rStrSort" DefaultValue="" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsItemHRADM" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
        SelectMethod="GetEmployeeItemStatus">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrEmployeeID" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rStrItemProviderCode" DefaultValue="HRADM" Type="String" />
            <asp:Parameter Name="rStrSort" DefaultValue="" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsItemCORSEC" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
        SelectMethod="GetEmployeeItemStatusSummary">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrEmployeeID" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rStrItemProviderCode" DefaultValue="CORSEC" Type="String" />
            <asp:Parameter Name="rStrSort" DefaultValue="" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- Application Access --%>
    <asp:ObjectDataSource ID="dtsApplication" runat="server" TypeName="ExportDataManager"
        SelectMethod="GetUserSystemAccessReportData">
        <SelectParameters>
            <asp:Parameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrDepartmentCode" DefaultValue="" Type="String" />
            <asp:Parameter Name="rStrSystemCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrEmployeeID" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rStrStatus" DefaultValue="A" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
            <asp:Parameter Name="rStrSeparatorType" DefaultValue="<br>" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsOutstanding" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetOutstandingRequests" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrRequestStatusType" Type="String" DefaultValue="P" />
            <asp:Parameter Name="rStrRequestCategory" Type="String" DefaultValue="System" />
            <asp:Parameter Name="rStrRequestRefNo" Type="String" DefaultValue="" />
            <asp:Parameter Name="rStrItemProvider" Type="String" DefaultValue="" />
            <asp:Parameter Name="rStrRequestType" Type="String" DefaultValue="" />
            <asp:Parameter Name="rStrRequestStatus" Type="String" DefaultValue="" />
            <asp:Parameter Name="rStrEmployeeName" Type="String" DefaultValue="" />
            <asp:QueryStringParameter Name="rStrEmployeeID" Type="String" QueryStringField="id" />
            <asp:Parameter Name="rStrFromDate" Type="String" DefaultValue="" />
            <asp:Parameter Name="rStrToDate" Type="String" DefaultValue="" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODListByDepartment" TypeName="UserManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrDepartmentCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsTransferHODList" runat="server" SelectMethod="GetHODListByDepartment" TypeName="UserManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrDepartmentCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsTelpNo" runat="server" SelectMethod="GetExtNoList" TypeName="TelephoneNumberManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrStatusCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%--    <asp:ObjectDataSource ID="dtsLocationList" runat="server" SelectMethod="GetEmployeeLocationList" TypeName="EmployeeLocationManager"></asp:ObjectDataSource>--%>

    <asp:ObjectDataSource ID="dtsLocationList" runat="server" SelectMethod="GetEmployeeLocationList_ByEmpID" TypeName="EmployeeLocationManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrEmployeeID" Type="String" QueryStringField="id" />
            <asp:QueryStringParameter Name="rStrSiteID" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsBankList" runat="server" SelectMethod="GetMasterEmployeeBanksForDropdown" TypeName="EmployeeManager"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="dtsBankBranchList" runat="server" SelectMethod="GetMasterEmployeeBankBranchsForDropdown" TypeName="EmployeeManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrBranchCode" DefaultValue="___" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>



    <asp:ObjectDataSource ID="dtsEmpProfileHistory" runat="server" DataObjectTypeName="EmpProfileHistory" TypeName="EmployeeManager"  SelectMethod="GetEmpProfileHistory">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <UserDefined:CustomFormView ID="frmEmployee" runat="server" DataSourceID="dtsEmployee" Style="width: 100%;">
        <%-- insert item template --%>
        <InsertItemTemplate>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>
            <div class="buttons" style="margin-bottom: 7px;">
                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveEmployee" runat="server" CommandName="Insert" Text="Save" class="cssButton" />
                    <asp:Button ID="btnSaveNewEmployee" runat="server" CommandName="Insert" Text="Save & New" class="cssButton" CommandArgument="SaveNew" />
                    <asp:Button ID="btnCloseEmployee" runat="server" CommandName="Cancel" Text="Close" class="cssButton" CausesValidation="False" OnClick="btnCloseEmployee_Click" />
                </div>
            </div>
            <asp:HiddenField ID="txtUserGroup" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />

            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmUpdate" runat="server" TargetControlID="btnSaveEmployee" DisplayModalPopupID="mpeUpdateEmployee" />
            <ajaxToolkit:ModalPopupExtender ID="mpeUpdateEmployee" runat="server" TargetControlID="btnSaveEmployee" PopupControlID="pnlUpdateEmployee" OkControlID="btnUpdateEmployeeOK" CancelControlID="btnUpdateEmployeeCancel" BackgroundCssClass="cssPopupModalBackground" />

            <ajaxToolkit:ConfirmButtonExtender ID="ConfirmButtonExtender1" runat="server" TargetControlID="btnSaveNewEmployee" DisplayModalPopupID="ModalPopupExtender1" />
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnSaveNewEmployee" PopupControlID="pnlUpdateEmployee" OkControlID="btnUpdateEmployeeOK" CancelControlID="btnUpdateEmployeeCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlUpdateEmployee" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblUpdateEmployeeTitle" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litUpdateEmployeeConfirmation" Text="Are you sure to create this record?" />
                                <div class="d-flex modal-btn-panel">


                                    <div class="mx-auto">
                                        <asp:Button ID="btnUpdateEmployeeOK" runat="server" Text="Update" class="cssButton" />
                                        <asp:Button ID="btnUpdateEmployeeCancel" runat="server" Text="Cancel" class="cssButton" />

                                        <asp:Panel ID="pnlSilentUpdate" runat="server" Style="padding-top: 10px;">
                                            <asp:CheckBox ID="chkSilentUpdate" runat="server" Text="Silent Create without Email Notification" />
                                            <div>
                                                <span style="font-size: 10px; color: #e36d6d; line-height: 9px;">By choosing to suppress email notifications, no emails will be sent.<br />
                                                    Please ensure that relevant parties are informed of any updates manually if necessary.
                                                </span>
                                            </div>
                                        </asp:Panel>
                                    </div>


                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <%--  
        <ajaxToolkit:TabContainer ID="tcEmployee" runat="server"   Width="830px" >
        <ajaxToolkit:TabPanel ID="tpEmployeeDetail" runat="server" HeaderText="Employee Detail" Enabled="true" Height="150px"  >
          <ContentTemplate>  --%>
            <div id="divEmpDetail" class="row docs-overview">
                <div class="col-12">
                    <div class="panel custom-panel">
                        <div class="panel-heading">
                            <label class="switch">
                                <input type="checkbox" data-toggle="collapse" checked="checked" data-target="#collapse-EmpProfile" />
                                <div>
                                    <span></span>
                                </div>
                            </label>
                            Create New Employee Profile


                        </div>
                        <div id="collapse-EmpProfile" class="panel-body collapse show">
                            <div class="row">
                                <div class="col-12 col-md-6">
                                    <div class="row">
                                        <div class="col-12 col-lg-8">
                                            <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" class="form-label" />
                                            <asp:TextBox ID="txtEmployeeName" runat="server" Text='<%# Bind("Employee_Name") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                                            <asp:RequiredFieldValidator ID="rfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Please enter Employee Name information" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeName" TargetControlID="rfvEmployeeName" runat="Server" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" class="form-label" />
                                            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' MaxLength="12" class="form-control input cssTextBoxMandatory" />
                                            <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-8">
                                            <asp:Label ID="lblAlias_Name" runat="server" Text="Alias Name" class="form-label" />
                                            <asp:TextBox ID="txtAlias_Name" runat="server" Text='<%# Bind("Alias_Name") %>' MaxLength="100" class="form-control input" />
                                            <asp:RequiredFieldValidator ID="rfvAlias_Name" runat="server" ControlToValidate="txtAlias_Name" ErrorMessage="Please enter Alias Name information" Display="none" Enabled="false" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceAlias_Name" runat="Server" TargetControlID="rfvAlias_Name" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblStatus" runat="server" Text="Status" class="form-label" />
                                            <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" class="form-control input cssDropdownReadOnly" Style="width: 100%;" SelectedValue='<%# Bind("Status") %>' Enabled="false" />
                                        </div>
                                        <div class="col-12  col-lg-8">
                                            <asp:Label ID="lblOrgStruct" runat="server" Text="Company" class="form-label" />
                                            <asp:DropDownList ID="lstOrgStruct" mode="edit" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="form-control input cssDropdownMandatory" OnDataBound="lstOrgStruct_DataBound" OnSelectedIndexChanged="lstOrgStruct_SelectedIndexChanged" AutoPostBack="true" />
                                            <asp:RequiredFieldValidator ID="rfvOrgStruct" runat="server" ControlToValidate="lstOrgStruct" ErrorMessage="Please enter Company Code" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceOrgStruct" runat="Server" TargetControlID="rfvOrgStruct" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div runat="server" id="trEmpGroup" class="col-12 col-lg-4">
                                            <asp:Label ID="lblEmpGroup" runat="server" Text="Group" class="form-label" />
                                            <asp:DropDownList ID="lstEmpGroup" runat="server" class="form-control input cssDropdownMandatory" mode="edit" DataTextField="ID" DataValueField="ID" DataSourceID="dtsEmployeeGroups" OnDataBound="lstEmpGroup_DataBound" />
                                            <asp:RequiredFieldValidator ID="rfvEmpGroup" runat="server" ControlToValidate="lstEmpGroup" ErrorMessage="Please select Employee Group" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmpGroup" runat="Server" TargetControlID="rfvEmpGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12">
                                            <asp:Label ID="lblDepartment" runat="server" Text="Department" class="form-label" />
                                            <asp:DropDownList ID="lstDepartment" mode="edit" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Dept_Description" DataValueField="Dept_Code" class="form-control input cssDropdownMandatory" OnDataBound="lstDepartment_DataBound" AutoPostBack="true" OnSelectedIndexChanged="lstDepartment_SelectedIndexChanged" />
                                            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please enter Department" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12">
                                            <asp:Label ID="lblDesignation" runat="server" Text="Position" class="form-label" />
                                            <asp:TextBox ID="txtDesignation" mode="edit" runat="server" Text='' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                                            <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="txtDesignation" ErrorMessage="Please enter Position" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceDesignation" runat="Server" TargetControlID="rfvDesignation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-8">
                                            <asp:Label ID="lblHOD" runat="server" Text="HOD" class="form-label" />
                                            <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstHOD_DataBound" />
                                            <asp:RequiredFieldValidator ID="rfvHOD" runat="server" ControlToValidate="lstHOD" ErrorMessage="Please select HOD" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceHOD" runat="Server" TargetControlID="rfvHOD" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            <asp:CheckBox ID="chkFilteredByDept" runat="server" Text="Filter by Department" Checked="true" AutoPostBack="true" OnCheckedChanged="chkFilteredByDept_CheckedChanged" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblJoinedDate" runat="server" Text="Joined Date" class="form-label" />
                                            <asp:TextBox ID="txtJoinedDate" runat="server" MaxLength="11" Text='<%# Bind("Joined_Date") %>' class="form-control input datetimepicker cssTextBoxMandatory" OnTextChanged="txtJoinedDate_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                            <ajaxToolkit:CalendarExtender ID="cexJoinedDate" runat="server" PopupButtonID="imgCalJoinedDate" TargetControlID="txtJoinedDate" CssClass="cssCal" />
                                            <asp:Image ID="imgCalJoinedDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                                            <asp:CustomValidator ID="cvJoinedDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvJoinedDate_OnServerValidate" Display="None" ControlToValidate="txtJoinedDate" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDate" runat="Server" TargetControlID="cvJoinedDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            <asp:RequiredFieldValidator ID="rfvJoinedDate" runat="server" ControlToValidate="txtJoinedDate" ErrorMessage="Please enter Joined Date" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDateRequired" runat="Server" TargetControlID="rfvJoinedDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-8">
                                            <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" class="form-label" />
                                            <asp:DropDownList ID="lstReportingTo" mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstReportingTo_DataBound" />
                                            <asp:RequiredFieldValidator ID="rfvReportingTo" runat="server" ControlToValidate="lstReportingTo" ErrorMessage="Please select Reporting To" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceReportingTo" runat="Server" TargetControlID="rfvReportingTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblPositionType" runat="server" Text="Position Type" class="form-label" />
                                            <asp:DropDownList ID="lstPositionType" runat="server" DataSourceID="dtsPositionTypeList" DataTextField="Description" DataValueField="Code" class="form-control input cssDropdownMandatory" SelectedValue='<%# Bind("PositionType_Code") %>' OnDataBound="lstPositionType_DataBound" OnSelectedIndexChanged="lstPositionType_SelectedIndexChanged" AutoPostBack="true" />
                                            <asp:RequiredFieldValidator ID="rfvPositionType" runat="server" ControlToValidate="lstPositionType" ErrorMessage="Please select Position Type" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vcePositionType" runat="Server" TargetControlID="rfvPositionType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-8" style='<%# If(Visible_ReportingTo_Secondary, "display:block;", "display:none;") %>'>
                                            <asp:Label ID="lblReportingTo_Sec" runat="server" Text="Supervisor 2" class="form-label" />
                                            <asp:DropDownList ID="lstReportingTo_Sec" mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input" OnDataBound="lstReportingTo_DataBound" />

                                        </div>
                                    
                                        
                                        <div class="col-12">
                                            <asp:Label ID="lblLocation" runat="server" Text="Location" class="form-label" />
                                            <asp:Panel runat="server" ID="pnlLocation" Visible="false">
                                                <asp:TextBox ID="txtLocation" runat="server" Text='<%# Bind("Location") %>' Width="300px" MaxLength="30" class="cssTextBoxMandatory" />
                                                <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" ErrorMessage="Please enter Location" Display="none" Enabled="false" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            </asp:Panel>
                                            <asp:Panel runat="server" ID="pnlLocationWithMaster" Visible="false">
                                                <%--                                                <asp:DropDownList ID="lstLocationMaster" DataSourceID="dtsLocationList" runat="server" DataTextField="Description" DataValueField="Location_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstLocationMaster_DataBound" AutoPostBack="true" />--%>
                                                <div class="input-group">
                                                    <asp:DropDownList ID="lstLocationMaster" DataSourceID="dtsLocationList" runat="server" DataTextField="Description" DataValueField="Location_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstLocationMaster_DataBound" AutoPostBack="true" />
                                                    <div class="input-group-append">
                                                        <UserDefined:GridPopup ID="gppUser"
                                                            Popup_URL="popup_pages/LocationList.aspx"
                                                            Popup_WindowName="UserWindow"
                                                            Popup_Width="790px"
                                                            Popup_Height="485px"
                                                            Popup_Left="100px"
                                                            Popup_Top="100px"
                                                            Parameter_Value1="System"
                                                            Button_CSS="cssButtonPopUp"
                                                            Button_Text="More Location"
                                                            AutoPostBack="True"
                                                            TargetControlID="cphBody_frmEmployee_txtLocationMaster"
                                                            runat="server" />

                                                    </div>
                                                </div>
                                                <asp:HiddenField ID="txtLocationMaster" runat="server" Value='' OnValueChanged="txtLocationMaster_OnValueChanged" />


                                                <asp:RequiredFieldValidator ID="rfvLocationMaster" runat="server" ControlToValidate="lstLocationMaster" ErrorMessage="Please enter Location" Display="none" Enabled="false" />
                                                <ajaxToolkit:ValidatorCalloutExtender ID="vceLocationMaster" runat="Server" TargetControlID="rfvLocationMaster" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            </asp:Panel>
                                        </div>
                                        <div id="trBankAccountStatus" runat="server" style="display: none;">
                                        </div>
                                        <div class="col-12 col-md-8">
                                            <asp:Label ID="lblBank_Account_Name" runat="server" Text="Bank Account Name" class="form-label" />
                                            <asp:TextBox ID="txtBank_Account_Name" runat="server" Text='<%# Bind("Bank_Account_Name") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                                            <asp:RequiredFieldValidator ID="rfvBank_Account_Name" runat="server" ControlToValidate="txtBank_Account_Name" ErrorMessage="Please enter Bank Account Name information" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_Name" runat="Server" TargetControlID="rfvBank_Account_Name" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-sm-12 col-md-4" id="trBankAccountNo" runat="server">
                                            <asp:Label ID="lblBank_Account_No" runat="server" Text="Bank Account No" class="form-label" />
                                            <asp:TextBox ID="txtBank_Account_No" runat="server" Text='<%# Bind("Bank_Account_No") %>' MaxLength="30" class="form-control input" />
                                            <asp:HiddenField ID="txtBank_Account_No_Default" runat="server" Value='<%# Bind("Bank_Account_No") %>'></asp:HiddenField>
                                            <asp:RequiredFieldValidator ID="rfvBank_Account_No" runat="server" ControlToValidate="txtBank_Account_No" ErrorMessage="Please enter Bank Account No information" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_No" runat="Server" TargetControlID="rfvBank_Account_No" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-md-6" id="trBankAccountBankCode" runat="server">
                                            <asp:Label ID="lblBank_Account_Bank_Code" runat="server" Text="Bank" class="form-label" />
                                            <asp:DropDownList ID="lstBank_Account_Bank_Code" runat="server" DataSourceID="dtsBankList" DataTextField="DisplayName" DataValueField="Branch_Code" class="form-control input" OnDataBound="lstBankAccountBankCode_DataBound" OnSelectedIndexChanged="lstBankAccountBankCode_SelectedIndexChanged" AutoPostBack="true" />
                                            <asp:RequiredFieldValidator ID="rfvBank_Account_BankCode" runat="server" ControlToValidate="lstBank_Account_Bank_Code" ErrorMessage="Please select Bank Code information" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_BankCode" runat="Server" TargetControlID="rfvBank_Account_BankCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            <asp:HiddenField ID="txtBank_Account_Bank_Code" runat="server" Value='<%# Bind("Bank_Account_BankCode") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="txtBank_Account_Branch_Code" runat="server" Value='<%# Bind("Bank_Account_BranchCode") %>'></asp:HiddenField>
                                        </div>
                                        <div id="trBankAccountBranchCode" runat="server" class="col-12 col-md-6">
                                            <asp:Label ID="lblBank_Account_Branch_Code" runat="server" Text="Branch" class="form-label" />
                                            <asp:DropDownList ID="lstBank_Account_Branch_Code" runat="server" DataSourceID="dtsBankBranchList" DataTextField="DisplayName" DataValueField="ACHBranch_Code" class="form-control input" OnDataBound="lstBankAccountBranchCode_DataBound" OnSelectedIndexChanged="lstBankAccountBranchCode_SelectedIndexChanged" AutoPostBack="true" />
                                            <asp:RequiredFieldValidator ID="rfvBank_Account_BranchCode" runat="server" ControlToValidate="lstBank_Account_Branch_Code" ErrorMessage="Please select Branch Code information" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_BranchCode" runat="Server" TargetControlID="rfvBank_Account_BranchCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankAccountDetails">
                                            <div class="row">
                                                <div class="col-12">
                                                    <asp:Label ID="lblBankName" runat="server" Text="Bank Name" class="form-label" />
                                                    <asp:Label ID="txtBank_Account_Bank_Name" runat="server" class="form-control input"></asp:Label>
                                                </div>
                                                <div class="col-12">
                                                    <asp:Label ID="lblACHBankCode" runat="server" Text="ACH Bank Code" class="form-label" />
                                                    <asp:Label ID="txtBank_Account_ACHBank_Code" runat="server" class="form-control input"></asp:Label>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankBranchAccountDetails">
                                            <div class="row">
                                                <div class="col-12">
                                                    <asp:Label ID="lblBranchName" runat="server" Text="Branch Name" class="form-label" />
                                                    <asp:Label ID="txtBank_Account_Branch_Name" runat="server" class="form-control input"></asp:Label>
                                                </div>
                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblBranchCode" runat="server" Text="Branch Code" class="form-label" />
                                                    <asp:Label ID="txtBank_Account_ACHBranch_Code" class="form-control input" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-12 col-md-6">
                                                    <asp:Label ID="lblSwiftCode" runat="server" Text="Swift Code" class="form-label" />
                                                    <asp:Label ID="txtBank_Account_Swift_Code" class="form-control input" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <div class="col-12" style="padding-bottom: 5px;">
                                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks" class="form-label" />
                                            <asp:TextBox ID="txtRemarks" mode="edit" runat="server" Text='' MaxLength="2000" class="form-control input cssTextBox" TextMode="MultiLine" Height="50px" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblPseudoID" runat="server" Text="Pseudo ID" Style="display: none" class="form-label" />
                                            <asp:TextBox ID="txtPseudoID" runat="server" Text='<%# Bind("Pseudo_ID") %>' Width="100px" MaxLength="12" class="form-control input" Style="display: none" />
                                            <asp:RegularExpressionValidator runat="server" ID="revPseudoID" ControlToValidate="txtPseudoID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" Enabled="false" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vcePseudoID" runat="Server" TargetControlID="revPseudoID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-12 col-md-6">
                                    <div class="row">
                                        <div class="col-12">
                                            <asp:Label ID="lblADAccount" runat="server" Text="AD Account" class="form-label" />
                                            <asp:TextBox ID="txtADAccount" runat="server" Text='<%# Bind("AD_Account") %>' MaxLength="50" class="form-control input" />
                                            <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account" Display="none" Enabled="false" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount" runat="Server" TargetControlID="rfvADAccount" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12">
                                            <asp:CheckBox ID="chkRequiredEmail" runat="server" Text="Please untick if no email is required" Checked="true" AutoPostBack="true" OnCheckedChanged="chkRequiredEmail_CheckedChanged" />
                                            <UserDefined:EmployeeEmailBrowse ID="ctrEmployeeEmailBrowse" runat="server" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblExtNumber" runat="server" Text="Ext" class="form-label" />
                                            <asp:DropDownList ID="lstExtNumber" DataSourceID="dtsTelpNo" runat="server" DataTextField="Ext_No" DataValueField="Ext_No" class="form-control input cssDropdown" OnDataBound="lstExtNumber_DataBound" OnSelectedIndexChanged="lstExtNumber_SelectedIndexChanged" AutoPostBack="true" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblDID" runat="server" Text="DID" class="form-label" />
                                            <asp:TextBox ID="txtDIDNumber" runat="server" Text='<%# Bind("DID_Number") %>' MaxLength="10" class="cssTextBoxReadOnly" ReadOnly="true" Style="width: 100%;" />
                                            <asp:RequiredFieldValidator ID="rfvDID" runat="server" ControlToValidate="txtDIDNumber" ErrorMessage="Please enter DID Number" Display="none" Enabled="false" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="VCEDID" runat="Server" TargetControlID="rfvDID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </div>
                                        <div class="col-12 col-lg-4">
                                            <asp:Label ID="lblMobilePhone" runat="server" Text="Mobile Phone" class="form-label" />
                                            <asp:TextBox ID="txtMobilePhone" runat="server" Text='<%# Bind("Phone_Number") %>' MaxLength="20" class="form-control input" ReadOnly="true" Style="width: 100%;" />
                                        </div>
                                        <UserDefined:Card runat="server" ID="ucBuildingCard" />
                                        <UserDefined:Card runat="server" ID="ucEmpCard" />
                                        <div class="col-12">
                                            <asp:Panel ID="pnlLockerBrowse" runat="server">
                                                <UserDefined:EmployeeLockerBrowse ID="ctrEmployeeLockerBrowse" runat="server" />
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <%--<div class="col-12">
                    <div class="panel custom-panel">
                        <div class="panel-heading">


                            <label class="switch">
                                <input type="checkbox" data-toggle="collapse" checked="checked" data-target="#collapse-IT" />
                                <div>
                                    <span></span>
                                </div>
                            </label>
                            IT Setup


                        </div>
                        <div id="collapse-IT" class="panel-body collapse show">
                            <div class="row">
                            </div>
                        </div>
                    </div>
                </div>--%>
                <%--<div class="col-12">
                    <div class="panel custom-panel">
                        <div class="panel-heading">


                            <label class="switch">
                                <input type="checkbox" data-toggle="collapse" checked="checked" data-target="#collapse-Bank" />
                                <div>
                                    <span></span>
                                </div>
                            </label>
                            Bank Account Information


                        </div>
                        <div id="collapse-Bank" class="panel-body collapse show">



                            <div class="row">

                                <div class="col-12 col-md-6">



                                    <asp:Label ID="lblBank_Account_Name" runat="server" Text="Bank Account Name" class="form-label" />

                                    <asp:TextBox ID="txtBank_Account_Name" runat="server" Text='<%# Bind("Bank_Account_Name") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                            
                                    <asp:RequiredFieldValidator ID="rfvBank_Account_Name" runat="server" ControlToValidate="txtBank_Account_Name" ErrorMessage="Please enter Bank Account Name information" Display="none" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_Name" runat="Server" TargetControlID="rfvBank_Account_Name" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />



                                </div>
                                <div class="col-12 col-md-6">
                                    <div class="row">
                                        <div class="col-sm-12 col-md-6" id="trBankAccountNo" runat="server" style="padding-bottom: 5px;">



                                            <asp:Label ID="lblBank_Account_No" runat="server" Text="Bank Account No" class="form-label" />

                                            <asp:TextBox ID="txtBank_Account_No" runat="server" Text='<%# Bind("Bank_Account_No") %>' MaxLength="30" class="form-control input" />
                                            <asp:HiddenField ID="txtBank_Account_No_Default" runat="server" Value='<%# Bind("Bank_Account_No") %>'></asp:HiddenField>
                                            <asp:RequiredFieldValidator ID="rfvBank_Account_No" runat="server" ControlToValidate="txtBank_Account_No" ErrorMessage="Please enter Bank Account No information" Display="none" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_No" runat="Server" TargetControlID="rfvBank_Account_No" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />



                                        </div>
                                        <div class="col-12 col-md-6">
                                        </div>
                                    </div>


                                </div>

                            </div>

                            <div class="row">
                                <asp:Panel class="col-12 col-md-6" ID="Panel1" runat="server" mode="edit">

                                    <div runat="server" id="trBankAccountBankCode">



                                        <asp:Label ID="lblBank_Account_Bank_Code" runat="server" Text="Bank" class="form-label" />

                                    
                                        <asp:DropDownList ID="lstBank_Account_Bank_Code" runat="server" DataSourceID="dtsBankList" DataTextField="DisplayName" DataValueField="Branch_Code" class="form-control input" OnDataBound="lstBankAccountBankCode_DataBound" OnSelectedIndexChanged="lstBankAccountBankCode_SelectedIndexChanged" AutoPostBack="true" />
                                        <asp:RequiredFieldValidator ID="rfvBank_Account_BankCode" runat="server" ControlToValidate="lstBank_Account_Bank_Code" ErrorMessage="Please select Bank Code information" Display="none" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_BankCode" runat="Server" TargetControlID="rfvBank_Account_BankCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                        <asp:HiddenField ID="txtBank_Account_Bank_Code" runat="server" Value='<%# Bind("Bank_Account_BankCode") %>'></asp:HiddenField>
                                        <asp:HiddenField ID="txtBank_Account_Branch_Code" runat="server" Value='<%# Bind("Bank_Account_BranchCode") %>'></asp:HiddenField>

                                    </div>


                                </asp:Panel>
                                <asp:Panel class="col-12 col-md-6" ID="pnlBranchDetailEdit" runat="server" mode="edit">

                                    <div id="trBankAccountBranchCode" runat="server">
                                        <asp:Label ID="lblBank_Account_Branch_Code" runat="server" Text="Branch" class="form-label" />

                                        <asp:DropDownList ID="lstBank_Account_Branch_Code" runat="server" DataSourceID="dtsBankBranchList" DataTextField="DisplayName" DataValueField="ACHBranch_Code" class="form-control input" OnDataBound="lstBankAccountBranchCode_DataBound" OnSelectedIndexChanged="lstBankAccountBranchCode_SelectedIndexChanged" AutoPostBack="true" />

                                        <asp:RequiredFieldValidator ID="rfvBank_Account_BranchCode" runat="server" ControlToValidate="lstBank_Account_Branch_Code" ErrorMessage="Please select Branch Code information" Display="none" />
                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_BranchCode" runat="Server" TargetControlID="rfvBank_Account_BranchCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />


                                    </div>


                                </asp:Panel>
                            </div>

                            <div class="row">

                                <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankAccountDetails">
                                    <div class="row">
                                        <div class="col-12 col-md-8">
                                            <asp:Label ID="lblBankName" runat="server" Text="Bank Name" class="form-label" />

                                            <asp:Label ID="txtBank_Account_Bank_Name" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-12 col-md-4">
                                            <asp:Label ID="lblACHBankCode" runat="server" Text="ACH Bank Code" class="form-label" />

                                            <asp:Label ID="txtBank_Account_ACHBank_Code" runat="server"></asp:Label>
                                        </div>

                                    </div>
                                </asp:Panel>

                                <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankBranchAccountDetails">


                                    <div class="row">
                                        <div class="col-12 col-md-5">

                                            <asp:Label ID="lblBranchName" runat="server" Text="Branch Name" class="form-label" />

                                            <asp:Label ID="txtBank_Account_Branch_Name" runat="server" ReadOnly="false"></asp:Label>

                                        </div>
                                        <div class="col-12 col-md-3">

                                            <asp:Label ID="lblBranchCode" runat="server" Text="Branch Code" class="form-label" />

                                            <asp:Label ID="txtBank_Account_ACHBranch_Code" runat="server" ReadOnly="false" Text='<%# Bind("Bank_Account_ACHBranchCode") %>'></asp:Label>

                                        </div>
                                        <div class="col-12 col-md-4">
                                            <asp:Label ID="lblSwiftCode" runat="server" Text="Swift Code" class="form-label" />

                                            <asp:Label ID="txtBank_Account_Swift_Code" runat="server"></asp:Label>

                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>

                        <div id="collapse-Bank" class="panel-body collapse show">

                            <div class="row">
                            </div>

                        </div>
                    </div>
                </div>--%>
            </div>
            <asp:Panel runat="server" ID="pnlAutoCreateAccount">
                <tr>
                    <td class="cssLabel"></td>
                    <td colspan="3">
                        <asp:CheckBox ID="chkRCS" runat="server" Text="Create RCS Account" Checked="true" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel"></td>
                    <td colspan="3">
                        <asp:CheckBox ID="chkTravel" runat="server" Text="Create Travel Account" Checked="true" AutoPostBack="true" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel"></td>
                    <td colspan="3">
                        <asp:CheckBox ID="chkUAM" runat="server" Text="Create UAM Account" Checked="false" AutoPostBack="true" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel"></td>
                    <td colspan="3">
                        <asp:CheckBox ID="chkEPortal" runat="server" Text="Create e-Portal HR" Checked="false" AutoPostBack="true" />
                    </td>
                </tr>
                <tr>
                    <td class="cssLabel"></td>
                    <td colspan="3">
                        <asp:CheckBox ID="chkOAS" runat="server" Text="Create OAS Account" Checked="false" AutoPostBack="true" />
                    </td>
                </tr>
            </asp:Panel>
            <%--      </ContentTemplate>
        </ajaxToolkit:TabPanel>
         </ajaxToolkit:TabContainer>--%>
        </InsertItemTemplate>
        <%-- edit item template --%>
        <EditItemTemplate>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>
            <div class="buttons" style="margin-bottom: 7px;">
                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnLockModeEmployee" runat="server" Text="Edit Mode" Class="cssButton" OnClick="btnLockModeEmployee_Click" CommandArgument="View" CausesValidation="false" />
                    <asp:Button ID="btnApproveEmployee" runat="server" Text="Approve" Class="cssButton" OnClick="btnApproveEmployee_Click" CausesValidation="false" Visible="false" />
                    <asp:Button ID="btnRejectEmployee" runat="server" Text="Reject" Class="cssButton" OnClick="btnRejectEmployee_Click" CausesValidation="false" Visible="false" />
                    <asp:Button ID="btnDeleteRejectedEmployee" runat="server" Text="Delete" Class="cssButton" OnClick="btnDeleteRejectedEmployee_Click" CausesValidation="false" Visible="false" />
                    <asp:Button ID="btnTransferLockMode" runat="server" Text="Edit Transfer Department" class="cssButton" OnClick="btnTransferLockMode_Click" CommandArgument="Edit" CausesValidation="false" />
                    <asp:Button ID="btnTransferCancel" runat="server" Text="Cancel Transfer Department" class="cssButton" OnClick="btnTransferCancel_Click" CausesValidation="false" />
                    <asp:Button ID="btnSaveEmployee" runat="server" Text="Save" class="cssButton" CommandName="Update" />
                    <asp:Button ID="btnTransferSave" runat="server" Text="Save Transfer Department" class="cssButton" ValidationGroup="transfer" Visible="false" OnClick="btnTransferWarningOK_Click" />
                    <asp:Button ID="btnTransferDelete" runat="server" Text="Delete Transfer Department" class="cssButton" CausesValidation="false" Visible="false" OnClick="btnTransferDelete_Click" />
                    <asp:Button ID="btnAddNewEmployee" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNewEmployee_Click" />
                    <asp:Button ID="btnTransferDepartment" runat="server" Text="Transfer Department" class="cssButton" OnClick="btnTransferDepartment_Click" CausesValidation="false" />
                    <%-- <asp:Button ID="btnPrintEmployee"      runat="server"  Text="Print Detail"             class="cssButtonMid"     OnClientClick="printDetails(); return false;"/> --%>
                    <asp:Button ID="btnPrintEmployee" runat="server" Text="Print Preview" class="cssButton" OnClick="btnPrintEmployee_Click" />
                    <asp:Button ID="btnUAMAccess" runat="server" Text="Grant UAM Access" class="cssButton" OnClick="btnUAMAccess_Click" CommandArgument="Grant" CausesValidation="false" />
                    <asp:Button ID="btnSaveNewEmployee" runat="server" Text="Save & New" class="cssButton" CommandName="Update" CommandArgument="SaveNew" Style="display: none" />
                    <asp:Button ID="btnNewItemRequest" runat="server" Text="Item Request" class="cssButton" OnClick="btnNewItemRequest_Click" />
                    <asp:Button ID="btnExistingSystemRequest" runat="server" Text="Existing System Request" class="cssButton" OnClick="btnExistingSystemRequest_Click" Style="display: none" />
                    <asp:Button ID="btnNewSystemRequest" runat="server" Text="System Request" class="cssButton" OnClick="btnNewSystemRequest_Click" />
                    <asp:Button ID="btnAuditEmployee" runat="server" Text="Audit" class="cssButton" OnClick="btnAuditEmployee_Click" Style="display: none" />
                    <asp:Button ID="btnDeleteEmployee" runat="server" CommandName="Delete" Text="Delete" class="cssButton" Style="display: none" />
                    <asp:Button ID="btnPrintSystemList" runat="server" Text="Print System List" class="cssButton" OnClick="btnPrintSystemList_Click" Style="display: none" />
                    <asp:Button ID="btnPrintItemList" runat="server" Text="Print Item List" class="cssButton" OnClick="btnPrintItemList_Click" Style="display: none" />
                    <asp:Button ID="btnCloseEmployee" runat="server" Text="Close" class="cssButton" OnClick="btnCloseEmployee_Click" CausesValidation="False" CommandName="Cancel" />
                </div>
            </div>
            <%--    <asp:ValidationSummary ID="VsTransfer" runat="server" ShowMessageBox="True" 
        ShowSummary="False" ValidationGroup="transfer" />--%>
            <asp:HiddenField ID="txtUserGroup" runat="server" />
            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
            <asp:HiddenField ID="txtTransferSequence" runat="server" Value='<%#Eval("TransferHistory.Sequence") %>' />
            <asp:HiddenField ID="txtTransferStatus" runat="server" Value='<%#Eval("TransferHistory.Status") %>' />
            <asp:HiddenField ID="txtTransferAction" runat="server" Value='<%#Eval("TransferHistory.Action") %>' />
            <div class="namecard-wrap">
                <asp:Label ID="Label17" runat="server" Text='<%# Bind("Employee_Name") %>' CssClass="namecard-wrap-font-1" />
                <asp:Label ID="Label18" runat="server" Text='<%# "(" + Eval("Employee_ID") + ")" %>' CssClass="namecard-wrap-font-2" />
            </div>
            <asp:Panel runat="server" ID="pnlReviewRemarks" Visible="false">
                <div class="row" style="margin-left: 10px;">
                    <div class="col-12 col-lg-6" style="padding-left: 15px; padding-top: 20px;">
                        <asp:Label ID="lblReviewRemarks" runat="server" Text="Review Remarks" class="form-label" />
                        <asp:Label ID="lblReviewRemarksValue" runat="server" mode="view" class="form-control input" Style="font-size: 15px; font-weight: bold; color: #435265;" />
                        <asp:TextBox ID="txtReviewRemarks" runat="server" MaxLength="2000" class="form-control input cssTextBox" TextMode="MultiLine" Height="60px" mode="edit" />
                    </div>
            </asp:Panel>
            <ajaxToolkit:TabContainer ID="tcEmployee" runat="server" CssClass="tab-custom" Width="100%">
                <ajaxToolkit:TabPanel ID="tpEmployeeDetail" runat="server" HeaderText="Employee Detail" Enabled="true" Width="100%">
                    <ContentTemplate>
                        <asp:Panel runat="server" ID="pnlAutoCreateAccount">
                            <asp:CheckBox ID="chkRCS" runat="server" Text="Create RCS Account" Checked="true" AutoPostBack="true" />
                            <asp:CheckBox ID="chkTravel" runat="server" Text="Create Travel Account" Checked="true" AutoPostBack="true" />
                            <asp:CheckBox ID="chkUAM" runat="server" Text="Create UAM Account" Checked="false" AutoPostBack="true" />
                            <asp:CheckBox ID="chkEPortal" runat="server" Text="Create e-Portal HR" Checked="false" AutoPostBack="true" />
                            <asp:CheckBox ID="chkOAS" runat="server" Text="Create OAS Account" Checked="false" AutoPostBack="true" />
                        </asp:Panel>
                        <div id="divEmpDetail" class="row docs-overview">
                            <asp:Panel class="col-12" ID="pnlTransfer" runat="server">
                                <div class="panel custom-panel">
                                    <div class="panel-heading">
                                        Transfer Department
                                    </div>
                                    <div id="collapse-Transfer" class="panel-body collapse show">
                                        <div class="row">
                                            <div class="col-12 col-md-6">
                                                <div class="row">
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferDate" runat="server" Text="Transfer Date" class="form-label" />
                                                        <asp:Label ID="lblTransferDateValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.commencement_date") %>' CssClass="form-control input" />
                                                        <asp:TextBox ID="txtTransferDate" mode="edit" runat="server" MaxLength="11" Text='<%#Eval("TransferHistory.commencement_date") %>' class="form-control input datetimepicker cssTextBoxMandatory" AutoPostBack="true" autocomplete="off" />
                                                        <%--    <asp:TextBox ID="txtTransferDate3" mode="edit" Text='<%#Eval("TransferHistory.commencement_date") %>' runat="server" class="form-control input datetimepicker cssTextBoxMandatory hasDatepicker" autocomplete="off" />--%>
                                                        <asp:RequiredFieldValidator ID="rfvTransferDate" runat="server" ControlToValidate="txtTransferDate" ErrorMessage="Please enter Transfer Date" Display="none" />
                                                    </div>
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferPositionType" runat="server" Text="Position Type" class="form-label" />
                                                        <asp:Label ID="lblTransferPositionTypevalue" mode="view" runat="server" Text='<%#Eval("TransferHistory.PositionType_Desc") %>' CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtTransferPositionType" runat="server" Value='<%#Eval("TransferHistory.PositionType_Code") %>' OnValueChanged="txtTransferPositionType_OnValueChanged" />
                                                        <asp:DropDownList ID="lstTransferPositionType" mode="edit" runat="server" DataSourceID="dtsPositionTypeList" DataTextField="Description" DataValueField="Code" class="form-control input cssDropdownMandatory" OnDataBound="lstTransferPositionType_DataBound" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferPositionType" ValidationGroup="transfer" runat="server" ControlToValidate="lstTransferPositionType" ErrorMessage="Please select Position Type" Display="none" />
                                                    </div>
                                                    <%--<div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferLocation" runat="server" Text="Location" class="form-label" />
                                                        <asp:Label ID="lblTransferLocationValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.Location") %>' CssClass="form-control input" />
                                                        <asp:Panel runat="server" ID="pnlLocationTransfer" Visible="false">
                                                            <asp:TextBox ID="txtTransferLocation" mode="edit" runat="server" Text='<%#Eval("TransferHistory.Location") %>' MaxLength="20" class="form-control input" AutoPostBack="true" />
                                                        </asp:Panel>
                                                        <asp:Panel runat="server" ID="pnlLocationWithMasterTransfer" Visible="false">
                                                            <asp:HiddenField ID="hdLocationMasterTransfer" runat="server" Value='<%#Eval("TransferHistory.Location_Code") %>' OnValueChanged="hdLocationMasterTransfer_OnValueChanged" />
                                                            <asp:DropDownList ID="lstLocationMasterTransfer" DataSourceID="dtsLocationList" runat="server" mode="edit" DataTextField="Description" DataValueField="Location_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstLocationMaster_DataBound" AutoPostBack="true" />
                                                        </asp:Panel>
                                                    </div>--%>
                                                </div>
                                            </div>
                                            <div class="col-12 col-md-6">
                                                <div class="row">
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferDepartment" runat="server" Text="Department" class="form-label" />
                                                        <asp:Label ID="lblTransferDepartmentValue" mode="view" runat="server" CssClass="form-control input" Text='<%#Eval("TransferHistory.Department_Desc") %>' />
                                                        <asp:HiddenField ID="txtTransferDepartment" runat="server" Value='<%#Eval("TransferHistory.Department_Code") %>' OnValueChanged="txtTransferDepartment_OnValueChanged" />
                                                        <asp:DropDownList ID="lstTransferDepartment" mode="edit" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Dept_Description" DataValueField="Dept_Code" class="form-control input cssDropdownMandatory" OnDataBound="lstTransferDepartment_DataBound" OnSelectedIndexChanged="lstTransferDepartment_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferDepartment" ValidationGroup="transfer" runat="server" ControlToValidate="lstTransferDepartment" ErrorMessage="Please enter Department" Display="none" />
                                                    </div>
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferDesignation" runat="server" Text="Position" class="form-label" />
                                                        <asp:Label ID="lblTransferDesignationValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.Designation") %>' CssClass="form-control input" />
                                                        <asp:TextBox ID="txtTransferDesignation" mode="edit" runat="server" Text='<%#Eval("TransferHistory.Designation") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferDesignation" ValidationGroup="transfer" runat="server" ControlToValidate="txtTransferDesignation" ErrorMessage="Please enter Position" Display="none" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-md-6">
                                                <div class="row">
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferReportingTo" runat="server" Text="Reporting To" class="form-label" />
                                                        <asp:Label ID="lblTransferReportingToValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.ReportingTo_Name") %>' CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtTransferReportingTo" runat="server" Value='<%#Eval("TransferHistory.ReportingTo_ID") %>' OnValueChanged="txtTransferDepartment_OnValueChanged" />
                                                        <asp:DropDownList ID="lstTransferReportingTo" mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="User_Name" DataValueField="User_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstTransferReportingTo_DataBound" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferReportingTo" ValidationGroup="transfer" runat="server" ControlToValidate="lstTransferReportingTo" ErrorMessage="Please select Reporting To" Display="none" />
                                                    </div>
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferHOD" runat="server" Text="HOD" class="form-label" />
                                                        <asp:Label ID="lblTransferHODValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.HOD_Name") %>' CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtTransferHOD" runat="server" Value='<%#Eval("TransferHistory.HOD_ID") %>' OnValueChanged="txtTransferHOD_OnValueChanged" />
                                                        <asp:DropDownList ID="lstTransferHOD" mode="edit" runat="server" DataSourceID="dtsTransferHODList" DataTextField="User_Name" DataValueField="User_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstTransferHOD_DataBound" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferHOD" ValidationGroup="transfer" runat="server" ControlToValidate="lstTransferHOD" ErrorMessage="Please select HOD" Display="none" />
                                                        <asp:CheckBox ID="chkTransferFilteredByDept" mode="edit" runat="server" Text="Filter by Department" Checked="false" AutoPostBack="true" OnCheckedChanged="chkTransferFilteredByDept_CheckedChanged" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-12 col-md-6">
                                                <div class="row">

                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferExtNumber" runat="server" Text="Ext" class="form-label" />
                                                        <asp:Label ID="lblTransferExtNumberValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.Ext_Number") %>' CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtTransferExtNumber" runat="server" Value='<%#Eval("TransferHistory.Ext_Number")%>' OnValueChanged="txtTransferExtNumber_OnValueChanged" />
                                                        <asp:DropDownList ID="lstTransferExtNumber" mode="edit" DataSourceID="dtsTelpNo" runat="server" DataTextField="Ext_No" DataValueField="Ext_No" class="form-control input cssDropdown" OnDataBound="lstTransferExtNumber_DataBound" OnSelectedIndexChanged="lstTransferExtNumber_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferExtNumber" ValidationGroup="transfer" runat="server" ControlToValidate="lstTransferExtNumber" ErrorMessage="Please enter Ext Number" Display="none" Enabled="false" />
                                                    </div>
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblTransferDIDNumber" runat="server" Text="DID" class="form-label" />
                                                        <asp:Label ID="lblTransferDIDNumberValue" mode="view" runat="server" Text='<%#Eval("TransferHistory.DID_Number") %>' CssClass="form-control input" />
                                                        <asp:TextBox ID="txtTransferDIDNumber" mode="edit" runat="server" Text='<%# Eval("TransferHistory.DID_Number")%>' MaxLength="10" class="form-control input cssTextBoxReadOnly" ReadOnly="true" />
                                                        <asp:RequiredFieldValidator ID="rfvTransferDIDNumber" ValidationGroup="transfer" runat="server" ControlToValidate="txtTransferDIDNumber" ErrorMessage="Please enter DID Number" Display="none" Enabled="false" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="col-12">
                                <div class="panel custom-panel">
                                    <div class="panel-heading">
                                        <label class="switch">
                                            <input type="checkbox" data-toggle="collapse" checked="checked" data-target="#collapse-EmpProfile" />
                                            <div>
                                                <span></span>
                                            </div>
                                        </label>
                                        Employee Profile


                                    </div>
                                    <div id="collapse-EmpProfile" class="panel-body collapse show">
                                        <div class="row">
                                            <div class="col-12 col-md-6">
                                                <div class="row">
                                                    <div class="col-12 col-lg-8">
                                                        <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" class="form-label" />
                                                        <asp:Label ID="lblEmployeeNameValue" runat="server" Text='<%# Bind("Employee_Name") %>' class="form-control input" mode="view" />
                                                        <asp:TextBox ID="txtEmployeeName" mode="edit" runat="server" Text='<%# Bind("Employee_Name") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                                                        <asp:RequiredFieldValidator ID="rfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Please enter Level information" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeName" runat="Server" TargetControlID="rfvEmployeeName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" class="form-label" />
                                                        <asp:Label ID="lblEmployeeIDValue" runat="server" Text='<%# Bind("Employee_ID") %>' class="form-control input" mode="view" />
                                                        <asp:TextBox ID="txtEmployeeID" mode="edit" runat="server" Text='<%# Bind("Employee_ID") %>' MaxLength="12" class="form-control input" ReadOnly="true" />
                                                    </div>
                                                    <div class="col-12 col-lg-8">
                                                        <asp:Label ID="lblAlias_Name" runat="server" Text="Alias Name" class="form-label" />
                                                        <asp:Label ID="lblAlias_NameValue" runat="server" Text='<%# Bind("Alias_Name") %>' mode="view" class="form-control input" />
                                                        <asp:TextBox ID="txtAlias_Name" mode="edit" runat="server" Text='<%# Bind("Alias_Name") %>' MaxLength="100" class="form-control input" />
                                                        <asp:RequiredFieldValidator ID="rfvAlias_Name" runat="server" ControlToValidate="txtAlias_Name" ErrorMessage="Please enter IC Name information" Display="none" Enabled="false" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceAlias_Name" runat="Server" TargetControlID="rfvAlias_Name" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblStatus" runat="server" Text="Status" class="form-label" />
                                                        <asp:DropDownList ID="lstStatusCode" mode="edit" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" class="form-control input cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>' OnSelectedIndexChanged="lstStatusCode_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:Label ID="lblStatusValue" runat="server" Text='<%# Bind("Status_Desc") %>' mode="view" class="form-control input" />
                                                    </div>
                                                    <div class="col-12">
                                                        <asp:Label ID="lblOrgStruct" runat="server" Text="Company" class="form-label" />
                                                        <asp:HiddenField ID="txtOrgStruct" runat="server" Value='<%# Bind("OrgStruct_Code") %>' OnValueChanged="txtOrgStruct_OnValueChanged" />
                                                        <asp:DropDownList ID="lstOrgStruct" mode="edit" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="form-control input cssDropdownMandatory" OnDataBound="lstOrgStruct_DataBound" OnSelectedIndexChanged="lstOrgStruct_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvOrgStruct" runat="server" ControlToValidate="lstOrgStruct" ErrorMessage="Please enter Company Code" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceOrgStruct" runat="Server" TargetControlID="rfvOrgStruct" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:Label ID="lblOrgStructValue" runat="server" Text='<%# Bind("OrgStruct_Short_Name") %>' mode="view" CssClass="form-control input" />
                                                    </div>
                                                    <div class="col-12">
                                                        <asp:Label ID="lblDepartment" runat="server" Text="Department" class="form-label" />
                                                        <asp:HiddenField ID="txtDepartment" runat="server" Value='<%# Bind("Department_Code") %>' OnValueChanged="txtDepartment_OnValueChanged" />
                                                        <asp:DropDownList ID="lstDepartment" mode="edit" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Dept_Description" DataValueField="Dept_Code" class="form-control input cssDropdownMandatory" OnDataBound="lstDepartment_DataBound" AutoPostBack="true" OnSelectedIndexChanged="lstDepartment_SelectedIndexChanged" />
                                                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please enter Department" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:Label ID="lblDepartmentValue" runat="server" Text='<%# Bind("Department_Desc") %>' mode="view" CssClass="form-control input" />
                                                    </div>
                                                    <div class="col-12">
                                                        <asp:Label ID="lblDesignation" runat="server" Text="Position" class="form-label" />
                                                        <asp:Label ID="lblDesignationValue" runat="server" Text='<%# Bind("Designation") %>' mode="view" CssClass="form-control input" />
                                                        <asp:TextBox ID="txtDesignation" mode="edit" runat="server" Text='<%# Bind("Designation") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                                                        <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="txtDesignation" ErrorMessage="Please enter Position" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceDesignation" runat="Server" TargetControlID="rfvDesignation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-8">
                                                        <asp:Label ID="lblHOD" runat="server" Text="HOD" class="form-label" />
                                                        <asp:Label ID="lblHODValue" runat="server" Text='<%# Bind("HOD_Name") %>' mode="view" CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtHOD" runat="server" Value='<%# Bind("HOD_ID") %>' OnValueChanged="txtHOD_OnValueChanged" />
                                                        <asp:DropDownList ID="lstHOD" mode="edit" runat="server" DataSourceID="dtsHODList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstHOD_DataBound" />
                                                        <asp:RequiredFieldValidator ID="rfvHOD" runat="server" ControlToValidate="lstHOD" ErrorMessage="Please select HOD" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceHOD" runat="Server" TargetControlID="rfvHOD" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:CheckBox ID="chkFilteredByDept" mode="edit" runat="server" Text="Filter by Department" Checked="false" AutoPostBack="true" OnCheckedChanged="chkFilteredByDept_CheckedChanged" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblPositionType" runat="server" Text="Position Type" class="form-label" />
                                                        <asp:HiddenField ID="txtPositionType" runat="server" Value='<%# Bind("PositionType_Code") %>' OnValueChanged="txtPositionType_OnValueChanged" />
                                                        <asp:DropDownList ID="lstPositionType" mode="edit" runat="server" DataSourceID="dtsPositionTypeList" DataTextField="Description" DataValueField="Code" class="form-control input cssDropdownMandatory" OnDataBound="lstPositionType_DataBound" OnSelectedIndexChanged="lstPositionType_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvPositionType" runat="server" ControlToValidate="lstPositionType" ErrorMessage="Please select Position Type" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vcePositionType" runat="Server" TargetControlID="rfvPositionType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:Label ID="lblPositionTypeValue" runat="server" Text='<%# Bind("PositionType_Desc") %>' mode="view" CssClass="form-control input" />
                                                    </div>
                                                    <div class="col-12 col-lg-8">
                                                        <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" class="form-label" />
                                                        <asp:HiddenField ID="txtReportingTo" runat="server" Value='<%# Bind("ReportingTo_ID") %>' />
                                                        <asp:DropDownList ID="lstReportingTo" mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstReportingTo_DataBound" />
                                                        <asp:RequiredFieldValidator ID="rfvReportingTo" runat="server" ControlToValidate="lstReportingTo" ErrorMessage="Please select Reporting To" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceReportingTo" runat="Server" TargetControlID="rfvReportingTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:Label ID="lblReportingToValue" runat="server" Text='<%# Bind("ReportingTo_Name") %>' mode="view" CssClass="form-control input" />
                                                    </div>
                                                    <div runat="server" id="trEmpGroup" class="col-12 col-lg-4">
                                                        <asp:Label ID="lblEmpGroup" runat="server" Text="Group" class="form-label" />
                                                        <asp:Label ID="lblEmpGroupValue" runat="server" Text='<%# Bind("Employee_Group") %>' mode="view" CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtEmpGroup" runat="server" Value='<%# Bind("Employee_Group")%>' OnValueChanged="txtEmpGroup_OnValueChanged" />
                                                        <asp:DropDownList ID="lstEmpGroup" runat="server" class="form-control input cssDropdownMandatory" mode="edit" DataTextField="ID" DataValueField="ID" DataSourceID="dtsEmployeeGroups" OnDataBound="lstEmpGroup_DataBound" />
                                                        <asp:RequiredFieldValidator ID="rfvEmpGroup" runat="server" ControlToValidate="lstEmpGroup" ErrorMessage="Please select Employee Group" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEmpGroup" runat="Server" TargetControlID="rfvEmpGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-8" style='<%# If(Visible_ReportingTo_Secondary, "display:block;", "display:none;") %>'>
                                                        <asp:Label ID="lblReportingTo_Sec" runat="server" Text="Supervisor 2" class="form-label" />
                                                        <asp:HiddenField ID="txtReportingTo_Sec" runat="server" Value='<%# Bind("ReportingToSec_ID") %>' />
                                                        <asp:DropDownList ID="lstReportingTo_Sec" mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID"  class="form-control input" OnDataBound="lstReportingTo_DataBound" />

                                                        <asp:Label ID="lblReportingToSecValue" runat="server" Text='<%# Bind("ReportingToSec_Name") %>' mode="view" CssClass="form-control input" />
                                                    </div>
                                                  


                                                    <div class="col-12">
                                                        <asp:Label ID="lblLocation" runat="server" Text="Location" class="form-label" />
                                                        <asp:Label ID="lblLocationValue" runat="server" Text='<%# Bind("Location") %>' mode="view" CssClass="form-control input" />
                                                        <asp:Panel runat="server" ID="pnlLocation" Visible="false">
                                                            <asp:TextBox ID="txtLocation" mode="edit" runat="server" Text='<%# Bind("Location") %>' MaxLength="30" class="form-control input cssTextBoxMandatory" />
                                                            <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" mode="edit" ErrorMessage="Please enter Location" Display="none" Enabled="false" />
                                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        </asp:Panel>
                                                        <asp:Panel runat="server" ID="pnlLocationWithMaster" Visible="false">
                                                            <div class="input-group">
                                                                <asp:DropDownList ID="lstLocationMaster" DataSourceID="dtsLocationList" runat="server" mode="edit" DataTextField="Description" DataValueField="Location_ID" class="form-control input cssDropdownMandatory" OnDataBound="lstLocationMaster_DataBound" AutoPostBack="true" />
                                                                <div class="input-group-append">
                                                                    <UserDefined:GridPopup ID="gppUser"
                                                                        Popup_URL="popup_pages/LocationList.aspx"
                                                                        Popup_WindowName="UserWindow"
                                                                        Popup_Width="790px"
                                                                        Popup_Height="485px"
                                                                        Popup_Left="100px"
                                                                        Popup_Top="100px"
                                                                        Parameter_Value1="System"
                                                                        Button_CSS="cssButtonPopUp"
                                                                        Button_Text="More Location"
                                                                        AutoPostBack="True"
                                                                        TargetControlID="cphBody_frmEmployee_tcEmployee_tpEmployeeDetail_txtLocationMaster"
                                                                        runat="server" />

                                                                </div>
                                                            </div>
                                                            <asp:HiddenField ID="txtLocationMaster" runat="server" Value='<%# Bind("Location_Code")%>' OnValueChanged="txtLocationMaster_OnValueChanged" />

                                                            <asp:RequiredFieldValidator ID="rfvLocationMaster" runat="server" ControlToValidate="lstLocationMaster" ErrorMessage="Please enter Location" Display="none" Enabled="false" />
                                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceLocationMaster" runat="Server" TargetControlID="rfvLocationMaster" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        </asp:Panel>
                                                    </div>
                                                    <div class="col-12 col-md-8" id="trBankAccountStatus" runat="server">
                                                        <div>
                                                            <asp:Label ID="Label3" runat="server" Text="Bank Account Status" class="form-label" />
                                                            <div class="input-group">
                                                                <asp:Label ID="lbBankAccountStatus" runat="server" CssClass="form-control input" Text='<%# Bind("BankAccount_Status_Desc") %>' />
                                                                <div class="input-group-append">
                                                                    <asp:Button ID="btnConfirmBankACStatus" runat="server" Text="Set Confirm" ToolTip="Set Bank Account status to 'Confirmed' for employee that doesn't require email" OnClick="btnConfirmBankACStatus_Click" Style="border-radius: 0;" />
                                                                    <asp:Button ID="btnReminderReset" runat="server" Text="Reset Reminder" Style="border-radius: 0px 4px 4px 0px;" ToolTip="Reset the Email reminder for bank account confirmation of employee" OnClick="btnReminderReset_Click" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-12 col-md-8">
                                                        <asp:Label ID="lblBank_Account_Name" runat="server" Text="Bank Account Name" class="form-label" />
                                                        <asp:Label ID="txtBank_Account_NameValue" class="lblBank" runat="server" Text='<%# Bind("Bank_Account_Name") %>' mode="view" CssClass="form-control input" />
                                                        <asp:TextBox ID="txtBank_Account_Name" mode="edit" runat="server" Text='<%# Bind("Bank_Account_Name") %>' MaxLength="100" class="form-control input cssTextBoxMandatory" />
                                                        <asp:RequiredFieldValidator ID="rfvBank_Account_Name" runat="server" ControlToValidate="txtBank_Account_Name" ErrorMessage="Please enter Bank Account Name information" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_Name" runat="Server" TargetControlID="rfvBank_Account_Name" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:HiddenField ID="txtBank_Account_Name_Default" runat="server" Value='<%# Bind("Bank_Account_Name") %>'></asp:HiddenField>
                                                    </div>
                                                    <div class="col-sm-12 col-md-4" id="trBankAccountNo" runat="server">
                                                        <asp:Label ID="lblBank_Account_No" runat="server" Text="Bank Account No" class="form-label" />
                                                        <asp:Label ID="txtBank_Account_NoValue" runat="server" class="form-control input" Text='<%# Bind("Bank_Account_No")%>' mode="view" />
                                                        <asp:TextBox ID="txtBank_Account_No" mode="edit" runat="server" Text='<%# Bind("Bank_Account_No")%>' MaxLength="30" class="form-control input cssTextBox" />
                                                        <asp:HiddenField ID="txtBank_Account_No_Default" runat="server" Value='<%# Bind("Bank_Account_No") %>'></asp:HiddenField>
                                                        <asp:RequiredFieldValidator ID="rfvBank_Account_No" runat="server" ControlToValidate="txtBank_Account_No" ErrorMessage="Please enter Bank Account No information" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_No" runat="Server" TargetControlID="rfvBank_Account_No" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-md-6" id="trBankAccountBankCode" runat="server">
                                                        <asp:Label ID="lblBank_Account_BankCode" runat="server" Text="Bank" class="form-label" />
                                                        <asp:Label ID="Label1" runat="server" class="lblBank" Text='<%# Bind("Bank_Account_BranchCode") %>' mode="view" CssClass="form-control input" />
                                                        <asp:HiddenField ID="txtBank_Account_BranchCodeValue" runat="server" Value='<%# Bind("Bank_Account_BranchCode")%>' />
                                                        <asp:DropDownList ID="lstBank_Account_Bank_Code" runat="server" mode="edit" DataSourceID="dtsBankList" DataTextField="DisplayName" DataValueField="Branch_Code" class="form-control input cssDropdown" OnDataBound="lstBankAccountBankCode_DataBound" OnSelectedIndexChanged="lstBankAccountBankCode_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvBank_Account_BankCode" runat="server" ControlToValidate="lstBank_Account_Bank_Code" ErrorMessage="Please select Bank Code information" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_BankCode" runat="Server" TargetControlID="rfvBank_Account_BankCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:HiddenField ID="txtBank_Account_Bank_Code" runat="server" Value='<%# Bind("Bank_Account_BankCode") %>'></asp:HiddenField>
                                                        <asp:HiddenField ID="txtBank_Account_Branch_Code" runat="server" Value='<%# Bind("Bank_Account_BranchCode") %>'></asp:HiddenField>
                                                        <asp:HiddenField ID="txtBank_Account_Bank_Code_Default" runat="server" Value='<%# Bind("Bank_Account_BankCode") %>'></asp:HiddenField>
                                                        <asp:HiddenField ID="txtBank_Account_Branch_Code_Default" runat="server" Value='<%# Bind("Bank_Account_BranchCode") %>'></asp:HiddenField>
                                                    </div>
                                                    <div id="trBankAccountBranchCode" runat="server" class="col-12 col-md-6">
                                                        <asp:Label ID="lblBank_Account_BranchCode" runat="server" Text="Branch" class="form-label" />
                                                        <asp:Label ID="Label2" runat="server" class="form-control input" Text='<%# Bind("Bank_Account_ACHBranchCode") %>' mode="view" />
                                                        <asp:HiddenField ID="txtBank_Account_ACHBranchCodeValue" runat="server" Value='<%# Bind("Bank_Account_ACHBranchCode")%>' />
                                                        <asp:DropDownList ID="lstBank_Account_Branch_Code" mode="edit" runat="server" DataSourceID="dtsBankBranchList" DataTextField="DisplayName" DataValueField="ACHBranch_Code" Style="width: 100%;" class="form-control input cssDropdown" OnDataBound="lstBankAccountBranchCode_DataBound" OnSelectedIndexChanged="lstBankAccountBranchCode_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvBank_Account_BranchCode" runat="server" ControlToValidate="lstBank_Account_Branch_Code" ErrorMessage="Please select Branch Code information" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_BranchCode" runat="Server" TargetControlID="rfvBank_Account_BranchCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankAccountDetails">
                                                        <div class="row">
                                                            <div class="col-12">
                                                                <asp:Label ID="lblBankName" runat="server" Text="Bank Name" class="form-label" />
                                                                <asp:Label ID="txtBank_Account_Bank_Name" runat="server" class="form-control input"></asp:Label>
                                                            </div>
                                                            <div class="col-12">
                                                                <asp:Label ID="lblACHBankCode" runat="server" Text="ACH Bank Code" class="form-label" />
                                                                <asp:Label ID="txtBank_Account_ACHBank_Code" runat="server" class="form-control input"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                    <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankBranchAccountDetails">
                                                        <div class="row">
                                                            <div class="col-12">
                                                                <asp:Label ID="lblBranchName" runat="server" Text="Branch Name" class="form-label" />
                                                                <asp:Label ID="txtBank_Account_Branch_Name" runat="server" class="form-control input"></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-md-6">
                                                                <asp:Label ID="lblBranchCode" runat="server" Text="Branch Code" class="form-label" />
                                                                <asp:Label ID="txtBank_Account_ACHBranch_Code" class="form-control input" runat="server" Text='<%# Bind("Bank_Account_ACHBranchCode") %>'></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-md-6">
                                                                <asp:Label ID="lblSwiftCode" runat="server" Text="Swift Code" class="form-label" />
                                                                <asp:Label ID="txtBank_Account_Swift_Code" class="form-control input" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                    <div class="col-12" style="padding-bottom: 5px;">
                                                        <asp:Label ID="lblRemarks" runat="server" Text="Remarks" class="form-label" />
                                                        <asp:Label ID="lblRemarksValue" runat="server" Text='<%# Bind("Remarks") %>' Height="50px" mode="view" CssClass="form-control input" />
                                                        <asp:TextBox ID="txtRemarks" mode="edit" runat="server" Text='<%# Bind("Remarks") %>' MaxLength="2000" class="form-control input cssTextBox" TextMode="MultiLine" Height="50px" />
                                                        <asp:HiddenField ID="txtRequiredEmail" runat="server" Value='<%# Bind("Required_Email")%>' OnValueChanged="txtRequiredEmail_OnValueChanged" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblPseudoID" runat="server" Text="Pseudo ID" Style="display: none" class="form-label" />
                                                        <asp:TextBox ID="txtPseudoID" runat="server" Text='<%# Bind("Pseudo_ID") %>' MaxLength="12" class="form-control input" Style="display: none" />
                                                        <%-- Code Validation --%>
                                                        <asp:RegularExpressionValidator runat="server" ID="revPseudoID" ControlToValidate="txtPseudoID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" Enabled="false" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vcePseudoID" runat="Server" TargetControlID="revPseudoID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblCommencementDate" runat="server" Text="Commencement Date" class="form-label" />
                                                        <asp:TextBox ID="txtCommencementDate" runat="server" MaxLength="11" Text='<%# Bind("Commencement_Date") %>' class="form-control input date cssTextBoxReadOnly" ReadOnly="True" autocomplete="off" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-12 col-md-6">
                                                <div class="row">
                                                    <div class="col-12 col-lg-6">
                                                        <asp:Label ID="lblJoinedDate" runat="server" Text="Joined Date" class="form-label" />
                                                        <asp:Label ID="lblJoinedDateValue" runat="server" Text='<%# Bind("Joined_Date") %>' mode="view" class="form-control input" />
                                                        <asp:TextBox ID="txtJoinedDate" mode="edit" runat="server" MaxLength="11" Text='<%# Bind("Joined_Date") %>' class="form-control input datetimepicker cssTextBoxMandatory" OnTextChanged="txtJoinedDate_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                                        <%-- Active From Validation --%>
                                                        <ajaxToolkit:CalendarExtender ID="cexJoinedDate" runat="server" PopupButtonID="imgCalJoinedDate" TargetControlID="txtJoinedDate" CssClass="cssCal" />
                                                        <asp:Image ID="imgCalJoinedDate" mode="edit" Style="display: none;" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                                                        <asp:CustomValidator ID="cvJoinedDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvJoinedDate_OnServerValidate" Display="None" ControlToValidate="txtJoinedDate" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDate" runat="Server" TargetControlID="cvJoinedDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:RequiredFieldValidator ID="rfvJoinedDate" runat="server" ControlToValidate="txtJoinedDate" ErrorMessage="Please enter Joined Date" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDateRequired" runat="Server" TargetControlID="rfvJoinedDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-6">
                                                        <asp:Label ID="lblOfficialLastDate" runat="server" Text="Official Last Date" class="form-label" />
                                                        <asp:Label ID="lblOfficialLastDateValue" runat="server" Text='<%# Bind("OfficialLast_Date") %>' mode="view" class="form-control input" />
                                                        <asp:TextBox ID="txtOfficialLastDate" mode="edit" runat="server" MaxLength="11" Text='<%# Bind("OfficialLast_Date") %>' class="form-control input datetimepicker cssTextBox" OnTextChanged="txtOfficialLastDate_OnTextChanged" AutoPostBack="true" autocomplete="off" />
                                                        <ajaxToolkit:CalendarExtender ID="cexOfficialLastDate" runat="server" PopupButtonID="imgCalOfficialLastDate" TargetControlID="txtOfficialLastDate" CssClass="cssCal" />
                                                        <asp:Image ID="imgCalOfficialLastDate" mode="edit" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />
                                                        <asp:CustomValidator ID="cvOfficialLastDate" runat="server" ErrorMessage="Please enter Official Last Date in dd/mmm/yyyy format" OnServerValidate="cvOfficialLastDate_OnServerValidate" Display="None" ControlToValidate="txtOfficialLastDate" ValidateEmptyText="true" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceOfficialLastDate" runat="Server" TargetControlID="cvOfficialLastDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-md-6">
                                                        <asp:Label ID="lblADAccount" runat="server" Text="AD Account" class="form-label" />
                                                        <asp:Label ID="lblADAccountValue" runat="server" Text='<%# Bind("AD_Account") %>' mode="view" CssClass="form-control input" />
                                                        <asp:TextBox ID="txtADAccount" mode="edit" runat="server" Text='<%# Bind("AD_Account") %>' MaxLength="50" class="form-control input cssTextBox" ReadOnly="true" />
                                                        <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount" runat="Server" TargetControlID="rfvADAccount" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-6">
                                                        <asp:Label ID="lblPhysicalLastDate" runat="server" Text="Physical Last Date" class="form-label" />
                                                        <asp:Label ID="lblPhysicalLastDateValue" runat="server" Text='<%# Bind("PhysicalLast_Date") %>' mode="view" class="form-control input" />
                                                        <asp:TextBox ID="txtPhysicalLastDate" runat="server" MaxLength="11" Text='<%# Bind("PhysicalLast_Date") %>' class="form-control input datetimepicker cssTextBox" OnTextChanged="txtPhysicalLastDate_OnTextChanged" AutoPostBack="true" mode="edit" autocomplete="off" />
                                                        <ajaxToolkit:CalendarExtender ID="cexPhysicalLastDate" runat="server" PopupButtonID="imgCalPhysicalLastDate" TargetControlID="txtPhysicalLastDate" CssClass="cssCal" />
                                                        <asp:Image ID="imgCalPhysicalLastDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" mode="edit" Style="display: none;" />
                                                        <asp:CustomValidator ID="cvPhysicalLastDate" runat="server" ErrorMessage="Please enter Physical Last Date in dd/mmm/yyyy format" OnServerValidate="cvPhysicalLastDate_OnServerValidate" Display="None" ControlToValidate="txtPhysicalLastDate" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vcePhysicalLastDate" runat="Server" TargetControlID="cvPhysicalLastDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <% If CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox).Text <> "" Then %>
                                                        <asp:HiddenField ID="txtResignationEmail" runat="server" Value='<%# Bind("Enable_Resignation_Email")%>' OnValueChanged="txtResignationEmail_OnValueChanged" />
                                                        <asp:CheckBox ID="chkResignationEmail" runat="server" Text="Enable Resignation Email" AutoPostBack="true" OnCheckedChanged="chkResignationEmail_Changed" />
                                                        <% End If%>
                                                    </div>
                                                    <div class="col-12" style="margin-top: 15px;">
                                                        <asp:CheckBox ID="chkRequiredEmail" runat="server" Text="Please untick if no email is required" Checked="true" AutoPostBack="true" OnCheckedChanged="chkRequiredEmail_CheckedChanged" />
                                                        <UserDefined:EmployeeEmailBrowse ID="ctrEmployeeEmailBrowse" runat="server" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblExtNumber" runat="server" Text="Ext" class="form-label" />
                                                        <asp:HiddenField ID="txtExtNumber" runat="server" Value='<%# Bind("Ext_Number")%>' OnValueChanged="txtExtNumber_OnValueChanged" />
                                                        <asp:DropDownList ID="lstExtNumber" mode="edit" DataSourceID="dtsTelpNo" runat="server" DataTextField="Ext_No" DataValueField="Ext_No" class="form-control input cssDropdown" OnDataBound="lstExtNumber_DataBound" OnSelectedIndexChanged="lstExtNumber_SelectedIndexChanged" AutoPostBack="true" />
                                                        <asp:RequiredFieldValidator ID="rfvExtNumber" runat="server" ControlToValidate="lstExtNumber" ErrorMessage="Please enter Ext Number" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceExtNumber" runat="Server" TargetControlID="rfvExtNumber" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                        <asp:Label ID="lblExtNumberValue" runat="server" Text='<%# Bind("Ext_Number") %>' mode="view" CssClass="form-control input" />
                                                        <asp:CheckBox ID="chkExtNumberAll" mode="edit" runat="server" Checked="true" Text="Show All" OnCheckedChanged="chkExtNumberAll_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblDID" runat="server" Text="DID" class="form-label" />
                                                        <asp:Label ID="lblDIDValue" runat="server" Text='<%# Bind("DID_Number") %>' mode="view" CssClass="form-control input" />
                                                        <asp:TextBox ID="txtDIDNumber" mode="edit" runat="server" Text='<%# Bind("DID_Number") %>' MaxLength="10" class="form-control input cssTextBoxReadOnly" ReadOnly="true" />
                                                        <asp:RequiredFieldValidator ID="rfvDID" runat="server" ControlToValidate="txtDIDNumber" ErrorMessage="Please enter DID Number" Display="none" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="VCEDID" runat="Server" TargetControlID="rfvDID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                                    </div>
                                                    <div class="col-12 col-lg-4">
                                                        <asp:Label ID="lblMobilePhone" runat="server" Text="Mobile Phone" class="form-label" />
                                                        <asp:Label ID="lblMobilePhoneValue" runat="server" Text='<%# Bind("Phone_Number")%>' mode="view" class="form-control input" />
                                                        <asp:TextBox ID="txtMobilePhone" runat="server" Text='<%# Bind("Phone_Number") %>' MaxLength="20" class="form-control input cssTextBox" mode="edit" />
                                                    </div>
                                                    <UserDefined:Card runat="server" ID="ucBuildingCard" />
                                                    <UserDefined:Card runat="server" ID="ucEmpCard" />
                                                    <div class="col-12">
                                                        <asp:Panel ID="pnlLockerBrowse" runat="server">
                                                            <UserDefined:EmployeeLockerBrowse ID="ctrEmployeeLockerBrowse" runat="server" />
                                                        </asp:Panel>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--<div class="col-12">
                                <div class="panel custom-panel">
                                    <div class="panel-heading">
                                        <label class="switch">
                                            <input type="checkbox" data-toggle="collapse" checked="checked" data-target="#collapse-IT" />
                                            <div>
                                                <span></span>
                                            </div>
                                        </label>
                                        IT Setup


                                    </div>
                                    <div id="collapse-IT" class="panel-body collapse show">
                                        <div class="row">
                                        </div>
                                    </div>
                                </div>
                            </div>--%>
                            <%--<div class="col-12">
                                <div class="panel custom-panel">
                                    <div class="panel-heading">
                                        <label class="switch">
                                            <input type="checkbox" data-toggle="collapse" checked="checked" data-target="#collapse-Bank" />
                                            <div>
                                                <span></span>
                                            </div>
                                        </label>
                                        Bank Account Information

                                    </div>
                                    <div id="collapse-Bank" class="panel-body collapse show">



                                       <div class="row">
                                          

                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-md-6">

                                            </div>


                                            <div class="col-sm-12 col-md-6" id="trBankAccountNo" runat="server" style="padding-bottom: 5px;">

                                            </div>



                                        </div>
                                        <div class="row">
                                            <asp:Panel class="col-12 col-md-6" ID="Panel1" runat="server" mode="edit">
                                                <div runat="server" id="trBankAccountBankCode">

                                                </div>
                                            </asp:Panel>
                                            <asp:Panel class="col-12 col-md-6" ID="pnlBranchDetailEdit" runat="server" mode="edit">
                                                <div id="trBankAccountBranchCode" runat="server">
                                              
                                    </div>
                                            </asp:Panel>
                                        </div>
                                        <div class="row">
                                            <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankAccountDetails">
                                                <div class="row">
                                                   
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel class="col-12 col-md-6" runat="server" ID="pnlBankBranchAccountDetails">
                                                <div class="row">
                                                    
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </div>--%>
                        </div>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="tpApplication" runat="server" HeaderText="System Access" Width="100%">
                    <ContentTemplate>
                        <div id="divEmpApp">
                            <asp:Label ID="lblAccess" runat="server" Text="Existing Access Granted" class="form-label" />
                            :
                            <br />
                            <UserDefined:CustomGridview ID="GvwApplication" runat="server"
                                DataSourceID="dtsApplication"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="True"
                                PageSize="20"
                                DataKeyNames="Application Name"
                                AllowSorting="False"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:BoundField DataField="Application Name" HeaderText="System Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="350px" />
                                    <asp:BoundField DataField="Role" HeaderText="Role" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />
                                </Columns>
                            </UserDefined:CustomGridview>
                            <br />
                            <asp:Label ID="lblOutstanding" runat="server" Text="Outstanding Access Requested" class="form-label" />
                            :
                            <br />
                            <UserDefined:CustomGridview ID="gvwOutstanding" runat="server"
                                DataSourceID="dtsOutstanding"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="True"
                                PageSize="30"
                                DataKeyNames="Request_Sys_No"
                                AllowSorting="False"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:BoundField DataField="System_Description" HeaderText="System" SortExpression="System_Description" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="350px" />
                                    <asp:BoundField DataField="Request_Type_Desc" HeaderText="Request Type" SortExpression="Request_Type_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Status_Desc" HeaderText="Status" SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Creation_Date" HeaderText="Request Date" SortExpression="Creation_Date" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="Navigate_URL" HeaderText="Navigate_URL Date" SortExpression="Navigate_URL" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~" DataNavigateUrlFields="" Visible="false" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="System_Code" HeaderText="System_Code Date" SortExpression="System_Code" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~" DataNavigateUrlFields="Navigate_URL,System_Code,User_ID,Request_Sys_No" Visible="false" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="User_ID" HeaderText="User_ID" SortExpression="User_ID" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~" DataNavigateUrlFields="Navigate_URL,System_Code,User_ID,Request_Sys_No" Visible="false" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="Request_Sys_No" HeaderText="Request_Sys_No" SortExpression="Request_Sys_No" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~" DataNavigateUrlFields="Navigate_URL,System_Code,User_ID,Request_Sys_No" Visible="false" />
                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                            <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </UserDefined:CustomGridview>
                        </div>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="tpItem" runat="server" HeaderText="Item" Width="100%">
                    <ContentTemplate>
                        <div id="divEmpItem">
                            <asp:Label ID="lblItemIT" runat="server" Text="IT Item" class="form-label" />
                            :
                            <br />
                            <UserDefined:CustomGridview ID="gvwItemITHD" runat="server"
                                DataSourceID="dtsItemITHD"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="True"
                                PageSize="10"
                                DataKeyNames="Request_SysNo"
                                AllowSorting="False"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:BoundField DataField="Request_RefNo" HeaderText="Request Ref No" SortExpression="Request_RefNo" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Item_Desc" HeaderText="Item" SortExpression="Item_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ItemCategory_Desc" HeaderText="Item Category" SortExpression="ItemCategory_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Item_Info" HeaderText="Item Info" SortExpression="Item_Info" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />
                                    <asp:BoundField DataField="Status_Desc" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Issued_Date" HeaderText="Issued Date" SortExpression="Issued_Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:BoundField DataField="Return_Date" HeaderText="Return/ Damage/ Lost Date" SortExpression="Return_Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="ItemProvider_Desc" HeaderText="Item Provider" SortExpression="ItemProvider_Desc" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}" DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible="false" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="LastUpdated_Date" HeaderText="Update Date" SortExpression="LastUpdated_Date" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}" DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible="false" />
                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                            <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </UserDefined:CustomGridview>
                            <br />
                            <br />
                            <asp:Label ID="lblItemHRADM" runat="server" Text="Admin Item" class="form-label" />
                            :
                            <br />
                            <UserDefined:CustomGridview ID="gvwItemHRADM" runat="server"
                                DataSourceID="dtsItemHRADM"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="True"
                                PageSize="10"
                                DataKeyNames="Request_SysNo"
                                AllowSorting="False"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:BoundField DataField="Request_RefNo" HeaderText="Request Ref No" SortExpression="Request_RefNo" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Item_Desc" HeaderText="Item" SortExpression="Item_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ItemCategory_Desc" HeaderText="Item Category" SortExpression="ItemCategory_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Item_Info" HeaderText="Item Info" SortExpression="Item_Info" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />
                                    <asp:BoundField DataField="Status_Desc" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Issued_Date" HeaderText="Issued Date" SortExpression="Issued_Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:BoundField DataField="Return_Date" HeaderText="Return/ Damage/ Lost Date" SortExpression="Return_Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="ItemProvider_Desc" HeaderText="Item Provider" SortExpression="ItemProvider_Desc" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}" DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible="false" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="LastUpdated_Date" HeaderText="Update Date" SortExpression="LastUpdated_Date" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}" DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible="false" />
                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                            <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </UserDefined:CustomGridview>
                            <br />
                            <br />
                            <asp:Label ID="lblItemCORSEC" runat="server" Text="BankToken Item" class="form-label" />
                            :
                            <br />
                            <UserDefined:CustomGridview ID="gvwItemCORSEC" runat="server"
                                DataSourceID="dtsItemCORSEC"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="True"
                                PageSize="10"
                                DataKeyNames="Request_SysNo"
                                AllowSorting="False"
                                EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:BoundField DataField="Request_RefNo" HeaderText="Request Ref No" SortExpression="Request_RefNo" HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <asp:BoundField DataField="Item_Desc" HeaderText="Item" SortExpression="Item_Desc" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ItemCategory_Desc" HeaderText="Item Category" SortExpression="ItemCategory_Desc" HeaderStyle-HorizontalAlign="Center" Visible="false" />
                                    <asp:BoundField DataField="Item_Info" HeaderText="Item Info" SortExpression="Item_Info" HeaderStyle-HorizontalAlign="Center" HtmlEncode="false" />
                                    <asp:BoundField DataField="Status_Desc" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="Issued_Date" HeaderText="Issued Date" SortExpression="Issued_Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:BoundField DataField="Return_Date" HeaderText="Return/ Damage/ Lost Date" SortExpression="Return_Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="10%" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="ItemProvider_Desc" HeaderText="Item Provider" SortExpression="ItemProvider_Desc" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}" DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible="false" />
                                    <asp:HyperLinkField Target="_blank" DataTextField="LastUpdated_Date" HeaderText="Update Date" SortExpression="LastUpdated_Date" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}" DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible="false" />
                                    <asp:TemplateField HeaderText="View" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                            <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
                                            <asp:LinkButton ID="btnViewDetail" Text="View Detail" runat="server" CausesValidation="false" Font-Underline="true" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </UserDefined:CustomGridview>
                        </div>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="tpHistory" runat="server" HeaderText="Profile History" Width="100%">
                    <ContentTemplate>
                        <div id="divEmpProfileHistory">
                            <asp:Label ID="lblEmpProfileHistory" runat="server" Text="History of Employee Profile Changed" class="form-label" />
                            :
                            <br />
                            <UserDefined:CustomGridview ID="gvwEmpProfileHistory" runat="server"
                                DataSourceID="dtsEmpProfileHistory"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="false"
                                DataKeyNames="Emp_Id"
                                PageSize="20"
                                AllowSorting="False"
                                EmptyDataText="There is no record found"
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:BoundField DataField="ModifiedDate" HeaderText="Date" HeaderStyle-HorizontalAlign="Center" DataFormatString="{0:dd-MM-yyyy HH:mm}" HtmlEncode="false" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="Field" HeaderText="Field" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="FromValue" HeaderText="From Value" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ToValue" HeaderText="To Value" HeaderStyle-HorizontalAlign="Center" />
                                    <asp:BoundField DataField="ModifiedBy" HeaderText="Modified By" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="120px" />
                                    <asp:BoundField DataField="ModifiedType" HeaderText="Modified Type" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="150px" />

                                </Columns>
                            </UserDefined:CustomGridview>
                        </div>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
            </ajaxToolkit:TabContainer>
            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDeleteRejectedEmployee" runat="server" TargetControlID="btnDeleteRejectedEmployee" DisplayModalPopupID="mpeDeleteRejectedEmployee" />
            <ajaxToolkit:ModalPopupExtender ID="mpeDeleteRejectedEmployee" runat="server" TargetControlID="btnDeleteRejectedEmployee" PopupControlID="pnlDeleteRejectedEmployee" OkControlID="btnDeleteRejectedEmployeeOK" CancelControlID="btnDeleteRejectedEmployeeCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlDeleteRejectedEmployee" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblDeleteRejectedEmployeeTitle" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litDeleteRejectedEmployeeConfirmation" Text="Do you want to delete this record?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnDeleteRejectedEmployeeOK" runat="server" Text="Delete" class="cssButton" />
                                        <asp:Button ID="btnDeleteRejectedEmployeeCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteEmployee" DisplayModalPopupID="mpeDeleteEmployee" />
            <ajaxToolkit:ModalPopupExtender ID="mpeDeleteEmployee" runat="server" TargetControlID="btnDeleteEmployee" PopupControlID="pnlDeleteEmployee" OkControlID="btnDeleteEmployeeOK" CancelControlID="btnDeleteEmployeeCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlDeleteEmployee" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblDeleteEmployeeTitle" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litDeleteEmployeeConfirmation" Text="Do you want to delete this record?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnDeleteEmployeeOK" runat="server" Text="Delete" class="cssButton" />
                                        <asp:Button ID="btnDeleteEmployeeCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmUpdate" runat="server" TargetControlID="btnSaveEmployee" DisplayModalPopupID="mpeUpdateEmployee" />
            <ajaxToolkit:ModalPopupExtender ID="mpeUpdateEmployee" runat="server" TargetControlID="btnSaveEmployee" PopupControlID="pnlUpdateEmployee" OkControlID="btnUpdateEmployeeOK" CancelControlID="btnUpdateEmployeeCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlUpdateEmployee" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblUpdateEmployeeTitle" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litUpdateEmployeeConfirmation" Text="Are you sure to update this record?" />
                                <div class="d-flex modal-btn-panel">


                                    <div class="mx-auto">
                                        <asp:Button ID="btnUpdateEmployeeOK" runat="server" Text="Update" class="cssButton" />
                                        <asp:Button ID="btnUpdateEmployeeCancel" runat="server" Text="Cancel" class="cssButton" />

                                        <asp:Panel ID="pnlSilentUpdate" runat="server" Style="padding-top: 10px;">
                                            <asp:CheckBox ID="chkSilentUpdate" runat="server" Text="Silent Update without Email Notification" />
                                            <div>
                                                <span style="font-size: 10px; color: #e36d6d; line-height: 9px;">By choosing to suppress email notifications, no emails will be sent.<br />
                                                    Please ensure that relevant parties are informed of any updates manually if necessary.
                                                </span>
                                            </div>
                                        </asp:Panel>
                                    </div>


                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


            <asp:Button runat="server" ID="btnConfirmBankACStatusExtender" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeConfirmBankACStatus" runat="server" PopupControlID="pnlConfirmBankACStatus" TargetControlID="btnConfirmBankACStatusExtender" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlConfirmBankACStatus" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label7" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal3" Text="Are you sure to confirm the Bank Account information?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnConfirmBankACStatusOK" runat="server" Text="OK" class="cssButton" OnClick="btnConfirmBankACStatusOK_Click" />
                                        <asp:Button ID="btnConfirmBankACStatusCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnReminderResetExtender" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeReminderReset" runat="server" PopupControlID="pnlReminderReset" TargetControlID="btnReminderResetExtender" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlReminderReset" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label4" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal1" Text="Are you sure to reset the email reminder for Bank Account information?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnReminderResetOK" runat="server" Text="OK" class="cssButton" OnClick="btnReminderResetOK_Click" />
                                        <asp:Button ID="btnReminderResetCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Button runat="server" ID="btnModalPopUp" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeModalPopUp" runat="server" PopupControlID="pnlModalPopUp" TargetControlID="btnModalPopUp" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlModalPopUp" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label5" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="ltlModalPopUp" Text="" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnModalPopUpOK" runat="server" Text="OK" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <!-- Send Email -->
            <asp:Button runat="server" ID="btnPopupNoSendEmail" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeSendEmail" runat="server" TargetControlID="btnPopupNoSendEmail" PopupControlID="pnlSendEmail" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlSendEmail" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblSendEmailTitle" Text="Information" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litSendEmail" Text="Email Notification to IT will not be sent because employee's e-mail still not provided." />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnNoSendEmailOK" runat="server" Text="OK" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <% If CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox).Text <> "" Then %>
            <!-- Send Resignation Email -->
            <ajaxToolkit:ConfirmButtonExtender ID="btnResignationEmail" runat="server" TargetControlID="btnSaveEmployee" DisplayModalPopupID="mpeResignationEmail" />
            <ajaxToolkit:ModalPopupExtender ID="mpeResignationEmail" runat="server" TargetControlID="btnSaveEmployee" PopupControlID="pnlResignationEmail" OkControlID="btnResignationEmailOK" CancelControlID="btnResignationEmailCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlResignationEmail" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblResignationEmail" Text="Information" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="LitResignationEmail" Text="This action will send a resignation email notification." />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnResignationEmailOK" runat="server" Text="OK" class="cssButton" />
                                        <asp:Button ID="btnResignationEmailCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <% End If %>
            <!--confirmation UAM access -->
            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmationUamAccess" runat="server" TargetControlID="btnUAMAccess" DisplayModalPopupID="mpeConfirmationUamAccess" />
            <ajaxToolkit:ModalPopupExtender ID="mpeConfirmationUamAccess" runat="server" TargetControlID="btnUAMAccess" PopupControlID="pnlConfirmationUamAccess" OkControlID="btnConfirmationUamAccessOK" CancelControlID="btnConfirmationUamAccessCancel" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlConfirmationUamAccess" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblConfirmationUamAccess" Text="Information" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litConfirmationUamAccess" Text="Do you want to continue give UAM access?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnConfirmationUamAccessOK" runat="server" Text="OK" class="cssButton" OnClientClick="javascript:LockUnlockScreen();" />
                                        <asp:Button ID="btnConfirmationUamAccessCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <!-- Comfirmation to transfer department popup -->

            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmationTransfer" runat="server" TargetControlID="btnTransferSave" DisplayModalPopupID="mpeTransferWarning" />
            <ajaxToolkit:ModalPopupExtender ID="mpeTransferWarning" runat="server" TargetControlID="btnTransferSave" PopupControlID="pnlConfirmTransfer" BackgroundCssClass="cssPopupModalBackground" OkControlID="btnTransferWarningOK" CancelControlID="btnTransferWarningCancel" />
            <asp:Panel ID="pnlConfirmTransfer" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblConfirmTransfer" Text="Information" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litWarningMessage" Text="All existing system accesses (except default access) will be deactivated upon department transfer.<br /><br /> The employee will need to re-apply for access under the new department.<br /><br /> Do you want to proceed with the department transfer?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnTransferWarningOK" runat="server" Text="OK" class="cssButton" OnClick="btnTransferWarningOK_Click" CausesValidation="False" />
                                        <asp:Button ID="btnTransferWarningCancel" runat="server" Text="Cancel" class="cssButton" />

                                        <div style="padding-top: 10px;">
                                            <asp:CheckBox ID="chkSilentTransfer" runat="server" Text="Suppress sending Employee’s Department Transfer email notifications" />
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


            <asp:Button runat="server" ID="btnTransferSurpressNotificationWarning" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeTransferSurpressNotificationWarning" runat="server" PopupControlID="pnlTransferSurpressNotificationWarning" TargetControlID="btnTransferSurpressNotificationWarning" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlTransferSurpressNotificationWarning" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label8" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal4" Text="By choosing to suppress email notifications for the transfer department, you will need to manually inform the relevant parties (such as the Item Provider, HODs, and Employees). Are you sure you want to proceed?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnTransferSurpressNotificationWarningOK" runat="server" Text="OK" class="cssButton" OnClick="btnTransferSurpressNotificationWarningOK_Click" />
                                        <asp:Button ID="btnTransferSurpressNotificationWarningCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


            <asp:Button runat="server" ID="btnDeleteTransfer" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeTransferDelete" runat="server" TargetControlID="btnDeleteTransfer" PopupControlID="pnlDeleteTransfer" BackgroundCssClass="cssPopupModalBackground" />
            <asp:Panel ID="pnlDeleteTransfer" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="Label6" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="Literal2" Text="Continue to cancel?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnTransferDeleteOK" runat="server" Text="OK" class="cssButton" OnClick="btnTransferDeleteOK_Click" />
                                        <asp:Button ID="btnTransferDeleteCancel" runat="server" Text="Cancel" class="cssButton" />

                                        <div style="padding-top: 10px;">
                                            <asp:CheckBox ID="chkSilentTransferDelete" runat="server" Text="Silent Delete without Email Notification" />
                                        </div>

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
            <asp:UpdatePanel runat="server" ID="udpTimerSessionExpiration" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Timer runat="server" ID="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false" />
                    <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server" />
                    <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
                </ContentTemplate>
            </asp:UpdatePanel>
            <%-- Session Expiration: Timer End --%><%-- Session Extension: Timer Start --%>
            <asp:UpdatePanel runat="server" ID="udpTimerSessionExtension" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Timer runat="server" ID="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false" />
                    <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server" />
                </ContentTemplate>
            </asp:UpdatePanel>
            <%-- Session Extension: Timer End --%>
        </EditItemTemplate>
    </UserDefined:CustomFormView>
    <p id="empty-message" style="float: right">
    </p>

    <script type="text/javascript">    



        function ValidateDate(sender, args) {
            var txt = document.getElementById(sender.controltovalidate);
            args.IsValid = IsValidDate(txt);
        }



        function printDetails() {
            var html1 = $("#divEmpDetail").html();
            var html2 = $("#divEmpApp").html();
            var html3 = $("#divEmpItem").html();

            printElement(undefined, html1 + (html2 ? "<br/><br/>" + html2 : "") + (html3 ? "<br/><br/>" + html3 : ""));
        }
    </script>

</asp:Content>







