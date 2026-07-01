<%@ Control Language="VB" AutoEventWireup="false" CodeFile="RequestStatus.ascx.vb" Inherits="controls_RequestStatus" %>
 
<table><tr><td>

    <%= GetResultStatus()%>
    <asp:HiddenField runat="server" ID="txtRequestSysNo" />
    <asp:HiddenField runat="server" ID="txtRequestCategory" /> 
  </td></tr>
  <tr><td>
    <asp:Panel ID="pnlRemarks" runat="server" Visible="false">
      <table>
        <tr>
          <td>
            <asp:Label runat="server" ID="lblRemarks" Text="Remarks" CssClass="cssLabel"></asp:Label>
          </td>
        </tr>
        <tr>
          <td>
            <asp:TextBox ID="txtRemarks" runat="server" ReadOnly="true" CssClass="cssTextBoxReadOnly" Width="1100px" Height="40px" TextMode="MultiLine" ></asp:TextBox>
          </td>

        </tr>

      </table>

    </asp:Panel>

  </td></tr></table>