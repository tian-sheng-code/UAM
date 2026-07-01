<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ItemBankTokenBrowse.aspx.vb" Inherits="ItemBankTokenBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- grid --%>
    <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemBankTokenManager" DataObjectTypeName="ItemBankToken" SelectMethod="GetItemBankTokenList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstBank" Name="rStrBankCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstLocation" Name="rStrLocationCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstOrgStruct" Name="rStrOrgStructCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtEntityGroup" Name="rStrEntityGroup" Type="String" />
            <asp:ControlParameter ControlID="txtBankTokenRefNo" Name="rStrBankTokenRefNo" Type="String" />
            <asp:Parameter Name="rStrEmpID" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="lstStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsBank" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENBANK" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsLocation" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENLOCATION" Type="String" />
            <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager"></asp:ObjectDataSource>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

            <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" />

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
                    <asp:Button ID="btnSearch" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearch_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3 cssLabel">

                            <asp:Label ID="lblBank" runat="server" Text="Bank" />
                            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsBank" CssClass="cssDropdown" MaxLength="50" DataTextField="Description" DataValueField="Code" OnDataBound="lst_DataBound"   style="width:100%;"/>

                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblEntityGroup" runat="server" Text="Company Group" />

                            <asp:TextBox ID="txtEntityGroup" runat="server" class="cssTextBox" MaxLength="30" />
                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblLocation" runat="server" Text="Location" />
                            <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocation" CssClass="cssDropdown" MaxLength="50" DataTextField="Description" DataValueField="Code" OnDataBound="lst_DataBound"   style="width:100%;"/>
                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown"
                                DataSourceID="dtsStatus" DataTextField="Description"
                                DataValueField="Code" OnDataBound="lst_DataBound"   style="width:100%;"/>
                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblBankTokenRefNo" runat="server" Text="Ref No" />
                            <asp:TextBox ID="txtBankTokenRefNo" runat="server" class="cssTextBox"   style="width:100%;"/>
                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblCompany" runat="server" Text="Company" />
                            <asp:DropDownList ID="lstOrgStruct" runat="server" DataSourceID="dtsOrgStruct" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="cssDropdown" OnDataBound="lst_DataBound"   style="width:100%;" />
                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>




    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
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
    <asp:UpdatePanel ID="udpList" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwList" runat="server"
                DataSourceID="dtsList"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Item_Code"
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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="EntityGroup_Desc" HeaderText="Group ID" ControlStyle-Width="150px" SortExpression="EntityGroup_Desc" HeaderStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="OrgStruct_Desc" HeaderText="Company ▲" SortExpression="OrgStruct_Desc" HeaderStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="Bank_Desc" HeaderText="Bank ▲"  SortExpression="Bank_Desc" HeaderStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="Location_Desc" HeaderText="Location ▲"  SortExpression="Location_Desc" HeaderStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="BankToken_RefNo" HeaderText="Ref No"  SortExpression="BankToken_RefNo" HeaderStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="Status_Desc" HeaderText="Status"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Center" />
                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpList">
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

