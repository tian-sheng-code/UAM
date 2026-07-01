Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Linq
Imports System.Web.UI.WebControls

Public Class MenuManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetAutoMenuID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Sub GetPopulateMenus(ByRef rTreMenu As TreeView, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds menu.                                                      ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu
    Dim lstMenu As List(Of Menu) = New List(Of Menu)

    Try

      rObjMessage = New MessageObject()
      lstMenu = MenuDB.GetPopulateMenus(GeneralManager.GetCurrentCompanyCode, "", rObjMessage)

      For Each objMenu In lstMenu

        If (Not UserManager.GetIsRestrictedAccess(objMenu.Menu_ID, True)) Then
          Dim treNode As TreeNode = New TreeNode(objMenu.Description, objMenu.Menu_ID)
          treNode.SelectAction = TreeNodeSelectAction.Expand
          treNode.PopulateOnDemand = True
          treNode.Target = objMenu.Target
          treNode.NavigateUrl = objMenu.Navigate_URL
          rTreMenu.Nodes.Add(treNode)
        End If

      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Function GetPopulateMenusTop(ByRef rObjMessage As MessageObject) As List(Of Menu)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds menu.                                                      ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu
    Dim lstAllMenu As List(Of Menu) = New List(Of Menu)
    Dim lstMenu As List(Of Menu) = New List(Of Menu)

    Try

      rObjMessage = New MessageObject()
      lstAllMenu = MenuDB.GetPopulateMenus(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetTopMenuCode, rObjMessage)

      For Each objMenu In lstAllMenu

        If (Not UserManager.GetIsRestrictedAccess(objMenu.Menu_ID, True)) Then
          lstMenu.Add(objMenu)
        End If

      Next

    Catch ex As Exception
      Throw
    End Try
    Return lstMenu
  End Function


  Public Shared Sub GetPopulateSubMenus(ByVal rTreNode As TreeNode, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu.                                                   ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu
    Dim lstMenu As List(Of Menu) = New List(Of Menu)

    Try

      rObjMessage = New MessageObject()
      lstMenu = MenuDB.GetPopulateMenus(GeneralManager.GetCurrentCompanyCode, rTreNode.Value, rObjMessage)

      For Each objMenu In lstMenu
        If (Not UserManager.GetIsRestrictedAccess(objMenu.Menu_ID, True)) Then
          Dim treNode As TreeNode = New TreeNode(objMenu.Description, objMenu.Menu_ID)
          treNode.SelectAction = TreeNodeSelectAction.Expand
          treNode.PopulateOnDemand = True
          treNode.Target = objMenu.Target
          treNode.NavigateUrl = objMenu.Navigate_URL
          rTreNode.ChildNodes.Add(treNode)
        End If
      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

    Public Shared Function GetMenusByUser(ByRef rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of Menu)
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns a list of top menu items                                  ---
    '-----------------------------------------------------------------------------------------

    Dim lstMenu As List(Of Menu) = New List(Of Menu)

        Try
            rObjMessage = New MessageObject()
            lstMenu = MenuDB.GetMenusByUser(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage)


        Catch ex As Exception
            Throw
        End Try


        Return lstMenu

  End Function

  Public Shared Function GetSubMenus(ByVal rStrMenuID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrSort As String = "") As List(Of Menu)
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns a list of sub menu items                                 ---
    '-----------------------------------------------------------------------------------------

    Dim lstMenu As List(Of Menu) = New List(Of Menu)

    Try
      rObjMessage = New MessageObject()
      lstMenu = MenuDB.GetMenus(GeneralManager.GetCurrentCompanyCode, rStrMenuID, rObjMessage, rStrSort)
    Catch ex As Exception
      Throw
    End Try

    Return lstMenu
  End Function

  Public Shared Function GetMenu(ByVal rStrMenuID As String, ByRef rObjMessage As MessageObject) As Menu

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a menu record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu = Nothing
    Try
      rObjMessage = New MessageObject()
      objMenu = MenuDB.GetMenu(GeneralManager.GetCurrentCompanyCode, rStrMenuID, rObjMessage)
      Return objMenu
    Catch ex As Exception
      Return objMenu
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateMenu(ByVal rObjMenu As Menu) As MessageObject
    '-----------------------------------------------------------------------------------------
    '---  1. This section performs menu insertion/updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try
      objMessage = New MessageObject()
      rObjMenu.Company_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMenu.Company_Code), rObjMenu.Company_Code)
      rObjMenu.Created_By = GeneralManager.GetCurrentUserID
      rObjMenu.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call MenuDB.InsertUpdateMenu(rObjMenu, objMessage)
      '--- release lock
      If (rObjMenu.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMenu.Company_Code
        objLocking.Section_ID = rObjMenu.Section_ID
        objLocking.Record_ID = rObjMenu.Menu_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock
      Return objMessage
    Catch ex As SqlException
      Return objMessage
      Throw
    End Try
  End Function

  Public Shared Function DeleteMenu(ByVal rObjMenu As Menu) As MessageObject
    '-----------------------------------------------------------------------------------------
    '---  1. This section performs menu deletion.                                          ---
    '---  2. It also update / delete sub menu according to the delete mode.                ---
    '---     KEEP_SUB : updates all sub-menu parents to nothing                            ---
    '---     DELETE_SUB: delete all nested sub menus                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()

    Select Case rObjMenu.Delete_Mode
      Case "KEEP_SUB"
        'Update children's parent to nothing
        For Each menuChildren As Menu In MenuManager.GetSubMenus(rObjMenu.Menu_ID, objMessage)
          menuChildren.Parent_ID = ""
          menuChildren.Company_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(menuChildren.Company_Code), menuChildren.Company_Code)
          menuChildren.Created_By = GeneralManager.GetCurrentUserID
          menuChildren.LastUpdated_By = GeneralManager.GetCurrentUserID
          menuChildren.Action = "UPDATE"
          MenuDB.InsertUpdateMenu(menuChildren, objMessage)
          '--- release lock
          objLocking = New Locking()
          objLocking.Company_Code = menuChildren.Company_Code
          objLocking.Section_ID = menuChildren.Section_ID
          objLocking.Record_ID = menuChildren.Menu_ID
          Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
          '--- end of releasing lock
        Next
      Case "DELETE_SUB"
        rObjMenu.Company_Code = GeneralManager.GetCurrentCompanyCode
        DeleteSubMenus(rObjMenu, objMessage)
    End Select

    Try
      rObjMenu.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call MenuDB.DeleteMenu(rObjMenu, objMessage)
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMenu.Company_Code
      objLocking.Section_ID = rObjMenu.Section_ID
      objLocking.Record_ID = rObjMenu.Menu_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Throw
    End Try


  End Function

  Public Shared Sub DeleteSubMenus(ByVal rObjMenu As Menu, ByRef rObjMessage As MessageObject)
    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes all nested sub menus.
    '-----------------------------------------------------------------------------------------

    For Each menuChildren As Menu In MenuManager.GetSubMenus(rObjMenu.Menu_ID, rObjMessage)

      'Delete nested sub menus first
      menuChildren.Company_Code = GeneralManager.GetCurrentCompanyCode
      DeleteSubMenus(menuChildren, rObjMessage)
      'Delete current menu
      menuChildren.Company_Code = GeneralManager.GetCurrentCompanyCode
      MenuDB.DeleteMenu(menuChildren, rObjMessage)

      Dim strReturnLocking As String = ""
      Dim objLocking As Locking = Nothing
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = menuChildren.Company_Code
      objLocking.Section_ID = menuChildren.Section_ID
      objLocking.Record_ID = menuChildren.Menu_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, rObjMessage)
      '--- end of releasing lock
    Next

  End Sub

  Public Shared Function IsRecursive(ByVal rObjParent As Menu, ByVal rObjMenu As Menu, ByRef rObjMessage As MessageObject) As Boolean
    '-----------------------------------------------------------------------------------------
    '---  1. This section validates whether the parent is a child of it's children
    '---  ie. Check for Parent-Child-Parent relationship (recursive)
    '-----------------------------------------------------------------------------------------

    'Checks if the menu is a parent/child of itself
    If rObjMenu.Menu_ID = rObjParent.Menu_ID Then
      Return True
    End If

    'Check if the parent is a child of it's own children,
    For Each menuChildren As Menu In MenuManager.GetSubMenus(rObjMenu.Menu_ID, rObjMessage)
      If menuChildren.Menu_ID = rObjParent.Menu_ID Then
        'Yes, thus it's recursive.
        Return True
      End If

      'Check the next generation..
      If IsRecursive(rObjParent, menuChildren, rObjMessage) Then
        Return True
      End If
    Next

    'No recursive relationship.
    Return False
  End Function

  Public Shared Function IsRecursive(ByVal rStrParentID As String, ByVal rStrMenuID As String, ByRef rObjMessage As MessageObject) As Boolean
    '-----------------------------------------------------------------------------------------
    '---  1. This section validates whether the parent is a child of it's children
    '---  ie. Check for Parent-Child-Parent relationship (recursive)
    '-----------------------------------------------------------------------------------------

    'Checks if the menu is a parent/child of itself
    If rStrMenuID = rStrParentID Then
      Return True
    End If

    'Check if the parent is a child of it's own children,
    For Each menuChildren As Menu In MenuManager.GetSubMenus(rStrMenuID, rObjMessage)
      If menuChildren.Menu_ID = rStrParentID Then
        'Yes, thus it's recursive.
        Return True
      End If

      'Check the next generation..
      If IsRecursive(rStrParentID, menuChildren.Menu_ID, rObjMessage) Then
        Return True
      End If
    Next

    'No recursive relationship.
    Return False
  End Function

  Public Shared Function GetMenuObjectProperty() As Menu

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Menu property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu = Nothing

    objMenu = New Menu
    objMenu.Section_ID = "MENUHEAD"

    Return objMenu

  End Function

  Public Shared Function GetMenuCreationLastUpdated(ByVal rStrMenuID As String, ByRef rObjMessage As MessageObject) As Menu

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets menu audit information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu = Nothing
    Try
      rObjMessage = New MessageObject()
      objMenu = MenuDB.GetMenuCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrMenuID, rObjMessage)
      objMenu.Creation_Date = Format(Convert.ToDateTime(objMenu.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objMenu.LastUpdated_Date = Format(Convert.ToDateTime(objMenu.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      Return objMenu
    Catch ex As Exception
      Return objMenu
      Throw
    End Try

  End Function



#End Region

End Class
