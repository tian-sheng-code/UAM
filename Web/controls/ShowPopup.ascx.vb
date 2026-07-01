
Partial Class ShowPopup

  Inherits System.Web.UI.UserControl

  Public Delegate Sub ClickEventHandler(ByVal sender As Object, ByVal e As System.EventArgs)
  Public Event btnOK_Click As ClickEventHandler
  Public Event btnCancel_Click As ClickEventHandler

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    Call SetUserInterfaceLanguage()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      btnPopupOK.Text = Resources.Caption.ButtonOK
      btnPopupCancel.Text = Resources.Caption.ButtonCancel

    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnPopupOK_Click()

    Dim args As New System.EventArgs
    mpePopup.Hide()
    RaiseEvent btnOK_Click(Me, args)

  End Sub

  Protected Sub btnPopupCancel_Click()

    Dim args As New System.EventArgs
    mpePopup.Hide()
    RaiseEvent btnCancel_Click(Me, args)

  End Sub

#End Region

#Region "Sub / Function"

  Public Sub Show(ByVal rStrMessage As String, ByVal rstrMsgType As String)

    Select Case rstrMsgType
      Case "E" '--- Error
        imgIcon.ImageUrl = "~/images/icons/iconError.gif"
        lblTitle.Text = Resources.Caption._Error
                'pnlPopup.BackColor = System.Drawing.ColorTranslator.FromHtml("#FCCCD4")
                btnPopupCancel.Visible = False
      Case "I" '--- Information
                imgIcon.ImageUrl = "~/images/icons/iconInformation.gif"
                lblTitle.Text = Resources.Caption.Information
                'pnlPopup.BackColor = System.Drawing.ColorTranslator.FromHtml("#D9D9FA")
                btnPopupCancel.Visible = False
      Case "W" '--- Warning
        imgIcon.ImageUrl = "~/images/icons/iconWarning.gif"
        lblTitle.Text = Resources.Caption.Warning
                'pnlPopup.BackColor = System.Drawing.ColorTranslator.FromHtml("#f8f06d")
                btnPopupCancel.Visible = False
      Case "C" '--- Confirmation
        imgIcon.ImageUrl = "~/images/icons/iconConfirmation.gif"
        lblTitle.Text = Resources.Caption.Confirmation
                'pnlPopup.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFF582")
                btnPopupCancel.Visible = True
      Case Else
        Call GeneralManager.RedirectToErrorPage()
    End Select

        lblPopupMessage.Text = rStrMessage
        udppnlPoprp.Update()

        Session("gSessionLogin").PopupMessage_Content = ""
    Session("gSessionLogin").PopupMessage_Type = ""

    mpePopup.Show()

  End Sub

  Public Sub Hide()

    mpePopup.Hide()

  End Sub

#End Region

End Class
