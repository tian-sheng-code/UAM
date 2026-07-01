<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="HandoverItemEntry.aspx.vb" Inherits="HandoverItemEntry" ValidateRequest="false" EnableEventValidation="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update Handover Item --%>
    <asp:ObjectDataSource ID="dtsHandoverItem" runat="server" DataObjectTypeName="HandoverItem" TypeName="HandoverItemManager"
        SelectMethod="GetHandoverItem"
        InsertMethod="InsertUpdateHandoverItem"
        UpdateMethod="InsertUpdateHandoverItem"
        DeleteMethod="UpdateHandoverItemStatus">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrHandoverSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
            <asp:QueryStringParameter Name="rStrRequestSysNo" QueryStringField="rsn" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsHandoverItemDetails" runat="server" SelectMethod="GetHandoverItemDetails" TypeName="HandoverItemManager" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrHandoverSysNo" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rStrRequestSysNo" Type="String" DefaultValue="" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsHandoverItemDetailStatusList" runat="server" SelectMethod="GetSYS_HandoverItemDetailStatus" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:HiddenField ID="txtUserID" runat="server" />
    <asp:HiddenField ID="txtExitClearance" runat="server" />
    <asp:HiddenField ID="hdnSeq" runat="server" />
    <asp:HiddenField ID="hdnUAMItemCode" runat="server" />
    <asp:HiddenField ID="hdnProcItemID" runat="server" />
    <asp:HiddenField ID="hdnProcItemName" runat="server" />

    <UserDefined:CustomFormView ID="frmHandoverItem" runat="server" Width="100%" DataSourceID="dtsHandoverItem">

        <%-- Item template --%>
        <ItemTemplate>


            <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
            <asp:HiddenField ID="txtSaveNew" runat="server" />
            <asp:HiddenField ID="txtSectionID" runat="server" Value='<%# Bind("Section_ID") %>' />
            <asp:HiddenField ID="txtHandoverSysNo" runat="server" Value='<%# Bind("Handover_SysNo") %>' />
            <asp:HiddenField ID="txtItemProviderCode" runat="server" Value='<%# Bind("ItemProvider_Code") %>' />
            <asp:HiddenField ID="txtStatus" runat="server" Value='<%# Bind("Status") %>' />
            <asp:HiddenField ID="txtCanPrint" runat="server" Value="1" />

            <asp:UpdatePanel ID="updMain" runat="server" UpdateMode="Conditional">
                <ContentTemplate>

                    <div class="col-12" style="margin-bottom: 25px;">
                        <div class="title2">
                            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                        </div>
                    </div>


                    <%-- buttons --%>

                    <div class="buttons" style="margin-bottom: 7px;">

                        <div class="btn-group-customize btn-group">
                            <asp:Button ID="btnRaisePR" runat="server" Text="Raise Purchase Request" class="cssButtonLong" OnClick="btnRaisePR_Click" CausesValidation="False" />
                            <asp:Button ID="btnSubmitforApproval" runat="server" Text="Submit for Approval" class="cssButtonSemiLong" OnClick="btnSubmitforApproval_Click" CausesValidation="False" />
                            <asp:Button ID="btnLockModeHandoverItem" runat="server" Text="Edit Mode" class="cssButtonMid" OnClick="btnLockModeHandoverItem_Click" CommandArgument="View" CausesValidation="False" />
                            <asp:Button ID="btnSaveHandoverItem" runat="server" Text="Save" class="cssButton" OnClick="btnSaveHandoverItem_Click" />
                            <asp:Button ID="btnSaveNewHandoverItem" runat="server" Text="Save & New" class="cssButtonMid" OnClick="btnSaveNewHandoverItem_Click" CommandArgument="SaveNew" Style="display: none" />
                            <asp:Button ID="btnDeleteHandoverItem" runat="server" Text="Delete" class="cssButton" OnClick="btnDeleteHandoverItem_Click" />
                            <asp:Button ID="btnPrintHandoverForm" runat="server" Text="Print Handover Form" class="cssButtonLong" OnClick="btnPrintHandoverForm_Click" />
                            <asp:Button ID="btnPrintPurchaseForm" runat="server" Text="Print Purchase Form" class="cssButtonLong" OnClick="btnPrintPurchaseForm_Click" />
                            <asp:Button ID="btnUnlockPurchaseForm" runat="server" Text="Unlock Purchase Form" class="cssButtonLong" OnClick="btnUnlockPurchaseForm_Click" />
                            <asp:Button ID="btnViewRequest" runat="server" Text="View Request" class="cssButtonMid" OnClick="btnViewRequest_Click" CausesValidation="false" />
                            <asp:Button ID="btnViewApprovalHistory" runat="server" Text="View Request Approval" Class="cssButtonSemiLong" OnClick="btnViewHistory_Click" CausesValidation="false" />
                            <asp:Button ID="btnAddNewHandoverItem" runat="server" Text="Add New" class="cssButton" OnClick="btnAddNewHandoverItem_Click" Style="display: none" />
                            <asp:Button ID="btnAuditHandoverItem" runat="server" Text="Audit" class="cssButton" OnClick="btnAuditHandoverItem_Click" Style="display: none" />
                            <asp:Button ID="btnCloseHandoverItem" runat="server" Text="Close" class="cssButton" OnClick="btnCloseHandoverItem_Click" CausesValidation="False" />

                        </div>

                    </div>

                    <div style="padding: 10px; border: 1px solid #dce0e4; margin-bottom: 15px; box-shadow: 0 15px 12px -12px rgb(0 0 0 / 60%);">
                        <% If Not IsInsertForm Then %>
                        <div class="row">
                           <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblHandoverRefNo" runat="server" Text="Handover Form" CssClass="form-label" />
                                <asp:TextBox ID="txtHandoverRefNo" runat="server" Text='<%# Bind("Handover_RefNo") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>

                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblDate" runat="server" Text="Date" CssClass="form-label" />
                                <asp:TextBox ID="txtCreationDate" runat="server" Text='<%# Bind("Creation_date") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="True" />
                            </div>

                           <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblStatus" runat="server" Text="Status" CssClass="form-label" />
                                <asp:TextBox ID="txtStatusDesc" runat="server" Text='<%# Bind("Status_Desc") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="True" />
                            </div>
                        </div>
                        <% End if %>
                        <div class="row">
                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblRequestRefNo" runat="server" Text="Request Form" CssClass="form-label" />
                                <asp:HiddenField ID="txtRequestSysNo" runat="server" OnValueChanged="txtRequestSysNo_OnValueChanged" Value='<%# Bind("Request_SysNo") %>' />
                                <asp:HiddenField ID="txtRequestItemStatus" runat="server" />
                                <div class="input-group" style="max-width: 300px;">
                                    <asp:TextBox ID="txtRequestRefNo" runat="server" Text='<%# Bind("Request_RefNo") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                                    <div class="input-group-append">
                                        <UserDefined:GridPopup ID="gppRequestItem"
                                            Popup_URL="popup_pages/RequestItemList.aspx"
                                            Popup_WindowName="UserWindow"
                                            Popup_Width="800px"
                                            Popup_Height="520px"
                                            Popup_Left="100px"
                                            Popup_Top="100px"
                                            Parameter_Value1=""
                                            Button_CSS="cssButtonPopUp"
                                            AutoPostBack="True"
                                            TargetControlID="cphBody_frmHandoverItem_txtRequestSysNo"
                                            runat="server" Visible='false' />
                                    </div>
                                </div>
                            </div>

                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />

                                <asp:TextBox ID="txtEmployeeName" runat="server" Text='<%# Bind("Employee_Name") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>
                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" CssClass="form-label" />

                                <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>

                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblPurchaseFormPrintedDate" runat="server" Text="Purchase Form Printed Date" CssClass="form-label" />

                                <asp:TextBox ID="txtPurchaseFormPrintedDate" runat="server" class="cssTextBoxReadOnly form-control input" ReadOnly="true" Text='<%# Bind("PurchaseFormPrinted_Date")%>' />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblCompany" runat="server" Text="Company" CssClass="form-label" />

                                <asp:TextBox ID="txtCompanyName" runat="server" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>

                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblDepartment" runat="server" Text="Department" CssClass="form-label" />

                                <asp:TextBox ID="txtDepartmentName" runat="server" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>

                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" CssClass="form-label" />

                                <asp:TextBox ID="txtReportingToName" runat="server" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>

                            <div class="col-12 col-md-3 col-sm-6">
                                <asp:Label ID="lblHOD" runat="server" Text="HOD" CssClass="form-label" />

                                <asp:TextBox ID="txtHODName" runat="server" class="cssTextBoxReadOnly form-control input" ReadOnly="true" />
                            </div>
                        </div>
                    </div>

                    <div class="row justify-content-end">

                        <div class="col-12 col-md-3 col-sm-6">
                            <asp:Label ID="lblItemRequiredDate" runat="server" Text="Item Required Date" CssClass="form-label" />

                            <asp:TextBox ID="txtItemRequiredDate" runat="server" Text='<%# Bind("ItemRequired_Date")%>' CssClass="cssTextBox form-control input datetimepicker" autocomplete="off" />
                            <ajaxToolkit:CalendarExtender ID="cexItemRequiredDate" runat="server" PopupButtonID="imgItemRequiredDate"
                                TargetControlID="txtItemRequiredDate" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                            <asp:Image ID="imgItemRequiredDate" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cfvItemRequiredDate" runat="server" ErrorMessage="Invalid date" Display="None" ControlToValidate="txtItemRequiredDate" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemRequiredDate" runat="Server" TargetControlID="cfvItemRequiredDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </div>

                        <div class="col-12 col-md-3 col-sm-6">
                            <asp:Label ID="lblItemProvider" runat="server" Text="Item Provider" CssClass="form-label" />
                            <asp:DropDownList ID="lstItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" OnSelectedIndexChanged="lstItemProvider_SelectedIndexChanged" AutoPostBack="True" class="cssDropdown form-control input" Visible='<%# IsInsertForm %>' />
                            <asp:TextBox ID="txtItemProvider" runat="server" Text='<%# Bind("ItemProvider_Desc") %>' class="cssTextBoxReadOnly form-control input" ReadOnly="True" Visible='<%# Not IsInsertForm  %>' />
                        </div>

                    </div>




                    <asp:UpdatePanel ID="udpItemDetails" runat="server" UpdateMode="Conditional" OnLoad="udpItemDetails_Load">
                        <ContentTemplate>

                            <%-- Item Details --%>
                            <%-- button --%>
                            <table cellpadding="0px" cellspacing="0px" style="margin-bottom: 5px">
                                <tr style="height: 30px">
                                    <td style="width: 100%; vertical-align: bottom">
                                        <asp:Label ID="lblItemDetailsEdit" runat="server" Text="Item Details" CssClass="cssScreenTitle" />
                                    </td>
                                    <td style="width: 100px">&nbsp;</td>
                                    <td style="text-align: right">
                                        <asp:Button ID="btnAddNewItemDetailsEdit" runat="server" Text="Add Item" class="cssButton" Visible="False" />
                                    </td>
                                    <td style="width: 100px; text-align: center"></td>
                                </tr>
                            </table>

                            <UserDefined:CustomGridview ID="gvwHandoverItemDetails" runat="server"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="True"
                                PageSize="20"
                                DataKeyNames="Sequence,Item_Code"
                                AllowSorting="True"
                                EmptyDataText="There is no item"
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                                OnPreRender="gvwHandoverItemDetails_PreRender"
                                OnRowDataBound="gvwHandoverItemDetails_RowDataBound"
                                OnPageIndexChanging="gvwHandoverItemDetails_PageIndexChanging"
                                OnPageIndexChanged="gvwHandoverItemDetails_PageIndexChanged"
                                Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="No." SortExpression="Sequence" ItemStyle-Width="10px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSequence" runat="server" Text='<%# Bind("Sequence") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item" SortExpression="Item_Description" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="txtItemCode" runat="server" Value='<%# Bind("Item_Code") %>' />
                                            <asp:Label ID="lblItemDescription" runat="server" Text='<%# Bind("Item_Description")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select Item" ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:ImageButton runat="server" ID="btnSelectProcItem" ImageUrl="~/images/gridview/search.png" CausesValidation="False"></asp:ImageButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Purchase Status" ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:ImageButton runat="server" ID="btnViewPurchaseStatus" ImageUrl="~/images/gridview/status.png" CausesValidation="False"></asp:ImageButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ItemRemarks" SortExpression="ItemRemark" ItemStyle-Width="200px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemRemarks" runat="server" Text='<%# Bind("Item_remark")%>' Visible='<%# Not GridInEditMode %>' />
                                            <asp:TextBox ID="txtItemRemarks" runat="server" Text='<%# Bind("Item_remark") %>' Height="28px" Width="95%" TextMode="MultiLine" class="cssTextBox" Visible='<%# GridInEditMode %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item Info" Visible="true" ItemStyle-Width="180px">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="txtItemSysNo" runat="server" OnValueChanged="txtItemSysNoEdit_OnValueChanged" Value='<%# Bind("Item_SysNo") %>' />
                                            <asp:HiddenField ID="txtEntityGroupCode" runat="server" Value='<%# Bind("Entity_Group_Code") %>' />
                                            <asp:HiddenField ID="txtMobilePlanSysNo" runat="server" Value='<%# Bind("MobilePlan_SysNo") %>' />
                                            <asp:Label ID="lblItemInfo" runat="server" Text='<%# Bind("Item_Info") %>' />
                                            <asp:HiddenField ID="hdnItemInfo" runat="server" Value='<%# Bind("Item_Info")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Quantity" SortExpression="Quantity" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>' />
                                            <asp:TextBox ID="txtQuantity" runat="server" Text='<%# Bind("Quantity") %>' MaxLength="2" class="cssTextBox" />
                                            <%-- Quantity Validation --%>
                                            <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtQuantity" ErrorMessage="Please enter Quantity" Display="None" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="Server" TargetControlID="rfvQuantity" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            <ajaxToolkit:FilteredTextBoxExtender ID="ftxQuantity" runat="server" FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtQuantity" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status" SortExpression="ItemDetail_Status_Desc" ItemStyle-Width="130px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemDetailStatus" runat="server" Text='<%# Bind("ItemDetail_Status_Desc")%>' Visible='<%# Not GridInEditMode %>' />
                                            <asp:HiddenField ID="txtItemDetailStatus" runat="server" Value='<%# Bind("ItemDetail_Status") %>' />
                                            <asp:DropDownList ID="lstItemDetailStatus" runat="server" class="cssDropdown" AppendDataBoundItems="true" OnSelectedIndexChanged="lstItemDetailStatus_SelectedIndexChanged" AutoPostBack="True" Visible='<%# GridInEditMode %>' Width="100%" OnDataBound="lstItemDetailStatus_DataBound">
                                            </asp:DropDownList>
                                            <%-- Item Detail Status Validation
                  <asp:RequiredFieldValidator ID="rfvItemDetailStatus" runat="server" ControlToValidate="lstItemDetailStatus" ErrorMessage="Please select handover item status" Display="None" />
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceRfvItemDetailStatus" runat="server" TargetControlID="rfvItemDetailStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
                   
                  <%-- <asp:CompareValidator id="cvItemDetailStatus" runat="server" ControlToValidate="txtItemDetailStatus" ErrorMessage="Please update status to Lost, Damaged or Returned" Operator="NotEqual"  ValueToCompare="A" Display="None"/> --%>
                                            <%--<asp:CustomValidator ID="cvItemDetailStatus" runat="server" ControlToValidate="lstItemDetailStatus" ErrorMessage="Please update status to Lost, Damaged or Returned" OnServerValidate="cvItemDetailStatus_OnServerValidate" Display= "None" ValidateEmptyText="true"/>
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vceCvItemDetailStatus" TargetControlID="cvItemDetailStatus" />--%>
                                            <br />
                                            <asp:CheckBox ID="chkDispose" runat="server" Visible="false" ToolTip='<%# Bind("is_Dispose")%>' Checked="false"  Text="Dispose item" />
                                           
                                             <asp:Panel ID="pnlItemLocation" runat="server" >
                                                <label style="font-weight:bold;">Location :</label>
                                                 <br />
                                                <asp:HiddenField ID="hditemLocationDefault" runat="server" Value='<%# Bind("Item_Location_Default") %>' />
                                                <asp:Label ID="lblitemLocation" runat="server" text='<%# Bind("Item_Location")%>' Visible='<%# Not GridInEditMode %>' />
                                                <asp:TextBox ID="txtitemLocation" runat="server"  Height="28px" Width="100%" text='<%# Bind("Item_Location")%>' TextMode="MultiLine" class="cssTextBox" Visible='<%# GridInEditMode %>'/>
                                                <asp:Button ID="btnUseDefaultLocation" style="width:100px;margin-top:5px;" runat="server" Text="Default Location" class="cssButton" OnClick="btnUseDefaultLocation_Click" Visible='<%# GridInEditMode %>'/>
                                            </asp:Panel>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date" SortExpression="Status_Date" ItemStyle-Width="110px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatusDate" runat="server" Text='<%# Bind("Status_Date", "{0:dd-MMM-yyyy}") %>' Visible='<%# Not GridInEditMode %>' />
                                            <asp:TextBox ID="txtStatusDate" runat="server" Text='<%# Bind("Status_Date", "{0:dd-MMM-yyyy}") %>' class="cssTextBox input datetimepicker" Visible='<%# GridInEditMode %>' AutoPostBack="true" OnTextChanged="txtStatusDate_OnTextChanged" Style="max-width: 100px;" autocomplete="off" />
                                            <ajaxToolkit:CalendarExtender ID="cexStatusDate" runat="server" PopupButtonID="imgCalendarImage" TargetControlID="txtStatusDate" CssClass="cssCal" />
                                            <asp:Image ID="imgCalendarImage" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible='<%# GridInEditMode %>' Style="display: none;" />
                                            <%-- Status Date Validation --%>
                                            <asp:RequiredFieldValidator ID="rfvStatusDate" runat="server" ControlToValidate="txtStatusDate" ErrorMessage="Please enter Date" Display="None" Enabled="False" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusDate" runat="Server" TargetControlID="rfvStatusDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                            <asp:CustomValidator ID="cvStatusDate" runat="server" ControlToValidate="txtStatusDate" ErrorMessage="Invalid Date" OnServerValidate="cvStatusDate_OnServerValidate" Display="None" ValidateEmptyText="true" />
                                            <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusDate2" runat="Server" TargetControlID="cvStatusDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="StatusRemarks" SortExpression="StatusRemark" ItemStyle-Width="200px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatusRemarks" runat="server" Text='<%# Bind("Status_Remark") %>' Visible='<%# Not GridInEditMode %>' />
                                            <asp:TextBox ID="txtStatusRemarks" runat="server" Text='<%# Bind("Status_Remark") %>' Height="28px" Width="95%" TextMode="MultiLine" class="cssTextBox" Visible='<%# GridInEditMode %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Select Asset" ItemStyle-Width="20px" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <UserDefined:GridPopup ID="gppItem"
                                                Popup_URL="popup_pages/MobilePhoneList.aspx"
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
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="10px">
                                        <HeaderTemplate>
                                            <asp:ImageButton ID="btnMultipleDelete" runat="server" ImageUrl="~/images/gridview/delete.png" OnClick="btnMultipleDeleteItem_Click" CausesValidation="False" Style="position: relative; margin-top: calc(50% - 5px); height:20px;width:20px;" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDeleteSelected" runat="server" Width="20px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </UserDefined:CustomGridview>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnAddNewItemDetailsEdit" EventName="Click" />
                            <asp:AsyncPostBackTrigger ControlID="btnCancelPurchaseYes" EventName="Click" />
                            <asp:AsyncPostBackTrigger ControlID="lstItemProvider" EventName="SelectedIndexChanged" />
                            <asp:AsyncPostBackTrigger ControlID="txtRequestRefNo" EventName="TextChanged" />
                        </Triggers>
                    </asp:UpdatePanel>

                    <div style="text-align: right;">
                        <br />
                        <!-- Confirmation popup -->
                        <asp:Button runat="server" ID="btnHiddenChangeItemProvider" Style="display: none" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeChangeItemProviderConfirmation" runat="server" TargetControlID="btnHiddenChangeItemProvider" PopupControlID="pnlChangeItemProviderConfirmation" BackgroundCssClass="cssPopupModalBackground" />



                        <asp:Panel ID="pnlChangeItemProviderConfirmation" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0">
                                <div class="modal-body p-4 px-5">
                                    <div class="main-content text-center">
                                        <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true"><span class="icon-close2"></span></span>
                                        </a>
                                        <div class="warp-icon mb-4">
                                            <asp:Image runat="server" Height="36" ID="imgChangeItemProvider" ImageUrl="~/Images/icons/Warning_Red.png" />
                                        </div>
                                        <div>
                                            <asp:Label runat="server" ID="lblChangeItemProviderTitle" Text="Confirmation" CssClass="modal-title" />
                                            <asp:Literal runat="server" ID="litChangeItemProviderConfirmation" Text="Changing Item Provider will replace the existing Item Details. </br>Do you want to continue?" />

                                            <div class="d-flex modal-btn-panel">
                                                <div class="mx-auto">
                                                    <asp:Button ID="btnChangeItemProviderOK" runat="server" Text="OK" class="cssButton" OnClick="btnChangeItemProviderOK_Click" CausesValidation="False" />
                                                    <asp:Button ID="btnChangeItemProviderCancel" runat="server" Text="Cancel" class="cssButton" OnClick="btnChangeItemProviderCancel_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>


                        <!-- Delete Item Details Confirmation popup -->
                        <asp:Button runat="server" ID="btnHiddenMultipleDelete" Style="display: none" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeMultipleDeleteConfirmation" runat="server" TargetControlID="btnHiddenMultipleDelete" PopupControlID="pnlMultipleDeleteConfirmation" CancelControlID="btnMultipleDeleteCancel" BackgroundCssClass="cssPopupModalBackground" />



                        <asp:Panel ID="pnlMultipleDeleteConfirmation" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0">
                                <div class="modal-body p-4 px-5">
                                    <div class="main-content text-center">
                                        <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true"><span class="icon-close2"></span></span>
                                        </a>
                                        <div class="warp-icon mb-4">
                                            <asp:Image runat="server" Height="36" ID="imgMultipleDelete" ImageUrl="~/Images/icons/Warning_Red.png" />
                                        </div>
                                        <div>
                                            <asp:Label runat="server" ID="lblMultipleDeleteTitle" Text="Confirmation" CssClass="modal-title" />
                                            <asp:Literal runat="server" ID="litMultipleDeleteConfirmation" Text="Do you want to delete selected record?" />

                                            <div class="d-flex modal-btn-panel">
                                                <div class="mx-auto">
                                                    <asp:Button ID="btnMultipleDeleteOK" runat="server" Text="Delete" class="cssButton" OnClick="btnMultipleDeleteOK_Click" CausesValidation="False" />
                                                    <asp:Button ID="btnMultipleDeleteCancel" runat="server" Text="Cancel" class="cssButton" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- Delete Handover Confirmation popup -->
                        <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDeleteHandoverItem" runat="server" TargetControlID="btnDeleteHandoverItem" DisplayModalPopupID="mpeDeleteHandoverItem" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeDeleteHandoverItem" runat="server" TargetControlID="btnDeleteHandoverItem" PopupControlID="pnlDeleteHandoverItem" OkControlID="btnDeleteHandoverItemOK" CancelControlID="btnDeleteHandoverItemCancel" BackgroundCssClass="cssPopupModalBackground" />



                        <asp:Panel ID="pnlDeleteHandoverItem" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0">
                                <div class="modal-body p-4 px-5">
                                    <div class="main-content text-center">
                                        <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true"><span class="icon-close2"></span></span>
                                        </a>
                                        <div class="warp-icon mb-4">
                                            <asp:Image runat="server" Height="36" ID="imgDeleteHandoverItemIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                        </div>
                                        <div>
                                            <asp:Label runat="server" ID="lblDeleteHandoverItemTitle" Text="Confirmation" CssClass="modal-title" />
                                            <asp:Literal runat="server" ID="litDeleteHandoverItemConfirmation" Text="Do you want to delete this record?" /></center>
                                            <asp:HiddenField ID="txtMobilePhoneNumberConfirmation" runat="server"></asp:HiddenField>

                                            <div class="d-flex modal-btn-panel">
                                                <div class="mx-auto">
                                                    <asp:Button ID="btnDeleteHandoverItemOK" runat="server" Text="Delete" class="cssButton" />
                                                    <asp:Button ID="btnDeleteHandoverItemCancel" runat="server" Text="Cancel" class="cssButton" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>


                        <%-- Confirmation auto create request --%>
                        <asp:Button runat="server" ID="btnPopupUpdateMobilePhoneNumber" Style="display: none" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeUpdateMobilePhoneNumber" runat="server" TargetControlID="btnPopupUpdateMobilePhoneNumber" PopupControlID="pnlUpdateMobilePhoneNumber" CancelControlID="btnUpdateMobilePhoneNumberCancel" BackgroundCssClass="cssPopupModalBackground" />


                        <asp:Panel ID="pnlUpdateMobilePhoneNumber" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0">
                                <div class="modal-body p-4 px-5">
                                    <div class="main-content text-center">
                                        <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true"><span class="icon-close2"></span></span>
                                        </a>
                                        <div class="warp-icon mb-4">
                                            <asp:Image runat="server" Height="36" ID="imgUpdateMobilePhoneNumber" ImageUrl="~/Images/icons/Warning_Red.png" />
                                        </div>
                                        <div>
                                            <asp:Label runat="server" ID="lblPopupUpdateMobilePhoneNumberTitle" Text="Confirmation" CssClass="modal-title" />
                                            <asp:Literal runat="server" ID="litUpdateMobilePhoneNumber" Text="" />

                                            <div class="d-flex modal-btn-panel">
                                                <div class="mx-auto">
                                                    <asp:Button ID="btnUpdateMobilePhoneNumberOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonYes, "Yes")%>' class="cssButton" OnClick="btnUpdateMobilePhoneNumberOK_Click" />
                                                    <asp:Button ID="btnUpdateMobilePhoneNumberCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Buttonno , "No")%>' class="cssButton" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>



                        <!-- Cancellation Confirmation popup, confirmbuttonextender is not necessary if you need OK and Cancel button click functions -->
                        <asp:Button ID="btnCancelPurchasePopup" runat="server" Style="display: none" OnClick="btnCancelPurchasePopup_Click" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeConfirmCancellation" runat="server" TargetControlID="btnCancelPurchasePopup" PopupControlID="pnlCancelPurchase" BackgroundCssClass="cssPopupModalBackground" />



                        <asp:Panel ID="pnlCancelPurchase" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                            <div class="modal-content rounded-0">
                                <div class="modal-body p-4 px-5">
                                    <div class="main-content text-center">
                                        <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true"><span class="icon-close2"></span></span>
                                        </a>
                                        <div class="warp-icon mb-4">
                                            <asp:Image runat="server" Height="36" ID="Image4" ImageUrl="~/Images/icons/Warning_Red.png" />
                                        </div>
                                        <div>
                                            <asp:Label runat="server" ID="Label1" Text="Cancellation" CssClass="modal-title" />
                                            <asp:Literal runat="server" ID="litCancelMsg" Text="Confirm cancel selected item?<br>If Yes,Please provide reason for cancellation" />
                                            <asp:TextBox ID="txtReason" runat="server" Width="400px"></asp:TextBox>


                                            <div class="d-flex modal-btn-panel">
                                                <div class="mx-auto">
                                                    <asp:Button ID="btnCancelPurchaseYes" runat="server" Text="Yes" class="cssButton" OnClick="btnCancelPurchaseYes_Click" />
                                                    <asp:Button ID="btnCancelPurchaseNo" runat="server" Text="No" class="cssButton" OnClick="btnCancelPurchaseNo_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- Re-Purchase Confirmation popup -->
                        <asp:Button ID="btnRepurchasePopup" runat="server" Style="display: none" OnClick="btnRepurchasePopup_Click" />
                        <ajaxToolkit:ModalPopupExtender ID="mpeConfirmRepurchase" runat="server" TargetControlID="btnRepurchasePopup" PopupControlID="pnlComfirmRepurchase" BackgroundCssClass="cssPopupModalBackground" />



                        <asp:Panel ID="pnlComfirmRepurchase" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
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
                                            <asp:Label ID="Label2" runat="server" Text="Confirmation" CssClass="modal-title" />
                                            <asp:Literal runat="server" ID="litRepurchaseMsg" Text="Confirm re-purchase cancelled item? <br> If so, please raise the purchase request after saved." />


                                            <div class="d-flex modal-btn-panel">
                                                <div class="mx-auto">
                                                    <asp:Button ID="btnRepurchaseYes" runat="server" Text="Yes" class="cssButton" OnClick="btnRepurchaseYes_Click" />
                                                    <asp:Button ID="btnRepurchaseNo" runat="server" Text="No" class="cssButton" OnClick="btnRepurchaseNo_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnLockModeHandoverItem" />
                    <asp:PostBackTrigger ControlID="btnSaveHandoverItem" />
                    <asp:PostBackTrigger ControlID="btnSubmitforApproval" />
                    <asp:PostBackTrigger ControlID="gvwHandoverItemDetails" />
                    <asp:PostBackTrigger ControlID="btnPrintPurchaseForm" />
                </Triggers>
            </asp:UpdatePanel>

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
            <%-- Session Extension: Timer End --%>        
      </div>

        </ItemTemplate>

    </UserDefined:CustomFormView>


    <script language='javascript' type="text/javascript">
        //set return values from ProcurementItemList popup
        function SetProcItem(uamSeq, uamItemCode, procItemID, procItemName) {
            $('#<%= hdnSeq.ClientID %>').val(uamSeq);
            $('#<%= hdnUAMItemCode.ClientID %>').val(uamItemCode);
            $('#<%= hdnProcItemID.ClientID %>').val(procItemID);
            $('#<%= hdnProcItemName.ClientID %>').val(procItemName);
            __doPostBack('udpItemDetails', '');
        }


    </script>
</asp:Content>



