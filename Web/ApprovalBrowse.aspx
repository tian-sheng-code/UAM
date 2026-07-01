<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ApprovalBrowse.aspx.vb" Inherits="ApprovalBrowse" ValidateRequest="false" %>

<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Server --%>
    <asp:ObjectDataSource ID="dtsApprovals" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetApprovals" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstSearchRequestCategory" Name="rStrRequestCategory" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrSystemDesc" Type="String" />
            <asp:ControlParameter ControlID="lstSearchSystemDescription" Name="rStrAppOwner" Type="String" PropertyName="Text" />
            <asp:ControlParameter ControlID="lstSearchRequestType" Name="rStrRequestType" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateFrom" Name="rStrFromDate" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateTo" Name="rStrToDate" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrRequestStatus" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsSearchStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSSEARCHAPPROVALSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequestClassification" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCLASSIFICATION" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsAppOwner" runat="server" SelectMethod="GetApplicationOwnerList" TypeName="ApprovalManager">
        <SelectParameters>
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>


    <%--    <div class="row col-12 col-lg-6 col-md-9 wrap-title">
        <div class="wrap-title-inner">
            <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle" />
        </div>
    </div>--%>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>



    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
    </asp:Panel>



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
                            <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" CssClass="label label-default" />


                            <asp:TextBox ID="txtSearchEmployeeID" runat="server" class="form-control input" MaxLength="80" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="label label-default" />

                            <asp:TextBox ID="txtSearchEmployeeName" runat="server" class="form-control input" MaxLength="80" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <div class="row">
                                <div class="col-12 col-md-6">
                                    <asp:Label ID="lblSearchRequestCategory" runat="server" CssClass="label label-default" Text="Request Category" />



                                    <asp:DropDownList ID="lstSearchRequestCategory" runat="server" class="form-control input" DataSourceID="dtsRequestClassification" DataValueField="Code" DataTextField="Description" OnDataBound="lstSearchRequestCategory_DataBound">
                                    </asp:DropDownList>

                                </div>
                                <div class="col-12 col-md-6">
                                    <asp:Label ID="lblSearchRequestType" runat="server" Text="Request Type" CssClass="label label-default" />
                                    <asp:DropDownList ID="lstSearchRequestType" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" class="form-control input" OnDataBound="lstSearchRequestType_DataBound" />

                                </div>

                            </div>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchAppOwner" runat="server" Text="Application Owner" CssClass="label label-default" />
                            <asp:DropDownList ID="lstSearchSystemDescription" runat="server" DataSourceID="dtsAppOwner" DataTextField="Description" DataValueField="Code" class="form-control input" OnDataBound="lstSearchSystemDescription_DataBound" />
                        </div>
                    </div>


                    <div class="row">

                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchDesc" runat="server" Text="Description" CssClass="label label-default" />

                            <asp:TextBox ID="txtSearchDescription" runat="server" class="form-control input" MaxLength="80" />
                        </div>
                        <div class="col-sm-6 col-lg-3">

                            <div class="row">
                                <div class="col-12 col-md-6">

                                    <asp:Label ID="lblRequestDate" runat="server" Text="Request Date From" CssClass="label label-default" />

                                    <asp:TextBox ID="txtSearchDateFrom" runat="server" class="form-control input datetimepicker" autocomplete="off" />
                                </div>
                                <div class="col-12 col-md-6">
                                    <asp:Label ID="lblSearchDateTo" runat="server" Text="To" CssClass="label label-default" />
                                    <asp:TextBox ID="txtSearchDateTo" runat="server" class="form-control input datetimepicker"  autocomplete="off" />
                                </div>

                            </div>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchStatus" runat="server" Text="Status" CssClass="label label-default" />

                            <asp:DropDownList ID="lstSearchStatus" runat="server" class="form-control input" DataSourceID="dtsSearchStatus" DataTextField="Description" DataValueField="Code" OnDataBound="lstSearchStatus_DataBound">
                            </asp:DropDownList>
                        </div>

                    </div>




                </div>
            </div>
        </div>
    </div>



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
    <asp:UpdatePanel ID="udpServerButton" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblWarning" runat="server" Text="" CssClass="cssLabelError" />

        </ContentTemplate>
    </asp:UpdatePanel>

    <div style="float: right; margin-bottom: 5px;">
        <asp:Button ID="btnRejectAll" runat="server" Text="Reject All" OnClick="btnRejectAll_Click" class="cssButtonMid" CausesValidation="true" Style="display: none" />
        <asp:Button ID="btnApproveAll" runat="server" Text="Approve All" OnClick="btnApproveAll_Click" class="cssButtonMid" CausesValidation="false" Style="display: none" />
    </div>

    <%-- grid --%>


    <asp:UpdatePanel ID="udpApproval" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div style="overflow-x: auto; width: 100%;">
                <UserDefined:CustomGridview ID="gvwApproval" runat="server"
                    DataSourceID="dtsApprovals"
                    CellPadding="4"
                    PagerSettings-Position="Top"
                    GridLines="Both"
                    AllowPaging="True"
                    PageSize="10"
                    DataKeyNames="Request_ID"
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
                        <asp:TemplateField HeaderText="Request Category" SortExpression="Request_Category" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <asp:Label ID="lblRequestCategory" runat="server" Text='<%# Eval("Request_Category") %>' Width="80px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description" SortExpression="System_Description" ItemStyle-Width="180px">
                            <ItemTemplate>
                                <asp:Label ID="lblDesc" runat="server" Text='<%# Eval("Request_ID") %>' Width="180px" ToolTip="" />
                                <asp:HiddenField ID="txtSystemCode" runat="server" Value='<%# Eval("System_Code") %>' />
                                <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Eval("Company_Code") %>' />
                                <asp:HiddenField ID="txtNavigateUrl" runat="server" Value='<%# Eval("Navigate_Url") %>' />
                                <asp:HiddenField ID="txtUserID" runat="server" Value='<%# Eval("Emp_ID") %>' />
                                <asp:HiddenField ID="txtRequestSysNo" runat="server" Value='<%# Eval("Request_Sys_No") %>' />
                                <asp:HiddenField ID="txtUserType" runat="server" Value='<%# Eval("User_Type") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Request Date" SortExpression="Request_Date" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblRequestDate" runat="server" Text='<%# Eval("Creation_Date") %>' Width="100px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Application Owner" SortExpression="System_Owner" ItemStyle-Width="180px">
                            <ItemTemplate>
                                <asp:Label ID="lblSystemOwner" runat="server" Text='<%# Eval("System_Owner")%>' Width="180px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee ID" SortExpression="Employee_ID" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblEmployeeID" runat="server" Text='<%# Eval("Emp_ID")%>' Width="100px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee Name" SortExpression="Employee_Name" ItemStyle-Width="180px">
                            <ItemTemplate>
                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("Emp_Name") %>' Width="180px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Request Type" SortExpression="Request_Type_Desc" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <asp:Label ID="lblRequestType" runat="server" Text='<%# Eval("Request_Type_Desc") %>' Width="80px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action" SortExpression="" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <asp:HiddenField ID="txtRequestStatus" runat="server" Value='<%# Eval("Status") %>' />
                                <asp:Label ID="lblRequestStatus" runat="server" Text='<%# Eval("Status_Desc") %>' Width="80px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remark" ItemStyle-Width="200px" Visible="false">
                            <ItemTemplate>
                                <asp:TextBox ID="txtRemark" runat="server" Width="200px" class="cssTextBox" MaxLength="500" />
                                <asp:CustomValidator ID="cvRemark" runat="server" ErrorMessage="Please enter remark. Remark is mandatory on Rejection." OnServerValidate="cvRemark_OnServerValidate" Display="None" ControlToValidate="txtRemark" ValidateEmptyText="true" Enabled="false" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="cvRemark" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Button ID="btnView" Text="Approve/Reject" runat="server" CausesValidation="false" Font-Underline="false" CssClass="cssButtonMid" />

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Commented By Reviewer" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>

                                <asp:Image ID="imgExclamation" runat="server" ImageUrl="~/images/gridview/exclamation.png" ToolTip="This request has comment(s)" Visible="false" />

                                <asp:HiddenField ID="txtReviewCommentCount" runat="server" Value='<%# Eval("Provider_Comment_Count") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Approval" ItemStyle-Width="60px" Visible="false">
                            <ItemTemplate>
                                <asp:ImageButton ID="btnApprove" runat="server" ImageUrl="~/images/gridview/ok.png" CommandName="Update" OnClick="btnApprove_Click" CausesValidation="false" />
                                <asp:ImageButton ID="btnReject" runat="server" ImageUrl="~/images/gridview/cancel.png" CommandName="Update" OnClick="btnReject_Click" CausesValidation="true" />
                                <asp:Label ID="lblConnStatus" runat="server" Text="" CssClass="cssLabelError" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="" ItemStyle-Width="20px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" Visible="false">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" Width="20px" OnCheckedChanged="chkSelectAll_CheckedChanged" AutoPostBack="true" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkDefaultValue" runat="server" Width="20px" OnCheckedChanged="chkDefaultValue_CheckedChanged" AutoPostBack="true" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </UserDefined:CustomGridview>
            </div>


        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>

    <!-- success aproval -->
    <asp:Button runat="server" ID="btnPopupForApproval" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeApproveDone" runat="server" TargetControlID="btnPopupForApproval" PopupControlID="pnlApproveDone" BackgroundCssClass="cssPopupModalBackground" />

    <asp:Panel ID="pnlApproveDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgApproveDone" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblApproveDoneTitle" Text="Information" CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litApproveDone" Text="Request(s) has been successfully approved." />
                                 

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnApproveDoneOK" runat="server" Text="OK" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

    

    <!-- reject aproval -->
    <asp:Button runat="server" ID="btnPopupForReject" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeRejectDone" runat="server" TargetControlID="btnPopupForReject" PopupControlID="pnlRejectDone" BackgroundCssClass="cssPopupModalBackground" />

    <asp:Panel ID="pnlRejectDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgRejectDone" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblRejectDoneTitle" Text="Information" CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litRejectDone" Text="Request(s) has been successfully rejected." />
                                 

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnRejectDoneOK" runat="server" Text="OK" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

    

    


    <%-- animation --%>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpApproval">
        <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>

    <script type="text/javascript">

        $(function () {

     

         

        });

   

</script>

</asp:Content>

