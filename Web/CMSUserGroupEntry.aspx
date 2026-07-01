<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="CMSUserGroupEntry.aspx.vb" Inherits="CMSUserGroupEntry" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUserGroup" runat="server" DataObjectTypeName="CMS" TypeName="CMSManager"
       SelectMethod="GetUserGroup"
       InsertMethod="InsertUpdateUserGroup" 
       UpdateMethod="InsertUpdateUserGroup" 
       >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserGroupID"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmUserGroup" runat="server" DataSourceID="dtsUserGroup">

    <%-- insert item template --%>
    <InsertItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />  
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />
      
      <table>
      
        <tr>
          <td class="cssLabel" ><asp:label width="180px" ID="lblUserGroupID" runat="server" Text="User ID"/></td>
          <td width="450px" >
            <asp:TextBox ID="txtUserGroupID" runat="server" Text='<%# Bind("User_Group_ID") %>' Width="100px" MaxLength="20" class="cssTextBoxMandatory"  />
            <%-- User ID Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserGroupID" runat="server" ControlToValidate="txtUserGroupID" ErrorMessage="Please enter User Group ID information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroupID1" runat="Server" TargetControlID="rfvUserGroupID" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblUserGroupName" runat="server" Text="User Name"/></td>
          <td>
            <asp:TextBox ID="txtUserGroupName" runat="server" Text='<%# Bind("User_Group_Name") %>' Width="400px" MaxLength="200" class="cssTextBoxMandatory" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserGroupName" runat="server" ControlToValidate="txtUserGroupName" ErrorMessage="Please enter User Group Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroupName" runat="Server" TargetControlID="rfvUserGroupName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblDeleted" runat="server" Text="Deleted"/></td>
          <td>
            <asp:CheckBox Height="22px" ID="chkDeleted" runat="server" Text="" Enabled="false" Checked='<%# Bind("Deleted") %>'  />
          </td>
          <td></td> 
          <td ></td> 
        </tr>
      
      </table>  
      
       <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaster" runat="server" Text="Master"  Font-Bold="true" Checked='<%# Bind("Menu_Master") %>' OnCheckedChanged="chkMaster_CheckedChanged" AutoPostBack="true" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlMaster" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkBasis" runat="server" Text="Basis" Checked='<%# Bind("Form_Basis") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkBudget" runat="server" Text="Budget" Checked='<%# Bind("Form_Budget") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkBusinessPartner" runat="server" Text="Business Partner" Checked='<%# Bind("Form_Business_Partner") %>'  />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkContractTerms" runat="server" Text="Contract Terms" Checked='<%# Bind("Form_Contract_Terms") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCountry" runat="server" Text="Country" Checked='<%# Bind("Form_Country") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCurrency" runat="server" Text="Currency" Checked='<%# Bind("Form_Currency") %>'  />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPaymentTerms" runat="server" Text="Payment Terms" Checked='<%# Bind("Form_Payment_Terms") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPort" runat="server" Text="Port" Checked='<%# Bind("Form_Port") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProduct" runat="server" Text="Product" Checked='<%# Bind("Form_Product") %>'  />
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTradeOffice" runat="server" Text="Trade Office" Checked='<%# Bind("Form_Trade_Office") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTrader" runat="server" Text="Trader" Checked='<%# Bind("Form_Trader") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkVessel" runat="server" Text="Vessel" Checked='<%# Bind("Form_Vessel") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkWeightQuality" runat="server" Text="Weight Quality" Checked='<%# Bind("Form_Weight_Quality") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkExchangeRate" runat="server" Text="Exchange Rate" Checked='<%# Bind("Form_Exchange_Rate") %>'  />
            </td>
            <td></td>
            
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaintenance" runat="server" Text="Maintenance"  Font-Bold="true" Checked='<%# Bind("Menu_Maintenance") %>' OnCheckedChanged="chkMaintenance_CheckedChanged" AutoPostBack="true" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlMaintenance" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkTradeReportEnquiry" runat="server" Text="Trade Report Enquiry" Checked='<%# Bind("Form_Trade_Report_Enquiry") %>' OnCheckedChanged="chkTradeReportEnquiry_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkTradeReport" runat="server" Text="Trade Report" Checked='<%# Bind("Form_Trade_Report") %>' OnCheckedChanged="chkTradeReport_CheckedChanged"  AutoPostBack="true"/>
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkVesselRegister" runat="server" Text="Vessel Register" Checked='<%# Bind("Form_Vessel_Register") %>' OnCheckedChanged="chkVesselRegister_CheckedChanged" AutoPostBack="true"/>
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkFOREX" runat="server" Text="FOREX" Checked='<%# Bind("Form_Forex") %>' OnCheckedChanged="chkFOREX_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblTradeReportAccessMode" Text="Trade Report Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateTR" runat="server" Text="Create/Update TR" Checked='<%# Bind("Function_Create_Update_TR") %>' OnCheckedChanged="chkCreateUpdateTR_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmTR" runat="server" Text="Confirm TR" Checked='<%# Bind("Function_Confirm_TR") %>' OnCheckedChanged="chkConfirmTR_CheckedChanged" AutoPostBack="true"/>
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCopyTR" runat="server" Text="Copy TR" Checked='<%# Bind("Function_Copy_TR") %>' OnCheckedChanged="chkCopyTR_CheckedChanged" AutoPostBack="true"/>
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDefaultTR" runat="server" Text="Default TR" Checked='<%# Bind("Function_Default_TR") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteTR" runat="server" Text="Delete TR" Checked='<%# Bind("Function_Delete_TR") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkSplitTR" runat="server" Text="Split TR" Checked='<%# Bind("Function_Split_TR") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAccessTROnly" runat="server" Text="Access TR Only" Checked='<%# Bind("Function_Access_TR_Only") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateTCPC" runat="server" Text="Create/Update TC/PC" Checked='<%# Bind("Function_Create_Update_TCPC") %>' OnCheckedChanged="chkCreateUpdateTCPC_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCopyPC" runat="server" Text="Copy PC" Checked='<%# Bind("Function_Copy_PC") %>' OnCheckedChanged="chkCopyPC_CheckedChanged" AutoPostBack="true"/>
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteTCPC" runat="server" Text="Delete TC/PC" Checked='<%# Bind("Function_Delete_TCPC") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDefaultTCPC" runat="server" Text="Default TC/PC" Checked='<%# Bind("Function_Default_TCPC") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkSplitTCPC" runat="server" Text="Split TC/PC" Checked='<%# Bind("Function_Split_TCPC") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkGenerateDraftTC" runat="server" Text="Generate Draft PC" Checked='<%# Bind("Function_Generate_Draft_TC") %>' OnCheckedChanged="chkGenerateDraftTC_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkDraftTC" runat="server" Text="Link/Unlink Draft PC" Checked='<%# Bind("Function_Link_Unlink_Draft_TC") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkTRTCPC" runat="server" Text="Link/Unlink Confirmed TR/TC/PC" Checked='<%# Bind("Function_Link_Unlink_TR_TCPC") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateGoldenRulesPrice" runat="server" Text="Update 5 Golden Rules, Supplier & Price" Checked='<%# Bind("Function_Update_Golden_Rules_Price") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkMatchUnmatchedQty" runat="server" Text="Matching Sales & Purchase with Unmatched Qty" Checked='<%# Bind("Function_Match_Unmatched_Qty") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTRAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_TR_Audit") %>'  />
            </td>
         
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblVesselRegisterAccessMode" Text="Vessel Register Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
          
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkVRAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_VR_Audit") %>'  />
            </td>
            <td></td>
            <td></td>
          
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblForexAccessMode" Text="Forex Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
         
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateTRFOREX" runat="server" Text="Update TR FOREX" Checked='<%# Bind("Function_Update_TR_Forex") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAddRemoveTRFOREX" runat="server" Text="Add/Remove TR to/from Draft/Incomplete FOREX" Checked='<%# Bind("Function_Add_Remove_TR_Forex") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkAddRemoveTRFOREXConfirmed" runat="server" Text="Add/Remove TR to/from Confirmed FOREX" Checked='<%# Bind("Function_Add_Remove_TR_Forex_Confirmed") %>'  />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkUnlockTRFOREX" runat="server" Text="Unlock TR from FOREX" Checked='<%# Bind("Function_Unlock_TR_Forex") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmTRFOREX" runat="server" Text="Confirm TR FOREX" Checked='<%# Bind("Function_Confirm_TR_Forex") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmFX" runat="server" Text="Confirm FX Trades Done With Bank" Checked='<%# Bind("Function_Confirm_FX") %>'  />
            </td>
             
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteFOREX" runat="server" Text="Delete FOREX" Checked='<%# Bind("Function_Delete_Forex") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCreateFOREXFX" runat="server" Text="Create FOREX and FX Trade Done" Checked='<%# Bind("Function_Create_Forex_FX") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateFX" runat="server" Text="Update FX Trades Done With Bank" Checked='<%# Bind("Function_Update_FX") %>'  />
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteFX" runat="server" Text="Delete FX Trades Done With Bank" Checked='<%# Bind("Function_Delete_FX") %>'  />
            </td>
            <td></td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkTools" runat="server" Text="Tools"  Font-Bold="true" Checked='<%# Bind("Menu_Tools") %>' OnCheckedChanged="chkTools_CheckedChanged" AutoPostBack="true"/>
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlTools" runat="server">
          <tr>
              <td width="15px"> &nbsp;</td>
              <td  width="380px">
                <asp:CheckBox Height="22px" ID="chkBLUpdating" runat="server" Text="B/L Updating" Checked='<%# Bind("Form_BL_Updating") %>'  />
              </td>
              <td width="380px">
                <asp:CheckBox Height="22px" ID="chkDeclareTCPC" runat="server" Text="Declare Trade Confirmation / Purchase Contract" Checked='<%# Bind("Form_Declare_TCPC") %>' OnCheckedChanged="chkDeclareTCPC_CheckedChanged" AutoPostBack="true" />
              </td>
              <td width="380px"></td>
    
            </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkReport" runat="server" Text="Report"  Font-Bold="true" Checked='<%# Bind("Menu_Reports") %>' OnCheckedChanged="chkReport_CheckedChanged" AutoPostBack="true"/>
          </td>
        </tr>
      </table>
      <table>
      <asp:Panel ID="pnlReport" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkTRReport" runat="server" Text="TR" Checked='<%# Bind("Form_TR_Report") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkTCPCReport" runat="server" Text="TC/PC" Checked='<%# Bind("Form_TCPC_Report") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkShipmentScheduleReport" runat="server" Text="Shipment Schedule (Export to FPS)" Checked='<%# Bind("Form_Shipment_Schedule_Report") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkContractListing" runat="server" Text="Contract Listing" Checked='<%# Bind("Form_Contract_Listing") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAuditReport" runat="server" Text="Audit Report" Checked='<%# Bind("Form_Audit_Report") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkOSFOREXTrade" runat="server" Text="Outstanding TRs Not Link to FOREX Trade" Checked='<%# Bind("Form_OSFOREX_Trade") %>'  />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkThirdPartyPurchaseReport" runat="server" Text="Third Party Purchase Report" Checked='<%# Bind("Form_Third_Party_Purchase_Report") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTradeConcludedICOFSG" runat="server" Text="Trade Concluded For ICOF SG" Checked='<%# Bind("Form_Trade_Concluded_ICOF_SG") %>'  />
            </td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkSetup" runat="server" Text="Setup"  Font-Bold="true" Checked='<%# Bind("Menu_Setup") %>' OnCheckedChanged="chkSetup_CheckedChanged" AutoPostBack="true"/>
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlSetup" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkDefaultValueSetup" runat="server" Text="Default Value Setup" Checked='<%# Bind("Form_Default_Value_Setup") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkResetUserPassword" runat="server" Text="Reset User Password" Checked='<%# Bind("Form_Reset_User_Password") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkUserGroupAccessRights" runat="server" Text="User Group Access Rights" Checked='<%# Bind("Form_User_Group_Access_Rights") %>'  />
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkUserSetup" runat="server" Text="User Setup" Checked='<%# Bind("Form_User_Setup") %>' AutoPostBack="true" OnCheckedChanged="chkUserSetup_CheckedChanged"  />
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblUserSetupAccessMode" Text="User Setup Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:RadioButton Height="22px" ID="rdoAdmin" runat="server" Text="Admin" Checked='<%# Bind("Function_Admin") %>' GroupName="UserSetupAccessMode" AutoPostBack="true" OnCheckedChanged="rdoAdmin_CheckedChanged" /> 
            </td>
            <td width="380px">
              <asp:RadioButton Height="22px" ID="rdoLimitedAdmin" runat="server" Text="Limited Admin" Checked='<%# Bind("Function_Limited_Admin") %>' GroupName="UserSetupAccessMode" AutoPostBack="true" OnCheckedChanged="rdoLimitedAdmin_CheckedChanged" /> 
            </td>
            <td width="380px"></td>
        
          </tr>
        </asp:Panel>
      </table>
   

      <div style="text-align:right;" >
        <br>
        <asp:Button ID="btnSaveUserGroup"        runat="server"                         Text="Save"       class="cssButton" OnClick="btnSaveCreate_Click" />
        <asp:Button ID="btnSaveNewUserGroup"     runat="server" Style="display: none"  CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseUserGroup"       runat="server"                        CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUserGroup_Click" />
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server"  />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
      <asp:Label ID="lblSystemCompanyName"  runat="server" Text="Text" /><br><br>

      <table>
        <tr>
          <td width="180" class="cssLabel" ><asp:label width="180px" ID="lblUserGroupID" runat="server" Text="User ID"/></td>
          <td width="450px">
            <asp:TextBox ID="txtUserGroupID" runat="server" Text='<%# Bind("User_Group_ID") %>' Width="100px" MaxLength="20" class="cssTextBoxReadOnly" ReadOnly="true"  />
            </td>
          <td width="40px"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblUserGroupName" runat="server" Text="User Name"/></td>
          <td>
            <asp:TextBox ID="txtUserGroupName" runat="server" Text='<%# Bind("User_Group_Name") %>' Width="400px" MaxLength="200" class="cssTextBoxMandatory" />
            <%-- User Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvUserGroupName" runat="server" ControlToValidate="txtUserGroupName" ErrorMessage="Please enter User Group Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserGroupName" runat="Server" TargetControlID="rfvUserGroupName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        <tr>
          <td class="cssLabel"><asp:label ID="lblDeleted" runat="server" Text="Deleted"/></td>
          <td>
            <asp:CheckBox Height="22px" ID="chkDeleted" runat="server" Text="" Checked='<%# Bind("Deleted") %>'  />
          </td>
          <td></td> 
          <td ></td> 
        </tr>
      </table>   
      
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaster" runat="server" Text="Master"  Font-Bold="true" Checked='<%# Bind("Menu_Master") %>' OnCheckedChanged="chkMaster_CheckedChanged" AutoPostBack="true" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlMaster" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkBasis" runat="server" Text="Basis" Checked='<%# Bind("Form_Basis") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkBudget" runat="server" Text="Budget" Checked='<%# Bind("Form_Budget") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkBusinessPartner" runat="server" Text="Business Partner" Checked='<%# Bind("Form_Business_Partner") %>'  />
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkContractTerms" runat="server" Text="Contract Terms" Checked='<%# Bind("Form_Contract_Terms") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCountry" runat="server" Text="Country" Checked='<%# Bind("Form_Country") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCurrency" runat="server" Text="Currency" Checked='<%# Bind("Form_Currency") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkPaymentTerms" runat="server" Text="Payment Terms" Checked='<%# Bind("Form_Payment_Terms") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPort" runat="server" Text="Port" Checked='<%# Bind("Form_Port") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProduct" runat="server" Text="Product" Checked='<%# Bind("Form_Product") %>'  />
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTradeOffice" runat="server" Text="Trade Office" Checked='<%# Bind("Form_Trade_Office") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTrader" runat="server" Text="Trader" Checked='<%# Bind("Form_Trader") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkVessel" runat="server" Text="Vessel" Checked='<%# Bind("Form_Vessel") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkWeightQuality" runat="server" Text="Weight Quality" Checked='<%# Bind("Form_Weight_Quality") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkExchangeRate" runat="server" Text="Exchange Rate" Checked='<%# Bind("Form_Exchange_Rate") %>'  />
             </td>
            <td></td>
    
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkMaintenance" runat="server" Text="Maintenance"  Font-Bold="true" Checked='<%# Bind("Menu_Maintenance") %>' OnCheckedChanged="chkMaintenance_CheckedChanged" AutoPostBack="true" />
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlMaintenance" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkTradeReportEnquiry" runat="server" Text="Trade Report Enquiry" Checked='<%# Bind("Form_Trade_Report_Enquiry") %>' OnCheckedChanged="chkTradeReportEnquiry_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkTradeReport" runat="server" Text="Trade Report" Checked='<%# Bind("Form_Trade_Report") %>' OnCheckedChanged="chkTradeReport_CheckedChanged"  AutoPostBack="true"/>
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkVesselRegister" runat="server" Text="Vessel Register" Checked='<%# Bind("Form_Vessel_Register") %>' OnCheckedChanged="chkVesselRegister_CheckedChanged" AutoPostBack="true"/>
            </td>
            
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkFOREX" runat="server" Text="FOREX" Checked='<%# Bind("Form_Forex") %>' OnCheckedChanged="chkFOREX_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblTradeReportAccessMode" Text="Trade Report Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
            
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateTR" runat="server" Text="Create/Update TR" Checked='<%# Bind("Function_Create_Update_TR") %>' OnCheckedChanged="chkCreateUpdateTR_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmTR" runat="server" Text="Confirm TR" Checked='<%# Bind("Function_Confirm_TR") %>' OnCheckedChanged="chkConfirmTR_CheckedChanged" AutoPostBack="true"/>
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCopyTR" runat="server" Text="Copy TR" Checked='<%# Bind("Function_Copy_TR") %>' OnCheckedChanged="chkCopyTR_CheckedChanged" AutoPostBack="true"/>
            </td>
           
          </tr>
          <tr>
            <td></td>
              <td>
              <asp:CheckBox Height="22px" ID="chkDefaultTR" runat="server" Text="Default TR" Checked='<%# Bind("Function_Default_TR") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteTR" runat="server" Text="Delete TR" Checked='<%# Bind("Function_Delete_TR") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkSplitTR" runat="server" Text="Split TR" Checked='<%# Bind("Function_Split_TR") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAccessTROnly" runat="server" Text="Access TR Only" Checked='<%# Bind("Function_Access_TR_Only") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateTCPC" runat="server" Text="Create/Update TC/PC" Checked='<%# Bind("Function_Create_Update_TCPC") %>' OnCheckedChanged="chkCreateUpdateTCPC_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCopyPC" runat="server" Text="Copy PC" Checked='<%# Bind("Function_Copy_PC") %>' OnCheckedChanged="chkCopyPC_CheckedChanged" AutoPostBack="true"/>
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDeleteTCPC" runat="server" Text="Delete TC/PC" Checked='<%# Bind("Function_Delete_TCPC") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDefaultTCPC" runat="server" Text="Default TC/PC" Checked='<%# Bind("Function_Default_TCPC") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkSplitTCPC" runat="server" Text="Split TC/PC" Checked='<%# Bind("Function_Split_TCPC") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkGenerateDraftTC" runat="server" Text="Generate Draft PC" Checked='<%# Bind("Function_Generate_Draft_TC") %>' OnCheckedChanged="chkGenerateDraftTC_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkDraftTC" runat="server" Text="Link/Unlink Draft PC" Checked='<%# Bind("Function_Link_Unlink_Draft_TC") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkTRTCPC" runat="server" Text="Link/Unlink Confirmed TR/TC/PC" Checked='<%# Bind("Function_Link_Unlink_TR_TCPC") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateGoldenRulesPrice" runat="server" Text="Update 5 Golden Rules, Supplier & Price" Checked='<%# Bind("Function_Update_Golden_Rules_Price") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkMatchUnmatchedQty" runat="server" Text="Matching Sales & Purchase with Unmatched Qty" Checked='<%# Bind("Function_Match_Unmatched_Qty") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTRAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_TR_Audit") %>'  />
            </td>
             <td></td>
 
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblVesselRegisterAccessMode" Text="Vessel Register Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
      
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkVRAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_VR_Audit") %>'  />
            </td>
            <td></td>
            <td></td>
         
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblForexAccessMode" Text="Forex Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
       
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateTRFOREX" runat="server" Text="Update TR FOREX" Checked='<%# Bind("Function_Update_TR_Forex") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAddRemoveTRFOREX" runat="server" Text="Add/Remove TR to/from Draft/Incomplete FOREX" Checked='<%# Bind("Function_Add_Remove_TR_Forex") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkAddRemoveTRFOREXConfirmed" runat="server" Text="Add/Remove TR to/from Confirmed FOREX" Checked='<%# Bind("Function_Add_Remove_TR_Forex_Confirmed") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUnlockTRFOREX" runat="server" Text="Unlock TR from FOREX" Checked='<%# Bind("Function_Unlock_TR_Forex") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmTRFOREX" runat="server" Text="Confirm TR FOREX" Checked='<%# Bind("Function_Confirm_TR_Forex") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkConfirmFX" runat="server" Text="Confirm FX Trades Done With Bank" Checked='<%# Bind("Function_Confirm_FX") %>'  />
            </td>
            
          </tr>
          <tr>
            <td ></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDeleteFOREX" runat="server" Text="Delete FOREX" Checked='<%# Bind("Function_Delete_Forex") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkCreateFOREXFX" runat="server" Text="Create FOREX and FX Trade Done" Checked='<%# Bind("Function_Create_Forex_FX") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUpdateFX" runat="server" Text="Update FX Trades Done With Bank" Checked='<%# Bind("Function_Update_FX") %>'  />
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDeleteFX" runat="server" Text="Delete FX Trades Done With Bank" Checked='<%# Bind("Function_Delete_FX") %>'  />
            </td>
            <td></td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkTools" runat="server" Text="Tools"  Font-Bold="true" Checked='<%# Bind("Menu_Tools") %>' OnCheckedChanged="chkTools_CheckedChanged" AutoPostBack="true"/>
          </td>
        </tr>
      </table>
      <table>
        <asp:Panel ID="pnlTools" runat="server">
          <tr>
              <td width="15px"> &nbsp;</td>
              <td  width="380px">
                <asp:CheckBox Height="22px" ID="chkBLUpdating" runat="server" Text="B/L Updating" Checked='<%# Bind("Form_BL_Updating") %>'  />
              </td>
              <td width="380px">
                <asp:CheckBox Height="22px" ID="chkDeclareTCPC" runat="server" Text="Declare Trade Confirmation / Purchase Contract" Checked='<%# Bind("Form_Declare_TCPC") %>' OnCheckedChanged="chkDeclareTCPC_CheckedChanged" AutoPostBack="true" />
              </td>
              <td width="380px"></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkReport" runat="server" Text="Report"  Font-Bold="true" Checked='<%# Bind("Menu_Reports") %>' OnCheckedChanged="chkReport_CheckedChanged" AutoPostBack="true"/>
          </td>
        </tr>
      </table>
      <table>
      <asp:Panel ID="pnlReport" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkTRReport" runat="server" Text="TR" Checked='<%# Bind("Form_TR_Report") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkTCPCReport" runat="server" Text="TC/PC" Checked='<%# Bind("Form_TCPC_Report") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkShipmentScheduleReport" runat="server" Text="Shipment Schedule (Export to FPS)" Checked='<%# Bind("Form_Shipment_Schedule_Report") %>'  />
            </td>
             
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkContractListing" runat="server" Text="Contract Listing" Checked='<%# Bind("Form_Contract_Listing") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkAuditReport" runat="server" Text="Audit Report" Checked='<%# Bind("Form_Audit_Report") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkOSFOREXTrade" runat="server" Text="Outstanding TRs Not Link to FOREX Trade" Checked='<%# Bind("Form_OSFOREX_Trade") %>'  />
            </td>
            
          </tr>
          <tr>
          <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkThirdPartyPurchaseReport" runat="server" Text="Third Party Purchase Report" Checked='<%# Bind("Form_Third_Party_Purchase_Report") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkTradeConcludedICOFSG" runat="server" Text="Trade Concluded For ICOF SG" Checked='<%# Bind("Form_Trade_Concluded_ICOF_SG") %>'  />
            </td>
            <td></td>
          </tr>
        </asp:Panel>
      </table>
      <table>
        <tr>
          <td>
            <asp:CheckBox Height="22px" ID="chkSetup" runat="server" Text="Setup"  Font-Bold="true" Checked='<%# Bind("Menu_Setup") %>' OnCheckedChanged="chkSetup_CheckedChanged" AutoPostBack="true"/>
          </td>
        </tr>
      </table>
      <table>
      <asp:Panel ID="pnlSetup" runat="server">
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:CheckBox Height="22px" ID="chkDefaultValueSetup" runat="server" Text="Default Value Setup" Checked='<%# Bind("Form_Default_Value_Setup") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkResetUserPassword" runat="server" Text="Reset User Password" Checked='<%# Bind("Form_Reset_User_Password") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkUserGroupAccessRights" runat="server" Text="User Group Access Rights" Checked='<%# Bind("Form_User_Group_Access_Rights") %>'  />
            </td>
           
          </tr>
          <tr>
            <td></td>
             <td>
              <asp:CheckBox Height="22px" ID="chkUserSetup" runat="server" Text="User Setup" Checked='<%# Bind("Form_User_Setup") %>' AutoPostBack="true" OnCheckedChanged="chkUserSetup_CheckedChanged"  />
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblUserSetupAccessMode" Text="User Setup Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
   
          </tr>
          <tr>
            <td width="15px"> &nbsp;</td>
            <td  width="380px">
              <asp:RadioButton Height="22px" ID="rdoAdmin" runat="server" Text="Admin" Checked='<%# Bind("Function_Admin") %>' GroupName="UserSetupAccessMode" AutoPostBack="true" OnCheckedChanged="rdoAdmin_CheckedChanged" /> 
            </td>
            <td width="380px">
              <asp:RadioButton Height="22px" ID="rdoLimitedAdmin" runat="server" Text="Limited Admin" Checked='<%# Bind("Function_Limited_Admin") %>' GroupName="UserSetupAccessMode" AutoPostBack="true" OnCheckedChanged="rdoLimitedAdmin_CheckedChanged" /> 
            </td>
            <td width="380px"></td>
            
          </tr>
        </asp:Panel>
      </table>
   
    
       
      <div style="text-align:right;" >
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUser" runat="server">
        <ContentTemplate> 
        --%>

          <asp:Button ID="btnLockModeUserGroup"  runat="server"                        Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeUserGroup_Click"/>
          <asp:Button ID="btnSaveUserGroup"      runat="server"                        Text="Save"            class="cssButton"   OnClick="btnSaveUserGroup_Click" />
          <asp:Button ID="btnSaveNewUserGroup"   runat="server" Style="display: none"  CommandName="Update" Text="Save & New"     class="cssButtonMid"       CommandArgument="SaveNew"/>
          <asp:Button ID="btnAddNewUserGroup"    runat="server"                        Text="Add New"        class="cssButton"                               OnClick="btnAddNewUserGroup_Click" />
          <asp:Button ID="btnAuditUserGroup"     runat="server" Style="display: none"  Text="Audit"          class="cssButton"                               OnClick="btnAuditUserGroup_Click"/>
          <asp:Button ID="btnPrintUserGroup"     runat="server"  Style="display: none" Text="Print"          class="cssButton"                               OnClick="btnPrintUserGroup_Click"/>
          <asp:Button ID="btnCloseUserGroup"     runat="server" CommandName="Cancel"   Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUserGroup_Click"  />
   
          <!-- Delete user popup confirmation -->    
          <asp:Button ID="btnHiddenDeleteConfirmation"     runat="server"  Style="display: none" Text="Delete"          class="cssButton"  />
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteUserGroup"  runat="server" TargetControlID="btnHiddenDeleteConfirmation" PopupControlID="pnlDeleteUserGroup"  CancelControlID="btnDeleteUserGroupCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteUserGroup" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteUserGroupTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteUserGroupConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteUserGroupOK"     runat="server" Text="Delete" class="cssButton" onClick="btnDeleteUserGroupOK_Click"/>
              <asp:Button ID="btnDeleteUserGroupCancel" runat="server" Text="Cancel" class="cssButton" />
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

