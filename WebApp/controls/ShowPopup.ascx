<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ShowPopup.ascx.vb" Inherits="ShowPopup" %>

<%------------------------------------------------------------------------------------- 

  ShowPopupOK.ascx
  This modal popup is used to prompt message
  
-------------------------------------------------------------------------------------%>   

<asp:Button runat="server" ID="btnPopupHiddenForModal" style="display: none" />
<ajaxToolKit:ModalPopupExtender ID="mpePopup" runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlPopup" BackgroundCssClass="cssPopupModalBackground"/>

<asp:Panel ID="pnlPopup" runat="server" CssClass="cssModalPopup" Style="display: none">  
  <table style="width:100%; text-align:left">
  <tr>
    <td style="width:50px"><asp:Image runat="server" ID="imgIcon" ImageUrl="~/images/icons/iconWarning.gif" /></td>
    <td><asp:Label runat="server" ID="lblTitle" Font-Bold="true"/></td>
  </tr>
  </table>
  .............................................................................................................................
  <br /><br />
  <center><asp:Label runat="server" ID="lblPopupMessage" Text="Error"/></center>
  <div style="text-align: center;">
    <br><br>
<%--    <asp:Button ID="btnPopupOK"     runat="server" Text="OK"     class="cssButton" CausesValidation="false" OnClick="btnPopupOK_Click"     OnClientClick="javascript:AlertHide();" />
    <asp:Button ID="btnPopupCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" OnClick="btnPopupCancel_Click" OnClientClick="javascript:AlertHide();" />--%>
    <asp:Button ID="btnPopupOK"     runat="server" Text="OK"     class="cssButton" CausesValidation="false" OnClick="btnPopupOK_Click"     />
    <asp:Button ID="btnPopupCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" OnClick="btnPopupCancel_Click" />
  </div>
</asp:Panel>                  

<%--<script type="text/javascript">
  function AlertHide() {
    var modalPopupBehavior = $find('programmaticModalPopupBehavior');
    modalPopupBehavior.hide();
  }
</script> --%>