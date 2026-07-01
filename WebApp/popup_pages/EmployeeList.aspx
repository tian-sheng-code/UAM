<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="EmployeeList.aspx.vb" Inherits="EmployeeList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  
  <%-- select master --%>
    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


    <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployees" SortParameterName="rStrSort">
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

  <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "User Selection Browse" /><br /><br />
    
  <%-- search --%>
  
  <div style="text-align:left">
  
  <asp:Panel ID="Panel1" runat="server" CssClass="cssSearchPanelNoWidth" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table>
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
        <td><asp:Label ID="lblJoinedDateFrom" runat="server" Text="Joined Date From"  style="display:none"/></td>
        <td>
        <asp:TextBox ID="txtSearchJoinedDateFrom" runat="server" class="cssTextBox" MaxLength="11"  style="display:none"/>
          <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateFrom" runat="server" PopupButtonID="imgCalendarImage4" TargetControlID="txtSearchJoinedDateFrom" CssClass="cssCal"  />
          <asp:Image ID="imgCalendarImage4" ImageUrl="~/images/calendar/calendar.jpg" runat="server" style="display:none"/>           
          <asp:CustomValidator ID="cvSearchJoinedDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchJoinedDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchJoinedDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateFrom3" runat="Server" TargetControlID="cvSearchJoinedDateFrom" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
        <td></td>
        <td><asp:Label ID="lblJoinedDateTo" runat="server" Text="Joined Date To"  style="display:none"/></td>
        <td>
        <asp:TextBox ID="txtSearchJoinedDateTo" runat="server" class="cssTextBox"  MaxLength="11"  style="display:none"/>
          <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateTo" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtSearchJoinedDateTo" CssClass="cssCal"  />
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" style="display:none"/>           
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
        <td><asp:Button ID="btnSearchEmployee" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
        <td >&nbsp;</td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
      
  <br />
  <UserDefined:CustomGridview id="gvwUsers" runat="server" 
    DataSourceID="dtsEmployeeList" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
    DataKeyNames="Employee_ID" 
    AllowSorting="true"
    EmptyDataText="There is no record found"                                           
    AutoGenerateColumns="false"                                                                                 
    CssClass="cssGridView" 
    HeaderStyle-CssClass="cssGridViewHeader" 
    RowStyle-CssClass="cssGridViewRow"
    PagerStyle-CssClass="cssGridPager"
    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
    <Columns>
      <asp:HyperLinkField Target="_self"  DataTextField="Employee_ID"     HeaderText="Employee ID"      ControlStyle-Width="150px"  SortExpression="Employee_ID"    HeaderStyle-HorizontalAlign="Left"/>               
      <asp:HyperLinkField Target="_self" DataTextField="Employee_Name"    HeaderText="Employee Name ▲"  ControlStyle-Width="250px"  SortExpression="Employee_Name"  HeaderStyle-HorizontalAlign="Left"/>
      <asp:HyperLinkField Target="_self" DataTextField="OrgStruct_Short_Name"  HeaderText="Company Name"   ControlStyle-Width="200px"  SortExpression="OrgStruct_Short_Name"    HeaderStyle-HorizontalAlign="Left"/>     

     <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
        <asp:HiddenField ID="txtEmployeeID" Value='<%# Eval("Employee_ID") %>' runat="server" />
          <asp:Button ID="btnSelect" runat="server" Text="Select" class="cssButton" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>  
  </UserDefined:CustomGridview>
  
  </div>
    
</asp:Content>


