<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ApprovalHistoryReport.aspx.vb" Inherits="ApprovalHistoryReport" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


    <%-- select User --%>
    <asp:ObjectDataSource ID="dtsUserList" runat="server" SelectMethod="GetUserList" TypeName="UserManager"></asp:ObjectDataSource>

    <%-- select Employee --%>
    <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsServerList" runat="server" SelectMethod="GetServerList" TypeName="SystemAccessManager"></asp:ObjectDataSource>

    <%-- select Request --%>
    <asp:ObjectDataSource ID="dtsRequestList" runat="server" SelectMethod="GetRequestList" TypeName="ApprovalManager">
        <SelectParameters>
            <asp:ControlParameter Name="rStrRequestType" DefaultValue="System" Type="String" ControlID="lstType" PropertyName="SelectedValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Request Type --%>
    <asp:ObjectDataSource ID="dtsRequestClassification" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCLASSIFICATION" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" class="cssButtonMid" />
        </div>
    </div>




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
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblEmployee" runat="server" Text="Employee" />

                            <asp:DropDownList ID="lstEmployee" runat="server" DataSourceID="dtsEmployeeList" DataTextField="User_Name" DataValueField="User_ID" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblActionBy" runat="server" Text="Action By" />

                            <asp:DropDownList ID="lstActionBy" runat="server" DataSourceID="dtsUserList" DataTextField="User_Name" DataValueField="User_ID" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblRequest" runat="server" Text="Request ID" />

                            <asp:DropDownList ID="lstRequestID" runat="server" DataSourceID="dtsRequestList" DataTextField="Request_RefNo" DataValueField="Request_SysNo" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblType" runat="server" Text="Type" />

                            <asp:DropDownList ID="lstType" runat="server" class="cssDropdown form-control input" OnSelectedIndexChanged="lstType_SelectedIndexChanged" AutoPostBack="true" DataSourceID="dtsRequestClassification" DataValueField="Code" DataTextField="Description">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Panel runat="server" ID="pnlSystemList">

                                <asp:Label ID="lblSystem" runat="server" Text="Application" />

                                <asp:DropDownList ID="lstSystemList" runat="server" DataSourceID="dtsServerList" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />

                            </asp:Panel>
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <div class="row">
                                <div class="col-6">
                                    <asp:Label ID="lblSearchDateFrom" runat="server" Text="Date From" />

                                    <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" MaxLength="80" autocomplete="off" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                        TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:RequiredFieldValidator ID="rfvPeriodFrom" runat="server" ControlToValidate="txtSearchDateFrom" ErrorMessage="Please enter Search Date From" Display="None" Enabled="false" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFrom" runat="Server" TargetControlID="rfvPeriodFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />


                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSearchDateTo" runat="server" Text="Date To" />

                                    <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox form-control input datetimepicker" MaxLength="80" autocomplete="off" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                        TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:RequiredFieldValidator ID="rfvPeriodTo" runat="server" ControlToValidate="txtSearchDateTo" ErrorMessage="Please enter Search Date To" Display="None" Enabled="false" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodTo" runat="Server" TargetControlID="rfvPeriodTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                    <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                </div>
                            </div>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                    </div>

                    <div class="row">

                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
        <div class="cssSearchPanelDiv">
        </div>
    </asp:Panel>
</asp:Content>
