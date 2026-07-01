<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ItemMobilePlanBrowse.aspx.vb" Inherits="ItemMobilePlanBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- grid --%>
    <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemMobilePlanManager" DataObjectTypeName="ItemMobilePlan" SelectMethod="GetItemMobilePlanList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:Parameter Name="rStrItemCode" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtAccountNo" Name="rStrAccountNo" Type="String" />
            <asp:ControlParameter ControlID="txtPhoneNo" Name="rStrPhoneNo" Type="String" />
            <asp:QueryStringParameter Name="rStrProviderCode" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="lstCompany" Name="rStrCompany" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPLANHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="true" Type="Boolean" />
            <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="IsLocalOperationCompany" DefaultValue="false" Type="Boolean" />
            <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- buttons --%>


    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" class="cssButtonMid" />
            <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" />
        </div>

    </div>

    <br />
    <br />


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
                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" Text="Search" runat="server" Style="display: inline-block;" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblAccountNo" runat="server" Text="Account No" />
                            <asp:TextBox ID="txtAccountNo" runat="server" CssClass="cssTextBox" Style="width: 100%;" MaxLength="25" />

                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblPhoneNo" runat="server" Text="Phone No" />

                            <asp:TextBox ID="txtPhoneNo" runat="server" class="cssTextBox" Style="width: 100%;" MaxLength="15" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />
                            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown"
                                DataSourceID="dtsItemStatus" DataTextField="Description"
                                DataValueField="Code" Style="width: 100%;" OnDataBound="lst_DataBound" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblCompany" runat="server" Text="Company" />
                            <asp:DropDownList ID="lstCompany" runat="server"
                                class="cssDropDown" DataSourceID="dtsOrgStruct" DataTextField="Short_Name"
                                DataValueField="OrgStruct_Code" Style="width: 100%;" OnDataBound="lst_DataBound" />
                        </div>

                    </div>


                </div>
            </div>
        </div>
    </div>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" style="display:none;" BorderWidth="1">
 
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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePlan_SysNo" DataNavigateUrlFormatString="~/ItemMobilePlanEntry.aspx?id={0}&sysno={1}" DataTextField="Item_Code" HeaderText="Code ▲" ControlStyle-Width="130px" SortExpression="Item_Code" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePlan_SysNo" DataNavigateUrlFormatString="~/ItemMobilePlanEntry.aspx?id={0}&sysno={1}" DataTextField="Account_Number" HeaderText="Account Number" ControlStyle-Width="130px" SortExpression="Account_Number" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePlan_SysNo" DataNavigateUrlFormatString="~/ItemMobilePlanEntry.aspx?id={0}&sysno={1}" DataTextField="Phone_Number" HeaderText="Phone Number" ControlStyle-Width="130px" SortExpression="Phone_Number" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePlan_SysNo" DataNavigateUrlFormatString="~/ItemMobilePlanEntry.aspx?id={0}&sysno={1}" DataTextField="OwnedCompany_Desc" HeaderText="Company"  SortExpression="OwnedCompany_Desc" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePlan_SysNo" DataNavigateUrlFormatString="~/ItemMobilePlanEntry.aspx?id={0}&sysno={1}" DataTextField="ItemMobileProvider_Desc" HeaderText="Provider"  SortExpression="ItemMobileProvider_Desc" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePlan_SysNo" DataNavigateUrlFormatString="~/ItemMobilePlanEntry.aspx?id={0}&sysno={1}" DataTextField="Status_Desc" HeaderText="Status"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left" />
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

