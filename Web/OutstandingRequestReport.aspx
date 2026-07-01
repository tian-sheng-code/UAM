<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="OutstandingRequestReport.aspx.vb" Inherits="OutstandingRequestReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnSend" runat="server" Text="Send" OnClick="btnSend_Click" class="cssButtonMid" />
            <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" OnClick="btnExportToExcel_Click" class="cssButtonMid" />
        </div>
    </div>


    <div class="accordion">
        <div class="card">
            <div class="card-header" id="headingOne">
                <h5 class="mb-0">
                    <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                    </button>

                </h5>
                <div class="btn_search_panel_wrap">
                    <asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblReportType" runat="server" Text="Report Type" />

                            <asp:DropDownList ID="lstReportType" runat="server" AutoPostBack="true" class="cssDropdownMandatory form-control input" OnSelectedIndexChanged="lstListType_SelectedIndexChanged">
                                <asp:ListItem Value=""></asp:ListItem>
                                <asp:ListItem Value="0">Request</asp:ListItem>
                                <asp:ListItem Value="1">Exit Clearance</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvReportType" runat="server" ControlToValidate="lstReportType" ErrorMessage="Please select list type" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceReportType" runat="Server" TargetControlID="rfvReportType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />




                        </div>
                        <div runat="server" id="trDay" class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblOutstandingDay" runat="server" Text="Outstanding Day(s)" />

                            <asp:TextBox ID="txtOutstandingDay" runat="server" Text='' MaxLength="12" class="cssTextBox form-control input" />
                            <%-- Code Validation --%>
                            <asp:RequiredFieldValidator ID="rfvOutstandingDay" runat="server" ControlToValidate="txtOutstandingDay" ErrorMessage="Please enter Outstanding Day information" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceOutstandingDay1" runat="Server" TargetControlID="rfvOutstandingDay" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:RegularExpressionValidator runat="server" ID="revOutstandingDay" ControlToValidate="txtOutstandingDay" ErrorMessage="Please enter numeric value" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceOutstandingDay2" runat="Server" TargetControlID="revOutstandingDay" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <div class="row">
                                <div class="col-6">
                                </div>
                                <div class="col-6">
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

    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
        <div class="cssSearchPanelDiv">
        </div>

    </asp:Panel>

</asp:Content>


