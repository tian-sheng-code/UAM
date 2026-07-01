
Partial Class InformationErrorPage

  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      lblPageTitle.Text = Resources.Caption.ScreenError

      lblLine01.Text = Resources.Message.ErrorLine01
      lblLine02.Text = Resources.Message.ErrorLine02
      lblLine03.Text = Resources.Message.ErrorLine03
      lblLine04.Text = Resources.Message.ErrorLine04
      lblLine05.Text = Resources.Message.ErrorLine05
      lblLine06.Text = Resources.Message.ErrorLine06
      lblLine07.Text = Resources.Message.ErrorLine07
      lblLine08.Text = Resources.Message.ErrorLine08
      lblLine09.Text = Resources.Message.ErrorLine09
      lblLine10.Text = Resources.Message.ErrorLine10

    End If

  End Sub

  Private Sub SetBrowserCompatibility()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely on browsers.          ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.CheckBrowser(Request.Browser) = "IE") Then
      '--- Put special treatment for IE here
    Else
      '--- Put special treatment for Non-IE here
    End If

  End Sub

#End Region

End Class
