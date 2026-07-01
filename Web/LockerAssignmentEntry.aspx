<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/CommonMasterPage.master" CodeBehind="LockerAssignmentEntry.aspx.vb" Inherits="LockerAssignmentEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <asp:ObjectDataSource ID="dtsLockerList" runat="server" SelectMethod="GetLockerListByStatus" TypeName="LockerManager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:Parameter Name="rStrLockerCode" Type="String" />
            <asp:Parameter Name="rStrFloor" Type="String" />
            <asp:Parameter Name="rStrLocation" Type="String" />
            <asp:Parameter Name="rStrStatus" Type="String" DefaultValue="A" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:HiddenField ID="txtSaveNew" runat="server" />

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>


    <%-- buttons --%>
    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnLockModeLockerAssignment" runat="server" Text="Edit Mode" CssClass="cssButton" CommandArgument="View" OnClick="btnLockModeLockerAssignment_Click" CausesValidation="false" Style="display: none" />
            <asp:Button ID="btnSaveLockerAssignment" runat="server" Text="Save" CssClass="cssButton" OnClick="btnSaveLockerAssignment_Click" />
            <asp:Button ID="btnCloseLockerAssignment" runat="server" CommandName="Cancel" Text="Close" CssClass="cssButton" CausesValidation="False" OnClick="btnCloseLockerAssignment_Click" />
        </div>

    </div>





    <asp:HiddenField ID="txtCompanyCode" runat="server" />
    <asp:HiddenField ID="txtSectionID" runat="server" />
    <asp:HiddenField ID="txtRequestDate" runat="server" />

    <div class="row">
        <div class="col-12 col-md-4">

            <asp:UpdatePanel ID="udpEmployeeSelect" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />
                    <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" />

                    <div class="input-group" style="max-width: 300px;">
                        <asp:TextBox ID="txtEmployeeName" runat="server" MaxLength="100" class="form-control input cssTextBoxReadOnly" Text='<%# Bind("Employee_ID") %>' ReadOnly="true" Visible="false" />

                        <asp:DropDownList ID="lstEmployee" OnTextChanged="lstEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lstEmployee_DataBound" runat="server" class="form-control input cssDropdownMandatory" />
                        <asp:RequiredFieldValidator Enabled="true" ID="rfvUserID" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Please select employee" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <div class="input-group-append">
                            <UserDefined:GridPopup ID="gppUser"
                                Popup_URL="popup_pages/EmployeeList.aspx"
                                Popup_WindowName="UserWindow"
                                Popup_Width="790px"
                                Popup_Height="485px"
                                Popup_Left="100px"
                                Popup_Top="100px"
                                Parameter_Value1="Item"
                                Button_CSS="cssButtonPopUp"
                                AutoPostBack="True"
                                TargetControlID="cphBody_txtSelectedUserID"
                                runat="server" />

                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>


            <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="udpEmployeeSelect">
                <ProgressTemplate>
                    <div class="progress">
                        <div class="master-overlay" style="display: block;">
                            <div class="overlay__inner">
                                <div class="overlay__content"><span class="spinner"></span></div>
                            </div>
                        </div>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>


        </div>
        <div class="col-12 col-md-4">
        </div>

    </div>



    <div class="cssBox">
        <div class="row">
            <div class="col-12 col-md-4">
                <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" CssClass="form-label" />
                <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 150px;" />
            </div>
            <div class="col-12 col-md-4">
                <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" CssClass="form-label" />
                <asp:TextBox ID="txtReportingToName" runat="server" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
            </div>
            <div class="col-12 col-md-4">
                <asp:Label ID="lblDepartment" runat="server" Text="Department" CssClass="form-label" />
                <asp:TextBox ID="txtDepartmentName" runat="server" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
            </div>

        </div>
        <div class="row">
            <div class="col-12 col-md-4">
                <asp:Label ID="lblCompany" runat="server" Text="Company" CssClass="form-label" />
                <asp:TextBox ID="txtCompanyName" runat="server" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
            </div>
            <div class="col-12 col-md-4">
                <asp:Label ID="lblHOD" runat="server" Text="HOD" CssClass="form-label" />
                <asp:TextBox ID="txtHODName" runat="server" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
            </div>
            <div class="col-12 col-md-4">
                <asp:Label ID="lblEmailAccount" runat="server" Text="Email Account" CssClass="form-label" />
                <asp:TextBox ID="txtEmailAccount" runat="server" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 250px;" />
            </div>

        </div>
    </div>

    <table width="100%">

        <%-- </table>   

      <table>--%>

        <tr runat="server" id="trUserRole">
            <td>
                <div class="row">
                    <div class="col-12 col-md-4">
                        <asp:Label ID="lblUserRole" runat="server" Text="User Role" class="form-label" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-12" style="max-width:500px;">
                        <asp:UpdatePanel ID="udpLockerDetail" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <UserDefined:CustomGridview ID="gvwDetailEdit" runat="server"
                                    CellPadding="4"
                                    PagerSettings-Position="Top"
                                    GridLines="Both"
                                    AllowPaging="False"
                                    PageSize="10"
                                    AllowSorting="false"
                                    EmptyDataText="There is no record found"
                                    AutoGenerateColumns="false"
                                    CssClass="table table-bordered table-condensed table-hover"
                                    HeaderStyle-CssClass="cssGridViewHeader"
                                    RowStyle-CssClass="cssGridViewRow"
                                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                    PagerStyle-CssClass="cssGridPager"
                                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                    OnRowDataBound="gvwDetailEdit_RowDataBound"
                                    RowStyle-VerticalAlign="Top" Width="100%">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200">
                                            <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.CorpPassCaption.Company, "Company")%></HeaderTemplate>
                                            <ItemTemplate>


                                                <asp:Label runat="server" ID="lblLockerCode" Text='<%# Bind("Locker_Code")%>'></asp:Label>
                                                <asp:HiddenField runat="server" ID="txtLockerSysNo" Value='<%# Bind("Locker_SysNo")%>' />
                                                <asp:HiddenField runat="server" ID="txtAction" Value='<%# Bind("Action")%>' />
                                                <asp:Panel runat="server" ID="pnlEditLocker">
                                                    <div class="input-group" style="max-width: 300px;">
                                                        <asp:DropDownList runat="server" ID="lstLockerCode" DataSourceID="dtsLockerList" DataTextField="Locker_Code" DataValueField="Locker_SysNo" AppendDataBoundItems="true" CssClass="cssDropdownMandatory" OnDataBound="lstLockerCode_DataBound" OnSelectedIndexChanged="lstLockerCode_SelectedIndexChanged">
                                                            <asp:ListItem />
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvLockerCode" runat="server" ControlToValidate="lstLockerCode" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.LockerRequired, "Please select Locker information")%>' Display="None" />
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vceLockerCode" runat="Server" TargetControlID="rfvLockerCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                                        <div class="input-group-append">
                                                            <UserDefined:GridPopup ID="gppUser"
                                                                Popup_URL="popup_pages/LockerList.aspx"
                                                                Popup_WindowName="UserWindow"
                                                                Popup_Width="790px"
                                                                Popup_Height="485px"
                                                                Popup_Left="100px"
                                                                Popup_Top="100px"
                                                                Button_CSS="cssButtonPopUp"
                                                                AutoPostBack="True"
                                                                TargetControlID="txtLockerSysNo"
                                                                runat="server" />

                                                        </div>
                                                    </div>
                                                </asp:Panel>






                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                                            <ItemTemplate>
                                                <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDelete_Click" CausesValidation="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </UserDefined:CustomGridview>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <div class="row">
                    <div class="col-12 col-md-4">
                        <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonAddNew, "Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
                    </div>
                </div>
            </td>

        </tr>

    </table>


    <%-- Session Expiration: Timer Start --%>
    <asp:UpdatePanel runat="server" ID="udpTimerSessionExpiration" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Timer runat="server" ID="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false" />
            <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server" />
            <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <%-- Session Expiration: Timer End --%>

    <%-- Session Extension: Timer Start --%>
    <asp:UpdatePanel runat="server" ID="udpTimerSessionExtension" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Timer runat="server" ID="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false" />
            <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


