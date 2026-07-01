Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ExitClearanceManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Exit Clearance Head)"
  Public Shared Function GetAutoExitClearanceID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Function GetExitClearanceObjectProperty() As ExitClearance

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Exit Clearance property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objExitClearance As ExitClearance = New ExitClearance()
    objExitClearance.Section_ID = "EXITCLEARANCE"

    Return objExitClearance

  End Function

  Public Shared Function GetExitClearance(ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As ExitClearance

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get ExitClearance Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objExitClearance As ExitClearance = Nothing
    Try

      rObjMessage = New MessageObject()

      objExitClearance = ExitClearanceDB.GetExitClearance(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rObjMessage)
      If objExitClearance Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return objExitClearance

    Catch ex As SqlException
      Return objExitClearance
      Throw
    End Try

  End Function

  Public Shared Function GetExitClearances(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String, _
                                          ByVal rStrReportingToName As String, ByVal rStrHODName As String, _
                                          ByVal rStrStatusDesc As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearance)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstExitClearance = ExitClearanceDB.GetExitClearances(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrCompanyName, rStrDepartmentName, rStrReportingToName, rStrHODName, rStrStatusDesc, rStrDateFrom, rStrDateTo, rStrSort, rObjMessage)


      Return lstExitClearance

    Catch ex As SqlException
      Return lstExitClearance
      Throw
    End Try

  End Function

  Public Shared Function UpdateExitClearance(ByVal rStrExitClearanceSysNo As String, ByVal rStrEmployeeID As String, ByVal rObjExitClearanceRemark As ExitClearanceRemark, ByVal rlstExitClearanceDetails As List(Of ExitClearanceDetail)) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.UpdateExitClearance(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rStrEmployeeID, rObjExitClearanceRemark, rlstExitClearanceDetails, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjExitClearanceRemark.Company_Code
      objLocking.Section_ID = rObjExitClearanceRemark.Section_ID
      objLocking.Record_ID = rObjExitClearanceRemark.ExitClearance_SysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      objMessage.ReturnKey = rStrExitClearanceSysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateExitClearanceReplacement(ByVal rObjExitClearance As ExitClearance) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.UpdateExitClearanceReplacement(GeneralManager.GetCurrentCompanyCode, rObjExitClearance, objMessage)

      objMessage.ReturnKey = rObjExitClearance.ExitClearance_SysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function UpdateExitClearanceForwardedEmail(ByVal rObjExitClearance As ExitClearance) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.UpdateExitClearanceForwardedEmail(GeneralManager.GetCurrentCompanyCode, rObjExitClearance, objMessage)

      objMessage.ReturnKey = rObjExitClearance.ExitClearance_SysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateExitClearanceITForwardedEmail(ByVal rObjExitClearance As ExitClearance) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.UpdateExitClearanceITForwardedEmail(GeneralManager.GetCurrentCompanyCode, rObjExitClearance, objMessage)

      objMessage.ReturnKey = rObjExitClearance.ExitClearance_SysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateExitClearance(ByVal rObjEmployee As Employee, ByVal rstrAction As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs ExitClearance insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExitClearanceDB.InsertUpdateExitClearance(rObjEmployee, rstrAction, objMessage)

      Call AutoExitClearance(rObjEmployee, objMessage.ReturnKey)



      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function



  Public Shared Function AutoExitClearance(ByVal rObjEmployee As Employee, ByVal rStrExitClearanceSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs ExitClearance insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim lstExitClearanceRemark As List(Of ExitClearanceRemark) = New List(Of ExitClearanceRemark)()
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)()
    Dim objExitClearanceRemark As ExitClearanceRemark = New ExitClearanceRemark
    Dim conSQL As SqlConnection
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()
    Try

      objMessage = New MessageObject()
      lstExitClearanceRemark = ExitClearanceRemarkManager.GetExitClearanceRemarks(rStrExitClearanceSysNo, objMessage)
      lstExitClearanceDetail = ExitClearanceDetailManager.GetExitClearanceChecklistDetails(rStrExitClearanceSysNo, GeneralManager.GetCultureCode, objMessage)
      For Each objExitClearanceRemark In lstExitClearanceRemark
        If objExitClearanceRemark.ExitClearanceHandler_Code = GeneralManager.GetExitClearanceHandlerAdmin Then
          If GeneralManager.GetLockerModuleVisibility Then
            Dim lstLocker As List(Of Locker) = LockerManager.GetLockerListByEmployeeID(rObjEmployee.Employee_ID, objMessage, "")
            If Not lstLocker Is Nothing Then
              objExitClearanceRemark.TotalPendingItems = objExitClearanceRemark.TotalPendingItems + lstLocker.Count
            End If
          End If
        End If

        If objExitClearanceRemark.AutoClearance = GeneralManager.GetYesCode And objExitClearanceRemark.TotalPendingItems = 0 Then
          objExitClearanceRemark.Status = GeneralManager.GetYesCode
          objExitClearanceRemark.Remark = Resources.Message.AutoclearBySystem
          ExitClearanceRemarkManager.UpdateExitClearanceRemark(objExitClearanceRemark, conSQL, trnSQL)
          For Each objExitClearanceDetail In lstExitClearanceDetail
            If objExitClearanceDetail.ExitClearanceCheckList_HandlerCode <> objExitClearanceRemark.ExitClearanceHandler_Code Then Continue For
            If objExitClearanceDetail.Mandatory = GeneralManager.GetYesCode And objExitClearanceDetail.ExitClearanceCheckList_Value = GeneralManager.GetNoCode Then
              objExitClearanceDetail.ExitClearanceCheckList_Value = GeneralManager.GetYesCode
              ExitClearanceDetailManager.UpdateExitClearanceDetail(objExitClearanceDetail, conSQL, trnSQL)
            End If
          Next

        End If

      Next

      trnSQL.Commit()
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Function

  Public Shared Function DeleteExitClearance(ByVal rObjEmployee As Employee, ByVal rstrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete exit clearance.                            ---
    '-----------------------------------------------------------------------------------------
     
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.DeleteExitClearance(rObjEmployee, rstrConnString, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function DeleteExitClearance(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete exit clearance.                            ---
    '-----------------------------------------------------------------------------------------
     
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = DeleteExitClearance(rObjEmployee, GeneralManager.GetConnectionString)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetExitClearanceByEmployee(ByVal rStrStatus As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearance)

    
    Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstExitClearance = ExitClearanceDB.GetExitClearanceByEmployee(GeneralManager.GetCurrentCompanyCode, rStrEmpID, rStrStatus, rObjMessage)

      Return lstExitClearance

    Catch ex As SqlException
      Return lstExitClearance
      Throw
    End Try

  End Function

#End Region

#Region "notification"
  Public Shared Function SendEmailCancellationEmployeeResignation(ByVal rObjEmployee As Employee, ByVal rStrEmailPrefix As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim objMessage As MessageObject = New MessageObject()
    Try

      objMessage = New MessageObject()


      strEmailFrom = GeneralManager.GetEmailAddress


      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

      '----- SUPERVISOR/DELEGATEE
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)

      '---- HOD if not same as REPORTING TO
      If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)
      End If

      Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
      For i = 0 To lstDelegatee.Count - 1
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(lstDelegatee(i).Delegatee_ID, objMessage)
      Next

      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationCancelSubject")
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationCancelMessage")


      'Replace the following with actual values

      strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)


      strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
      strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

      GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeExit, rObjEmployee.Employee_ID, rStrEmailPrefix)
      '--- end of Email password to user


    Catch ex As Exception
      Return objMessage
      Throw
    End Try
    Return objMessage
  End Function

  Public Shared Function SendNotificationForwardEmail(ByVal rObjEmployee As Employee, ByVal rObjExitClearance As ExitClearance, ByVal rStrEmailPrefix As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim objMessage As MessageObject = New MessageObject()
    Try

      objMessage = New MessageObject()


      strEmailFrom = GeneralManager.GetEmailAddress


      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)

      '----- SUPERVISOR/DELEGATEE
      strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)

      '---- HOD if not same as REPORTING TO
      If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)
      End If

      Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
      For i = 0 To lstDelegatee.Count - 1
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailRecipients(lstDelegatee(i).Delegatee_ID, objMessage)
      Next

      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationForwardEmailSubject")
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationForwardEmailMessage")


      'Replace the following with actual values

      strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)


      strEmailMessage = strEmailMessage.Replace("<EmailFrom>", rObjEmployee.Email)
      strEmailMessage = strEmailMessage.Replace("<EmailTo>", rObjExitClearance.Forwarded_Email)
      'strEmailMessage = strEmailMessage.Replace("<DateFrom>", GeneralManager.GetDateTimeEntryFormatConfig(DateTime.Now.ToString))
      strEmailMessage = strEmailMessage.Replace("<DateFrom>", IIf(rObjExitClearance.Forwarded_From = "", "", rObjExitClearance.Forwarded_From))
      strEmailMessage = strEmailMessage.Replace("<DateTo>", IIf(rObjExitClearance.Forwarded_Until = "", "", rObjExitClearance.Forwarded_Until))

      GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeExitForwardEmail, rObjEmployee.Employee_ID, rStrEmailPrefix)
      '--- end of Email password to user


    Catch ex As Exception
      Return objMessage
      Throw
    End Try
    Return objMessage
  End Function
#End Region
End Class
