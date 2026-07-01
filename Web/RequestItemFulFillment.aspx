<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RequestItemFulfillment.aspx.vb" Inherits="RequestItemFulFillment" ValidateRequest="false" %>

<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsFulfillments" runat="server" TypeName="RequestItemManager" SelectMethod="GetRequestItemListForFulFillment" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSearchEmpID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmpName" Name="rStrEmployeeName" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrItemCode" Type="String" />
            <asp:ControlParameter ControlID="txtSearchItemDesc" Name="rStrItemDesc" Type="String" />
            <asp:ControlParameter ControlID="txtRequestStatus" Name="rStrRequestStatus" Type="String" />
            <asp:ControlParameter ControlID="txtRequestDetailStatus" Name="rStrRequestDetailStatus" Type="String" />
            <asp:QueryStringParameter Name="rBlnFilterByItemProvider" DefaultValue="true" Type="Boolean" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Browse" />
        </div>
    </div>

    <asp:HiddenField ID="txtRequestDetailStatus" runat="server" />
    <asp:HiddenField ID="txtRequestStatus" runat="server" />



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
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" Style="display: inline-block;" class="btn btn-accordion" />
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
                            <asp:Label ID="lblSearchItemDesc" runat="server" Text="Item" />

                            <asp:TextBox ID="txtSearchItemDesc" runat="server" class="cssTextBox form-control input" MaxLength="50" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmpName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtSearchEmpName" runat="server" class="cssTextBox form-control input" MaxLength="100" />

                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>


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
    <asp:UpdatePanel ID="udpFulfillment" runat="server">
        <ContentTemplate>
            <UserDefined:CustomGridview ID="gvwFulfillment" runat="server"
                DataSourceID="dtsFulfillments"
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
                    <asp:TemplateField HeaderText="Request No" SortExpression="Request_RefNo">
                        <ItemTemplate>
                            <asp:Label ID="lblRequestNo" runat="server" Text='<%# Eval("Request_RefNo") %>' ToolTip="" />
                            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Eval("Company_Code") %>' />
                            <asp:HiddenField ID="txtRequestSysNo" runat="server" Value='<%# Eval("Request_SysNo") %>' />
                            <asp:HiddenField ID="txtItemCode" runat="server" Value='<%# Eval("Item_Code")%>' />
                            <asp:HiddenField ID="txtEmpID" runat="server" Value='<%# Eval("Emp_ID")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee ID" SortExpression="Emp_ID">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployeeID" runat="server" Text='<%# Eval("Emp_ID")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee Name" SortExpression="Emp_Name">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("Emp_Name")  %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item" SortExpression="Item_Desc">
                        <ItemTemplate>
                            <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Item_Desc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item" SortExpression="RequestItemAction_Desc">
                        <ItemTemplate>
                            <asp:Label ID="lblRequestAction" runat="server" Text='<%# Eval("RequestItemAction_Desc")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Details" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblItemInfo" runat="server" Text='<%# Eval("Item_Info")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="View" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" CssClass="cssLink" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Remark">
                        <ItemTemplate>
                            <asp:TextBox ID="txtRemark" runat="server" class="cssTextBox" MaxLength="500" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Done">
                        <ItemTemplate>
                            <asp:HiddenField ID="txtItemSysNo" runat="server" OnValueChanged="txtItemSysNo_OnValueChanged" />
                            <asp:HiddenField ID="txtEntityGroupCode" runat="server" Value='<%# Eval("EntityGroup_Code")%>' />
                            <UserDefined:GridPopup ID="gppItem"
                                Popup_URL="popup_pages/BankTokenList.aspx"
                                Popup_WindowName="UserWindow"
                                Popup_Width="800px"
                                Popup_Height="520px"
                                Popup_Left="100px"
                                Popup_Top="100px"
                                Parameter_Value1=""
                                Button_CSS="cssButtonPopUp"
                                AutoPostBack="True"
                                TargetControlID="txtItemSysNo"
                                runat="server" />
                            <asp:ImageButton ID="btnDone" runat="server" ImageUrl="~/images/gridview/ok.png" OnClick="btnDone_Click" CausesValidation="false" />

                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </UserDefined:CustomGridview>


            <asp:Button runat="server" ID="btnPopupForConfirmFulfillment" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeConfirmFulfillment" runat="server" TargetControlID="btnPopupForConfirmFulfillment" PopupControlID="pnlConfirmFulfillment" CancelControlID="btnConfirmFulfillmentCancel" BackgroundCssClass="cssPopupModalBackground" />



            <asp:Panel ID="pnlConfirmFulfillment" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblConfirmFulfillment" Text="Information" CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litConfirmFulfillment" Text="Do you want to proceed with fulfillment of item <ItemDesc> request <RequestRefNo>?" />
                                <asp:HiddenField ID="txtSelectedIndex" runat="server" />
                                <asp:HiddenField ID="txtRequestSysNoPrint" runat="server" />
                                <asp:HiddenField ID="txtItemSysNoPrint" runat="server" />
                                <asp:HiddenField ID="txtItemCodePrint" runat="server" />
                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnConfirmFulfillmentOK" runat="server" Text="OK" class="cssButton" OnClick="btnConfirmFulfillmentOK_Click" />
                                        <asp:Button ID="btnConfirmFulfillmentCancel" runat="server" Text="Cancel" class="cssButton" />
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




    <!-- success aproval -->
    <asp:Button runat="server" ID="btnPopupForFulfillmentDone" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeFulfillmentDone" runat="server" TargetControlID="btnPopupForFulfillmentDone" PopupControlID="pnlFulfillmentDone" BackgroundCssClass="cssPopupModalBackground" />

    <asp:Panel ID="pnlFulfillmentDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

        <div class="modal-content rounded-0">
            <div class="modal-body p-4 px-5">
                <div class="main-content text-center">
                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                    </a>
                    <div class="warp-icon mb-4">
                        <img height="36" alt="..." src="Images/icons/tick_green.png">
                    </div>
                    <div>
                        <asp:Label runat="server" ID="lblFulfillmentDoneTitle" Text="Information" CssClass="modal-title" />
                        <asp:Literal runat="server" ID="litFulfillmentDone" Text="Request's fulfillment is done. Do you want to print?" />

                        <div class="d-flex modal-btn-panel">
                            <div class="mx-auto">
                                <asp:Button ID="btnFulfillmentDoneOK" runat="server" Text="OK" class="cssButton" OnClick="btnFulfillmentDoneOK_Click" />
                                <asp:Button ID="btnFulfillmentDoneCancel" runat="server" Text="Cancel" class="cssButton" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Button runat="server" ID="btnSubscriptionFail" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeSubscriptionFail" runat="server" PopupControlID="pnlSubscriptionFail" TargetControlID="btnSubscriptionFail" BackgroundCssClass="cssPopupModalBackground" />

    <asp:Panel ID="pnlSubscriptionFail" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

        <div class="modal-content rounded-0">
            <div class="modal-body p-4 px-5">
                <div class="main-content text-center">
                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                    </a>
                    <div class="warp-icon mb-4">
                        <img height="36" alt="..." src="Images/icons/png-orange-error-warning-icon.png">
                    </div>
                    <div>
                        <asp:Label runat="server" ID="Label1" Text="Information" CssClass="modal-title" />
                        <asp:Literal runat="server" ID="lblSubscriptionFail" Text="" />
                        <div class="d-flex modal-btn-panel">
                            <div class="mx-auto">
                                <asp:Button ID="Button2" runat="server" Text="Close" class="cssButton" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpFulfillment">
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


