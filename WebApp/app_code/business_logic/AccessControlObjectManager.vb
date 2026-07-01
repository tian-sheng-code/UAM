Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web.UI.WebControls

Public Class AccessControlObjectManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions"
  Public Shared Function GetControlObjects(ByVal rStrObjectID As String, ByVal rStrObjectDesc As String, _
                                           ByVal rStrStatusCode As String, ByVal rStrSort As String, _
                                           ByRef rObjMessage As MessageObject) As DataSet

    Dim dtsControlObjects As DataSet = Nothing

    Try
      dtsControlObjects = AccessControlObjectDB.GetControlObjects(GeneralManager.GetCurrentCompanyCode, _
                                                                rStrObjectID, rStrObjectDesc, rStrStatusCode, _
                                                                rStrSort, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

    Return dtsControlObjects

  End Function

  Public Shared Function GetUserAccessList(ByVal rStrUserGroupType As String, _
                                           ByVal rStrUserGroupName As String, _
                                           ByVal rStrSort As String, _
                                           ByRef rObjMessage As MessageObject) As DataSet

    Dim dtsControlObjects As DataSet = Nothing

    Try
      rObjMessage = New MessageObject
      dtsControlObjects = AccessControlObjectDB.GetUserAccessList(GeneralManager.GetCurrentCompanyCode, _
                                                                rStrUserGroupType, rStrUserGroupName, _
                                                                rStrSort, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

    Return dtsControlObjects

  End Function

  Public Shared Function GetUserAccess(ByVal rStrUserGroupType As String, _
                                       ByVal rStrUserGroupID As String, _
                                       ByRef rObjMessage As MessageObject) As User

    Dim objUser As User = Nothing

    Try
      rObjMessage = New MessageObject
      objUser = AccessControlObjectDB.GetUserAccess(GeneralManager.GetCurrentCompanyCode, _
                                                                rStrUserGroupType, rStrUserGroupID, _
                                                                rObjMessage)
    Catch ex As Exception
      Throw
    End Try

    Return objUser

  End Function

  Public Shared Sub GetPopulateParentControlObjects(ByRef rTreMenu As TreeView, ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds menu.                                                      ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim lstUser As List(Of User) = New List(Of User)


    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetParentControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rObjMessage)

      For Each objUser In lstUser

        Dim treNode As TreeNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
        treNode.SelectAction = TreeNodeSelectAction.Expand
        treNode.PopulateOnDemand = True
        treNode.ShowCheckBox = True
        If objUser.Access_Value = GeneralManager.GetYesCode Then
          treNode.Checked = True
        End If
        rTreMenu.Nodes.Add(treNode)

      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub GetPopulateControlObjects(ByVal rTreNode As TreeNode, ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu.                                                   ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strObjectHead As String = ""
    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetControlObjectList(GeneralManager.GetCurrentCompanyCode, "", "", rTreNode.Value, GeneralManager.GetStatusActive, rStrUserGroupID, rStrUserGroupType, rObjMessage)

      For Each objUser In lstUser
        If strObjectHead <> objUser.Object_ID Then
          Dim strDesc As String() = objUser.Object_Desc.Split(",")
          Dim treNode As TreeNode
          If strDesc.Length = 2 Then
            treNode = New TreeNode(strDesc(0).Trim, objUser.Object_ID)
          Else
            treNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
          End If

          treNode.SelectAction = TreeNodeSelectAction.Expand
          treNode.PopulateOnDemand = True
          If rTreNode.Checked = True Then
            treNode.ShowCheckBox = True
          Else
            treNode.ShowCheckBox = False
          End If
          If objUser.Access_Value = GeneralManager.GetYesCode Then
            treNode.Checked = True
          End If
          strObjectHead = objUser.Object_ID

          Dim blnExists As Boolean = False
          For Each node As TreeNode In rTreNode.ChildNodes
            If node.Value = treNode.Value Then
              blnExists = True
            End If
          Next

          If Not blnExists Then
            rTreNode.ChildNodes.Add(treNode)
          End If

        End If
      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub GetPopulateDetailControlObjects(ByVal rTreNode As TreeNode, ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu.                                                   ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim lstUser As List(Of User) = New List(Of User)

    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetDetailControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rTreNode.Value, GeneralManager.GetStatusActive, "", rObjMessage)

      For Each objUser In lstUser
        Dim strDesc As String() = objUser.Object_Desc.Split(",")
        Dim treNode As TreeNode
        'If strDesc.Length > 1 Then
        '  treNode = New TreeNode(strDesc(1).Trim, objUser.Object_ID)
        'Else
        '  treNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
        'End If
        treNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
        treNode.SelectAction = TreeNodeSelectAction.Expand
        treNode.PopulateOnDemand = True
        If rTreNode.Checked = True Then
          treNode.ShowCheckBox = True
        Else
          treNode.ShowCheckBox = False
        End If
        If objUser.Access_Value = GeneralManager.GetYesCode Then
          treNode.Checked = True
        End If

        Dim blnExists As Boolean = False
        For Each node As TreeNode In rTreNode.ChildNodes
          If node.Value = treNode.Value Then
            blnExists = True
          End If
        Next
        If Not blnExists Then
          rTreNode.ChildNodes.Add(treNode)
        End If

      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub GetPopulateHeaderControlObjects(ByVal rTreNode As TreeNode, ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu.                                                   ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim lstUser As List(Of User) = New List(Of User)

    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetHeaderControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rTreNode.Value, GeneralManager.GetStatusActive, "", rObjMessage)

      For Each objUser In lstUser
        Dim strDesc As String() = objUser.Object_Desc.Split(",")
        Dim treNode As TreeNode
        'If strDesc.Length > 1 Then
        '  treNode = New TreeNode(strDesc(0).Trim, objUser.Object_ID)
        'Else
        '  treNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
        'End If
        treNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
        treNode.SelectAction = TreeNodeSelectAction.Expand
        treNode.PopulateOnDemand = True
        If rTreNode.Checked = True Then
          treNode.ShowCheckBox = True
        Else
          treNode.ShowCheckBox = False
        End If
        treNode.ShowCheckBox = True
        If objUser.Access_Value = GeneralManager.GetYesCode Then
          treNode.Checked = True
        End If

        Dim blnExists As Boolean = False
        For Each node As TreeNode In rTreNode.ChildNodes
          If node.Value = treNode.Value Then
            blnExists = True
          End If
        Next

        If Not blnExists Then
          rTreNode.ChildNodes.Add(treNode)
        End If

      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Function GetAccessDateDetails(ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject) As User

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu.                                                   ---
    '---  2. Please note that cache is being used (not yet programmed).                    ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User = Nothing

    Try

      rObjMessage = New MessageObject()
      objUser = AccessControlObjectDB.GetAccessDateDetails(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rObjMessage)

    Catch ex As Exception
      Throw
    End Try
    Return objUser
  End Function

  Public Shared Function GetControlObjectListByUserGroup(ByVal rStrUserGroupID As String, _
                                                          ByVal rStrUserGroupType As String, _
                                                          ByVal rStrAccessValue As String, _
                                                          ByRef rObjMessage As MessageObject) As List(Of String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section retrieves all control objects by user                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstAccessObjects As List(Of String) = New List(Of String)
    Dim strObjectHead As String = ""
    Try

      rObjMessage = New MessageObject()
      lstAccessObjects = AccessControlObjectDB.GetControlObjectListByUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rStrAccessValue, rObjMessage)

      Return lstAccessObjects
    Catch ex As Exception
      Throw
    End Try

  End Function

  Public Shared Function GetControlObjectList(ByVal rStrObjectID As String, _
                                               ByVal rStrObjectDesc As String, _
                                               ByVal rStrMenuID As String, _
                                               ByVal rStrStatusCode As String, _
                                               ByVal rStrUserGroupID As String, _
                                               ByVal rStrUserGroupType As String, _
                                               ByRef rObjMessage As MessageObject) As List(Of User)

    '-----------------------------------------------------------------------------------------
    '---  1. This section retrieves all control objects by user                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of User) = New List(Of User)
    Dim strObjectHead As String = ""
    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrObjectID, rStrObjectDesc, rStrMenuID, rStrStatusCode, rStrUserGroupID, rStrUserGroupType, rObjMessage)

      Return lstUser
    Catch ex As Exception
      Throw
    End Try

  End Function

  Public Shared Function GetHeaderControlObjectList(ByVal rStrUserGroupID As String, _
                                                      ByVal rStrUserGroupType As String, _
                                                      ByVal rStrMenuID As String, _
                                                      ByVal rStrStatusCode As String, _
                                                      ByVal rStrSort As String, _
                                                      ByRef rObjMessage As MessageObject) As List(Of User)

    '-----------------------------------------------------------------------------------------
    '---  1. This section retrieves all control objects by user                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of User) = New List(Of User)
    Dim strObjectHead As String = ""
    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetHeaderControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rStrMenuID, rStrStatusCode, rStrSort, rObjMessage)

      Return lstUser
    Catch ex As Exception
      Throw
    End Try

  End Function

  Public Shared Function GetDetailControlObjectList(ByVal rStrUserGroupID As String, _
                                                    ByVal rStrUserGroupType As String, _
                                                    ByVal rStrObjectLinkCode As String, _
                                                    ByVal rStrStatusCode As String, _
                                                    ByVal rStrSort As String, _
                                                    ByRef rObjMessage As MessageObject) As List(Of User)

    '-----------------------------------------------------------------------------------------
    '---  1. This section retrieves all control objects by user                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of User) = New List(Of User)
    Dim strObjectHead As String = ""
    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetDetailControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rStrObjectLinkCode, rStrStatusCode, rStrSort, rObjMessage)

      Return lstUser
    Catch ex As Exception
      Throw
    End Try

  End Function

  Public Shared Function GetParentControlObjectList(ByVal rStrUserGroupID As String, _
                                                     ByVal rStrUserGroupType As String, _
                                                     ByRef rObjMessage As MessageObject) As List(Of User)

    '-----------------------------------------------------------------------------------------
    '---  1. This section retrieves all control objects by user                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of User) = New List(Of User)
    Dim strObjectHead As String = ""
    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetParentControlObjectList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rObjMessage)

      Return lstUser
    Catch ex As Exception
      Throw
    End Try

  End Function

  Public Shared Function GetUserAccessControlList(ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject) As List(Of User)
    Dim lstUser As List(Of User) = New List(Of User)
    Try

      rObjMessage = New MessageObject()
      lstUser = AccessControlObjectDB.GetUserAccessControlList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rObjMessage)

      Return lstUser
    Catch ex As Exception
      Throw
    End Try
  End Function

  Public Shared Function UpdateUserAccessControlList(ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByVal rStrActiveFrom As String, ByVal rStrActiveUntil As String, ByVal rLstUser As List(Of User)) As MessageObject
    Try
      Return AccessControlObjectDB.UpdateUserAccessControlList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rStrActiveFrom, rStrActiveUntil, rLstUser)
    Catch Ex As Exception
      Throw
    End Try

  End Function
#End Region

End Class
