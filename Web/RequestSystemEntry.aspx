<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RequestSystemEntry.aspx.vb" Inherits="RequestSystemEntry" %>

<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>




<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">



    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <asp:ObjectDataSource ID="dtsServers" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetSystemUsers" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSearchType" Type="String" DefaultValue="N" />
            <asp:ControlParameter ControlID="txtSearchSystemDesc" Name="rStrSystemDescription" Type="String" />
            <asp:QueryStringParameter Name="rStrSystemCompanyName" Type="String" />
            <asp:ControlParameter ControlID="txtEmployeeID" Name="rStrEmployeeID" Type="String" />

            <asp:QueryStringParameter Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter Name="rStrOrgStructDeptCode" ControlID="txtOrgStruct" Type="String" />
            <asp:QueryStringParameter Name="rStrSourceTable" Type="String" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
    <asp:HiddenField ID="txtSaveNew" runat="server" />
    <asp:HiddenField ID="txtRequestSysNo" runat="server" />
    <asp:HiddenField ID="txtItemProvider" runat="server" Value="ALL" />





    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>


    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnSaveRequestSystem" runat="server" Text="Create Request" class="cssButtonLong" OnClick="btnCreateRequestSystem_Click" Style="display: none" />
            <asp:Button ID="btnCloseRequestSystem" runat="server" CommandName="Cancel" Text="Cancel" class="cssButton" CausesValidation="False" OnClick="btnCloseRequestItem_Click" />

        </div>

    </div>

    <asp:UpdatePanel runat="server" ID="udpSelectInfo" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="row">
                <div class="col-12 col-md-4">
                    <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />
                    <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" Value="XXX" />
                    <asp:HiddenField ID="txtOrgStruct" runat="server" Value="XXX" />
                    <asp:RequiredFieldValidator Enabled="true" ID="rfvUserID" runat="server" ControlToValidate="lstEmployee" ErrorMessage="Please select employee" Display="None" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    <div class="input-group" style="max-width: 300px;">
                        <asp:TextBox ID="txtEmployeeName" runat="server" Text="" MaxLength="100" class="form-control input cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
                        <asp:DropDownList ID="lstEmployee" runat="server" class="form-control input cssDropdownMandatory" OnTextChanged="lstEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lstEmployee_DataBound" />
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
                    <asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" CssClass="form-label" />
                    <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />
                </div>

            </div>



            <asp:Panel runat="server" ID="pnlApplication" Style="max-width: 700px;">
                <div style="display: none;">
                    <tr>
                        <td class="cssLabel">
                            <asp:Label ID="lblApplication" runat="server" Text="Application" /></td>
                        <td valign="top">
                            <asp:TextBox runat="server" ID="txtSearchSystemDesc" CssClass="cssTextBox"></asp:TextBox>
                            <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" CssClass="cssButton" />
                            <asp:DropDownList ID="lstApplication" runat="server" DataSourceID="dtsServers" DataTextField="System_Description" DataValueField="System_Code" Width="275px" class="cssDropdownMandatory" Style="display: none" />
                            <asp:RequiredFieldValidator ID="rfvApplication" runat="server" ControlToValidate="lstApplication" ErrorMessage="Please select Application" Display="none" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceApplication" runat="Server" TargetControlID="rfvApplication" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        </td>
                        <td class="cssLabel"></td>
                        <td valign="top"></td>
                    </tr>
                </div>


                <UserDefined:CustomGridview id="gvwServer" runat="server"
                    DataSourceID="dtsServers"
                    CellPadding="4"
                    PagerSettings-Position="Top"
                    GridLines="Both"
                    AllowPaging="false"
                    PageSize="10"
                    DataKeyNames="System_Code"
                    AllowSorting="true"
                    EmptyDataText="There is no record found"
                    AutoGenerateColumns="false"
                    CssClass="table table-bordered table-condensed table-hover"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                    <columns>
                  <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" ItemStyle-Width ="350px">
                    <ItemTemplate >
                       <asp:HyperLink    ID="lnkSystemDesc"    Target="_self"  runat ="server" NavigateURL="" text='<%# Bind("System_Description") %>' Width="350px"/> 
                     
                        <asp:HiddenField  ID="txtSystemCode"                        runat="server"  Value='<%# Bind("System_Code") %>'/>
                        <asp:HiddenField  ID="txtCompanyCode"                        runat="server"  Value='<%# Bind("Company_Code") %>'/>
                        <asp:HiddenField  ID="txtNavigateUrl"                   runat="server"  Value='<%# Bind("Navigate_Url") %>'/>
                        <asp:HiddenField  ID="txtUserIDValue"                   runat="server"  Value='<%# Bind("User_ID_Value") %>'/>
                        <asp:HiddenField  ID="txtUserType"                   runat="server"  Value='<%# Bind("User_Type")%>'/>
                        <asp:HiddenField  ID="txtApprover1By"                   runat="server"  Value='<%# Bind("Approver1_By") %>'/>
                        <asp:HiddenField  ID="txtApprover2By"                   runat="server"  Value='<%# Bind("Approver2_By") %>'/>
                      <asp:HiddenField  ID="txtAccessTableName"                        runat="server"  Value='<%# Bind("Access_TableName") %>'/>
                        <asp:HiddenField  ID="txtRequestStatus"                        runat="server"  Value='<%# Bind("Request_Status") %>'/>
                    </ItemTemplate>
                  </asp:TemplateField> 

                  <asp:TemplateField HeaderText="Add New" ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="200px" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate >
                        <asp:HyperLink    ID="lnkAddNew"            Target="_self"  runat="server" navigateurl="" Text="New Access" Font-Underline="true" visible="false" />
                        <asp:HyperLink    ID="lnkAddNewTechnician"  Target="_self"  runat="server" navigateurl="" Text="New Admin" Font-Underline="true" visible="false" />
                        <asp:HyperLink    ID="lnkModify"            Target="_self"  runat="server" navigateurl="" Text="Modify Access"  Font-Underline="true" visible="false" />
                        <asp:HyperLink    ID="lnkModifyTechnician"  Target="_self"  runat="server" navigateurl="" Text="Modify Admin"  Font-Underline="true" visible="false" />
                        <asp:LinkButton  ID="btnAddNew" runat="server" Text="New Access"  Font-Underline="true" OnClick="btnNavigate_Click"/>
                        <asp:LinkButton ID="btnAddNewTechnician" runat="server" Text="New Admin" Visible="false"  Font-Underline="true" OnClick="btnNavigate_Click"/>
                        <asp:LinkButton ID="btnModify" runat="server" Text="Modify Access"  Font-Underline="true" OnClick="btnNavigate_Click"/>
                        <asp:LinkButton ID="btnModifyTechnician" runat="server" Text="Modify Admin" Visible="false"  Font-Underline="true" OnClick="btnNavigate_Click"/>
                    </ItemTemplate>
                  </asp:TemplateField>
     
                </columns>
                </UserDefined:CustomGridview>


            </asp:Panel>





            <asp:Button runat="server" ID="btnPopupShowSystemRequest" Style="display: none" />
            <ajaxToolkit:ModalPopupExtender ID="mpeShowSystemRequest" runat="server" TargetControlID="btnPopupShowSystemRequest" PopupControlID="pnlShowSystemRequest" CancelControlID="btnShowSystemRequestNo" BackgroundCssClass="cssPopupModalBackground" />

            <asp:Panel ID="pnlShowSystemRequest" runat="server" CssClass="cssModalPopup" Style="display: none" ScrollBars="Auto">
                <table style="width: 100%; text-align: left">
                    <tr>
                        <td style="width: 50px">
                            <asp:Image runat="server" ID="imgShowSystemRequest" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                        <td>
                            <asp:Label runat="server" ID="lblShowSystemRequestTitle" Text="Confirmation" /></td>
                    </tr>
                </table>
                .............................................................................................................................
        <br />
                <br />
                <center>
                    <asp:Literal runat="server" ID="litShowSystemRequest" Text="Do you want to continue to setup the access right?" /></center>
                <br />
                <asp:Literal runat="server" ID="litRoleConfirmation" Text="Please confirm the account type for the user: " />
                <asp:DropDownList runat="server" ID="lstUserType">
                    <asp:ListItem Text="Requester" Value="User" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Handler" Value="Technician"></asp:ListItem>
                </asp:DropDownList>
                <div style="text-align: center;">
                    <br>
                    <br>
                    <asp:Button ID="btnShowSystemRequestOK" runat="server" Text="Yes" class="cssButton" OnClick="btnShowSystemRequestOK_Click" />
                    <asp:Button ID="btnShowSystemRequestNo" runat="server" Text="No" class="cssButton" />
                </div>

                <br />
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" runat="server" AssociatedUpdatePanelID="udpSelectInfo">
        <ProgressTemplate>
            <div class="progress">
                    <div class="master-overlay" style="display:block;">
                        <div class="overlay__inner">
                            <div class="overlay__content"><span class="spinner"></span></div>
                        </div>
                    </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>


</asp:Content>

