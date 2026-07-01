Public Class ItemAssignmentHistoryManager

#Region "Public Methods"
  Public Shared Function InsertUpdateHistory(ByVal rObjItemHistory As ItemAssignmentHistory, ByVal rStrConn As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs insert/update item assignment history record.           ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = Nothing

    Try
      rObjItemHistory.Created_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()

      Call ItemAssignmentHistoryDB.InsertUpdateHistory(rObjItemHistory, rStrConn, objMessage)

      '--- release lock
      Dim objLocking As Locking = Nothing
      If (rObjItemHistory.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemHistory.Company_Code
        objLocking.Section_ID = rObjItemHistory.Section_ID
        objLocking.Record_ID = rObjItemHistory.Employee_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function
  Public Shared Function InsertUpdateHistory(ByVal rObjEmp As Employee, ByVal rStrItemType As String, ByVal rStrStatus As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs insert/update item assignment history record.           ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As New MessageObject
    Dim objItemHistory As New ItemAssignmentHistory()
    Try
      If rStrItemType = GeneralManager.GetBuildingAccessCardCode Then
        objItemHistory.Asset_ID = rObjEmp.BuildingCard_AssetID
        objItemHistory.Serial_No = rObjEmp.Building_Card

      ElseIf rStrItemType = GeneralManager.GetEmployeeCardCode Then
        objItemHistory.Asset_ID = rObjEmp.EmployeeCard_AssetID
        objItemHistory.Serial_No = rObjEmp.Employee_Card

      End If
      objItemHistory.Company_Code = rObjEmp.Company_Code
      objItemHistory.Employee_ID = rObjEmp.Employee_ID
      objItemHistory.Item_Type = rStrItemType
      objItemHistory.Item_Status = rStrStatus
      objItemHistory.Action = "INSERT"
      objMessage = InsertUpdateHistory(objItemHistory, GeneralManager.GetConnectionString)


      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function
#End Region
End Class
