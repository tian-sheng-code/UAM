Imports System.IO

Partial Class RequestItemAudit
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
          frmRequestItem.DefaultMode = FormViewMode.ReadOnly
          frmRequestItem.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If

      If (frmRequestItem.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmRequestItem_DataBound() Handles frmRequestItem.DataBound

    '--- To Set-Up id for the First Time
    Dim strRequestSysNo As String = HttpUtility.UrlEncode(Request.QueryString("id"))
    Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
    txtRequestSysNo.Value = strRequestSysNo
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
      Dim lblPageTitle As Label = CType(frmRequestItem.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmRequestItem.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmRequestItem.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmRequestItem.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmRequestItem.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseRequestItemAudit As Button = CType(frmRequestItem.FindControl("btnCloseRequestItemAudit"), Button)
      Dim txtSourceTable As HiddenField = CType(frmRequestItem.FindControl("txtSourceTable"), HiddenField)
      Dim txtCreationDate As TextBox = CType(frmRequestItem.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmRequestItem.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenRequestItemBrowse & " > " & Resources.Caption.ScreenRequestItemEntry & " > " & Resources.Caption.ScreenRequestItemAudit
      Page.Title = Resources.Caption.ScreenRequestItemAudit
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseRequestItemAudit.Text = Resources.Caption.ButtonClose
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

  Protected Sub btnCloseRequestItemAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()

    Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim txtEmpID As HiddenField = CType(frmRequestItem.FindControl("txtEmpID"), HiddenField)
    Response.Redirect("RequestItemEntry.aspx?id=" & txtRequestSysNo.Value & "&eid=" & txtEmpID.Value)

  End Sub

  Protected Sub dtsRequestItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("IRHD008", False)

  End Sub

#End Region
End Class
