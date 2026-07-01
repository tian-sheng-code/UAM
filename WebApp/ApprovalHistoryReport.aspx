<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ApprovalHistoryReport.aspx.vb" Inherits="ApprovalHistoryReport" ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


<%-- select User --%>
<asp:ObjectDataSource ID="dtsUserList" runat="server" SelectMethod="GetUserList" TypeName="UserManager">

</asp:ObjectDataSource>

  <%-- select Employee --%>
  <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager">
  </asp:ObjectDataSource> 

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsServerList" runat="server" SelectMethod="GetServerList" TypeName="SystemAccessManager"> 
  </asp:ObjectDataSource> 

  <%-- select Request --%>
  <asp:ObjectDataSource ID="dtsRequestList" runat="server" SelectMethod="GetRequestList" TypeName="ApprovalManager">
    <SelectParameters>
    <asp:ControlParameter Name="rStrRequestType" DefaultValue="SYS" Type="String" ControlID="lstType" PropertyName="SelectedValue" />
    </SelectParameters>
  </asp:ObjectDataSource> 
 
  <%-- select Request Type --%>
  <asp:ObjectDataSource ID="dtsRequestClassification" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCLASSIFICATION" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>      
  
   <%-- buttons --%>
   <div class="buttons"> 
       <asp:Label ID="lblPageTitle" runat="server" Text="User System Access Report" CssClass="cssScreenTitle"/> 
       <asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick ="btnPrint_Click"  class="cssButtonMid" />
   </div>
   <br /><br /> 
  
    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv" >
       
      <table style="margin-top:10px; width ='100%'"> 
      <tr> 
        <td  style="width:150px"><asp:label ID="lblSearchDateFrom" runat="server" Text="Date From"  /></td>
        <td></td>
        <td  style="width:150px">
             <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
            TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
           <asp:RequiredFieldValidator ID="rfvPeriodFrom" runat="server" ControlToValidate="txtSearchDateFrom" ErrorMessage="Please enter Search Date From" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodFrom" runat="Server" TargetControlID="rfvPeriodFrom"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" Enabled="false"/>
            <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
         </td>       
         <td style="width:100px"> </td>
        <td  style="width:150px"><asp:label ID="lblSearchDateTo" runat="server" Text="Date To"  /></td>
        <td></td>
        <td  style="width:150px">
          <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
            TargetControlID="txtSearchDateTo" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
             <asp:RequiredFieldValidator ID="rfvPeriodTo" runat="server" ControlToValidate="txtSearchDateTo" ErrorMessage="Please enter Search Date To" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vcePeriodTo" runat="Server" TargetControlID="rfvPeriodTo"  Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" Enabled="false"/>
             <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
           </td>      
      </tr> 
      <tr>
        <td  style="width:150px"><asp:label ID="lblActionBy" runat="server" Text="Action By" /></td>
        <td ></td>
        <td  style="width:150px">
           <asp:DropDownList ID="lstActionBy" runat="server"   DataSourceID="dtsUserList" DataTextField="User_Name" DataValueField="User_ID" Width="300px" class="cssDropdown" OnDataBound="Dropdown_DataBound"  />
        </td>      
        <td style="width:100px"> </td>
        <td  style="width:150px"><asp:Label ID="lblEmployee" runat="server" Text="Employee"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstEmployee" runat="server"   DataSourceID="dtsEmployeeList" DataTextField="User_Name" DataValueField="User_ID" Width="300px" class="cssDropdown" OnDataBound="Dropdown_DataBound"  />
        </td>      
      </tr>
      <tr>           
        <td  style="width:150px"><asp:Label ID="lblType" runat="server" Text="Type"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstType" runat="server"  Width="300px" class="cssDropdown"  OnSelectedIndexChanged="lstType_SelectedIndexChanged" AutoPostBack="true" DataSourceID="dtsRequestClassification" DataValueField="Code" DataTextField="Description">              
            </asp:DropDownList>
        </td>     
        <td style="width:100px"> </td>
           <td  style="width:150px"><asp:Label ID="lblRequest" runat="server" Text="Request ID"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstRequestID" runat="server"   DataSourceID="dtsRequestList" DataTextField="Request_RefNo" DataValueField="Request_SysNo" Width="300px" class="cssDropdown" OnDataBound="Dropdown_DataBound"  />
        </td>
        <td></td> 
      </tr>
      <asp:Panel runat="server" ID="pnlSystemList">
      <tr>     
        <td  style="width:150px"><asp:Label ID="lblSystem" runat="server" Text="Application"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstSystemList" runat="server"   DataSourceID="dtsServerList" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" OnDataBound="Dropdown_DataBound"  />
        </td>   
        <td style="width:100px"> </td>
           <td  style="width:150px"></td>
        <td ></td>
        <td  style="width:150px">            
        </td>
        <td></td> 
      </tr>
      </asp:Panel>
    </table>  
    </div>     
  </asp:Panel>
</asp:Content> 
