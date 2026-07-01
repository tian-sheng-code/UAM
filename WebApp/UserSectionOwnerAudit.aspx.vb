Imports System.IO

Partial Class UserSectionOwnerAudit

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
      If (Request.QueryString("uid") IsNot Nothing) And (Request.QueryString("mid") IsNot Nothing) Then
        If (HttpUtility.UrlEncode(Request.QueryString("uid")) = Request.QueryString("uid")) And (HttpUtility.UrlEncode(Request.QueryString("mid")) = Request.QueryString("mid")) Then
          frmUserSectionOwner.DefaultMode = FormViewMode.ReadOnly
          frmUserSectionOwner.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmUserSectionOwner.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmUser_DataBound() Handles frmUserSectionOwner.DataBound

    '--- To Set-Up User ID and Section ID for the First Time
    Dim strUserID As String = HttpUtility.UrlEncode(Request.QueryString("uid"))
    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
    txtUserID.Value = strUserID

    Dim strSectionID As String = HttpUtility.UrlEncode(Request.QueryString("mid"))
    Dim txtSectionID As HiddenField = CType(frmUserSectionOwner.FindControl("txtSectionID"), HiddenField)
    txtSectionID.Value = strSectionID
    '--- End of Setting-up User ID and Section ID for the First Time

    Call SetUserInterfaceLanguage()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmUserSectionOwner.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmUserSectionOwner.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmUserSectionOwner.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmUserSectionOwner.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmUserSectionOwner.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseUserSectionOwnerAudit As Button = CType(frmUserSectionOwner.FindControl("btnCloseUserSectionOwnerAudit"), Button)
      Dim txtCreationDate As TextBox = CType(frmUserSectionOwner.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmUserSectionOwner.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseUserSectionOwnerAudit.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ScreenUserBrowse & " > " & Resources.Caption.ScreenUserEntry & " > " & Resources.Caption.ScreenUserSectionOwnerEntry & " > " & Resources.Caption.ScreenUserSectionOwnerAudit
      Page.Title = Resources.Caption.ScreenUserSectionOwnerAudit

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

  Protected Sub btnCloseUserSectionOwnerAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()
    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmUserSectionOwner.FindControl("txtSectionID"), HiddenField)
    Response.Redirect("UserSectionOwnerEntry.aspx?uid=" & txtUserID.Value & "&mid=" & txtSectionID.Value)
  End Sub

  Protected Sub dtsUserSectionOwner_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserSectionOwner.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("USOW008", False)

  End Sub

#End Region

End Class

