Public Class HandoverItemGridview
    Inherits System.Web.UI.UserControl


  
#Region "Control Parameters"

  Dim strEmployeeID As String = ""
  Dim strEmployeeName As String = ""
  Dim strReportingToName As String = ""
  Dim strHODName As String = ""
  Dim strHandoverRefNo As String = ""
  Dim strRequestRefNo As String = ""
  Dim strItemProvider As String = ""
  Dim strDateFrom As String = ""
  Dim strDateTo As String = ""
  Dim strStatus As String = ""
  Dim strItemStatus As String = ""
  Dim strUserID As String = ""
  Dim bVisible As Boolean = True


  Public Property ItemVisible() As Boolean
    Get
      Return bVisible
    End Get
    Set(ByVal value As Boolean)
      bVisible = value
      gvwHandoverItem.Visible = value
    End Set
  End Property


  Public Property EmployeeID() As String
    Get
      Return strEmployeeID
    End Get
    Set(ByVal value As String)
      strEmployeeID = value
    End Set
  End Property

  Public Property EmployeeName() As String
    Get
      Return strEmployeeName
    End Get
    Set(ByVal value As String)
      strEmployeeName = value
    End Set
  End Property

  Public Property ReportingToName() As String
    Get
      Return strReportingToName
    End Get
    Set(ByVal value As String)
      strReportingToName = value
    End Set
  End Property

  Public Property HODName() As String
    Get
      Return strHODName
    End Get
    Set(ByVal value As String)
      strHODName = value
    End Set
  End Property

  Public Property HandoverRefNo() As String
    Get
      Return strHandoverRefNo
    End Get
    Set(ByVal value As String)
      strHandoverRefNo = value
    End Set
  End Property

  Public Property RequestRefNo() As String
    Get
      Return strRequestRefNo
    End Get
    Set(ByVal value As String)
      strRequestRefNo = value
    End Set
  End Property

  Public Property ItemProvider() As String
    Get
      Return strItemProvider
    End Get
    Set(ByVal value As String)
      strItemProvider = value
    End Set
  End Property

  Public Property DateFrom() As String
    Get
      Return strDateFrom
    End Get
    Set(ByVal value As String)
      strDateFrom = value
    End Set
  End Property

  Public Property DateTo() As String
    Get
      Return strDateTo
    End Get
    Set(ByVal value As String)
      strDateTo = value
    End Set
  End Property

  Public Property Status() As String
    Get
      Return strStatus
    End Get
    Set(ByVal value As String)
      strStatus = value
    End Set
  End Property

  Public Property ItemStatus() As String
    Get
      Return strItemStatus
    End Get
    Set(ByVal value As String)
      strItemStatus = value
    End Set
  End Property


  Public Property UserID() As String
    Get
      Return strUserID
    End Get
    Set(ByVal value As String)
      strUserID = value
    End Set
  End Property

#End Region

#Region "Page Standard"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

      '-----------------------------------------------------------------------------------------
      '---  1. Called when the page is being loaded.                                         ---
      '-----------------------------------------------------------------------------------------

      Call SetUserInterfaceLanguage()
      Call SetBrowserCompatibility()
      Call SetAuthorization()
      Call ExecutePageLoad()

    End Sub

    Private Sub SetUserInterfaceLanguage()

      '-----------------------------------------------------------------------------------------
      '---  1. This section ensures all texts are properly set in proper language.            ---
      '-----------------------------------------------------------------------------------------

      If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      gvwHandoverItem.Columns(0).HeaderText = Resources.Caption.HandoverForm
      gvwHandoverItem.Columns(1).HeaderText = Resources.Caption._Date & " ▼"
      gvwHandoverItem.Columns(2).HeaderText = Resources.Caption.RequestForm
      gvwHandoverItem.Columns(3).HeaderText = Resources.Caption.EmployeeID
      gvwHandoverItem.Columns(4).HeaderText = Resources.Caption.EmployeeName
      gvwHandoverItem.Columns(5).HeaderText = Resources.Caption.ReportingTo
      gvwHandoverItem.Columns(6).HeaderText = Resources.Caption.HOD
      gvwHandoverItem.Columns(7).HeaderText = Resources.Caption.ItemProvider
      gvwHandoverItem.Columns(8).HeaderText = Resources.Caption.FormStatus
      gvwHandoverItem.Columns(9).HeaderText = Resources.Caption.ItemDescription
      gvwHandoverItem.Columns(10).HeaderText = Resources.Caption.Quantity
      gvwHandoverItem.Columns(11).HeaderText = Resources.Caption.ItemStatus
      gvwHandoverItem.Columns(12).HeaderText = Resources.Caption.StatusDate
      gvwHandoverItem.EmptyDataText = Resources.Message.GridNoRecord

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

      
    End Sub

    Private Sub ExecutePageLoad()

      '-----------------------------------------------------------------------------------------
      '---  1. Codes to be executed after page load.                                         ---
      '-----------------------------------------------------------------------------------------

    'If Not Page.IsPostBack Then 
    RefreshParameter()
    'End If

    End Sub

