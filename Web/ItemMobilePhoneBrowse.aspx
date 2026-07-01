<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ItemMobilePhoneBrowse.aspx.vb" Inherits="ItemMobilePhoneBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- grid --%>
    <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemMobilePhoneManager" DataObjectTypeName="ItemMobilePhone" SelectMethod="GetItemMobilePhoneList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:Parameter Name="rStrItemCode" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtModel" Name="rStrModel" Type="String" />
            <asp:ControlParameter ControlID="txtIMEINo" Name="rStrIMEINo" Type="String" />
            <asp:QueryStringParameter Name="rStrBrandCode" Type="String" DefaultValue="" />
            <asp:QueryStringParameter Name="rStrProviderCode" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="lstCompany" Name="rStrCompany" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPHONEHEADSTATUS" Type="String" />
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

                            <asp:Label ID="lblModel" runat="server" Text="Phone Model" />
                            <asp:TextBox ID="txtModel" runat="server" CssClass="cssTextBox" MaxLength="30" style="width:100%;" />



                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblIMEINo" runat="server" Text="IMEI#" />

                            <asp:TextBox ID="txtIMEINo" runat="server" class="cssTextBox" MaxLength="50" style="width:100%;" />




                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown"
                                DataSourceID="dtsItemStatus" DataTextField="Description"
                                DataValueField="Code"  OnDataBound="lst_DataBound" style="width:100%;" />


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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Item_Code" HeaderText="Code ▲" ControlStyle-Width="100px" SortExpression="Item_Code" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Brand_Desc" HeaderText="Brand"  SortExpression="Brand_Desc" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Model" HeaderText="Model"  SortExpression="Model" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="OwnedCompany_Desc" HeaderText="Company"  SortExpression="OwnedCompany_Desc" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="ItemMobileProvider_Desc" HeaderText="Provider"  SortExpression="ItemMobileProvider_Desc" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="IMEI_Number" HeaderText="IMEI#" ControlStyle-Width="100px" SortExpression="IMEI_Number" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Serial_Number" HeaderText="Serial No" ControlStyle-Width="100px" SortExpression="Serial_Number" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="PIN_Number" HeaderText="PIN#"  SortExpression="PIN_Number" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Status_Desc" HeaderText="Status"  SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left" />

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

