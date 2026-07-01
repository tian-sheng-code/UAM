<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="ViewRequestForm.aspx.vb" Inherits="popup_pages_ViewRequestForm" %>
<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server"> 
 
 
     <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
  <asp:HiddenField ID="txtRequestCategory"     runat="server" />
  <asp:HiddenField ID="txtRequestSysNo"     runat="server"  />
  <asp:HiddenField ID="txtEmpID"     runat="server"  />

       <asp:Panel runat="server" ID="pnlStatus" Visible="true" > 
        
        <br />
        <div style="background-color:white!important;"><UserDefined:RequestStatus runat="server" Id="udcRequestStatus" /></div>
      </asp:Panel>

  <table width="100%"  >
        <tr>
          <td style="height:100%;width:100%">
            <asp:Label ID="ltEmbed" runat="server"  />
            </td>
          </tr>
    </table>

  
  
</asp:Content>


