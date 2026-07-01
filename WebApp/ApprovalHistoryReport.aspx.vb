Imports System.IO
Imports System.Collections.Generic
Imports System.Data
Partial Class ApprovalHistoryReport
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
    '---  1. This section ensures parameters are correctly passed.                        ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      Dim objUser As User = Nothing


    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language

        lblSearchDateFrom.Text = Resources.Caption.DateFrom
        lblSearchDateTo.Text = Resources.Caption.DateTo
        lblActionBy.Text = Resources.Caption.ActionBy
        lblEmployee.Text = Resources.Caption.EmployeeName
        lblType.Text = Resources.Caption.RequestType
        lblRequest.Text = Resources.Caption.RequestID
        lblSystem.Text = Resources.Caption.SystemDesc
        btnPrint.Text = Resources.Caption.ButtonPrint

        Page.Title = Resources.Caption.ScreenApprovalHistoryReport
        lblPageTitle.Text = Resources.Caption.ScreenApprovalHistoryReport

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

    cexSearchDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexSearchDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig
  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=APPROVALHISTORY_REPORT" & "&Para_DateFrom=" & txtSearchDateFrom.Text & "&Para_DateTo=" & txtSearchDateTo.Text & "&Para_ActionBy=" & lstActionBy.SelectedValue & "&Para_EmpID=" & lstEmployee.SelectedValue & "&Para_Type=" & lstType.SelectedValue & "&Para_RequestID=" & lstRequestID.SelectedValue & "&Para_SystemCode=" & lstSystemList.SelectedValue & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf


    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

  Protected Sub cvSearchDateFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchDateFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvSearchDateTo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchDateTo.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

#End Region

#Region "Others"
  Protected Sub Dropdown_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstDropDown As DropDownList = CType(sender, DropDownList)
    If lstDropDown.Items.Count > 0 Then
      If (lstDropDown.Items(0).Value <> "") Then
        lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
      Else
        lstDropDown.Items(0).Text = Resources.Caption.DropdownAllRecords
      End If
    Else
      lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
    End If


  End Sub

  Protected Sub lstType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstType As DropDownList = CType(sender, DropDownList)

    If lstType.SelectedValue = "SYS" Then
      pnlSystemList.Visible = True
    Else
      pnlSystemList.Visible = False
    End If

    dtsRequestList.DataBind()

    lstRequestID.SelectedIndex = -1

  End Sub



#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("APRP001", False)

  End Sub
#End Region

End Class
