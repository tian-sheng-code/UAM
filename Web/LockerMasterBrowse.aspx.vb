Imports NPOI.SS.UserModel

Public Class LockerMasterBrowse
  Inherits BasePage

  Public Enum ExcelDocumentFormat
    Xls
    Xlsx
  End Enum

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetObjectProperty()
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
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      If Request.QueryString("eid") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("eid")) = Request.QueryString("eid")) And Request.QueryString("eid") <> "" Then
          txtSearchEmpID.Text = Request.QueryString("eid")
          btnSearch_Click(btnSearch, Nothing)
        End If
      End If
    End If
  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblSearchFloor.Text = Resources.Caption.Floor
      lblSearchLocation.Text = Resources.Caption.Location
      lblSearchLockerCode.Text = Resources.Caption.Locker
      lblSearchStatus.Text = Resources.Caption.Status
      lblSearchEmpID.Text = Resources.Caption.EmployeeID
      lblSearchEmpName.Text = Resources.Caption.EmployeeName


      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
      btnSearch.Text = Resources.Caption.ButtonSearch
      btnPrint.Text = Resources.Caption.ButtonPrint
      btnAddNew.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ScreenMasterLockerBrowse
      Page.Title = Resources.Caption.ScreenMasterLockerBrowse

      gvwList.Columns(0).HeaderText = Resources.Caption.FloorLocker
      gvwList.Columns(1).HeaderText = Resources.Caption.Location
      gvwList.Columns(2).HeaderText = Resources.Caption.Locker & " ▲"
      gvwList.Columns(3).HeaderText = Resources.Caption.Status
      gvwList.Columns(4).HeaderText = Resources.Caption.EmployeeID
      gvwList.Columns(5).HeaderText = Resources.Caption.EmployeeName
      gvwList.EmptyDataText = Resources.Message.GridNoRecord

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

  Private Sub SetObjectProperty()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------


  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()
    Call CheckRestriction_BrowseMode_PrintButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwList.DataBind()
  End Sub

  Protected Sub btnAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("LockerMasterEntry.aspx")
  End Sub

  Protected Sub btnAssign_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("LockerAssignmentEntry.aspx")
  End Sub

  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=LOCKERMASTER_LIST" & "&para1=" & "" & "&para2=" & "" & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
  End Sub

  Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strSessionID As String = "ExcelFile"
    Dim objMessage As MessageObject = New MessageObject
    Dim dsResult As DataSet = LockerManager.GetLockerData(txtSearchLockerCode.Text, txtSearchFloor.Text, txtSearchLocation.Text, _
                                                                txtSearchEmpID.Text, txtSearchEmpName.Text, _
                                                                lstSearchStatus.SelectedValue, _
                                                                objMessage)
    ' create workbook
    Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
    ExcelOutputManager.CreateWorksheetFromDataTable(wb, "LockerList", dsResult.Tables(0))
    Dim strFileName As String

    ' output to http
    strFileName = "LockerList_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

    Using ms As New System.IO.MemoryStream()
      wb.Write(ms)
      Session(strSessionID) = ms.GetBuffer()
    End Using

    Dim strUrl As String = ResolveClientUrl(String.Format("~/DownloadExcel.aspx?sessionID={0}&f={1}", strSessionID, strFileName))
    Dim strScript As String = String.Format("window.open('{0}','{1}', 'menubar=0, toolbar=0, location=0, status=0, resizable=1, width=500, height=500');", strUrl, "ExcelFile")
    ClientScript.RegisterStartupScript(Me.GetType, "DownloadExcel", strScript, True)

  End Sub


  Protected Sub btnUnassign_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
    Dim index As Integer = gvRow.RowIndex
    Dim txtLockerCode As HiddenField = CType(gvRow.Cells(0).FindControl("txtLockerCode"), HiddenField)
    Dim txtLockerSysNo As HiddenField = CType(gvRow.Cells(0).FindControl("txtLockerSysNo"), HiddenField)
    Dim txtEmpID As HiddenField = CType(gvRow.Cells(0).FindControl("txtEmpID"), HiddenField)
    Dim txtEmpName As HiddenField = CType(gvRow.Cells(0).FindControl("txtEmpName"), HiddenField)
    Dim txtLockerStatus As HiddenField = CType(gvRow.Cells(0).FindControl("txtLockerStatus"), HiddenField)

    txtSelectedIndex.Value = index
    txtLockerSysNoPrint.Value = txtLockerSysNo.Value
    txtEmpIDPrint.Value = txtEmpID.Value
    litConfirmUnassign.Text = Resources.Message.LockerUnassignmentConfirmation
    litConfirmUnassign.Text = litConfirmUnassign.Text.Replace("<LockerCode>", txtLockerCode.Value)
    litConfirmUnassign.Text = litConfirmUnassign.Text.Replace("<EmpID>", txtEmpID.Value)
    litConfirmUnassign.Text = litConfirmUnassign.Text.Replace("<EmpName>", txtEmpName.Value)

    mpeConfirmUnassign.Show()
  End Sub

  Protected Sub btnConfirmUnassignOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    UnassignLocker(txtSelectedIndex.Value)
  End Sub

  Protected Sub btnFulfillmentDoneOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'Send email notification
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub UnassignLocker(rIntIndex As Integer)
    'Dim txtLockerSysNoPrint As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtLockerSysNoPrint"), HiddenField)
    'Dim txtEmpIDPrint As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtEmpIDPrint"), HiddenField)

    Dim txtLockerCode As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtLockerCode"), HiddenField)
    Dim txtLockerSysNo As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtLockerSysNo"), HiddenField)
    Dim txtEmpID As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtEmpID"), HiddenField)
    Dim txtEmpName As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtEmpName"), HiddenField)
    Dim txtLockerStatus As HiddenField = CType(gvwList.Rows(rIntIndex).Cells(0).FindControl("txtLockerStatus"), HiddenField)

    Dim objMessage As MessageObject = New MessageObject

    Dim objLockerAction As Locker = New Locker
    objLockerAction.Company_Code = GeneralManager.GetCurrentCompanyCode
    objLockerAction.Locker_SysNo = txtLockerSysNo.Value
    objLockerAction.Emp_ID = txtEmpID.Value
    objLockerAction.Locker_Assignment_Action = GeneralManager.GetLockerActionUnassign
    objLockerAction.Action = "INSERT"
    objMessage = LockerManager.InsertUpdateLockerAssignment(objLockerAction)

    If objMessage.MsgCode = "" Then
      Dim objLocker As Locker = LockerManager.GetLocker(txtLockerSysNo.Value, objMessage)
      objLocker.Emp_ID = ""
      objLocker.Emp_Name = ""
      objLocker.Status = GeneralManager.GetLockerStatusAvailable
      objMessage = LockerManager.InsertUpdateLocker(objLocker)
    End If

  End Sub

  Private Sub gvwList_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwList.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim txtLockerStatus As HiddenField = CType(e.Row.Cells(0).FindControl("txtLockerStatus"), HiddenField)
      Dim btnUnassign As Button = CType(e.Row.Cells(0).FindControl("btnUnassign"), Button)
      If txtLockerStatus.Value = GeneralManager.GetLockerStatusIssued Then
        btnUnassign.Visible = True
      Else
        btnUnassign.Visible = False
      End If
    End If
  End Sub


  Protected Sub gvwList_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwList.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwList.Columns.Count - 1
      Dim objColumn As DataControlField = gvwList.Columns(i)

      objColumn.HeaderText = objColumn.HeaderText.Replace(" ▼", "").Replace(" ▲", "")

      If objColumn.SortExpression = e.SortExpression Then objColumn.HeaderText = objColumn.HeaderText + strDirection
    Next

  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Call GeneralManager.AddBlankDropDownAll(CType(sender, DropDownList), "")
  End Sub

  Protected Sub dtsList_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsList.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub



#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("LKHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewButton()

    If (UserManager.GetIsRestrictedAccess("LKHD004", True)) Then
      btnAddNew.Visible = False
      btnAddNew.CssClass = "cssButtonLongDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("LKHD003", True)) Then
      gvwList.Enabled = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_PrintButton()

    If (UserManager.GetIsRestrictedAccess("LKHD009", True)) Then
      btnPrint.Visible = False
      btnPrint.CssClass = "cssButtonDisabledMid"
    End If

  End Sub

#End Region


End Class