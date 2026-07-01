Imports System.IO

Partial Class UserGroupAccessControlAudit
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetAuthorization()

  End Sub

  Private Sub CheckSecurity()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures security is taken care.                                   ---
    '-----------------------------------------------------------------------------------------

    Call UserManager.CheckSecurity()

  End Sub

  Private Sub CheckParameter()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          frmUser.DefaultMode = FormViewMode.ReadOnly
          frmUser.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmUser.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmUser_DataBound() Handles frmUser.DataBound

    '--- To Set-Up User ID for the First Time
    Dim strUserID As String = HttpUtility.UrlEncode(Request.QueryString("id"))
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    txtUserID.Value = strUserID
    '--- End of Setting-up User ID for the First Time

    Call SetUserInterfaceLanguage()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmUser.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmUser.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmUser.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmUser.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseUserAudit As Button = CType(frmUser.FindControl("btnCloseUserAudit"), Button)
      Dim txtCreationDate As TextBox = CType(frmUser.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmUser.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseUserAudit.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ScreenUserBrowse & " > " & Resources.Caption.ScreenUserEntry & " > " & Resources.Caption.ScreenUserAudit
      Page.Title = Resources.Caption.ScreenUserAudit
      txtCreationDate.ToolTip = LCase(GeneralManager.GetDateTimeReadOnlyFormatConfig)
      txtLastUpdatedDate.ToolTip = LCase(GeneralManager.GetDateTimeReadOnlyFormatConfig)

    End If

  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_AuditScreen()

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUserAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Response.Redirect("UserGroupAccessControlEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t"))
  End Sub

  Protected Sub dtsUser_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUser.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("MUGR008", False)

  End Sub

#End Region

End Class
