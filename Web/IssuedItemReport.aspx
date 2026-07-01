<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeBehind="IssuedItemReport.aspx.vb" Inherits="report_IssuedItemReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Item Category --%>
    <asp:ObjectDataSource ID="dtsItemCategory" runat="server" SelectMethod="GetItemCategoriesForDropdown_Issued" TypeName="ItemManager"></asp:ObjectDataSource>


    <%-- select Item   --%>
    <asp:ObjectDataSource ID="dtsItem" runat="server" SelectMethod="GetItemForDropdown_Issued" TypeName="ItemManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstSearchItemCategory" Name="rStrItemCategory" Type="String" PropertyName="SelectedValue" DefaultValue="" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" class="cssButtonMid" />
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

                            <asp:Label ID="lblItemCategory" runat="server" Text="Item Category" />

                            <asp:DropDownList ID="lstSearchItemCategory" runat="server" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" AutoPostBack="true" OnDataBound="lstSearchItemCategory_DataBound" />
                            <asp:RequiredFieldValidator ID="rfvItemCategory" runat="server" ControlToValidate="lstSearchItemCategory" ErrorMessage="Please select Item Category" Display="None" InitialValue="" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemCategory" runat="Server" TargetControlID="rfvItemCategory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblItem" runat="server" Text="Item" />

                            <asp:DropDownList ID="lstSearchItem" runat="server" DataSourceID="dtsItem" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="lstSearchItem_DataBound" />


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

    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
        <div class="cssSearchPanelDiv">
        </div>

    </asp:Panel>


</asp:Content>
