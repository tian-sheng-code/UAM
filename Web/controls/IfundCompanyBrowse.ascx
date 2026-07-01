<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="IfundCompanyBrowse.ascx.vb" Inherits="IfundCompanyBrowse" %>


<%-- select Master UserRole --%>
<asp:ObjectDataSource ID="dtsCompanyGroupList" runat="server" SelectMethod="GetGroupNameList" TypeName="IfundManager">
    <SelectParameters>

        <asp:ControlParameter Name="rStrSystemCode" DefaultValue="*" ControlID="txtSystemCode" />
    </SelectParameters>
</asp:ObjectDataSource>


<asp:HiddenField runat="server" ID="txtSystemCode" />
<asp:HiddenField runat="server" ID="txtUserID" />
<asp:HiddenField runat="server" ID="txtSourceTable" />

<%-- grid --%>
<asp:UpdatePanel ID="udpControl" runat="server">
    <contenttemplate> 

    </contenttemplate>
</asp:UpdatePanel>

<table style="width: 100%;">


    <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:Label ID="Label2" runat="server" Text="Allow access to which company transaction data" />

        </td>
        <td class="col-12 col-md-9">


            <asp:Button runat="server" CssClass="cssButton" Style="margin-bottom: 5px" ID="btnCompanyAdd" Text="Add" CausesValidation="false" />

            <ajaxToolkit:ModalPopupExtender ID="mpeCompany" runat="server" TargetControlID="btnCompanyAdd" PopupControlID="pnlCompany"
                OkControlID="btnCompanyOK" CancelControlID="btnCompanyCancel"
                BackgroundCssClass="cssPopupModalBackground" />

            <asp:Panel ID="pnlCompany" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                <div class="modal-content rounded-0" style="height: 100%;">
                    <div class="modal-header">
                        <h2 class="modal-title">Select Company Group</h2>
                    </div>
                    <div class="modal-body modal-scroll">
                        <div class="container-fluid">


                            <UserDefined:CustomGridview ID="gvwCompany" runat="server"
                                CellPadding="4"
                                PagerSettings-Position="Top"
                                GridLines="Both"
                                AllowPaging="False"
                                PageSize="10"
                                DataKeyNames="Code"
                                AllowSorting="true"
                                EmptyDataText="There is no record found"
                                AutoGenerateColumns="false"
                                CssClass="table table-bordered table-condensed table-hover"
                                HeaderStyle-CssClass="cssGridViewHeader"
                                RowStyle-CssClass="cssGridViewRow"
                                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                                PagerStyle-CssClass="cssGridPager"
                                OnRowDataBound="gvwCompany_RowDataBound"
                                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                                <Columns>
                                    <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" Width="20px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Company Group">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescription_gvwCompany" Width="200px" runat="server" Text='<%# Bind("Description") %>' />
                                            <asp:HiddenField ID="txtCode_gvwCompany" runat="server" Value='<%# Bind("Code") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Company Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCompanyName_gvwCompany" runat="server" />
                                            <asp:HiddenField ID="txtCompanyName_gvwCompany" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </UserDefined:CustomGridview>



                        </div>
                        <div class="modal-footer">
                            <div class="mx-auto">
                                <asp:Button ID="btnCompanyOK" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonOK, "OK") %>' class="cssButton" CausesValidation="false" OnClick="btnCompanyOK_Click" UseSubmitBehavior="false" />
                                <asp:Button ID="btnCompanyCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel") %>' class="cssButton" CausesValidation="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>


            <UserDefined:CustomGridview ID="gvwCompanySelected" runat="server"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="False"
                PageSize="10"
                AllowSorting="False"
                EmptyDataText="There is no record found"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-condensed table-hover"
                HeaderStyle-CssClass="cssGridViewHeader"
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                OnRowDataBound="gvwCompanySelected_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Company Group">
                        <ItemTemplate>
                            <asp:Label ID="lblDescription_gvwCompanySelected" Width="200px" runat="server" Text='<%# Bind("Group_Name") %>' />
                            <asp:HiddenField ID="txtCode_gvwCompanySelected" runat="server" Value='<%# Bind("Group_ID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Company Name">
                        <ItemTemplate>
                            <asp:Label ID="lblCompanyName_gvwCompanySelected" runat="server" />
                            <asp:HiddenField ID="txtCompanyName_gvwCompanySelected" runat="server" Value='<%# Bind("Company_Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                        <ItemTemplate>
                            <asp:Button runat="server" CssClass="cssButton" ID="btnCompanySelectedDelete" Text="Remove" OnClick="btnCompanySelectedDelete_Click" CausesValidation="false" />
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </UserDefined:CustomGridview>

        </td>
    </tr>
    <tr style="display: none">
        <td valign="top" width="200px">
            <asp:Label ID="lblTitle" runat="server" Text="Allow access to which company transaction data" />

        </td>
        <td>
            <UserDefined:CustomGridview ID="gvwData" runat="server"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="False"
                PageSize="10"
                DataKeyNames="Group_ID"
                AllowSorting="False"
                EmptyDataText="There is no record found"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-condensed table-hover"
                HeaderStyle-CssClass="cssGridViewHeader"
                RowStyle-CssClass="cssGridViewRow"
                AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                PagerStyle-CssClass="cssGridPager"
                EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                Width="500px">
                <Columns>
                    <asp:TemplateField HeaderText="Group Name" SortExpression="Group_Name" ItemStyle-Width="220px">
                        <ItemTemplate>
                            <asp:Label ID="lblCompanyGroupName" runat="server" />
                            <asp:HiddenField ID="txtCompanyGroupID" runat="server" Value='<%# Bind("Group_ID")%>' />
                            <asp:DropDownList ID="lstCompanyGroup" runat="server" DataSourceID="dtsCompanyGroupList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnSelectedIndexChanged="lstCompanyGroup_SelectedIndexChanged" OnDataBound="lstCompanyGroup_DataBound" AutoPostBack="true" />
                            <%--                <asp:RequiredFieldValidator ID="rfvCompanyGroup" runat="server" ControlToValidate="lstCompanyGroup" ErrorMessage="Please select Company Group" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceCompanyGroup" runat="Server" TargetControlID="rfvCompanyGroup" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />       --%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Company Name" SortExpression="Company_Name" ItemStyle-Width="350px">
                        <ItemTemplate>
                            <asp:Label ID="lblCompanyName" runat="server" Text='<%# Bind("Company_Name")%>' Width="350px" Height="80" Style="overflow-y: scroll" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" CausesValidation="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>

        </td>
        <td valign="top">
            <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" Visible="false" CausesValidation="False" />
            <asp:Label ID="lblUserValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
    </tr>

</table>
