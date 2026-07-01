<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="EmployeeList.aspx.vb" Inherits="EmployeeList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <%-- select master --%>
    <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployeesExceptPendingExitClearance" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtEmpID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtEmpName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtPseudoID" Name="rStrPseudoID" Type="String" />
            <asp:ControlParameter ControlID="txtOrgStructShortName" Name="rStrOrgStructShortName" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstReportingTo" Name="rStrReportingTo" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstHOD" Name="rStrHODID" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchJoinedDateFrom" Name="rStrJoinedDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchJoinedDateTo" Name="rStrJoinedDateTo" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
            <asp:QueryStringParameter Name="rBlnExcludePendingExitClearance" Type="Boolean" DefaultValue="True" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsEmployeeListStatus" runat="server" SelectMethod="GetSYS_EmployeeHeadStatusList" TypeName="EmployeeManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODList" TypeName="UserManager"></asp:ObjectDataSource>

    <div id="pnlContent" class="cssContent">

        <div class="col-12" style="margin-bottom: 25px; text-align: left;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="User Selection Browse" />
            </div>
        </div>

        <%-- search --%>

        <div style="text-align: left">

            <asp:Panel ID="Panel1" runat="server">


                <div class="accordion">
                    <div class="card">
                        <div class="card-header" id="headingOne">
                            <h5 class="mb-0">
                                <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                                    <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                                </button>

                            </h5>
                            <div class="btn_search_panel_wrap">
                                <asp:Button ID="btnSearchEmployee" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearch_Click" class="btn btn-accordion" CausesValidation="false" />
                                <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                            </div>

                        </div>

                        <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                            <div class="card-body">

                                <div class="row">
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblEmpID" runat="server" Text="Employee ID" />
                                        <asp:TextBox ID="txtEmpID" runat="server" class="form-control input" MaxLength="12" />
                                    </div>
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblEmpName" runat="server" Text="Employee Name" />
                                        <asp:TextBox ID="txtEmpName" runat="server" class="form-control input" MaxLength="100" />
                                    </div>
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblOrgStructShortName" runat="server" Text="Organization Structure" />
                                        <asp:TextBox ID="txtOrgStructShortName" runat="server" class="form-control input" />
                                    </div>
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblStatus" runat="server" Text="Status" />
                                        <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" class="form-control input" />
                                    </div>

                                </div>

                                <div class="row">
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" />
                                        <asp:DropDownList ID="lstReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input" OnDataBound="lstReportingTo_DataBound" />
                                    </div>
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblHOD" runat="server" Text="HOD" />
                                        <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList" DataTextField="UserNameAndID" DataValueField="User_ID" class="form-control input" OnDataBound="lstHOD_DataBound" />
                                    </div>
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblJoinedDateFrom" runat="server" Text="Joined Date From" />
                                        <asp:TextBox ID="txtSearchJoinedDateFrom" runat="server" class="form-control input datetimepicker" MaxLength="11" autocomplete="off" />
                                    </div>
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblJoinedDateTo" runat="server" Text="Joined Date To" />
                                        <asp:TextBox ID="txtSearchJoinedDateTo" runat="server" class="form-control input datetimepicker" MaxLength="11" autocomplete="off" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-6 col-lg-3">
                                        <asp:Label ID="lblPseudoID" runat="server" Text="Pseudo ID" Style="display: none" />
                                        <asp:TextBox ID="txtPseudoID" runat="server" class="form-control input" MaxLength="12" Style="display: none" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </asp:Panel>

            <br />
            <UserDefined:CustomGridview ID="gvwUsers" runat="server"
                DataSourceID="dtsEmployeeList"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="5"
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
                    <asp:HyperLinkField Target="_self" DataTextField="Employee_ID" HeaderText="Employee ID" ControlStyle-Width="150px" SortExpression="Employee_ID" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataTextField="Employee_Name" HeaderText="Employee Name ▲" ControlStyle-Width="250px" SortExpression="Employee_Name" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataTextField="OrgStruct_Short_Name" HeaderText="Company Name" ControlStyle-Width="200px" SortExpression="OrgStruct_Short_Name" HeaderStyle-HorizontalAlign="Left" />

                    <asp:TemplateField ItemStyle-Width="100px">
                        <ItemTemplate>
                            <asp:HiddenField ID="txtEmployeeID" Value='<%# Eval("Employee_ID") %>' runat="server" />
                            <asp:Button ID="btnSelect" runat="server" Text="Select" class="cssButton" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>

        </div>
    </div>
</asp:Content>


