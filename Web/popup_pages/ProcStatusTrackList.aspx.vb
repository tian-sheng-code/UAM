
Partial Class ProcStatusTrackList
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub CheckSecurity()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures security is taken care.                                   ---
    '---  2. Object authorization will be handled by SetAuthorization sub.                 ---
    '-----------------------------------------------------------------------------------------

    Call UserManager.CheckSecurity()

  End Sub

  Private Sub CheckParameter()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

  End Sub
  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenPurchaseStatus

      gvwStatusTrack.Columns(0).HeaderText = Resources.Caption._Module & " ▼"
      gvwStatusTrack.Columns(1).HeaderText = Resources.Caption.ReferenceNo
      gvwStatusTrack.Columns(2).HeaderText = Resources.Caption.LastUpdatedBy
      gvwStatusTrack.Columns(3).HeaderText = Resources.Caption.LastUpdatedDate
      gvwStatusTrack.EmptyDataText = Resources.Message.GridNoRecord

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

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not IsPostBack Then
      txtUserID.Value = GeneralManager.GetCurrentUserID
    End If

  End Sub

#End Region

#Region "Sub / Function"
  Protected Sub gvwStatusTrack_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwStatusTrack.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwStatusTrack.Columns.Count - 1
      gvwStatusTrack.Columns(i).HeaderText = gvwStatusTrack.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Title"
        gvwStatusTrack.Columns(0).HeaderText = gvwStatusTrack.Columns(0).HeaderText + strDirection
      Case "Ref_Own_No"
        gvwStatusTrack.Columns(1).HeaderText = gvwStatusTrack.Columns(1).HeaderText + strDirection
      Case "Creation_By"
        gvwStatusTrack.Columns(2).HeaderText = gvwStatusTrack.Columns(2).HeaderText + strDirection
      Case Else
        gvwStatusTrack.Columns(3).HeaderText = gvwStatusTrack.Columns(3).HeaderText + strDirection
    End Select

  End Sub

#End Region

End Class

