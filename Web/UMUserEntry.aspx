<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="UMUserEntry.aspx.vb" Inherits="UMUserEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update user --%>
    <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="UM" TypeName="UMManager"
        SelectMethod="GetUser"
        InsertMethod="InsertUpdateUser"
        UpdateMethod="InsertUpdateUser"
        DeleteMethod="UpdateUserStatus">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:QueryStringParameter Name="rStrUserID" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrSourceTableType" QueryStringField="sourceTable" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="ReturnValue" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="UMManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rStrRequesterID" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsSubDivList" runat="server" SelectMethod="GetSubDivs" TypeName="UMManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserRoleList" runat="server" SelectMethod="GetProgramMenus" TypeName="UMManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" /><br />
    <br />

    <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser" style="width: 100%;">

        <%-- insert item template --%>
        <insertitemtemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

            <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                    <asp:Button ID="btnSaveUser"    runat="server" CommandName="Insert" Text="Save"       class="cssButtonMid" />
                    <asp:Button ID="btnSubmit"        runat="server"                    Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />     
                    <asp:Button ID="btnHelp"        runat="server"                      Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                    <asp:Button ID="btnCloseUser"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
                </div>

            </div>

      <table style="width:100%;">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel" >
              <asp:label Width="200px" ID="lblUserID" runat="server" Text="User ID"/>

          </td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
            <div class="input-group">
                <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true" />
                 <div class="input-group-append">
                     <UserDefined:GridPopup ID ="gppUser"
                      Popup_URL = "popup_pages/EmployeeList.aspx"
                      Popup_WindowName = "UserWindow"
                      Popup_Width = "790px"
                      Popup_Height = "485px"
                      Popup_Left = "100px"
                      Popup_Top = "100px"
                      Parameter_Value1 = "Standard"
                      Button_CSS = "cssButtonPopUp"
                      AutoPostBack = "True"    
                      TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
                      runat = "server" />
                 </div>
             </div>
            <asp:label ID="lblAuto" runat="server" Text="(auto)" Visible="false"/>
            <%-- User ID Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          </td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
        </tr>      
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          </td>
        </tr>    
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblStatus" runat="server" Text="Account Status"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="ddlStatus" runat="server" SelectedValue='<%# Bind("Status") %>' DataSourceID="dtsUserStatusList" Enabled="false" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" />
          </td>            
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
          <td>
            <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
          
            </asp:DropDownList>
          </td>  
        </tr>
        </asp:Panel>
        <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />

                            <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal" />
                            <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE" Width="60px" class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                                CultureName="en-us" />
                            <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
                        </td>
                        </tr>

                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                            <td colspan="3" class="col-12 col-sm-6">
                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                                <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            </td>
                        </tr>
                </asp:Panel>
        <tr class="row trRow" runat="server" id="trUserGroup">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblUserRole" runat="server" Text="User Role"/></td>
          <td  class="col-12 col-md-9">
            <UserDefined:CustomGridview id="gvwDetail" runat="server" 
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
              OnRowDataBound="gvwDetail_RowDataBound"
              RowStyle-VerticalAlign="Top" >            
              <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" >
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMCaption.SubDiv, "Company Location Division")%></HeaderTemplate>
                  <ItemTemplate>
                    <asp:DropDownList runat="server" style="width:100%;" ID="lstSubDiv" DataSourceID="dtsSubDivList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("SubDivCode")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      <asp:ListItem />
                    </asp:DropDownList>                  
                    <asp:RequiredFieldValidator ID="rfvSubDiv" runat="server" ControlToValidate="lstSubDiv" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMMessage.SubDivRequired, "Please select User Company Location Division information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSubDiv" runat="Server" TargetControlID="rfvSubDiv" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" >
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMCaption.UserAccessGroup, "User Access Group")%></HeaderTemplate>
                  <ItemTemplate>
                    <asp:DropDownList runat="server" style="width:100%;" ID="lstUserRole" DataSourceID="dtsUserRoleList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("AccessCode")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      <asp:ListItem />
                    </asp:DropDownList>                  
                    <asp:RequiredFieldValidator ID="rfvUserRole" runat="server" ControlToValidate="lstUserRole" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMMessage.UserAccessGroupRequired, "Please select User Access Group information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRole" runat="Server" TargetControlID="rfvUserRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="50" ItemStyle-Wrap="false">
                  <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>  
            </UserDefined:CustomGridview> 
            <asp:Button runat="server" CssClass="cssButton" style="margin-bottom:5px" ID="Button1" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNew,"Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
          </td>
        </tr>
      </table>      


      
    </insertitemtemplate>

        <%-- edit item template --%>
        <edititemtemplate>
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtRequestDate" runat="server" Value='<%# Bind("Creation_Date") %>' />
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtRequestType"   runat="server" Value='<%# Bind("Request_Type") %>'/>

             <div class="col-12" style="margin-bottom: 25px;">
                <div class="title2">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
                </div>
            </div>

            <div class="buttons" style="margin-bottom: 7px;">

                <div class="btn-group-customize btn-group">
                  <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"      class="cssButtonMid"     CommandArgument="View"    OnClick="btnLockModeUser_Click" CausesValidation="false"/>
                  <asp:Button ID="btnAccessRight"   runat="server" Style="display: none"  Text="Access Rights"       class="cssButtonMid" OnClick="btnAccessRights_Click"/>
                  <asp:Button ID="btnSaveUser"      runat="server" CommandName="Update"   Text="Save"           class="cssButtonMid"/>
                  <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update" Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew"/>
                  <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"        class="cssButton"                               OnClick="btnSubmit_Click" />     
                  <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"         class="cssButtonMid" OnClick="btnDeleteUser_Click" CausesValidation="false"/>      
                  <asp:Button ID="btnAcknowledge"   runat="server" Style="display: none"  Text="Acknowledge"   class="cssButtonMid"                               OnClick="btnAcknowledge_Click" />     
                  <asp:Button ID="btnAddNewUser"    runat="server" Style="display: none"  Text="Add New"        class="cssButton"                               OnClick="btnAddNewUser_Click" />
                  <asp:Button ID="btnCopyProfile"   runat="server" Style="display: none"  Text="Copy Profile"   class="cssButtonMid"                            OnClick="btnCopyProfile_Click"/>
                  <asp:Button ID="btnReactivateUser" runat="server"                       Text="Reactivate User" class="cssButtonMid"                            OnClick="btnReactivateUser_Click"/>
                  <asp:Button ID="btnResetPassword" runat="server" Style="display:none;"  Text="Reset Password" class="cssButtonMid"                            OnClick="btnResetPassword_Click"/>
                  <asp:Button ID="btnAuditUser"     runat="server" Style="display: none"  Text="Audit"          class="cssButton"                               OnClick="btnAuditUser_Click"/>
                  <asp:Button ID="btnPrintUser"     runat="server"                        Text="Print"          class="cssButtonMid"                               OnClick="btnPrintUser_Click"/>
                  <asp:Button ID="btnHelp"          runat="server"                        Text="Help"           class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
                  <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel"   Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUser_Click"  />
                </div>

            </div>

      <table style="width:100%;">
        <asp:Panel ID="pnlRequestID" runat="server" Visible="false"> 
          <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblRequestID" runat="server" Text="Request ID"/></td>
            <td class="col-12 col-md-4 col-sm-6">
              <asp:TextBox ID="txtRequestID" runat="server" Text='<%# Bind("Request_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
          </tr>
           <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblRequestDate" runat="server" Text="Request Date"/></td>
            <td class="col-12 col-md-4 col-sm-6">
              <asp:TextBox ID="txtRequestDateDisplay" runat="server" Text='<%# Bind("Creation_Date") %>' Style="width: 100%; max-width: 100px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
          </tr>
       </asp:Panel>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel" ><asp:label Width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
            <div class="input-group">
                <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Style="width: 100%; max-width: 200px;" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true" />
                <div class="input-group-append">
                    <UserDefined:GridPopup ID ="gppUser"
                  Popup_URL = "popup_pages/EmployeeList.aspx"
                  Popup_WindowName = "UserWindow"
                  Popup_Width = "790px"
                  Popup_Height = "485px"
                  Popup_Left = "100px"
                  Popup_Top = "100px"
                  Parameter_Value1 = "Standard"
                  Button_CSS = "cssButtonPopUp"
                  AutoPostBack = "True"    
                  TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
                  runat = "server" />
                </div>
            </div>
              <asp:label ID="lblAuto" runat="server" Text="(auto)" Visible="false"/>

          </td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Style="width: 100%; max-width: 400px;" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
        </tr>      
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Style="width: 100%; max-width: 100px;" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          </td>
        </tr>    
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblStatus" runat="server" Text="Account Status"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="ddlStatus" runat="server" SelectedValue='<%# Bind("Status") %>' DataSourceID="dtsUserStatusList" Enabled="false" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownReadOnly" />
          </td>            
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
          <td>
            <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
          
            </asp:DropDownList>
          </td>  
        </tr>
        </asp:Panel>
        <asp:Panel ID="pnlEffectiveDate" runat="server">
                    <tr class="row trRow">
                        <td class="cssLabel col-12 col-sm-6 inlineLabel">
                            <asp:Label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
                        <td class="col-12 col-sm-6 form-inline">
                            <asp:TextBox ID="txtEffectiveDate" runat="server" Width="100px" MaxLength="11" class="cssTextBoxMandatory datetimepicker" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>' />

                            <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal" />
                            <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format" OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE" Width="60px" class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                                CultureName="en-us" />
                            <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
                        </td>
                        </tr>

                        <tr class="row trRow">
                            <td class="cssLabel col-12 col-sm-6 inlineLabel">
                                <asp:Label ID="lblRemarks" runat="server" Text="Remarks" /></td>
                            <td colspan="3" class="col-12 col-sm-6">
                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" Style="width: 100%; max-width: 500px;" Height="40px" TextMode="MultiLine" />
                                <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" ErrorMessage="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" Display="None" />
                                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="revRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                            </td>
                        </tr>
                </asp:Panel>
        <tr class="row trRow" runat="server" id="trUserGroup">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblUserRole" runat="server" Text="User Role"/></td>
          <td  class="col-12 col-md-9">
            <UserDefined:CustomGridview id="gvwDetail" runat="server" 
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
              OnRowDataBound="gvwDetail_RowDataBound"
              RowStyle-VerticalAlign="Top">            
              <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMCaption.SubDiv, "Company Location Division")%></HeaderTemplate>
                  <ItemTemplate>
                    <asp:DropDownList runat="server" style="width:100%;" ID="lstSubDiv" DataSourceID="dtsSubDivList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("SubDivCode")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      <asp:ListItem />
                    </asp:DropDownList>                  
                    <asp:RequiredFieldValidator ID="rfvSubDiv" runat="server" ControlToValidate="lstSubDiv" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMMessage.SubDivRequired, "Please select User Company Location Division information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSubDiv" runat="Server" TargetControlID="rfvSubDiv" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" >
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMCaption.UserAccessGroup, "User Access Group")%></HeaderTemplate>
                  <ItemTemplate>
                    <asp:DropDownList runat="server" style="width:100%;" ID="lstUserRole" DataSourceID="dtsUserRoleList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("AccessCode")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      <asp:ListItem />
                    </asp:DropDownList>                  
                    <asp:RequiredFieldValidator ID="rfvUserRole" runat="server" ControlToValidate="lstUserRole" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.UMMessage.UserAccessGroupRequired, "Please select User Access Group information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserRole" runat="Server" TargetControlID="rfvUserRole" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                  </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="50" ItemStyle-Wrap="false">
                  <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                  </ItemTemplate>
                </asp:TemplateField>
              </Columns>  
            </UserDefined:CustomGridview> 
            <asp:Button runat="server" CssClass="cssButton" style="margin-bottom:5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNew,"Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
          </td>
        </tr>
        <tbody style="display:none">
     <asp:Panel ID="pnlApproval" runat="server" style="display:none" >
         <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true"/></td>
            <td></td>
            <td class="cssLabel col-12 col-sm-6 inlineLabel" colspan="2"><asp:label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible ="false" /></td>
         </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/></td>
          <td>
            <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible ="false" /></td> 
          <td >
            <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Visible ="false" />
          </td> 
         
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprovalStatus" runat="server" Text="Approval Status"/></td>
          <td>
            <asp:HiddenField ID="txtApprovalStatus"   runat="server" Value='<%# Bind("Approval_Status") %>'/>
            <asp:TextBox ID="txtApprovalStatusDesc" runat="server" Text='<%# Bind("Approval_Status_Desc") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>            
          <td></td> 
          <td></td> 
        </tr>
                <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel" colspan="2"><asp:label ID="LblHODApprovalInfo" runat="server" Text="HOD Approval Information" Font-Bold="true"/></td>
            
            <td class="cssLabel col-12 col-sm-6 inlineLabel" colspan="2"></td>
         </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblHODApproverByName" runat="server" Text="HOD"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverByName" runat="server" Text='<%# Bind("HODApprover_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
         <td><asp:label ID="lblHODApproverID" runat="server" Text="HOD Approval" /></td> 
          <td>
            <asp:HiddenField ID="txtHODApproverID" runat="server" Value='<%# Bind("HODApprover_ID") %>' />
            <asp:TextBox ID="txtHODApproverIDName" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td> 
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblHODApproverRemark" runat="server" Text="HOD Remark"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverRemark" runat="server" Text='<%# Bind("HODApprover_Remark") %>' Width="400px" class="cssTextBoxReadOnly"  Height="48px" TextMode="MultiLine" ReadOnly="true"/>
          </td>
          <td></td>
          <td></td>
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblHODApproverDate" runat="server" Text="HOD Approval Date"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverDate" runat="server" Text='<%# Bind("HODApprover_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
     <tr class="row trRow">
            <td class="cssLabel col-12 col-sm-6 inlineLabel" colspan="2"><asp:label ID="lblAppOwnerInfo" runat="server" Text="Application Owner Approval Information" Font-Bold="true"/></td>
            
            <td class="cssLabel col-12 col-sm-6 inlineLabel" colspan="2"></td>
         </tr>        
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover1ByName" runat="server" Text="Approver 1"/></td>
          <td>
            <asp:TextBox ID="txtApprover1ByName" runat="server" Text='<%# Bind("Approver1_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover1ID" runat="server" Text="Approver 1"/></td> 
          <td >
            <asp:TextBox ID="txtApprover1ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>  
        </tr>
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover1Remark" runat="server" Text="Approver 1 Remark"/></td>
          <td>
            <asp:TextBox ID="txtApprover1Remark" runat="server" Text='<%# Bind("Approver1_Remark") %>' Width="400px" class="cssTextBoxReadOnly"  Height="48px" TextMode="MultiLine" ReadOnly="true"/>
          </td>
          <td></td>
          <td></td>
        </tr>   
         <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover1Date" runat="server" Text="Approver 1 Date"/></td>
          <td>
            <asp:TextBox ID="txtApprover1Date" runat="server" Text='<%# Bind("Approver1_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
        <tr class="row trRow" Style="display: none">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover2ByName" runat="server" Text="Approver 2"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Byname" runat="server" Text='<%# Bind("Approver2_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover2ID" runat="server" Text="Approver 2" Style="display: none"/></td> 
          <td valign="top">
            <asp:TextBox ID="txtApprover2ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Style="display: none"/>
          </td> 
        </tr>
        <tr class="row trRow" Style="display: none">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover2Remark" runat="server" Text="Approver 2 Remark"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Remark" runat="server" Text='<%# Bind("Approver2_Remark") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" Height="48px" TextMode="MultiLine"/>
          </td>
          <td ></td> 
          <td ></td> 
        </tr>   
         <tr class="row trRow" Style="display: none">
          <td class="cssLabel col-12 col-sm-6 inlineLabel"><asp:label ID="lblApprover2Date" runat="server" Text="Approver 2 Date"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Date" runat="server" Text='<%# Bind("Approver2_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
      </asp:Panel>
          </tbody>
      </table>
                 
     <asp:Panel runat="server" ID="pnlStatus" Visible="true" > 
        
        <br />
        <div style="background-color:white!important;"><UserDefined:RequestStatus runat="server" Id="udcRequestStatus" /></div>
     </asp:Panel>
      
      <div  class="buttons">
     
        <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>
        
  
                <!-- Delete user popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUser" DisplayModalPopupID="mpeDeleteUser" />
                <ajaxToolkit:ModalPopupExtender ID="mpeDeleteUser" runat="server" TargetControlID="btnDeleteUser" PopupControlID="pnlDeleteUser" OkControlID="btnDeleteUserOK" CancelControlID="btnDeleteUserCancel" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlDeleteUser" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteUserIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteUserTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteUserConfirmation" Text="Do you want to deactivate this record?" />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnDeleteUserOK" runat="server" Text="OK" class="cssButtonMid" CausesValidation="false" />
                                            <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid" CausesValidation="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Reactivate user popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmReactivate" runat="server" TargetControlID="btnReactivateUser" DisplayModalPopupID="mpeReactivateUser" />
                <ajaxToolkit:ModalPopupExtender ID="mpeReactivateUser" runat="server" TargetControlID="btnReactivateUser" PopupControlID="pnlReactivateUser" OkControlID="btnReactivateUserOK" CancelControlID="btnReactivateUserCancel" BackgroundCssClass="cssPopupModalBackground" />




                <asp:Panel ID="pnlReactivateUser" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgReactivateUserIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblReactivateUserTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litReactivateUserConfirmation" Text="Do you want to reactivate this record?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnReactivateUserOK" runat="server" Text="OK" class="cssButton" />
                                            <asp:Button ID="btnReactivateUserCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Reset password popup confirmation -->
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmResetPassword" runat="server" TargetControlID="btnResetPassword" DisplayModalPopupID="mpeResetPassword" />
                <ajaxToolkit:ModalPopupExtender ID="mpeResetPassword" runat="server" TargetControlID="btnResetPassword" PopupControlID="pnlResetPassword" OkControlID="btnResetPasswordOK" CancelControlID="btnResetPasswordCancel" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlResetPassword" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgResetPasswordIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblResetPasswordTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litResetPasswordConfirmation" Text="Do you want to reset password for this user?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnResetPasswordOK" runat="server" Text="OK" class="cssButton" />
                                            <asp:Button ID="btnResetPasswordCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Reset password success popup -->
                <asp:Button runat="server" ID="btnPopupHiddenForModal" Style="display: none" />
                <ajaxToolkit:ModalPopupExtender ID="mpeResetDone" runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlResetPasswordDone" BackgroundCssClass="cssPopupModalBackground" />



                <asp:Panel ID="pnlResetPasswordDone" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="Image2" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblResetPasswordDoneTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litResetPasswordDone" Text="Password has been reset and emailed to the user." />
                                    <asp:Label runat="server" ID="lblUserPassword" />

                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnResetDoneOK" runat="server" Text="OK" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>


        <%--
        </ContentTemplate>
        </asp:UpdatePanel>
        --%>
        
        
        <%-- Session Expiration: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
          <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Expiration: Timer End --%>        
                
        <%-- Session Extension: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Extension: Timer End --%>        

      </div>
            
    </edititemtemplate>

    </UserDefined:CustomFormView>
    <script type="text/javascript">
        function ValidateEndDate(sender, args) {
            var txt1 = document.getElementById(sender.controltovalidate.replace("txtActiveUntil", "txtActiveFrom"));
            var txt2 = document.getElementById(sender.controltovalidate);
            args.IsValid = txt1.value == "" || (CompareDate(txt1.value, txt2.value) <= 0);
        }

        function selectAll(sender, mode) {
            try {
                var parent = sender.parentNode.parentNode;
                var chk = parent.getElementsByTagName("input");
                for (var i = 0; i < chk.length; i++) {
                    chk[i].checked = mode == 0 ? false : (mode == 1 ? true : !chk[i].checked);
                }
            } catch (e) {
                alert(e.message);
            }
        }
    </script>
</asp:Content>



