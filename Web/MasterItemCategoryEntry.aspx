<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterItemCategoryEntry.aspx.vb" Inherits="MasterItemCategoryEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />

  <%-- select, insert, delete, update master --%>
  <asp:ObjectDataSource ID="dtsMasterItemCategory" runat="server" DataObjectTypeName="Item" TypeName="ItemManager"
       SelectMethod="GetItemCategory"
       InsertMethod="InsertUpdateItemCategory" 
       UpdateMethod="InsertUpdateItemCategory" 
       DeleteMethod="DeleteItemCategory">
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
 
  
    <%-- select Item Provider --%>
  <asp:ObjectDataSource ID="dtsMasterItemProvider" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Form --%>
  <asp:ObjectDataSource ID="dtsMasterItemForm" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMFORM" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Item Column --%>
  <asp:ObjectDataSource ID="dtsMasterItemColumn" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMCOLUMN" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- select Control Type --%>
  <asp:ObjectDataSource ID="dtsControlType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSCONTROLTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    <%-- select Request Filter --%>
  <asp:ObjectDataSource ID="dtsRequestFilter" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMREQUESTFILTER" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
   
  <UserDefined:CustomFormView ID="frmItemCategory" runat="server" DataSourceID="dtsMasterItemCategory" style="width:100%;">

    <%-- insert item template --%>
    <InsertItemTemplate>
        <asp:HiddenField ID="txtUserID" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
 <%-- buttons --%>

        
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>


    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnSaveMasterItemCategory"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
            <asp:Button ID="btnSaveNewMasterItemCategory" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
            <asp:Button ID="btnCloseMasterItemCategory"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseMasterItemCategory_Click" />
        </div>

    </div>

     
          

                   
      <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label width="250px" ID="lblCode" runat="server" Text="Code"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Category_Code") %>' Style="width: 100%; max-width: 100px;" MaxLength="8" class="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Category_Desc") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Category_Desc_Local") %>' Style="width: 100%; max-width: 400px;" MaxLength="50" class="cssTextBox" />
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblRemarkExternal" runat="server" Text="Remark External"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtRemarkExternal" runat="server" Text='<%# Bind("Category_Remark_External") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
          <%-- Remark_External Validation
          <asp:RequiredFieldValidator ID="rfvRemark_External" runat="server" ControlToValidate="txtRemarkExternal" ErrorMessage="Please enter External Remark" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_External" runat="Server" TargetControlID="rfvRemark_External" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   --%>        
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblRemarkInternal" runat="server" Text="Remark Internal"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtRemarkInternal" runat="server" Text='<%# Bind("Category_Remark_Internal") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
          <%-- Remark_Internal Validation 
          <asp:RequiredFieldValidator ID="rfvRemark_Internal" runat="server" ControlToValidate="txtRemarkInternal" ErrorMessage="Please enter Internal Remark" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_Internal" runat="Server" TargetControlID="rfvRemark_Internal" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> --%>         
        </td>
      </tr>
      
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblItemProvider" runat="server" Text="Item Provider"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstItemProvider" runat="server" DataSourceID="dtsMasterItemProvider" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstItemProvider_DataBound" SelectedValue='<%# Bind("ItemProvider_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvItemProvider" runat="server" ControlToValidate="lstItemProvider" ErrorMessage="Please select Item Provider" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceItemProvider" runat="Server" TargetControlID="rfvItemProvider" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblItemForm" runat="server" Text="Item Form"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstItemForm" runat="server" DataSourceID="dtsMasterItemForm" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstItemForm_DataBound" SelectedValue='<%# Bind("ItemForm_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvItemForm" runat="server" ControlToValidate="lstItemForm" ErrorMessage="Please select Item Form" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceItemForm" runat="Server" TargetControlID="rfvItemForm" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblItemColumn" runat="server" Text="Item Column"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstItemColumn" runat="server" DataSourceID="dtsMasterItemColumn" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstItemColumn_DataBound" SelectedValue='<%# Bind("ItemColumn_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvItemColumn" runat="server" ControlToValidate="lstItemColumn" ErrorMessage="Please select Item Column" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceItemColumn" runat="Server" TargetControlID="rfvItemColumn" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblControlType" runat="server" Text="Control Type"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstControlType" runat="server" DataSourceID="dtsControlType" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstControlType_DataBound" SelectedValue='<%# Bind("ControlType_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvControlType" runat="server" ControlToValidate="lstControlType" ErrorMessage="Please select Control Type" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceControlType" runat="Server" TargetControlID="rfvControlType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblRequestFilter" runat="server" Text="Request Filter"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstRequestFilter" runat="server" DataSourceID="dtsRequestFilter" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstRequestFilter_DataBound" SelectedValue='<%# Bind("RequestFilter_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvRequestFilter" runat="server" ControlToValidate="lstControlType" ErrorMessage="Please select Request Filter" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestFilter" runat="Server" TargetControlID="rfvRequestFilter" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>             
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstStatusCode_DataBound" SelectedValue='<%# Bind("Status") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatusCode" ErrorMessage="Please select Status" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
      </table>      
 
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
        <asp:HiddenField ID="txtUserID" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <%-- buttons --%>

        
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>


    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnLockModeMasterItemCategory" runat="server"                      Text="Edit Mode"  class="cssButtonMid" CommandArgument="View" OnClick="btnLockModeMasterItemCategory_Click"/>
            <asp:Button ID="btnSaveMasterItemCategory"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
            <asp:Button ID="btnSaveNewMasterItemCategory"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
            <asp:Button ID="btnDeleteMasterItemCategory"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"/>      
            <asp:Button ID="btnAddNewMasterItemCategory"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMasterItemCategory_Click" />
            <asp:Button ID="btnAuditMasterItemCategory"    runat="server"                      Text="Audit"      class="cssButton"    Style="display: none" OnClick="btnAuditMasterItemCategory_Click"/>
            <asp:Button ID="btnPrintMasterItemCategory" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintMasterItemCategory_Click" class="cssButton"/>
            <asp:Button ID="btnCloseMasterItemCategory" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMasterItemCategory_Click" class="cssButton" />
        </div>

    </div>

    
          

      <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label width="250px" ID="lblCode" runat="server" Text="Code"/></td>
        <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Category_Code") %>' Style="width: 100%; max-width: 100px;" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Category_Desc") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />            
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Category_Desc_Local") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblRemarkExternal" runat="server" Text="Remark External"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtRemarkExternal" runat="server" Text='<%# Bind("Category_Remark_External") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
          <%-- Remark_External Validation
          <asp:RequiredFieldValidator ID="rfvRemark_External" runat="server" ControlToValidate="txtRemarkExternal" ErrorMessage="Please enter External Remark" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_External" runat="Server" TargetControlID="rfvRemark_External" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />    --%>       
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblRemarkInternal" runat="server" Text="Remark Internal"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtRemarkInternal" runat="server" Text='<%# Bind("Category_Remark_Internal") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
          <%-- Remark_Internal Validation 
          <asp:RequiredFieldValidator ID="rfvRemark_Internal" runat="server" ControlToValidate="txtRemarkInternal" ErrorMessage="Please enter Internal Remark" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark_Internal" runat="Server" TargetControlID="rfvRemark_Internal" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />   --%>       
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblItemProvider" runat="server" Text="Item Provider"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstItemProvider" runat="server" DataSourceID="dtsMasterItemProvider" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("ItemProvider_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvItemProvider" runat="server" ControlToValidate="lstItemProvider" ErrorMessage="Please select Item Provider" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceItemProvider" runat="Server" TargetControlID="rfvItemProvider" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblItemForm" runat="server" Text="Item Form"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstItemForm" runat="server" DataSourceID="dtsMasterItemForm" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("ItemForm_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvItemForm" runat="server" ControlToValidate="lstItemForm" ErrorMessage="Please select Item Form" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceItemForm" runat="Server" TargetControlID="rfvItemForm" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblItemColumn" runat="server" Text="Item Column"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstItemColumn" runat="server" DataSourceID="dtsMasterItemColumn" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("ItemColumn_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvItemColumn" runat="server" ControlToValidate="lstItemColumn" ErrorMessage="Please select Item Column" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceItemColumn" runat="Server" TargetControlID="rfvItemColumn" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr> 
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblControlType" runat="server" Text="Control Type"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstControlType" runat="server" DataSourceID="dtsControlType" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("ControlType_Code") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvControlType" runat="server" ControlToValidate="lstControlType" ErrorMessage="Please select Control Type" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceControlType" runat="Server" TargetControlID="rfvControlType" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblRequestFilter" runat="server" Text="Request Filter"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstRequestFilter" runat="server" DataSourceID="dtsRequestFilter" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" ondatabound="lstRequestFilter_DataBound" SelectedValue='<%# Bind("RequestFilter_Code")%>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvRequestFilter" runat="server" ControlToValidate="lstControlType" ErrorMessage="Please select Request Filter" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRequestFilter" runat="Server" TargetControlID="rfvRequestFilter" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>            
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblSequence" runat="server" Text="Sequence"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Sequence") %>' Style="width: 100%; max-width: 100px;" MaxLength="3" class="cssTextBoxMandatory" />
          <%-- Sequence Validation  --%>   
          <asp:RequiredFieldValidator ID="rfvSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence information" Display="none"/>
          <asp:RangeValidator ID="rvdSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence1" runat="Server" TargetControlID="rfvSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence2" runat="Server" TargetControlID="rvdSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
        </td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 200px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
          <%-- Validation --%>
          <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="lstStatusCode" ErrorMessage="Please select Status" Display="None" InitialValue=""/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceStatus" runat="Server" TargetControlID="rfvStatus" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>            
      </tr>
      </table>
                
      <div>
        <br />
        <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
        --%>
          
          

          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMasterItemCategory" DisplayModalPopupID="mpeDeleteMaster"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteMaster"  runat="server" TargetControlID="btnDeleteMasterItemCategory" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />
          
          <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">
                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgDeleteMasterIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblDeleteMasterTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>' CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?"/>
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                          <asp:Button ID="btnDeleteMasterOK"     runat="server" Text="Delete" class="cssButton" />
                                              <asp:Button ID="btnDeleteMasterCancel" runat="server" Text="Cancel" class="cssButton" />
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
            
    </EditItemTemplate>

  </UserDefined:CustomFormView>

</asp:Content>
