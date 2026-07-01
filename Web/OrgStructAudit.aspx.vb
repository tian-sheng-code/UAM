Imports System.IO

Partial Class OrgStructAudit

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
          frmOrgStruct.DefaultMode = FormViewMode.ReadOnly
          frmOrgStruct.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
    
      If (frmOrgStruct.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmOrgStruct_DataBound() Handles frmOrgStruct.DataBound

    '--- To Set-Up Source Table & Code for the First Time
    Dim strCode As String = HttpUtility.UrlEncode(Request.QueryString("id"))
    Dim txtCode As HiddenField = CType(frmOrgStruct.FindControl("txtCode"), HiddenField)
    txtCode.Value = strCode
    '--- End of Setting-up Source Table & Code for the First Time

    Call SetUserInterfaceLanguage()
    Call SetAuthorization()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmOrgStruct.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmOrgStruct.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmOrgStruct.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmOrgStruct.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmOrgStruct.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseOrgStructAudit As Button = CType(frmOrgStruct.FindControl("btnCloseOrgStructAudit"), Button)
      Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)
      Dim txtCreationDate As TextBox = CType(frmOrgStruct.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmOrgStruct.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseOrgStructAudit.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ScreenMasterOrgStructBrowse & " > " & Resources.Caption.ScreenMasterOrgStructEntry & " > " & Resources.Caption.ScreenMasterOrgStructAudit
      Page.Title = Resources.Caption.ScreenMasterOrgStructAudit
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

  Protected Sub btnCloseOrgStructAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()
    Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As HiddenField = CType(frmOrgStruct.FindControl("txtCode"), HiddenField)
    Response.Redirect("OrgStructEntry.aspx?id=" & txtCode.Value)
  End Sub

  Protected Sub dtsMaster_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStruct.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess("OSHD008", False)

  End Sub

#End Region


End Class
