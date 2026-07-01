<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="ShowPopup.ascx.vb" Inherits="ShowPopup" %>

<%------------------------------------------------------------------------------------- 

  ShowPopupOK.ascx
  This modal popup is used to prompt message
  
-------------------------------------------------------------------------------------%>   

<asp:Button runat="server" ID="btnPopupHiddenForModal" style="display: none" />
<ajaxToolKit:ModalPopupExtender ID="mpePopup" runat="server" TargetControlID="btnPopupHiddenForModal" PopupControlID="pnlPopup" BackgroundCssClass="cssPopupModalBackground"/>

<asp:Panel ID="pnlPopup" runat="server" CssClass="cssModalPopup ModalPopup-custom" style="display:none;">
                <div class="modal-content rounded-0">
                    <asp:UpdatePanel runat="server" ID="udppnlPoprp"  UpdateMode="Conditional">
                        <ContentTemplate> 
                            <div class="modal-body p-4 px-5">
                                <div class="main-content text-center">
                                    <a href="#" class="close-btn" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true"><span class="icon-close2"></span></span>
                                    </a>
                                    <div>
                                        <asp:Image runat="server" style="height:60px;" ID="imgIcon" ImageUrl="~/Images/icons/Warning_Red.png" />
                                    </div>
                                    <div>
                                        <asp:Label runat="server" ID="lblTitle" Text="Information" CssClass="modal-title" />
                                        <asp:Label runat="server" ID="lblPopupMessage" Text="Error" />

                                        <div class="d-flex modal-btn-panel">
                                            <div class="mx-auto">
                                                <asp:Button ID="btnPopupOK"     runat="server" Text="OK"     class="cssButton" CausesValidation="false" OnClick="btnPopupOK_Click"     />
                                                <asp:Button ID="btnPopupCancel" runat="server" Text="Cancel" class="cssButton" CausesValidation="false" OnClick="btnPopupCancel_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </asp:Panel>

                

<%--<script type="text/javascript">
  function AlertHide() {
    var modalPopupBehavior = $find('programmaticModalPopupBehavior');
    modalPopupBehavior.hide();
  }
</script> --%>