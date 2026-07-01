<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RequestLostEntry.aspx.vb" Inherits="RequestLostEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestLostList.ascx" TagName="RequestLostList" TagPrefix="UserDefined" %>



<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager2" runat="server" />
    <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
    <asp:HiddenField ID="txtSaveNew" runat="server" />
    <asp:HiddenField ID="txtRequestSysNo" runat="server" />
    <asp:HiddenField ID="txtItemProvider" runat="server" Value="ALL" />
    <asp:UpdatePanel runat="server" ID="udpSelectInfo">
        <ContentTemplate>

            <%-- Module Title --%>
            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <%-- buttons --%>
            <div class="buttons">

                <div class="btn-group-customize btn-group">

                    <asp:Button ID="btnSubmitRequestLost" runat="server" Text="Submit" class="cssButton" OnClick="btnSubmitRequestLost_Click" />
                    <asp:Button ID="btnCloseRequestLost" runat="server" CommandName="Cancel" Text="Cancel" class="cssButton" CausesValidation="False" OnClick="btnCloseRequestLost_Click" />
                </div>
            </div>

            <div class="row">
                <div class="col-12 col-md-4">
                    <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />
                    <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" Value="" />
                    <asp:HiddenField ID="txtOrgStruct" runat="server" Value="XXX" />
                    <asp:RequiredFieldValidator Enabled="true" ID="rfvUserID" runat="server" ControlToValidate="lstEmployee" ErrorMessage="Please select employee" Display="None" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                    <div class="input-group" style="max-width: 300px;">
                        <asp:TextBox ID="txtEmployeeName" runat="server" Text="" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
                        <asp:DropDownList ID="lstEmployee" runat="server" class="form-control input cssDropdownMandatory" OnTextChanged="lstEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lst_DataBound" />
                        <div class="input-group-append">
                            <UserDefined:GridPopup ID="gppUser"
                                Popup_URL="popup_pages/EmployeeList.aspx"
                                Popup_WindowName="UserWindow"
                                Popup_Width="790px"
                                Popup_Height="485px"
                                Popup_Left="100px"
                                Popup_Top="100px"
                                Parameter_Value1="System"
                                Button_CSS="cssButtonPopUp"
                                AutoPostBack="True"
                                TargetControlID="ctl00_cphBody_txtSelectedUserID"
                                runat="server" />
                        </div>
                    </div>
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
                        <asp:TextBox ID="txtReportingTo" runat="server" Text='' class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:Label ID="lblDepartment" runat="server" Text="Department" CssClass="form-label" />
                        <asp:TextBox ID="txtDepartment" runat="server" Text='' class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
                    </div>

                </div>
                <div class="row">
                    <div class="col-12 col-md-4">
                        <asp:Label ID="lblOrgStruct" runat="server" Text="Company" CssClass="form-label" />
                        <asp:TextBox ID="txtOrgStructDesc" runat="server" Text='' class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:Label ID="lblHOD" runat="server" Text="HOD" CssClass="form-label" />
                        <asp:TextBox ID="txtHOD" runat="server" Text='' class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 300px;" />
                    </div>
                    <div class="col-12 col-md-4">
                        <asp:Label ID="lblEmail" runat="server" Text="Email Account" CssClass="form-label" />
                        <asp:TextBox ID="txtEmail" runat="server" Text='' class="form-control input cssTextBoxReadOnly" ReadOnly="true" Style="max-width: 250px;" />
                    </div>

                </div>
            </div>

            <div style="padding-bottom: 10px;">
            </div>

            <UserDefined:RequestLostList runat="server" ID="ucRequestLostList" />


            <asp:Button runat="server" ID="btnConfirmSubmit" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeSubmit" runat="server" TargetControlID="btnConfirmSubmit" PopupControlID="pnlSubmit"
                BackgroundCssClass="cssPopupModalBackground" />


            <asp:Panel ID="pnlSubmit" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <asp:Label runat="server" CssClass="modal-title" ID="lblSubmitTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' />
                        <div class="modal-icon-wrap">
                            <asp:Image runat="server" ID="imgSubmitIcon" ImageUrl="~/images/icons/iconConfirmation.gif" />
                        </div>

                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid">

                            <UserDefined:CustomGridview id="gvwDataConfirmation" runat="server"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="False"
                                PageSize="10"
                                DataKeyNames="Item_code"
                                AllowSorting="False"
                                EmptyDataText="There is no record found"
                                AutoGenerateColumns="False"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <columns> 
            <asp:TemplateField HeaderText="Item" SortExpression="Item_code" ItemStyle-Width ="20%"  >
              <ItemTemplate >  
                  <asp:Label ID="lblItemDesc" runat="server" Text='<%# Bind("Item_Desc") %>' />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Details" SortExpression="Details" ItemStyle-Width ="30%" >
              <ItemTemplate >
                <asp:Label ID="lblDetails" runat="server" Text='<%# Bind("Item_Detail")%>'  />
              </ItemTemplate>
            </asp:TemplateField>  
            <asp:TemplateField HeaderText="Item Status" SortExpression="Status" ItemStyle-Width ="10%"   >
              <ItemTemplate > 
                  <asp:Label ID="lblItemStatus" runat="server" Text='<%# Bind("ItemStatus_Desc")%>'  />
               </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Replacement Required" SortExpression="Replacement_Required" ItemStyle-Width ="10%"   >
              <ItemTemplate > 
                  <asp:Label ID="lblReplacementRequired" runat="server" Text='<%# Bind("Replacement_Required_Desc")%>'  />
               </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Lost\Damage Date" SortExpression="Status_Date"  ItemStyle-Width ="10%"  >
              <ItemTemplate > 
                <asp:Label ID="lblStatusDate" runat="server"    Text='<%# Bind("ItemStatus_Date")%>'/> 
           </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Remarks" SortExpression="remarks" ItemStyle-Width ="20%"  >
              <ItemTemplate >
                  <asp:Panel runat ="server"  ScrollBars ="Auto" Height ="80px" >
                        <asp:Label ID="lblRemarks" runat="server" Text='<%# Bind("ItemStatus_Remarks")%>'   />
                  </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>   
          </columns>
                            </UserDefined:CustomGridview>

                        </div>
                    </div>
                    <div class="modal-footer">


                        <div class="mx-auto">
                            <div style="text-align: center;font-size: 12px;font-weight: bold;">
                                <asp:Literal runat="server" ID="litSubmitConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.SubmitConfirmation, "Do you want to Submit?")%>' />
                            </div>
                            <asp:Button ID="btnSubmitOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonSubmit, "Submit")%>' class="cssButton" CausesValidation="false" OnClick="btnSubmitOK_Click" />
                            <asp:Button ID="btnSubmitCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButton" CausesValidation="false" />

                        </div>
                    </div>

                </div>


            </asp:Panel>




            <asp:Button runat="server" ID="btnError" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeError" runat="server" TargetControlID="btnError" PopupControlID="pnlError"
                BackgroundCssClass="cssPopupModalBackground" />

            <asp:Panel ID="pnlError" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0">
                    <div class="modal-body p-4 px-5">
                        <div class="main-content text-center">
                            <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true"><span class="icon-close2"></span></span>
                            </a>
                            <div class="warp-icon mb-4">
                                <asp:Image runat="server" Height="36" ID="imgError" ImageUrl="~/Images/icons/Warning_Red.png" />
                            </div>
                            <div>
                                <asp:Label runat="server" ID="lblError" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption._Error, "Error")%>' CssClass="modal-title" />
                                <asp:Literal runat="server" ID="litError" Text="" />

                                <div class="d-flex modal-btn-panel">
                                    <div class="mx-auto">
                                        <asp:Button ID="btnOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK")%>' class="cssButton" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>



        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
