<%@ Page Language="VB" MasterPageFile="~/ReportMasterPage.master" AutoEventWireup="false" CodeBehind="CrystalReportView.aspx.vb"  Inherits="CrystalReportView" %>
<%@ Register Namespace="CrystalDecisions.Web" TagPrefix="CR" Assembly="CrystalDecisions.Web, Version=12.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager runat="server" />
  <%--<table>
  <tr>
    <td><asp:Label Width="100px" runat="server" ID="lblPrinter" Text="Printer List:" /></td>
    <td width="330px"><asp:DropDownList ID="lstPrinters"      runat="server" Width="300px" class="cssDropdownMandatory"/>
    </td>
    <td><asp:Button ID="btnPrint" runat="server" Text="Print"  OnClick="btnPrint_Click" class="cssButton" /></td>
    <td>   
      <asp:HiddenField ID="txtReportID" runat="server" />
    </td>
  </tr>
  </table>--%>
  <table  >
  <tr>
    <td>
    <CR:CrystalReportViewer ID="cryViewer" runat="server"  
      AutoDataBind="True" Height="1106px" DisplayToolbar="True" 
      BorderColor="Beige"   
      BorderStyle="Solid"
      BorderWidth="1px" 
      HasCrystalLogo="False" 
      HasToggleGroupTreeButton="False" 
      HasToggleParameterPanelButton="False" 
      ToolPanelView="None" 
      PrintMode="ActiveX"  
      />
    </td>
  </tr>
</table> 

     
</asp:Content>