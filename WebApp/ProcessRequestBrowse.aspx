<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ProcessRequestBrowse.aspx.vb" Inherits="ProcessRequestBrowse" ValidateRequest="false" %> 

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsRequestItemList" runat="server" TypeName="RequestItemManager" DataObjectTypeName="RequestItem" SelectMethod="GetRequestItemForProcessing" SortParameterName="rStrSort">
    <SelectParameters>
     <asp:ControlParameter      ControlID="txtSearchEmployeeName"         Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter     ControlID="txtSearchEmployeeID"           Name="rStrEmployeeID"         Type="String" />
      <asp:ControlParameter     ControlID="txtSearchReportingToName"      Name="rStrReportingToName"    Type="String" />
      <asp:ControlParameter     ControlID="txtSearchHODName"              Name="rStrHODName"            Type="String" /> 
      <asp:ControlParameter     ControlID="txtSearchRequestRefNo"         Name="rStrRequestRefNo"       Type="String" />
      <asp:ControlParameter     ControlID="lstSearchItemProvider"         Name="rStrItemProvider"       Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="txtSearchDateFrom"             Name="rStrDateFrom"           Type="String" />
      <asp:ControlParameter     ControlID="txtSearchDateTo"               Name="rStrDateTo"             Type="String" /> 
      <asp:ControlParameter     ControlID="txtUserID"                     Name="rStrUserID"             Type="String" />
      <asp:Parameter                                                      Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
    
  <asp:ObjectDataSource ID="dtsStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTITEMDETAILSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
  <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <%-- buttons --%>
 <div class="buttons"> 
        <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "Request Form Selection Browse" /> 
   </div>
 <br /><br />  
     
  <asp:HiddenField ID="txtUserID" runat="server" />

    
  <%-- search --%>
  
  <div style="text-align:left">
  
     <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv" >
      <table  class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td ><asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name"/></td>
        <td style="width:300px"><asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td ><asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID"/></td>
        <td style="width:300px"><asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td ></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>  
        <td><asp:Label ID="lblSearchReportingToName" runat="server" Text="Reporting To"/></td>
        <td><asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchHODName" runat="server" Text="HOD"/></td>
        <td><asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>   
      <tr>
        <td><asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form No"/></td>
        <td><asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox" Width="300px" MaxLength="20" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchDate" runat="server" Text="Request Date"/></td>
        <td>
          <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
            TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
          
          <asp:Label ID="lblSearchDateTo" runat="server" Text="To"/>
          
          <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
            TargetControlID="txtSearchDateTo" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
        </td>
        <td></td>
        <td></td>
        <td></td>
      </tr>    
      <tr>
        <td><asp:Label ID="lblSearchItemProvider" runat="server" Text="Item Provider"/></td>
        <td><asp:DropDownList ID="lstSearchItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" Width="300px" class="cssDropdown" OnDataBound="lst_DataBound"/></td>
        <td></td>
        <td></td>
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  class="cssButton" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="200"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
      
  <br />

      
  <%-- grid --%>
  <asp:UpdatePanel ID="udpList" runat="server" >
  <ContentTemplate>  
     <UserDefined:CustomGridview id="gvwData" runat="server" 
    DataSourceID="dtsRequestItemList" 
    CellPadding="4"  
    PagerSettings-Position="Top"                   
    GridLines="Both" 
    AllowPaging="True" 
    PageSize="5"
    DataKeyNames="Request_SysNo" 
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
      <asp:HyperLinkField Target="_self" DataTextField="Request_RefNo"      HeaderText="Request Form No."   ControlStyle-Width="110px"  SortExpression="Request_RefNo"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo" /> 
      <asp:HyperLinkField Target="_self" DataTextField="Employee_ID"        HeaderText="Emp ID"             ControlStyle-Width="80px"   SortExpression="Employee_ID"        HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo"  />
      <asp:HyperLinkField Target="_self" DataTextField="Employee_Name"      HeaderText="Employee"           ControlStyle-Width="130px"  SortExpression="Employee_Name"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo"  />
      <asp:HyperLinkField Target="_self" DataTextField="ReportingTo_Name"   HeaderText="Reporting To"       ControlStyle-Width="130px"  SortExpression="ReportingTo_Name"   HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo" />
      <asp:HyperLinkField Target="_self" DataTextField="HOD_Name"           HeaderText="HOD"                ControlStyle-Width="130px"  SortExpression="HOD_Name"           HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo" />
      <asp:HyperLinkField Target="_self" DataTextField="Item_Desc"          HeaderText="Item"               ControlStyle-Width="150px"  SortExpression="Item_Desc"          HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo" />
      <asp:HyperLinkField Target="_self" DataTextField="Creation_Date"      HeaderText="Request Date"       ControlStyle-Width="100px"  SortExpression="Creation_Date"      HeaderStyle-HorizontalAlign="Center" DataNavigateUrlFormatString="~/HandoverItemEntry.aspx?rsn={0}"  DataNavigateUrlFields="Request_SysNo" /> 
    </Columns>  
  </UserDefined:CustomGridview>
  
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>  
  </div>
    
</asp:Content>



