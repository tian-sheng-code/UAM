
<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" ValidateRequest="false" AutoEventWireup="false" CodeFile="IssuedItemReport.aspx.vb" Inherits="report_IssuedItemReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
  
  <%-- select Item Category --%>
  <asp:ObjectDataSource ID="dtsItemCategory" runat="server" SelectMethod="GetItemCategoriesForDropdown_Issued" TypeName="ItemManager">
  </asp:ObjectDataSource>
  
  
  <%-- select Item   --%>
  <asp:ObjectDataSource ID="dtsItem" runat="server" SelectMethod="GetItemForDropdown_Issued" TypeName="ItemManager">
      <SelectParameters>
        <asp:ControlParameter     ControlID="lstSearchItemCategory"               Name="rStrItemCategory"             Type="String" PropertyName="SelectedValue" DefaultValue ="" />
      </SelectParameters> 
  </asp:ObjectDataSource>
   
  
   
   <%-- buttons --%>
 <div class="buttons">

     <asp:Label ID="lblPageTitle" runat="server" Text="Issued Item Report" CssClass="cssScreenTitle"/> 
     <asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick ="btnPrint_Click"  class="cssButtonMid" />
    
 </div>
 <br /><br /> 
  
    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv" > 
      <table style="margin-top:10px; width ='100%'">  
      <tr>  
        <td  style="width:150px"><asp:Label ID="lblItemCategory" runat="server" Text="Item Category"/></td>
        <td ></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstSearchItemCategory" runat="server" DataSourceID="dtsItemCategory" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" AutoPostBack="true" OnDataBound ="Dropdown_DataBound" />
            <asp:RequiredFieldValidator ID="rfvItemCategory" runat="server" ControlToValidate="lstSearchItemCategory" ErrorMessage="Please select Item Category" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItemCategory" runat="Server" TargetControlID="rfvItemCategory" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
        <td> </td>
        <td> </td>
        <td></td>
        <td></td> 
      </tr> 
      <tr>  
        <td  style="width:150px"><asp:Label ID="lblItem" runat="server" Text="Item"/></td>
        <td></td>
        <td  style="width:150px">
            <asp:DropDownList ID="lstSearchItem" runat="server" DataSourceID="dtsItem" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" OnDataBound ="Dropdown_DataBound"/>
            <asp:RequiredFieldValidator ID="rfvItem" runat="server" ControlToValidate="lstSearchItem" ErrorMessage="Please select Item" Display="None" InitialValue=""/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceItem" runat="Server" TargetControlID="rfvItem" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
        </td>
         <td> </td>
        <td> </td>
        <td></td>
        <td></td> 
      </tr> 
      </table>    
    
    </div>  
   
  </asp:Panel>
     
 
</asp:Content>