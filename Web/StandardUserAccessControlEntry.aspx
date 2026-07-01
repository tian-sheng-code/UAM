<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="StandardUserAccessControlEntry.aspx.vb" Inherits="StandardUserAccessControlEntry"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- Datasources --%>
  
  
  <%-- Datasource: Type --%>
  <asp:ObjectDataSource ID="dtsAccessControlUserGroupTypeList" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSACCESSCONTROLUSERGROUPTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- Datasource: Status Value --%>
  <asp:ObjectDataSource ID="dtsUserHeadStatusList" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSUSERHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <%-- Datasource: Access Controls --%>
  <asp:ObjectDataSource ID="dtsFunctions" runat="server" SelectMethod="GetSYS_AccessControlList" TypeName="StandardUserManager" SortParameterName = "rStrSort" > 
    <SelectParameters>
          <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchObject"  Name="rStrObjectDesc" Type="String"   />
      <asp:Parameter                                     Name="rObjMessage"    Type="Object" Direction="InputOutput" />
          <asp:Parameter Name="rStrSort" Type="String" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <%-- Datasource: User or group --%>
  <asp:ObjectDataSource ID="dtsUserOrGroup" runat="server" TypeName="StandardUserManager" DataObjectTypeName="StandardUser" SelectMethod="GetUserOrGroup" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:ControlParameter ControlID="lstSearchType"          Name="rStrUserGroupType" Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtSearchUserGroupID"   Name="rStrUserGroupID"   Type="String" />
      <asp:ControlParameter ControlID="txtSearchUserGroupName" Name="rStrUserGroupName" Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"        Name="rStrStatus"        Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                           Name="rObjMessage"       Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- Page Title --%>
  <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/><br />
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />

  <%-- Search: Search Functions--%>
  <asp:Panel ID="pnlSearchFunctions" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
  <div class="cssSearchPanelDiv">

    <table style="width:100%">
    <tr>
      <td>
        <%-- search: Seaching Functions Portion --%>   
        <table>
        <tr>
          <td><asp:Label runat="server" ID="lblSearchFunctions" Text="Search Functions" Font-Bold="true"/></td>
          <td></td>
          <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
        </tr>
        </table> 
                   
        <table style="margin-top:10px" width="100%">
        <tr>
          <td style="width:150px"><asp:Label ID="lblObject" runat="server" Text="Object"/></td>
          <td><asp:TextBox ID="txtSearchObject" runat="server" class="cssTextBox" Width="500px" MaxLength="255" /></td>
          <td><asp:Button ID="btnSearchFunctions" runat="server" Text="Search"  class="cssButton" /></td>
        </tr>
        </table> 

      </td>
    </tr>
    </table>
  </div>
  </asp:Panel>
  <br />
 
  <%-- Grid: Functions Results Grid--%>   
  <table>
  <tr>
    <td><asp:Label runat="server" ID="lblResultFunctions" Text="Functions" Font-Bold="true"/></td>
  </tr>
  </table> 
        
  <asp:UpdatePanel ID="udpFunctions" runat="server" UpdateMode="Conditional" >
  <ContentTemplate> 
    <UserDefined:CustomGridview id="gvwFunctions" runat="server" 
                  DataSourceID="dtsFunctions" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"
                  AllowSorting="True"
                  DataKeyNames = "Code"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  PagerStyle-CssClass="cssGridPager" 
                  width="100%" EnableModelValidation="True">      
      <Columns>       
        <asp:BoundField HeaderText="Object ▲" DataField = "Description" HeaderStyle-Width="1120px" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"/> 
        <asp:TemplateField ControlStyle-Width="30px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
        <HeaderTemplate>
          <asp:CheckBox ID = "chkSelectAll" AutoPostBack ="true" OnCheckedChanged="gvwFunctions_CheckAll" runat = "server" />
        </HeaderTemplate>
        <ItemTemplate>
          <asp:CheckBox ID = "chkSelect"  runat = "server" />
        </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>

  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchFunctions" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>
  
  <br />
  <%-- Search: Search User or Groups--%>
  <asp:Panel ID="pnlSearchUserOrGroup" runat="server" CssClass="cssSearchPanelNoWidth" BorderWidth="1">
  <div class="cssSearchPanelDiv">

    <table style="width:100%">
    <tr>
      <td>
        <%-- search: Search User or Group Portion --%>  
        <table>
        <tr>
          <td><asp:Label runat="server" ID="lblSearchUserOrGroup" Text="Search User or Group" Font-Bold="true"/></td>
          <td></td>
          <td><asp:Image ID="imgSpinnerUserOrGroup" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
        </tr>
        </table>
        
        <table style="margin-top:10px" width="100%">
        <tr>
          <td style="width:150px"><asp:Label ID="lblType" runat="server" Text="Type"/></td>
          <td style="width:350px"><asp:DropDownList ID="lstSearchType" runat="server" DataSourceID="dtsAccessControlUserGroupTypeList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" /></td>
          <td style="width:150px"><asp:Label ID="lblUserGroupID" runat="server" Text="User / Group ID"/></td>
          <td style="width:350px"><asp:TextBox ID="txtSearchUserGroupID" runat="server" class="cssTextBox" Width="300px" MaxLength="0" /></td>
        </tr>
        <tr>
          <td style="width:150px"><asp:Label ID="lblUserGroupName" runat="server" Text="User / Group Name"/></td>
          <td><asp:TextBox ID="txtSearchUserGroupName" runat="server" class="cssTextBox" Width="300px" MaxLength="0" /></td>
          <td style="width:150px"><asp:Label ID="lblStatus" runat="server" Text="Status"/></td>
          <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsUserHeadStatusList" DataTextField="Description" DataValueField="Code"  Width="300px" class="cssDropdown" /></td>
          <%-- search: search button --%>  
          <td><asp:Button ID="btnSearchUserOrGroup" runat="server" Text="Search"  class="cssButton" /></td>
        </tr>      
        </table>
      </td>
    </tr>
    </table>
  </div>
