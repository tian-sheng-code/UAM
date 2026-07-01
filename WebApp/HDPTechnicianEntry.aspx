<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="HDPTechnicianEntry.aspx.vb" Inherits="HDPTechnicianEntry" ValidateRequest="false"%>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>
<%@ Register Src="~/controls/HDPTechnicianGroupBrowse.ascx"   TagName="HDPTechnicianGroupBrowse"  TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="HDP" TypeName="HDPManager"
       SelectMethod="GetTechnician"
       InsertMethod="InsertUpdateTechnician" 
       UpdateMethod="InsertUpdateTechnician" 
       DeleteMethod="DeleteTechnician">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetTechnicianListByReportingTo" TypeName="HDPManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetDepartmentList" TypeName="HDPManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsSubDepartmentList" runat="server" SelectMethod="GetSubDepartmentList" TypeName="HDPManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsLocationList" runat="server" SelectMethod="GetLocationList" TypeName="HDPManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    <asp:ObjectDataSource ID="dtsTechnicianGroupList" runat="server" SelectMethod="GetTechnicianGroupList" TypeName="HDPManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsTechnicianRoleBrowse" runat="server" TypeName="HDPManager" DataObjectTypeName="HDP" SelectMethod="GetTechnicianRoles" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" /> 
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsTechnicianGroupBrowse" runat="server" TypeName="HDPManager" DataObjectTypeName="HDP" SelectMethod="GetTechnicianGroups" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" /> 
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmUser" runat="server" DataSourceID="dtsUser">

    <%-- insert item template --%>
    <InsertItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      
      
        <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/><br /><br />
      <table>
     
      <tr>
        <td  width="180px" class="cssLabel" ><asp:label  width="180px" ID="lblUserID" runat="server" Text="User ID"/></td>
        <td width="450px">
         <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
         <%--<asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
         --%>
         <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Width="100px" MaxLength="50" class="cssTextBoxMandatory"  />          
            
         <UserDefined:GridPopup ID ="gppUser"
            Popup_URL = "popup_pages/EmployeeList.aspx"
            Popup_WindowName = "UserWindow"
            Popup_Width = "790px"
            Popup_Height = "485px"
            Popup_Left = "100px"
            Popup_Top = "100px"
            Parameter_Value1 = "HDP"
            Button_CSS = "cssButtonPopUp"
            AutoPostBack = "True"    
            TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
            runat = "server" />
          <%-- User ID Validation --%>
          <asp:RequiredFieldValidator  Enabled="false" ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator Enabled="false" runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
     <%-- <tr>   
          <td class="cssLabel"><asp:label ID="lblADAccount" runat="server" Text="AD Account"/></td>
          <td>
            <asp:TextBox ID="txtADAccount" runat="server" Text='<%# Bind("Account_Name") %>' Width="100px" MaxLength="50" class="cssTextBoxMandatory"  />          
            <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount1" runat="Server" TargetControlID="rfvADAccount" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:RegularExpressionValidator runat="server" ID="revADAccount" ControlToValidate="txtADAccount" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount2" runat="Server" TargetControlID="revADAccount" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>  --%>   
      <tr>   
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
            <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>    
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">       
      <tr>  
        <td class="cssLabel"><asp:label ID="lblActive" runat="server" Text="Active"/></td>
        <td>
          <asp:CheckBox ID="chkActive" runat="server" Text="" Checked='<%# Bind("Status_User") %>' Enabled="false"  />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
 </asp:Panel>
      <tr>   
          <td class="cssLabel"><asp:label ID="lblPhoneNo" runat="server" Text="Phone"/></td>
          <td>
            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Contact_No") %>' Width="100px" MaxLength="50" class="cssTextBox"  />          
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>  
      <tr>   
          <td class="cssLabel"><asp:label ID="lblMobileNo" runat="server" Text="Mobile"/></td>
          <td>
            <asp:TextBox ID="txtMobileNo" runat="server" Text='<%# Bind("Mobile_No") %>' Width="100px" MaxLength="50" class="cssTextBox"  />          
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>  
      <tr>
        <td class="cssLabel"><asp:label ID="lblSameAccess" runat="server" Text="Same Access as"/></td>
        <td>
          <asp:DropDownList ID="lstCopyUser" runat="server" DataSourceID="dtsCopyUserList" DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" AutoPostBack="True" OnDataBound="lstCopyUser_DropDownCode_DataBound" OnSelectedIndexChanged="lstCopyUser_SelectedIndexChanged" >
          
          </asp:DropDownList>
        </td>  
      </tr>
     <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td>
          <asp:DropDownList ID="lstDepartment" runat="server" DataSourceID="dtsDepartmentList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Department_ID") %>' OnDataBound="lstDepartment_DropDownCode_DataBound" >
          </asp:DropDownList>
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please select Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:CustomValidator ID="cvDepartment" runat="server" ErrorMessage="Please select Department"  OnServerValidate="cvDepartment_OnServerValidate" Display="None" ControlToValidate="lstDepartment"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="cvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>            
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>
   <%--   <tr>
        <td class="cssLabel"><asp:label ID="lblSubDepartment" runat="server" Text="Sub Department"/></td>
        <td>
          <asp:DropDownList ID="lstSubDepartment" runat="server" DataSourceID="dtsSubDepartmentList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" SelectedValue='<%# Bind("SubDepartment_ID") %>' OnDataBound="lstSubDepartment_DropDownCode_DataBound" >
          </asp:DropDownList>
         
          <asp:RequiredFieldValidator ID="rfvSubDepartment" runat="server" ControlToValidate="lstSubDepartment" ErrorMessage="Please select Sub Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSubDepartment" runat="Server" TargetControlID="rfvSubDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>            
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>--%>
      
      <tr>   
          <td class="cssLabel"><asp:label ID="lblJobTitle" runat="server" Text="Job Title"/></td>
          <td>
            <asp:TextBox ID="txtJobTitle" runat="server" Text='<%# Bind("Job_Title") %>' Width="200px" MaxLength="50" class="cssTextBox" />          
          </td>
           <td class="cssLabel"></td> 
          <td ></td> 
      </tr>           
      <tr>
        <td class="cssLabel"><asp:label ID="lblLocation" runat="server" Text="Location"/></td>
        <td>
          <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocationList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Location_ID") %>' OnDataBound="lstLocation_DropDownCode_DataBound" >
          </asp:DropDownList>
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:CustomValidator ID="cvLocation" runat="server" ErrorMessage="Please select Location"  OnServerValidate="cvLocation_OnServerValidate" Display="None" ControlToValidate="lstLocation"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation2" runat="Server" TargetControlID="cvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>            
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <asp:Panel runat="server" ID="pnlDefaultGroup">
      <tr>
        <td class="cssLabel"><asp:label ID="lblDefaultGroup" runat="server" Text="Default Group"/></td>
        <td>
          <asp:DropDownList ID="lstDefaultGroup" runat="server" DataSourceID="dtsTechnicianGroupList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Group_ID") %>' OnDataBound="lstLocation_DropDownCode_DataBound" >
          </asp:DropDownList>
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvDefaultGroup" runat="server" ControlToValidate="lstDefaultGroup" ErrorMessage="Please select Default Group" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDefaultGroup" runat="Server" TargetControlID="rfvDefaultGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:CustomValidator ID="cvDefaultGroup" runat="server" ErrorMessage="Please select Default Group"  OnServerValidate="cvDefaultGroup_OnServerValidate" Display="None" ControlToValidate="lstDefaultGroup"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDefaultGroup2" runat="Server" TargetControlID="cvDefaultGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              
        </td>            
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      </asp:Panel>
      <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
            <td>
               <asp:TextBox ID="txtEffectiveDate" runat="server" Width="90px" MaxLength="11"  class="cssTextBoxMandatory" OnTextChanged="txtEffectiveDate_OnTextChanged" AutoPostBack="true" Text='<%# Bind("Effective_Date") %>'/>
             <%-- Active From Validation --%>          
              <ajaxToolkit:CalendarExtender ID="cexEffectiveDate" runat="server" PopupButtonID="imgCalEffectiveDate" TargetControlID="txtEffectiveDate" CssClass="cssCal"/>
              <asp:Image ID="imgCalEffectiveDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
              <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" ErrorMessage="Please enter Effective Date" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDateRequired" runat="Server" TargetControlID="rfvEffectiveDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:CustomValidator ID="cvEffectiveDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvEffectiveDate_OnServerValidate" Display="None" ControlToValidate="txtEffectiveDate"  />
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
        <UserDefined:HDPTechnicianGroupBrowse id="ctrHDPTechnicianGroupBrowse" runat="server"/> 
      <div  class="buttons">
        <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnSaveUser"        runat="server"                   OnClick="btnSaveUser_Click"         Text="Save"       class="cssButtonMid"  />
        <asp:Button ID="btnSaveNewUser"     runat="server" Style="display: none"  CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnSubmit"        runat="server"                                                Text="Submit"     class="cssButton"                          OnClick="btnSubmit_Click" />     
        <asp:Button ID="btnHelp"            runat="server"                                              Text="Help"       class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
        <asp:Button ID="btnCloseUser"       runat="server"                        CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUser_Click" />
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server"  />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtOrgStructDept"     runat="server" />
      <asp:HiddenField ID="txtRequestDate"     runat="server" Value='<%# Bind("Creation_Date") %>' />
      <asp:HiddenField ID="txtRequestType"   runat="server" Value='<%# Bind("Request_Type") %>'/>

        <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"/><br /><br />

      <table>
         <asp:Panel ID="pnlRequestID" runat="server" Visible="false"> 
          <tr>
            <td class="cssLabel"><asp:label ID="lblRequestID" runat="server" Text="Request ID"/></td>
            <td>
              <asp:CheckBox ID="txtTech" runat="server" Checked='<%# Bind("Is_Technician") %>' style="display:none;" ReadOnly="true" />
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
          <td width="180px" class="cssLabel" ><asp:Label width="180px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td width="450px">
           <%-- <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" ReadOnly="false"  />--%>
            <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_Login_ID") %>' Width="100px" MaxLength="50" class="cssTextBoxReadOnly" readonly="true" />          
            <asp:HiddenField ID="txtUserIDO"   runat="server" Value='<%# Bind("User_ID") %>'/>
            <%-- User ID Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ErrorMessage="Please enter User ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:RegularExpressionValidator runat="server" ID="revUserID" ControlToValidate="txtUserID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID2" runat="Server" TargetControlID="revUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
        <td class="cssLabel"><asp:label ID="lblUserName"  runat="server" Text="User Name"/></td>
        <td>
          <asp:TextBox ID="txtUserName" runat="server" Text='<%# Bind("User_Name") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
          <asp:Label ID="lblUserNameValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName" ErrorMessage="Please enter User Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceUserName" runat="Server" TargetControlID="rfvUserName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmail" runat="server" Text="Email"/></td>
        <td>
          <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("Email") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" />
          <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- Email Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter Email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

          <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="Server" TargetControlID="revEmail" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>    
   <%--     <tr>   
          <td class="cssLabel"><asp:label ID="lblADAccount" runat="server" Text="AD Account"/></td>
          <td>
            <asp:TextBox ID="txtADAccount" runat="server" Text='<%# Bind("Account_Name") %>' Width="100px" MaxLength="50" class="cssTextBoxReadOnly" readonly="true" />          
         
            <asp:Label ID="lblADAccountValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>   --%>  
       <tr>   
          <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
          <td>
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
            <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
        </tr>           
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
      <tr>  
        <td class="cssLabel"><asp:label ID="lblActive" runat="server" Text="Active"/></td>
        <td>
          <asp:CheckBox ID="chkActive" runat="server" Text="" Checked='<%# Bind("Status_User") %>' Enabled="false"  />
          <asp:Label ID="lblActiveValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr> 
          </asp:Panel>
      <tr>   
          <td class="cssLabel"><asp:label ID="lblPhoneNo" runat="server" Text="Phone No"/></td>
          <td>
            <asp:TextBox ID="txtPhoneNo" runat="server" Text='<%# Bind("Contact_No") %>' Width="100px" MaxLength="50" class="cssTextBox" />          
            <asp:Label ID="lblPhoneNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
           <td class="cssLabel"></td> 
          <td ></td> 
     </tr>           
      <tr>   
          <td class="cssLabel"><asp:label ID="lblMobileNo" runat="server" Text="Mobile No"/></td>
          <td>
            <asp:TextBox ID="txtMobileNo" runat="server" Text='<%# Bind("Mobile_No") %>' Width="100px" MaxLength="50" class="cssTextBox"  />          
            <asp:Label ID="lblMobileNoValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>     
      <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td>
          <asp:DropDownList ID="lstDepartment" runat="server" DataSourceID="dtsDepartmentList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Department_ID") %>' OnDataBound="lstDepartment_DropDownCode_DataBound" >
          </asp:DropDownList>
          <asp:Label ID="lblDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please select Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:CustomValidator ID="cvDepartment" runat="server" ErrorMessage="Please select Department"  OnServerValidate="cvDepartment_OnServerValidate" Display="None" ControlToValidate="lstDepartment"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="cvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          
        </td>            
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>      
<%--      <tr>
        <td class="cssLabel"><asp:label ID="lblSubDepartment" runat="server" Text="Sub Department"/></td>
        <td>
          <asp:DropDownList ID="lstSubDepartment" runat="server" DataSourceID="dtsSubDepartmentList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdown" SelectedValue='<%# Bind("SubDepartment_ID") %>' OnDataBound="lstSubDepartment_DropDownCode_DataBound" >
          </asp:DropDownList>
          <asp:Label ID="lblSubDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />

          <asp:RequiredFieldValidator ID="rfvSubDepartment" runat="server" ControlToValidate="lstSubDepartment" ErrorMessage="Please select Sub Department" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSubDepartment" runat="Server" TargetControlID="rfvSubDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>            
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>--%>
      <tr>   
          <td class="cssLabel"><asp:label ID="lblJobTitle" runat="server" Text="Job Title"/></td>
          <td>
            <asp:TextBox ID="txtJobTitle" runat="server" Text='<%# Bind("Job_Title") %>' Width="200px" MaxLength="50" class="cssTextBox"  />          
            <asp:Label ID="lblJobTitleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
           <td class="cssLabel"></td> 
          <td ></td> 
      </tr>           
      <tr>
        <td class="cssLabel"><asp:label ID="lblLocation" runat="server" Text="Location"/></td>
        <td>
          <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocationList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Location_ID") %>' OnDataBound="lstLocation_DropDownCode_DataBound" >
          </asp:DropDownList>
          <asp:Label ID="lblLocationValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:CustomValidator ID="cvLocation" runat="server" ErrorMessage="Please select Location"  OnServerValidate="cvLocation_OnServerValidate" Display="None" ControlToValidate="lstLocation"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation2" runat="Server" TargetControlID="cvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>            
          <td class="cssLabel"></td> 
          <td ></td> 
      </tr>
      <asp:Panel runat="server" ID="pnlDefaultGroup">
      <tr>
        <td class="cssLabel"><asp:label ID="lblDefaultGroup" runat="server" Text="Default Group"/></td>
        <td>
          <asp:DropDownList ID="lstDefaultGroup" runat="server" DataSourceID="dtsTechnicianGroupList"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Group_ID") %>' OnDataBound="lstLocation_DropDownCode_DataBound" >
          </asp:DropDownList>
           <asp:Label ID="lblDefaultGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
         <%-- UserGroup Validation --%>
          <asp:RequiredFieldValidator ID="rfvDefaultGroup" runat="server" ControlToValidate="lstDefaultGroup" ErrorMessage="Please select Default Group" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDefaultGroup" runat="Server" TargetControlID="rfvDefaultGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:CustomValidator ID="cvDefaultGroup" runat="server" ErrorMessage="Please select Default Group"  OnServerValidate="cvDefaultGroup_OnServerValidate" Display="None" ControlToValidate="lstDefaultGroup"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDefaultGroup2" runat="Server" TargetControlID="cvDefaultGroup" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          
        </td>            
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
      </asp:Panel>
      
      <asp:Panel ID="pnlEffectiveDate" runat="server"> 
          <tr>  
            <td class="cssLabel"><asp:label ID="lblEffectiveDate" runat="server" Text="Request Effective Date" /></td>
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
            <td class="cssLabel" colspan="2"><asp:label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible="false"/></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/></td>
          <td>
            <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible="false"/></td> 
          <td >
            <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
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
       <UserDefined:HDPTechnicianGroupBrowse id="ctrHDPTechnicianGroupBrowse" runat="server"/> 
      <asp:Panel ID="pnlTechnicianRole" runat="server" Visible="false">


      <table>
      <tr>
        <td colspan="4" >
      
        <%-- buttons --%>
        <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
        <tr style="height:30px">
          <td style="width:100%; vertical-align:bottom">
            <asp:Label ID="lblTechnicianRole" runat="server" Text="Role" CssClass="cssScreenTitle"/>
            <asp:Label ID="lblTechnicianRoleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
          <td style="text-align:right">
            <asp:Button ID="btnAddNewTechnicianRole" runat="server" Text="Add New" OnClick="btnAddNewTechnicianRole_Click" class="cssButtonDisabled" Enabled="false" />        
          </td>
          <td style="width:100px; text-align:center">      
          </td>
        </tr>
        </table>
        <%-- grid --%>
        <UserDefined:CustomGridview id="gvwTechnicianRoleBrowse" runat="server" 
                        DataSourceID="dtsTechnicianRoleBrowse" 
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="10"
                        DataKeyNames="Role_ID" 
                        AllowSorting="true"
                        EmptyDataText="There is no record found"                                           
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        Width="100%"
                        OnSorting="gvwTechnicianRoleBrowse_Sort"
                        onRowDataBound="gvwTechnicianRoleBrowse_RowDataBound"
                        >            
            <Columns>
              <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Role_ID, System_Code, Source_Table_Type" DataNavigateUrlFormatString="~/HDPTechnicianRoleEntry.aspx?uid={0}&gcd={1}&t={2}&sourceTable={3}" DataTextField="Role_Name" HeaderText="Role Name ▲" ControlStyle-Width="350px" SortExpression="Role_Name" HeaderStyle-HorizontalAlign="Left"/>
              <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Role_ID, System_Code, Source_Table_Type" DataNavigateUrlFormatString="~/HDPTechnicianRoleEntry.aspx?uid={0}&gcd={1}&t={2}&sourceTable={3}" DataTextField="Role_Desc" HeaderText="Role Description" ControlStyle-Width="750px" SortExpression="Role_Desc" HeaderStyle-HorizontalAlign="Left"/>
            </Columns>  
          </UserDefined:CustomGridview>
                     

      </td>
      </tr>    
      </table>
           
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlTechnicianGroup">
        <table>
        <tr>
          <td colspan="4"  >
        
          <%-- buttons --%>
          <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
          <tr style="height:30px">
            <td style="width:100%; vertical-align:bottom">
              <asp:Label ID="lblTechnicianGroup" runat="server" Text="Group" CssClass="cssScreenTitle"/>
              <asp:Label ID="lblTechnicianGroupValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
            </td>
            <td style="text-align:right">
              <asp:Button ID="btnAddNewTechnicianGroup" runat="server" Text="Add New" OnClick="btnAddNewTechnicianGroup_Click" class="cssButtonDisabled" Enabled="false" />        
            </td>
            <td style="width:100px; text-align:center">      
            </td>
          </tr>
          </table>
          <%-- grid --%>
          <UserDefined:CustomGridview id="gvwTechnicianGroupBrowse" runat="server" 
                          DataSourceID="dtsTechnicianGroupBrowse" 
                          CellPadding="4"  
                          PagerSettings-Position="Top"                   
                          GridLines="Both" 
                          AllowPaging="True" 
                          PageSize="10"
                          DataKeyNames="Group_ID" 
                          AllowSorting="true"
                          EmptyDataText="There is no record found"                                           
                          AutoGenerateColumns="false"                                                                                 
                          CssClass="cssGridView" 
                          HeaderStyle-CssClass="cssGridViewHeader" 
                          RowStyle-CssClass="cssGridViewRow"
                          AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                          PagerStyle-CssClass="cssGridPager"
                          EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                          Width="100%"
                          OnSorting="gvwTechnicianGroupBrowse_Sort"
                          onRowDataBound="gvwTechnicianGroupBrowse_RowDataBound"
                          >            
              <Columns>
                <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Group_ID, System_Code, Source_Table_Type" DataNavigateUrlFormatString="~/HDPTechnicianGroupEntry.aspx?uid={0}&gcd={1}&t={2}&sourceTable={3}" DataTextField="Group_Name" HeaderText="Group Name ▲" ControlStyle-Width="350px" SortExpression="Group_Name" HeaderStyle-HorizontalAlign="Left"/>
                <asp:HyperLinkField Target="_self" DataNavigateUrlFields="User_ID, Group_ID, System_Code, Source_Table_Type" DataNavigateUrlFormatString="~/HDPTechnicianGroupEntry.aspx?uid={0}&gcd={1}&t={2}&sourceTable={3}" DataTextField="Group_Desc" HeaderText="Group Description" ControlStyle-Width="750px" SortExpression="Group_Desc" HeaderStyle-HorizontalAlign="Left"/>
              </Columns>  
            </UserDefined:CustomGridview>


    

        </td>
        </tr>    
        </table>
      </asp:Panel>           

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
          <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"        class="cssButton"    CommandArgument="View"         OnClick="btnLockModeUser_Click" CausesValidation="false"/>
          <asp:Button ID="btnSaveUser"      runat="server"                           Text="Save"          class="cssButtonMid"     OnClick="btnSaveUser_Click" />
          <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update"    Text="Save & New"    class="cssButtonMid"           CommandArgument="SaveNew"/>
          <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"           class="cssButton"                                   OnClick="btnSubmit_Click" />     
          <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"  class="cssButtonMid" OnClick="btnDeleteUser_Click"                                  CausesValidation="false"/>      
          <asp:Button ID="btnAcknowledge"   runat="server" Style="display: none"  Text="Acknowledge"      class="cssButtonMid"                                OnClick="btnAcknowledge_Click" CausesValidation="false"/>     
          <asp:Button ID="btnAddNewUser"    runat="server" Style="display: none"  Text="Add New"          class="cssButton"                                   OnClick="btnAddNewUser_Click" CausesValidation="false"/>
          <asp:Button ID="btnCopyProfile"   runat="server"  Style="display: none" Text="Copy Profile"     class="cssButtonMid"                                OnClick="btnCopyProfile_Click"/>
          <asp:Button ID="btnReactivateUser" runat="server"                       Text="Reactivate User"  class="cssButtonMid"                                OnClick="btnReactivateUser_Click" CausesValidation="false"/>
          <asp:Button ID="btnResetPassword" runat="server"                        Text="Reset Password"   class="cssButtonMid"                                OnClick="btnResetPassword_Click" CausesValidation="false"/>
          <asp:Button ID="btnAuditUser"     runat="server" Style="display: none"  Text="Audit"            class="cssButton"                                   OnClick="btnAuditUser_Click"/>
          <asp:Button ID="btnPrintUser"     runat="server"                        Text="Print"            class="cssButtonMid"                                   OnClick="btnPrintUser_Click"/>
          <asp:Button ID="btnHelp"          runat="server"                        Text="Help"           class="cssButton" CausesValidation="False" OnClick="btnHelp_Click" />
          <asp:Button ID="btnCloseUser"     runat="server" CommandName="Cancel"   Text="Close"            class="cssButton"                                   OnClick="btnCloseUser_Click" CausesValidation="False"  />
   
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
              <asp:Button ID="btnDeleteUserOK"     runat="server" Text="OK"     class="cssButtonMid" CausesValidation="false" />
              <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid" CausesValidation="false"/>
            </div>
          </asp:Panel>  
          
          <!-- Reactivate user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmReactivate" runat="server" TargetControlID="btnReactivateUser" DisplayModalPopupID="mpeReactivateUser"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeReactivateUser"  runat="server" TargetControlID="btnReactivateUser" PopupControlID="pnlReactivateUser" OkControlID="btnReactivateUserOK" CancelControlID="btnReactivateUserCancel" BackgroundCssClass="cssPopupModalBackground" />
            
          
          <asp:Panel ID="pnlReactivateUser" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgReactivateUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblReactivateUserTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litReactivateUserConfirmation" Text="Do you want to reactivate this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnReactivateUserOK"     runat="server" Text="Reactivate" class="cssButtonMid" CausesValidation="false"/>
              <asp:Button ID="btnReactivateUserCancel" runat="server" Text="Cancel" class="cssButtonMid" />
            </div>
          </asp:Panel>              
          
          
          <!-- Reset password popup confirmation -->
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmResetPassword" runat="server" TargetControlID="btnResetPassword" DisplayModalPopupID="mpeResetPassword"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeResetPassword"  runat="server" TargetControlID="btnResetPassword" PopupControlID="pnlResetPassword" OkControlID="btnResetPasswordOK" CancelControlID="btnResetPasswordCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlResetPassword" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgResetPasswordIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblResetPasswordTitle" Text="Confirmation" /></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litResetPasswordConfirmation" Text="Do you want to reset password for this user?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnResetPasswordOK"     runat="server" Text="OK"     class="cssButton" CausesValidation="false"/>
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
              <td><asp:Label runat="server" ID="lblResetPasswordDoneTitle" Text="Information"/></td>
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
              <asp:Button ID="btnResetDoneOK" runat="server" Text="OK" class="cssButton" CausesValidation="false"/>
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

</asp:Content>


