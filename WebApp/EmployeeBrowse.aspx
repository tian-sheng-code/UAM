<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="EmployeeBrowse.aspx.vb" Inherits="EmployeeBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Employee --%>
  <asp:ObjectDataSource ID="dtsEmployees" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployees" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtEmpID"                Name="rStrEmployeeID"         Type="String" />
      <asp:ControlParameter ControlID="txtEmpName"              Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter ControlID="txtPseudoID"             Name="rStrPseudoID"           Type="String" />
      <asp:ControlParameter ControlID="txtOrgStructShortName"   Name="rStrOrgStructShortName" Type="String" />
      <asp:ControlParameter ControlID="txtSearchJoinedDateFrom" Name="rStrJoinedDateFrom"     Type="String" />
      <asp:ControlParameter ControlID="txtSearchJoinedDateTo"   Name="rStrJoinedDateTo"       Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"         Name="rStrStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstReportingTo"          Name="rStrReportingTo"        Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstHOD"                  Name="rStrHODID"        Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsEmployeeListStatus" runat="server" SelectMethod="GetSYS_EmployeeHeadStatusList" TypeName="EmployeeManager">
  </asp:ObjectDataSource>
 
      <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager">
 
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODList" TypeName="UserManager">
 
  </asp:ObjectDataSource>

   <%-- buttons --%>
 <div class="buttons">
 
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
   
      <asp:Button ID="btnAddNewEmployee" runat="server" Text="Add New" OnClick="btnAddNewEmployee_Click" class="cssButton" />  
      <asp:Button ID="btnPrint"   runat="server"   Text="Print Screenshot"   class="cssButtonSemiLong"    OnClientClick="printElement('divMain'); return false;" Style="display: none"/>
   </div>
 <br /><br />
 

  <asp:HiddenField ID="txtSourceTable" runat="server" /> 
  
  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" ScrollBars="None">
    <div class="cssSearchPanelDiv" >
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:15%"><asp:Label ID="lblEmpID" runat="server" Text="Employee ID"/></td>
        <td style="width:35%"><asp:TextBox ID="txtEmpID" runat="server" class="cssTextBox"  MaxLength="12" /></td>
        <td style="width:5%"></td>
     
        <td style="width:15%"><asp:Label ID="lblStatus" runat="server" Text="Status"/>
        <asp:Label ID="lblPseudoID" runat="server" Text="Pseudo ID" style="display:none"/>
        </td>
        <td style="width:35%"><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code"   class="cssDropdown" />
        <asp:TextBox ID="txtPseudoID" runat="server" class="cssTextBox"  MaxLength="12" style="display:none"/>
        </td>
        <td style="width:5%"></td>
        <td></td>
        <td style="width:5%">&nbsp;</td>
      </tr>
       <tr>
        <td ><asp:Label ID="lblEmpName" runat="server" Text="Employee Name"/></td>
        <td ><asp:TextBox ID="txtEmpName" runat="server" class="cssTextBox"  MaxLength="100" /></td>
        <td ></td>
        <td ><asp:Label ID="lblOrgStructShortName" runat="server" Text="Organization Structure"/></td>
        <td ><asp:TextBox ID="txtOrgStructShortName" runat="server" class="cssTextBox"  MaxLength="0" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>
       <tr>
        <td><asp:Label ID="lblJoinedDateFrom" runat="server" Text="Joined Date From"/></td>
        <td>
        <asp:TextBox ID="txtSearchJoinedDateFrom" runat="server" class="cssTextBox" MaxLength="11" />
          <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateFrom" runat="server" PopupButtonID="imgCalendarImage4" TargetControlID="txtSearchJoinedDateFrom" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage4" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvSearchJoinedDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchJoinedDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchJoinedDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateFrom3" runat="Server" TargetControlID="cvSearchJoinedDateFrom" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
        <td></td>
        <td><asp:Label ID="lblJoinedDateTo" runat="server" Text="Joined Date To"/></td>
        <td>
        <asp:TextBox ID="txtSearchJoinedDateTo" runat="server" class="cssTextBox"  MaxLength="11" />
          <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateTo" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtSearchJoinedDateTo" CssClass="cssCal"/>
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvSearchJoinedDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchJoinedDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchJoinedDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateTo3" runat="Server" TargetControlID="cvSearchJoinedDateTo" HighlightCssClass="cssTextBoxError"  WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
       </tr>
      <tr>
        <td><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/></td>
        <td>
          <asp:DropDownList ID="lstReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="User_Name" DataValueField="User_ID"  class="cssDropdown" OnDataBound="lstReportingTo_DataBound"/>
        </td>
        <td></td>
        <td><asp:label ID="lblHOD" runat="server" Text="HOD"/></td>
        <td>
          <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList" DataTextField="User_Name" DataValueField="User_ID"  class="cssDropdown" OnDataBound="lstHOD_DataBound"/>
        </td>
        <td >&nbsp;</td>
        <td><asp:Button ID="btnSearchEmployee" runat="server" Text="Search"  OnClick="btnSearchEmployee_Click" class="cssButton" /></td>
        <td >&nbsp;</td>
      </tr>
      </table>    
    </div>
  </asp:Panel> 
  <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="185"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
  

    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpEmployee" runat="server" >
  <ContentTemplate> 
    <div id="divMain"> 
    <UserDefined:CustomGridview id="gvwEmployee" runat="server" 
                  DataSourceID="dtsEmployees" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Employee_ID" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="Employee_ID"    HeaderText="Employee ID"           SortExpression="Employee_ID"         HeaderStyle-HorizontalAlign="Center"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="Employee_Name"  HeaderText="Employee Name ▲"    SortExpression="Employee_Name"             HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="Pseudo_ID"      HeaderText="Pseudo ID"   SortExpression="Pseudo_ID"  HeaderStyle-HorizontalAlign="Center" Visible="false"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="OrgStruct_Short_Name" HeaderText="Organization Structure"     SortExpression="OrgStruct_ShortName"  HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="Joined_Date" HeaderText="Joined Date"    SortExpression="Joined_Date"  HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="Status_Desc"    HeaderText="Employee Status"       SortExpression="Status_Desc"            HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="StatusAdmin"    HeaderText="Admin Status"       SortExpression="Status_Desc"            HeaderStyle-HorizontalAlign="Center"   />
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Employee_ID" DataNavigateUrlFormatString="~/EmployeeEntry.aspx?id={0}" DataTextField="StatusIT"    HeaderText="IT Status"       SortExpression="Status_Desc"            HeaderStyle-HorizontalAlign="Center"   />
        
      </Columns>  
    </UserDefined:CustomGridview>
 </div>
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchEmployee" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpEmployee">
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

