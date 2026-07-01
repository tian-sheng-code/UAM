<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="ViewRequestForm.aspx.vb" Inherits="popup_pages_ViewRequestForm" %>

<%@ Register Src="~/controls/RequestStatus.ascx" TagPrefix="UserDefined" TagName="RequestStatus" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <asp:HiddenField ID="txtRequestCategory" runat="server" />
    <asp:HiddenField ID="txtRequestSysNo" runat="server" />
    <asp:HiddenField ID="txtEmpID" runat="server" />

    <asp:Panel runat="server" ID="pnlStatus" Visible="true">
        <br />
        <div style="background-color: white!important;">
            <UserDefined:RequestStatus runat="server" ID="udcRequestStatus" />
        </div>
    </asp:Panel>

    <div>
        <div style="background-color: white!important; position: relative; z-index: 999;" align="right">

            <asp:Panel runat="server" ID="pnlCancel" Visible="false">
                <br />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="cssButtonSemiLong" OnClick="btnCancel_Click" CausesValidation="false" />
                <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmCancelRequest" runat="server" TargetControlID="btnCancel" DisplayModalPopupID="mpeCancelRequest" />

                <ajaxToolkit:ModalPopupExtender ID="mpeCancelRequest" runat="server" TargetControlID="btnCancel" PopupControlID="pnlCancelRequest" OkControlID="btnCancelRequestOK" CancelControlID="btnCancelRequestCancel" BackgroundCssClass="cssPopupModalBackground" Y="5" />

                <asp:Panel ID="pnlCancelRequest" runat="server" CssClass="cssModalPopup ModalPopup-custom" Style="display: none">

                    <div class="modal-content rounded-0">
                        <div class="modal-body p-4 px-5">
                            <div class="main-content text-center">
                                <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><span class="icon-close2"></span></span>
                                </a>
                                <div class="warp-icon mb-4">
                                    <asp:Image runat="server" Height="36" ID="imgCancelRequestIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblCancelRequestTitle" Text="Confirmation" CssClass="modal-title" />
                                    <asp:Literal runat="server" ID="litReactivateUserConfirmation" Text="Are you sure want to cancel request?" />
                                    <div class="d-flex modal-btn-panel">
                                        <div class="mx-auto">
                                            <asp:Button ID="btnCancelRequestOK" runat="server" Text="OK" class="cssButton" />
                                            <asp:Button ID="btnCancelRequestCancel" runat="server" Text="Cancel" class="cssButton" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>




            </asp:Panel>
        </div>

        <div style="position: relative; z-index: 1;">
            <table width="100%">
                <tr>
                    <td style="height: 100%; width: 100%">
                        <asp:Label ID="ltEmbed" runat="server" />
                    </td>
                </tr>
            </table>
        </div>

        <!-- Reactivate user popup confirmation -->
    </div>

</asp:Content>


