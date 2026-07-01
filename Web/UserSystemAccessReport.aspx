<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeBehind="UserSystemAccessReport.aspx.vb" Inherits="UserSystemAccessReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select company --%>
    <asp:ObjectDataSource ID="dtsOrgStructList" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager"></asp:ObjectDataSource>

    <%-- select Department --%>
    <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptList" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstCompany" Name="rStrOrgStructCode" DefaultValue="" Type="String" PropertyName="SelectedValue" />
            <%--<asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />--%>
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Application --%>
    <asp:ObjectDataSource ID="dtsSystemList" runat="server" SelectMethod="GetMasterSystemForDropdown" TypeName="SystemAccessManager"></asp:ObjectDataSource>

    <%-- select Employee   --%>
    <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetEmployeesByDepartment" TypeName="EmployeeManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstCompany" Name="rStrOrgStructCode" DefaultValue="" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstDepartment" Name="rStrDepartmentCode" DefaultValue="" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
            <asp:Parameter Name="rStrSort" Type="String" DefaultValue="" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Status --%>
    <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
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
            <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" OnClick="btnExportToExcel_Click" class="cssButtonMid" />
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
                            <asp:Label ID="lblUser" runat="server" Text="User" />

                            <asp:DropDownList ID="lstUser" runat="server" DataSourceID="dtsEmployeeList" DataTextField="Employee_Name" DataValueField="Employee_ID" class="cssDropdownMandatory  form-control input" OnDataBound="Dropdown_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblApplication" runat="server" Text="Application" />

                            <asp:DropDownList ID="lstApplication" runat="server" DataSourceID="dtsSystemList" DataTextField="System_Description" DataValueField="System_Code" class="cssDropdownMandatory  form-control input" OnDataBound="Dropdown_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="LblDepartment" runat="server" Text="Department" />

                            <asp:DropDownList ID="lstDepartment" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Combination_Description" DataValueField="Dept_Code" class="cssDropdownMandatory  form-control input" OnDataBound="Dropdown_DataBound " OnSelectedIndexChanged="lstDepartment_OnSelectedIndexChanged" AutoPostBack="true" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblCompany" runat="server" Text="Company" />

                            <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="cssDropdownMandatory  form-control input" OnDataBound="Dropdown_DataBound" OnSelectedIndexChanged="lstCompany_OnSelectedIndexChanged" AutoPostBack="true" />


                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblGroupBy" runat="server" Text="Group By" />

                            <asp:DropDownList ID="lstGroupBy" runat="server" class="cssDropdownMandatory  form-control input">
                            </asp:DropDownList>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" class="cssDropdownMandatory  form-control input" OnDataBound="Dropdown_DataBound" />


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



    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
        <div class="cssSearchPanelDiv">
        </div>
    </asp:Panel>

</asp:Content>
