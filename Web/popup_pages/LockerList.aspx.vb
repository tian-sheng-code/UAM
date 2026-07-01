Imports System.Data
Public Class LockerList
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

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenLockerSelectionList

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblFloor.Text = Resources.Caption.FloorLocker
      lblLocation.Text = Resources.Caption.Location

      gvwLocker.Columns(0).HeaderText = Resources.Caption.Locker
      gvwLocker.EmptyDataText = Resources.Message.GridNoRecord

      gvwTemp.Columns(0).HeaderText = Resources.Caption.Locker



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

    If Not Page.IsPostBack Then
      'If (Request.QueryString("t") Is Nothing) Then
      '  GeneralManager.RedirectToErrorPage()
      'End If
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchLocker_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwLocker.DataBind()
  End Sub

  Protected Sub btnAddNewLocker_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    If gvwTemp.Rows.Count = 0 Then
      Exit Sub
    End If
    Dim lstSelectedLocker As List(Of Locker) = New List(Of Locker)
    If Not Session("SelectedLockerList") Is Nothing Then
      lstSelectedLocker = Session("SelectedLockerList")
    End If
    Dim i As Integer = 0
    Dim j As Integer = 0
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0



    Dim objLocker As Locker = New Locker
    Dim objMessage As MessageObject = New MessageObject

    For i = 0 To gvwTemp.Rows.Count - 1
      Dim txtLockerSysNo As HiddenField = CType(gvwTemp.Rows(i).Cells(0).FindControl("txtLockerSysNo"), HiddenField)
      Dim lblLockerCode As Label = CType(gvwTemp.Rows(i).Cells(0).FindControl("lblLockerCode"), Label)
     
      objLocker.Action = "INSERT"
      objLocker.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocker.Locker_Code = lblLockerCode.Text
      objLocker.Locker_SysNo = txtLockerSysNo.Value
      'objMessage = SystemAccessManager.InsertSystemDept(robjDepartment)

      Dim blnSelected As Boolean = False
      For j = 0 To lstSelectedLocker.Count - 1
        If lstSelectedLocker(j).Locker_SysNo = txtLockerSysNo.Value Then blnSelected = True
      Next

      If blnSelected = False Then lstSelectedLocker.Add(objLocker)

      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1
      Else
        intFail = intFail + 1
      End If

    Next

    If (intSuccess > 0) Then '--- Check For Error  
      For j = lstSelectedLocker.Count - 1 To 0 Step -1
        If lstSelectedLocker(j).Locker_SysNo = "" Then lstSelectedLocker.RemoveAt(j)
      Next
      Session("SelectedLockerList") = lstSelectedLocker
      Page.ClientScript.RegisterStartupScript(Me.[GetType](), "close", "<script language=javascript>refreshParent();</script>")
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwLocker_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwLocker.SelectedIndexChanged

    Dim rowIndex As Integer = gvwLocker.SelectedIndex
    Dim txtLockerSysNo As HiddenField = CType(gvwLocker.Rows(rowIndex).Cells(0).FindControl("txtLockerSysNo"), HiddenField)
    Dim lblLockerCode As Label = CType(gvwLocker.Rows(rowIndex).Cells(0).FindControl("lblLockerCode"), Label)

    ' Check if the ViewState has a data assoiciated within it. If
    If ViewState("CurrentData") IsNot Nothing Then
      Dim dt As DataTable = DirectCast(ViewState("CurrentData"), DataTable)
      Dim count As Integer = dt.Rows.Count
      Dim i As Integer
      For i = 0 To count - 1
        If dt.Rows(i).Item(0) = txtLockerSysNo.Value Then
          Exit Sub
        End If
      Next
      BindGrid(count, txtLockerSysNo.Value, lblLockerCode.Text)
    Else
      BindGrid(1, txtLockerSysNo.Value, lblLockerCode.Text)
    End If


  End Sub

  Protected Sub gvwTemp_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvwTemp.RowDeleting
    Dim rowIndex As Integer = e.RowIndex
    Dim dt As DataTable = DirectCast(ViewState("CurrentData"), DataTable)

    dt.Rows(rowIndex).Delete()
    gvwTemp.DataSource = dt
    gvwTemp.DataBind()

    ' Store the DataTable in ViewState to retain the values
    ViewState("CurrentData") = dt

  End Sub

  Protected Sub gvwTemp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwTemp.SelectedIndexChanged

    Dim rowIndex As Integer = gvwTemp.SelectedIndex
    Dim dt As DataTable = DirectCast(ViewState("CurrentData"), DataTable)

    dt.Rows(rowIndex).Delete()

  End Sub


  Protected Sub gvwLocker_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwLocker.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwLocker.Columns.Count - 1
      gvwLocker.Columns(i).HeaderText = gvwLocker.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Locker_Code"
        gvwLocker.Columns(0).HeaderText = gvwLocker.Columns(0).HeaderText + strDirection
      Case Else
        gvwLocker.Columns(0).HeaderText = gvwLocker.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Private Sub BindGrid(ByVal rIntRowCount As Integer, ByVal rStrLockerSysNo As String, ByVal rStrLockerCode As String)

    Dim dt As New DataTable()
    Dim dr As DataRow

    dt.Columns.Add(New System.Data.DataColumn("Locker_SysNo", GetType([String])))
    dt.Columns.Add(New System.Data.DataColumn("Locker_Code", GetType([String])))


    If ViewState("CurrentData") IsNot Nothing Then
      For i As Integer = 0 To rIntRowCount
        dt = DirectCast(ViewState("CurrentData"), DataTable)
        If dt.Rows.Count > 0 Then
          dr = dt.NewRow()

          dr(0) = dt.Rows(0)(0).ToString()
        End If
      Next
      dr = dt.NewRow()
      dr(0) = rStrLockerSysNo
      dr(1) = rStrLockerCode


      dt.Rows.Add(dr)
    Else
      dr = dt.NewRow()
      dr(0) = rStrLockerSysNo
      dr(1) = rStrLockerCode
 

      dt.Rows.Add(dr)
    End If

    ' If ViewState has a data then use the value as the DataSource
    If ViewState("CurrentData") IsNot Nothing Then
      gvwTemp.DataSource = DirectCast(ViewState("CurrentData"), DataTable)
      gvwTemp.DataBind()
    Else
      ' Bind GridView with the initial data assocaited in the DataTable
      gvwTemp.DataSource = dt

      gvwTemp.DataBind()
    End If
    ' Store the DataTable in ViewState to retain the values
    ViewState("CurrentData") = dt

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("COHD001", False)

  End Sub

#End Region

End Class