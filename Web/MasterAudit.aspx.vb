Imports System.IO

Partial Class MasterAudit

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
      If (Request.QueryString("t") IsNot Nothing) Then
        If Request.QueryString("id") IsNot Nothing And Request.QueryString("t") IsNot Nothing Then
          If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id") And HttpUtility.UrlEncode(Request.QueryString("t")) = Request.QueryString("t")) Then
            frmMaster.DefaultMode = FormViewMode.ReadOnly
            frmMaster.DataBind()
          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmMaster.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Protected Sub frmMaster_DataBound() Handles frmMaster.DataBound

    '--- To Set-Up Source Table & Code for the First Time
    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Dim strCode As String = HttpUtility.UrlEncode(Request.QueryString("id"))
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
    txtSourceTable.Value = strSourceTable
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
      Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
      Dim lblCreatedBy As Label = CType(frmMaster.FindControl("lblCreatedBy"), Label)
      Dim lblLastUpdatedBy As Label = CType(frmMaster.FindControl("lblLastUpdatedBy"), Label)
      Dim lblCreationDate As Label = CType(frmMaster.FindControl("lblCreationDate"), Label)
      Dim lblLastUpdatedDate As Label = CType(frmMaster.FindControl("lblLastUpdatedDate"), Label)
      Dim btnCloseMasterAudit As Button = CType(frmMaster.FindControl("btnCloseMasterAudit"), Button)
      Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
      Dim txtCreationDate As TextBox = CType(frmMaster.FindControl("txtCreationDate"), TextBox)
      Dim txtLastUpdatedDate As TextBox = CType(frmMaster.FindControl("txtLastUpdatedDate"), TextBox)

      '--- Set Language
      lblCreatedBy.Text = Resources.Caption.CreatedBy
      lblLastUpdatedBy.Text = Resources.Caption.LastUpdatedBy
      lblCreationDate.Text = Resources.Caption.CreationDate
      lblLastUpdatedDate.Text = Resources.Caption.LastUpdatedDate
      btnCloseMasterAudit.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ResourceManager.GetString(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Screen_Browse) & " > " & Resources.Caption.ResourceManager.GetString(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Screen_Entry) & " > " & Resources.Caption.ResourceManager.GetString(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Screen_Audit)
      Page.Title = Resources.Caption.ResourceManager.GetString(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Screen_Audit)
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

  Protected Sub btnCloseMasterAudit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToEntryPage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToEntryPage()
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
    Response.Redirect("MasterEntry.aspx?id=" & txtCode.Value & "&t=" + txtSourceTable.Value)
  End Sub

  Protected Sub dtsMaster_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_AuditScreen()

    Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAudit, False)

  End Sub

#End Region

End Class

