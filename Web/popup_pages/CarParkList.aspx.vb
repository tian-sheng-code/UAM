
Partial Class CarParkList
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

    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblIUCode.Text = Resources.Caption.ItemCarParkIUCode
      lblCarPlateNo.Text = Resources.Caption.ItemCarParkCarPlateNo
      lblCompany.Text = Resources.Caption.ItemCarParkCompany 

      btnSearch.Text = Resources.Caption.ButtonSearch 
      lblPageTitle.Text = Resources.Caption.ItemCarParkSelectionBrowse
      Page.Title = Resources.Caption.ItemCarParkSelectionBrowse

      gvwList.Columns(0).HeaderText = Resources.Caption.ItemCarParkCode & " ▲"
      gvwList.Columns(1).HeaderText = Resources.Caption.ItemCarParkIUCode
      gvwList.Columns(2).HeaderText = Resources.Caption.ItemCarParkCarPlateNo
      gvwList.Columns(3).HeaderText = Resources.Caption.ItemCarParkCompany
      gvwList.Columns(4).HeaderText = Resources.Caption.Status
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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    dtsList.SelectParameters("rStrStatus").DefaultValue = GeneralManager.GetItemCarParkStatusAvailable
  End Sub

#End Region


#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwList.DataBind()
  End Sub
#End Region


#Region "Sub / Function"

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

  Protected Sub gvwList_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwList.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objItem As ItemCarPark = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      Dim strDesc As String = ""
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkCode", GeneralManager.GetENLanguage) + ": " & objItem.Item_Code + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkIUCode", GeneralManager.GetENLanguage) + ": " & objItem.IU_Code + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkCarPlateNo", GeneralManager.GetENLanguage) + ": " & objItem.CarPlate_No + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkCompany", GeneralManager.GetENLanguage) + ": " & objItem.OwnedCompany_Desc


      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objItem.CarPark_SysNo.ToString & "','" & GeneralManager.GetItemCarPark & "','" & strDesc & "','" & objItem.Item_Code.ToString & "');")
    End If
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
End Class
