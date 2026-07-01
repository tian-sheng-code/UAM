<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="SysRequest_UserID.ascx.vb" Inherits=".Card" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>

<tr class="row trRow">
                    <td class="cssLabel col-12 col-sm-6 inlineLabel">
                        <asp:Label Width="200px" ID="lblUserID" runat="server" Text="User ID" /></td>
                    <td class="col-12 col-md-4 col-sm-6">
                        <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" />
                        <asp:HiddenField ID="txtUserID" runat="server" Value='<%# Bind("User_ID") %>' />
                        <asp:HiddenField ID="txtDeptApproverEmpID" runat="server" Value='<%# Bind("Dept_Approver_Emp_ID") %>' />

                        <asp:TextBox ID="txtLoginUserID" runat="server" Text='<%# Bind("User_Login_ID")%>' Style="width: 100%; max-width: 200px;" MaxLength="50" class="cssTextBoxMandatory" />
                        <UserDefined:GridPopup ID="gppUser"
                            Popup_URL="popup_pages/EmployeeList.aspx"
                            Popup_WindowName="UserWindow"
                            Popup_Width="790px"
                            Popup_Height="485px"
                            Popup_Left="100px"
                            Popup_Top="100px"
                            Parameter_Value1="Standard"
                            Button_CSS="cssButtonPopUp"
                            AutoPostBack="True"
                            TargetControlID="ctl00_cphBody_frmUser_txtSelectedUserID"
                            runat="server" />
                        <asp:Label ID="lblAuto" runat="server" Text="(auto)" Visible="false" />
                        <%-- User ID Validation --%>
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtLoginUserID" ErrorMessage="Please enter User ID information" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                        <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtLoginUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                    </td>
                </tr>

