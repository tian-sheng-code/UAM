<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ExitClearanceBrowse.aspx.vb" Inherits="ExitClearanceBrowse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <%--<asp:ControlParameter     ControlID="txtSearchDateFrom"             Name="rStrDateFrom"           Type="String" />
      <asp:ControlParameter     ControlID="txtSearchDateTo"               Name="rStrDateTo"             Type="String" />--%>
    <asp:ObjectDataSource ID="dtsExitClearances" runat="server" TypeName="ExitClearanceManager" DataObjectTypeName="ExitClearance" SelectMethod="GetExitClearances" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchCompanyName" Name="rStrCompanyName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDepartmentName" Name="rStrDepartmentName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchReportingToName" Name="rStrReportingToName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchHODName" Name="rStrHODName" Type="String" />
            <asp:Parameter Name="rStrDateFrom" Type="String" />
            <asp:Parameter Name="rStrDateTo" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatusDesc" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSEXITCLEARANCEHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>





    <%-- search --%>
    <asp:UpdatePanel ID="udpSearch" runat="server">
        <ContentTemplate>



            <div class="accordion">
                <div class="card">
                    <div class="card-header" id="headingOne">
                        <h5 class="mb-0">
                            <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                                <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                            </button>

                        </h5>
                        <div class="btn_search_panel_wrap">
                            <asp:Button ID="btnSearchExitClearance" runat="server" Text="Search" OnClick="btnSearchExitClearance_Click" Style="display: inline-block;" class="btn btn-accordion" />
                            <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                        </div>

                    </div>

                    <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                        <div class="card-body">

                            <div class="row">
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name" />
                                    <asp:TextBox ID="txtSearchEmployeeName" runat="server" CssClass="cssTextBox form-control input" MaxLength="80" />
                                </div>
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID" />
                                    <asp:TextBox ID="txtSearchEmployeeID" runat="server" CssClass="cssTextBox form-control input" MaxLength="80" />

                                </div>
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblSearchReportingToName" runat="server" Text="Company" />

                                    <asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox form-control input" MaxLength="100" />
                                    <asp:HiddenField ID="txtSearchReportingToID" runat="server" />
                                </div>
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblSearchHODName" runat="server" Text="Department" />
                                    <asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox form-control input" MaxLength="50" />

                                </div>

                            </div>

                            <div class="row">
                                <div class="col-sm-6 col-lg-3">
                                    <asp:Label ID="lblSearchStatus" runat="server" Text="Clearance Process" />

                                    <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="lstSearchStatus_DataBound" />
                                </div>
                                <div class="col-sm-6 col-lg-3">
                                    <div class="row">
                                        <div class="col-6">
                                            <asp:Label ID="lblSearchDate" runat="server" Text="Date" />

                                            <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="80" />
                                            <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                                TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                                            <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                            <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                        </div>
                                        <div class="col-6">
                                            <asp:Label ID="lblSearchDateTo" runat="server" Text="To" />

                                            <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="80" />
                                            <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                                TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                                            <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                            <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                        </div>
                                    </div>

                                </div>
                                <div class="col-sm-6 col-lg-3" style="display: none;">
                                    <asp:Label ID="lblSearchCompanyName" runat="server" Text="Company" Visible="false" />
                                    <asp:TextBox ID="txtSearchCompanyName" runat="server" class="cssTextBox form-control input" MaxLength="100" Visible="false" />
                                </div>
                                <div class="col-sm-6 col-lg-3" style="display: none;">
                                    <asp:Label ID="lblSearchDepartmentName" runat="server" Text="Department" Visible="false" />
                                    <asp:TextBox ID="txtSearchDepartmentName" runat="server" class="cssTextBox form-control input" MaxLength="50" Visible="false" />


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


            <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
                <div class="cssSearchPanelDiv">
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
     
        </ContentTemplate>
    </asp:UpdatePanel>


    <%--<table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom"></td>
        <td style="text-align:right">
          <asp:Button ID="btnAddNewRequest" runat="server" Text="Add New" OnClick="btnAddNewRequest_Click" class="cssButton" />        
        </td>
    </tr>
  </table>--%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnPrintAll" runat="server" Text="Export (All Instances)" OnClick="btnPrintAll_Click" class="cssButton" />
            <asp:Button ID="btnPrint" runat="server" Text="Export" OnClick="btnPrint_Click" class="cssButton" />

        </div>

    </div>

    <%-- grid --%>
    <asp:UpdatePanel ID="udpExitClearance" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwExitClearance" runat="server"
                DataSourceID="dtsExitClearances"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="ExitClearance_SysNo, Status"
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
                    <asp:TemplateField HeaderText="Emp Id" SortExpression="Employee_ID" HeaderStyle-Width="85px" ItemStyle-Width="85px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEmployeeID" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Employee_ID") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee" SortExpression="Employee_Name" HeaderStyle-Width="145px" ItemStyle-Width="145px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEmployeeName" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Employee_Name") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                   <asp:TemplateField HeaderText="Joined Date" SortExpression="Joined_Date" HeaderStyle-Width="85px" ItemStyle-Width="85px">
                      <ItemTemplate>
                          <asp:HyperLink ID="lnkJoinedDate" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Joined_Date") %>' Width="100%" />
                      </ItemTemplate>
                  </asp:TemplateField>
                    <asp:TemplateField HeaderText="Physical Last Date" SortExpression="LastPhysicalday_Date" HeaderStyle-Width="85px" ItemStyle-Width="85px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkLastPhysicaldayDate" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("LastPhysicalday_Date") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Official Last Date" SortExpression="LastOfficialday_Date" HeaderStyle-Width="85px" ItemStyle-Width="85px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkOfficalLastDate" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("LastOfficialday_Date")%>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Supervisor" SortExpression="ReportingTo_Name" HeaderStyle-Width="145px" ItemStyle-Width="145px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkReportingTo" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("ReportingTo_Name") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="HOD" SortExpression="HOD_Name" HeaderStyle-Width="150px" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkHOD" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("HOD_Name") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Supervisor Status" SortExpression="" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkIMMSupStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Supervisor_status") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IT Status" SortExpression="" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkITStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("IT_Status") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="BankTokenAdmin Status" SortExpression="" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkCorsecStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Corsec_Status") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Admin Status" SortExpression="" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkAdminStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Admin_Status") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="HR Status" SortExpression="" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkHRStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("HR_Status") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Exit Clearance Status" SortExpression="" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkStatus" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("Status_Desc") %>' Width="100%" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchExitClearance" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpExitClearance">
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

