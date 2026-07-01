
Partial Class CommonMasterPage
  Inherits System.Web.UI.MasterPage

  Public Event ShowPopup_btnOK_Click As eventhandler

  Public Sub ShowPopup(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    popShowPopup.Show(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub popShowPopup_btnOK_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles popShowPopup.btnOK_Click
    RaiseEvent ShowPopup_btnOK_Click(Me, EventArgs.Empty)
  End Sub

  Protected Sub Page_Load() Handles Me.Load
    
  End Sub

End Class

