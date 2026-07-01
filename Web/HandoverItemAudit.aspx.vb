Imports System.IO

Partial Class HandoverItemAudit
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()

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
          frmHandoverItem.DefaultMode = FormViewMode.ReadOnly
          frmHandoverItem.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If

      If (frmHandoverItem.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmHandoverItem_DataBound() Handles frmHandoverItem.DataBound

    '--- To Set-Up id for the First Time
    Dim strHandoverSysNo As String = HttpUtility.UrlEncode(Request.QueryString("id"))
    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    txtHandoverSysNo.Value = strHandoverSysNo
    '--- End of Setting-up id for the First Time

    Call SetUserInterfaceLanguage()
    Call SetAuthorization()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmHandoverItem.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmHandoverItem.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmHandoverItem.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmHandoverItem.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmHandoverItem.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseHandoverItemAudit As Button = CType(frmHandoverItem.FindControl("btnCloseHandoverItemAudit"), Button)
      Dim txtSourceTable As HiddenField = CType(frmHandoverItem.FindControl("txtSourceTable"), HiddenField)
      Dim txtCreationDate As TextBox = CType(frmHandoverItem.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmHandoverItem.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenHandoverItemEntry & " > " & Resources.Caption.ScreenHandoverItemAudit
      Page.Title = Resources.Caption.ScreenHandoverItemAudit
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseHandoverItemAudit.Text = Resources.Caption.ButtonClose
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

  Protected Sub btnCloseHandoverItemAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()

    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    Response.Redirect("HandoverItemEntry.aspx?id=" & txtHandoverSysNo.Value)

  End Sub

  Protected Sub dtsHandoverItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("IHHD008", False)

  End Sub

#End Region

End Class
