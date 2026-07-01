
Partial Class MobilePhoneList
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
      lblModel.Text = Resources.Caption.ItemMobilePhoneModel
      lblIMEINo.Text = Resources.Caption.ItemMobilePhoneIMEINumber
      lblCompany.Text = Resources.Caption.ItemMobilePhoneCompany 

      btnSearch.Text = Resources.Caption.ButtonSearch 
      lblPageTitle.Text = Resources.Caption.ItemMobilePhoneSelectionBrowse
      Page.Title = Resources.Caption.ItemMobilePhoneSelectionBrowse

      gvwList.Columns(0).HeaderText = Resources.Caption.ItemMobilePhoneCode & " ▲"
      gvwList.Columns(1).HeaderText = Resources.Caption.ItemMobilePhoneBrand
      gvwList.Columns(2).HeaderText = Resources.Caption.ItemMobilePhoneModel
      gvwList.Columns(3).HeaderText = Resources.Caption.ItemMobilePhoneCompany
      gvwList.Columns(4).HeaderText = Resources.Caption.ItemMobilePhoneProvider
      gvwList.Columns(5).HeaderText = Resources.Caption.ItemMobilePhoneIMEINumber
      gvwList.Columns(6).HeaderText = Resources.Caption.ItemMobilePhoneSerialNumber
      gvwList.Columns(7).HeaderText = Resources.Caption.ItemMobilePhonePINNumber
      gvwList.Columns(8).HeaderText = Resources.Caption.Status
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
    txtStatus.Value = GeneralManager.GetItemMobilePhoneStatusAvailable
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
      Dim objItem As ItemMobilePhone = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      Dim btnUpdateInfo As Button = DirectCast(e.Row.FindControl("btnUpdateInfo"), Button)
      Dim strDesc As String = ""
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneCode", GeneralManager.GetENLanguage) + ": " & objItem.Item_Code + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneBrand", GeneralManager.GetENLanguage) + ": " & objItem.Brand_Desc + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneModel", GeneralManager.GetENLanguage) + ": " & objItem.Model + " , "
      If objItem.OwnedCompany_Desc <> "" Then strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneCompany", GeneralManager.GetENLanguage) + ": " & objItem.OwnedCompany_Desc + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneProvider", GeneralManager.GetENLanguage) + ": " & objItem.ItemMobileProvider_Desc + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneIMEINumber", GeneralManager.GetENLanguage) + ": " & CStr(objItem.IMEI_Number) + " , "
      strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneSerialNumber", GeneralManager.GetENLanguage) + ": " & CStr(objItem.Serial_Number) + " , "
      If objItem.PIN_Number <> "" Then strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhonePINNumber", GeneralManager.GetENLanguage) + ": " & CStr(objItem.PIN_Number)

      If objItem.OwnedCompany_Desc = "" Then
        btnSelect.Text = Resources.Caption.ButtonUpdateInfo
      Else
        btnSelect.Text = Resources.Caption.ButtonSelect
      End If
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objItem.MobilePhone_SysNo.ToString & "','" & GeneralManager.GetItemMobilePhone   & "','" & strDesc & "','" & objItem.Item_Code.ToString & "');")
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
