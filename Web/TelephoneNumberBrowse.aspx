<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="TelephoneNumberBrowse.aspx.vb" Inherits="TelephoneNumberBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


    <%-- grid --%>
    <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="TelephoneNumberManager" DataObjectTypeName="TelephoneNumber" SelectMethod="GetTelephoneNumberList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtExtNo" Name="rStrExtNo" Type="String" />
            <asp:ControlParameter ControlID="txtDIDNo" Name="rStrDIDNo" Type="String" />
            <asp:ControlParameter ControlID="lstStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
            <asp:Parameter Name="rStrSort" Type="String" DefaultValue="" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERTELPNOHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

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
                        <div class="cssLabel col-sm-6 col-lg-3">

                            <asp:Label ID="lblExtNo" runat="server" Text="Ext No" />
                            <asp:TextBox ID="txtExtNo" runat="server" CssClass="cssTextBox" style="width:100%;" MaxLength="20" />

                        </div>
                        <div class="cssLabel col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown"
                                DataSourceID="dtsStatus" DataTextField="Description"
                                DataValueField="Code" style="width:100%;" OnDataBound="lst_DataBound" />
                        </div>
                        <div class="cssLabel col-sm-6 col-lg-3">
                            <asp:Label ID="lblDIDNo" runat="server" Text="DID No" />

                            <asp:TextBox ID="txtDIDNo" runat="server" class="cssTextBox" style="width:100%;" MaxLength="15" />
                        </div>


                    </div>





                </div>
            </div>
        </div>
    </div>



    <%-- search --%>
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
                DataKeyNames="Ext_No"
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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="Ext_No" HeaderText="Ext No ▲" SortExpression="Ext_No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="DID_No" HeaderText="DID" SortExpression="DID_No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="Status_Desc" HeaderText="Status" SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="Emp_ID" HeaderText="Employee ID" SortExpression="Emp_ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="Emp_Name" HeaderText="Employee Name" SortExpression="Emp_Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="Floor" HeaderText="Floor" SortExpression="Floor" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="OrgStruct_Desc" HeaderText="Company" SortExpression="OrgStruct_Desc" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}" DataTextField="Dept_Desc" HeaderText="Department" SortExpression="Dept_Desc" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />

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

