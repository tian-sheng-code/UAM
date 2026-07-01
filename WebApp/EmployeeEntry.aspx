<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="EmployeeEntry.aspx.vb" Inherits="EmployeeEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/EmployeeEmailBrowse.ascx"        TagName="EmployeeEmailBrowse"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  
  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update Employee --%>
  <asp:ObjectDataSource ID="dtsEmployee" runat="server" DataObjectTypeName="Employee" TypeName="EmployeeManager"
       SelectMethod="GetEmployeeByReportingTo" 
       DeleteMethod="DeleteEmployee"
        >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>  
  </asp:ObjectDataSource>

  <%-- Employee status --%>
  <asp:ObjectDataSource ID="dtsEmployeeListStatus" runat="server" SelectMethod="GetSYS_EmployeeHeadStatusList" TypeName="EmployeeManager">
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsOrgStructList" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
       <SelectParameters>
        <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="true" Type="Boolean" />
        <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="false" Type="Boolean" />
                <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
       </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptList" TypeName="OrgStructManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
   
  <asp:ObjectDataSource ID="dtsPositionTypeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSPOSITIONTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 
  
  <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"> 
  </asp:ObjectDataSource>

 

  <%--  Item --%>
  <asp:ObjectDataSource ID="dtsItemITHD" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
       SelectMethod="GetEmployeeItemStatus" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrEmployeeID"   QueryStringField="id"       Type="String" />
      <asp:Parameter            Name="rStrItemProviderCode"            DefaultValue="ITHD"           Type="String" />
      <asp:Parameter            Name="rStrSort"            DefaultValue=""           Type="String" />
      <asp:Parameter            Name="rObjMessage"      Direction="ReturnValue"      Type="Object" /> 
    </SelectParameters>  
  </asp:ObjectDataSource>
    
  <asp:ObjectDataSource ID="dtsItemHRADM" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
       SelectMethod="GetEmployeeItemStatus" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrEmployeeID"   QueryStringField="id"       Type="String" />
      <asp:Parameter            Name="rStrItemProviderCode"            DefaultValue="HRADM"           Type="String" />
      <asp:Parameter            Name="rStrSort"            DefaultValue=""           Type="String" />
      <asp:Parameter            Name="rObjMessage"      Direction="ReturnValue"      Type="Object" /> 
    </SelectParameters>  
  </asp:ObjectDataSource>

    
  <asp:ObjectDataSource ID="dtsItemCORSEC" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
       SelectMethod="GetEmployeeItemStatus" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrEmployeeID"   QueryStringField="id"       Type="String" />
      <asp:Parameter            Name="rStrItemProviderCode"            DefaultValue="CORSEC"           Type="String" />
      <asp:Parameter            Name="rStrSort"            DefaultValue=""           Type="String" />
      <asp:Parameter            Name="rObjMessage"      Direction="ReturnValue"      Type="Object" /> 
    </SelectParameters>  
  </asp:ObjectDataSource>


  <%-- Application Access --%>
  <asp:ObjectDataSource ID="dtsApplication" runat="server"  TypeName="ExportDataManager"
       SelectMethod="GetUserSystemAccessReportData" >
    <SelectParameters>
      <asp:Parameter            Name="rStrOrgStructCode"   DefaultValue=""           Type="String" />
      <asp:Parameter            Name="rStrDepartmentCode"  DefaultValue=""           Type="String" />
      <asp:Parameter            Name="rStrSystemCode"      DefaultValue=""           Type="String" />
      <asp:QueryStringParameter Name="rStrEmployeeID"       QueryStringField="id"       Type="String" />
      <asp:Parameter            Name="rObjMessage"          Direction="ReturnValue"      Type="Object" /> 
    </SelectParameters>  
  </asp:ObjectDataSource>

    <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsOutstanding" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetOutstandingRequests" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrRequestStatusType" Type="String" DefaultValue="P" />
      <asp:Parameter            Name="rStrRequestCategory"         Type="String" DefaultValue="System"/>
      <asp:Parameter            Name="rStrRequestRefNo"  Type="String" DefaultValue=""/>
      <asp:Parameter            Name="rStrItemProvider"  Type="String" DefaultValue=""/> 
      <asp:Parameter            Name="rStrRequestType"  Type="String" DefaultValue=""/>  
      <asp:Parameter            Name="rStrRequestStatus"  Type="String" DefaultValue=""/>   
      <asp:Parameter            Name="rStrEmployeeName"  Type="String" DefaultValue=""/>    
      <asp:QueryStringParameter Name="rStrEmployeeID"         Type="String" QueryStringField="id"/>
      <asp:Parameter            Name="rStrFromDate"  Type="String" DefaultValue=""/>    
      <asp:Parameter            Name="rStrToDate"  Type="String" DefaultValue=""/>     
      <asp:Parameter            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODListByDepartment" TypeName="UserManager">
    <SelectParameters >
      <asp:QueryStringParameter    Name="rStrDepartmentCode"  DefaultValue=""  Type="String"    />
    </SelectParameters>
    </asp:ObjectDataSource>

      
  <asp:ObjectDataSource ID="dtsTransferHODList" runat="server" SelectMethod="GetHODListByDepartment" TypeName="UserManager">
    <SelectParameters >
      <asp:QueryStringParameter    Name="rStrDepartmentCode"  DefaultValue=""  Type="String"    />
    </SelectParameters>
    </asp:ObjectDataSource>

      
  <asp:ObjectDataSource ID="dtsTelpNo" runat="server" SelectMethod="GetExtNoList" TypeName="TelephoneNumberManager">
    <SelectParameters >
      <asp:QueryStringParameter     Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter     Name="rStrStatusCode"  DefaultValue=""  Type="String"    />
    </SelectParameters>
    </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmEmployee" runat="server" DataSourceID="dtsEmployee">

    <%-- insert item template --%>
    <InsertItemTemplate>

  <div class="buttons"> 
       <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
       <asp:Button ID="btnSaveEmployee"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewEmployee" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseEmployee"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseEmployee_Click" />
        
   </div>
        <br />
        <br />
        <br />
      <asp:HiddenField ID="txtUserGroup"   runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <%--  
        <ajaxToolkit:TabContainer ID="tcEmployee" runat="server"   Width="830px" >
        <ajaxToolkit:TabPanel ID="tpEmployeeDetail" runat="server" HeaderText="Employee Detail" Enabled="true" Height="150px"  >
          <ContentTemplate>  --%>
  
      <table>
      <tr>
        <td Width="150px"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"  />:</td>
        <td width="350px">
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter Employee ID information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID1" runat="Server" TargetControlID="rfvEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revEmployeeID" ControlToValidate="txtEmployeeID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeID2" runat="Server" TargetControlID="revEmployeeID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
        </td>
        <td class="cssLabel"><asp:label ID="lblPseudoID" runat="server" Text="Pseudo ID" Width="200px" style="display:none" /> </td>
        <td>
          <asp:TextBox ID="txtPseudoID" runat="server" Text='<%# Bind("Pseudo_ID") %>' Width="100px" MaxLength="12" class="cssTextBox" style="display:none"/>
          <%-- Code Validation --%>
          <asp:RegularExpressionValidator runat="server" ID="revPseudoID" ControlToValidate="txtPseudoID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePseudoID" runat="Server" TargetControlID="revPseudoID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
        </td>
      </tr> 
       <tr>
        <td class="cssLabel"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtEmployeeName" runat="server" Text='<%# Bind("Employee_Name") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Please enter Employee Name information" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeName1" runat="Server" TargetControlID="rfvEmployeeName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
         
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblAlias_Name" runat="server" Text="Alias Name"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtAlias_Name" runat="server" Text='<%# Bind("Alias_Name") %>' Width="300px" MaxLength="100" class="cssTextBox" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvAlias_Name" runat="server" ControlToValidate="txtAlias_Name" ErrorMessage="Please enter Alias Name information" Display="none"  Enabled="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceAlias_Name" runat="Server" TargetControlID="rfvAlias_Name" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
         
        </td>
      </tr>
      
      <tr>
        <td class="cssLabel"><asp:label ID="lblBank_Account_Name" runat="server" Text="Bank Account Name"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtBank_Account_Name" runat="server" Text='<%# Bind("Bank_Account_Name") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvBank_Account_Name" runat="server" ControlToValidate="txtBank_Account_Name" ErrorMessage="Please enter Bank Account Name information" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_Name" runat="Server" TargetControlID="rfvBank_Account_Name" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
         
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblJoinedDate" runat="server" Text="Joined Date"/>:</td>
        <td valign="top" colspan="3">
          <asp:TextBox ID="txtJoinedDate" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Joined_Date") %>' class="cssTextBoxMandatory" OnTextChanged="txtJoinedDate_OnTextChanged" AutoPostBack="true"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexJoinedDate" runat="server" PopupButtonID="imgCalJoinedDate" TargetControlID="txtJoinedDate" CssClass="cssCal"/>
          <asp:Image ID="imgCalJoinedDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvJoinedDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvJoinedDate_OnServerValidate" Display="None" ControlToValidate="txtJoinedDate" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDate" runat="Server" TargetControlID="cvJoinedDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:RequiredFieldValidator ID="rfvJoinedDate" runat="server" ControlToValidate="txtJoinedDate" ErrorMessage="Please enter Joined Date" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDateRequired" runat="Server" TargetControlID="rfvJoinedDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                    
        </td>
      </tr>        
      <tr>
        <td class="cssLabel"><asp:label ID="lblOrgStruct" runat="server" Text="Company"/>:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstOrgStruct" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="300px" class="cssDropdownMandatory" SelectedValue='<%# Bind("OrgStruct_Code") %>' OnDataBound="lstOrgStruct_DataBound" OnSelectedIndexChanged="lstOrgStruct_SelectedIndexChanged" AutoPostBack="true"/>
          <asp:RequiredFieldValidator ID="rfvOrgStruct" runat="server" ControlToValidate="lstOrgStruct" ErrorMessage="Please enter Company Code" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceOrgStruct" runat="Server" TargetControlID="rfvOrgStruct" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>            
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"  />:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstDepartment"  runat="server" DataSourceID="dtsDepartmentList" DataTextField="Dept_Description" DataValueField="Dept_Code" Width="200px" class="cssDropdownMandatory"  OnDataBound="lstDepartment_DataBound"  OnSelectedIndexChanged="lstDepartment_SelectedIndexChanged" AutoPostBack="true"/>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please select Department" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblPositionType" runat="server" Text="Position Type" />:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstPositionType" runat="server" DataSourceID="dtsPositionTypeList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("PositionType_Code") %>' OnDataBound="lstPositionType_DataBound" OnSelectedIndexChanged="lstPositionType_SelectedIndexChanged" AutoPostBack="true"/>
          <asp:RequiredFieldValidator ID="rfvPositionType" runat="server" ControlToValidate="lstPositionType" ErrorMessage="Please select Position Type" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePositionType" runat="Server" TargetControlID="rfvPositionType" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDesignation" runat="server" Text="Position"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtDesignation" runat="server" Text='<%# Bind("Designation") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="txtDesignation" ErrorMessage="Please enter Position" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDesignation" runat="Server" TargetControlID="rfvDesignation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/>:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("ReportingTo_ID") %>' OnDataBound="lstReportingTo_DataBound"/>
          <asp:RequiredFieldValidator ID="rfvReportingTo" runat="server" ControlToValidate="lstReportingTo" ErrorMessage="Please select Reporting To" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceReportingTo" runat="Server" TargetControlID="rfvReportingTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblHOD" runat="server" Text="HOD"/>:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdownMandatory"   OnDataBound="lstHOD_DataBound"/>
          <asp:RequiredFieldValidator ID="rfvHOD" runat="server" ControlToValidate="lstHOD" ErrorMessage="Please select HOD" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceHOD" runat="Server" TargetControlID="rfvHOD" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
 
         <asp:CheckBox ID="chkFilteredByDept" runat="server" Text="Filter by Department" Checked="true" AutoPostBack="true" OnCheckedChanged="chkFilteredByDept_CheckedChanged"  />
            </td>
      </tr>

      <tr>
        <td class="cssLabel"><asp:label ID="lblExtNumber" runat="server" Text="Ext"/>:</td>
        <td colspan="3">
          <!--<asp:TextBox ID="txtExtNumber" runat="server" Text='<%# Bind("Ext_Number") %>' Width="300px" MaxLength="10" class="cssTextBox" />-->
          <asp:DropDownList ID="lstExtNumber" DataSourceID ="dtsTelpNo" runat="server"   DataTextField="Ext_No" DataValueField="Ext_No"  Width="200px"  class="cssDropdown" OnDataBound="lstExtNumber_DataBound"    OnSelectedIndexChanged="lstExtNumber_SelectedIndexChanged" AutoPostBack="true"/>
            <asp:RequiredFieldValidator ID="rfvExtNumber" runat="server" ControlToValidate="txtExtNumber" ErrorMessage="Please enter Ext Number" Display="none" Enabled ="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceExtNumber" runat="Server" TargetControlID="rfvExtNumber" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr> 
        
      <tr>
        <td class="cssLabel"><asp:label ID="lblDID" runat="server" Text="DID"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtDIDNumber" runat="server" Text='<%# Bind("DID_Number") %>' Width="300px" MaxLength="10" class="cssTextBoxReadOnly" ReadOnly="true" />
          <asp:RequiredFieldValidator ID="rfvDID" runat="server" ControlToValidate="txtDIDNumber" ErrorMessage="Please enter DID Number" Display="none" Enabled ="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="VCEDID" runat="Server" TargetControlID="rfvDID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>

      <tr>
        <td class="cssLabel"><asp:label ID="lblLocation" runat="server" Text="Location"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtLocation" runat="server" Text='<%# Bind("Location") %>' Width="300px" MaxLength="20" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" ErrorMessage="Please enter Location" Display="none" Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblADAccount" runat="server" Text="AD Account"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtADAccount" runat="server" Text='<%# Bind("AD_Account") %>' Width="300px" MaxLength="20" class="cssTextBox" />
          <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account" Display="none" Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount" runat="Server" TargetControlID="rfvADAccount" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>      
      <tr>
        <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks"/>:</td>
        <td colspan="3">
          <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("Remarks") %>' Width="300px" MaxLength="2000" class="cssTextBox" TextMode="MultiLine" height="50px"/>
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status" />:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownReadOnly" SelectedValue='<%# Bind("Status") %>' Enabled = "false" />
        </td>            
      </tr>
      <asp:Panel runat="server" ID="pnlAutoCreateAccount">
        <tr>
          <td class="cssLabel"></td>
          <td colspan="3">
             <asp:CheckBox ID="chkRCS" runat="server" Text="Create RCS Account" Checked="true"   />
           </td>            
        </tr>
        <tr>
          <td class="cssLabel"></td>
          <td colspan="3">
            <asp:CheckBox ID="chkTravel"  runat="server" Text="Create Travel Account" Checked="true" AutoPostBack="true"   />
          </td>
        </tr>
        <tr>
          <td class="cssLabel"></td>
          <td colspan="3">
            <asp:CheckBox ID="chkUAM"  runat="server" Text="Create UAM Account" Checked="false"   AutoPostBack="true"   />
          </td>
        </tr>
      </asp:Panel>
  
      </table>   
      <UserDefined:EmployeeEmailBrowse        id="ctrEmployeeEmailBrowse"        runat="server"/>    
   
    <%--      </ContentTemplate>
        </ajaxToolkit:TabPanel>
         </ajaxToolkit:TabContainer>--%>
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

 <div class="buttons">
   
    <asp:Label ID="lblPageTitle"           runat="server"  Text="Detail"                        CssClass="cssScreenTitle"/> 
    <asp:Button ID="btnLockModeEmployee"   runat="server"  Text="Edit Mode"                     Class="cssButtonMid"    OnClick="btnLockModeEmployee_Click" CommandArgument="View" CausesValidation="false"/>
    <asp:Button ID="btnTransferLockMode"   runat="server"  Text="Edit Transfer Department"      class="cssButtonLong"   OnClick="btnTransferLockMode_Click"     CommandArgument="Edit" CausesValidation="false"/>
    <asp:Button ID="btnTransferCancel"     runat="server"  Text="Cancel Transfer Department"    class="cssButtonLong"   OnClick="btnTransferCancel_Click"   CausesValidation="false"/>                           
    <asp:Button ID="btnSaveEmployee"       runat="server"  Text="Save"                          class="cssButton"           CommandName="Update"/>
    <asp:Button ID="btnTransferSave"       runat="server"  Text="Save Transfer Department"      class="cssButtonLong"   OnClick="btnTransferSave_Click"     ValidationGroup ="transfer"      Visible="false"  />
    <asp:Button ID="btnTransferDelete"     runat="server"  Text="Delete Transfer Department"    class="cssButtonLong"   OnClick="btnTransferDelete_Click"       CausesValidation="false" Visible="false" />                          
    <asp:Button ID="btnAddNewEmployee"     runat="server"  Text="Add New"                       class="cssButton"    OnClick="btnAddNewEmployee_Click" />    
    <asp:Button ID="btnTransferDepartment" runat="server"  Text="Transfer Department"           class="cssButtonSemiLong"   OnClick="btnTransferDepartment_Click" CausesValidation="false"/>
    <%-- <asp:Button ID="btnPrintEmployee"      runat="server"  Text="Print Detail"             class="cssButtonMid"     OnClientClick="printDetails(); return false;"/> --%>    
     <asp:Button ID="btnPrintEmployee"      runat="server"  Text="Print Preview"                class="cssButtonMid"       OnClick ="btnPrintEmployee_Click" />
     <asp:Button ID="btnUAMAccess"          runat="server"  Text="Grant UAM Access"             class="cssButtonSemiLong"   OnClick="btnUAMAccess_Click"            CommandArgument="Grant" CausesValidation="false"/>
    
    
       
    <asp:Button ID="btnSaveNewEmployee"    runat="server"  Text="Save & New"                    class="cssButtonMid"                                        CommandName="Update" CommandArgument="SaveNew" Style="display: none"/>  
    <asp:Button ID="btnNewItemRequest" runat="server"                      Text="Item Request"  class="cssButtonMid"     OnClick="btnNewItemRequest_Click"  /> 
    <asp:Button ID="btnExistingSystemRequest" runat="server"                      Text="Existing System Request"  class="cssButtonMid"     OnClick="btnExistingSystemRequest_Click" Style="display: none"/>
    <asp:Button ID="btnNewSystemRequest"      runat="server"                      Text="System Request"       class="cssButtonMid"     OnClick="btnNewSystemRequest_Click"  />
    
    <asp:Button ID="btnAuditEmployee"         runat="server"                      Text="Audit"                    class="cssButton"     OnClick="btnAuditEmployee_Click" Style="display: none"/>
    <asp:Button ID="btnDeleteEmployee"        runat="server" CommandName="Delete" Text="Delete"                   class="cssButton"     Style="display: none"/>     
    <asp:Button ID="btnPrintSystemList"    runat="server"  Text="Print System List"             class="cssButtonMid"     OnClick="btnPrintSystemList_Click"  Style="display: none" />
     <asp:Button ID="btnPrintItemList"      runat="server"  Text="Print Item List"               class="cssButtonMid"    OnClick="btnPrintItemList_Click" Style="display: none"  />  

     <asp:Button ID="btnCloseEmployee"      runat="server"  Text="Close"                         class="cssButton"       OnClick="btnCloseEmployee_Click"        CausesValidation="False"  CommandName="Cancel"/>

 </div>
     <br /><br /><br /> 
         
      <%--    <asp:ValidationSummary ID="VsTransfer" runat="server" ShowMessageBox="True" 
        ShowSummary="False" ValidationGroup="transfer" />--%>

      <asp:HiddenField ID="txtUserGroup"   runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtTransferSequence"   runat="server" Value='<%# eval("TransferHistory.Sequence") %>'/>
      <asp:HiddenField ID="txtTransferStatus"   runat="server" Value='<%# eval("TransferHistory.Status") %>'/>
      <asp:HiddenField ID="txtTransferAction"   runat="server" Value='<%# eval("TransferHistory.Action") %>'/>
   
       <ajaxToolkit:TabContainer ID="tcEmployee" runat="server"   Width="100%"  >
        <ajaxToolkit:TabPanel ID="tpEmployeeDetail" runat="server" HeaderText="Employee Detail" Enabled="true" Height="150px"  Width ="100%" >
          <ContentTemplate>  
        <div id="divEmpDetail">  
            
            <table width="100%" >
      <tr>
      <td  >
       <table>
      <tr  height="25px">
        <td  width="150px" ><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"  />:</td>
        <td width="350px">
            <asp:label ID="lblEmployeeIDValue" runat="server" Text='<%# Bind("Employee_ID") %>' mode="view"/>
          <asp:TextBox ID="txtEmployeeID" mode="edit"  runat="server" Text='<%# Bind("Employee_ID") %>' Width="100px" MaxLength="12" class="cssTextBoxReadOnly" ReadOnly="true"  />
          <%-- Code Validation --%>
        </td>
        <td class="cssLabel"><asp:label ID="lblPseudoID" runat="server" Text="Pseudo ID"  style="display:none"/> </td>
        <td >
          <asp:TextBox ID="txtPseudoID" runat="server" Text='<%# Bind("Pseudo_ID") %>' Width="100px" MaxLength="12" class="cssTextBox" style="display:none"/>
          <%-- Code Validation --%>
          <asp:RegularExpressionValidator runat="server" ID="revPseudoID" ControlToValidate="txtPseudoID" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePseudoID" runat="Server" TargetControlID="revPseudoID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
        </td>
      </tr>

      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name"/>:</td>
        <td colspan="3" valign="top" >
            <asp:label ID="lblEmployeeNameValue" runat="server" Text='<%# Bind("Employee_Name") %>'  mode="view"/>
          <asp:TextBox ID="txtEmployeeName"  mode="edit" runat="server" Text='<%# Bind("Employee_Name") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName" ErrorMessage="Please enter Level information" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceEmployeeName1" runat="Server" TargetControlID="rfvEmployeeName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
       <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblAlias_Name" runat="server" Text="Alias Name"/>:</td>
        <td colspan="3">
            <asp:label ID="lblAlias_NameValue" runat="server" Text='<%# Bind("Alias_Name") %>' mode="view"/>
          <asp:TextBox ID="txtAlias_Name" mode="edit"  runat="server" Text='<%# Bind("Alias_Name") %>' Width="300px" MaxLength="100" class="cssTextBox" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvAlias_Name" runat="server" ControlToValidate="txtAlias_Name" ErrorMessage="Please enter IC Name information" Display="none" Enabled="false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceAlias_Name" runat="Server" TargetControlID="rfvAlias_Name" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
         
        </td>
      </tr>
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblBank_Account_Name" runat="server" Text="Bank Account Name"/>:</td>
        <td colspan="3">
            <asp:label ID="txtBank_Account_NameValue" runat="server" Text='<%# Bind("Bank_Account_Name") %>' mode="view"/>
          <asp:TextBox ID="txtBank_Account_Name"  mode="edit" runat="server" Text='<%# Bind("Bank_Account_Name") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvBank_Account_Name" runat="server" ControlToValidate="txtBank_Account_Name" ErrorMessage="Please enter Bank Account Name information" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceBank_Account_Name" runat="Server" TargetControlID="rfvBank_Account_Name" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
         
        </td>
      </tr>
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblJoinedDate" runat="server" Text="Joined Date"/>:</td>
        <td valign="top" colspan="3">
            <asp:label ID="lblJoinedDateValue" runat="server" Text='<%# Bind("Joined_Date") %>' mode="view"/>
          <asp:TextBox ID="txtJoinedDate"  mode="edit" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Joined_Date") %>' class="cssTextBoxMandatory" OnTextChanged="txtJoinedDate_OnTextChanged" AutoPostBack="true"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexJoinedDate" runat="server" PopupButtonID="imgCalJoinedDate" TargetControlID="txtJoinedDate" CssClass="cssCal"/>
          <asp:Image ID="imgCalJoinedDate"  mode="edit" ImageUrl="~/images/calendar/calendar.jpg" runat="server"   />           
          <asp:CustomValidator ID="cvJoinedDate" runat="server" ErrorMessage="Please enter Joined Date in dd/mmm/yyyy format"  OnServerValidate="cvJoinedDate_OnServerValidate" Display="None" ControlToValidate="txtJoinedDate" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDate" runat="Server" TargetControlID="cvJoinedDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:RequiredFieldValidator ID="rfvJoinedDate" runat="server" ControlToValidate="txtJoinedDate" ErrorMessage="Please enter Joined Date" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceJoinedDateRequired" runat="Server" TargetControlID="rfvJoinedDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <asp:label ID="lblCommencementDate" runat="server" Text="Commencement Date" class="cssLabel" Width="90px" />
          <asp:TextBox ID="txtCommencementDate" runat="server" Width="80px" MaxLength="11" text='<%# Bind("Commencement_Date") %>' class="cssTextBoxReadOnly" ReadOnly="True" />
        </td>
      </tr>        
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblOrgStruct" runat="server" Text="Company"/>:</td>
        <td colspan="3">
          <asp:HiddenField ID="txtOrgStruct" runat="server" Value='<%# Bind("OrgStruct_Code") %>' OnValueChanged="txtOrgStruct_OnValueChanged"   />
          <asp:DropDownList ID="lstOrgStruct"  mode="edit" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="300px" class="cssDropdownMandatory" OnDataBound="lstOrgStruct_DataBound" OnSelectedIndexChanged="lstOrgStruct_SelectedIndexChanged" AutoPostBack="true"/>
          <asp:RequiredFieldValidator ID="rfvOrgStruct" runat="server" ControlToValidate="lstOrgStruct" ErrorMessage="Please enter Company Code" Display="none" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceOrgStruct" runat="Server" TargetControlID="rfvOrgStruct" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
           <asp:label ID="lblOrgStructValue" runat="server" Text='<%# Bind("OrgStruct_Short_Name") %>' mode="view"/>
        </td>            
      </tr>
      <tr  height="25px">
        <td class="cssLabel"  ><asp:label ID="lblDepartment" runat="server" Text="Department"/>:</td>
        <td colspan="3">
          <asp:HiddenField ID="txtDepartment" runat="server" Value='<%# Bind("Department_Code") %>' OnValueChanged="txtDepartment_OnValueChanged"  />
          <asp:DropDownList ID="lstDepartment" mode="edit" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Dept_Description" DataValueField="Dept_Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstDepartment_DataBound"  AutoPostBack ="true" OnSelectedIndexChanged="lstDepartment_SelectedIndexChanged"/>
          <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="lstDepartment" ErrorMessage="Please enter Department" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDepartment" runat="Server" TargetControlID="rfvDepartment" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        <asp:label ID="lblDepartmentValue" runat="server" Text='<%# Bind("Department_Desc") %>' mode="view"/>
        </td>
      </tr>
       <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblPositionType" runat="server" Text="Position Type"/>:</td>
        <td colspan="3">
         <asp:HiddenField ID="txtPositionType" runat="server" Value='<%# Bind("PositionType_Code") %>' OnValueChanged="txtPositionType_OnValueChanged"  />
         
          <asp:DropDownList ID="lstPositionType" mode="edit" runat="server" DataSourceID="dtsPositionTypeList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory"  OnDataBound="lstPositionType_DataBound"  OnSelectedIndexChanged="lstPositionType_SelectedIndexChanged"  AutoPostBack ="true"/>
          <asp:RequiredFieldValidator ID="rfvPositionType" runat="server" ControlToValidate="lstPositionType" ErrorMessage="Please select Position Type" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePositionType" runat="Server" TargetControlID="rfvPositionType" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <asp:label ID="lblPositionTypeValue" runat="server" Text='<%# Bind("PositionType_Desc") %>'  mode="view"/>
        </td>
      </tr>
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblDesignation" runat="server" Text="Position Dscpt"/>:</td>
        <td colspan="3">
          <asp:label ID="lblDesignationValue" runat="server" Text='<%# Bind("Designation") %>' mode="view"/>
          <asp:TextBox ID="txtDesignation" mode="edit" runat="server" Text='<%# Bind("Designation") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="txtDesignation" ErrorMessage="Please enter Position" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDesignation" runat="Server" TargetControlID="rfvDesignation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
           
        
        </td>
      </tr>
        <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/>:</td>
        <td colspan="3">
          <asp:HiddenField ID="txtReportingTo" runat="server" Value='<%# Bind("ReportingTo_ID") %>' OnValueChanged="txtDepartment_OnValueChanged"  />
          <asp:DropDownList ID="lstReportingTo" mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdownMandatory"  OnDataBound="lstReportingTo_DataBound"/>
          <asp:RequiredFieldValidator ID="rfvReportingTo" runat="server" ControlToValidate="lstReportingTo" ErrorMessage="Please select Reporting To" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceReportingTo" runat="Server" TargetControlID="rfvReportingTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
              <asp:label ID="lblReportingToValue" runat="server" Text='<%# Bind("ReportingTo_Name") %>' mode="view"/>
        
        </td>
      </tr>
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblHOD" runat="server" Text="HOD"/>:</td>
        <td colspan="3">
           <asp:label ID="lblHODValue" runat="server" Text='<%# Bind("HOD_Name") %>' mode="view"/>
            <asp:HiddenField ID="txtHOD" runat="server" Value='<%# Bind("HOD_ID") %>' OnValueChanged="txtHOD_OnValueChanged"  />
           <asp:DropDownList ID="lstHOD" mode="edit" runat="server" DataSourceID="dtsHODList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdownMandatory" OnDataBound="lstHOD_DataBound"/>
          <asp:RequiredFieldValidator ID="rfvHOD" runat="server" ControlToValidate="lstHOD" ErrorMessage="Please select HOD" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceHOD" runat="Server" TargetControlID="rfvHOD" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        <br />
         <asp:CheckBox ID="chkFilteredByDept" mode="edit"  runat="server" Text="Filter by Department" Checked="false" AutoPostBack="true" OnCheckedChanged="chkFilteredByDept_CheckedChanged"  />
          
        </td>
      </tr>      

      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblExtNumber" runat="server" Text="Ext"/>:</td>
        <td colspan="3">
         <asp:HiddenField ID="txtExtNumber" runat="server" Value='<%# Bind("Ext_Number")%>' OnValueChanged="txtExtNumber_OnValueChanged"  />
          <asp:DropDownList ID="lstExtNumber" mode="edit" DataSourceID ="dtsTelpNo" runat="server"   DataTextField="Ext_No" DataValueField="Ext_No"  Width="200px"  class="cssDropdown" OnDataBound="lstExtNumber_DataBound"    OnSelectedIndexChanged="lstExtNumber_SelectedIndexChanged" AutoPostBack="true"/>
            <asp:RequiredFieldValidator ID="rfvExtNumber" runat="server" ControlToValidate="lstExtNumber" ErrorMessage="Please enter Ext Number" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceExtNumber" runat="Server" TargetControlID="rfvExtNumber" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
           <asp:label ID="lblExtNumberValue" runat="server" Text='<%# Bind("Ext_Number") %>' mode="view"/>
        </td>
      </tr>

              
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblDID" runat="server" Text="DID"/>:</td>
        <td colspan="3">
          <asp:label ID="lblDIDValue" runat="server" Text='<%# Bind("DID_Number") %>' mode="view"/>
          <asp:TextBox ID="txtDIDNumber" mode="edit" runat="server" Text='<%# Bind("DID_Number") %>' Width="300px" MaxLength="10" class="cssTextBoxReadOnly" ReadOnly="true"  />
          <asp:RequiredFieldValidator ID="rfvDID" runat="server" ControlToValidate="txtDIDNumber" ErrorMessage="Please enter DID Number" Display="none"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="VCEDID" runat="Server" TargetControlID="rfvDID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>

      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblLocation" runat="server" Text="Location"/>:</td>
        <td colspan="3">
          <asp:label ID="lblLocationValue" runat="server" Text='<%# Bind("Location") %>' mode="view"/>
          <asp:TextBox ID="txtLocation" mode="edit" runat="server" Text='<%# Bind("Location") %>' Width="300px" MaxLength="20" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" ErrorMessage="Please enter Location" Display="none" Enabled="false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblADAccount" runat="server" Text="AD Account"/>:</td>
        <td colspan="3">
           <asp:label ID="lblADAccountValue" runat="server" Text='<%# Bind("AD_Account") %>' mode="view"/>
          <asp:TextBox ID="txtADAccount"  mode="edit" runat="server" Text='<%# Bind("AD_Account") %>' Width="300px" MaxLength="20" class="cssTextBox" />
          <asp:RequiredFieldValidator ID="rfvADAccount" runat="server" ControlToValidate="txtADAccount" ErrorMessage="Please enter AD Account" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceADAccount" runat="Server" TargetControlID="rfvADAccount" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

        </td>
      </tr>      
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblRemarks" runat="server" Text="Remarks"/>:</td>
        <td colspan="3"> 
           <asp:label ID="lblRemarksValue" runat="server" Text='<%# Bind("Remarks") %>' Width="300px" height="50px" mode="view"/>
          <asp:TextBox ID="txtRemarks" mode="edit" runat="server" Text='<%# Bind("Remarks") %>' Width="300px" MaxLength="2000" class="cssTextBox" TextMode="MultiLine" height="50px" />
        </td>
      </tr>
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/>:</td>
        <td colspan="3">
          <asp:DropDownList ID="lstStatusCode" mode="edit" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>' OnSelectedIndexChanged="lstStatusCode_SelectedIndexChanged" AutoPostBack="true"/>
        <asp:label ID="lblStatusValue" runat="server" Text='<%# Bind("Status_Desc") %>' mode="view"/>
        </td>            
      </tr>
      <asp:Panel runat="server" ID="pnlAutoCreateAccount">
        <tr  height="25px">
          <td class="cssLabel"></td>
          <td colspan="3">
             <asp:CheckBox ID="chkRCS" runat="server" Text="Create RCS Account" Checked="true" AutoPostBack="true"    />
     
               </td>            
        </tr>
        <tr  height="25px">
          <td class="cssLabel"></td>
          <td colspan="3">
            <asp:CheckBox ID="chkTravel"  runat="server" Text="Create Travel Account" Checked="true" AutoPostBack="true"   />
          </td>
        </tr>
        <tr  height="25px">
          <td class="cssLabel"></td>
          <td colspan="3">
            <asp:CheckBox ID="chkUAM"  runat="server" Text="Create UAM Account" Checked="false" AutoPostBack="true"   />
          </td>
        </tr>
      </asp:Panel>
 
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblOfficialLastDate" runat="server" Text="Official Last Date"/>:</td>
        <td valign="top" colspan="3">
          <asp:label ID="lblOfficialLastDateValue" runat="server" Text='<%# Bind("OfficialLast_Date") %>'  mode="view"/>
          <asp:TextBox ID="txtOfficialLastDate"  mode="edit" runat="server" Width="90px" MaxLength="11" text='<%# Bind("OfficialLast_Date") %>' class="cssTextBox" OnTextChanged="txtOfficialLastDate_OnTextChanged" AutoPostBack="true"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexOfficialLastDate" runat="server" PopupButtonID="imgCalOfficialLastDate" TargetControlID="txtOfficialLastDate" CssClass="cssCal"/>
          <asp:Image ID="imgCalOfficialLastDate"  mode="edit" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvOfficialLastDate" runat="server" ErrorMessage="Please enter Official Last Date in dd/mmm/yyyy format"  OnServerValidate="cvOfficialLastDate_OnServerValidate" Display="None" ControlToValidate="txtOfficialLastDate" ValidateEmptyText="true"  />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceOfficialLastDate" runat="Server" TargetControlID="cvOfficialLastDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
         </td>
      </tr> 
      <tr  height="25px">
        <td class="cssLabel"><asp:label ID="lblPhysicalLastDate" runat="server" Text="Physical Last Date"/>:</td>
        <td valign="top" colspan="3">
          <asp:label ID="lblPhysicalLastDateValue" runat="server" Text='<%# Bind("PhysicalLast_Date") %>'  mode="view"/>
          <asp:TextBox ID="txtPhysicalLastDate" runat="server" Width="90px" MaxLength="11" text='<%# Bind("PhysicalLast_Date") %>' class="cssTextBox" OnTextChanged="txtPhysicalLastDate_OnTextChanged" AutoPostBack="true" mode="edit"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexPhysicalLastDate" runat="server" PopupButtonID="imgCalPhysicalLastDate" TargetControlID="txtPhysicalLastDate" CssClass="cssCal"/>
          <asp:Image ID="imgCalPhysicalLastDate" ImageUrl="~/images/calendar/calendar.jpg" runat="server" mode="edit"/>           
          <asp:CustomValidator ID="cvPhysicalLastDate" runat="server" ErrorMessage="Please enter Physical Last Date in dd/mmm/yyyy format"  OnServerValidate="cvPhysicalLastDate_OnServerValidate" Display="None" ControlToValidate="txtPhysicalLastDate" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePhysicalLastDate" runat="Server" TargetControlID="cvPhysicalLastDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                    
        
            <% If CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox).Text <> "" Then %>  
            <asp:HiddenField ID="txtResignationEmail" runat="server" Value='<%# Bind("Enable_Resignation_Email")%>' OnValueChanged="txtResignationEmail_OnValueChanged"  />
            <asp:CheckBox ID="chkResignationEmail"  runat="server" Text="Enable Resignation Email"   AutoPostBack="true"  OnCheckedChanged ="chkResignationEmail_Changed" />
            <% End If%>  

        </td>
      </tr>

  

      </table>  
    
        
      </td>
      <td ></td>
      <td valign="top"  >
      <asp:Panel ID = "pnlTransfer" runat = "server" >
        <table>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferDate" runat="server" Text="Transfer Date"/>:</td>
                <td valign="top" colspan="3">
                    <asp:label ID="lblTransferDateValue" mode="view" runat ="server" text='<%# eval("TransferHistory.commencement_date") %>'/>
                    <asp:TextBox ID="txtTransferDate" mode="edit" text='<%# eval("TransferHistory.commencement_date") %>' runat="server" Width="90px" MaxLength="11" class="cssTextBoxMandatory" OnTextChanged="txtTransferDate_OnTextChanged" AutoPostBack="true"/>
                    <%-- Active From Validation --%>          
                    <ajaxToolkit:CalendarExtender ID="cexTransferDate" runat="server" PopupButtonID="imgCalTransferDate" TargetControlID="txtTransferDate" CssClass="cssCal"/>
                    <asp:Image ID="imgCalTransferDate"  mode="edit"  ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
                    <asp:CustomValidator ID="cvTransferDate"  ValidationGroup ="transfer" runat="server" ErrorMessage="Please enter Transfer Date in dd/mmm/yyyy format"  OnServerValidate="cvTransferDate_OnServerValidate" Display="None" ControlToValidate="txtTransferDate" ValidateEmptyText ="true" />
                    <%--<ajaxToolkit:ValidatorCalloutExtender  ID="vceTransferDate" runat="Server" TargetControlID="cvTransferDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                  --%>    <asp:RequiredFieldValidator ID="rfvTransferDate" runat="server" ControlToValidate="txtTransferDate" ErrorMessage="Please enter Transfer Date" Display="none" />
                    <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceTransferDateRequired" runat="Server" TargetControlID="rfvTransferDate" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                  --%>  </td>
            </tr>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferDepartment" runat="server" Text="Department"/>:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferDepartmentValue" mode="view" runat ="server" text='<%# eval("TransferHistory.Department_Desc") %>'/>
                    <asp:HiddenField ID="txtTransferDepartment" runat="server" Value='<%# eval("TransferHistory.Department_Code") %>' OnValueChanged="txtTransferDepartment_OnValueChanged"  />
                    <asp:DropDownList ID="lstTransferDepartment"  mode="edit" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Dept_Description" DataValueField="Dept_Code" Width="200px" class="cssDropdownMandatory" OnDataBound="lstTransferDepartment_DataBound" OnSelectedIndexChanged="lstTransferDepartment_SelectedIndexChanged" AutoPostBack="true"/>
                    <asp:RequiredFieldValidator ID="rfvTransferDepartment"  ValidationGroup ="transfer" runat="server" ControlToValidate="lstTransferDepartment" ErrorMessage="Please enter Department" Display="none"/>
                   <%-- <ajaxToolkit:ValidatorCalloutExtender ID="vceTransferDepartment" runat="Server" TargetControlID="rfvTransferDepartment" HighlightCssClass="cssTextBoxError" Width="100px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                  --%> </td>
            </tr>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferPositionType" runat="server" Text="Position Type" />:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferPositionTypevalue" mode="view" runat ="server" text='<%# eval("TransferHistory.PositionType_Desc") %>' Width ="200px"/>
                   <asp:HiddenField ID="txtTransferPositionType" runat="server"  Value='<%# eval("TransferHistory.PositionType_Code") %>' OnValueChanged="txtTransferPositionType_OnValueChanged"  />
                   <asp:DropDownList ID="lstTransferPositionType"  mode="edit" runat="server" DataSourceID="dtsPositionTypeList" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory"  OnDataBound="lstTransferPositionType_DataBound" AutoPostBack="true" />
                   <asp:RequiredFieldValidator ID="rfvTransferPositionType"  ValidationGroup ="transfer" runat="server" ControlToValidate="lstTransferPositionType" ErrorMessage="Please select Position Type" Display="none" />
                   <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceTransferPositionType" runat="Server" TargetControlID="rfvTransferPositionType" HighlightCssClass="cssTextBoxError" Width="100px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                   --%>  </td>
            </tr>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferDesignation" runat="server" Text="Position"/>:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferDesignationValue" mode="view" runat ="server" text='<%# eval("TransferHistory.Designation") %>'/>
                    <asp:TextBox ID="txtTransferDesignation" mode="edit"  runat="server" Text='<%# eval("TransferHistory.Designation") %>' Width="300px" MaxLength="100" class="cssTextBoxMandatory"  AutoPostBack="true"/>
                    <asp:RequiredFieldValidator ID="rfvTransferDesignation"  ValidationGroup ="transfer"  runat="server" ControlToValidate="txtTransferDesignation" ErrorMessage="Please enter Position" Display="none"/>
                    <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceTransferDesignation" runat="Server" TargetControlID="rfvTransferDesignation" HighlightCssClass="cssTextBoxError" Width="50px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" PopupPosition="left"  />          
                  --%> </td>
            </tr>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferReportingTo" runat="server" Text="Reporting To"/>:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferReportingToValue" mode="view" runat ="server" text='<%# eval("TransferHistory.ReportingTo_Name") %>'/>
                    <asp:HiddenField ID="txtTransferReportingTo" runat="server" Value='<%# eval("TransferHistory.ReportingTo_ID") %>' OnValueChanged="txtTransferDepartment_OnValueChanged"  />
                    <asp:DropDownList ID="lstTransferReportingTo"  mode="edit" runat="server" DataSourceID="dtsRequesterList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdownMandatory"  OnDataBound="lstTransferReportingTo_DataBound"  AutoPostBack="true"/>
                    <asp:RequiredFieldValidator ID="rfvTransferReportingTo" ValidationGroup ="transfer"  runat="server" ControlToValidate="lstTransferReportingTo" ErrorMessage="Please select Reporting To" Display="none"/>
                   <%-- <ajaxToolkit:ValidatorCalloutExtender ID="vceTransferReportingTo" runat="Server" TargetControlID="rfvTransferReportingTo" HighlightCssClass="cssTextBoxError" Width="100px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                  --%> </td>
            </tr>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferHOD" runat="server" Text="HOD"/>:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferHODValue" mode="view" runat ="server" text='<%# eval("TransferHistory.HOD_Name") %>'/>
                    <asp:HiddenField ID="txtTransferHOD" runat="server" Value='<%# eval("TransferHistory.HOD_ID") %>' OnValueChanged="txtTransferHOD_OnValueChanged"  />
                    <asp:DropDownList ID="lstTransferHOD"  mode="edit" runat="server" DataSourceID="dtsTransferHODList" DataTextField="User_Name" DataValueField="User_ID" Width="200px" class="cssDropdownMandatory" OnDataBound="lstTransferHOD_DataBound"  AutoPostBack="true"/>
                    <asp:RequiredFieldValidator ID="rfvTransferHOD"  ValidationGroup ="transfer" runat="server" ControlToValidate="lstTransferHOD" ErrorMessage="Please select HOD" Display="none"/>
                    <%--<ajaxToolkit:ValidatorCalloutExtender ID="vceTransferHOD" runat="Server" TargetControlID="rfvTransferHOD" HighlightCssClass="cssTextBoxError" Width="100px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                   --%> <br>          
                </br>
                    <asp:CheckBox ID="chkTransferFilteredByDept"  mode="edit" runat="server" Text="Filter by Department" Checked="false" AutoPostBack="true" OnCheckedChanged="chkTransferFilteredByDept_CheckedChanged"  />
                </td>
            </tr>  
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferExtNumber" runat="server" Text="Ext"/>:</td>
                <td colspan="3"> 
                    <asp:label ID="lblTransferExtNumberValue" mode="view" runat ="server" text='<%# eval("TransferHistory.Ext_Number") %>'/>
                    <asp:HiddenField ID="txtTransferExtNumber" runat="server" Value='<%# eval("TransferHistory.Ext_Number")%>' OnValueChanged="txtTransferExtNumber_OnValueChanged"/>
                    <asp:DropDownList ID="lstTransferExtNumber" mode="edit"  DataSourceID ="dtsTelpNo" runat="server"   DataTextField="Ext_No" DataValueField="Ext_No"  Width="200px"  class="cssDropdown" OnDataBound="lstTransferExtNumber_DataBound"    OnSelectedIndexChanged="lstTransferExtNumber_SelectedIndexChanged" AutoPostBack="true"/>
                    <asp:RequiredFieldValidator ID="rfvTransferExtNumber"  ValidationGroup ="transfer" runat="server" ControlToValidate="lstTransferExtNumber" ErrorMessage="Please enter Ext Number" Display="none" Enabled="false"/>
                   <%-- <ajaxToolkit:ValidatorCalloutExtender ID="vceTransferExtNumber" runat="Server" TargetControlID="rfvTransferExtNumber" HighlightCssClass="cssTextBoxError" Width="50px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
                 --%> 
                        </td>
            </tr>    
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferDIDNumber" runat="server" Text="DID"/>:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferDIDNumberValue" mode="view" runat ="server" text='<%# eval("TransferHistory.DID_Number") %>'/>
                    <asp:TextBox ID="txtTransferDIDNumber"  mode="edit" runat="server" Text='<%# Eval("TransferHistory.DID_Number")%>'  Width="300px" MaxLength="10"   class="cssTextBoxReadOnly" ReadOnly="true"  />
                    <asp:RequiredFieldValidator ID="rfvTransferDIDNumber"  ValidationGroup ="transfer"  runat="server" ControlToValidate="txtTransferDIDNumber" ErrorMessage="Please enter DID Number" Display="none" Enabled ="false" />
                     
                </td>
            </tr>
            <tr  height="25px">
                <td class="cssLabel"><asp:label ID="lblTransferLocation" runat="server" Text="Location"/>:</td>
                <td colspan="3">
                    <asp:label ID="lblTransferLocationValue" mode="view" runat ="server" text='<%# eval("TransferHistory.Location") %>'/>
                    <asp:TextBox ID="txtTransferLocation"  mode="edit" runat="server" Text='<%# eval("TransferHistory.Location") %>'  Width="300px" MaxLength="20" class="cssTextBoxMandatory"  AutoPostBack="true"/>
                    <asp:RequiredFieldValidator ID="rfvTransferLocation" ValidationGroup ="transfer"  runat="server" ControlToValidate="txtTransferLocation" ErrorMessage="Please enter Location" Display="none"/>
                   <%-- <ajaxToolkit:ValidatorCalloutExtender ID="vceTransferLocation" runat="Server" TargetControlID="rfvTransferLocation" HighlightCssClass="cssTextBoxError" Width="50px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  PopupPosition="left" /> --%>         
                </td>
            </tr>                       
        </table>
        <br />
        </asp:Panel>
  
      </td>
      </tr>

      <tr>
            <td colspan ="3" >
                <UserDefined:EmployeeEmailBrowse        id="ctrEmployeeEmailBrowse"        runat="server"/>


        </td>

        </tr>
      </table>
    </div> 
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel ID="tpApplication" runat="server" HeaderText="System Access" Width ="100%">
          <ContentTemplate>
    <div id="divEmpApp"> 
        <asp:label ID="lblAccess" runat="server" Text="Existing Access Granted" /> : <br />   
     <UserDefined:CustomGridview id="GvwApplication" runat="server"  
                        DataSourceID ="dtsApplication"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="20"
                        DataKeyNames="Application Name" 
                        AllowSorting="False"
                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                           
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        width="900px">            
            <Columns>
             <asp:BoundField DataField="Application Name" HeaderText="System Name"     HeaderStyle-HorizontalAlign="Center"/> 
             <asp:BoundField DataField="Role" HeaderText="Role"    HeaderStyle-HorizontalAlign="Center"/>  
            </Columns>        
          </UserDefined:CustomGridview>
        <br />
        <asp:label ID="lblOutstanding" runat="server" Text="Outstanding Access Requested" /> : <br />   
        <UserDefined:CustomGridview id="gvwOutstanding" runat="server"  
                        DataSourceID ="dtsOutstanding"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="30"
                        DataKeyNames="Request_Sys_No" 
                        AllowSorting="False"
                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                           
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        width="100%">            
            <Columns>
             <asp:BoundField DataField="System_Description"  HeaderText="System"        SortExpression="System_Description"  HeaderStyle-HorizontalAlign="Center" /> 
             <asp:BoundField DataField="Request_Type_Desc"   HeaderText="Request Type"  SortExpression="Request_Type_Desc"   HeaderStyle-HorizontalAlign="Center" /> 
             <asp:BoundField DataField="Status_Desc"         HeaderText="Status"        SortExpression="Status_Desc"         HeaderStyle-HorizontalAlign="Center" /> 
             <asp:BoundField DataField="Creation_Date"       HeaderText="Request Date"  SortExpression="Creation_Date"       HeaderStyle-HorizontalAlign="Center" /> 

             <asp:HyperLinkField Target="_blank" DataTextField="Navigate_URL"      HeaderText="Navigate_URL Date"  SortExpression="Navigate_URL"       HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString= "~" DataNavigateUrlFields="" Visible ="false"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="System_Code"       HeaderText="System_Code Date"  SortExpression="System_Code"       HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString= "~" DataNavigateUrlFields="Navigate_URL,System_Code,User_ID,Request_Sys_No" Visible ="false"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="User_ID"           HeaderText="User_ID"  SortExpression="User_ID"       HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString= "~" DataNavigateUrlFields="Navigate_URL,System_Code,User_ID,Request_Sys_No" Visible ="false"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="Request_Sys_No"    HeaderText="Request_Sys_No"  SortExpression="Request_Sys_No"       HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString= "~" DataNavigateUrlFields="Navigate_URL,System_Code,User_ID,Request_Sys_No" Visible ="false"/> 
         <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" >
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
              <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" /> 
            </ItemTemplate>
          </asp:TemplateField> 
           
            </Columns>        
          </UserDefined:CustomGridview>
     </div>    
        </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel ID="tpItem" runat="server" HeaderText="Item" Width ="100%">
          <ContentTemplate> 
          <div id="divEmpItem" >    
          
              <asp:label ID="lblItemIT" runat="server" Text="IT Item" />: <br /> 
              <UserDefined:CustomGridview id="gvwItemITHD" runat="server"  
                        DataSourceID ="dtsItemITHD"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="10"
                        DataKeyNames="Request_SysNo" 
                        AllowSorting="False"
                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                          
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        width="1150px">            
            <Columns>
             <asp:BoundField DataField="Request_RefNo"       HeaderText="Request Ref No"   SortExpression="Request_RefNo"      HeaderStyle-HorizontalAlign="Center" /> 
             <asp:BoundField DataField="Item_Desc"           HeaderText="Item"             SortExpression="Item_Desc"      HeaderStyle-HorizontalAlign="Center"  /> 
             <asp:BoundField DataField="ItemCategory_Desc"   HeaderText="Item Category"    SortExpression="ItemCategory_Desc"      HeaderStyle-HorizontalAlign="Center" /> 
              <asp:BoundField DataField="Item_Info"           HeaderText="Item Info"        SortExpression="Item_Info"      HeaderStyle-HorizontalAlign="Center"  HtmlEncode="false"/> 
            <%-- <asp:HyperLinkField Target="_blank" DataTextField="Quantity"            HeaderText="Quantity"         SortExpression="Quantity"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID" /> --%>
             <asp:BoundField DataField="Status_Desc"         HeaderText="Status"           SortExpression="Status"      HeaderStyle-HorizontalAlign="Center"  /> 
             <asp:BoundField DataField="Issued_Date"         HeaderText="Issued Date"      SortExpression="Issued_Date"      HeaderStyle-HorizontalAlign="Center"   ItemStyle-Width ="10%" /> 
             <asp:BoundField DataField="Return_Date"         HeaderText="Return/ Damage/ Lost Date"      SortExpression="Return_Date"      HeaderStyle-HorizontalAlign="Center"   ItemStyle-Width ="10%"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="ItemProvider_Desc"   HeaderText="Item Provider"    SortExpression="ItemProvider_Desc"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID"  Visible ="false"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="LastUpdated_Date"    HeaderText="Update Date"      SortExpression="LastUpdated_Date"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible ="false" />
           <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" >
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
              <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" /> 
            </ItemTemplate>
          </asp:TemplateField> 
              
            </Columns>        
          </UserDefined:CustomGridview>
              <br /> <br />
              <asp:label ID="lblItemHRADM" runat="server" Text="Admin Item" />: <br /> 
              <UserDefined:CustomGridview id="gvwItemHRADM" runat="server"  
                        DataSourceID ="dtsItemHRADM"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="10"
                        DataKeyNames="Request_SysNo" 
                        AllowSorting="False"
                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                          
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        width="1150px">            
            <Columns>
             <asp:BoundField DataField="Request_RefNo"       HeaderText="Request Ref No"   SortExpression="Request_RefNo"      HeaderStyle-HorizontalAlign="Center" /> 
             <asp:BoundField DataField="Item_Desc"           HeaderText="Item"             SortExpression="Item_Desc"      HeaderStyle-HorizontalAlign="Center"  /> 
             <asp:BoundField DataField="ItemCategory_Desc"   HeaderText="Item Category"    SortExpression="ItemCategory_Desc"      HeaderStyle-HorizontalAlign="Center" /> 
              <asp:BoundField DataField="Item_Info"           HeaderText="Item Info"        SortExpression="Item_Info"      HeaderStyle-HorizontalAlign="Center"  HtmlEncode="false"/> 
            <%-- <asp:HyperLinkField Target="_blank" DataTextField="Quantity"            HeaderText="Quantity"         SortExpression="Quantity"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID" /> --%>
             <asp:BoundField DataField="Status_Desc"         HeaderText="Status"           SortExpression="Status"      HeaderStyle-HorizontalAlign="Center"  /> 
             <asp:BoundField DataField="Issued_Date"         HeaderText="Issued Date"      SortExpression="Issued_Date"      HeaderStyle-HorizontalAlign="Center"   ItemStyle-Width ="10%" /> 
             <asp:BoundField DataField="Return_Date"         HeaderText="Return/ Damage/ Lost Date"      SortExpression="Return_Date"      HeaderStyle-HorizontalAlign="Center"   ItemStyle-Width ="10%"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="ItemProvider_Desc"   HeaderText="Item Provider"    SortExpression="ItemProvider_Desc"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID"  Visible ="false"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="LastUpdated_Date"    HeaderText="Update Date"      SortExpression="LastUpdated_Date"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible ="false" />
           <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" >
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
              <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" /> 
            </ItemTemplate>
          </asp:TemplateField> 
              
            </Columns>        
          </UserDefined:CustomGridview>
              <br /><br />
               <asp:label ID="lblItemCORSEC" runat="server" Text="Corporate Secretary Item" />: <br /> 
              <UserDefined:CustomGridview id="gvwItemCORSEC" runat="server"  
                        DataSourceID ="dtsItemCORSEC"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="10"
                        DataKeyNames="Request_SysNo" 
                        AllowSorting="False"
                        EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'                                          
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="cssGridView" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        width="1150px">            
            <Columns>
             <asp:BoundField DataField="Request_RefNo"       HeaderText="Request Ref No"   SortExpression="Request_RefNo"      HeaderStyle-HorizontalAlign="Center" /> 
             <asp:BoundField DataField="Item_Desc"           HeaderText="Item"             SortExpression="Item_Desc"      HeaderStyle-HorizontalAlign="Center"  /> 
             <asp:BoundField DataField="ItemCategory_Desc"   HeaderText="Item Category"    SortExpression="ItemCategory_Desc"      HeaderStyle-HorizontalAlign="Center" /> 
              <asp:BoundField DataField="Item_Info"           HeaderText="Item Info"        SortExpression="Item_Info"      HeaderStyle-HorizontalAlign="Center"  HtmlEncode="false"/> 
            <%-- <asp:HyperLinkField Target="_blank" DataTextField="Quantity"            HeaderText="Quantity"         SortExpression="Quantity"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID" /> --%>
             <asp:BoundField DataField="Status_Desc"         HeaderText="Status"           SortExpression="Status"      HeaderStyle-HorizontalAlign="Center"  /> 
             <asp:BoundField DataField="Issued_Date"         HeaderText="Issued Date"      SortExpression="Issued_Date"      HeaderStyle-HorizontalAlign="Center"   ItemStyle-Width ="10%" /> 
             <asp:BoundField DataField="Return_Date"         HeaderText="Return/ Damage/ Lost Date"      SortExpression="Return_Date"      HeaderStyle-HorizontalAlign="Center"   ItemStyle-Width ="10%"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="ItemProvider_Desc"   HeaderText="Item Provider"    SortExpression="ItemProvider_Desc"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID"  Visible ="false"/> 
             <asp:HyperLinkField Target="_blank" DataTextField="LastUpdated_Date"    HeaderText="Update Date"      SortExpression="LastUpdated_Date"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/RequestItemEntry.aspx?id={0}&eid={1}"  DataNavigateUrlFields="Request_SysNo,Employee_ID" Visible ="false" />
           <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" >
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
              <asp:LinkButton ID="btnModify" Text="View" runat="server" CausesValidation="false" Font-Underline="true" /> 
            </ItemTemplate>
          </asp:TemplateField> 
              
            </Columns>        
          </UserDefined:CustomGridview>
            </div> 
          </ContentTemplate>
        </ajaxToolkit:TabPanel>
                    
    </ajaxToolkit:TabContainer> 
        
                        
            <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteEmployee" DisplayModalPopupID="mpeDeleteEmployee"/>                   
            <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteEmployee"  runat="server" TargetControlID="btnDeleteEmployee" PopupControlID="pnlDeleteEmployee" OkControlID="btnDeleteEmployeeOK" CancelControlID="btnDeleteEmployeeCancel" BackgroundCssClass="cssPopupModalBackground" />
          
      
          <asp:Panel ID="pnlDeleteEmployee" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteEmployeeIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteEmployeeTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Confirmation,"Confirmation") %>'/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteEmployeeConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteEmployeeOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteEmployeeCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>                  
          
          <!-- Send Email -->
          <asp:Button runat="server" ID="btnPopupNoSendEmail" style="display: none" />
          <ajaxtoolkit:ModalPopupExtender ID="mpeSendEmail"  runat="server" TargetControlID="btnPopupNoSendEmail" PopupControlID="pnlSendEmail" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlSendEmail" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image ID="imgRejectDone" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
              <td><asp:Label runat="server" ID="lblSendEmailTitle" Text="Information"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center>
              <asp:Literal runat="server" ID="litSendEmail" Text="Email Notification to IT will not be sent because employee's e-mail still not provided."/>
            </center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnNoSendEmailOK" runat="server" Text="OK" class="cssButton" />
            </div>
          </asp:Panel> 

      <% If CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox).Text <> "" Then %>  
        <!-- Send Resignation Email --> 
        <ajaxToolkit:ConfirmButtonExtender ID="btnResignationEmail" runat="server" TargetControlID="btnSaveEmployee" DisplayModalPopupID="mpeResignationEmail"  /> 
          <ajaxtoolkit:ModalPopupExtender ID="mpeResignationEmail"  runat="server" TargetControlID="btnSaveEmployee"  PopupControlID="pnlResignationEmail" OkControlID="btnResignationEmailOK" CancelControlID="btnResignationEmailCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlResignationEmail" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image ID="imgResignationEmail" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
              <td><asp:Label runat="server" ID="lblResignationEmail" Text="Information"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center>
              <asp:Literal runat="server" ID="LitResignationEmail" Text="This action will send a resignation email notification."/>
            </center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnResignationEmailOK" runat="server" Text="OK" class="cssButton" />
              <asp:Button ID="btnResignationEmailCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel> 
        <% End If %>  

       
        <!--confirmation UAM access --> 
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmationUamAccess" runat="server" TargetControlID="btnUAMAccess" DisplayModalPopupID="mpeConfirmationUamAccess"  /> 
          <ajaxtoolkit:ModalPopupExtender ID="mpeConfirmationUamAccess"  runat="server" TargetControlID="btnUAMAccess"  PopupControlID="pnlConfirmationUamAccess" OkControlID="btnConfirmationUamAccessOK" CancelControlID="btnConfirmationUamAccessCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlConfirmationUamAccess" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image ID="Image1" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
              <td><asp:Label runat="server" ID="lblConfirmationUamAccess" Text="Information"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center>
              <asp:Literal runat="server" ID="litConfirmationUamAccess" Text="Do you want to continue give UAM access?"/>
            </center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnConfirmationUamAccessOK" runat="server" Text="OK" class="cssButton" />
              <asp:Button ID="btnConfirmationUamAccessCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel> 
         
      <!-- Comfirmation to transfer department popup -->     
      <asp:Button runat="server" ID="btnHiddenConfirmTransfer" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender ID="mpeTransferWarning" runat="server" TargetControlID="btnHiddenConfirmTransfer" PopupControlID="pnlConfirmTransfer" BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlConfirmTransfer" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgConfirmTransfer" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="lblConfirmTransfer" Text="Confirmation"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br />
        <center><asp:Literal runat="server" ID="litWarningMessage" Text="This employee had tendered the resignation. <br> Do you want to continue?"/></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnTransferWarningOK"      runat="server" Text="OK"     class="cssButton" OnClick="btnTransferWarningOK_Click"     CausesValidation="False"  />
          <asp:Button ID="btnTransferWarningCancel"  runat="server" Text="Cancel" class="cssButton" />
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

           
    </EditItemTemplate>

  </UserDefined:CustomFormView>

  <script type="text/javascript">
      function ValidateDate(sender, args) { 
          var txt = document.getElementById(sender.controltovalidate);
          args.IsValid = IsValidDate(txt);
      }
 
      function printDetails() {
          var html1 = $("#divEmpDetail").html();
          var html2 = $("#divEmpApp").html();
          var html3 = $("#divEmpItem").html();

          printElement(undefined, html1 + (html2 ? "<br/><br/>" + html2 : "") + (html3 ? "<br/><br/>" + html3 : ""));
      }
  </script>

</asp:Content>

