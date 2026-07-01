<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RequestItemBrowse.aspx.vb" Inherits="RequestItemBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsRequestItems" runat="server" TypeName="RequestItemManager" DataObjectTypeName="RequestItem" SelectMethod="GetRequestItems" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchCompanyName" Name="rStrCompanyName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDepartmentName" Name="rStrDepartmentName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchReportingToName" Name="rStrReportingToName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchReportingToID" Name="rStrReportingToID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchHODName" Name="rStrHODName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchHODID" Name="rStrHODID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchRequestRefNo" Name="rStrRequestRefNo" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateFrom" Name="rStrDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateTo" Name="rStrDateTo" Type="String" />
            <asp:ControlParameter ControlID="chkNewEmployee" Name="rBlnNewEmployee" PropertyName="Checked" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatusDesc" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
            <asp:Parameter Name="rBlnShowAll" Type="Boolean" DefaultValue="False" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- buttons --%>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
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
                    <asp:Button ID="btnSearchRequestItem" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchRequestItem_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name" />

                            <asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox"  MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID" />

                            <asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox"  MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchReportingToName" runat="server" Text="Company" />

                            <asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox"  MaxLength="100" />
                            <asp:HiddenField ID="txtSearchReportingToID" runat="server" />



                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchHODName" runat="server" Text="Department" />

                            <asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox"  MaxLength="50" />
                            <asp:HiddenField ID="txtSearchHODID" runat="server" />
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">


                            <asp:Label ID="lblSearchDate" runat="server" Text="Date" />

                            <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox datetimepicker"  autocomplete="off"  MaxLength="80" />

                              <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
              

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDateTo" runat="server" Text="To" />

                            <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox datetimepicker"  autocomplete="off"  MaxLength="80" />

                                          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form" />

                            <asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox" MaxLength="20" />

                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code"  class="cssDropdown" OnDataBound="lstSearchStatus_DataBound" />

                            <asp:CheckBox ID="chkNewEmployee" runat="server" Text="New Employee with no request raised yet" />


                        </div>
                    </div>

                    <asp:Panel class="row" runat="server" ID="pnlSearchCompanyHidden" Style="display: none">
                        <div class="col-sm-6 col-lg-3">


                            <asp:Label ID="lblSearchCompanyName" runat="server" Text="Company" Style="display: none" />

                            <asp:TextBox ID="txtSearchCompanyName" runat="server" class="cssTextBox"  MaxLength="100" Style="display: none" />




                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDepartmentName" runat="server" Text="Department" Style="display: none" />

                            <asp:TextBox ID="txtSearchDepartmentName" runat="server" class="cssTextBox"  MaxLength="50" Style="display: none" />
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>


    <div style="display: none;">
        <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" style="display:none;" BorderWidth="1">
            <div class="cssSearchPanelDiv">
                <table class="cssSearchPanelTitle">
                    <tr>

                    </tr>
                </table>
                <table style="margin-top: 10px">
                    <tr>
                        <td>
                          

                        </td>
                    </tr>

                    <tr>
                    </tr>
                    <tr>
                    </tr>
                    <tr>
                    </tr>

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

    </div>


    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewRequest" runat="server" Text="Add New" OnClick="btnAddNewRequest_Click" class="cssButton" Style="display: none" />
        </div>

    </div>

    <%-- grid --%>
    <asp:UpdatePanel ID="udpRequestItem" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwRequestItem" runat="server"
                DataSourceID="dtsRequestItems"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Request_SysNo"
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
                    <asp:TemplateField HeaderText="Request Form No." SortExpression="Request_RefNo">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkRequestRefNo" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Request_RefNo") %>' />
                            <asp:HiddenField ID="txtRequestSysNo" runat="server" Value='<%# Bind("Request_SysNo") %>' />
                            <asp:HiddenField ID="txtRequestStatus" runat="server" Value='<%# Bind("Request_Status") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Date" SortExpression="Creation_Date">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEffectiveDate" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Creation_Date") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Emp Id" SortExpression="Employee_ID">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEmployeeID" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Employee_ID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee" SortExpression="Employee_Name">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEmployeeName" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Employee_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Supervisor" SortExpression="ReportingTo_Name">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkReportingTo" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("ReportingTo_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="HOD" SortExpression="HOD_Name">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkHOD" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("HOD_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IT Status" SortExpression="">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkITStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("IT_Status_Desc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Admin Status" SortExpression="">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkAdminStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Admin_Status_Desc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Corp. Sec. Status" SortExpression="">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkCorpSecStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("CorpSec_Status_Desc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Form Status" SortExpression="Status_Desc">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkFormStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Request_Status_Desc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchRequestItem" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpRequestItem">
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

