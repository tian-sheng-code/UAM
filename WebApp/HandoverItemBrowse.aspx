<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="HandoverItemBrowse.aspx.vb" Inherits="HandoverItemBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsHandoverItems" runat="server" TypeName="HandoverItemManager" DataObjectTypeName="HandoverItem" SelectMethod="GetHandoverItems" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter     ControlID="txtSearchEmployeeName"         Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter     ControlID="txtSearchEmployeeID"           Name="rStrEmployeeID"         Type="String" />
      <asp:ControlParameter     ControlID="txtSearchReportingToName"      Name="rStrReportingToName"    Type="String" />
      <asp:ControlParameter     ControlID="txtSearchHODName"              Name="rStrHODName"            Type="String" />
      <asp:ControlParameter     ControlID="txtSearchHandoverRefNo"        Name="rStrHandoverRefNo"      Type="String" />
      <asp:ControlParameter     ControlID="txtSearchRequestRefNo"         Name="rStrRequestRefNo"       Type="String" />
      <asp:ControlParameter     ControlID="lstSearchItemProvider"         Name="rStrItemProvider"       Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="txtSearchDateFrom"             Name="rStrDateFrom"           Type="String" />
      <asp:ControlParameter     ControlID="txtSearchDateTo"               Name="rStrDateTo"             Type="String" />
      <asp:ControlParameter     ControlID="lstSearchStatus"               Name="rStrStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="lstItemStatus"               Name="rStrItemStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="txtUserID"                     Name="rStrUserID"             Type="String" />
      <asp:Parameter                                                      Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSHANDOVERITEMHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    
  <asp:ObjectDataSource ID="dtsItemStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSHANDOVERITEMDETAILSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <%-- buttons --%>
 <div class="buttons">
        <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnAddNewHandover" runat="server" Text="Add New" OnClick="btnAddNewHandover_Click" class="cssButton" style="display:none"/>    
   
   </div>
 <br /><br />  

  <asp:HiddenField ID="txtUserID" runat="server" />
  
   <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:130px"><asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name"/></td>
        <td style="width:270px"><asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox" Width="250px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td style="width:130px"><asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID"/></td>
        <td style="width:300px"><asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox" Width="250px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>  
        <td><asp:Label ID="lblSearchReportingToName" runat="server" Text="Reporting To"/></td>
        <td><asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox" Width="250px" MaxLength="100" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchHODName" runat="server" Text="HOD"/></td>
        <td><asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox" Width="250px" MaxLength="50" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>   
      <tr>
        <td><asp:Label ID="lblSearchHandoverRefNo" runat="server" Text="Handover Form"/></td>
        <td><asp:TextBox ID="txtSearchHandoverRefNo" runat="server" class="cssTextBox" Width="250px" MaxLength="20" /></td>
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
        <td><asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form"/></td>
        <td><asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox" Width="250px" MaxLength="20" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchStatus" runat="server" Text="Status"/></td>
        <td><asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsStatusList" DataTextField="Description" DataValueField="Code" Width="250px" class="cssDropdown" OnDataBound="lstSearchStatus_DataBound"/></td>
        <td></td>
        <td></td>
      </tr> 
      <tr>
        <td><asp:Label ID="lblSearchItemProvider" runat="server" Text="Item Provider"/></td>
        <td><asp:DropDownList ID="lstSearchItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" Width="250px" class="cssDropdown" OnDataBound="lstSearchItemProvider_DataBound"/></td>
        <td></td>
        <td><asp:Label ID="lblItemStatus" runat="server" Text="Item Status"/></td>
        <td><asp:DropDownList ID="lstItemStatus" runat="server" DataSourceID="dtsItemStatusList"  DataTextField="Description" DataValueField="Code" Width="250px" class="cssDropdown" OnDataBound="lstSearchStatus_DataBound"/></td>
        <td></td>
        <td><asp:Button ID="btnSearchHandoverItem" runat="server" Text="Search"  OnClick="btnSearchHandoverItem_Click" class="cssButton" /></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="240"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
 
  

  
  <%-- grid --%>
  <asp:UpdatePanel ID="udpHandoverItem" runat="server">
  <ContentTemplate> 
      
    <UserDefined:CustomGridview id="gvwHandoverItem" runat="server" 
                  DataSourceID="dtsHandoverItems" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Handover_SysNo" 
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
         <asp:TemplateField HeaderText="Handover Form No." SortExpression="Handover_RefNo" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkHandoverRefNo"    Target="_self"  runat ="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo")) %>' text='<%# Bind("Handover_RefNo") %>' /> 
              <asp:HiddenField  ID="txtHandoverSysNo"                    runat="server"  Value='<%# Bind("Handover_SysNo") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Date" SortExpression="Creation_Date" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkCreationDate" Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>' Text='<%# Bind("Creation_Date") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Request Form No." SortExpression="Request_RefNo" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkRequestRefNo"    Target="_self"  runat ="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>' text='<%# Bind("Request_RefNo") %>' /> 
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Emp ID" SortExpression="Employee_ID" ItemStyle-Width ="100px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkEmployeeID"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Employee_ID") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Employee" SortExpression="Employee_Name" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkEmployeeName"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Employee_Name") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Supervisor" SortExpression="ReportingTo_Name" ItemStyle-Width ="150px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkReportingTo"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("ReportingTo_Name") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="HOD" SortExpression="HOD_Name" ItemStyle-Width ="150px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkHOD"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("HOD_Name") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Item Provider" SortExpression="ItemProvider_Desc" ItemStyle-Width ="110px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkItemProvider"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("ItemProvider_Desc") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Form Status" SortExpression="Status_Desc" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkFormStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Status_Desc") %>' />
          </ItemTemplate>
        </asp:TemplateField>      
        <asp:TemplateField HeaderText="Item" SortExpression="" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkItemDesc"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Item_Description") %>' />
          </ItemTemplate>
        </asp:TemplateField>   
        <asp:TemplateField HeaderText="Qty" SortExpression="" ItemStyle-Width ="100px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkQty"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Quantity") %>' />
          </ItemTemplate>
        </asp:TemplateField>      
        <asp:TemplateField HeaderText="Item Status" SortExpression="" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkItemStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("ItemDetail_Status_Desc") %>' />
          </ItemTemplate>
        </asp:TemplateField>    
        <asp:TemplateField HeaderText="Status Date" SortExpression="" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkStatusDate"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'   Text='<%# Bind("Status_Date") %>' />
          </ItemTemplate>
        </asp:TemplateField>                     
      </Columns>  
    </UserDefined:CustomGridview>
    
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchHandoverItem" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpHandoverItem">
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

