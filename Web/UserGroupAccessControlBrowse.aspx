<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="UserGroupAccessControlBrowse.aspx.vb" Inherits="UserGroupAccessControlBrowse" ValidateRequest="false" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select master --%>
    <asp:ObjectDataSource ID="dtsMasters" runat="server" TypeName="MasterManager" DataObjectTypeName="Master" SelectMethod="GetMasters" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchCode" Name="rStrCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSourceTable" Name="rStrSourceTable" Type="String" DefaultValue="MASTERUSERGROUP" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:HiddenField ID="txtSourceTable" runat="server" />

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>
    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" OnClick="btnAddNewMaster_Click" class="cssButton" />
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
                    <asp:Button ID="btnSearchMaster" OnClick="btnSearchMaster_Click" Text="Search" runat="server" Style="display: inline-block;" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblCode" runat="server" Text="Code" />
                            <asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" MaxLength="0" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblDescription" runat="server" Text="Description" />
                            <asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" MaxLength="0" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />
                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" class="cssDropdown" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>


                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;"  BorderWidth="1">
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


    <%-- grid --%>
    <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview id="gvwMaster" runat="server"
                DataSourceID="dtsMasters"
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Code"        HeaderText="Code"           SortExpression="Code"        HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Description" HeaderText="Description ▲" SortExpression="Description" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Status_Desc" HeaderText="Status"        ControlStyle-Width="150px" SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Code, Source_Table" DataNavigateUrlFormatString="~/UserGroupAccessControlEntry.aspx?id={0}&t={1}" DataTextField="Sequence"    HeaderText="Seq"           ControlStyle-Width="50px"  SortExpression="Sequence"    HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign ="Left" />
      </columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchMaster" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMaster">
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

