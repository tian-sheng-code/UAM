<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ICTSUserEntry.aspx.vb" Inherits="ICTSUserEntry" ValidateRequest="false"  %>
<%@ Register Src="~/controls/ShowPopup.ascx"    TagName="ShowPopup"  TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  <style type="text/css">
    #ctl00_cphBody_frmUser_chkInsuredEntity tbody tr td input
    {
      float:left;
      margin-right: 5px;
    }
    #ctl00_cphBody_frmUser_chkInsuredEntity tbody tr td label 
    {
      display: inline;   
    }
  </style>
  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="ICTS" TypeName="ICTSManager"
       SelectMethod="GetUser"
       InsertMethod="InsertUpdateUser" 
       UpdateMethod="InsertUpdateUser" 
       DeleteMethod="UpdateUserStatus">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="StandardUserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserStatusList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYS_UserHeadStatus" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="Master_Department" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsDepartmentGroupList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="Master_Department_Group" Type="String" />
      <asp:Parameter Name="rStrFilterField" DefaultValue="Department_Code" Type="String" />
      <asp:Parameter Name="rStrFilterValue" DefaultValue="-" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsSupervisorList" runat="server" SelectMethod="GetSupervisorList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrStatus" DefaultValue="A" Type="String" />
      <asp:Parameter Name="rStrDepartmentCode" DefaultValue="-" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsInsuredEntityList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="Master_InsuredEntity" Type="String" />
      <asp:Parameter Name="rStrFilterField" DefaultValue="UAM_Site_Name"        Type="String" />
      <asp:Parameter Name="rStrFilterValue"                                     Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserTypeList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYS_UserType" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsClassOfInsuranceList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYS_ClassOfInsurance" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserGroupList" runat="server" SelectMethod="GetMasterList" TypeName="ICTSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="t" Type="String" />
      <asp:Parameter Name="rStrSourceTable" DefaultValue="Master_UserGroup" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>


  
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false" /><br /><br />

  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser">

    <%-- insert item template --%>
    <InsertItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

      <table>
        <tr>
          <td class="cssLabel" ><asp:label Width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td>
            <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
            <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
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
            &nbsp;&nbsp;<asp:label ID="lblAuto" runat="server" Text="(auto)" Visible="false"/>
            <%-- User ID Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>
        </tr>
        <tr runat="server" id="trUserType">
          <td class="cssLabel"><asp:label ID="lblUserType" runat="server" Text="User Type"/></td>
          <td>
            <asp:HiddenField ID="hdnddlUserType" runat="server" Value='<%# Bind("UserType_Code")%>' />
            <asp:DropDownList ID="ddlUserType" runat="server" DataSourceID="dtsUserTypeList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="ddl_DataBound"  AutoPostBack="true" OnSelectedIndexChanged="ddlUserType_SelectedIndexChanged" />
            <asp:RequiredFieldValidator ID="rfvUserType" runat="server" ControlToValidate="ddlUserType" ErrorMessage="Please enter User Type information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserType" runat="Server" TargetControlID="rfvUserType" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          </td>
        </tr>
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
        <tr>
          <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Account Status"/></td>
          <td>
            <asp:HiddenField ID="hdnddlStatus" runat="server" Value='<%# Bind("Status") %>' />
            <asp:DropDownList ID="ddlStatus" runat="server" DataSourceID="dtsUserStatusList" Enabled="false" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownReadOnly" />
          </td>            
        </tr>
          </asp:Panel>
        <tr>
          <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
          <td colspan="3">
            <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description")%>' Width="450px" Height="50px" TextMode="MultiLine" MaxLength="1000" class="cssTextBox" />
            <asp:RegularExpressionValidator ID="revDescription" runat="server" ErrorMessage="Please enter text not more than 1000 characters." Display= "None" ControlToValidate="txtDescription" ValidationExpression="^[\s\S]{0,1000}$" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="revDescription" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
            <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          </td>
        </tr>    
        <tr>
          <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
          <td>
            <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="450px" MaxLength="100" class="cssTextBoxMandatory" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td>
            <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="450px" MaxLength="50" class="cssTextBoxMandatory" />
            <%-- Email Validation --%>
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
          </td>
        </tr>      
        <tr>
          <td class="cssLabel"><asp:label ID="lblPhoneNo" runat="server" Text="Phone No"/></td>
          <td>
            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Width="200px" MaxLength="50" class="cssTextBox" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblMobile" runat="server" Text="Mobile No"/></td>
          <td>
            <asp:TextBox ID="txtMobile" runat="server" Text='<%# Bind("Mobile")%>' Width="200px" MaxLength="50" class="cssTextBox" />
          </td>
        </tr>
        <%--<tr>
          <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
          <td>
            <asp:HiddenField ID="hdnddlDepartment" runat="server" Value='<%# Bind("Department_Code")%>' />
            <asp:DropDownList ID="ddlDepartment" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="ddl_DataBound" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged" />
            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" ErrorMessage="Please select Department information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>            
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblDepartmentGroup" runat="server" Text="Department Group"/></td>
          <td height="20">
            <asp:CheckBoxList runat="server" ID="chkDepartmentGroup" DataSourceID="dtsDepartmentGroupList" DataValueField="Code" DataTextField="Description" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblSupervisor" runat="server" Text="Supervisor"/></td>
          <td>
            <asp:HiddenField ID="hdnddlSupervisor" runat="server" Value='<%# Bind("Supervisor_ID")%>' />
            <asp:DropDownList ID="ddlSupervisor" runat="server" DataSourceID="dtsSupervisorList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdown" OnDataBound="ddl_DataBound" />
            <asp:RequiredFieldValidator ID="rfvSupervisor" runat="server" ControlToValidate="ddlSupervisor" ErrorMessage="Please select Supervisor information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceSupervisor" runat="Server" TargetControlID="rfvSupervisor" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>            
        </tr>--%>
        <tr>
          <td class="cssLabel"><asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
          <td>
            <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
          
            </asp:DropDownList>
          </td>  
        </tr>
        <tr>
          <td valign="bottom"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
          <td>
            <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox"/>
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
            <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            &nbsp;&nbsp;
            <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
            &nbsp;&nbsp;
            <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox"/>             
            <%-- Active Until Validation --%>
            <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
            <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>
        </tr>   
        <tr runat="server" id="trDepartment">
          <td class="cssLabel"><asp:label ID="lblUserDepartment" runat="server" Text="User Department"/></td>
          <td colspan="3">
            <asp:Button runat="server" CssClass="cssButton" style="margin-bottom:5px" ID="btnAddDepartment" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNew,"Add New") %>' OnClick="btnAddDepartment_click" CausesValidation="false" />
            <UserDefined:CustomGridview id="gvwDepartment" runat="server" 
              DataKeyNames="Department_Code"
              EnableViewState="true"
              CellPadding="4"  
              PagerSettings-Position="Top"                                 
              GridLines="Both" 
              AllowPaging="False" 
              PageSize="10"
              AllowSorting="false"
              EmptyDataText="There is no record found"                                           
              AutoGenerateColumns="false"                                                                                 
              CssClass="cssGridView" 
              HeaderStyle-CssClass="cssGridViewHeader" 
              RowStyle-CssClass="cssGridViewRow"
              AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
              PagerStyle-CssClass="cssGridPager"
              EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
              OnRowDataBound="gvwDepartment_RowDataBound"
              RowStyle-VerticalAlign="Top" Width="850">            
              <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="300">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.Department, "Department")%></HeaderTemplate>
                  <ItemTemplate><div style="height:30px;"><asp:Label ID="lblDeptDesc" runat="server" Text='<%# Bind("Department_Desc")%>' Width="300px"></asp:Label></div></ItemTemplate>
                  <EditItemTemplate> 
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="cssDropdownMandatory" Width="300px" DataSourceID="dtsDepartmentList" DataTextField="Description" DataValueField="Code" OnDataBound="ddl_DataBound" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                    </asp:DropDownList>                
                    <asp:RequiredFieldValidator ValidationGroup="department" ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.DepartmentRequired, "Please select Department information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                    <asp:CustomValidator ValidationGroup="department" ID="rfvDepartment2" runat="server" ControlToValidate="ddlDepartment" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.DepartmentDuplicate, "Department information already exist")%>' Display="None" OnServerValidate="rfvDepartment2_ServerValidate"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="rfvDepartment2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.Supervisor, "Supervisor")%></HeaderTemplate>
                  <ItemTemplate><asp:Label ID="lblSupvName" runat="server" Text='<%# Bind("Supervisor_Name")%>' Width="200px"></asp:Label></ItemTemplate>
                  <EditItemTemplate>
                    <asp:DropDownList ID="ddlSupervisor" runat="server" CssClass="cssDropdownMandatory" DataSourceID="dtsSupervisorList" DataTextField="User_Name" DataValueField="User_ID" OnDataBound="ddl_DataBound" Width="200px" >
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ValidationGroup="department" ID="rfvSupervisor" runat="server" ControlToValidate="ddlSupervisor" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.SupervisorRequired, "Please select Supervisor information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSupervisor" runat="Server" TargetControlID="rfvSupervisor" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="300" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.DepartmentGroup, "Department Group")%></HeaderTemplate>
                  <ItemTemplate><asp:Label ID="lblDeptGroupDesc" runat="server" Width="300px"></asp:Label></ItemTemplate>
                  <EditItemTemplate>
                    <asp:CheckBoxList runat="server" ID="chkDepartmentGroup" DataSourceID="dtsDepartmentGroupList" DataValueField="Code" DataTextField="Description" Width="300px" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="50" ItemStyle-Wrap="false">
                  <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnDeptEdit_Click" CausesValidation="false" />
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDeptDelete_Click" CausesValidation="false" />
                    <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeptDelete" DisplayModalPopupID="mpeDeptDelete"/>                   
                    <ajaxtoolkit:ModalPopupExtender ID="mpeDeptDelete"  runat="server" TargetControlID="btnDeptDelete" PopupControlID="pnlDeptDelete" 
                      OkControlID="btnDeptDeleteOK" CancelControlID="btnDeptDeleteCancel" 
                      BackgroundCssClass="cssPopupModalBackground" />

                    <asp:Panel ID="pnlDeptDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                      <table style="width:100%; text-align:left">
                      <tr>
                        <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                        <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                      </tr>
                      </table>
                      .............................................................................................................................
                      <br /><br />
                      <center><asp:Literal runat="server" ID="litDeptDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.DeleteConfirmation,"Do you want to delete this record?") %>'/></center>
                      <div style="text-align: center;">
                        <br><br>
                        <asp:Button ID="btnDeptDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                        <asp:Button ID="btnDeptDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                      </div>
                    </asp:Panel>           
                  </ItemTemplate>
                  <EditItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnDeptAdd_Click" ValidationGroup="department"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnDeptUpdate_Click" ValidationGroup="department"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnDeptCancel_Click" CausesValidation="false" />                  
                  </EditItemTemplate>
                </asp:TemplateField>
              </Columns>  
            </UserDefined:CustomGridview> 
            <br />
          </td>
        </tr>
        <tr runat="server" id="trUserGroup">
          <td class="cssLabel"><asp:label ID="lblUserGroup" runat="server" Text="User Group"/></td>
          <td colspan="3">
            <asp:Button runat="server" CssClass="cssButton" style="margin-bottom:5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNew,"Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
            <UserDefined:CustomGridview id="gvwDetail" runat="server" 
              CellPadding="4"  
              PagerSettings-Position="Top"                   
              GridLines="Both" 
              AllowPaging="False" 
              PageSize="10"
              AllowSorting="false"
              EmptyDataText="There is no record found"                                           
              AutoGenerateColumns="false"                                                                                 
              CssClass="cssGridView" 
              HeaderStyle-CssClass="cssGridViewHeader" 
              RowStyle-CssClass="cssGridViewRow"
              AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
              PagerStyle-CssClass="cssGridPager"
              EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
              OnRowDataBound="gvwDetail_RowDataBound"
              RowStyle-VerticalAlign="Top" Width="650">            
              <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.UserGroup, "User Group")%></HeaderTemplate>
                  <ItemTemplate><div style="height:20px;"><%# Eval("Description")%></div></ItemTemplate>
                  <EditItemTemplate>
                    <asp:DropDownList runat="server" Width="200" ID="ddlUserGroup" DataSourceID="dtsUserGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      <asp:ListItem />
                    </asp:DropDownList>                  
                    <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvUserGroup" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserGroupRequired, "Please select User Group information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                    <asp:CustomValidator ValidationGroup="detail" ID="rfvUserGroup2" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserGroup2_ServerValidate"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup2" runat="Server" TargetControlID="rfvUserGroup2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.ActiveFrom, "Active From")%></HeaderTemplate>
                  <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                  <EditItemTemplate>
                    <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox" />
                    <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                      TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                    <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                    <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtActiveFrom" ValidationGroup="detail" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                  <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                  <EditItemTemplate>
                    <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox" />
                    <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                      TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                    <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                    <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                  <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnDetailEdit_Click" CausesValidation="false" />
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                    <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDeptDelete"/>                   
                    <ajaxtoolkit:ModalPopupExtender ID="mpeDeptDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
                      OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
                      BackgroundCssClass="cssPopupModalBackground" />

                    <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                      <table style="width:100%; text-align:left">
                      <tr>
                        <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                        <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                      </tr>
                      </table>
                      .............................................................................................................................
                      <br /><br />
                      <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.DeleteConfirmation,"Do you want to delete this record?") %>'/></center>
                      <div style="text-align: center;">
                        <br><br>
                        <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                        <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                      </div>
                    </asp:Panel>           
                  </ItemTemplate>
                  <EditItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnDetailAdd_Click" ValidationGroup="detail"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnDetailUpdate_Click" ValidationGroup="detail"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnDetailCancel_Click" CausesValidation="false" />                  
                  </EditItemTemplate>
                </asp:TemplateField>
              </Columns>  
            </UserDefined:CustomGridview> 
          </td>
        </tr>
        <tr runat="server" id="trInsuredEntity" visible="false">
          <td class="cssLabel"><asp:label ID="lblInsuredEntity" runat="server" Text="Insured Entity"/></td>
          <td colspan="3">
            <div runat="server" id="divInsuredEntity">
              <a href="#" onclick="selectAll(this, 1);return false;">Select All</a> | 
              <a href="#" onclick="selectAll(this, 0);return false;">Select None</a> | 
              <a href="#" onclick="selectAll(this,-1);return false;">Invert Selection</a>
            </div>
            <asp:CheckBoxList RepeatColumns="3" runat="server" ID="chkInsuredEntity" DataSourceID="dtsInsuredEntityList" DataValueField="Code" DataTextField="Description" />
          </td>
        </tr>
        <tr runat="server" id="trClassOfInsurance" visible="false">
          <td class="cssLabel"><asp:label ID="lblClassOfInsurance" runat="server" Text="Class of Insurance"/></td>
          <td colspan="3">
            <div runat="server" id="divClassOfInsurance">
              <a href="#" onclick="selectAll(this, 1);return false;">Select All</a> | 
              <a href="#" onclick="selectAll(this, 0);return false;">Select None</a> | 
              <a href="#" onclick="selectAll(this,-1);return false;">Invert Selection</a>
            </div>
            <asp:CheckBoxList RepeatColumns="2" runat="server" ID="chkClassOfInsurance" DataSourceID="dtsClassOfInsuranceList" DataValueField="Code" DataTextField="Description" />
          </td>
        </tr>
        <asp:Panel ID="pnlEffectiveDate" runat="server"> 
            <tr>  
              <td valign="bottom" ><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
              <td>
                 <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
              <%-- Active From Validation --%>          
                <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
                <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
                <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                  Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                  CultureName="en-us" />
                <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                  ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                  ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                  InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
              </td>
              <td class="cssLabel"></td> 
              <td ></td> 
            </tr> 
             <tr>
              <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks"/></td>
              <td colspan="3">
                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" maxlength="500" Width="675px" Height="40px" textmode="MultiLine" />
                <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" Text="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
               </td>
            </tr>      
          </asp:Panel>
      </table>      

      <div  class="buttons">
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnSaveUser"    runat="server" CommandName="Insert" Text="Save"       class="cssButtonMid" />
        <asp:Button ID="btnSubmit"        runat="server"                    Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />     
        <asp:Button ID="btnHelp"        runat="server"                      Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
        <asp:Button ID="btnCloseUser"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtRequestDate" runat="server" Value='<%# Bind("Creation_Date") %>' />
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtRequestType"   runat="server" Value='<%# Bind("Request_Type") %>'/>

      <table>
        <asp:Panel ID="pnlRequestID" runat="server" Visible="false"> 
          <tr>
            <td class="cssLabel"><asp:label ID="lblRequestID" runat="server" Text="Request ID"/></td>
            <td>
              <asp:TextBox ID="txtRequestID" runat="server" Text='<%# Bind("Request_ID") %>' Width="100px" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr>
           <tr>
            <td class="cssLabel"><asp:label ID="lblRequestDate" runat="server" Text="Request Date"/></td>
            <td>
              <asp:TextBox ID="txtRequestDateDisplay" runat="server" Text='<%# Bind("Creation_Date") %>' Width="204px" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr>
       </asp:Panel>
        <tr>
            <td class="cssLabel" ><asp:label width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
            <td><asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
        </tr>
        <tr runat="server" id="trUserType">
          <td class="cssLabel"><asp:label ID="lblUserType" runat="server" Text="User Type"/></td>
          <td>
            <asp:HiddenField ID="hdnddlUserType" runat="server" Value='<%# Bind("UserType_Code")%>' /> 
            <asp:DropDownList ID="ddlUserType" runat="server" DataSourceID="dtsUserTypeList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="ddl_DataBound" AutoPostBack="true" OnSelectedIndexChanged="ddlUserType_SelectedIndexChanged" />
            <asp:RequiredFieldValidator ID="rfvUserType" runat="server" ControlToValidate="ddlUserType" ErrorMessage="Please enter User Type information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserType" runat="Server" TargetControlID="rfvUserType" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:Label ID="lblUserTypeValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
        <tr>
          <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Account Status"/></td>
          <td>
            <asp:HiddenField ID="hdnddlStatus" runat="server" Value='<%# Bind("Status")%>' /> 
            <asp:DropDownList ID="ddlStatus" runat="server" DataSourceID="dtsUserStatusList" Enabled="false" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownReadOnly" OnDataBound="ddl_DataBound"/>
            <asp:Label ID="lblStatusValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>            
        </tr>
          </asp:Panel>
        <tr>
          <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
          <td colspan="3">
            <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description")%>' Width="450px" Height="50px" TextMode="MultiLine" MaxLength="1000" class="cssTextBox" />
            <asp:RegularExpressionValidator ID="revDescription" runat="server" ErrorMessage="Please enter text not more than 1000 characters." Display= "None" ControlToValidate="txtDescription" ValidationExpression="^[\s\S]{0,1000}$" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="revDescription" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <asp:Label ID="lblDescriptionValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
        <tr>   
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
             <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
         </td>
        </tr>           
        <tr>
          <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
          <td>
            <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="450px" MaxLength="100" class="cssTextBoxMandatory" />
            <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />            
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
          <td>
            <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="450px" MaxLength="50" class="cssTextBoxMandatory" />
            <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- Email Validation --%>
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
          </td>
        </tr>   
        <tr>
          <td class="cssLabel"><asp:label ID="lblPhoneNo" runat="server" Text="Phone No"/></td>
          <td>
            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Phone_No") %>' Width="200px" MaxLength="50" class="cssTextBox" />
            <asp:Label ID="lblPhoneNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblMobile" runat="server" Text="Mobile No"/></td>
          <td>
            <asp:TextBox ID="txtMobile" runat="server" Text='<%# Bind("Mobile")%>' Width="200px" MaxLength="50" class="cssTextBox" />
            <asp:Label ID="lblMobileValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
        <%--<tr>
          <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
          <td>
            <asp:HiddenField ID="hdnddlDepartment" runat="server" Value='<%# Bind("Department_Code")%>' /> 
            <asp:DropDownList ID="ddlDepartment" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" OnDataBound="ddl_DataBound" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged" />
            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" ErrorMessage="Please select Department information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <asp:Label ID="lblDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>            
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblDepartmentGroup" runat="server" Text="Department Group"/></td>
          <td height="20">
            <asp:CheckBoxList runat="server" ID="chkDepartmentGroup" DataSourceID="dtsDepartmentGroupList" DataValueField="Code" DataTextField="Description" />
            <asp:Label ID="lblDepartmentGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblSupervisor" runat="server" Text="Supervisor"/></td>
          <td>
            <asp:HiddenField ID="hdnddlSupervisor" runat="server" Value='<%# Bind("Supervisor_ID")%>' /> 
            <asp:DropDownList ID="ddlSupervisor" runat="server" DataSourceID="dtsSupervisorList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdown" />
            <asp:RequiredFieldValidator ID="rfvSupervisor" Enabled="false" runat="server" ControlToValidate="ddlSupervisor" ErrorMessage="Please select Supervisor information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceSupervisor" runat="Server" TargetControlID="rfvSupervisor" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <asp:Label ID="lblSupervisorValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>            
        </tr>--%>
        <tr>
          <td><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
          <td>
            <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox"/>
            <asp:Label ID="lblActiveFromValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
            <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            &nbsp;&nbsp;
            <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
            &nbsp;&nbsp;
            <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox"/>             
            <asp:Label ID="lblActiveUntilValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            <%-- Active Until Validation --%>
            <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
            <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>
        </tr>  
        <!-- Edit -->
        <tr runat="server" id="trDepartment">
          <td class="cssLabel"><asp:label ID="lblUserDepartment" runat="server" Text="User Department"/></td>
          <td colspan="3">
            <asp:Button runat="server" CssClass="cssButton" style="margin-bottom:5px" ID="btnAddDepartment" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNew,"Add New") %>' OnClick="btnAddDepartment_Click" CausesValidation="false" />
            <UserDefined:CustomGridview id="gvwDepartment" runat="server" 
              CellPadding="4"  
              PagerSettings-Position="Top"                   
              GridLines="Both" 
              AllowPaging="False" 
              PageSize="10"
              AllowSorting="false"
              EmptyDataText="There is no record found"                                           
              AutoGenerateColumns="false"                                                                                 
              CssClass="cssGridView" 
              HeaderStyle-CssClass="cssGridViewHeader" 
              RowStyle-CssClass="cssGridViewRow"
              AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
              PagerStyle-CssClass="cssGridPager"
              EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
              OnRowDataBound="gvwDepartment_RowDataBound"
              RowStyle-VerticalAlign="Top" Width="850">            
              <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="300">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.Department, "Department")%></HeaderTemplate>
                  <ItemTemplate><div style="height:30px;"><asp:Label ID="lblDeptDesc" runat="server" Text='<%# Bind("Department_Desc")%>' Width="300px"></asp:Label></div></ItemTemplate>
                  <EditItemTemplate> 
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="cssDropdownMandatory" Width="300px" DataSourceID="dtsDepartmentList" DataTextField="Description" DataValueField="Code" OnDataBound="ddl_DataBound" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                    </asp:DropDownList>                
                    <asp:RequiredFieldValidator ValidationGroup="department" ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.DepartmentRequired, "Please select Department information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                    <asp:CustomValidator ValidationGroup="department" ID="rfvDepartment2" runat="server" ControlToValidate="ddlDepartment" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.DepartmentDuplicate, "Department information already exist")%>' Display="None" OnServerValidate="rfvDepartment2_ServerValidate"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="rfvDepartment2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.Supervisor, "Supervisor")%></HeaderTemplate>
                  <ItemTemplate><asp:Label ID="lblSupvName" runat="server" Text='<%# Bind("Supervisor_Name")%>' Width="200px"></asp:Label></ItemTemplate>
                  <EditItemTemplate>
                    <asp:DropDownList ID="ddlSupervisor" runat="server" CssClass="cssDropdownMandatory" DataSourceID="dtsSupervisorList" DataTextField="User_Name" DataValueField="User_ID" OnDataBound="ddl_DataBound" Width="200px" >
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ValidationGroup="department" ID="rfvSupervisor" runat="server" ControlToValidate="ddlSupervisor" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.SupervisorRequired, "Please select Supervisor information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSupervisor" runat="Server" TargetControlID="rfvSupervisor" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="300" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.DepartmentGroup, "Department Group")%></HeaderTemplate>
                  <ItemTemplate><asp:Label ID="lblDeptGroupDesc" runat="server" Width="300px"></asp:Label></ItemTemplate>
                  <EditItemTemplate>
                    <asp:CheckBoxList runat="server" ID="chkDepartmentGroup" DataSourceID="dtsDepartmentGroupList" DataValueField="Code" DataTextField="Description" Width="200px"/>
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="50" ItemStyle-Wrap="false">
                  <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnDeptEdit_Click" CausesValidation="false" />
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDeptDelete_Click" CausesValidation="false" />
                    <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeptDelete" DisplayModalPopupID="mpeDeptDelete"/>                   
                    <ajaxtoolkit:ModalPopupExtender ID="mpeDeptDelete"  runat="server" TargetControlID="btnDeptDelete" PopupControlID="pnlDeptDelete" 
                      OkControlID="btnDeptDeleteOK" CancelControlID="btnDeptDeleteCancel" 
                      BackgroundCssClass="cssPopupModalBackground" />

                    <asp:Panel ID="pnlDeptDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                      <table style="width:100%; text-align:left">
                      <tr>
                        <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                        <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                      </tr>
                      </table>
                      .............................................................................................................................
                      <br /><br />
                      <center><asp:Literal runat="server" ID="litDeptDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.DeleteConfirmation,"Do you want to delete this record?") %>'/></center>
                      <div style="text-align: center;">
                        <br><br>
                        <asp:Button ID="btnDeptDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                        <asp:Button ID="btnDeptDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                      </div>
                    </asp:Panel>           
                  </ItemTemplate>
                  <EditItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnDeptAdd_Click" ValidationGroup="detail"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnDeptUpdate_Click" ValidationGroup="detail"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDeptCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnDeptCancel_Click" CausesValidation="false" />                  
                  </EditItemTemplate>
                </asp:TemplateField>
              </Columns>  
            </UserDefined:CustomGridview> 
            <br />
          </td>
        </tr>
        <tr runat="server" id="trUserGroup">
          <td class="cssLabel"><asp:label ID="lblUserGroup" runat="server" Text="User Group"/></td>
          <td colspan="3">
            <asp:Button runat="server" CssClass="cssButton" style="margin-bottom:5px" ID="btnDetailAddNew" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAddNew,"Add New") %>' OnClick="btnDetailAddNew_Click" CausesValidation="false" />
            <UserDefined:CustomGridview id="gvwDetail" runat="server" 
              CellPadding="4"  
              PagerSettings-Position="Top"                   
              GridLines="Both" 
              AllowPaging="False" 
              PageSize="10"
              AllowSorting="false"
              EmptyDataText="There is no record found"                                           
              AutoGenerateColumns="false"                                                                                 
              CssClass="cssGridView" 
              HeaderStyle-CssClass="cssGridViewHeader" 
              RowStyle-CssClass="cssGridViewRow"
              AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
              PagerStyle-CssClass="cssGridPager"
              EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
              OnRowDataBound="gvwDetail_RowDataBound"
              RowStyle-VerticalAlign="Top" Width="620">            
              <Columns>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.UserGroup, "User Group")%></HeaderTemplate>
                  <ItemTemplate><div style="height:20px;"><%# Eval("Description")%></div></ItemTemplate>
                  <EditItemTemplate>
                    <asp:DropDownList runat="server" Width="200" ID="ddlUserGroup" DataSourceID="dtsUserGroupList" DataTextField="Description" DataValueField="Code" SelectedValue='<%# Eval("Code")%>' AppendDataBoundItems="true" CssClass="cssDropdownMandatory">
                      <asp:ListItem />
                    </asp:DropDownList>                  
                    <asp:RequiredFieldValidator ValidationGroup="detail" ID="rfvUserGroup" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserGroupRequired, "Please select User Group information")%>' Display="None"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup" runat="Server" TargetControlID="rfvUserGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                    <asp:CustomValidator ValidationGroup="detail" ID="rfvUserGroup2" runat="server" ControlToValidate="ddlUserGroup" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserGroupDuplicate, "User Group information already exist")%>' Display="None" OnServerValidate="rfvUserGroup2_ServerValidate"/>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroup2" runat="Server" TargetControlID="rfvUserGroup2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSCaption.ActiveFrom, "Active From")%></HeaderTemplate>
                  <ItemTemplate><%# Eval("Active_From")%></ItemTemplate>
                  <EditItemTemplate>
                    <asp:TextBox Width="100px" runat="server" ID="txtActiveFrom" Text='<%# Eval("Active_From")%>' CssClass="cssTextBox" />
                    <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgActiveFrom"
                      TargetControlID="txtActiveFrom" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                    <asp:Image ID="imgActiveFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                    <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InvalidActiveFrom, "Invalid Active From date")%>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtActiveFrom" ValidationGroup="detail" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125" ItemStyle-Wrap="false">
                  <HeaderTemplate><%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ActiveUntil, "Active Until")%></HeaderTemplate>
                  <ItemTemplate><%# Eval("Active_Until")%></ItemTemplate>
                  <EditItemTemplate>
                    <asp:TextBox Width="100px" runat="server" ID="txtActiveUntil" Text='<%# Eval("Active_Until")%>' CssClass="cssTextBox" />
                    <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgActiveUntil"
                      TargetControlID="txtActiveUntil" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                    <asp:Image ID="imgActiveUntil" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
                    <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InvalidActiveUntil, "Invalid Active Until date")%>' ClientValidationFunction="ValidateDate" Display= "None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                    <asp:CustomValidator ID="cvActiveUntil2" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InvalidActiveUntilRange, "Active Until date must be greater or equal than Active From date")%>' ClientValidationFunction="ValidateEndDate" Display= "None" ControlToValidate="txtActiveUntil" ValidationGroup="detail" />
                    <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil2" runat="Server" TargetControlID="cvActiveUntil2" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
                  </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="10" ItemStyle-Wrap="false">
                  <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnEdit" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonEdit,"Edit") %>' OnClick="btnDetailEdit_Click" CausesValidation="false" />
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonDelete,"Delete") %>' OnClick="btnDetailDelete_Click" CausesValidation="false" />
                    <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDelete" DisplayModalPopupID="mpeDelete"/>                   
                    <ajaxtoolkit:ModalPopupExtender ID="mpeDelete"  runat="server" TargetControlID="btnDelete" PopupControlID="pnlDelete" 
                      OkControlID="btnDeleteOK" CancelControlID="btnDeleteCancel" 
                      BackgroundCssClass="cssPopupModalBackground" />

                    <asp:Panel ID="pnlDelete" runat="server" CssClass="cssModalPopup" Style="display: none">
                      <table style="width:100%; text-align:left">
                      <tr>
                        <td style="width:50px"><asp:Image runat="server" ID="imgDeleteIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
                        <td><asp:Label runat="server" ID="lblDeleteTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
                      </tr>
                      </table>
                      .............................................................................................................................
                      <br /><br />
                      <center><asp:Literal runat="server" ID="litDeleteConfirmation" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.DeleteConfirmation,"Do you want to delete this record?") %>'/></center>
                      <div style="text-align: center;">
                        <br><br>
                        <asp:Button ID="btnDeleteOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButton" CausesValidation="false" />
                        <asp:Button ID="btnDeleteCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' class="cssButton" CausesValidation="false" />
                      </div>
                    </asp:Panel>           
                  </ItemTemplate>
                  <EditItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnAdd" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonAdd,"Add") %>' OnClick="btnDetailAdd_Click" ValidationGroup="detail"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnUpdate" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonUpdate,"Update") %>' OnClick="btnDetailUpdate_Click" ValidationGroup="detail"/>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnCancel" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonCancel,"Cancel") %>' OnClick="btnDetailCancel_Click" CausesValidation="false" />                  
                  </EditItemTemplate>
                </asp:TemplateField>
              </Columns>  
            </UserDefined:CustomGridview> 
          </td>
        </tr>
        <tr runat="server" id="trInsuredEntity" visible="false">
          <td class="cssLabel"><asp:label ID="lblInsuredEntity" runat="server" Text="Insured Entity"/></td>
          <td colspan="3">
            <div runat="server" id="divInsuredEntity">
              <a href="#" onclick="selectAll(this, 1);return false;">Select All</a> | 
              <a href="#" onclick="selectAll(this, 0);return false;">Select None</a> | 
              <a href="#" onclick="selectAll(this,-1);return false;">Invert Selection</a>
            </div>
            <asp:CheckBoxList RepeatColumns="3" runat="server" ID="chkInsuredEntity" DataSourceID="dtsInsuredEntityList" DataValueField="Code" DataTextField="Description" />
          </td>
        </tr>
        <tr runat="server" id="trClassOfInsurance" visible="false">
          <td class="cssLabel"><asp:label ID="lblClassOfInsurance" runat="server" Text="Class of Insurance"/></td>
          <td colspan="3">
            <div runat="server" id="divClassOfInsurance">
              <a href="#" onclick="selectAll(this, 1);return false;">Select All</a> | 
              <a href="#" onclick="selectAll(this, 0);return false;">Select None</a> | 
              <a href="#" onclick="selectAll(this,-1);return false;">Invert Selection</a>
            </div>
            <asp:CheckBoxList RepeatColumns="2" runat="server" ID="chkClassOfInsurance" DataSourceID="dtsClassOfInsuranceList" DataValueField="Code" DataTextField="Description" />
          </td>
        </tr>
        <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td valign="bottom"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
              <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="Server" TargetControlID="cvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:TextBox ID="txtEffectiveTime" runat="server" ValidationGroup="MKE"  Width="50px"   class="cssTextBoxMandatory" Text='<%# Bind("Effective_Time") %>'></asp:TextBox>
              <asp:Label ID="lblEffectiveDateValueChanged" runat="server" Text="*" CssClass="cssLabelOK" Visible="False" />
              <asp:RequiredFieldValidator ID="rfvEffectiveTime" runat="server" ControlToValidate="txtEffectiveTime" ErrorMessage="Please enter Effective Time" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveTime" runat="Server" TargetControlID="rfvEffectiveTime" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <ajaxToolkit:MaskedEditExtender ID="txtEffectiveTime_MaskedEditExtender" runat="server"
                Enabled="True" Mask="99:99" MaskType="Time" TargetControlID="txtEffectiveTime" UserTimeFormat="TwentyFourHour"
                CultureName="en-us" />
              <ajaxToolkit:MaskedEditValidator ID="txtEffectiveTime_MaskedEditValidator" runat="server"
                ControlExtender="txtEffectiveTime_MaskedEditExtender" ControlToValidate="txtEffectiveTime"
                ValidationGroup="MKE" Display="Dynamic" EmptyValueBlurredText="" EmptyValueMessage="Please enter a valid 24H. (HH:mm)"
                InvalidValueMessage="Invalid time entered." IsValidEmpty="true" TooltipMessage="Enter a valid 24H time. (HH:mm)" />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr> 
          <tr>
            <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks"/></td>
            <td colspan="3">
              <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Request_Remarks") %>' class="cssTextBox" maxlength="500" Width="675px" Height="40px" textmode="MultiLine" />
              <asp:RegularExpressionValidator ID="revRemarks" ControlToValidate="txtRemarks" Text="Remarks only can contain 2 line, and 90 character for each line" ValidationExpression="^[^\n]{0,91}(?:\n?[^\n]{0,91}){0,1}" runat="server" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

             </td>
          </tr>
        </asp:Panel> 
        <tbody style="display:none">
     <asp:Panel ID="pnlApproval" runat="server" style="display:none" >
         <tr>
            <td class="cssLabel"><asp:label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true"/></td>
            <td></td>
            <td class="cssLabel" colspan="2"><asp:label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible ="false" /></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/></td>
          <td>
            <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible ="false" /></td> 
          <td >
            <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Visible ="false" />
          </td> 
         
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalStatus" runat="server" Text="Approval Status"/></td>
          <td>
            <asp:HiddenField ID="txtApprovalStatus"   runat="server" Value='<%# Bind("Approval_Status") %>'/>
            <asp:TextBox ID="txtApprovalStatusDesc" runat="server" Text='<%# Bind("Approval_Status_Desc") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>            
          <td></td> 
          <td></td> 
        </tr>
                <tr>
            <td class="cssLabel" colspan="2"><asp:label ID="LblHODApprovalInfo" runat="server" Text="HOD Approval Information" Font-Bold="true"/></td>
            
            <td class="cssLabel" colspan="2"></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblHODApproverByName" runat="server" Text="HOD"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverByName" runat="server" Text='<%# Bind("HODApprover_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
         <td><asp:label ID="lblHODApproverID" runat="server" Text="HOD Approval" /></td> 
          <td>
            <asp:HiddenField ID="txtHODApproverID" runat="server" Value='<%# Bind("HODApprover_ID") %>' />
            <asp:TextBox ID="txtHODApproverIDName" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblHODApproverRemark" runat="server" Text="HOD Remark"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverRemark" runat="server" Text='<%# Bind("HODApprover_Remark") %>' Width="400px" class="cssTextBoxReadOnly"  Height="48px" TextMode="MultiLine" ReadOnly="true"/>
          </td>
          <td></td>
          <td></td>
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblHODApproverDate" runat="server" Text="HOD Approval Date"/></td>
          <td>
            <asp:TextBox ID="txtHODApproverDate" runat="server" Text='<%# Bind("HODApprover_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
     <tr>
            <td class="cssLabel" colspan="2"><asp:label ID="lblAppOwnerInfo" runat="server" Text="Application Owner Approval Information" Font-Bold="true"/></td>
            
            <td class="cssLabel" colspan="2"></td>
         </tr>        
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprover1ByName" runat="server" Text="Approver 1"/></td>
          <td>
            <asp:TextBox ID="txtApprover1ByName" runat="server" Text='<%# Bind("Approver1_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprover1ID" runat="server" Text="Approver 1"/></td> 
          <td >
            <asp:TextBox ID="txtApprover1ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>  
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprover1Remark" runat="server" Text="Approver 1 Remark"/></td>
          <td>
            <asp:TextBox ID="txtApprover1Remark" runat="server" Text='<%# Bind("Approver1_Remark") %>' Width="400px" class="cssTextBoxReadOnly"  Height="48px" TextMode="MultiLine" ReadOnly="true"/>
          </td>
          <td></td>
          <td></td>
        </tr>   
         <tr>
          <td class="cssLabel"><asp:label ID="lblApprover1Date" runat="server" Text="Approver 1 Date"/></td>
          <td>
            <asp:TextBox ID="txtApprover1Date" runat="server" Text='<%# Bind("Approver1_Date") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td ></td> 
          <td ></td> 
        </tr>
        <tr Style="display: none">
          <td class="cssLabel"><asp:label ID="lblApprover2ByName" runat="server" Text="Approver 2"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Byname" runat="server" Text='<%# Bind("Approver2_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprover2ID" runat="server" Text="Approver 2" Style="display: none"/></td> 
          <td valign="top">
            <asp:TextBox ID="txtApprover2ID" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Style="display: none"/>
          </td> 
        </tr>
        <tr Style="display: none">
          <td class="cssLabel"><asp:label ID="lblApprover2Remark" runat="server" Text="Approver 2 Remark"/></td>
          <td>
            <asp:TextBox ID="txtApprover2Remark" runat="server" Text='<%# Bind("Approver2_Remark") %>' Width="400px" class="cssTextBoxReadOnly" ReadOnly="true" Height="48px" TextMode="MultiLine"/>
          </td>
          <td ></td> 
          <td ></td> 
        </tr>   
         <tr Style="display: none">
          <td class="cssLabel"><asp:label ID="lblApprover2Date" runat="server" Text="Approver 2 Date"/></td>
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
        
          <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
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
   
          <!-- Delete user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUser" DisplayModalPopupID="mpeDeleteUser"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteUser"  runat="server" TargetControlID="btnDeleteUser" PopupControlID="pnlDeleteUser" OkControlID="btnDeleteUserOK" CancelControlID="btnDeleteUserCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteUser" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteUserTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteUserConfirmation" Text="Do you want to deactivate this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteUserOK"     runat="server" Text="OK" class="cssButtonMid" CausesValidation="false" />
              <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid"  CausesValidation="false" />
            </div>
          </asp:Panel> 
          
           <!-- Reactivate user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmReactivate" runat="server" TargetControlID="btnReactivateUser" DisplayModalPopupID="mpeReactivateUser"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeReactivateUser"  runat="server" TargetControlID="btnReactivateUser" PopupControlID="pnlReactivateUser" OkControlID="btnReactivateUserOK" CancelControlID="btnReactivateUserCancel" BackgroundCssClass="cssPopupModalBackground" />
            
          
          <asp:Panel ID="pnlReactivateUser" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgReactivateUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblReactivateUserTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation")%>'/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litReactivateUserConfirmation" Text="Do you want to reactivate this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnReactivateUserOK"     runat="server" Text="OK" class="cssButton" />
              <asp:Button ID="btnReactivateUserCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>              
          
          <!-- Reset password popup confirmation -->
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmResetPassword" runat="server" TargetControlID="btnResetPassword" DisplayModalPopupID="mpeResetPassword"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeResetPassword"  runat="server" TargetControlID="btnResetPassword" PopupControlID="pnlResetPassword" OkControlID="btnResetPasswordOK" CancelControlID="btnResetPasswordCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlResetPassword" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgResetPasswordIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblResetPasswordTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation")%>'/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litResetPasswordConfirmation" Text="Do you want to reset password for this user?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnResetPasswordOK"     runat="server" Text="OK"     class="cssButton" />
              <asp:Button ID="btnResetPasswordCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>
          
          <!-- Reset password success popup -->
          <asp:Button runat="server" ID="btnPopupHiddenForModal" style="display: none" />
          <ajaxtoolkit:ModalPopupExtender ID="mpeResetDone"  runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlResetPasswordDone" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlResetPasswordDone" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image ID="Image1" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
              <td><asp:Label runat="server" ID="lblResetPasswordDoneTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation")%>'/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center>
              <asp:Literal runat="server" ID="litResetPasswordDone" Text="Password has been reset and emailed to the user."/>
              <br />
              <asp:Label runat="server" ID="lblUserPassword"/>
            </center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnResetDoneOK" runat="server" Text="OK" class="cssButton" />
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
            
    </EditItemTemplate>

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



