<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="RptEmployeeItem.aspx.vb" Inherits="RptEmployeeItem" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
   
  
   
      <%-- buttons --%>
    <div class="buttons"> 
        <asp:Label ID="lblPageTitle" runat="server" Text="Report" CssClass="cssScreenTitle"/> 
        <asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick ="btnPrint_Click"  class="cssButtonMid" />   
    </div>
 <br /><br /> 
  
    <%-- search --%>
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv" >
        <table style="margin-top:10px; width ='100%'">
          <tr>
              <td  style="width:100px"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" /></td>
              <td valign="top" > 
                 <asp:DropDownList ID="lstEmployee" runat="server"  Width="275px" class="cssDropdown"   OnDataBound="lst_DataBound" />  
              </td>
              <td style="width:50px"></td> 
              <td  style="width:100px"><asp:label ID="lblItemCategory" runat="server" Text="Item Category" /></td>
              <td valign="top" > 
                   
                 <asp:DropDownList ID="lstItemCategory"  runat="server"  Width="275px" class="cssDropdown"   OnDataBound="lst_DataBound"   />  
              </td>  
          </tr>
          <tr style="display:none;">
              <td  style="width:100px"><asp:label ID="lblStatus" runat="server" Text="Status" /></td>
              <td valign="top" > 
                 <asp:DropDownList ID="lstStatus" runat="server"  Width="275px" class="cssDropdown"   OnDataBound="lst_DataBound" />  
              </td>
              <td style="width:50px"></td>  
              <td  style="width:100px"> </td>
              <td valign="top" > 
                
              </td>  
          </tr>
       </table> 

    </div> 
  </asp:Panel> 
</asp:Content>

