Imports System.Collections.Generic
Imports System.Linq

Partial Class MasterMenuTop
  Inherits System.Web.UI.UserControl

#Region "Page Standard"
  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call SetUserInterfaceLanguage()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblWelcome.Text = Resources.Caption.Welcome
      lnkLogout.Text = Resources.Caption.Logout
      lnkChangePassword.Text = Resources.Caption.ChangePassword
      'rptMenuList.DataBind()

    End If
  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    '--- Display User ID
    lblWelcome.Text &= " " & GeneralManager.GetCurrentUserID

    Dim lstMenu As List(Of Menu) = Session("gSessionMenu" & GeneralManager.GetUserCulture)
    If lstMenu Is Nothing Then
      lstMenu = MenuManager.GetMenusByUser(GeneralManager.GetCurrentUserID(), Nothing)
      Session("gSessionMenu" & GeneralManager.GetUserCulture) = lstMenu
    End If

    imgLogo.ImageUrl = "../images/logo/" & GeneralManager.GetLoginLogo
    'lblTitle.Text = "User Access Management"

    mnuMain.Items.Clear()
    PopulateMenus(lstMenu, Nothing, "")
    RearrangeMenus()
  End Sub


  Private Sub PopulateMenus(ByVal lstMenu As List(Of Menu), ByVal rMnuItem As MenuItem, ByVal rStrParentID As String)
    Dim lstCurrentMenu As List(Of Menu) = (From itm As Menu In lstMenu Where itm.Parent_ID = rStrParentID Select itm Order By itm.Sequence, itm.Description).ToList()
    Dim mnuChild As MenuItem

    For Each objMenu As Menu In lstCurrentMenu
      mnuChild = New MenuItem(objMenu.Description, objMenu.Menu_ID, Nothing, objMenu.Navigate_URL, objMenu.Target)
      If rMnuItem Is Nothing Then
        mnuMain.Items.Add(mnuChild)
      Else
        rMnuItem.ChildItems.Add(mnuChild)
      End If
      PopulateMenus(lstMenu, mnuChild, objMenu.Menu_ID)
    Next

  End Sub

  Private Sub RearrangeMenus()
    Dim lstMnu As List(Of MenuItem) = New List(Of MenuItem)()
    Dim intIndex As Integer = 0

    'root menu
    For Each mnuItem As MenuItem In mnuMain.Items
      lstMnu.Add(mnuItem)
    Next

    'collect all children
    While intIndex < lstMnu.Count
      Dim mnuItem As MenuItem = lstMnu(intIndex)
      For Each mnuChild As MenuItem In mnuItem.ChildItems
        lstMnu.Add(mnuChild)
      Next
      intIndex = intIndex + 1
    End While

    'loop from children to remove those do not have child
    Dim intN As Integer = lstMnu.Count
    For i As Integer = intN - 1 To 0 Step -1
      Dim mnuItem As MenuItem = lstMnu(i)
      If mnuItem.NavigateUrl = "" Then
        If mnuItem.ChildItems.Count <= 0 Then
          If mnuItem.Parent Is Nothing Then
            mnuMain.Items.Remove(mnuItem)
          Else
            mnuItem.Parent.ChildItems.Remove(mnuItem)
          End If
        Else
          mnuItem.Selectable = False
        End If
      End If

    Next
  End Sub
#End Region

#Region "Button Action"

  Protected Sub lnkLogout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkLogout.Click
    '--- Clear session and return to login page
    Session.Abandon()
    GeneralManager.RedirectToLoginPage()
  End Sub

  Protected Sub lnkChangePassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkChangePassword.Click
    Response.Redirect("~\ChangePassword.aspx")
  End Sub


#End Region

End Class
