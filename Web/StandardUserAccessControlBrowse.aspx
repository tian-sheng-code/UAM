<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="StandardUserAccessControlBrowse.aspx.vb" Inherits="StandardUserAccessControlBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- Datasource: Gridview --%>
  <asp:ObjectDataSource ID="dtsAccessControl" runat="server" TypeName="StandardUserManager" DataObjectTypeName="StandardUser" SelectMethod="GetAccessControls" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchObject"        Name="rStrObjectDesc"    Type="String" />
      <asp:ControlParameter ControlID="lstSearchType"          Name="rStrUserGroupType" Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtSearchUserGroupID"   Name="rStrUserGroupID"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserGroupName" Name="rStrUserGroupName" Type="String" />
      <asp:ControlParameter ControlID="lstSearchAccessValue"   Name="rStrAccessValue"   Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                           Name="rObjMessage"       Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <%-- Datasource: Type --%>
  <asp:ObjectDataSource ID="dtsAccessControlUserGroupTypeList" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSACCESSCONTROLUSERGROUPTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- Datasource: Access Value --%>
  <asp:ObjectDataSource ID="dtsAccessControlValueList" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSACCESSCONTROLVALUE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
  <%-- Page Title --%>
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br />
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />

  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" style="display:none;" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table>
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table> 
      <table style="width:100%">
      <tr valign="top">
        <td>
          <%-- search: Object's search attributes--%>              
          <table style="margin-top:10px">
          <tr>
            <td style="width:150px"><asp:Label ID="lblObject" runat="server" Text="Object"/></td>
            <td  style="width:350px"><asp:TextBox ID="txtSearchObject" runat="server" class="cssTextBox" Width="300px" MaxLength="255" /></td>
          </tr>
          <tr>
            <td style="width:150px"><asp:Label ID="lblAccessValue" runat="server" Text="Access Value"/></td>
            <td  style="width:350px"><asp:DropDownList ID="lstSearchAccessValue" runat="server" DataSourceID="dtsAccessControlValueList" DataTextField="Description" DataValueField="Code"  Width="304px" class="cssDropdown" /></td>
          </tr>      
          <tr>
            <td></td>
            <td></td>
          </tr>      
          </table> 
        </td>
        <td style="width:30px"></td>
        <td>
          <%-- search: User / Group's search attributes--%>  
          <table style="margin-top:10px">
          <tr>
            <td style="width:150px"><asp:Label ID="lblType" runat="server" Text="Type"/></td>
            <td style="width:350px"><asp:DropDownList ID="lstSearchType" runat="server" DataSourceID="dtsAccessControlUserGroupTypeList" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" /></td>
          </tr>
          <tr>
            <td style="width:150px"><asp:Label ID="lblUserGroupID" runat="server" Text="User / Group ID"/></td>
            <td style="width:350px"><asp:TextBox ID="txtSearchUserGroupID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
          </tr>
          <tr>
            <td style="width:150px"><asp:Label ID="lblUserGroupName" runat="server" Text="User / Group Name"/></td>
            <td style="width:350px"><asp:TextBox ID="txtSearchUserGroupName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
          </tr>
          </table>
        </td>
        <td style="vertical-align:bottom">
          <%-- search: search button--%>  
          <table style="width:100%">
          <tr>
            <td align = "right">
                <asp:Button ID="btnSearchAccessControl" runat="server" Text="Search"  class="cssButton" />  
            </td>      
          </tr>
          </table>
        </td>
      </tr>
      </table>

    </div>
  </asp:Panel>
  
  <br />
  
  <%-- buttons --%>
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px; width:100%">
  <tr style="height:30px">
    
    <td style="text-align:right">
      <asp:Button ID="btnAddNewAccessControl" runat="server" Text="Assign" class="cssButton" />    
    </td>
  </tr>
  </table>

  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px; width:100%">
  <tr style="height:30px">
    
    <td style="text-align:right">
      <asp:Button ID="btnSetActiveDate" runat="server" Text="Set Active Date" class="cssButtonMid" /> &nbsp;   
      <asp:Button ID="btnRevoke" runat="server" Text="Revoke" class="cssButton" />       
    </td>
  </tr>
  </table>
  

  <%-- grid --%>
  <asp:UpdatePanel ID="udpAccessControl" runat="server">
  <ContentTemplate> 
    <div   class = "cssGridOverflowDiv"></div>
    <UserDefined:CustomGridview id="gvwAccessControl" runat="server" 
                  DataSourceID="dtsAccessControl" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="true" 
                  PageSize="10"
                  AllowSorting="true"
                  DataKeyNames = "Company_Code,UserGroup_ID,UserGroup_Type,Object_ID,Access_Value"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader"
                  RowStyle-CssClass="cssGridViewRow"
                  RowStyle-VerticalAlign="Top"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  PagerStyle-CssClass="cssGridPager"
                  width="100%">            
      <Columns>   
        <asp:TemplateField HeaderStyle-Width = "300px" SortExpression="Object_Desc" HeaderStyle-HorizontalAlign="Left" >
          <ItemTemplate>
            <%#Eval("Object_Desc")%>
          </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField HeaderText="Type"   DataField = "UserGroup_Type_Desc"    HeaderStyle-Width = "150px"  SortExpression="UserGroup_Type_Desc"  HeaderStyle-HorizontalAlign="Left"/> 
        
        <asp:TemplateField  HeaderStyle-Width = "250px" SortExpression="UserGroup_ID">
          <ItemTemplate >
            <%#Eval("UserGroup_ID")%><br /><%#Eval("UserGroup_Name")%>
          </ItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField  HeaderStyle-Width = "200px" SortExpression="Active_From">
          <ItemTemplate >
            <%#Eval("Active_From")%><br /><%#Eval("Active_Until")%>
          </ItemTemplate>
        </asp:TemplateField>
        
        <asp:BoundField HeaderText="Access Value"       DataField = "Access_Value_Desc"    HeaderStyle-Width = "150px" SortExpression="Access_Value_Desc"    HeaderStyle-HorizontalAlign="Left"/> 
       
        <asp:TemplateField HeaderStyle-Width = "30px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
        <HeaderTemplate>
          <asp:CheckBox ID = "chkSelectAll" AutoPostBack ="true" Width="20px" OnCheckedChanged="gvwAccessControl_CheckAll" runat = "server" />
        </HeaderTemplate>
        <ItemTemplate>
          <asp:CheckBox ID = "chkSelect"  runat = "server" Width="20px" />
        </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>
    <br />
    <table width="100%">
    <tr>
     <td style="text-align:right" >
      <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" class="cssButton" />        
    </td>
    </tr>
    </table>
    
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchAccessControl" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>
                
  <%-- Set Active Date Modal Popup --%> 
  <asp:panel ID = "pnlSetActiveDate" CssClass="cssModalPopup" Style="display: none" runat = "server"> 
    <div align = "center">
      <br /><br /><br />
      <table>
      <tr>
        <td><asp:Label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
        <td>
          <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_From") %>' class="cssTextBox"/>
          <%-- Active From Validation --%>          
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Please enter Active From in dd/mmm/yyyy format"  OnServerValidate="cvActiveFrom_OnServerValidate" Display="None" ControlToValidate="txtActiveFrom" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFrom" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>
      </tr>
      <tr>
        <td><asp:Label ID="lblActiveUntil" runat="server" Text="Active Until"/></td>
        <td>
          <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" text='<%# Bind("Active_Until") %>' class="cssTextBox"/>             
          <%-- Active Until Validation --%>
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Please enter Active Until in dd/mmm/yyyy format"  OnServerValidate="cvActiveUntil_OnServerValidate" Display="None" ControlToValidate="txtActiveUntil" />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td></td>
        <td><asp:Label ID = "lblValActiveDates" runat = "server"></asp:Label></td>
      </tr>
      </table>
      <br />
      <asp:Button ID = "btnSetActiveDateSave" text = "Save" class="cssButton" runat = "server" />&nbsp;&nbsp;
      <asp:Button ID = "btnSetActiveDateCancel" text = "Cancel" class="cssButton" runat = "server" CausesValidation="false" />
    </div>
  </asp:panel>
  <asp:HiddenField ID = "hdfSetActiveDateDummy" runat = "server" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeSetActiveDate"  runat="server" TargetControlID = "hdfSetActiveDateDummy" PopupControlID="pnlSetActiveDate" BackgroundCssClass="cssPopupModalBackground" />  
  
  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpAccessControl">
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


