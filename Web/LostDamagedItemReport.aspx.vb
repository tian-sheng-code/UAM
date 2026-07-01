Public Class LostDamagedItemReport
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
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

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language 
        lblSearchEmpName.Text = Resources.Caption.EmployeeName
        lblSearchEmpID.Text = Resources.Caption.EmployeeID
        lblSearchItemStatus.Text = Resources.Caption.ItemStatus
        lblSearchItemDesc.Text = Resources.Caption.Item
        lblSearchStatus.Text = Resources.Caption.ReportStatus
        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnPrint.Text = Resources.Caption.ButtonPrintPreview
        Page.Title = Resources.Caption.ScreenLostDamagedItemReport
        lblPageTitle.Text = Resources.Caption.ScreenLostDamagedItemReport
      End If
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

    Call CheckRestriction_BrowseMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not IsPostBack Then

    End If


  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDownAll(lst, "")
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=LOSTDAMAGED_REPORT" & "&Para_EmpID=" & txtSearchEmpID.Text & "&Para_EmpName=" & txtSearchEmpName.Text & "&Para_ItemDesc=" & txtSearchItemDesc.Text & "&Para_ReportStatus=" & lstSearchStatus.SelectedValue & "&Para_ItemStatus=" & lstSearchItemStatus.SelectedValue & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ALDB001", False)

  End Sub

#End Region

End Class