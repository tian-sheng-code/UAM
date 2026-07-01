<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="BankTokenReport.aspx.vb" Inherits="BankTokenReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />


<%-- select bank --%>
<asp:ObjectDataSource ID="dtsMasterBankToken" runat="server" SelectMethod="GetBankTokenBankList" TypeName="RequestItemManager">
  <SelectParameters>
  <asp:ControlParameter ControlID="lstCompany"     Name="rStrOrgStructCode"   DefaultValue=""          Type="String" PropertyName="SelectedValue" />
      </SelectParameters>
</asp:ObjectDataSource>

<%-- select Employee --%>
<asp:ObjectDataSource ID="dtsEmployeeList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager">
 
</asp:ObjectDataSource> 
  <%-- select Department --%>
  <asp:ObjectDataSource ID="dtsDepartmentList" runat="server" SelectMethod="GetOrgStructDeptByHODList" TypeName="OrgStructManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="lstCompany"     Name="rStrOrgStructCode"   DefaultValue=""          Type="String" PropertyName="SelectedValue" />
       <%--<asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />--%>
    </SelectParameters>    
  </asp:ObjectDataSource>

    <%-- select Status --%>

   <asp:ObjectDataSource ID="dtsHandoverItemDetailStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSHANDOVERITEMDETAILSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  
    <asp:ObjectDataSource ID="dtsMasterBankTokenGroup" runat="server" SelectMethod="GetMasterBankTokenEntityGroupList" TypeName="MasterBankTokenEntityGroupManager" SortParameterName="rStrSort">
        <SelectParameters>
          <asp:QueryStringParameter Name="rStrGroupCode" DefaultValue="" Type="String" />
          <asp:QueryStringParameter Name="rStrGroupDescription" DefaultValue="" Type="String" />
          <asp:QueryStringParameter Name="rStrBankCode" DefaultValue="" Type="String" />
          <asp:QueryStringParameter Name="rStrLocationCode" DefaultValue="" Type="String" />
          <asp:QueryStringParameter Name="rStrOrgStructCode" DefaultValue="" Type="String" />
          <asp:QueryStringParameter Name="rStrStatus" DefaultValue="" Type="String" />
          <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
        </SelectParameters>
  </asp:ObjectDataSource>
 
   <%-- buttons --%>
 <div class="buttons">
     <asp:Label ID="lblPageTitle" runat="server" Text="Issued Item Report" CssClass="cssScreenTitle"/> 
     <asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick ="btnPrint_Click"  class="cssButtonMid" />
   <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel"  OnClick ="btnExportToExcel_Click"  class="cssButtonMid" />      
 </div>
 <br /><br /> 
  
    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv" >
       
      <table style="margin-top:10px; width ='100%'"> 
      <tr> 
          <td  style="width:150px"><asp:label ID="lblBank" runat="server" Text="Bank"  /></td>
        <td></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsMasterBankToken" DataTextField="Description" DataValueField="Code" Width="250px" class="cssDropdown" OnDataBound="Dropdown_DataBound" OnSelectedIndexChanged="lstBank_SelectedIndexChanged" AutoPostBack="true"/>
           </td> 
       
         <td style="width:100px"> </td>
        <td  style="width:150px"><asp:label ID="lblEmployee" runat="server" Text="Employee"  /></td>
        <td></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstEmployee" runat="server" DataSourceID="dtsEmployeeList" DataTextField="User_Name" DataValueField="User_ID" Width="250px" class="cssDropdown" OnDataBound="Dropdown_DataBound" />
           </td>
          
      </tr>
    
   <tr>  
         
              <td  style="width:150px"><asp:label ID="lblCompanyGroup" runat="server" Text="Company Group" /></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstCompanyGroup" runat="server" DataSourceID="dtsMasterBankTokenGroup" DataTextField="Description" DataValueField="Code"  Width="250px" class="cssDropdown" OnDataBound="Dropdown_DataBound" OnLoad="Dropdown_DataBound"  OnSelectedIndexChanged="lstCompanyGroup_SelectedIndexChanged" AutoPostBack="true"/>
        </td>
      
        <td style="width:100px"> </td>
        <td  style="width:150px"><asp:Label ID="lblStatus" runat="server" Text="Status" Visible="false"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstStatus" runat="server"   DataSourceID="dtsHandoverItemDetailStatusList" Visible="false" DataTextField="Description" DataValueField="Code" Width="250px" class="cssDropdown" OnDataBound="lstStatus_DataBound"  />
        </td>
      
      </tr>


              <tr>  
         
              <td  style="width:150px"><asp:Label ID="lblCompany" runat="server" Text="User" Visible="false" /></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstCompany" runat="server"  Width="150px" class="cssDropdown" Visible="false" OnDataBound="Dropdown_DataBound" OnLoad="Dropdown_DataBound" />
        </td>
        <td></td> 
        <td style="width:100px"> </td>
        <td  style="width:150px"> </td>
        <td ></td>
        <td  style="width:150px">
            
        </td>
        <td></td> 
      </tr>
      
      </table>   
    </div>  
   
  </asp:Panel>
</asp:Content> 

