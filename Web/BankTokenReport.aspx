<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="BankTokenReport.aspx.vb" Inherits="BankTokenReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


    <%-- select bank --%>
    <asp:ObjectDataSource ID="dtsMasterBankToken" runat="server" SelectMethod="GetBankTokenBankList" TypeName="RequestItemManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstCompany" Name="rStrOrgStructCode" DefaultValue="" Type="String" PropertyName="SelectedValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Employee --%>
    <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>
    <%-- select Department --%>
    <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptByHODList" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstCompany" Name="rStrOrgStructCode" DefaultValue="" Type="String" PropertyName="SelectedValue" />
            <%--<asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />--%>
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Status --%>

    <asp:ObjectDataSource ID="dtsHandoverItemDetailStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSHANDOVERITEMDETAILSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:ObjectDataSource ID="dtsMasterBankTokenGroup" runat="server" SelectMethod="GetMasterBankTokenEntityGroupList" TypeName="MasterBankTokenEntityGroupManager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrGroupCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrGroupDescription" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrLocationCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
            <asp:QueryStringParameter Name="rStrStatus" DefaultValue="" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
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

                            <asp:Label ID="lblBank" runat="server" Text="Bank" />

                            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsMasterBankToken" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" OnSelectedIndexChanged="lstBank_SelectedIndexChanged" AutoPostBack="true" />


                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblEmployee" runat="server" Text="Employee" />

                            <asp:DropDownList ID="lstEmployee" runat="server" DataSourceID="dtsEmployeeList" DataTextField="User_Name" DataValueField="User_ID" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" Visible="false" />

                            <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsHandoverItemDetailStatusList" Visible="false" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="lstStatus_DataBound" />



                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblCompanyGroup" runat="server" Text="Company Group" />

                            <asp:DropDownList ID="lstCompanyGroup" runat="server" DataSourceID="dtsMasterBankTokenGroup" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" OnLoad="Dropdown_DataBound" OnSelectedIndexChanged="lstCompanyGroup_SelectedIndexChanged" AutoPostBack="true" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblCompany" runat="server" Text="User" Visible="false" />

                            <asp:DropDownList ID="lstCompany" runat="server" class="cssDropdown form-control input" Visible="false" OnDataBound="Dropdown_DataBound" OnLoad="Dropdown_DataBound" />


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

