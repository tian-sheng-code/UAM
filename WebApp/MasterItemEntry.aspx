<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="MasterItemEntry.aspx.vb" Inherits="MasterItemEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select, insert, delete, update master --%>
  <asp:ObjectDataSource ID="dtsMasterItem" runat="server" DataObjectTypeName="Item" TypeName="ItemManager"
       SelectMethod="GetItem"
       InsertMethod="InsertUpdateItem" 
       UpdateMethod="InsertUpdateItem" 
       DeleteMethod="DeleteItem">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
  <%-- master status --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Category --%>
  <asp:ObjectDataSource ID="dtsItemCategory" runat="server" SelectMethod="GetItemCategoriesForDropdown" TypeName="ItemManager">
  </asp:ObjectDataSource>

  <%-- select Item Approval Mgt --%>
  <asp:ObjectDataSource ID="dtsApprovalMgt" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMAPPROVALMGT" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Bank Token Company --%>
  <asp:ObjectDataSource ID="dtsCompany" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMCORPSECCOMPANY" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Bank Token Bank --%>
  <asp:ObjectDataSource ID="dtsBank" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMCORPSECBANK" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Bank Token Rights --%>
  <asp:ObjectDataSource ID="dtsRights" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMCORPSECTOKENRIGHT" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  
  <%-- select Cabinet Key Location --%>
  <asp:ObjectDataSource ID="dtsLocation" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMKEYLOCATION" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Cabinet Key Type --%>
  <asp:ObjectDataSource ID="dtsType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMKEYTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Cabinet Key Name --%>
  <asp:ObjectDataSource ID="dtsName" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERCUSTOMKEYNAME" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    <%-- select system --%>
  <asp:ObjectDataSource ID="dtsMasterSystem" runat="server" SelectMethod="GetMasterSystemForDropdown" TypeName="SystemAccessManager">    
  </asp:ObjectDataSource>
 
  
  
  <UserDefined:CustomFormView ID="frmItemEntry" runat="server" DataSourceID="dtsMasterItem">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <%-- buttons --%>
     <div class="buttons">
      
        <asp:Label ID="lblPageTitle" runat="server" Text="Master Item Entry Screen" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnSaveMasterItem"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewMasterItem" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseMasterItem"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseMasterItem_Click" />
     </div>      
           
         <br /><br />      
      <table>
      
        <tr>
          <td class="cssLabel"><asp:label width="250px" ID="lblItemCategory" runat="server" Text="Item Category"/></td>
          <td>
            <asp:DropDownList ID="lstItemCategory" runat="server" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstItemCategory_DataBound" OnSelectedIndexChanged="lstItemCategory_SelectedIndexChanged" SelectedValue='<%# Bind("Category_Code") %>' AutoPostBack="True" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvItemCategory" runat="server" ControlToValidate="lstItemCategory" ErrorMessage="Please select Item Category" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemCategory" runat="Server" TargetControlID="rfvItemCategory" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
      
        <tr>
          <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
          <td>
            <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
            <%-- Code Validation --%>
            <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
            <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          </td>
        </tr>
      
        <tr>
          <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
          <td>
            <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Desc") %>' Width="450px" MaxLength="50" class="cssTextBox" />
            <%-- Description Validation
            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />           --%>
          </td>
        </tr>
      
        <tr>
          <td class="cssLabel"><asp:label ID="lblRemarkExternal" runat="server" Text="Remark External"/></td>
          <td>
            <asp:TextBox ID="txtRemarkExternal" runat="server" Text='<%# Bind("Remark_External") %>' Width="450px" MaxLength="0" class="cssTextBox" />
            <%-- Remark_External Validation
            <asp:RequiredFieldValidator ID="rfvRemark_External" runat="server" ControlToValidate="txtRemarkExternal" ErrorMessage="Please enter External Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_External" runat="Server" TargetControlID="rfvRemark_External" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />   --%>        
          </td>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblRemarkInternal" runat="server" Text="Remark Internal"/></td>
          <td>
            <asp:TextBox ID="txtRemarkInternal" runat="server" Text='<%# Bind("Remark_Internal") %>' Width="450px" MaxLength="0" class="cssTextBox" />
            <%-- Remark_Internal Validation 
            <asp:RequiredFieldValidator ID="rfvRemark_Internal" runat="server" ControlToValidate="txtRemarkInternal" ErrorMessage="Please enter Internal Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_Internal" runat="Server" TargetControlID="rfvRemark_Internal" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" /> --%>         
          </td>
        </tr>
      
        <tr>
          <td class="cssLabel"><asp:label ID="lblItemApprovalMgt" runat="server" Text="Item Approval Manager"/></td>
          <td>
            <asp:DropDownList ID="lstItemApprovalMgt" runat="server" DataSourceID="dtsApprovalMgt" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown" ondatabound="lstItemApprovalMgt_DataBound" SelectedValue='<%# Bind("ItemApprovalMgt_Code") %>'/>
            <%-- Validation
            <asp:RequiredFieldValidator ID="rfvItemApprovalMgt" runat="server" ControlToValidate="lstItemApprovalMgt" ErrorMessage="Please select Item Approval Manager" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemApprovalMgt" runat="Server" TargetControlID="rfvItemApprovalMgt" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" /> --%>
          </td>            
        </tr> 
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblTotalQuantity" runat="server" Text="Total Quantity"/></td>
          <td>
            <asp:TextBox ID="txtTotalQuantity" runat="server" Text='<%# Bind("Total_Quantity") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
            <%-- Sequence Validation  --%>   
            <asp:RequiredFieldValidator ID="rfvTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity" Display="none"/>
            <asp:RangeValidator ID="rvdTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="0" Type="Integer" Display="none"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity1" runat="Server" TargetControlID="rfvTotalQuantity" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity2" runat="Server" TargetControlID="rvdTotalQuantity" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" /> 
          </td>
        </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblSystem" runat="server" Text="System"/></td>
        <td>
          <asp:DropDownList ID="lstSystem" runat="server" DataSourceID="dtsMasterSystem" DataTextField="System_Description" DataValueField="System_Code" Width="200px" class="cssDropdown" ondatabound="lstSystem_DataBound"  SelectedValue='<%# Bind("System_Code") %>' CssClass="cssDropdownReadOnly" Enabled ="false"  />
            </td>            
      </tr>    
        <tr>
          <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
          <td>
            <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstStatusCode_DataBound" SelectedValue='<%# Bind("Status") %>'/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatusCode" ErrorMessage="Please select Status" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr>
        
      </table>      
      
      <div style="height: 20px"></div>
      
      <asp:Panel ID="pnlNewCustomDown" runat="server" Visible="false">
       <table>
       
        <asp:Label ID="lblBankToken" runat="server" Text="Bank Token" CssClass="cssScreenTitle"/><br><br>
      
        <td class="cssLabel"><asp:label width="250px" ID="lblCompany" runat="server" Text="Company"/></td>
          <td>
            <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsCompany" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstCompany_DataBound" SelectedValue='<%# Bind("ItemCustom_Company_Value") %>' OnSelectedIndexChanged ="SetBankTokenDescription"  AutoPostBack ="true"/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="lstCompany" ErrorMessage="Please select Company" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCompany" runat="Server" TargetControlID="rfvCompany" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
        <tr>
          <td class="cssLabel"><asp:label ID="lblBank" runat="server" Text="Bank"/></td>
          <td>
            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstBank_DataBound" SelectedValue='<%# Bind("ItemCustom_Bank_Value") %>'  OnSelectedIndexChanged ="SetBankTokenDescription" AutoPostBack ="true"/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
        <tr>
          <td class="cssLabel"><asp:label ID="lblRights" runat="server" Text="Rights"/></td>
          <td>
            <asp:DropDownList ID="lstRights" runat="server" DataSourceID="dtsRights" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstRights_DataBound" SelectedValue='<%# Bind("ItemCustom_Rights_Value") %>'  OnSelectedIndexChanged ="SetBankTokenDescription"  AutoPostBack ="true"/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvRights" runat="server" ControlToValidate="lstRights" ErrorMessage="Please select Rights" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRights" runat="Server" TargetControlID="rfvRights" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
       
       </table>
      </asp:Panel>
                             
        
        
      <asp:Panel ID="pnlCustomCabKey" runat="server" Visible="false">
       <table>
       
        <asp:Label ID="lblCabinetKey" runat="server" Text="Key" CssClass="cssScreenTitle"/><br><br>
      
        <tr>
          <td class="cssLabel"><asp:label ID="lblName" runat="server" Text="Name"/></td>
          <td>
            <asp:DropDownList ID="lstName" runat="server" DataSourceID="dtsName" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstName_DataBound" SelectedValue='<%# Bind("ItemCustom_Name_Value") %>'  OnSelectedIndexChanged ="SetCabinetKeyDescription"  AutoPostBack ="true"/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="lstName" ErrorMessage="Please select Name" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceName" runat="Server" TargetControlID="rfvName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
       
        <tr>
          <td class="cssLabel"><asp:label ID="lblType" runat="server" Text="Type"/></td>
          <td>
            <asp:DropDownList ID="lstType" runat="server" DataSourceID="dtsType" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstType_DataBound" SelectedValue='<%# Bind("ItemCustom_Type_Value") %>'  OnSelectedIndexChanged ="SetCabinetKeyDescription" AutoPostBack ="true"/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvType" runat="server" ControlToValidate="lstType" ErrorMessage="Please select Type" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceType" runat="Server" TargetControlID="rfvType" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 

        <td class="cssLabel"><asp:label width="250px" ID="lblLocation" runat="server" Text="Location"/></td>
          <td>
            <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstLocation_DataBound" SelectedValue='<%# Bind("ItemCustom_Location_Value") %>' OnSelectedIndexChanged ="SetCabinetKeyDescription"  AutoPostBack ="true"/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
       </table>
      </asp:Panel>
           
    
      
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtItemCategoryCode" runat="server" Value='<%# Bind("Category_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
       <%-- buttons --%>
     <div class="buttons">
      
        <asp:Label ID="lblPageTitle" runat="server" Text="Master Item Entry Screen" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnLockModeMasterItem" runat="server"                      Text="Edit Mode"  class="cssButtonMid" CommandArgument="View" OnClick="btnLockModeMasterItem_Click" CausesValidation ="false" />
        <asp:Button ID="btnSaveMasterItem"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
        <asp:Button ID="btnSaveNewMasterItem"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnDeleteMasterItem"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"  CausesValidation ="false" />      
        <asp:Button ID="btnAddNewMasterItem"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMasterItem_Click" />
        <asp:Button ID="btnAuditMasterItem"    runat="server"                      Text="Audit"      class="cssButton"                        OnClick="btnAuditMasterItem_Click" Style="display: none"/>
        <asp:Button ID="btnPrintMasterItem" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintMasterItem_Click" class="cssButton"/>
        <asp:Button ID="btnCloseMasterItem" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMasterItem_Click" class="cssButton" />
     </div>      
         
         <br /><br />      
        
        <table>
      
        <tr>
          <td class="cssLabel"><asp:label  width="250px" ID="lblItemCategory" runat="server" Text="Item Category"/></td>
          
          <td><asp:TextBox ID="txtItemCategory" runat="server" Text='<%# Bind("Category_Desc") %>' Width="200px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
          <%--
          <td><asp:DropDownList ID="lstItemCategory" runat="server" ReadOnly="true" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownReadOnly" ondatabound="lstItemCategory_DataBound" OnSelectedIndexChanged="lstItemCategory_SelectedIndexChanged" SelectedValue='<%# Bind("Category_Code") %>' AutoPostBack="True" /></td>
            --%>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
          <td><asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
          <td>
            <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Desc") %>' Width="450px" MaxLength="50" class="cssTextBox" />
            <%-- Description Validation 
            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />  --%>          
          </td>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblRemarkExternal" runat="server" Text="Remark External"/></td>
          <td>
            <asp:TextBox ID="txtRemarkExternal" runat="server" Text='<%# Bind("Remark_External") %>' Width="450px" MaxLength="0" class="cssTextBox" />
            <%-- Remark_External Validation
            <asp:RequiredFieldValidator ID="rfvRemark_External" runat="server" ControlToValidate="txtRemarkExternal" ErrorMessage="Please enter External Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_External" runat="Server" TargetControlID="rfvRemark_External" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />    --%>       
          </td>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblRemarkInternal" runat="server" Text="Remark Internal"/></td>
          <td>
            <asp:TextBox ID="txtRemarkInternal" runat="server" Text='<%# Bind("Remark_Internal") %>' Width="450px" MaxLength="0" class="cssTextBox" />
            <%-- Remark_Internal Validation 
            <asp:RequiredFieldValidator ID="rfvRemark_Internal" runat="server" ControlToValidate="txtRemarkInternal" ErrorMessage="Please enter Internal Remark" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_Internal" runat="Server" TargetControlID="rfvRemark_Internal" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />   --%>       
          </td>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblItemApprovalMgt" runat="server" Text="Item Approval Manager"/></td>
          <td>
            <asp:HiddenField ID="txtItemApprovalMgt" runat="server" Value='<%# Bind("ItemApprovalMgt_Code") %>' OnValueChanged="txtItemApprovalMgt_OnValueChanged"  />
            <asp:DropDownList ID="lstItemApprovalMgt" runat="server" DataSourceID="dtsApprovalMgt" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown" ondatabound="lstItemApprovalMgt_DataBound" OnSelectedIndexChanged ="lstItemApprovalMgt_SelectedIndexChanged" AutoPostBack ="true"  />
            <%-- Validation
            <asp:RequiredFieldValidator ID="rfvItemApprovalMgt" runat="server" ControlToValidate="lstItemApprovalMgt" ErrorMessage="Please select Item Approval Manager" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemApprovalMgt" runat="Server" TargetControlID="rfvItemApprovalMgt" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" /> --%>
          </td>            
        </tr> 
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblTotalQuantity" runat="server" Text="Total Quantity"/></td>
          <td>
            <asp:TextBox ID="txtTotalQuantity" runat="server" Text='<%# Bind("Total_Quantity") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
            <%-- Sequence Validation  --%>   
            <asp:RequiredFieldValidator ID="rfvTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity" Display="none"/>
            <asp:RangeValidator ID="rvdTotalQuantity" runat="server" ControlToValidate="txtTotalQuantity" ErrorMessage="Please enter Total Quantity between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="0" Type="Integer" Display="none"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity1" runat="Server" TargetControlID="rfvTotalQuantity" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <ajaxToolkit:ValidatorCalloutExtender ID="vceTotalQuantity2" runat="Server" TargetControlID="rvdTotalQuantity" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" /> 
          </td>
        </tr>
        
        <tr>
        <td class="cssLabel"><asp:label ID="lblSystem" runat="server" Text="System"/></td>
        <td>
            <asp:HiddenField ID="txtSystem" runat="server" Value='<%# Bind("System_Code") %>' OnValueChanged="txtSystem_OnValueChanged"  />
          <asp:DropDownList ID="lstSystem" runat="server" DataSourceID="dtsMasterSystem" DataTextField="System_Description" DataValueField="System_Code" Width="200px" class="cssDropdown" ondatabound="lstSystem_DataBound"  />
        </td>            
        </tr>   
            
        <tr>
          <td class="cssLabel"><asp:label ID="lblSequence" runat="server" Text="Sequence"/></td>
          <td>
            <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Sequence") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
            <%-- Sequence Validation  --%>   
            <asp:RequiredFieldValidator ID="rfvSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence information" Display="none"/>
            <asp:RangeValidator ID="rvdSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence1" runat="Server" TargetControlID="rfvSequence" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
            <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence2" runat="Server" TargetControlID="rvdSequence" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" /> 
          </td>
        </tr>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
          <td>
            <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatusCode" ErrorMessage="Please select Status" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr>
      </table>
      
      <div style="height: 20px"></div>
      
      <asp:Panel ID="pnlCustomDown" runat="server" Visible="false" >
       <table>
       
        <asp:Label ID="lblBankToken" runat="server" Text="Bank Token" CssClass="cssScreenTitle"/><br><br>
        
        <tr>
          <td class="cssLabel"><asp:label width="250px" ID="lblCompany" runat="server" Text="Company"/></td>
          <td>
            <asp:HiddenField ID="txtCompany" runat="server" Value='<%# bind("ItemCustom_Company_Value") %>' OnValueChanged="txtCompany_OnValueChanged"  />
            <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsCompany" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstCompany_DataBound"   OnSelectedIndexChanged ="SetBankTokenDescription" AutoPostBack="true" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="lstCompany" ErrorMessage="Please select Company" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCompany" runat="Server" TargetControlID="rfvCompany" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
        <tr>
          <td class="cssLabel"><asp:label ID="lblBank" runat="server" Text="Bank"/></td>
          <td>
          
            <asp:HiddenField ID="txtBank" runat="server" Value='<%# bind("ItemCustom_Bank_Value") %>' OnValueChanged="txtBank_OnValueChanged"  />
            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsBank" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstBank_DataBound"   OnSelectedIndexChanged ="SetBankTokenDescription"  AutoPostBack="true" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvBank" runat="server" ControlToValidate="lstBank" ErrorMessage="Please select Bank" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceBank" runat="Server" TargetControlID="rfvBank" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
        <tr>
          <td class="cssLabel"><asp:label ID="lblRights" runat="server" Text="Rights"/></td>
          <td>
            <asp:HiddenField ID="txtRights" runat="server" Value='<%# bind("ItemCustom_Rights_Value") %>' OnValueChanged="txtRights_OnValueChanged"  />
            <asp:DropDownList ID="lstRights" runat="server" DataSourceID="dtsRights" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstRights_DataBound"   OnSelectedIndexChanged ="SetBankTokenDescription"  AutoPostBack="true" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvRights" runat="server" ControlToValidate="lstRights" ErrorMessage="Please select Rights" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRights" runat="Server" TargetControlID="rfvRights" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 
         
       </table>
      </asp:Panel>
      
      
      <asp:Panel ID="pnlCustomCabKey" runat="server" Visible="false" >
       <table>
       
        <asp:Label ID="lblCabinetKey" runat="server" Text="Key" CssClass="cssScreenTitle"/><br><br>
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblName" runat="server" Text="Name"/></td>
          <td>
            <asp:HiddenField ID="txtName" runat="server" Value='<%# bind("ItemCustom_Name_Value") %>' OnValueChanged="txtName_OnValueChanged"  />
            <asp:DropDownList ID="lstName" runat="server" DataSourceID="dtsName" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstName_DataBound"   OnSelectedIndexChanged ="SetCabinetKeyDescription"  AutoPostBack="true" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="lstName" ErrorMessage="Please select Name" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceName" runat="Server" TargetControlID="rfvName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr>  
        
        <tr>
          <td class="cssLabel"><asp:label ID="lblType" runat="server" Text="Type"/></td>
          <td>
          
            <asp:HiddenField ID="txtType" runat="server" Value='<%# bind("ItemCustom_Type_Value") %>' OnValueChanged="txtType_OnValueChanged"  />
            <asp:DropDownList ID="lstType" runat="server" DataSourceID="dtsType" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstType_DataBound"   OnSelectedIndexChanged ="SetCabinetKeyDescription"  AutoPostBack="true" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvType" runat="server" ControlToValidate="lstType" ErrorMessage="Please select Type" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceType" runat="Server" TargetControlID="rfvType" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 

        <tr>
          <td class="cssLabel"><asp:label width="250px" ID="lblLocation" runat="server" Text="Location"/></td>
          <td>
            <asp:HiddenField ID="txtLocation" runat="server" Value='<%# bind("ItemCustom_Location_Value") %>' OnValueChanged="txtLocation_OnValueChanged"  />
            <asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocation" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstLocation_DataBound"   OnSelectedIndexChanged ="SetCabinetKeyDescription" AutoPostBack="true" />
            <%-- Validation --%>
            <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="lstLocation" ErrorMessage="Please select Location" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceLocation" runat="Server" TargetControlID="rfvLocation" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </td>            
        </tr> 

         
       </table>
      </asp:Panel>
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
        --%>
          
          
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMasterItem" DisplayModalPopupID="mpeDeleteMaster"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteMaster"  runat="server" TargetControlID="btnDeleteMasterItem" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteMasterIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteMasterTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteMasterOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteMasterCancel" runat="server" Text="Cancel" class="cssButton" />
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
