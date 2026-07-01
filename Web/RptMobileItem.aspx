<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RptMobileItem.aspx.vb" Inherits="RptMobileItem" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

        <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="true" Type="Boolean" />
            <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="IsLocalOperationCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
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

            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnExportToExcel_Click" class="cssButtonMid" />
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
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblModel" runat="server" Text="Phone Model" />
                            <asp:TextBox ID="txtModel" runat="server" CssClass="cssTextBox" MaxLength="30" style="width:100%;" />



                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblIMEINo" runat="server" Text="IMEI#" />
                            <asp:TextBox ID="txtIMEINo" runat="server" class="cssTextBox" MaxLength="50" style="width:100%;" />


                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown" style="width:100%;">
                                 <asp:listitem text="(All)" value=""></asp:listitem>
                                <asp:listitem text="Available" value="Available"></asp:listitem> 
                                <asp:listitem text="Issued" value="Issued"></asp:listitem>                             
                                <asp:listitem text="Pending Collection" value="Pending Collection"></asp:listitem>
                                <asp:listitem text="Lost" value="Lost"></asp:listitem>
                                <asp:listitem text="Damaged" value="Damaged"></asp:listitem>
                                <asp:listitem text="Returned" value="Returned"></asp:listitem>
                                <asp:listitem text="Pending Dispose" value="Pending Dispose"></asp:listitem>
                                <asp:listitem text="Disposed" value="Disposed"></asp:listitem>
                            </asp:DropDownList>


                        </div>
                        

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblItemCode" runat="server" Text="Item Code" />
                            <asp:TextBox ID="txtItemCode" runat="server" CssClass="cssTextBox" MaxLength="30" style="width:100%;" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblCompany" runat="server" Text="Company" />
                            <asp:DropDownList ID="lstCompany" runat="server"
                                class="cssDropDown" DataSourceID="dtsOrgStruct" DataTextField="Short_Name"
                                DataValueField="OrgStruct_Code"  OnDataBound="lst_DataBound" style="width:100%;" />

                        </div>
                    

                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
        <div class="cssSearchPanelDiv">
        </div>
    </asp:Panel>
</asp:Content>

