<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="LockerMasterBrowse.aspx.vb" Inherits="LockerMasterBrowse" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- grid --%>
    <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="LockerManager" DataObjectTypeName="Locker" SelectMethod="GetLockerList" SortParameterName="rStrSort">
        <SelectParameters>

            <asp:ControlParameter ControlID="txtSearchLockerCode" Name="rStrLockerCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchFloor" Name="rStrFloor" Type="String" />
            <asp:ControlParameter ControlID="txtSearchLocation" Name="rStrLocation" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmpID" Name="rStrEmpID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmpName" Name="rStrEmpName" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsLockerStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSLOCKERHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" CssClass="cssButtonMid" Style="display: none" />
            <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" OnClick="btnExportToExcel_Click" class="cssButtonMid" />
            <asp:Button ID="btnAssign" runat="server" Text="Assign" OnClick="btnAssign_Click" CssClass="cssButtonMid" />
            <asp:Button ID="btnAddNew" runat="server" Text="Add New Locker" OnClick="btnAddNew_Click" CssClass="cssButton" />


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
                    <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" Text="Search" Style="display: inline-block;" class="btn btn-accordion" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchFloor" runat="server" Text="Floor" />
                            <asp:TextBox ID="txtSearchFloor" runat="server" CssClass="cssTextBox form-control input" MaxLength="200" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchLocation" runat="server" Text="Location" />

                            <asp:TextBox ID="txtSearchLocation" runat="server" CssClass="cssTextBox form-control input" MaxLength="200" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmpID" runat="server" Text="Employee ID" />


                            <asp:TextBox ID="txtSearchEmpID" runat="server" CssClass="cssTextBox form-control input" MaxLength="12" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmpName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtSearchEmpName" runat="server" CssClass="cssTextBox form-control input" MaxLength="200" />

                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstSearchStatus" runat="server" CssClass="cssDropdown form-control input"
                                DataSourceID="dtsLockerStatus" DataTextField="Description"
                                DataValueField="Code" OnDataBound="lst_DataBound" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchLockerCode" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtSearchLockerCode" runat="server" CssClass="cssTextBox form-control input" MaxLength="12" />



                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
        <div class="cssSearchPanelDiv">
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
    <asp:UpdatePanel ID="udpList" runat="server">
        <ContentTemplate>

            <UserDefined:CustomGridview ID="gvwList" runat="server"
                DataSourceID="dtsList"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Locker_SysNo"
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
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Locker_SysNo" DataNavigateUrlFormatString="~/LockerMasterEntry.aspx?id={0}" DataTextField="Floor" HeaderText="Floor" ControlStyle-Width="100px" SortExpression="Floor" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Locker_SysNo" DataNavigateUrlFormatString="~/LockerMasterEntry.aspx?id={0}" DataTextField="Location" HeaderText="Location" ControlStyle-Width="200px" SortExpression="Location" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Locker_SysNo" DataNavigateUrlFormatString="~/LockerMasterEntry.aspx?id={0}" DataTextField="Locker_Code" HeaderText="Locker ▲" ControlStyle-Width="150px" SortExpression="Locker_Code" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Locker_SysNo" DataNavigateUrlFormatString="~/LockerMasterEntry.aspx?id={0}" DataTextField="Status_Desc" HeaderText="Status" ControlStyle-Width="60px" SortExpression="Status_Desc" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Locker_SysNo" DataNavigateUrlFormatString="~/LockerMasterEntry.aspx?id={0}" DataTextField="Emp_ID" HeaderText="Employee ID" ControlStyle-Width="60px" SortExpression="Emp_ID" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Locker_SysNo" DataNavigateUrlFormatString="~/LockerMasterEntry.aspx?id={0}" DataTextField="Emp_Name" HeaderText="Employee Name" ControlStyle-Width="200px" SortExpression="Emp_Name" HeaderStyle-HorizontalAlign="Left" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:HiddenField runat="server" ID="txtLockerCode" Value='<%# Bind("Locker_Code")%>' />
                            <asp:HiddenField runat="server" ID="txtLockerSysNo" Value='<%# Bind("Locker_SysNo") %>' />
                            <asp:HiddenField runat="server" ID="txtEmpID" Value='<%# Bind("Emp_ID")%>' />
                            <asp:HiddenField runat="server" ID="txtEmpName" Value='<%# Bind("Emp_Name")%>' />
                            <asp:HiddenField runat="server" ID="txtLockerStatus" Value='<%# Bind("Status") %>' />

                            <asp:Button runat="server" ID="btnUnassign" Text="Unassign" OnClick="btnUnassign_Click" CssClass="cssButtonMid" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>



            <asp:Button runat="server" ID="btnPopupForConfirmUnassign" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeConfirmUnassign" runat="server" TargetControlID="btnPopupForConfirmUnassign" PopupControlID="pnlConfirmUnassign" CancelControlID="btnConfirmUnassignCancel" BackgroundCssClass="cssPopupModalBackground" />

            <asp:Panel ID="pnlConfirmUnassign" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><span class="icon-close2"></span></span></a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/iconConfirmation.gif">
                            </div>
                            <div>
                                <asp:HiddenField ID="txtSelectedIndex" runat="server" />
                                <asp:HiddenField ID="txtLockerSysNoPrint" runat="server" />
                                <asp:HiddenField ID="txtEmpIDPrint" runat="server" />
                                <asp:Label runat="server" ID="lblConfirmUnassign" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litConfirmUnassign" Text="Do you want to proceed with Unassign of locker <LockerCode> from <EmpID>/<EmpName>?" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnConfirmUnassignOK" runat="server" Text="OK" class="cssButton" OnClick="btnConfirmUnassignOK_Click" />
                                        <asp:Button ID="btnConfirmUnassignCancel" runat="server" Text="Cancel" class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

           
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
