<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="RequestItemList.aspx.vb" Inherits="RequestItemList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
  
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsRequestItemList" runat="server" TypeName="RequestItemManager" DataObjectTypeName="RequestItem" SelectMethod="GetRequestItemList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchEmployeeID"     Name="rStrEmployeeID"           Type="String"  />
      <asp:ControlParameter ControlID="txtSearchEmployeeName"   Name="rStrEmployeeName"         Type="String"  />
      <asp:ControlParameter ControlID="txtSearchRequestRefNo"   Name="rStrRequestRefNo"         Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateFrom"       Name="rStrDateFrom"             Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateTo"         Name="rStrDateTo"               Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"         Name="rStrItemDetailStatus"     Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtUserID"               Name="rStrUserID"               Type="String" />
      <asp:Parameter                                            Name="rObjMessage"              Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTITEMDETAILSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>  
      
  <asp:Label ID="lblPageTitle" runat="server"  CssClass="cssScreenTitle" Text = "Request Form Selection Browse" /><br /><br />
    
  <asp:HiddenField ID="txtUserID" runat="server" />
    
  <%-- search --%>
  
  <div style="text-align:left">
  
  <asp:Panel ID="pnlSearchRequestItem" runat="server" CssClass="cssSearchPanelNoWidth" BorderWidth="1">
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
        <td class="cssLabel"><asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID"/></td>
        <td><asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox" Width="200px" MaxLength="12" /></td>
        <td style="width:30px"></td>
        <td class="cssLabel"><asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name"/></td>
        <td><asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox" Width="200px" MaxLength="100" /></td>
        <td style="width:30px"></td>
        <td></td>
      </tr>      
      <tr>
        <td><asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form"/></td>
        <td><asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox" Width="200px" MaxLength="20" /></td>
        <td  style="width:30px"></td>
        <td><asp:Label ID="lblSearchStatus" runat="server" Text="Item Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdown"/></td>
        <td></td>
        <td></td>
      </tr>         
      <tr>
        <td><asp:Label ID="lblSearchDate" runat="server" Text="Date From"/></td>
        <td style="width:200px" ><asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox datetimepicker" Width="100px" MaxLength="80" />
            <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
            TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
          <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td> 
        <td ></td>
        <td><asp:Label ID="lblSearchDateTo" runat="server" Text="Date To"/></td>
        <td>  
          <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox datetimepicker" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
            TargetControlID="txtSearchDateTo" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
          <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>        
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" /></td>
      </tr> 
      </table>    
    </div>
  </asp:Panel>
      
  <br />
  <UserDefined:CustomGridview id="gvwRequestItems" runat="server" 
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
    CssClass="table table-bordered table-condensed table-hover" 
    HeaderStyle-CssClass="cssGridViewHeader" 
    RowStyle-CssClass="cssGridViewRow"
    PagerStyle-CssClass="cssGridPager"
    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
    <Columns>
      <asp:HyperLinkField Target="_self" DataTextField="Request_RefNo"    HeaderText="Request Form No."   ControlStyle-Width="150px"  SortExpression="Request_RefNo"    HeaderStyle-HorizontalAlign="Left"/>               
      <asp:HyperLinkField Target="_self" DataTextField="Creation_Date"    HeaderText="Date"               ControlStyle-Width="80px"   SortExpression="Creation_Date"    HeaderStyle-HorizontalAlign="Left"/>
      <asp:HyperLinkField Target="_self" DataTextField="Employee_ID"      HeaderText="Emp ID"             ControlStyle-Width="80px"   SortExpression="Employee_ID"      HeaderStyle-HorizontalAlign="Left"/>
      <asp:HyperLinkField Target="_self" DataTextField="Employee_Name"    HeaderText="Employee"           ControlStyle-Width="180px"  SortExpression="Employee_Name"    HeaderStyle-HorizontalAlign="Left"/>

     <asp:TemplateField ItemStyle-Width="100px" >
        <ItemTemplate>
        <asp:HiddenField ID="txtRequestSysNo" Value='<%# Eval("Request_SysNo") %>' runat="server" />
          <asp:Button ID="btnSelect" runat="server" Text="Select" class="cssButton" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>  
  </UserDefined:CustomGridview>
  
  </div>
    
</asp:Content>


