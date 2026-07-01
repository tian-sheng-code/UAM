Imports System.IO

Partial Class UserGroupAudit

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
      If (Request.QueryString("uid") IsNot Nothing) And (Request.QueryString("gcd") IsNot Nothing) Then
        If (HttpUtility.UrlEncode(Request.QueryString("uid")) = Request.QueryString("uid")) And (HttpUtility.UrlEncode(Request.QueryString("gcd")) = Request.QueryString("gcd")) Then
          frmUserGroup.DefaultMode = FormViewMode.ReadOnly
          frmUserGroup.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmUserGroup.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmUser_DataBound() Handles frmUserGroup.DataBound

    '--- To Set-Up User ID and Group Code for the First Time
    Dim strUserID As String = HttpUtility.UrlEncode(Request.QueryString("uid"))
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    txtUserID.Value = strUserID

    Dim strGroupCode As String = HttpUtility.UrlEncode(Request.QueryString("gcd"))
    Dim txtGroupCode As HiddenField = CType(frmUserGroup.FindControl("txtGroupCode"), HiddenField)
    txtGroupCode.Value = strGroupCode
    '--- End of Setting-up User ID and Group Code for the First Time

    Call SetUserInterfaceLanguage()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmUserGroup.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmUserGroup.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmUserGroup.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmUserGroup.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmUserGroup.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseUserGroupAudit As Button = CType(frmUserGroup.FindControl("btnCloseUserGroupAudit"), Button)
      Dim txtCreationDate As TextBox = CType(frmUserGroup.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmUserGroup.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseUserGroupAudit.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ScreenUserBrowse & " > " & Resources.Caption.ScreenUserEntry & " > " & Resources.Caption.ScreenUserGroupEntry & " > " & Resources.Caption.ScreenUserGroupAudit
      Page.Title = Resources.Caption.ScreenUserGroupAudit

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

  Protected Sub btnCloseUserGroupAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim txtGroupCode As HiddenField = CType(frmUserGroup.FindControl("txtGroupCode"), HiddenField)
    Response.Redirect("UserGroupEntry.aspx?uid=" & txtUserID.Value & "&gcd=" & txtGroupCode.Value)
  End Sub

  Protected Sub dtsUserGroup_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("UGRP008", False)

  End Sub

#End Region

End Class