</asp:Panel>

  <br />   
  <%-- Grid: User or Group Grid--%>  
  <table>
  <tr>
    <td><asp:Label runat="server" ID="lblResultUserOrGroup" Text="Users / Groups" Font-Bold="true"/></td>
  </tr>
  </table> 
  
  <asp:UpdatePanel ID="updUserOrGroup" runat="server" UpdateMode="Conditional" >
  <ContentTemplate> 

    <UserDefined:CustomGridview id="gvwUserOrGroup" runat="server" 
                  DataSourceID="dtsUserOrGroup"
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="false" 
                  PageSize="10"
                  AllowSorting="true"
                  DataKeyNames = "UserGroup_Type,Company_Code,UserGroup_ID"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" 
                  PagerStyle-CssClass="cssGridPager"
                  width="100%">                
      <Columns>       
        <asp:BoundField HeaderText="Type"   DataField = "UserGroup_Type_Desc" HeaderStyle-Width="200px" SortExpression="UserGroup_Type_Desc"  HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField HeaderText="ID"     DataField = "UserGroup_ID"        HeaderStyle-Width="250px" SortExpression="UserGroup_ID"         HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField HeaderText="Name"   DataField = "UserGroup_Name"      HeaderStyle-Width="450px" SortExpression="UserGroup_Name"       HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField HeaderText="Status" DataField = "Status_desc"         HeaderStyle-Width="200px" SortExpression="Status_desc"          HeaderStyle-HorizontalAlign="Left"/> 
        <asp:TemplateField ControlStyle-Width="30px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
        <HeaderTemplate>
          <asp:CheckBox ID = "chkSelectAll" AutoPostBack ="true" Width="20px"  OnCheckedChanged="gvwUserOrGroup_CheckAll" runat = "server" />
        </HeaderTemplate>
        <ItemTemplate>
          <asp:CheckBox ID = "chkSelect"  runat = "server" Width="20px" />
        </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>

  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchUserOrGroup" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>

  <br /> 
  <%-- Buttons: Accessible Button, Restriction Button, Close --%>
  <div align = "right">
  <table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px;">
  <tr style="height:30px">
    <td><asp:Button ID="btnAccessible" runat="server" Text="Accessible" class="cssButton" />&nbsp; </td>
    <td><asp:Button ID="btnRestriction" runat="server" Text="Restriction" class="cssButton" />&nbsp; </td>
    <td style="text-align:right">
      <asp:Button ID="btnClose" runat="server" Text="Close" class="cssButton" />     
    </td>
  </tr>
  </table>
  </div>
  
  <%-- Set Active Date Modal Popup --%> 
  <asp:panel ID = "pnlSetActiveDate" CssClass="cssModalPopup" Style="display: none" runat = "server">
    <br /><br /><br />
    <div align = "center">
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
      <asp:Button ID = "btnSetActiveDateCancel" text = "Cancel" class="cssButton" runat = "server"  CausesValidation="false" />
      <asp:HiddenField Id = "hdfInsertType" runat = "server" />
    </div>
  </asp:panel>
  <asp:HiddenField ID = "hdfSetActiveDateDummy" runat = "server" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeSetActiveDate"  runat="server" TargetControlID = "hdfSetActiveDateDummy" PopupControlID="pnlSetActiveDate" BackgroundCssClass="cssPopupModalBackground" />  

  <%-- animation --%>
  <%--
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpFunctions">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  --%>
  <%-- animation --%>
  <%--
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="updUserOrGroup">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinnerUserOrGroup" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinnerUserOrGroup" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  --%>
  
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="cphFooter" Runat="Server">
</asp:Content>
