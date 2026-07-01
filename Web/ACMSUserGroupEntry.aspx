<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="ACMSUserGroupEntry.aspx.vb" Inherits="ACMSUserGroupEntry" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUserGroup" runat="server" DataObjectTypeName="ACMS" TypeName="ACMSManager"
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
      <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text"/><br /><br />
      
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
              <asp:CheckBox Height="22px" ID="chkBusinessPartner" runat="server" Text="Business Partner" Checked='<%# Bind("Form_Business_Partner") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContainerSize" runat="server" Text="Container's Size" Checked='<%# Bind("Form_Container_Size") %>'  />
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
              <asp:CheckBox Height="22px" ID="chkPacking" runat="server" Text="Packing" Checked='<%# Bind("Form_Packing") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPaymentTerms" runat="server" Text="Payment Terms" Checked='<%# Bind("Form_Payment_Terms") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkPort" runat="server" Text="Port" Checked='<%# Bind("Form_Port") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProduct" runat="server" Text="Product" Checked='<%# Bind("Form_Product") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkProductGroup" runat="server" Text="Product Group" Checked='<%# Bind("Form_Product_Group") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkProductGroupPacking" runat="server" Text="Product Group - Packing" Checked='<%# Bind("Form_Product_Group_Packing") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProductGroupUOM" runat="server" Text="Product Group - Unit of Measurement" Checked='<%# Bind("Form_Product_Group_UOM") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTradeOffice" runat="server" Text="Trade Office" Checked='<%# Bind("Form_Trade_Office") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUOM" runat="server" Text="Unit of Measurement" Checked='<%# Bind("Form_Unit_of_Measurement") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkVessel" runat="server" Text="Vessel" Checked='<%# Bind("Form_Vessel") %>'  />
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkWeightQuality" runat="server" Text="Weight Quality" Checked='<%# Bind("Form_Weight_Quality") %>'  />
            </td>
            <td></td>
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
              <asp:CheckBox Height="22px" ID="chkContractEnquiry" runat="server" Text="Trade Report Enquiry" Checked='<%# Bind("Form_Contract_Enquiry") %>' OnCheckedChanged="chkContractEnquiry_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContract" runat="server" Text="Trade Report" Checked='<%# Bind("Form_Contract") %>' OnCheckedChanged="chkContract_CheckedChanged"  AutoPostBack="true"/>
            </td>
            <td width="380px"></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblContractAccessMode" Text="Contract Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateContract" runat="server" Text="Create/Update Contract" Checked='<%# Bind("Function_Create_Update_Contract") %>' OnCheckedChanged="chkCreateUpdateContract_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCopyContract" runat="server" Text="Copy Contract" Checked='<%# Bind("Function_Copy_Contract") %>' OnCheckedChanged="chkCopyContract_CheckedChanged" AutoPostBack="true"/>
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDefaultContract" runat="server" Text="Default Contract" Checked='<%# Bind("Function_Default_Contract") %>' />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteContract" runat="server" Text="Delete Contract" Checked='<%# Bind("Function_Delete_Contract") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkSplitContract" runat="server" Text="Split Contract" Checked='<%# Bind("Function_Split_Contract") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkContract" runat="server" Text="Link/Unlink Contract" Checked='<%# Bind("Function_Link_Unlink_Contract") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkGenerateDraftContract" runat="server" Text="Generate Draft Contract" Checked='<%# Bind("Function_Generate_Draft_Contract") %>'  OnCheckedChanged="chkGenerateDraftContract_CheckedChanged" AutoPostBack="true" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkUpdateGoldenRulesPrice" runat="server" Text="Update 5 Golden Rules, Supplier & Price" Checked='<%# Bind("Function_Update_Golden_Rules_Price") %>' />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkMatchUnmatchedQty" runat="server" Text="Matching Sales & Purchase with Unmatched Qty" Checked='<%# Bind("Function_Match_Unmatched_Qty") %>' />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkContractAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_Contract_Audit") %>'  />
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
                <asp:CheckBox Height="22px" ID="chkConfirmSCPC" runat="server" Text="Confirm SC/PC" Checked='<%# Bind("Form_Confirm_SCPC") %>' OnCheckedChanged="chkConfirmSCPC_CheckedChanged" AutoPostBack="true" />
              </td>
              <td width="380px">
                <asp:CheckBox Height="22px" ID="chkExportFPS" runat="server" Text="Export Purchase to Excel (FPS-Butterfly)" Checked='<%# Bind("Form_Export_FPS") %>' />
              </td>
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
              <asp:CheckBox Height="22px" ID="chkContractReport" runat="server" Text="Contract Report" Checked='<%# Bind("Form_Contract_Report") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContractListing" runat="server" Text="Contract Listing" Checked='<%# Bind("Form_Contract_Listing") %>'  />
            </td>
            <td width="380px"></td>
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
            <td width="380px">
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
              <asp:CheckBox Height="22px" ID="chkBusinessPartner" runat="server" Text="Business Partner" Checked='<%# Bind("Form_Business_Partner") %>'  />
            </td>
             <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContainerSize" runat="server" Text="Container's Size" Checked='<%# Bind("Form_Container_Size") %>'  />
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
              <asp:CheckBox Height="22px" ID="chkPacking" runat="server" Text="Packing" Checked='<%# Bind("Form_Packing") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkPaymentTerms" runat="server" Text="Payment Terms" Checked='<%# Bind("Form_Payment_Terms") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkPort" runat="server" Text="Port" Checked='<%# Bind("Form_Port") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProduct" runat="server" Text="Product" Checked='<%# Bind("Form_Product") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkProductGroup" runat="server" Text="Product Group" Checked='<%# Bind("Form_Product_Group") %>'  />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkProductGroupPacking" runat="server" Text="Product Group - Packing" Checked='<%# Bind("Form_Product_Group_Packing") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkProductGroupUOM" runat="server" Text="Product Group - Unit of Measurement" Checked='<%# Bind("Form_Product_Group_UOM") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkTradeOffice" runat="server" Text="Trade Office" Checked='<%# Bind("Form_Trade_Office") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkUOM" runat="server" Text="Unit of Measurement" Checked='<%# Bind("Form_Unit_of_Measurement") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkVessel" runat="server" Text="Vessel" Checked='<%# Bind("Form_Vessel") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkWeightQuality" runat="server" Text="Weight Quality" Checked='<%# Bind("Form_Weight_Quality") %>'  />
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
              <asp:CheckBox Height="22px" ID="chkContractEnquiry" runat="server" Text="Trade Report Enquiry" Checked='<%# Bind("Form_Contract_Enquiry") %>' OnCheckedChanged="chkContractEnquiry_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContract" runat="server" Text="Trade Report" Checked='<%# Bind("Form_Contract") %>' OnCheckedChanged="chkContract_CheckedChanged"  AutoPostBack="true"/>
            </td>
             <td width="380px"></td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:Label runat="server" ID="lblContractAccessMode" Text="Contract Access Mode" Font-Bold="true"/>
            </td>
            <td></td>
            <td></td>
          </tr>
          <tr>
            <td ></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCreateUpdateContract" runat="server" Text="Create/Update Contract" Checked='<%# Bind("Function_Create_Update_Contract") %>' OnCheckedChanged="chkCreateUpdateContract_CheckedChanged" AutoPostBack="true"/>
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkCopyContract" runat="server" Text="Copy Contract" Checked='<%# Bind("Function_Copy_Contract") %>' OnCheckedChanged="chkCopyContract_CheckedChanged" AutoPostBack="true"/>
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkDefaultContract" runat="server" Text="Default Contract" Checked='<%# Bind("Function_Default_Contract") %>' />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkDeleteContract" runat="server" Text="Delete Contract" Checked='<%# Bind("Function_Delete_Contract") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkSplitContract" runat="server" Text="Split Contract" Checked='<%# Bind("Function_Split_Contract") %>'  />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkLinkUnlinkContract" runat="server" Text="Link/Unlink Contract" Checked='<%# Bind("Function_Link_Unlink_Contract") %>'  />
            </td>
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkGenerateDraftContract" runat="server" Text="Generate Draft Contract" Checked='<%# Bind("Function_Generate_Draft_Contract") %>'  OnCheckedChanged="chkGenerateDraftContract_CheckedChanged" AutoPostBack="true" />
            </td>
             <td>
              <asp:CheckBox Height="22px" ID="chkUpdateGoldenRulesPrice" runat="server" Text="Update 5 Golden Rules, Supplier & Price" Checked='<%# Bind("Function_Update_Golden_Rules_Price") %>' />
            </td>
            <td>
              <asp:CheckBox Height="22px" ID="chkMatchUnmatchedQty" runat="server" Text="Matching Sales & Purchase with Unmatched Qty" Checked='<%# Bind("Function_Match_Unmatched_Qty") %>' />
            </td>
            
          </tr>
          <tr>
            <td></td>
            <td>
              <asp:CheckBox Height="22px" ID="chkContractAudit" runat="server" Text="Audit" Checked='<%# Bind("Function_Contract_Audit") %>'  />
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
                <asp:CheckBox Height="22px" ID="chkConfirmSCPC" runat="server" Text="Confirm SC/PC" Checked='<%# Bind("Form_Confirm_SCPC") %>' OnCheckedChanged="chkConfirmSCPC_CheckedChanged" AutoPostBack="true" />
              </td>
              <td width="380px">
                <asp:CheckBox Height="22px" ID="chkExportFPS" runat="server" Text="Export Purchase to Excel (FPS-Butterfly)" Checked='<%# Bind("Form_Export_FPS") %>' />
              </td>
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
              <asp:CheckBox Height="22px" ID="chkContractReport" runat="server" Text="Contract Report" Checked='<%# Bind("Form_Contract_Report") %>'  />
            </td>
            <td width="380px">
              <asp:CheckBox Height="22px" ID="chkContractListing" runat="server" Text="Contract Listing" Checked='<%# Bind("Form_Contract_Listing") %>'  />
            </td>
            <td width="380px"></td>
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

