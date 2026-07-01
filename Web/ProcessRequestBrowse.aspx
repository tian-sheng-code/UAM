<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ProcessRequestBrowse.aspx.vb" Inherits="ProcessRequestBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


    <%-- select master --%>
    <asp:ObjectDataSource ID="dtsRequestItemList" runat="server" TypeName="RequestItemManager" DataObjectTypeName="RequestItem" SelectMethod="GetRequestItemForProcessing" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchReportingToName" Name="rStrReportingToName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchHODName" Name="rStrHODName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchRequestRefNo" Name="rStrRequestRefNo" Type="String" />
            <asp:ControlParameter ControlID="lstSearchItemProvider" Name="rStrItemProvider" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchDateFrom" Name="rStrDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateTo" Name="rStrDateTo" Type="String" />
            <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTITEMDETAILSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>



    <asp:HiddenField ID="txtUserID" runat="server" />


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
                    <asp:Button ID="btnSearch" runat="server" Style="display: inline-block;" Text="Search" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox form-control input" MaxLength="80" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox form-control input" MaxLength="80" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchReportingToName" runat="server" Text="Reporting To" />
                            <asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox form-control input" MaxLength="100" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchHODName" runat="server" Text="HOD" />
                            <asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox form-control input" MaxLength="50" />
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form No" />
                            <asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox form-control input" MaxLength="20" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchItemProvider" runat="server" Text="Item Provider" />
                            <asp:DropDownList ID="lstSearchItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" class="cssDropdown form-control input" OnDataBound="lst_DataBound" /></td>
 
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDate" runat="server" Text="Request Date From" />
                            <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="80" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDateTo" runat="server" Text="Request Date From" />

                            <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="80" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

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
    <br />

    <br />


    <%-- grid --%>
    <asp:UpdatePanel ID="udpList" runat="server">
        <ContentTemplate>
            <UserDefined:CustomGridview ID="gvwData" runat="server"
                DataSourceID="dtsRequestItemList"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="5"
                DataKeyNames="Request_SysNo"
                AllowSorting="true"
                EmptyDataText="There is no record found"
                AutoGenerateColumns="false"
                CssClass="table table-bordered table-condensed table-hover"
                HeaderStyle-CssClass="cssGridViewHeader"
                RowStyle-CssClass="cssGridViewRow"
                PagerStyle-CssClass="cssGridPager"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                <Columns>
                    <asp:HyperLinkField Target="_self" DataTextField="Request_RefNo" HeaderText="Request Form No." ItemStyle-Width="110px" SortExpression="Request_RefNo" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                    <asp:HyperLinkField Target="_self" DataTextField="Employee_ID" HeaderText="Emp ID" ItemStyle-Width="80px" SortExpression="Employee_ID" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                    <asp:HyperLinkField Target="_self" DataTextField="Employee_Name" HeaderText="Employee" ItemStyle-Width="130px" SortExpression="Employee_Name" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                    <asp:HyperLinkField Target="_self" DataTextField="ReportingTo_Name" HeaderText="Reporting To" ItemStyle-Width="130px" SortExpression="ReportingTo_Name" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                    <asp:HyperLinkField Target="_self" DataTextField="HOD_Name" HeaderText="HOD" ItemStyle-Width="130px" SortExpression="HOD_Name" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                    <asp:HyperLinkField Target="_self" DataTextField="Item_Desc" HeaderText="Item" ItemStyle-Width="150px" SortExpression="Item_Desc" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                    <asp:HyperLinkField Target="_self" DataTextField="Creation_Date" HeaderText="Request Date" ItemStyle-Width="100px" SortExpression="Creation_Date" HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}" DataNavigateUrlFields="Request_SysNo" />
                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    </div>
    
</asp:Content>



