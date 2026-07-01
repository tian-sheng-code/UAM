<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="ApprovalForm.aspx.vb" Inherits="popup_pages_ApprovalForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
    <script type="text/javascript">
        function refreshAndClose() {
            window.opener.location.reload(true);
            window.close();
        }
    </script>

    <%--<body onbeforeunload="refreshAndClose();" >--%>

    <asp:HiddenField ID="txtRequestStatus" runat="server" />
    <asp:HiddenField ID="txtRequestCategory" runat="server" />
    <asp:HiddenField ID="txtRequestSysNo" runat="server" />
    <asp:HiddenField ID="txtEmpID" runat="server" />
    <%--    <asp:UpdatePanel ID="udpApproval" runat="server" UpdateMode="Conditional" >
    <ContentTemplate> --%>
    <asp:Panel runat="server" ID="pnlButton">
        <div style="z-index: 1">
            <%--class="buttonsPopup"--%>

            <table width="100%">
                <tr>
                    <td align="left">
                        <asp:Label ID="lblRemark" runat="server" Text="Remark" /></td>
                </tr>
                <tr>

                    <td width="100%">
                        <asp:TextBox ID="txtRemark" runat="server" Width="100%" Height="40px" MaxLength="8000" TextMode="MultiLine" />
                        <asp:RequiredFieldValidator ID="rfvRemark" runat="server" ControlToValidate="txtRemark" ErrorMessage="Please enter Remark" Display="none" ValidationGroup="remark" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="rfvRemark" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblError" runat="server" class="cssTextBoxError" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <div class="loading" align="center" id="divwaiting" style="display: none">
                            <asp:Label ID="lblWaiting" runat="server" Text="Processing... "></asp:Label>
                            <asp:Image ID="imgSpinner" runat="server" ImageUrl="~/images/spinner.gif" />
                        </div>
                        <div style="display: inline-block; float: right;">
                            <asp:Button ID="btnApprove" runat="server" Text="Approve" class="cssButtonMid" OnClick="btnApprove_Click" CausesValidation="false" />
                            <asp:Button ID="btnReject" runat="server" Text="Reject" class="cssButtonMid" OnClick="btnReject_Click" ValidationGroup="remark" />
                        </div>
                    </td>
                </tr>
                <tr>
                </tr>
            </table>

        </div>
    </asp:Panel>


    <div style="z-index: 0; height: 100%">
        <table width="100%">
            <tr>
                <td style="height: 100%; width: 100%">
                    <asp:Literal ID="ltEmbed" runat="server" />
                </td>
            </tr>
        </table>


    </div>

    <!-- approval status is not match  -->
    <asp:Button runat="server" ID="btnPopupForUpdatedApproval" Style="display: none" />
    <ajaxToolkit:ModalPopupExtender ID="mpeUpdatedApproval" runat="server" TargetControlID="btnPopupForUpdatedApproval" PopupControlID="pnlUpdatedApproval" BackgroundCssClass="cssPopupModalBackground" />

    <asp:Panel ID="pnlUpdatedApproval" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

        <div class="modal-content rounded-0">
            <div class="modal-body p-4 px-5">
                <div class="main-content text-center">
                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                    </a>
                    <div class="warp-icon mb-4">
                        <asp:Image runat="server" Height="36" ID="imgUpdatedApproval" ImageUrl="~/Images/icons/Warning_Red.png" />
                    </div>
                    <div>
                        <asp:Label runat="server" ID="lblUpdatedApprovalTitle" Text="Error" CssClass="modal-title" />
                        <asp:Literal runat="server" ID="litUpdatedApproval" Text="UAM is unable to process your approval because the request has been updated by another user." />
                        <div class="d-flex modal-btn-panel">
                            <div class="mx-auto">
                                <asp:Button ID="btnUpdatedApprovalOK" runat="server" Text="OK" class="cssButton" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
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

