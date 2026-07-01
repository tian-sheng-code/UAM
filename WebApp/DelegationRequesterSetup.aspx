<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="DelegationRequesterSetup.aspx.vb" Inherits="DelegationRequesterSetup" ValidateRequest="false"  %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsDelegations" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetRequesterDelegations" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtRequesterID"      Name="rStrRequesterID"      Type="String" />
      <asp:ControlParameter ControlID="txtSearchRequester"  Name="rStrRequesterName"    Type="String" />
      <asp:ControlParameter ControlID="txtSearchDelegatee"  Name="rStrDelegateeName"    Type="String" />
      <asp:Parameter                                        Name="rObjMessage"          Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsListUser" runat="server" SelectMethod="GetUserList" TypeName="ApprovalManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserGroupID" DefaultValue="REQUESTER" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    <asp:ObjectDataSource ID="dtsDelegateeList" runat="server" SelectMethod="GetDelegateeList" TypeName="EmployeeManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrUserGroupID" DefaultValue="REQUESTER" Type="String" />
      <asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
      <asp:QueryStringParameter Name="rStrDepartmentCode" DefaultValue="" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

     <%-- buttons --%>
 <div class="buttons">
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
      <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" /> 
     
   </div>
 <br /><br />

  <asp:HiddenField ID="txtRequesterID"     runat="server" />
  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table  class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblSearchRequester" runat="server" Text="System Desc" /></td>
        <td style="width:300px"><asp:TextBox ID="txtSearchRequester" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSearchDelegatee" runat="server" Text="Database"/></td>
        <td style="width:300px"><asp:TextBox ID="txtSearchDelegatee" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
  <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="100"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />
 
  <%-- grid --%>
  <asp:UpdatePanel ID="udpDelegation" runat="server">
  <ContentTemplate> 
       
    <UserDefined:CustomGridview id="gvwDelegation" runat="server" 
                  DataSourceID="dtsDelegations" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Unikey" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:TemplateField HeaderText="Requester" SortExpression="Requester_Name" ItemStyle-Width ="150px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstRequester" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="150px" class="cssDropdownMandatory"    />
              <asp:HiddenField ID="txtUnikey"      runat="server"  Value='<%# Bind("Unikey") %>'/>
              <%-- System Description Validation --%>
              <asp:RequiredFieldValidator ID="rfvRequester" runat="server" ControlToValidate="lstRequester" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.RequesterRequired, "Please select Requester")%>' Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRequester" runat="Server" TargetControlID="rfvRequester"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
            </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlRequesterName" Target="_self" runat ="server" navigateurl='<%# String.Format("~/DelegationRequesterAudit.aspx?id={0}", Eval("Unikey")) %>' text='<%# Eval("Requester_Name")%>'  Width="150px" Visible='<%# Not CBool(IsInEditMode) %>' /> 
              <asp:HiddenField ID="txtRequesterID"      runat="server"  Value='<%# Bind("Requester_ID") %>'/>
              <asp:HiddenField ID="txtUnikey"      runat="server"  Value='<%# Bind("Unikey") %>'/>
              <asp:DropDownList ID="lstRequester" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="150px" class="cssDropdownMandatory"   Visible='<%# IsInEditMode %>'/>
              <%-- System Description Validation --%>
              <asp:RequiredFieldValidator ID="rfvRequester" runat="server" ControlToValidate="lstRequester" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.RequesterRequired, "Please select Requester")%>' Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceRequester" runat="Server" TargetControlID="rfvRequester"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
           </ItemTemplate>
        </asp:TemplateField> 
         <asp:TemplateField HeaderText="Delegatee" SortExpression="Delegatee_Name" ItemStyle-Width ="150px">
          <EditItemTemplate >
              <asp:DropDownList ID="lstDelegatee" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="150px" class="cssDropdownMandatory"    />
              <%-- System Description Validation --%>
              <asp:RequiredFieldValidator ID="rfvDelegatee" runat="server" ControlToValidate="lstDelegatee" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DelegateeRequired, "Please select Delegatee")%>' Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceDelegatee" runat="Server" TargetControlID="rfvDelegatee"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvDelegatee" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.RequesterCheck, "Selected Delegatee cannot be the same user as Requester")%>'  OnServerValidate="cvDelegatee_OnServerValidate" Display="None" ControlToValidate="lstDelegatee" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceDelegatee2" runat="Server" TargetControlID="cvDelegatee" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        
            </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlDelegateeName" Target="_self" runat ="server" navigateurl='<%# String.Format("~/DelegationRequesterAudit.aspx?id={0}", Eval("Unikey")) %>' text='<%# Eval("Delegatee_Name")%>'  Width="150px" Visible='<%# Not CBool(IsInEditMode) %>' /> 
              <asp:HiddenField ID="txtDelegateeID"      runat="server"  Value='<%# Bind("Delegatee_ID") %>'/>
              <asp:DropDownList ID="lstDelegatee" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID" Width="150px" class="cssDropdownMandatory"   Visible='<%# IsInEditMode %>'/>
              <%-- System Description Validation --%>
              <asp:RequiredFieldValidator ID="rfvDelegatee" runat="server" ControlToValidate="lstDelegatee" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DelegateeRequired, "Please select Delegatee")%>' Display="None" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceDelegatee" runat="Server" TargetControlID="rfvDelegatee"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
                <asp:CustomValidator ID="cvDelegateeMulti" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.RequesterCheck, "Selected Delegatee cannot be the same user as Requester")%>'  OnServerValidate="cvDelegateeMulti_OnServerValidate" Display="None" ControlToValidate="lstDelegatee" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceDelegatee2" runat="Server" TargetControlID="cvDelegateeMulti" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        
           </ItemTemplate>
        </asp:TemplateField> 
        
        <asp:TemplateField HeaderText="Delegate Period From" SortExpression="Delegate_From" ItemStyle-Width ="100px">
          <EditItemTemplate >
              <asp:TextBox ID="txtPeriodFrom" runat="server" Text='<%# Bind("Delegate_Period_From") %>' Width="100px" MaxLength="11" class="cssTextBoxMandatory" />
              <ajaxToolkit:CalendarExtender ID="cexPeriodFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtPeriodFrom" CssClass="cssCal"/>
              <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>   
              <%-- Delegate Period From Validation --%>
              <asp:RequiredFieldValidator ID="rfvPeriodFrom" runat="server" ControlToValidate="txtPeriodFrom" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DelegationPeriodFromRequired, "Please select Delegation Period From")%>' Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFrom" runat="Server" TargetControlID="rfvPeriodFrom"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvPeriodFrom" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.InvalidDate , "Invalid Date")%>'  OnServerValidate="cvPeriodFrom_OnServerValidate" Display="None" ControlToValidate="txtPeriodFrom" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFrom2" runat="Server" TargetControlID="cvPeriodFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
              <asp:HyperLink ID="hlPeriodFrom" Target="_self" runat ="server" navigateurl='<%# String.Format("~/DelegationRequesterAudit.aspx?id={0}", Eval("Unikey")) %>' text='<%# Eval("Delegate_Period_From")%>'  Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' /> 
              <asp:TextBox ID="txtPeriodFrom" runat="server" Text='<%# Bind("Delegate_Period_From") %>' Width="100px" MaxLength="11" class="cssTextBoxMandatory" Visible='<%# IsInEditMode %>'/>
              <ajaxToolkit:CalendarExtender ID="cexPeriodFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtPeriodFrom" CssClass="cssCal"/>
              <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible='<%# IsInEditMode %>'/>   
             <%-- Delegate Period From Validation --%>
              <asp:RequiredFieldValidator ID="rfvPeriodFrom" runat="server" ControlToValidate="txtPeriodFrom" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DelegationPeriodFromRequired, "Please select Delegation Period From")%>' Display="None" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFrom" runat="Server" TargetControlID="rfvPeriodFrom"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              <asp:CustomValidator ID="cvPeriodFromMulti" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.InvalidDate , "Invalid Date")%>'  OnServerValidate="cvPeriodFromMulti_OnServerValidate" Display="None" ControlToValidate="txtPeriodFrom" Enabled='<%# IsInEditMode %>'/>
              <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="Server" TargetControlID="cvPeriodFromMulti" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Delegate Period To" SortExpression="Delegate_To" ItemStyle-Width ="100px">
          <EditItemTemplate >
            <asp:TextBox ID="txtPeriodTo" runat="server" Text='<%# Bind("Delegate_Period_To") %>' Width="100px" MaxLength="11" class="cssTextBoxMandatory" />
            <ajaxToolkit:CalendarExtender ID="cexPeriodTo" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtPeriodTo" CssClass="cssCal"/>
             <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>   
              
            <%-- Delegate Period To Validation --%>
            <asp:RequiredFieldValidator ID="rfvPeriodTo" runat="server" ControlToValidate="txtPeriodTo" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DelegationPeriodToRequired, "Please select Delegation Period To")%>' Display="None" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodTo" runat="Server" TargetControlID="rfvPeriodTo"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
            <asp:CustomValidator ID="cvPeriodTo" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.InvalidDate , "Invalid Date")%>'  OnServerValidate="cvPeriodTo_OnServerValidate" Display="None" ControlToValidate="txtPeriodTo" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDODate" runat="Server" TargetControlID="cvPeriodTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </EditItemTemplate>
          <ItemTemplate >
            <asp:HyperLink ID="hlPeriodTo" Target="_self" runat ="server" navigateurl='<%# String.Format("~/DelegationRequesterAudit.aspx?id={0}", Eval("Unikey")) %>' text='<%# Eval("Delegate_Period_To")%>'  Width="100px" Visible='<%# Not CBool(IsInEditMode) %>' /> 
            <asp:TextBox ID="txtPeriodTo" runat="server" Text='<%# Bind("Delegate_Period_To") %>' Width="100px" MaxLength="11" class="cssTextBoxMandatory"  Visible='<%# IsInEditMode %>'/>
            <ajaxToolkit:CalendarExtender ID="cexPeriodTo" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtPeriodTo" CssClass="cssCal"/>
            <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Visible='<%# IsInEditMode %>'/>   
            <%-- Delegate Period To Validation --%>
            <asp:RequiredFieldValidator ID="rfvPeriodTo" runat="server" ControlToValidate="txtPeriodTo" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.DelegationPeriodToRequired , "Please select Delegation Period To")%>' Display="None" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodTo" runat="Server" TargetControlID="rfvPeriodTo"  Width="150px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
            <asp:CustomValidator ID="cvPeriodToMulti" runat="server" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.InvalidDate , "Invalid Date")%>'  OnServerValidate="cvPeriodToMulti_OnServerValidate" Display="None" ControlToValidate="txtPeriodTo" Enabled='<%# IsInEditMode %>'/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceDODate" runat="Server" TargetControlID="cvPeriodToMulti" HighlightCssClass="cssTextBoxError" Width="150px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          </ItemTemplate>
        </asp:TemplateField> 
       <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
          <HeaderTemplate >
            <asp:ImageButton ID = "btnMultiEdit"    runat="server"  ImageUrl="~/images/gridview/edit.png"     CommandName="Edit"    OnClick ="btnMultiEdit_Click"   Visible='<%# Not CBool(IsInEditMode) %>' style="display:none" />
            <asp:ImageButton ID = "btnMultiUpdate"  runat="server"  ImageUrl="~/images/gridview/ok.png"       CommandName="Update"  OnClick ="btnMultiUpdate_Click" Visible='<%# CBool(IsInEditMode) %>'  />
            <asp:ImageButton ID = "btnMultiCancel"  runat="server"  ImageUrl="~/images/gridview/cancel.png"   CommandName="Cancel"  OnClick ="btnMultiCancel_Click" Visible='<%# CBool(IsInEditMode) %>'  CausesValidation="false" />
            
          </HeaderTemplate>
          <EditItemTemplate>
              <asp:ImageButton ID = "btnUpdate" runat="server"  ImageUrl="~/images/gridview/ok.png" CommandName="Update" OnClick ="btnUpdate_Click"   />
              <asp:ImageButton ID = "btnCancel" runat="server"  ImageUrl="~/images/gridview/cancel.png" CommandName="Cancel" CausesValidation="false"/>
          </EditItemTemplate>
          <ItemTemplate >
              <asp:ImageButton ID = "btnStop" runat="server"  ImageUrl="~/images/gridview/cancel.png" OnClick ="btnStop_Click" CommandArgument='<%# Eval("Unikey") %>'   />
              <asp:ImageButton ID = "btnEdit"   runat="server"  ImageUrl="~/images/gridview/edit.png"   CommandName="Edit"  Visible='<%# Not CBool(IsInEditMode) %>' style="display:none" />
          </ItemTemplate>
        </asp:TemplateField> 
      </Columns>  
    </UserDefined:CustomGridview>
        <asp:Panel ID="pnlAddNewDelegationTitle" runat="server" Visible = "false" >
        <table>
          <tr>
            <td class="cssLabel" style="width: 358px"><asp:label ID="lblRequesterTitle" runat="server" Text="Requester"/></td>
            <td class="cssLabel" style="width: 350px"><asp:label ID="lblDelegateeTitle" runat="server" Text="Delegatee"/></td>
            <td class="cssLabel" style="width: 225px"><asp:label ID="lblDelegateFromTitle" runat="server" Text="Delegate From"/></td>
            <td class="cssLabel" style="width: 193px"><asp:label ID="lblDelegateToTile" runat="server" Text="Delegate To"/></td>
          </tr>
        </table>
      </asp:Panel>
      <asp:Panel ID="pnlAddNewDelegation" runat="server" Visible = "false" >
      <table width="100%">
      <tr>
        <td style="width: 150px">
          <asp:DropDownList ID="lstRequesterNew" runat="server" DataSourceID="dtsListUser" DataTextField="User_Name" DataValueField="User_ID"   class="cssDropdownMandatory"   AutoPostBack="true"  />
          <%-- System Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvRequesterNew" runat="server" ControlToValidate="lstRequesterNew" ErrorMessage="Please select Requester" Display="None" Enabled = "false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceRequesterNew" runat="Server" TargetControlID="rfvRequesterNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 150px">
          <asp:DropDownList ID="lstDelegateeNew" runat="server" DataTextField="User_Name" DataValueField="User_ID"   class="cssDropdownMandatory" />
          <%-- System Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDelegateeNew" runat="server" ControlToValidate="lstDelegateeNew" ErrorMessage="Please select Delegatee" Display="None" Enabled = "false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDelegateeNew" runat="Server" TargetControlID="rfvDelegateeNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          <asp:CustomValidator ID="cvDelegateeNew" runat="server" ErrorMessage="Selected Delegatee cannot be the same user as Requester"  OnServerValidate="cvDelegateeNew_OnServerValidate" Display="None" ControlToValidate="lstDelegateeNew" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDelegatee2" runat="Server" TargetControlID="cvDelegateeNew" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        
        </td>
        <td style="width: 100px">
          <asp:TextBox ID="txtPeriodFromNew" runat="server"    MaxLength="11" class="cssTextBoxMandatory" />
          <%-- Delegate Period From --%>          
          <ajaxToolkit:CalendarExtender ID="cexPeriodFromNew" runat="server" PopupButtonID="imgCalendarImage4" TargetControlID="txtPeriodFromNew" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage4" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <%-- Delegate Period From Validation --%>
          <asp:RequiredFieldValidator ID="rfvPeriodFromNew" runat="server" ControlToValidate="txtPeriodFromNew" ErrorMessage="Please select Delegation Period From" Display="None"  Enabled = "false" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFromNew" runat="Server" TargetControlID="rfvPeriodFromNew"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          <asp:CustomValidator ID="cvPeriodFromNew" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvPeriodFromNew_OnServerValidate" Display="None" ControlToValidate="txtPeriodFromNew" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFromNew2" runat="Server" TargetControlID="cvPeriodFromNew" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td style="width: 100px">
          <asp:TextBox ID="txtPeriodToNew" runat="server"    MaxLength="11" class="cssTextBoxMandatory" />
          <%-- Delegate Period To --%>          
          <ajaxToolkit:CalendarExtender ID="cexPeriodToNew" runat="server" PopupButtonID="imgCalendarImage5" TargetControlID="txtPeriodToNew" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage5" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <%-- Delegate Period To Validation --%>
          <asp:RequiredFieldValidator ID="rfvPeriodToNew" runat="server" ControlToValidate="txtPeriodToNew" ErrorMessage="Please select Delegation Period To" Display="None" Enabled = "false"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodToNew" runat="Server" TargetControlID="rfvPeriodToNew"  Width="150px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          <asp:CustomValidator ID="cvPeriodToNew" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvPeriodToNew_OnServerValidate" Display="None" ControlToValidate="txtPeriodToNew" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodToNew2" runat="Server" TargetControlID="cvPeriodToNew" HighlightCssClass="cssTextBoxError" Width="150px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
          
        </td>
        <td  style="width: 60px" align ="center" >
          <asp:ImageButton ID="btnAddDelegation" runat="server"    ImageUrl="~/images/gridview/add.png" OnClick="btnAddDelegation_Click"  />
          <asp:ImageButton ID="btnCancelDelegation" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancelDelegation_Click" CausesValidation="false" />
        </td>
      </tr>
      </table>
      </asp:Panel>
        
  <!-- popup error messages -->    
      <asp:Button runat="server" ID="btnPopupHiddenForModalErrorMessage" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeErrorMessage"  runat="server" TargetControlID="btnPopupHiddenForModalErrorMessage" PopupControlID="pnlErrorMessage"  BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlErrorMessage" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="Image1" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="lblPopupTitle" Text="Error"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Label runat="server" ID="lblPopupMessage" Text=""/></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnOK"     runat="server" Text="OK" class="cssButton"  /> 
        </div>
      </asp:Panel>     
    </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

<!-- Stop Delegation popup confirmation -->    
      <asp:Button runat="server" ID="btnPopupHiddenForModal" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeStopDelegation"  runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlStopDelegation" CancelControlID="btnStopDelegationCancel" BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlStopDelegation" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgStopDelegationIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="lblStopDelegationTitle" Text="Confirmation"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Literal runat="server" ID="litStopDelegationConfirmation" Text="Do you want to stop this delegation?"/></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnStopDelegationOK"     runat="server" Text="Stop" class="cssButton" OnClick="btnStopDelegationOK_Click" />
          <asp:Button ID="btnStopDelegationCancel" runat="server" Text="Cancel" class="cssButton" />
        </div>
      </asp:Panel>    
  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpDelegation">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>