#End Region

#Region "Button Action"

   

#End Region

#Region "Sub / Function"

  Protected Sub gvwHandoverItem_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwHandoverItem.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwHandoverItem.Columns.Count - 1
      gvwHandoverItem.Columns(i).HeaderText = _
        gvwHandoverItem.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Handover_RefNo"
        gvwHandoverItem.Columns(0).HeaderText = gvwHandoverItem.Columns(0).HeaderText + strDirection
      Case "Creation_Date"
        gvwHandoverItem.Columns(1).HeaderText = gvwHandoverItem.Columns(1).HeaderText + strDirection
      Case "Request_RefNo"
        gvwHandoverItem.Columns(2).HeaderText = gvwHandoverItem.Columns(2).HeaderText + strDirection
      Case "Employee_ID"
        gvwHandoverItem.Columns(3).HeaderText = gvwHandoverItem.Columns(3).HeaderText + strDirection
      Case "Employee_Name"
        gvwHandoverItem.Columns(4).HeaderText = gvwHandoverItem.Columns(4).HeaderText + strDirection
      Case "ReportingTo_Name"
        gvwHandoverItem.Columns(5).HeaderText = gvwHandoverItem.Columns(5).HeaderText + strDirection
      Case "HOD_Name"
        gvwHandoverItem.Columns(6).HeaderText = gvwHandoverItem.Columns(6).HeaderText + strDirection
      Case "ItemProvider_Desc"
        gvwHandoverItem.Columns(7).HeaderText = gvwHandoverItem.Columns(7).HeaderText + strDirection
      Case "Status_Desc"
        gvwHandoverItem.Columns(8).HeaderText = gvwHandoverItem.Columns(8).HeaderText + strDirection
      Case "Item_Description"
        gvwHandoverItem.Columns(9).HeaderText = gvwHandoverItem.Columns(9).HeaderText + strDirection
      Case "Quantity"
        gvwHandoverItem.Columns(10).HeaderText = gvwHandoverItem.Columns(10).HeaderText + strDirection
      Case "ItemDetail_Status_Desc"
        gvwHandoverItem.Columns(11).HeaderText = gvwHandoverItem.Columns(11).HeaderText + strDirection
      Case "Status_Date"
        gvwHandoverItem.Columns(12).HeaderText = gvwHandoverItem.Columns(12).HeaderText + strDirection
      Case Else
        gvwHandoverItem.Columns(0).HeaderText = gvwHandoverItem.Columns(0).HeaderText + strDirection
    End Select
  End Sub 

  Public Sub RefreshParameter()

  
    txtEmployeeID.Value = EmployeeID
    txtEmployeeName.Value = EmployeeName
    txtReportingToName.Value = ReportingToName
    txtHODName.Value = HODName
    txtHandoverRefNo.Value = HandoverRefNo
    txtRequestRefNo.Value = RequestRefNo
    txtItemProvider.Value = ItemProvider
    txtDateFrom.Value = DateFrom
    txtDateTo.Value = DateTo
    txtStatus.Value = Status
    txtItemStatus.Value = ItemStatus
    txtUserID.Value = UserID
    'End If


  End Sub

  Protected Sub gvwHandoverItem_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvwHandoverItem.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim lnkItemDesc As HyperLink = CType(e.Row.FindControl("lnkItemDesc"), HyperLink)
      lnkItemDesc.Text = HttpUtility.HtmlDecode(lnkItemDesc.Text)
    End If
  End Sub

  Protected Sub dtsHandoverItems_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItems.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region
 

End Class

 