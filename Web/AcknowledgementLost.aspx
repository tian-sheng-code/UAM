<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="AcknowledgementLost.aspx.vb" Inherits="AcknowledgementLost" EnableEventValidation="false" %>

<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsAcknowledgements" runat="server" TypeName="RequestLostManager" SelectMethod="GetRequestLostList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmpID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmpName" Name="rStrEmployeeName" Type="String" />
            <asp:Parameter Name="rStrItemCode" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtSearchItemDesc" Name="rStrItemDesc" Type="String" />
            <asp:ControlParameter ControlID="lstSearchItemStatus" Name="rStrStatusCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtCheckItemProvider" Name="rStrItemProvider" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtReportingTo" Name="rStrReportingToID" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtHOD" Name="rStrHODID" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtRequestBy" Name="rStrRequestBy" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" DefaultValue="P" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- RequestLostHead ItemStatus --%>
    <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTLOSTHEADITEMSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <%-- RequestLostHead Status --%>
    <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTLOSTHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>
    <div class="buttons">
        <asp:HiddenField ID="txtRequestDetailStatus" runat="server" />
        <asp:HiddenField ID="txtRequestStatus" runat="server" />
        <asp:HiddenField ID="txtCheckItemProvider" runat="server" Value="1" />
        <asp:HiddenField ID="txtReportingTo" runat="server" />
        <asp:HiddenField ID="txtHOD" runat="server" />
        <asp:HiddenField ID="txtRequestBy" runat="server" />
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
                    <asp:Button ID="btnSearch" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearch_Click" class="btn btn-accordion" CausesValidation="false" />

                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmpID" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtSearchEmpID" runat="server" class="cssTextBox form-control input" MaxLength="12" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmpName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtSearchEmpName" runat="server" class="cssTextBox form-control input" MaxLength="100" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchStatus" runat="server" Text="Report Status" />
                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsStatus" DataTextField="Description" DataValueField="Code" class="cssDropdownMandatory form-control input" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchItemStatus" runat="server" Text="Item Status" />
                            <asp:DropDownList ID="lstSearchItemStatus" runat="server" DataSourceID="dtsItemStatus" DataTextField="Description" DataValueField="Code" class="cssDropdownMandatory form-control input" OnDataBound="lst_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchItemDesc" runat="server" Text="Item" />
                            <asp:TextBox ID="txtSearchItemDesc" runat="server" class="cssTextBox form-control input" MaxLength="50" />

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


    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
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
    <asp:UpdatePanel ID="udpAcknowledgement" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <UserDefined:CustomGridview ID="gvwAcknowledgement" runat="server"
                DataSourceID="dtsAcknowledgements"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="10"
                DataKeyNames="Request_SysNo"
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
                    <asp:TemplateField HeaderText="Request No" SortExpression="" ItemStyle-Width="120px" Visible="false">
                        <ItemTemplate>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Employee ID" SortExpression="Emp_ID">
                        <ItemTemplate>
                            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Eval("Company_Code") %>' />
                            <asp:HiddenField ID="txtRequestSysNo" runat="server" Value='<%# Eval("Request_SysNo") %>' />
                            <asp:HiddenField ID="txtHandoverSysNo" runat="server" Value='<%# Eval("Handover_SysNo")%>' />
                            <asp:HiddenField ID="txtSequence" runat="server" Value='<%# Bind("Sequence") %>' />
                            <asp:HiddenField ID="txtLostSysNo" runat="server" Value='<%# Bind("Lost_SysNo")%>' />
                            <asp:HiddenField ID="txtItemSysNo" runat="server" Value='<%# Bind("Item_SysNo")%>' />
                            <asp:HiddenField ID="txtCreatedBy" runat="server" Value='<%# Bind("Created_By")%>' />
                            <asp:HiddenField ID="txtStatus" runat="server" Value='<%# Bind("Status")%>' />

                            <asp:Label ID="lblEmployeeID" runat="server" Text='<%# Eval("Emp_ID")%>' Width="100px" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Employee Name" SortExpression="Emp_Name">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("Emp_Name")  %>' Width="100px" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Item" SortExpression="Item_Desc">
                        <ItemTemplate>
                            <asp:HiddenField ID="txtItemCode" runat="server" Value='<%# Bind("Item_code") %>' />
                            <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Item_Desc") %>' Width="180px" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Details" SortExpression="Item_Detail">
                        <ItemTemplate>
                            <asp:Label ID="lblItemDetail" runat="server" Text='<%# Eval("Item_Detail")%>' Width="180px" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Item Status" SortExpression="ItemStatus_Desc">
                        <ItemTemplate>
                            <asp:Label ID="lblItemStatusDesc" runat="server" Text='<%# Eval("ItemStatus_Desc")%>' Width="80px" />
                            <asp:HiddenField ID="txtItemStatusCode" runat="server" Value='<%# Eval("ItemStatus_Code")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Replacement Required" SortExpression="Replacement_Required">
                        <ItemTemplate>
                            <asp:Label ID="lblReplacementDesc" runat="server" Text='<%# Eval("Replacement_Required_Desc")%>' Width="80px" />
                            <asp:HiddenField ID="txtReplacementCode" runat="server" Value='<%# Eval("Replacement_Required")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Lost\Damage Date" SortExpression="ItemStatus_Date">
                        <ItemTemplate>
                            <asp:Label ID="lblStatusDate" runat="server" Width="100px" CssClass="cssTextBox" Text='<%# Eval("ItemStatus_Date")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Remarks" SortExpression="ItemStatus_Remarks">
                        <ItemTemplate>
                            <asp:Panel runat="server" ScrollBars="Auto" Height="80px">
                                <asp:Label ID="lblRemarks" runat="server" Text='<%# Eval("ItemStatus_Remarks")%>' Width="200px" />
                            </asp:Panel>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="58px">
                        <ItemTemplate>
                            <asp:ImageButton ID="btnApprove" runat="server" ImageUrl="~/images/gridview/ok.png" OnClick="btnApprove_Click" CausesValidation="false" />
                            <asp:ImageButton ID="btnReject" runat="server" ImageUrl="~/images/gridview/cancel.png" OnClick="btnReject_Click" CausesValidation="true" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </UserDefined:CustomGridview>

            <%-- Confirm Acknowledgement --%>
            <asp:Button runat="server" ID="btnPopupForConfirmAcknowledgement" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeConfirmAcknowledgement" runat="server" TargetControlID="btnPopupForConfirmAcknowledgement" PopupControlID="pnlConfirmAcknowledgement" CancelControlID="btnConfirmAcknowledgementCancel" BackgroundCssClass="cssPopupModalBackground" />



            <asp:Panel ID="pnlConfirmAcknowledgement" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="imgConfirmAcknowledgement" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblConfirmAcknowledgement" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Information, "Information")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litConfirmAcknowledgement" Text="Do you want to proceed with Acknowledgement of <ItemStatus> item - <ItemDesc>?" />
                                <asp:HiddenField ID="txtConfirmSelectedIndex" runat="server" />
                                <asp:HiddenField ID="txtConfirmStatus" runat="server" />

                                <asp:Panel runat="server" ID="pnlLocation" style="text-align:left;margin-top:10px;">
                                    <asp:Label runat="server" ID="Label2" Text='Item Location'></asp:Label>
                                    <asp:TextBox ID="txtitemLocation" runat="server"  Height="40px" style="font-size: 12px;font-weight: bold;" Width="100%" text='' TextMode="MultiLine" class="cssTextBox" Visible='<%# isMobileDamaged %>'/>
                                </asp:Panel>

                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnConfirmAcknowledgementApprove" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" OnClick="btnConfirmAcknowledgementApprove_Click" />
                                        <asp:Button ID="btnConfirmAcknowledgementReject" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" OnClick="btnConfirmAcknowledgementReject_Click" />
                                        <asp:Button ID="btnConfirmAcknowledgementCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>




            <%-- Confirmation auto create request --%>
            <asp:Button runat="server" ID="btnPopupForAutoCreateRequest" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeAutoCreateRequest" runat="server" TargetControlID="btnPopupForAutoCreateRequest" PopupControlID="pnlAutoCreateRequest" CancelControlID="btnAutoCreateRequestCancel" BackgroundCssClass="cssPopupModalBackground" />



            <asp:Panel ID="pnlAutoCreateRequest" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="Image3" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblAutoCreateRequestTitle" Text="Confirmation" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litAutoCreateRequest" Text="" />

                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnAutoCreateRequestOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonYes, "Yes")%>' class="cssButton" OnClick="btnAutoCreateRequestOK_Click" />
                                        <asp:Button ID="btnAutoCreateRequestCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonNo, "No")%>' class="cssButton" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <%-- Complete Acknowledgement Process --%>
            <asp:Button runat="server" ID="btnPopupForCompleteAcknowledgement" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeCompleteAcknowledgement" runat="server" TargetControlID="btnPopupForCompleteAcknowledgement" PopupControlID="pnlCompleteAcknowledgement" OkControlID="btnCompleteAcknowledgementOK" BackgroundCssClass="cssPopupModalBackground" />



            <asp:Panel ID="pnlCompleteAcknowledgement" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="Image4" ImageUrl="~/Images/icons/tick_green.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblCompleteAcknowledgementTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Information, "Information")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litCompleteAcknowledgement" Text="" />
                                <asp:HiddenField ID="txtCompleteAcknowledgementRequestSysNo" runat="server" />

                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnCompleteAcknowledgementOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" />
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
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpAcknowledgement">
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

