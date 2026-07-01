<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeBehind="MasterItemCategoryBrowse.aspx.vb" Inherits="MasterItemCategoryBrowse" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- select master Item Category --%>
    <asp:ObjectDataSource ID="dtsMasterItemCategory" runat="server" TypeName="ItemManager" SelectMethod="GetItemCategorys" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchCode" Name="rStrCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />

            <asp:ControlParameter ControlID="lstSearchProvider" Name="rStrProvider" Type="String" />
            <asp:ControlParameter ControlID="lstSearchForm" Name="rStrForm" Type="String" />
            <asp:ControlParameter ControlID="lstSearchColumn" Name="rStrColumn" Type="String" />
            <asp:ControlParameter ControlID="lstSearchControlType" Name="rStrControlType" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" />

            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />


        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Status --%>
    <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Item Provider --%>
    <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Item Form --%>
    <asp:ObjectDataSource ID="dtsMasterItemForm" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMFORM" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Item Column --%>
    <asp:ObjectDataSource ID="dtsMasterItemColumn" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMCOLUMN" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Control Type --%>
    <asp:ObjectDataSource ID="dtsControlType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSCONTROLTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>


    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewMasterItemCategory" runat="server" Text="Add New Item Category" OnClick="btnAddNewMasterItemCategory_Click" class="cssButton" />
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
                    <asp:Button ID="btnSearchMasterItemCategory" runat="server" Text="Search" OnClick="btnSearchMasterItemCategory_Click" Style="display: inline-block;" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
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
                            <asp:Label ID="lblProvider" runat="server" Text="Item Provider" />

                            <asp:DropDownList ID="lstSearchProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" style="width:100%;" class="cssDropdown" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblForm" runat="server" Text="Item Form" />

                            <asp:DropDownList ID="lstSearchForm" runat="server" DataSourceID="dtsMasterItemForm" DataTextField="Description" DataValueField="Code" style="width:100%;" class="cssDropdown" />

                        </div>

                    </div>
                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblColumn" runat="server" Text="Item Column" />

                            <asp:DropDownList ID="lstSearchColumn" runat="server" DataSourceID="dtsMasterItemColumn" DataTextField="Description" DataValueField="Code" style="width:100%;" class="cssDropdown" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblControlType" runat="server" Text="Control Type" />

                            <asp:DropDownList ID="lstSearchControlType" runat="server" DataSourceID="dtsControlType" DataTextField="Description" DataValueField="Code" style="width:100%;" class="cssDropdown" />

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


    
    <asp:HiddenField ID="txtUserID" runat="server" />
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
    <asp:UpdatePanel ID="udpMasterItemCategory" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview id="gvwMasterItemCategory" runat="server"
                DataSourceID="dtsMasterItemCategory"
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Code"     HeaderText="Code ▲"          ControlStyle-Width="90px"  SortExpression="Code"            HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Desc"     HeaderText="Description"      SortExpression="Description"     HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Remark_External"   HeaderText="Remark External"   SortExpression="Remark_External" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Category_Remark_Internal"   HeaderText="Remark Internal"  SortExpression="Remark_Internal" HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ItemProvider_Desc" HeaderText="Provider"         SortExpression="Provider"        HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ItemForm_Desc"     HeaderText="Form"              SortExpression="Form"            HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ItemColumn_Desc"   HeaderText="Column"            SortExpression="Column"          HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="ControlType_Desc"  HeaderText="Control Type"      SortExpression="ControlType"     HeaderStyle-HorizontalAlign="Left"/>        
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Sequence"       HeaderText="Sequence"           SortExpression="Sequence"          HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Category_Code" DataNavigateUrlFormatString="~/MasterItemCategoryEntry.aspx?id={0}" DataTextField="Status_Desc"       HeaderText="Status"            SortExpression="Status"          HeaderStyle-HorizontalAlign="Left"/>
      </columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchMasterItemCategory" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMasterItemCategory">
        <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.001"><FadeOut MinimumOpacity=".7" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.001"><FadeIn MinimumOpacity=".7" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>

</asp:Content>
