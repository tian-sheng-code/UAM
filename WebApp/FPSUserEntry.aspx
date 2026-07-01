<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="FPSUserEntry.aspx.vb" Inherits="FPSUserEntry" ValidateRequest="false"  %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUser" runat="server" DataObjectTypeName="FPS" TypeName="FPSManager"
       SelectMethod="GetUser"
       InsertMethod="InsertUpdateUser" 
       UpdateMethod="InsertUpdateUser" 
       DeleteMethod="DeleteUser">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTableType"  QueryStringField="sourceTable"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsCopyUserList" runat="server" SelectMethod="GetUserListByReportingTo" TypeName="FPSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrRequesterID" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsApprovalStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSAPPROVALSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsAccessType" runat="server" SelectMethod="GetAccessType" TypeName="FPSManager">
    <SelectParameters>
        <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsUserListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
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
        <td width="200px" class="cssLabel" ><asp:label width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
        <td width="450px">
         <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged"/>
         <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory"  />
         <UserDefined:GridPopup ID ="gppUser"
            Popup_URL = "popup_pages/EmployeeList.aspx"
            Popup_WindowName = "UserWindow"
            Popup_Width = "790px"
            Popup_Height = "485px"
            Popup_Left = "100px"
            Popup_Top = "100px"
            Parameter_Value1 = "iFUND"
            Button_CSS = "cssButtonPopUp"
            AutoPostBack = "True"    
            TargetControlID = "ctl00_cphBody_frmUser_txtSelectedUserID"  
            runat = "server" />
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
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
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
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false"> 
       <tr>  
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" Enabled="false"  DataSourceID="dtsUserListStatus"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status_User") %>'/>
        </td>
         <td class="cssLabel"></td>
        <td>
          </td> 
      </tr>  
          </asp:Panel>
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
          <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" AutoPostBack="true" OnTextChanged="txtDepartment_OnTextChanged" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

          <asp:CustomValidator ID="cvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please do not create [Admin/Limited Admin] Department" Display="None"  OnServerValidate="cvDepartment_OnServerValidate" Enabled="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="cvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
 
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
    
     <asp:Panel ID="pnlSystemSetup" runat="server">
      
      <tr>  
        <td class="cssLabel"><asp:label ID="lblVessel" runat="server" Text="Vessel"/></td>
        <td>
          <asp:DropDownList ID="lstVessel" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Vessel") %>'/>
        </td>
         <td class="cssLabel"><asp:label  width="200px" ID="lblOutstandingPayableReport" runat="server" Text="Outstanding Payable Report"/></td>
        <td>
          <asp:DropDownList ID="lstOutstandingPayableReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Payable_Report") %>'/>
        </td> 
      </tr>  
          
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentSupplier" runat="server" Text="Shipment Supplier"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentSupplier" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Supplier") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblICOFPositionReport" runat="server" Text="ICOF PositionReport"/></td>
        <td>
          <asp:DropDownList ID="lstICOFPositionReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ICOF_Position_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentImportExport" runat="server" Text="Shipment Import/Export"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentImportExport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Import_Export") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblLoanPositionReport" runat="server" Text="Loan Position Report"/></td>
        <td>
          <asp:DropDownList ID="lstLoanPositionReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Loan_Position_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblProvisionalInvoice" runat="server" Text="Provisional Invoice"/></td>
        <td>
          <asp:DropDownList ID="lstProvisionalInvoice" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Provisional_Invoice") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblMonthlyShipmentPL" runat="server" Text="Monthly Shipment P/L"/></td>
        <td>
          <asp:DropDownList ID="lstMonthlyShipmentPL" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Shipment_PL") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblFinalInvoice" runat="server" Text="Final Invoice"/></td>
        <td>
          <asp:DropDownList ID="lstFinalInvoice" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Final_Invoice") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblDailyTransactionReport" runat="server" Text="Daily Transaction Report"/></td>
        <td>
          <asp:DropDownList ID="lstDailyTransactionReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Daily_Transaction_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblTRDetails" runat="server" Text="TR Details"/></td>
        <td>
          <asp:DropDownList ID="lstTRDetails" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Details") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblPurchasesReport" runat="server" Text="Purchases Report"/></td>
        <td>
          <asp:DropDownList ID="lstPurchasesReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Purchases_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblTRRedemption" runat="server" Text="TR Redemption"/></td>
        <td>
          <asp:DropDownList ID="lstTRRedemption" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Redemption") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblMonthlyExportReport" runat="server" Text="Monthly Export Report"/></td>
        <td>
          <asp:DropDownList ID="lstMonthlyExportReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Export_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblExportSettlement" runat="server" Text="Export Settlement"/></td>
        <td>
          <asp:DropDownList ID="lstExportSettlement" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Export_Settlement") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblLCNegoBankReport" runat="server" Text="LC/Nego Bank Report"/></td>
        <td>
          <asp:DropDownList ID="lstLCNegoBankReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("LC_Nego_Bank_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblBrokerSettlement" runat="server" Text="Broker Settlement"/></td>
        <td>
          <asp:DropDownList ID="lstBrokerSettlement" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Broker_Settlement") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblExternal" runat="server" Text="External"/></td>
        <td>
          <asp:DropDownList ID="lstExternal" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Gold_Hill") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblReverseTR" runat="server" Text="Reverse TR"/></td>
        <td>
          <asp:DropDownList ID="lstReverseTR" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Reverse_TR") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblClaimBillEdit" runat="server" Text="Claim Bill Edit"/></td>
        <td>
          <asp:DropDownList ID="lstClaimBillEdit" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Edit") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel">
          <asp:label ID="lblBankMaster" runat="server" Text="Bank Master" style="display:none"/>
          <asp:label ID="lblUserAccount" runat="server" Text="User Account"/>
        </td>
        <td>
          <asp:DropDownList ID="lstBankMaster" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Bank_Master") %>' style="display:none"/>
          <asp:DropDownList ID="lstUserAccount" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Account") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblClaimBillVerify" runat="server" Text="Claim Bill Verify"/></td>
        <td>
          <asp:DropDownList ID="lstClaimBillVerify" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Verify") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentSchedule" runat="server" Text="Shipment Schedule"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentSchedule" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblBudgetedFreightReport" runat="server" Text="Budgeted Freight Report"/></td>
        <td>
          <asp:DropDownList ID="lstBudgetedFreightReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Budgeted_Freight_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentSchedule3Columns" runat="server" Text="Shipment Schedule (3 Columns)"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentSchedule3Columns" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule_3_Columns") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblInsuranceReport" runat="server" Text="Insurance Report"/></td>
        <td>
          <asp:DropDownList ID="lstInsuranceReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Insurance_Report") %>'/>
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblOutstandingReceivableReport" runat="server" Text="Outstanding Receivable Report"/></td>
        <td>
          <asp:DropDownList ID="lstOutstandingReceivableReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Receivable_Report") %>'/>
        </td>
         <td class="cssLabel"><asp:label ID="lblShortWeightClaimReport" runat="server" Text="Short Weight Claim Report"/></td>
        <td>
          <asp:DropDownList ID="lstShortWeightClaimReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Short_Weight_Claim_Report") %>'/>
        </td> 
      </tr>  
      </asp:Panel> 
      <asp:Panel ID="pnlAdditionalField" runat="server">   
        <tr>  
         <td class="cssLabel"><asp:label ID="lblSIKOFReceipt" runat="server" Text="SIKOF Receipt"/></td>
          <td>
            <asp:DropDownList ID="lstSIKOFReceipt" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("SIKOF_Receipt") %>'/>
          </td>
           <td class="cssLabel"><asp:label ID="lblImportSupplier" runat="server" Text="Import Supplier"/></td>
          <td>
            <asp:DropDownList ID="lstImportSupplier" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Import_Supplier") %>'/>
          </td> 
         
        </tr>
        <tr>  
         <td class="cssLabel"><asp:label ID="lblMasterData" runat="server" Text="Master Data"/></td>
          <td>
            <asp:DropDownList ID="lstMasterData" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Master_Data") %>'/>
          </td>
           <td></td>
           <td></td>
        </tr>
      </asp:Panel>
      
      </table>      

      <div  class="buttons" >
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnSaveUser"        runat="server"                        CommandName="Insert"  Text="Save"       class="cssButtonMid" />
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

      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" Visible="false"  /><br><br>
      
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
          <td width="200px" class="cssLabel" ><asp:label width="200px" ID="lblUserID" runat="server" Text="User ID"/></td>
          <td width="450px">
            <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("User_ID") %>' Width="100px" MaxLength="12" ReadOnly="true" class="cssTextBoxReadOnly"  />
          </td>
          <td width="250px" class="cssLabel"></td> 
          <td></td> 
        </tr>
        <tr>
        <td class="cssLabel"><asp:label ID="lblUserName" runat="server" Text="User Name"/></td>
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
      <tr>   
        <td class="cssLabel"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"/></td>
        <td>
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true" />          
          <asp:Label ID="lblEmployeeIDValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
      </tr>           
      <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td>
          <asp:TextBox ID="txtDepartment" runat="server" Text='<%# Bind("Department") %>' Width="400px" MaxLength="50" class="cssTextBoxMandatory" AutoPostBack="true" OnTextChanged="txtDepartment_OnTextChanged"/>
          <asp:Label ID="lblDepartmentValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          <%-- User Name Validation --%>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please enter Department information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          
          <asp:CustomValidator ID="cvDepartment" runat="server" ControlToValidate="txtDepartment" ErrorMessage="Please do not create [Admin/Limited Admin] Department" Display="None"  OnServerValidate="cvDepartment_OnServerValidate" Enabled="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment2" runat="Server" TargetControlID="cvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
        <td class="cssLabel"></td> 
        <td ></td> 
      </tr>
        <asp:Panel ID="pnlUserStatus" runat ="server" Visible="false">
      <tr>  
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" Enabled="false"  DataSourceID="dtsUserListStatus"  DataTextField="Description" DataValueField="Code" Width="204px" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status_User") %>'/>
          <asp:Label ID="lblStatusValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"></td>
        <td>
          </td> 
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
  
     <asp:Panel ID="pnlSystemSetup" runat="server">
      
      <tr>  
        <td class="cssLabel"><asp:label ID="lblVessel" runat="server" Text="Vessel"/></td>
        <td>
          <asp:DropDownList ID="lstVessel" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Vessel") %>'/>
          <asp:Label ID="lblVesselValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label  width="200px" ID="lblOutstandingPayableReport" runat="server" Text="Outstanding Payable Report"/></td>
        <td>
          <asp:DropDownList ID="lstOutstandingPayableReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Payable_Report") %>'/>
          <asp:Label ID="lblOutstandingPayableReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>  
          
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentSupplier" runat="server" Text="Shipment Supplier"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentSupplier" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Supplier") %>'/>
          <asp:Label ID="lblShipmentSupplierValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblICOFPositionReport" runat="server" Text="ICOF PositionReport"/></td>
        <td>
          <asp:DropDownList ID="lstICOFPositionReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ICOF_Position_Report") %>'/>
          <asp:Label ID="lblICOFPositionReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentImportExport" runat="server" Text="Shipment Import/Export"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentImportExport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Import_Export") %>'/>
          <asp:Label ID="lblShipmentImportExportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblLoanPositionReport" runat="server" Text="Loan Position Report"/></td>
        <td>
          <asp:DropDownList ID="lstLoanPositionReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Loan_Position_Report") %>'/>
          <asp:Label ID="lblLoanPositionReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblProvisionalInvoice" runat="server" Text="Provisional Invoice"/></td>
        <td>
          <asp:DropDownList ID="lstProvisionalInvoice" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Provisional_Invoice") %>'/>
          <asp:Label ID="lblProvisionalInvoiceValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblMonthlyShipmentPL" runat="server" Text="Monthly Shipment P/L"/></td>
        <td>
          <asp:DropDownList ID="lstMonthlyShipmentPL" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Shipment_PL") %>'/>
          <asp:Label ID="lblMonthlyShipmentPLValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblFinalInvoice" runat="server" Text="Final Invoice"/></td>
        <td>
          <asp:DropDownList ID="lstFinalInvoice" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Final_Invoice") %>'/>
          <asp:Label ID="lblFinalInvoiceValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblDailyTransactionReport" runat="server" Text="Daily Transaction Report"/></td>
        <td>
          <asp:DropDownList ID="lstDailyTransactionReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Daily_Transaction_Report") %>'/>
          <asp:Label ID="lblDailyTransactionReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblTRDetails" runat="server" Text="TR Details"/></td>
        <td>
          <asp:DropDownList ID="lstTRDetails" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Details") %>'/>
          <asp:Label ID="lblTRDetailsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblPurchasesReport" runat="server" Text="Purchases Report"/></td>
        <td>
          <asp:DropDownList ID="lstPurchasesReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Purchases_Report") %>'/>
          <asp:Label ID="lblPurchasesReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblTRRedemption" runat="server" Text="TR Redemption"/></td>
        <td>
          <asp:DropDownList ID="lstTRRedemption" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("TR_Redemption") %>'/>
          <asp:Label ID="lblTRRedemptionValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblMonthlyExportReport" runat="server" Text="Monthly Export Report"/></td>
        <td>
          <asp:DropDownList ID="lstMonthlyExportReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Monthly_Export_Report") %>'/>
          <asp:Label ID="lblMonthlyExportReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblExportSettlement" runat="server" Text="Export Settlement"/></td>
        <td>
          <asp:DropDownList ID="lstExportSettlement" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Export_Settlement") %>'/>
          <asp:Label ID="lblExportSettlementValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblLCNegoBankReport" runat="server" Text="LC/Nego Bank Report"/></td>
        <td>
          <asp:DropDownList ID="lstLCNegoBankReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("LC_Nego_Bank_Report") %>'/>
          <asp:Label ID="lblLCNegoBankReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblBrokerSettlement" runat="server" Text="Broker Settlement"/></td>
        <td>
          <asp:DropDownList ID="lstBrokerSettlement" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Broker_Settlement") %>'/>
          <asp:Label ID="lblBrokerSettlementValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblExternal" runat="server" Text="External"/></td>
        <td>
          <asp:DropDownList ID="lstExternal" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Gold_Hill") %>'/>
          <asp:Label ID="lblExternalValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblReverseTR" runat="server" Text="Reverse TR"/></td>
        <td>
          <asp:DropDownList ID="lstReverseTR" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Reverse_TR") %>'/>
          <asp:Label ID="lblReverseTRValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblClaimBillEdit" runat="server" Text="Claim Bill Edit"/></td>
        <td>
          <asp:DropDownList ID="lstClaimBillEdit" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Edit") %>'/>
          <asp:Label ID="lblClaimBillEditValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel">
          <asp:label ID="lblBankMaster" runat="server" Text="Bank Master" style="display:none"/>
          <asp:label ID="lblUserAccount" runat="server" Text="User Account"/>
        </td>
        <td>
          <asp:DropDownList ID="lstBankMaster" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Bank_Master") %>' style="display:none"/>
          <asp:Label ID="lblBankMasterValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" style="display:none"/>
          <asp:DropDownList ID="lstUserAccount" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("User_Account") %>'/>
          <asp:Label ID="lblUserAccountValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblClaimBillVerify" runat="server" Text="Claim Bill Verify"/></td>
        <td>
          <asp:DropDownList ID="lstClaimBillVerify" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Claim_Bill_Verify") %>'/>
          <asp:Label ID="lblClaimBillVerifyValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentSchedule" runat="server" Text="Shipment Schedule"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentSchedule" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule") %>'/>
          <asp:Label ID="lblShipmentScheduleValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblBudgetedFreightReport" runat="server" Text="Budgeted Freight Report"/></td>
        <td>
          <asp:DropDownList ID="lstBudgetedFreightReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Budgeted_Freight_Report") %>'/>
          <asp:Label ID="lblBudgetedFreightReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblShipmentSchedule3Columns" runat="server" Text="Shipment Schedule (3 Columns)"/></td>
        <td>
          <asp:DropDownList ID="lstShipmentSchedule3Columns" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Shipment_Schedule_3_Columns") %>'/>
          <asp:Label ID="lblShipmentSchedule3ColumnsValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblInsuranceReport" runat="server" Text="Insurance Report"/></td>
        <td>
          <asp:DropDownList ID="lstInsuranceReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Insurance_Report") %>'/>
          <asp:Label ID="lblInsuranceReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
       <tr>  
        <td class="cssLabel"><asp:label ID="lblOutstandingReceivableReport" runat="server" Text="Outstanding Receivable Report"/></td>
        <td>
          <asp:DropDownList ID="lstOutstandingReceivableReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Outstanding_Receivable_Report") %>'/>
          <asp:Label ID="lblOutstandingReceivableReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>
         <td class="cssLabel"><asp:label ID="lblShortWeightClaimReport" runat="server" Text="Short Weight Claim Report"/></td>
        <td>
          <asp:DropDownList ID="lstShortWeightClaimReport" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Short_Weight_Claim_Report") %>'/>
          <asp:Label ID="lblShortWeightClaimReportValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      </tr>      
     </asp:Panel>
     <asp:Panel ID="pnlAdditionalField" runat="server">
      <tr>  
         <td class="cssLabel"><asp:label ID="lblSIKOFReceipt" runat="server" Text="SIKOF Receipt"/></td>
        <td>
          <asp:DropDownList ID="lstSIKOFReceipt" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("SIKOF_Receipt") %>'/>
          <asp:Label ID="lblSIKOFReceiptValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td>   
         <td class="cssLabel"><asp:label ID="lblImportSupplier" runat="server" Text="Import Supplier"/></td>
        <td>
          <asp:DropDownList ID="lstImportSupplier" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Import_Supplier") %>'/>
          <asp:Label ID="lblImportSupplierValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
        </td> 
      
      </tr>   
     <tr>  
         <td class="cssLabel"><asp:label ID="lblMasterData" runat="server" Text="Master Data"/></td>
          <td>
            <asp:DropDownList ID="lstMasterData" runat="server" DataSourceID="dtsAccessType"  DataTextField="Type" DataValueField="AccessID" Width="204px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Master_Data") %>'/>
            <asp:Label ID="lblMasterDataValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
          </td>
           <td></td>
           <td></td>
        </tr>
      </asp:Panel>  
       
       <tbody style="display:none">
     <asp:Panel ID="pnlApproval" runat="server" style="display:none" >
         <tr>
            <td class="cssLabel"><asp:label ID="lblApprovalInformation" runat="server" Text="Approval Information" Font-Bold="true"/></td>
            <td></td>
            <td class="cssLabel" colspan="2"><asp:label ID="lblMasterApprovalSettings" runat="server" Text="Master Approval Settings" Font-Bold="true" Visible="false" /></td>
         </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblApprovalRequesterBy" runat="server" Text="Request By"/></td>
          <td>
            <asp:TextBox ID="txtApprovalRequesterBy" runat="server" Text='<%# Bind("Requester_ByName") %>' Width="400px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true" />
          </td>
          <td class="cssLabel"><asp:label ID="lblApprovalCondition" Width="220px" runat="server" Text="Approval Condition" Visible="false"/></td> 
          <td >
            <asp:TextBox ID="txtApprovalCondition" runat="server" Width="200px" MaxLength="60" class="cssTextBoxReadOnly" ReadOnly="true"  Visible="false" />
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
 
                         
      <div  class="buttons" >
    
        <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>
          <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/>
          <asp:Button ID="btnLockModeUser"  runat="server"                        Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeUser_Click"/>
          <asp:Button ID="btnSaveUser"      runat="server"                        CommandName="Update" Text="Save"            class="cssButtonMid"     />
          <asp:Button ID="btnSaveNewUser"   runat="server" Style="display: none"  CommandName="Update" Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew"/>
          <asp:Button ID="btnSubmit"        runat="server"                        Text="Submit"        class="cssButton"                               OnClick="btnSubmit_Click" />     
          <asp:Button ID="btnDeleteUser"    runat="server"                        Text="Deactivate User"         class="cssButtonMid" OnClick="btnDeleteUser_Click"/>      
          <asp:Button ID="btnAcknowledge"   runat="server"  Style="display: none" Text="Acknowledge"   class="cssButtonMid"                               OnClick="btnAcknowledge_Click" />     
          <asp:Button ID="btnAddNewUser"    runat="server"  Style="display: none" Text="Add New"        class="cssButton"                               OnClick="btnAddNewUser_Click" />
          <asp:Button ID="btnCopyProfile"   runat="server"  Style="display: none" Text="Copy Profile"   class="cssButtonMid"                            OnClick="btnCopyProfile_Click"/>
          <asp:Button ID="btnReactivateUser" runat="server"                      Text="Reactivate User" class="cssButtonMid"                            OnClick="btnReactivateUser_Click"/>
          <asp:Button ID="btnResetPassword" runat="server"                        Text="Reset Password" class="cssButtonMid"                            OnClick="btnResetPassword_Click"/>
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
              <asp:Button ID="btnDeleteUserOK"     runat="server" Text="OK" class="cssButtonMid" />
              <asp:Button ID="btnDeleteUserCancel" runat="server" Text="Cancel" class="cssButtonMid" />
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
              <asp:Button ID="btnReactivateUserOK"     runat="server" Text="Reactivate" class="cssButtonMid" />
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
              <td><asp:Label runat="server" ID="lblResetPasswordTitle" Text="Confirmation"/></td>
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

</asp:Content>

