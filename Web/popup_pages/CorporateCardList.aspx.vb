
Partial Class CorporateCardList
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
      lblBank.Text = Resources.Caption.ItemCorporateCardBank
      lblCardNo.Text = Resources.Caption.ItemCorporateCardCardNo
      lblCompany.Text = Resources.Caption.ItemCorporateCardCompany 

      btnSearch.Text = Resources.Caption.ButtonSearch 
      lblPageTitle.Text = Resources.Caption.ScreenItemCorporateCardBrowse
      Page.Title = Resources.Caption.ScreenItemCorporateCardBrowse

      gvwList.Columns(0).HeaderText = Resources.Caption.ItemCorporateCardCode & " ▲"
      gvwList.Columns(1).HeaderText = Resources.Caption.ItemCorporateCardCompany
      gvwList.Columns(2).HeaderText = Resources.Caption.ItemCorporateCardBank
      gvwList.Columns(3).HeaderText = Resources.Caption.ItemCorporateCardCardholderName
      gvwList.Columns(4).HeaderText = Resources.Caption.ItemCorporateCardCardType
      gvwList.Columns(5).HeaderText = Resources.Caption.ItemCorporateCardCardNo
      gvwList.Columns(6).HeaderText = Resources.Caption.ItemCorporateCardExpiryDate
      gvwList.Columns(7).HeaderText = Resources.Caption.Status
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
      Dim objItem As ItemCorporateCard = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      Dim strDesc As String = ""
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCode", GeneralManager.GetENLanguage) + ": " & objItem.Item_Code + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCompany", GeneralManager.GetENLanguage) + ": " & objItem.OwnedCompany_Desc + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardBank", GeneralManager.GetENLanguage) + ": " & objItem.Bank + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardholderName", GeneralManager.GetENLanguage) + ": " & objItem.CardHolder_Name + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardType", GeneralManager.GetENLanguage) + ": " & objItem.Card_Type + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardNo", GeneralManager.GetENLanguage) + ": " & objItem.Card_No_Masked + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardExpiryDate", GeneralManager.GetENLanguage) + ": " & CDate(objItem.Expiry_Date).ToString("MMM-yyyy")
      strDesc = strDesc.Replace("'", "\'")
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objItem.CorporateCard_SysNo.ToString & "','" & GeneralManager.GetItemCorporateCard & "','" & strDesc & "','" & objItem.Item_Code.ToString & "');")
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
