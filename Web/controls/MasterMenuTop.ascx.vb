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
        'Dim lstMenu As List(Of Menu) = Nothing
        If lstMenu Is Nothing Then

            lstMenu = MenuManager.GetMenusByUser(GeneralManager.GetCurrentUserID(), Nothing)

            Dim rObjMessage = New MessageObject()
            Dim IsDelegationEligible = False
            Dim IsOnBehalfEligible = False

            'GetE1DelegateEligibleProjects
            If Not (GeneralManager.GetCurrentUserID.ToUpper() = "ADMIN") Then
                Dim UserDelegate As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupDelegate, rObjMessage)
                If Not (UserDelegate Is Nothing) Then
                    IsDelegationEligible = True
                Else
                    If (EMSManager.GetE1DelegateEligibleProjects(GeneralManager.GetCurrentUserID, rObjMessage)).Count > 0 Then
                        IsDelegationEligible = True
                    End If
                End If

                Dim lstSystemAccess = EMSManager.GetE1Sys(rObjMessage)

                For Each s As SystemAccess In lstSystemAccess
                    IsOnBehalfEligible = EMSManager.CheckIsOnBehalfEligible(s.System_Code, GeneralManager.GetCurrentUserID(), rObjMessage)
                    Exit For
                Next
            End If

            If (IsDelegationEligible) Or (IsOnBehalfEligible) Or (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID(), GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing) Then
                Dim objMenu = New Menu
                objMenu.Menu_ID = "9001"
                objMenu.Description = "Other Delegation/OnBehalf"
                objMenu.Parent_ID = ""
                objMenu.Sequence = 900
                objMenu.Target = ""
                objMenu.Navigate_URL = ""
                objMenu.Culture_Code = "en-us"
                lstMenu.Add(objMenu)

                If (IsDelegationEligible) Or (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID(), GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing) Then
                    Dim SubobjMenu = New Menu
                    SubobjMenu.Menu_ID = "9002"
                    SubobjMenu.Description = "Other Delegation"
                    SubobjMenu.Parent_ID = "9001"
                    SubobjMenu.Sequence = 901
                    SubobjMenu.Target = "_self"
                    SubobjMenu.Navigate_URL = "..\E1DelegationBrowse.aspx"
                    SubobjMenu.Culture_Code = "en-us"
                    lstMenu.Add(SubobjMenu)
                End If


                If (IsOnBehalfEligible) Or (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID(), GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing) Then
                    Dim SubobjMenu = New Menu
                    SubobjMenu.Menu_ID = "9003"
                    SubobjMenu.Description = "Other OnBehalf"
                    SubobjMenu.Parent_ID = "9001"
                    SubobjMenu.Sequence = 902
                    SubobjMenu.Target = "_self"
                    SubobjMenu.Navigate_URL = "..\E1OnBehalfBrowse.aspx"
                    SubobjMenu.Culture_Code = "en-us"
                    lstMenu.Add(SubobjMenu)
                End If

            End If


            Dim objGrps As List(Of User) = UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, rObjMessage, "")
            Dim blnBankList As Boolean = objGrps.Any(Function(a) a.Group_Code = GeneralManager.GetGroupADMIN Or a.Group_Code = GeneralManager.GetGroupHR Or a.Group_Code = GeneralManager.GetGroupHRManager Or a.Group_Code = GeneralManager.GetGroupAllModules)
            If blnBankList Then
                Dim objMenu = New Menu
                'objMenu.Menu_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
                'objMenu.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                'objMenu.Parent_ID = sqlReader.GetString(sqlReader.GetOrdinal("Parent_ID"))
                'objMenu.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                'objMenu.Target = sqlReader.GetString(sqlReader.GetOrdinal("Target"))
                'objMenu.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
                'objMenu.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))
            End If






            'check menu for other UAM shortcut
            For i = lstMenu.Count - 1 To 0 Step -1
                Dim objMenu As Menu = lstMenu(i)
                If objMenu.Navigate_URL.ToUpper().Contains("REDIRECT.ASPX") Then
                    Dim strSite As String = objMenu.Navigate_URL.Substring(objMenu.Navigate_URL.IndexOf("=") + 1)
                    If Not UserManager.IsUserExist(GeneralManager.GetCurrentUserID(), strSite) Then lstMenu.RemoveAt(i)
                End If
            Next

            Session("gSessionMenu" & GeneralManager.GetUserCulture) = lstMenu
        End If

        'imgLogo.ImageUrl = "../images/logo/" & GeneralManager.GetLoginLogo
        lblApplicationTitle.Text = GeneralManager.GetApplicationTitle()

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
