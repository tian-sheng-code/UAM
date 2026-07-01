<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeBehind="MasterEmployeeBankBrowse.aspx.vb" Inherits="MasterEmployeeBankBrowse" %>

<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>
<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- select master Item Category --%>
    <asp:ObjectDataSource ID="dtsMasterEmployeeBank" runat="server" TypeName="EmployeeManager" SelectMethod="GetMasterEmployeeBanks" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchCode" Name="rStrBankCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrBankName" Type="String" />

            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />

        </SelectParameters>
    </asp:ObjectDataSource>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewMasterEmployeeBank" runat="server" Text="Add New Bank" OnClick="btnAddNewMasterEmployeeBank_Click" class="cssButton" Style="display: none" />
        </div>

    </div>

    <%-- buttons --%>


    <asp:HiddenField ID="txtUserID" runat="server" />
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
                    <asp:Button ID="btnSearchMasterEmployeeBank" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchMasterEmployeeBank_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblDescription" runat="server" Text="Bank Name" />
                            <asp:TextBox ID="txtSearchDescription" runat="server" class="form-control input cssTextBox" Width="350px" MaxLength="0" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblCode" runat="server" Text="Code" Style="display: none" />
                            <asp:TextBox ID="txtSearchCode" runat="server" class="cssTextBox" Width="350px" MaxLength="0" Style="display: none" />
                        </div>

                    </div>

                </div>
            </div>
        </div>
    </div>


    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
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
    <asp:UpdatePanel ID="udpMasterEmployeeBank" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwMasterEmployeeBank" runat="server"
                DataSourceID="dtsMasterEmployeeBank"
                ShowHeaderWhenEmpty="true"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Bank_Account_BankCode,Bank_Account_BranchCode"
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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Bank_Account_BankCode,Bank_Account_BranchCode" DataNavigateUrlFormatString="~/MasterEmployeeBankEntry.aspx?bank={0}&branch={1}" DataTextField="Bank_Account_BankCode" HeaderText="Bank Code ▲" ControlStyle-Width="90px" SortExpression="Bank_Code" HeaderStyle-HorizontalAlign="Left" Visible="false" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Bank_Account_BankCode,Bank_Account_BranchCode" DataNavigateUrlFormatString="~/MasterEmployeeBankEntry.aspx?bank={0}&branch={1}" DataTextField="Bank_Account_BankShortName" HeaderText="Bank Short Name" ControlStyle-Width="120px" SortExpression="Bank_Short_Name" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Bank_Account_BankCode,Bank_Account_BranchCode" DataNavigateUrlFormatString="~/MasterEmployeeBankEntry.aspx?bank={0}&branch={1}" DataTextField="Bank_Account_BranchCode" HeaderText="Branch Code" ControlStyle-Width="65px" SortExpression="" HeaderStyle-HorizontalAlign="Left" Visible="false" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Bank_Account_BankCode,Bank_Account_BranchCode" DataNavigateUrlFormatString="~/MasterEmployeeBankEntry.aspx?bank={0}&branch={1}" DataTextField="Bank_Account_BankName" HeaderText="Bank Name" SortExpression="Bank_Name" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Bank_Account_BankCode,Bank_Account_BranchCode" DataNavigateUrlFormatString="~/MasterEmployeeBankEntry.aspx?bank={0}&branch={1}" DataTextField="Bank_Account_ACHBankCode" HeaderText="ACH Bank Code" ControlStyle-Width="80px" SortExpression="ACHBank_Code" HeaderStyle-HorizontalAlign="Left" />
                </Columns>
            </UserDefined:CustomGridview>

        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchMasterEmployeeBank" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpMasterEmployeeBank">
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
