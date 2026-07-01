<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="BankTokenList.aspx.vb" Inherits="BankTokenList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <%-- grid --%>
    <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemBankTokenManager" DataObjectTypeName="ItemBankToken" SelectMethod="GetItemBankTokenList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:Parameter DefaultValue="" Name="rStrBankCode" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrLocationCode" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrOrgStructCode" Type="String" />
            <asp:ControlParameter ControlID="txtEntityGroup" Name="rStrEntityGroup" Type="String" />
            <asp:Parameter DefaultValue="" Name="rStrBankTokenRefNo" Type="String" />
            <asp:ControlParameter ControlID="txtEmpID" DefaultValue="" Name="rStrEmpID" Type="String" />
            <asp:Parameter DefaultValue="A" Name="rStrStatus" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <%-- search --%>



    <div class="modal-content">

        <div class="modal-body">
            <div class="row">
                <div class="col-sm-6 col-lg-3">

                    <asp:Label ID="lblEntityGroup" runat="server" Text="Company Group" CssClass="form-label" Style="float: left;" />
                    <asp:TextBox ID="txtEntityGroup" runat="server" class="cssTextBox form-control input" MaxLength="30" ReadOnly="true" />


                </div>
                <div class="col-sm-6 col-lg-3">
                    <asp:Label ID="lblBankTokenRefNo" runat="server" Text="Ref No" CssClass="form-label" Style="float: left;" />

                    <asp:HiddenField ID="txtRequestSysNo" runat="server" />
                    <asp:HiddenField ID="txtEmpID" runat="server" />
                    <asp:HiddenField ID="txtBankTokenSysNo" runat="server" />
                    <asp:DropDownList ID="lstBankToken" runat="server" DataSourceID="dtsList" DataTextField="BankToken_RefNo" DataValueField="BankToken_SysNo"
                        class="cssDropdown form-control input" OnDataBound="lst_DataBound" OnSelectedIndexChanged="lstBankToken_OnSelectedIndexChanged" AutoPostBack="true" />
                    <asp:RequiredFieldValidator ID="rfvBankToken" runat="server"
                        ControlToValidate="lstBankToken" Display="None" ValidationGroup="select"
                        ErrorMessage="Please select Token No/ Bank Access Code" InitialValue="" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server"
                        TargetControlID="rfvBankToken" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                    <div class="row">
                        <div class="col-12" style="padding-top: 5px;">
                            <div class="btn-group-customize btn-group col-12" style="padding: 0; text-align: right;">
                                <asp:Button ID="btnSelect" runat="server" Text="Select" ValidationGroup="select" Style="width: 100px;" />
                                <asp:Button ID="btnHandover" runat="server" Text="Handover Item" Style="width: 100px;" />
                            </div>
                        </div>
                    </div>
                </div>

            </div>

        </div>


    </div>




    <div class="cssSearchPanel" style="border: solid 1px;">
    </div>
    <br />
    <br />
    <asp:Label ID="lblExisting" runat="server" Text="Existing Bank Token"></asp:Label>
    <UserDefined:CustomGridview ID="gvwExisting" runat="server" CellPadding="4" PagerSettings-Position="Top"
        GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
        AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
        RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
        PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
        RowStyle-VerticalAlign="Top" Width="100%">
        <Columns>
            <asp:BoundField DataField="OrgStruct_Desc" SortExpression="OrgStruct_Desc" HeaderText="Company" HeaderStyle-Width="300px" />
            <asp:BoundField DataField="Bank_Desc" SortExpression="Bank_Desc" HeaderText="Bank" HeaderStyle-Width="200px" />
            <asp:BoundField DataField="Location_Desc" SortExpression="Location_Desc" HeaderText="Bank Location" HeaderStyle-Width="200px" />
            <asp:BoundField DataField="AccessRight_Desc" SortExpression="AccessRight_Desc" HeaderText="Access" HeaderStyle-Width="200px" />
        </Columns>
    </UserDefined:CustomGridview>
    <br />
    <br />
    <asp:Label ID="lblNew" runat="server" Text="New Bank Token"></asp:Label>
    <UserDefined:CustomGridview ID="gvwNew" runat="server" CellPadding="4" PagerSettings-Position="Top"
        GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
        AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
        RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
        PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
        RowStyle-VerticalAlign="Top" Width="100%">
        <Columns>
            <asp:BoundField DataField="BankToken_Company_Desc" SortExpression="" HeaderText="Company" />
            <asp:BoundField DataField="BankToken_Bank_Desc" SortExpression="" HeaderText="Bank" />
            <asp:BoundField DataField="BankToken_BankLocation_Desc" SortExpression="" HeaderText="Bank Location" />
            <asp:BoundField DataField="BankToken_AccessRight_Desc" SortExpression="" HeaderText="Access" />
            <asp:TemplateField HeaderText="Action" SortExpression="">
                <ItemTemplate>
                    <asp:HiddenField ID="txtEntityGroupCode" runat="server" Value='<%# Eval("BankToken_CompanyGroup_Code")%>' />
                    <asp:Label ID="lblBankTokenAction" runat="server" Text='<%# Eval("BankToken_Action_Desc") + " " + Eval("BankToken_AccessRight_Desc")%>' Width="150px" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </UserDefined:CustomGridview>



    <%-- Confirmation handover --%>
    <ajaxToolkit:ModalPopupExtender ID="mpeHandover" runat="server" TargetControlID="btnHandover" PopupControlID="pnlHandover"
        CancelControlID="btnHandoverCancel" OkControlID="btnHandoverOK" BackgroundCssClass="cssPopupModalBackground" />


    <asp:Panel ID="pnlHandover" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

        <div class="modal-content rounded-0">
            <div class="modal-body p-4 px-5">
                <div class="main-content text-center">
                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                    </a>
                    <div class="warp-icon mb-4">
                        <img height="36" alt="..." src="../Images/icons/png-orange-error-warning-icon.png">
                    </div>
                    <div>
                        <asp:Label runat="server" ID="lblHandoverTitle" Text="Confirmation" CssClass="modal-title" />
                        <asp:Literal runat="server" ID="litHandover" Text="" />

                        <div class="d-flex modal-btn-panel">
                            <div class="mx-auto">
                                <asp:Button ID="btnHandoverOK" runat="server" Text="OK" class="cssButton" />
                                <asp:Button ID="btnHandoverCancel" runat="server" Text="Cancel" class="cssButton" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>



</asp:Content>

