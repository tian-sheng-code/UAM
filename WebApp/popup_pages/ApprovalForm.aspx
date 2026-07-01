<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="ApprovalForm.aspx.vb" Inherits="popup_pages_ApprovalForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server"> 
 <script type="text/javascript">
   function refreshAndClose() {
     window.opener.location.reload(true);
     window.close();
   }
</script>
<%--<body onbeforeunload="refreshAndClose();" >--%>

 
     <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
    <asp:HiddenField ID="txtRequestStatus"     runat="server" />
  <asp:HiddenField ID="txtRequestCategory"     runat="server" />
  <asp:HiddenField ID="txtRequestSysNo"     runat="server"  />
  <asp:HiddenField ID="txtEmpID"     runat="server"  />
<%--    <asp:UpdatePanel ID="udpApproval" runat="server" UpdateMode="Conditional" >
    <ContentTemplate> --%>
   <asp:Panel runat="server" ID="pnlButton" >
  <div  style="z-index:1"><%--class="buttonsPopup"--%>

     <table width="100%">
        <tr>
          <td><asp:Label ID="lblRemark" runat="server" Text="Remark" /></td>
          <td width="100%">
            <asp:TextBox      ID="txtRemark"  runat="server" Width="100%" Height="40px" MaxLength="8000"  TextMode="MultiLine"  />
            <asp:RequiredFieldValidator ID="rfvRemark" runat="server" ControlToValidate="txtRemark" ErrorMessage="Please enter Remark" Display="none" ValidationGroup="remark" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="rfvRemark" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" PopupPosition="Left" />          
             </td>
          </tr>
       <tr>
           <td>
               <asp:Label ID="lblError" runat="server" class="cssTextBoxError" />
           </td>
          <td   align="right">
            <div class="loading" align="center" id="divwaiting" style="display:none">
  <asp:Label ID="lblWaiting" runat ="server" Text="Processing... " ></asp:Label>
   <asp:Image ID="imgSpinner" runat="server" ImageUrl="~/images/spinner.gif"  />
</div>

            
              <asp:Button ID="btnApprove"   runat="server"  Text="Approve"      class="cssButtonMid" OnClick="btnApprove_Click" CausesValidation="false" />
            <asp:Button ID="btnReject"   runat="server"  Text="Reject"       class="cssButtonMid" OnClick="btnReject_Click" ValidationGroup="remark"  />
           
         </td>
       </tr>
       </table>    
     
    </div> 
     </asp:Panel> 
     

  <div style="z-index:0;height:100%">
  <table width="100%"  >
        <tr>
          <td style="height:100%;width:100%">
            <asp:Literal ID="ltEmbed" runat="server"  />
            </td>
          </tr>
    </table>

  
        </div>
  
   <!-- approval status is not match  -->
  <asp:Button runat="server" ID="btnPopupForUpdatedApproval" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeUpdatedApproval"  runat="server" TargetControlID="btnPopupForUpdatedApproval" PopupControlID="pnlUpdatedApproval" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlUpdatedApproval" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="imgUpdatedApproval" runat="server" ImageUrl="~/images/icons/iconError.gif" /></td>
      <td><asp:Label runat="server" ID="lblUpdatedApprovalTitle" Text="Error"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litUpdatedApproval" Text="UAM is unable to process your approval because the request has been updated by another user."/>
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnUpdatedApprovalOK" runat="server" Text="OK" class="cssButton" />
    </div>
  </asp:Panel>          

 <%--      </ContentTemplate>
        <Triggers>
          <asp:AsyncPostBackTrigger ControlID="btnApprove" EventName="Click" />
        </Triggers>
      </asp:UpdatePanel>--%>

    <%-- animation --%>
<%--  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpApproval">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>--%>
</asp:Content>

