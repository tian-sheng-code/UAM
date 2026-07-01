Public Class HandoverItemList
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
      If Request.QueryString("rs") = "" Then
        gvwHandoverItemDetails.Visible = False
      Else
        txtRequestSysNo.Value = Request.QueryString("rs")
      End If
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language

     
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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------


    gvwHandoverItemDetails.DataBind()


  End Sub



#End Region


#Region "Button Action"



  

  

#End Region


#Region "Sub / Function"

  Protected Sub gvwHandoverItemDetails_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwHandoverItemDetails.RowDataBound

    Dim txtItemSysNo As HiddenField = CType(e.Row.FindControl("txtItemSysNo"), HiddenField)
    Dim gppItem As TextBoxPopup = CType(e.Row.FindControl("gppItem"), TextBoxPopup)
    Dim txtItemCode As HiddenField = CType(e.Row.FindControl("txtItemCode"), HiddenField)
    Dim txtEntityGroupCode As HiddenField = CType(e.Row.FindControl("txtEntityGroupCode"), HiddenField)
    Dim txtItemRemarks As TextBox = CType(e.Row.FindControl("txtItemRemarks"), TextBox)
    Dim txtStatusRemarks As TextBox = CType(e.Row.FindControl("txtStatusRemarks"), TextBox)
    Dim lblItemInfo As Label = CType(e.Row.FindControl("lblItemInfo"), Label)
    Dim lblItemDescription As Label = CType(e.Row.FindControl("lblItemDescription"), Label) 

    If e.Row.RowType = DataControlRowType.Header Then 

      e.Row.Cells(1).Text = Resources.Caption.Item
      e.Row.Cells(2).Text = Resources.Caption.ItemRemarks
      e.Row.Cells(3).Text = Resources.Caption.ItemInfo 
      e.Row.Cells(4).Text = Resources.Caption.Status
      e.Row.Cells(5).Text = Resources.Caption._Date
      e.Row.Cells(6).Text = Resources.Caption.StatusRemarks 
    ElseIf e.Row.RowType = DataControlRowType.DataRow Then
      'change to localized item info
      If lblItemInfo IsNot Nothing Then
        lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)
        lblItemInfo.Text = HttpUtility.HtmlDecode(lblItemInfo.Text) 'get <br> functionality
      End If
   
    End If


  End Sub


  Protected Sub gvwHandoverItemDetails_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvwHandoverItemDetails.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwHandoverItemDetails.Columns.Count - 1
      gvwHandoverItemDetails.Columns(i).HeaderText = _
        gvwHandoverItemDetails.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Sequence"
        gvwHandoverItemDetails.Columns(0).HeaderText = gvwHandoverItemDetails.Columns(0).HeaderText + strDirection
      Case "Item_Description"
        gvwHandoverItemDetails.Columns(1).HeaderText = gvwHandoverItemDetails.Columns(1).HeaderText + strDirection
      Case "Item_Remark"
        gvwHandoverItemDetails.Columns(2).HeaderText = gvwHandoverItemDetails.Columns(2).HeaderText + strDirection
      Case "Quantity"
        gvwHandoverItemDetails.Columns(3).HeaderText = gvwHandoverItemDetails.Columns(3).HeaderText + strDirection
      Case "ItemDetail_Status_Desc"
        gvwHandoverItemDetails.Columns(4).HeaderText = gvwHandoverItemDetails.Columns(4).HeaderText + strDirection
      Case "Status_Date"
        gvwHandoverItemDetails.Columns(5).HeaderText = gvwHandoverItemDetails.Columns(5).HeaderText + strDirection
      Case "Status_Remark"
        gvwHandoverItemDetails.Columns(6).HeaderText = gvwHandoverItemDetails.Columns(6).HeaderText + strDirection
      Case Else
        gvwHandoverItemDetails.Columns(0).HeaderText = gvwHandoverItemDetails.Columns(0).HeaderText + strDirection
    End Select

  End Sub
  
#End Region


End Class