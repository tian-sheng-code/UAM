Imports System.IO

Partial Class SystemDeactivateAudit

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
          frmData.DefaultMode = FormViewMode.ReadOnly
          frmData.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmData.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmData_DataBound() Handles frmData.DataBound

    '--- To Set-Up User ID for the First Time
    Dim strSystemCode As String = HttpUtility.UrlEncode(Request.QueryString("id"))
    Dim txtSystemCode As HiddenField = CType(frmData.FindControl("txtSystemCode"), HiddenField)
    txtSystemCode.Value = strSystemCode
    '--- End of Setting-up User ID for the First Time

    Call SetUserInterfaceLanguage()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmData.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmData.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmData.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmData.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmData.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseAudit As Button = CType(frmData.FindControl("btnCloseAudit"), Button)
      Dim txtCreationDate As TextBox = CType(frmData.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmData.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseAudit.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ScreenMasterSystemDeactivateBrowse & " > " & Resources.Caption.ScreenSystemEntry & " > " & Resources.Caption.ScreenAudit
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

  Protected Sub btnCloseAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()
    Dim txtSystemCode As HiddenField = CType(frmData.FindControl("txtSystemCode"), HiddenField)
    Response.Redirect("SystemDeactivateEntry.aspx?id=" & txtSystemCode.Value)
  End Sub

  Protected Sub dtsData_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsData.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("MSDA008", False)

  End Sub

#End Region

End Class

