<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ExitClearanceBrowse.aspx.vb" Inherits="ExitClearanceBrowse"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <%--<asp:ControlParameter     ControlID="txtSearchDateFrom"             Name="rStrDateFrom"           Type="String" />
      <asp:ControlParameter     ControlID="txtSearchDateTo"               Name="rStrDateTo"             Type="String" />--%>
  <asp:ObjectDataSource ID="dtsExitClearances" runat="server" TypeName="ExitClearanceManager" DataObjectTypeName="ExitClearance" SelectMethod="GetExitClearances" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter     ControlID="txtSearchEmployeeName"         Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter     ControlID="txtSearchEmployeeID"           Name="rStrEmployeeID"         Type="String" />
      <asp:ControlParameter     ControlID="txtSearchCompanyName"          Name="rStrCompanyName"        Type="String" />
      <asp:ControlParameter     ControlID="txtSearchDepartmentName"       Name="rStrDepartmentName"     Type="String" />
      <asp:ControlParameter     ControlID="txtSearchReportingToName"      Name="rStrReportingToName"    Type="String" />
      <asp:ControlParameter     ControlID="txtSearchHODName"              Name="rStrHODName"            Type="String" />
      <asp:Parameter            Name="rStrDateFrom"           Type="String" />
      <asp:Parameter            Name="rStrDateTo"             Type="String" />
      <asp:ControlParameter     ControlID="lstSearchStatus"               Name="rStrStatusDesc"         Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                                      Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSEXITCLEARANCEHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
   
   <%-- buttons --%>
 <div class="buttons">
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
     
 </div>
 <br /><br /> 
  
  
  <%-- search --%>
    <asp:UpdatePanel ID="udpSearch"  runat="server">
  <ContentTemplate>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table   class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchEmployeeName" runat="server"  CssClass="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchEmployeeID" runat="server" Cssclass="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr visible="false" >
        <td><asp:Label ID="lblSearchCompanyName" runat="server" Text="Company" visible="false"/></td>
        <td><asp:TextBox ID="txtSearchCompanyName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" visible="false"/></td>
        <td></td>
        <td><asp:Label ID="lblSearchDepartmentName" runat="server" Text="Department" visible="false" /></td>
        <td><asp:TextBox ID="txtSearchDepartmentName" runat="server" class="cssTextBox" Width="300px" MaxLength="50" visible="false" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>    
      <tr>
        <td><asp:Label ID="lblSearchReportingToName" runat="server" Text="Company"/></td>
        <td>
          <asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox" Width="300px" MaxLength="100" />
          <asp:HiddenField  ID="txtSearchReportingToID"                    runat="server"  />
        </td>
        <td></td>
        <td><asp:Label ID="lblSearchHODName" runat="server" Text="Department"/></td>
        <td><asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox" Width="300px" MaxLength="50" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>   
      <tr>
        <td><asp:Label ID="lblSearchStatus" runat="server" Text="Clearance Process"/></td>
        <td>
            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lstSearchStatus_DataBound"/>
        </td>
        <td></td>
        <td><asp:Label ID="lblSearchDate" runat="server" Text="Date"/></td>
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
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td><asp:Button ID="btnSearchExitClearance" runat="server" Text="Search"  OnClick="btnSearchExitClearance_Click" class="cssButton" /></td>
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
     </ContentTemplate>
  </asp:UpdatePanel>  
  <br />
  
  <%--<table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
    <tr style="height:30px">
      <td style="width:100%; vertical-align:bottom"></td>
        <td style="text-align:right">
          <asp:Button ID="btnAddNewRequest" runat="server" Text="Add New" OnClick="btnAddNewRequest_Click" class="cssButton" />        
        </td>
    </tr>
  </table>--%>
  
  <%-- grid --%>
  <asp:UpdatePanel ID="udpExitClearance" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwExitClearance" runat="server" 
                  DataSourceID="dtsExitClearances" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="ExitClearance_SysNo, Status" 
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
        <asp:TemplateField HeaderText="Emp Id" SortExpression="Employee_ID" HeaderStyle-Width="85px" ItemStyle-Width="85px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkEmployeeID"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("Employee_ID") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Employee" SortExpression="Employee_Name" HeaderStyle-Width ="145px" ItemStyle-Width="145px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkEmployeeName"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("Employee_Name") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Last Day of Service" SortExpression="LastPhysicalday_Date" HeaderStyle-Width ="85px" ItemStyle-Width="85px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkLastPhysicaldayDate" Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>' Text='<%# Bind("LastPhysicalday_Date") %>'  Width="100%" />
          </ItemTemplate>
        </asp:TemplateField> 
                <asp:TemplateField HeaderText="Supervisor" SortExpression="ReportingTo_Name" HeaderStyle-Width ="145px" ItemStyle-Width="145px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkReportingTo"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("ReportingTo_Name") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="HOD" SortExpression="HOD_Name" HeaderStyle-Width ="150px" ItemStyle-Width="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkHOD"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("HOD_Name") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Supervisor Status" SortExpression="" HeaderStyle-Width ="80px" ItemStyle-Width="80px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkIMMSupStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("Supervisor_status") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField>  
        <asp:TemplateField HeaderText="IT Status" SortExpression="" HeaderStyle-Width ="80px" ItemStyle-Width="80px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkITStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("IT_Status") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Corporate Secretary Status" SortExpression="" HeaderStyle-Width ="80px" ItemStyle-Width="80px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkCorsecStatus"    Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("Corsec_Status") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField>     
        <asp:TemplateField HeaderText="Admin Status" SortExpression="" HeaderStyle-Width ="80px" ItemStyle-Width="80px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkAdminStatus"    Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("Admin_Status") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField>        
        <asp:TemplateField HeaderText="HR Status" SortExpression="" HeaderStyle-Width ="80px" ItemStyle-Width="80px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkHRStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("HR_Status") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField>
          <asp:TemplateField HeaderText="Exit Clearance Status" SortExpression="" HeaderStyle-Width ="80px" ItemStyle-Width="80px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/ExitClearanceEntry.aspx?id={0}", Eval("ExitClearance_SysNo")) %>'  Text='<%# Bind("Status_Desc") %>' Width="100%"/>
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>
   
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchExitClearance" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpExitClearance">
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

