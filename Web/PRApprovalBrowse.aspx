<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="PRApprovalBrowse.aspx.vb" Inherits="PRApprovalBrowse" ValidateRequest="false" %>

<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <asp:ObjectDataSource ID="dtsApprovals" runat="server" TypeName="PRManager" DataObjectTypeName="Approval" SelectMethod="GetPRApprovals" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchSupervisor" Name="rStrSupervisor" Type="String" />
            <asp:ControlParameter ControlID="txtSearchHOD" Name="rStrHOD" Type="String" />
            <asp:ControlParameter ControlID="txtSearchRequestRefNo" Name="rStrRequestRefNo" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateFrom" Name="rStrFromDate" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateTo" Name="rStrToDate" Type="String" />
            <asp:ControlParameter ControlID="lstSearchItemProvider" Name="rStrItemProvider" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsSearchStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSSEARCHAPPROVALSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    <br />

    <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
        <SelectParameters>
            <asp:Parameter Name="rStrUserID" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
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
                    <asp:Button ID="btnSearch" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearch_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSupervisor" runat="server" Text="Supervisor" />
                            <asp:TextBox ID="txtSearchSupervisor" runat="server" class="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblHOD" runat="server" Text="HOD" />
                            <asp:TextBox ID="txtSearchHOD" runat="server" class="cssTextBox form-control input" MaxLength="80" />

                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblRequestRefNo" runat="server" Text="Request Ref No" />
                            <asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblRequestDate" runat="server" Text="Request Date From" />

                            <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" MaxLength="80" autocomplete="off" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDateTo" runat="server" Text="Request Date To" />
                            <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox form-control input datetimepicker" MaxLength="80" autocomplete="off" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblItemProvider" runat="server" Text="Item Provider" />

                            <asp:DropDownList ID="lstSearchItemProvider" runat="server" class="cssDropdown form-control input" DataSourceID="dtsUserItemProviderList" DataValueField="ItemProvider_Code" DataTextField="ItemProvider_Desc" OnDataBound="lstSearchItemProvider_DataBound">
                            </asp:DropDownList>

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
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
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
    <asp:UpdatePanel ID="udpServerButton" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblWarning" runat="server" Text="" CssClass="cssLabelError" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <%-- grid --%>
    <asp:UpdatePanel ID="udpApproval" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div style="overflow-x: auto; width: 100%;">
                <UserDefined:CustomGridview ID="gvwApproval" runat="server"
                    DataSourceID="dtsApprovals"
                    CellPadding="4"
                    PagerSettings-Position="Top"
                    GridLines="Both"
                    AllowPaging="True"
                    PageSize="10"
                    DataKeyNames="Request_ID"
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
                        <asp:TemplateField HeaderText="Handover Form" SortExpression="Handover_Form" ItemStyle-Width="120px">
                            <ItemTemplate>
                                <asp:Label ID="lblHandoverForm" runat="server" Text='<%# Eval("Handover_Form") %>' Width="120px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="Description" SortExpression="System_Description" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblDesc"     runat="server"  Text='<%# Eval("Request_ID") %>'      Width="180px"  ToolTip="" />
                <asp:HiddenField ID="txtSystemCode"     runat="server"  Value='<%# Eval("System_Code") %>'/>
                <asp:HiddenField ID="txtCompanyCode"    runat="server"  Value='<%# Eval("Company_Code") %>'/>
                <asp:HiddenField ID="txtNavigateUrl"         runat="server"  Value='<%# Eval("Navigate_Url") %>'/>
               <asp:HiddenField ID="txtUserID"         runat="server"  Value='<%# Eval("Emp_ID") %>'/>
                <asp:HiddenField ID="txtRequestSysNo"         runat="server"  Value='<%# Eval("Request_Sys_No") %>'/>
              <asp:HiddenField ID="txtUserType"         runat="server"  Value='<%# Eval("User_Type") %>'/>
            </ItemTemplate>
          </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Date" SortExpression="Handover_Date" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblHandoverDate" runat="server" Text='<%# Eval("Creation_Date") %>' Width="100px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Request Ref No" SortExpression="Request_RefNo" ItemStyle-Width="180px">
                            <ItemTemplate>
                                <asp:Label ID="lblRequestRefNo" runat="server" Text='<%# Eval("Request_ID")%>' Width="180px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee Name" SortExpression="Employee_Name" ItemStyle-Width="180px">
                            <ItemTemplate>
                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("Emp_Name") %>' Width="180px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Item" SortExpression="Item" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Item") %>' Width="150px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Item Info" SortExpression="" ItemStyle-Width="300px">
                            <ItemTemplate>
                                <asp:Label ID="lblItemInfo" runat="server" Text='<%# Eval("Item_Info") %>' Width="300px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Button ID="btnView" Text="Approve/Reject" runat="server" CausesValidation="false" Font-Underline="false" CssClass="cssButtonMid" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </UserDefined:CustomGridview>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpApproval">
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

