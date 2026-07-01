<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="CorpPassMasterRoleBrowse.aspx.vb" Inherits=".CorpPassMasterRoleBrowse" ValidateRequest="false" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select master --%>
    <asp:ObjectDataSource ID="dtsMasterRoles" runat="server" TypeName="CorpPassManager" DataObjectTypeName="CorpPass" SelectMethod="GetMasterRoles" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:ControlParameter ControlID="txtSearchCode" Name="rStrCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
            <asp:ControlParameter ControlID="lstSearchAgency" Name="rStrAgencyCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstSearchApp" Name="rStrApplicationCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterAgencyList" runat="server" SelectMethod="GetMasterAgencyList" TypeName="CorpPassManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterAppList" runat="server" SelectMethod="GetMasterApplicationList" TypeName="CorpPassManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrAgencyCode" DefaultValue="xx" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsMasterStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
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

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

            <asp:Button ID="btnAddNewMaster" runat="server" Text="Add New" OnClick="btnAddNewMaster_Click" CssClass="cssButton" />

            <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" CssClass="cssButton" />


        </div>

    </div>


    <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" />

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
                    <asp:Button ID="btnSearchMaster" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchMaster_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-6 col-lg-3">


                            <asp:Label ID="lblCode" runat="server" Text="Code" />

                            <asp:TextBox ID="txtSearchCode" runat="server" CssClass="cssTextBox" Style="width:100%;" MaxLength="0" />


                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblDescription" runat="server" Text="Description" />
                            <asp:TextBox ID="txtSearchDescription" runat="server" CssClass="cssTextBox" Style="width:100%;" MaxLength="0" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />
                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsMasterStatusList" DataTextField="Description" DataValueField="Code" Style="width:100%;" CssClass="cssDropdown" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>
                    <div class="row">
                        <div class="col-sm-12 col-lg-6">
                            <asp:Label ID="lblAgency" runat="server" Text="Agency" />
                            <asp:DropDownList ID="lstSearchAgency" runat="server" DataSourceID="dtsMasterAgencyList" DataTextField="Description" DataValueField="Code" Style="width:100%;" CssClass="cssDropdown" AutoPostBack="true" />


                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblApp" runat="server" Text="Application" />
                            <asp:DropDownList ID="lstSearchApp" runat="server" DataSourceID="dtsMasterAppList" DataTextField="Description" DataValueField="Code" Style="width:100%;" CssClass="cssDropdown" />

                        </div>
                      

                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display:none;">
    </asp:Panel>

    <br />

    <%-- buttons --%>


    <%-- grid --%>
    <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview id="gvwMaster" runat="server"
                DataSourceID="dtsMasterRoles"
                ShowHeaderWhenEmpty="true"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Role_ID"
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Role_ID, System_Code" DataNavigateUrlFormatString="~/CorpPassMasterRoleEntry.aspx?id={0}&t={1}" DataTextField="App_Desc"        HeaderText="Application"   SortExpression="Application_Desc" HeaderStyle-HorizontalAlign="Left" />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Role_ID, System_Code" DataNavigateUrlFormatString="~/CorpPassMasterRoleEntry.aspx?id={0}&t={1}" DataTextField="Role_ID"        HeaderText="Code"          ControlStyle-Width="150px"  SortExpression="Code"        HeaderStyle-HorizontalAlign="Left" visible="false"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Role_ID, System_Code" DataNavigateUrlFormatString="~/CorpPassMasterRoleEntry.aspx?id={0}&t={1}" DataTextField="Role_Desc"        HeaderText="Description ▲"  SortExpression="Description" HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Role_ID, System_Code" DataNavigateUrlFormatString="~/CorpPassMasterRoleEntry.aspx?id={0}&t={1}" DataTextField="Status_Desc" HeaderText="Status"        ControlStyle-Width="150px"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left"/>
        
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


