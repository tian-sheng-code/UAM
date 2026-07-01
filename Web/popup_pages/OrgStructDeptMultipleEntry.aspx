<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="OrgStructDeptMultipleEntry.aspx.vb" Inherits="popup_pages_OrgStructDeptMultipleEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <%-- select master --%>
    <asp:ObjectDataSource ID="dtsDepartments" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructDepts" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrOrgStructCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchOrgStructName" Name="rStrOrgStructName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDepartmentName" Name="rStrDepartmentName" Type="String" />
            <asp:Parameter Name="rStrStatus" Type="String" DefaultValue="A" />
            <asp:QueryStringParameter Name="rStrSystemCode" Type="String" QueryStringField="t" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:Label ID="lblPageTitle" runat="server" CssClass="cssScreenTitle" Text="Department Selection Browse" /><br>
    <br>

    <%-- search --%>

    <div style="text-align: left">

        <div class="accordion">
            <div class="card">
                <div class="card-header" id="headingOne">
                    <h5 class="mb-0">
                        <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                            <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                        </button>

                    </h5>
                    <div class="btn_search_panel_wrap">
                        <asp:Button ID="btnSearchDepartment" runat="server" Text="Search" OnClick="btnSearchDepartment_Click" Style="display: inline-block;" class="btn btn-accordion" />
                        <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                    </div>

                </div>

                <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                    <div class="card-body">

                        <div class="row">
                            <div class="col-sm-6 col-lg-3">

                                <asp:Label ID="lblOrgStructName" runat="server" Text="Company" />
                                <asp:TextBox ID="txtSearchOrgStructName" runat="server" class="cssTextBox form-control input" MaxLength="12" />


                            </div>
                            <div class="col-sm-6 col-lg-3">
                                <asp:Label ID="lblDepartmentName" runat="server" Text="Department" />
                                <asp:TextBox ID="txtSearchDepartmentName" runat="server" class="cssTextBox form-control input" MaxLength="50" />



                            </div>
                            <div class="col-sm-6 col-lg-3">
                            </div>
                            <div class="col-sm-6 col-lg-3">
                            </div>

                        </div>


                    </div>
                </div>
            </div>
        </div>




        <UserDefined:CustomGridview ID="gvwDepartments" runat="server"
            DataSourceID="dtsDepartments"
            CellPadding="4"
            PagerSettings-Position="Top"
            GridLines="Both"
            AllowPaging="True"
            PageSize="5"
            DataKeyNames="OrgStruct_Code, Department_Code"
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
                <asp:TemplateField ItemStyle-Width="100px" SortExpression="Short_Name">
                    <ItemTemplate>
                        <asp:Label ID="lblOrgStructNameGrid" runat="server" Text='<%# Bind("Short_Name") %>' Width="100px" />
                        <asp:HiddenField runat="server" ID="lblOrgStructCodeGrid" Value='<%# Bind("OrgStruct_Code") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="450px" SortExpression="Department_Desc">
                    <ItemTemplate>
                        <asp:Label ID="lblDepartmentNameGrid" runat="server" Text='<%# Bind("Department_Desc") %>' Width="450px" />
                        <asp:HiddenField runat="server" ID="lblDepartmentCodeGrid" Value='<%# Bind("Department_Code") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:Button ID="btnSelect" runat="server" Text="Select" CommandName="Select" class='<%# DataBinder.Eval(Container.DataItem, ("CSS_Type")) %>' Enabled='<%# Bind("Exist_Flag") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </UserDefined:CustomGridview>

        <br />
        <table cellpadding="0px" cellspacing="0px" style="margin-bottom: 5px">
            <tr style="height: 30px">
                <td style="width: 100%; vertical-align: bottom">
                    <asp:Label ID="lblSelectedItem" runat="server" CssClass="cssScreenTitle" Text="Selected Item" />
                </td>
                <td>
                    <asp:Button ID="btnAddNewDepartment" runat="server" Text="Insert All" OnClick="btnAddNewDepartment_Click" class="cssButton" CausesValidation="false" />
                </td>
                <td></td>
            </tr>
        </table>

        <UserDefined:CustomGridview ID="gvwTemp" runat="server"
            CellPadding="4"
            PagerSettings-Position="Top"
            GridLines="Both"
            AllowPaging="False"
            DataKeyNames="OrgStruct_Code, Department_Code"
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
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblOrgStructNameGrid" runat="server" Text='<%# Bind("Short_Name") %>' Width="100px" />
                        <asp:HiddenField runat="server" ID="lblOrgStructCodeGrid" Value='<%# Bind("OrgStruct_Code") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblDepartmentNameGrid" runat="server" Text='<%# Bind("Department_Desc") %>' Width="450px" />
                        <asp:HiddenField runat="server" ID="lblDepartmentCodeGrid" Value='<%# Bind("Department_Code") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:Button ID="btnRemove" runat="server" Text="Remove" CommandName="Delete" class="cssButton" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </UserDefined:CustomGridview>

    </div>

</asp:Content>
