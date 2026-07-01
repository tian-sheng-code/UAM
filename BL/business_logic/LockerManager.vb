Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class LockerManager


#Region "Constructors"

  Private Sub New()
  End Sub

#End Region


#Region "Public Methods (Locker Head)"

  Private Shared Function CacheSettingLocker(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetAutoLockerSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetAutoLockerAssignmentDetailSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetLocker(ByVal rStrLockerSysNo As String, _
                                            ByRef rObjMessage As MessageObject) As Locker

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objLocker As Locker = Nothing

    Try

      rObjMessage = New MessageObject()
      objLocker = LockerDB.GetLocker(GeneralManager.GetCurrentCompanyCode, rStrLockerSysNo, rObjMessage)

      If objLocker Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objLocker

    Catch ex As Exception
      Return objLocker
      Throw
    End Try

  End Function

  Public Shared Function GetLockerList(ByVal rStrLockerCode As String, ByVal rStrFloor As String, _
                                                ByVal rStrLocation As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String, _
                                                ByVal rStrStatus As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locker)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of Locker) = New List(Of Locker)

    Try

      rObjMessage = New MessageObject()
      lstItem = LockerDB.GetLockerList(GeneralManager.GetCurrentCompanyCode, rStrLockerCode, rStrFloor, rStrLocation, rStrEmpID, rStrEmpName, rStrStatus, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function

  Public Shared Function GetLockerData(ByVal rStrLockerCode As String, ByVal rStrFloor As String, _
                                                ByVal rStrLocation As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String, _
                                                ByVal rStrStatus As String, _
                                                ByRef rObjMessage As MessageObject) As DataSet
    'For Export to excel

    rObjMessage = New MessageObject()
    Return LockerDB.GetLockerData(GeneralManager.GetCurrentCompanyCode, rStrLockerCode, rStrFloor, rStrLocation, rStrEmpID, rStrEmpName, rStrStatus, rObjMessage)
  End Function

  Public Shared Function GetLockerListByStatus(ByVal rStrLockerCode As String, ByVal rStrFloor As String, _
                                                ByVal rStrLocation As String, ByVal rStrStatus As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locker)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of Locker) = New List(Of Locker)

    Try

      rObjMessage = New MessageObject()
      lstItem = LockerDB.GetLockerListByStatus(GeneralManager.GetCurrentCompanyCode, rStrLockerCode, rStrFloor, rStrLocation, rStrStatus, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function

  Public Shared Function GetLockerListByEmployeeID( ByVal rStrEmpID As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locker)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of Locker) = New List(Of Locker)

    Try

      rObjMessage = New MessageObject()
      lstItem = LockerDB.GetLockerListByEmployeeID(GeneralManager.GetCurrentCompanyCode, rStrEmpID, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateLocker(ByVal rObjLocker As Locker) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjLocker.Locker_SysNo = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjLocker.Locker_SysNo), rObjLocker.Locker_SysNo)
      rObjLocker.Created_By = GeneralManager.GetCurrentUserID
      rObjLocker.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call LockerDB.InsertUpdateLocker(rObjLocker, objMessage)

      CacheManager.RemoveCache(LockerManager.CacheSettingLocker(LockerManager.GetLockerObjectProperty().Section_ID))
      '--- release lock
      If (rObjLocker.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjLocker.Company_Code
        objLocking.Section_ID = rObjLocker.Section_ID
        objLocking.Record_ID = rObjLocker.Locker_SysNo
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteLocker(ByVal rObjLocker As Locker) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call LockerDB.DeleteLocker(rObjLocker, objMessage)
      CacheManager.RemoveCache(LockerManager.CacheSettingLocker(LockerManager.GetLockerObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjLocker.Company_Code
      objLocking.Section_ID = rObjLocker.Section_ID
      objLocking.Record_ID = rObjLocker.Locker_SysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteLockers(ByVal rObjLocker As Locker) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call LockerDB.DeleteLockers(rObjLocker, objMessage)
      CacheManager.RemoveCache(LockerManager.CacheSettingLocker(LockerManager.GetLockerObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjLocker.Company_Code
      objLocking.Section_ID = rObjLocker.Section_ID
      objLocking.Record_ID = rObjLocker.Locker_SysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetLockerObjectProperty() As ItemCarPark

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As ItemCarPark = New ItemCarPark()
    obj.Section_ID = "LOCKERHEAD"

    Return obj

  End Function

#End Region


#Region "Public Methods (Locker Assignment)"

  Public Shared Function InsertUpdateLockerAssignment(ByVal rObjLockerAssignment As Locker) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjLockerAssignment.Locker_Assignment_SysNo = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjLockerAssignment.Locker_SysNo), rObjLockerAssignment.Locker_SysNo)
      rObjLockerAssignment.Created_By = GeneralManager.GetCurrentUserID
      rObjLockerAssignment.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call LockerDB.InsertUpdateLockerAssignmentDetail(rObjLockerAssignment, objMessage)

      Dim rStrLockerAssignmentSysNo As String = objMessage.ReturnKey
      Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(rObjLockerAssignment.Emp_ID, objMessage, "")



      If lstEmployeeEmail.Count > 0 Then

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjLockerAssignment.Emp_ID, objMessage)
        Dim objLockerDetail As Locker = LockerManager.GetLocker(rObjLockerAssignment.Locker_SysNo, objMessage)

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress


        '--- Get the recepient
        strEmailRecepient = lstEmployeeEmail.Item(0).Email

        If rObjLockerAssignment.Locker_Assignment_Action = GeneralManager.GetLockerActionAssign Then
          '--- Get the subject
          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailLockerAssignmentSubject")
          '--- Get the content of the Email template.
          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailLockerAssignmentMessage")
        Else
          '--- Get the subject
          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailLockerUnassignmentSubject")
          '--- Get the content of the Email template.
          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailLockerUnassignmentMessage")
        End If



        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<LockerCode>", objLockerDetail.Locker_Code)
        strEmailMessage = strEmailMessage.Replace("<EmpName>", objEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<LockerCode>", objLockerDetail.Locker_Code)
        strEmailMessage = strEmailMessage.Replace("<Floor>", objLockerDetail.Floor)
        strEmailMessage = strEmailMessage.Replace("<Location>", objLockerDetail.Location)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rStrLockerAssignmentSysNo)
        '--- end of Email password to user
      End If
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region
End Class
