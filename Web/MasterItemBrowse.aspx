<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeBehind="MasterItemBrowse.aspx.vb" Inherits="MasterItemBrowse" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- select master Item --%>
    <asp:ObjectDataSource ID="dtsMasterItem" runat="server" TypeName="ItemManager" SelectMethod="GetItems" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchCode" Name="rStrCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />

            <asp:ControlParameter ControlID="lstSearchItemCategory" Name="rStrItemCategory" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" />

            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />


        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Status  --%>
    <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Item Category --%>
    <asp:ObjectDataSource ID="dtsItemCategory" runat="server" SelectMethod="GetItemCategoriesForDropdown" TypeName="ItemManager"></asp:ObjectDataSource>


    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>


    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewMasterItem" runat="server" Text="Add New" OnClick="btnAddNewMasterItem_Click" class="cssButton" />
            <asp:Button ID="btnMgmtApproveSetup" runat="server" Text="Management Approval Setup" OnClick="btnMgmtApproveSetup_Click" class="cssButton" Style="width: 170px;" />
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
                    <asp:Button ID="btnSearchMasterItem" runat="server" Text="Search" OnClick="btnSearchMasterItem_Click" Style="display: inline-block;" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="Image1" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblCode" runat="server" Text="Code" />

                            <asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" style="width:100%;" MaxLength="0" />


                        </div>
                        <div class="col-sm-6 col-lg-3">


                            <asp:Label ID="lblDescription" runat="server" Text="Description" />

                            <asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" style="width:100%;" MaxLength="0" />

                        </div>
                        <div class="col-sm-6 col-lg-3">


                            <asp:Label ID="lblItemCategory" runat="server" Text="Item Category" />

                            <asp:DropDownList ID="lstSearchItemCategory" runat="server" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" style="width:100%;" class="cssDropdown" />

                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" style="width:100%;" class="cssDropdown" />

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





    <%-- grid --%>
    <asp:UpdatePanel ID="udpMasterItem" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview id="gvwMasterItem" runat="server"
                DataSourceID="dtsMasterItem"
                ShowHeaderWhenEmpty="true"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Code"
                AllowSorting="true"
                EmptyDataText="There is no record found"
                AutoGenerateColumns="false"
                CssClass="table table-bordered table-condensed table-hover"
                HeaderStyle-CssClass="cssGridViewHeader"
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                <columns>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Code"                 HeaderText="Code ▲"           ControlStyle-Width="90px"  SortExpression="Code"             HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Desc"                 HeaderText="Description"       SortExpression="Description"      HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Remark_External"      HeaderText="Remark External"   SortExpression="Remark_External"  HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Remark_Internal"      HeaderText="Remark Internal"    SortExpression="Remark_Internal"  HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Category_Desc"        HeaderText="Category Desc"      SortExpression="Category_Desc"    HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="ItemApprovalMgt_Desc" HeaderText="Approval Manager"   SortExpression="Approval_Manager" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Total_Quantity"       HeaderText="Total Quantity"     SortExpression="Total_Quantity"   HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Sequence"             HeaderText="Sequence"           SortExpression="Sequence"         HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code" DataNavigateUrlFormatString="~/MasterItemEntry.aspx?id={0}" DataTextField="Status_Desc"          HeaderText="Status"             SortExpression="Status"           HeaderStyle-HorizontalAlign="Left"/>        
        
      </columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchMasterItem" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
<%--    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMasterItem">
        <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.001"><FadeOut MinimumOpacity=".7" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.001"><FadeIn MinimumOpacity=".7" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>--%>

</asp:Content>
