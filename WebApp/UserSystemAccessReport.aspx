
<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeFile="UserSystemAccessReport.aspx.vb" Inherits="UserSystemAccessReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
  
  <%-- select company --%>
  <asp:ObjectDataSource ID="dtsOrgStructList" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
  </asp:ObjectDataSource>

  <%-- select Department --%>
  <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptList" TypeName="OrgStructManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="lstCompany"     Name="rStrOrgStructCode"   DefaultValue=""          Type="String" PropertyName="SelectedValue" />
       <%--<asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />--%>
    </SelectParameters>    
  </asp:ObjectDataSource>
  
      <%-- select Application --%>
  <asp:ObjectDataSource ID="dtsSystemList" runat="server" SelectMethod="GetMasterSystemForDropdown" TypeName="SystemAccessManager">
  </asp:ObjectDataSource>
  
  <%-- select Employee   --%>
  <asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetEmployeesByDepartment" TypeName="EmployeeManager">
     <SelectParameters>
      <asp:ControlParameter ControlID="lstCompany"     Name="rStrOrgStructCode"   DefaultValue=""          Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstDepartment"     Name="rStrDepartmentCode"   DefaultValue=""          Type="String" PropertyName="SelectedValue" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object"  />
      <asp:Parameter            Name="rStrSort"      Type="String" DefaultValue="" />
      </SelectParameters>
         </asp:ObjectDataSource>
  
  
      <%-- buttons --%>
 <div class="buttons"> 
     <asp:Label ID="lblPageTitle" runat="server" Text="User System Access Report" CssClass="cssScreenTitle"/> 
      <asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick ="btnPrint_Click"  class="cssButtonMid" />
      <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel"  OnClick ="btnExportToExcel_Click"  class="cssButtonMid" />      
 </div>
 <br /><br /> 
  
    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv" >
       
      <table style="margin-top:10px; width ='100%'"> 
      <tr>  
        <td  style="width:150px"><asp:Label ID="lblCompany" runat="server" Text="Company"/></td>
        <td></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstCompany" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="200px" class="cssDropdownMandatory"  OnDataBound="Dropdown_DataBound" OnSelectedIndexChanged ="lstCompany_OnSelectedIndexChanged" AutoPostBack ="true" />
        </td>
         <td style="width:100px"> </td>
        
          <td  style="width:150px"><asp:Label ID="lblApplication" runat="server" Text="Application"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstApplication" runat="server" DataSourceID="dtsSystemList" DataTextField="System_Description" DataValueField="System_Code" Width="200px" class="cssDropdownMandatory"   OnDataBound="Dropdown_DataBound"/>
        </td>
        <td></td> 
      </tr>
    
          <tr>  
        <td  style="width:150px"><asp:Label ID="LblDepartment" runat="server" Text="Department"/></td>
        <td></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstDepartment" runat="server" DataSourceID="dtsDepartmentList" DataTextField="Combination_Description" DataValueField="Dept_Code" Width="200px" class="cssDropdownMandatory"  OnDataBound="Dropdown_DataBound " OnSelectedIndexChanged ="lstDepartment_OnSelectedIndexChanged" AutoPostBack ="true"/>
        </td>
        <td style="width:100px"> </td>
        <td  style="width:150px"><asp:Label ID="lblUser" runat="server" Text="User"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstUser" runat="server" DataSourceID="dtsEmployeeList" DataTextField="Employee_Name" DataValueField="Employee_ID" Width="200px" class="cssDropdownMandatory"   OnDataBound="Dropdown_DataBound"/>
        </td>
        <td></td> 
      </tr>
    
       <tr>
         <td><asp:Label ID="lblGroupBy" runat="server" Text="Group By"/></td>
         <td></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstGroupBy" runat="server" Width="200px" class="cssDropdownMandatory" >
            </asp:DropDownList>
        </td>
       </tr>
      </table>    

    
    </div>  
   
  </asp:Panel>
  
 
</asp:Content>
