<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="OrgStructBrowse.aspx.vb" Inherits="OrgStructBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select OrgStruct --%>
    <asp:ObjectDataSource ID="dtsOrgStructs" runat="server" TypeName="OrgStructManager" DataObjectTypeName="OrgStruct" SelectMethod="GetOrgStructs" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchCode" Name="rStrCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsOrgStructListStatus" runat="server" SelectMethod="GetSYS_OrgStructHeadStatusList" TypeName="OrgStructManager"></asp:ObjectDataSource>

    <asp:HiddenField ID="txtSourceTable" runat="server" />


    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewOrgStruct" runat="server" Text="Add New" OnClick="btnAddNewOrgStruct_Click" class="cssButton" />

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
                    <asp:Button ID="btnSearchOrgStruct" runat="server" Text="Search" OnClick="btnSearchOrgStruct_Click" Style="display: inline-block;" class="btn btn-accordion" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblCode" runat="server" Text="Code" />
                            <asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox form-control input" MaxLength="6" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblDescription" runat="server" Text="Description" />
                            <asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox form-control input" MaxLength="100" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />
                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>

                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
        <div class="cssSearchPanelDiv">
        </div>
    </asp:Panel>




    <%-- grid --%>
    <asp:UpdatePanel ID="udpOrgStruct" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwOrgStruct" runat="server"
                DataSourceID="dtsOrgStructs"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="OrgStruct_Code"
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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="OrgStruct_Code" HeaderText="Code" ControlStyle-Width="100px" SortExpression="OrgStruct_Code" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="Short_Name" HeaderText="Short Name ▲" ControlStyle-Width="200px" SortExpression="Short_Name" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="OrgStruct_Desc" HeaderText="Description" ControlStyle-Width="400px" SortExpression="OrgStruct_Description" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="OrgStruct_Code" DataNavigateUrlFormatString="~/OrgStructEntry.aspx?id={0}" DataTextField="Status_Desc" HeaderText="Status" ControlStyle-Width="100px" SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left" />

                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchOrgStruct" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpOrgStruct">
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

