<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterEntry.aspx.vb" Inherits="MasterEntry" ValidateRequest="false" %>

<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <%-- select, insert, delete, update master --%>
    <asp:ObjectDataSource ID="dtsMaster" runat="server" DataObjectTypeName="Master" TypeName="MasterManager"
        SelectMethod="GetMaster"
        InsertMethod="InsertUpdateMaster"
        UpdateMethod="InsertUpdateMaster"
        DeleteMethod="DeleteMaster">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrCode" QueryStringField="id" Type="String" />
            <asp:QueryStringParameter Name="rStrSourceTable" QueryStringField="t" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- master status --%>
    <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- master common dropdown --%>
    <asp:Panel ID="pnlCommon1_DropDownCodeDataSource" runat="server">
        <asp:ObjectDataSource ID="dtsMasterCommon1_DropDownCodeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
            <SelectParameters>
                <asp:QueryStringParameter Name="rStrSourceTable" Type="String" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </asp:Panel>

    <asp:Panel ID="pnlCommon2_DropDownCodeDataSource" runat="server">
        <asp:ObjectDataSource ID="dtsMasterCommon2_DropDownCodeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
            <SelectParameters>
                <asp:QueryStringParameter Name="rStrSourceTable" Type="String" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </asp:Panel>

    <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster" style="width:100%;">



        <%-- insert item template --%>
        <insertitemtemplate>
    
      <asp:HiddenField ID="txtSourceTable" runat="server" Value='<%# Bind("Source_Table") %>' />  
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

        <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>

        <div class="buttons" style="margin-bottom: 7px;">

            <div class="btn-group-customize btn-group">

                <asp:Button ID="btnSaveMaster"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
                <asp:Button ID="btnSaveNewMaster" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                <asp:Button ID="btnCloseMaster"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseMaster_Click" />
      
            </div>

        </div>
       
      


      <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Style="width: 100%; max-width: 100px;" MaxLength="0" class="cssTextBoxMandatory" />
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
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr> 
      <tr class="row trRow" runat="server" id="trDescriptionLocal">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Description_Local") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
        </td>
      </tr>
      <asp:Panel runat="server" ID="pnlCommon1_DropDownCode" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon1_DropDownCode" runat="server" Text="Common DropDown Code"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="lstCommon1_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon1_DropDownCodeList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 400px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Common1_DropDown_Code") %>' OnDataBound="lstCommon1_DropDownCode_DataBound"/>
            <asp:HiddenField  ID="txtCommon1_DropDownCodeTable" runat="server" Value='<%# Bind("Common1_DropDown_Code_Table") %>' />
            <asp:HiddenField  ID="txtCommon1_DropDownCodeField" runat="server" Value='<%# Bind("Common1_DropDown_Code_Field") %>' />
            <asp:HiddenField  ID="txtCommon1_DropDownCodeFlag"  runat="server" Value='<%# Bind("Common1_DropDown_Code_Flag") %>' />
            <%-- Common Drop Down Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon1_DropDownCode" runat="server" ControlToValidate="lstCommon1_DropDownCode" ErrorMessage="Please enter Common DropDown Code information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_DropDownCode" runat="Server" TargetControlID="rfvCommon1_DropDownCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>            
        </tr>
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon2_DropDownCode" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon2_DropDownCode" runat="server" Text="Common2 DropDown Code"/></td>
          <td class="col-12 col-md-4 col-sm-6"> 
            <asp:DropDownList ID="lstCommon2_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon2_DropDownCodeList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 400px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Common2_DropDown_Code") %>' OnDataBound="lstCommon2_DropDownCode_DataBound"/>
            <asp:HiddenField  ID="txtCommon2_DropDownCodeTable" runat="server" Value='<%# Bind("Common2_DropDown_Code_Table") %>' />
            <asp:HiddenField  ID="txtCommon2_DropDownCodeField" runat="server" Value='<%# Bind("Common2_DropDown_Code_Field") %>' />
            <asp:HiddenField  ID="txtCommon2_DropDownCodeFlag"  runat="server" Value='<%# Bind("Common2_DropDown_Code_Flag") %>' />
            <%-- Common Drop Down Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon2_DropDownCode" runat="server" ControlToValidate="lstCommon2_DropDownCode" ErrorMessage="Please enter Common DropDown Code information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_DropDownCode" runat="Server" TargetControlID="rfvCommon2_DropDownCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>            
        </tr>
     </asp:Panel>
     <asp:Panel runat="server" ID="pnlCommon1_TextBox" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon1_TextBox" runat="server" Text="Common1_TextBox"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox     ID="txtCommon1_TextBox"      runat="server" Text='<%# Bind("Common1_TextBox") %>' Style="width: 100%; max-width: 100px;" MaxLength="0" class="cssTextBox" />
            <asp:HiddenField ID="txtCommon1_TextBoxField" runat="server" Value='<%# Bind("Common1_TextBox_Field") %>' />
            <asp:HiddenField ID="txtCommon1_TextBoxFlag"  runat="server" Value='<%# Bind("Common1_TextBox_Flag") %>' />
            <%-- Common1_TextBox Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon1_TextBox" runat="server" ControlToValidate="txtCommon1_TextBox" ErrorMessage="Please enter Free Text information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_TextBox" runat="Server" TargetControlID="rfvCommon1_TextBox" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon2_TextBox" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon2_TextBox" runat="server" Text="Common2_TextBox"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox     ID="txtCommon2_TextBox"      runat="server" Text='<%# Bind("Common2_TextBox") %>' Style="width: 100%; max-width: 100px;" MaxLength="0" class="cssTextBox" />
            <asp:HiddenField ID="txtCommon2_TextBoxField" runat="server" Value='<%# Bind("Common2_TextBox_Field") %>' />
            <asp:HiddenField ID="txtCommon2_TextBoxFlag"  runat="server" Value='<%# Bind("Common2_TextBox_Flag") %>' />
            <%-- Common2_TextBox Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon2_TextBox" runat="server" ControlToValidate="txtCommon2_TextBox" ErrorMessage="Please enter Free Text information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_TextBox" runat="Server" TargetControlID="rfvCommon2_TextBox" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon1_DateTime" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon1_DateTime" runat="server" Text="lblCommon1_DateTime"/></td>
           <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtCommon1_DateTime" runat="server" Width="180px" MaxLength="20" text='<%# Bind("Common1_DateTime") %>' class="datetimepicker cssTextBox"/>
            <asp:HiddenField ID="txtCommon1_DateTimeField" runat="server" Value='<%# Bind("Common1_DateTime_Field") %>' />
            <asp:HiddenField ID="txtCommon1_DateTimeFlag"  runat="server" Value='<%# Bind("Common1_DateTime_Flag") %>' />
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexCommon1_DateTime" runat="server" PopupButtonID="imgCommon1_DateTime" TargetControlID="txtCommon1_DateTime" CssClass="cssCal"/>
            <asp:Image ID="imgCommon1_DateTime" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display:none;"/>           
            <asp:RequiredFieldValidator ID="rfvCommon1_DateTime" runat="server" ControlToValidate="txtCommon1_DateTime" ErrorMessage="Please enter Date information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_DateTime" runat="Server" TargetControlID="rfvCommon1_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            <asp:CustomValidator ID="cvCommon1_DateTime" runat="server" ErrorMessage="Please enter Common1 Date in dd/mmm/yyyy HH:mm:ss format"  OnServerValidate="cvCommon1_DateTime_OnServerValidate" Display="None" ControlToValidate="txtCommon1_DateTime" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_DateTime_Format" runat="Server" TargetControlID="cvCommon1_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon2_DateTime" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon2_DateTime" runat="server" Text="lblCommon2_DateTime"/></td>
           <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtCommon2_DateTime" runat="server" Width="180px" MaxLength="20" text='<%# Bind("Common2_DateTime") %>' class="datetimepicker cssTextBox"/>
            <asp:HiddenField ID="txtCommon2_DateTimeField" runat="server" Value='<%# Bind("Common2_DateTime_Field") %>' />
            <asp:HiddenField ID="txtCommon2_DateTimeFlag"  runat="server" Value='<%# Bind("Common2_DateTime_Flag") %>' />
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexCommon2_DateTime" runat="server" PopupButtonID="imgCommon2_DateTime" TargetControlID="txtCommon2_DateTime" CssClass="cssCal"/>
            <asp:Image ID="imgCommon2_DateTime" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display:none;"/>           
            <asp:RequiredFieldValidator ID="rfvCommon2_DateTime" runat="server" ControlToValidate="txtCommon2_DateTime" ErrorMessage="Please enter Date information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_DateTime" runat="Server" TargetControlID="rfvCommon2_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            <asp:CustomValidator ID="cvCommon2_DateTime" runat="server" ErrorMessage="Please enter Common1 Date in dd/mmm/yyyy HH:mm:ss format"  OnServerValidate="cvCommon2_DateTime_OnServerValidate" Display="None" ControlToValidate="txtCommon2_DateTime" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_DateTime_Format" runat="Server" TargetControlID="cvCommon2_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            <asp:CustomValidator ID="cvCommon_DateTime_Compare" runat="server" ErrorMessage="Invalid Date Range"  OnServerValidate="cvCommon_DateTime_Compare_OnServerValidate" Display="None" ControlToValidate="txtCommon2_DateTime" Enabled="false" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon_DateTime_Compare" runat="Server" TargetControlID="cvCommon_DateTime_Compare" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td class="col-12 col-md-4 col-sm-6"> 
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      </table>      
 
      
    </insertitemtemplate>

        <%-- edit item template --%>
        <edititemtemplate>

      <asp:HiddenField ID="txtSourceTable" runat="server" Value='<%# Bind("Source_Table") %>'/>
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>

        <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>

        <div class="buttons" style="margin-bottom: 7px;">

            <div class="btn-group-customize btn-group">

                  <asp:Button ID="btnLockModeMaster" runat="server"                      Text="Edit Mode"  class="cssButtonMid" CommandArgument="View" OnClick="btnLockModeMaster_Click" CausesValidation="false"/>
                  <asp:Button ID="btnSaveMaster"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
                  <asp:Button ID="btnSaveNewMaster"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
                  <asp:Button ID="btnDeleteMaster"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"/>      
                  <asp:Button ID="btnAddNewMaster"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMaster_Click" />
                  <asp:Button ID="btnAuditMaster"    runat="server"                      Text="Audit"      class="cssButton"   Style="display: none"   OnClick="btnAuditMaster_Click"/>
                  <asp:Button ID="btnPrintMaster" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintMaster_Click" class="cssButton"/>
                  <asp:Button ID="btnCloseMaster" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMaster_Click" class="cssButton" />
      
            </div>

        </div>
      

    
      <table style="width:100%;">
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Code") %>' Style="width: 100%; max-width: 100px;" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr class="row trRow">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />            
        </td>
      </tr>
      <tr class="row trRow" runat="server" id="trDescriptionLocal">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Description_Local") %>' Style="width: 100%; max-width: 400px;" MaxLength="0" class="cssTextBox" />
        </td>
      </tr>
      <asp:Panel runat="server" ID="pnlCommon1_DropDownCode" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon1_DropDownCode" runat="server" Text="Common Drop Down Code"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="lstCommon1_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon1_DropDownCodeList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 400px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Common1_DropDown_Code") %>' OnDataBound="lstCommon1_DropDownCode_DataBound" OnPreRender="lblCommon1_DropDownCode_PreRender" AppendDataBoundItems="true">
              <asp:ListItem Value="" Text=""/>
            </asp:DropDownList>
            <asp:HiddenField  ID="txtCommon1_DropDownCodeTable" runat="server" Value='<%# Bind("Common1_DropDown_Code_Table") %>' />
            <asp:HiddenField  ID="txtCommon1_DropDownCodeField" runat="server" Value='<%# Bind("Common1_DropDown_Code_Field") %>' />
            <asp:HiddenField  ID="txtCommon1_DropDownCodeFlag"  runat="server" Value='<%# Bind("Common1_DropDown_Code_Flag") %>' />
            <%-- Common Drop Down Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon1_DropDownCode" runat="server" ControlToValidate="lstCommon1_DropDownCode" ErrorMessage="Please enter Common Drop Down Code information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_DropDownCode" runat="Server" TargetControlID="rfvCommon1_DropDownCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                    
          </td>            
        </tr>
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon2_DropDownCode" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon2_DropDownCode" runat="server" Text="Common Drop Down Code"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:DropDownList ID="lstCommon2_DropDownCode"      runat="server" DataSourceID="dtsMasterCommon2_DropDownCodeList" DataTextField="Description" DataValueField="Code" Style="width: 100%; max-width: 400px;" class="cssDropdownMandatory" SelectedValue='<%# Bind("Common2_DropDown_Code") %>' OnDataBound="lstCommon2_DropDownCode_DataBound" OnPreRender="lblCommon2_DropDownCode_PreRender" AppendDataBoundItems="true">
              <asp:ListItem Value="" Text=""/>
            </asp:DropDownList>
            <asp:HiddenField  ID="txtCommon2_DropDownCodeTable" runat="server" Value='<%# Bind("Common2_DropDown_Code_Table") %>' />
            <asp:HiddenField  ID="txtCommon2_DropDownCodeField" runat="server" Value='<%# Bind("Common2_DropDown_Code_Field") %>' />
            <asp:HiddenField  ID="txtCommon2_DropDownCodeFlag"  runat="server" Value='<%# Bind("Common2_DropDown_Code_Flag") %>' />
            <%-- Common Drop Down Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon2_DropDownCode" runat="server" ControlToValidate="lstCommon2_DropDownCode" ErrorMessage="Please enter Common Drop Down Code information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_DropDownCode" runat="Server" TargetControlID="rfvCommon2_DropDownCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                    
          </td>            
        </tr>
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon1_TextBox" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon1_TextBox" runat="server" Text="Common1_TextBox"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox     ID="txtCommon1_TextBox"      runat="server" Text='<%# Bind("Common1_TextBox") %>' Style="width: 100%; max-width: 100px;" MaxLength="0" class="cssTextBox" />
            <asp:HiddenField ID="txtCommon1_TextBoxField" runat="server" Value='<%# Bind("Common1_TextBox_Field") %>' />
            <asp:HiddenField ID="txtCommon1_TextBoxFlag"  runat="server" Value='<%# Bind("Common1_TextBox_Flag") %>' />
            <%-- Common1_TextBox Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon1_TextBox" runat="server" ControlToValidate="txtCommon1_TextBox" ErrorMessage="Please enter Free Text information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_TextBox" runat="Server" TargetControlID="rfvCommon1_TextBox" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon2_TextBox" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon2_TextBox" runat="server" Text="Common2_TextBox"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox     ID="txtCommon2_TextBox"      runat="server" Text='<%# Bind("Common2_TextBox") %>' Style="width: 100%; max-width: 100px;" MaxLength="0" class="cssTextBox" />
            <asp:HiddenField ID="txtCommon2_TextBoxField" runat="server" Value='<%# Bind("Common2_TextBox_Field") %>' />
            <asp:HiddenField ID="txtCommon2_TextBoxFlag"  runat="server" Value='<%# Bind("Common2_TextBox_Flag") %>' />
            <%-- Common2_TextBox Validation --%>
            <asp:RequiredFieldValidator ID="rfvCommon2_TextBox" runat="server" ControlToValidate="txtCommon2_TextBox" ErrorMessage="Please enter Free Text information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_TextBox" runat="Server" TargetControlID="rfvCommon2_TextBox" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon1_DateTime" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon1_DateTime" runat="server" Text="lblCommon1_DateTime"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtCommon1_DateTime" runat="server" Width="180px" MaxLength="20" text='<%# Bind("Common1_DateTime") %>' class="cssTextBox datetimepicker"/>
            <asp:HiddenField ID="txtCommon1_DateTimeField" runat="server" Value='<%# Bind("Common1_DateTime_Field") %>' />
            <asp:HiddenField ID="txtCommon1_DateTimeFlag"  runat="server" Value='<%# Bind("Common1_DateTime_Flag") %>' />
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexCommon1_DateTime" runat="server" PopupButtonID="imgCommon1_DateTime" TargetControlID="txtCommon1_DateTime" CssClass="cssCal"/>
            <asp:Image ID="imgCommon1_DateTime" ImageUrl="~/images/calendar/calendar.jpg" runat="server" style="display:none;" />           
            <asp:RequiredFieldValidator ID="rfvCommon1_DateTime" runat="server" ControlToValidate="txtCommon1_DateTime" ErrorMessage="Please enter Date information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_DateTime" runat="Server" TargetControlID="rfvCommon1_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            <asp:CustomValidator ID="cvCommon1_DateTime" runat="server" ErrorMessage="Please enter Date in dd/mmm/yyyy HH:mm:ss format"  OnServerValidate="cvCommon1_DateTime_OnServerValidate" Display="None" ControlToValidate="txtCommon1_DateTime" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon1_DateTime_Format" runat="Server" TargetControlID="cvCommon1_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <asp:Panel runat="server" ID="pnlCommon2_DateTime" Visible="false">
        <tr class="row trRow">
          <td class="cssLabel col-12 col-sm-6 inlineLabel">
              <asp:label ID="lblCommon2_DateTime" runat="server" Text="lblCommon2_DateTime"/></td>
          <td class="col-12 col-md-4 col-sm-6">
            <asp:TextBox ID="txtCommon2_DateTime" runat="server" Width="180px" MaxLength="20" text='<%# Bind("Common2_DateTime") %>' class="cssTextBox datetimepicker"/>
            <asp:HiddenField ID="txtCommon2_DateTimeField" runat="server" Value='<%# Bind("Common2_DateTime_Field") %>' />
            <asp:HiddenField ID="txtCommon2_DateTimeFlag"  runat="server" Value='<%# Bind("Common2_DateTime_Flag") %>' />
            <%-- Active From Validation --%>          
            <ajaxToolkit:CalendarExtender ID="cexCommon2_DateTime" runat="server" PopupButtonID="imgCommon2_DateTime" TargetControlID="txtCommon2_DateTime" CssClass="cssCal"/>
            <asp:Image ID="imgCommon2_DateTime" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display:none;" />           
            <asp:RequiredFieldValidator ID="rfvCommon2_DateTime" runat="server" ControlToValidate="txtCommon2_DateTime" ErrorMessage="Please enter Date information" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_DateTime" runat="Server" TargetControlID="rfvCommon2_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            <asp:CustomValidator ID="cvCommon2_DateTime" runat="server" ErrorMessage="Please enter Date in dd/mmm/yyyy HH:mm:ss format"  OnServerValidate="cvCommon2_DateTime_OnServerValidate" Display="None" ControlToValidate="txtCommon2_DateTime" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon2_DateTime_Format" runat="Server" TargetControlID="cvCommon2_DateTime" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
            <asp:CustomValidator ID="cvCommon_DateTime_Compare" runat="server" ErrorMessage="Invalid Date Range"  OnServerValidate="cvCommon_DateTime_Compare_OnServerValidate" Display="None" ControlToValidate="txtCommon2_DateTime" Enabled="false" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceCommon_DateTime_Compare" runat="Server" TargetControlID="cvCommon_DateTime_Compare" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          </td>
        </tr>      
      </asp:Panel>
      <tr class="row trRow" runat="server" id="trSequence">
        <td class="cssLabel col-12 col-sm-6 inlineLabel">
            <asp:label ID="lblSequence" runat="server" Text="Sequence"/></td>
        <td class="col-12 col-md-4 col-sm-6">
          <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Sequence") %>' Style="width: 100%; max-width: 100px;" MaxLength="3" class="cssTextBoxMandatory" />
          <%-- Sequence Validation --%>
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
          <!--<asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Status") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />-->
        </td>            
      </tr>
      </table>
                
   
        <%-- 
        <asp:UpdatePanel ID="udpMaster" runat="server">
        <ContentTemplate> 
        --%>
          
           <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMaster" DisplayModalPopupID="mpeDeleteMaster"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteMaster"  runat="server" TargetControlID="btnDeleteMaster" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />

            <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none;">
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
                                    <asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?" />
                                 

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

    
            
    </edititemtemplate>

    </UserDefined:CustomFormView>

</asp:Content>
