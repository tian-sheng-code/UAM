<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ReviewList.aspx.vb" Inherits="ReviewList" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsReviewItems" runat="server" TypeName="ItemProviderReviewManager" DataObjectTypeName="RequestItem" SelectMethod="GetItemProviderReviewList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchReportingToName" Name="rStrReportingToName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchRequestRefNo" Name="rStrRequestRefNo" Type="String" />
            <asp:ControlParameter ControlID="lstSearchItemProvider" Name="rStrItemProvider" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstSearchReviewStatus" Name="rStrReviewStatus" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsReviewStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMPROVIDERREVIEWSTATUS" Type="String" />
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

    <div class="accordion">
        <div class="card">
            <div class="card-header" id="headingOne">
                <h5 class="mb-0">
                    <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                    </button>

                </h5>
                <div class="btn_search_panel_wrap">
                    <asp:Button ID="btnSearchReviewItem" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchReviewItem_Click" class="btn btn-accordion" CausesValidation="false" />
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
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form" />
                            <asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox form-control input" MaxLength="20" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchItemProvider" runat="server" Text="Item Provider" />
                            <asp:DropDownList ID="lstSearchItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" class="cssDropdown form-control input" OnDataBound="lstSearchItemProvider_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchReviewStatus" runat="server" Text="Status" />
                            <asp:DropDownList ID="lstSearchReviewStatus" runat="server" DataSourceID="dtsReviewStatusList" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="lstSearchReviewStatus_DataBound" />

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
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" style="display:none;">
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

    <asp:HiddenField ID="txtUserID" runat="server" />

    <%-- grid --%>
    <asp:UpdatePanel ID="udpReviewItem" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwReviewItem" runat="server"
                DataSourceID="dtsReviewItems"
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
                    <asp:TemplateField HeaderText="Request Form No." SortExpression="Request_RefNo" ItemStyle-Width="120px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkRequestRefNo" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}&rl=1", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Request_RefNo") %>' />
                            <asp:HiddenField ID="txtRequestSysNo" runat="server" Value='<%# Bind("Request_SysNo") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Emp ID" SortExpression="Employee_ID" ItemStyle-Width="100px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEmployeeID" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}&rl=1", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Employee_ID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee" SortExpression="Employee_Name" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkEmployeeName" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}&rl=1", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Employee_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Request By" SortExpression="Request_By" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkRequest_By" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Request_ByName")%>' />
                            <asp:HiddenField ID="txtRequest_ByName" runat="server" Value='<%# Bind("Request_ByName")%>' />
                            <asp:HiddenField ID="txtOnBehalf_ByName" runat="server" Value='<%# Bind("OnBehalf_ByName")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item" SortExpression="Item">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkItem" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}&rl=1", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("Item_Desc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Supervisor" SortExpression="ReportingTo_Name" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkReportingTo" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}&rl=1", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("ReportingTo_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="HOD" SortExpression="HOD_Name" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkHOD" Target="_self" runat="server" NavigateUrl='<%# String.Format("~/RequestItemEntry.aspx?id={0}&eid={1}&rl=1", Eval("Request_SysNo"), Eval("Employee_ID")) %>' Text='<%# Bind("HOD_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchReviewItem" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpReviewItem">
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

