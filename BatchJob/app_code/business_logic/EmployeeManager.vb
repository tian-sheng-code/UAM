Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class EmployeeManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetEmployees(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String, ByVal rStrOrgStructShortName As String, ByVal rStrStatus As String, ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String, ByVal rStrJoinedDateTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployees(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrPseudoID, rStrOrgStructShortName, rStrStatus, rStrReportingTo, rStrHODID, rStrJoinedDateFrom, rStrJoinedDateTo, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeesByPseudoID(ByVal rStrPseudoID As String, ByRef rObjMessage As MessageObject) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeesByPseudoID(GeneralManager.GetCurrentCompanyCode, rStrPseudoID, rObjMessage)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeList(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrOrgStructShortName As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee List for Popup.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeeList(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrOrgStructShortName, rStrEmail, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetSYS_EmployeeHeadStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetSYS_EmployeeHeadStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployee(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployee(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeInformation(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployeeInformation(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeObjectProperty() As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = New Employee()
    objEmployee.Section_ID = "EMPLOYEEHEAD"

    Return objEmployee

  End Function

  Public Shared Function GetEmployeeCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets Employee audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployeeCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      objEmployee.Creation_Date = Format(Convert.ToDateTime(objEmployee.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objEmployee.LastUpdated_Date = Format(Convert.ToDateTime(objEmployee.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateEmployee(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objExistingEmployee As Employee = New Employee()
    Dim objuser As User = Nothing


    Try

      objMessage = New MessageObject()
      'rObjEmployee.Employee_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjEmployee.Employee_Code), rObjEmployee.Employee_Code)
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
      If rObjEmployee.Action = "UPDATE" Then
        objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)
        If objExistingEmployee Is Nothing Then objExistingEmployee = New Employee()
      End If
      Call EmployeeDB.InsertUpdateEmployee(rObjEmployee, objMessage)
      'objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      'If objuser Is Nothing Then
      If rObjEmployee.Action = "UPDATE" And rObjEmployee.Status <> GeneralManager.GetStatusInactive Then
        'SendEmailEmployeeNotification(rObjEmployee)
      End If


      objMessage.ReturnKey = rObjEmployee.Employee_ID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployee(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call EmployeeDB.DeleteEmployee(rObjEmployee, objMessage)


      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetSYS_EmployeeHeadStatusList() As DataSet

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = EmployeeDB.GetSYS_EmployeeHeadStatusList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Return dtsThis

  End Function


  Public Shared Function GetEmployeeEmailByUserGroup(ByVal rStrUserGroupCode As String, ByRef rObjMessage As MessageObject) As String
    Dim strEmail As String = ""
    Try
      rObjMessage = New MessageObject()
      strEmail = EmployeeDB.GetEmployeeEmailByUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupCode, rObjMessage)
      Return strEmail
    Catch ex As Exception
      Return strEmail
      Throw
    End Try

  End Function


  Public Shared Function GetEmployeeHOD_Requester(ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As String
    Dim strHOD As String = ""
    Try
      Dim objEmployee As Employee 
      objEmployee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
      If objEmployee IsNot Nothing Then 
        strHOD = objEmployee.HOD_ID 
      End If
      Return strHOD
    Catch ex As Exception
      Return strHOD
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Delegation)"

  Public Shared Function GetRequesterDelegation(ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = New Employee

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetRequesterDelegation(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetActiveRequesterDelegation(ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetActiveRequesterDelegation(GeneralManager.GetCurrentCompanyCode, rStrRequesterID, rObjMessage)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetRequesterDelegations(ByVal rStrRequesterID As String, ByVal rStrRequesterName As String, ByVal rStrDelegateeName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetRequesterDelegations(GeneralManager.GetCurrentCompanyCode, rStrRequesterID, rStrRequesterName, rStrDelegateeName, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function


  Public Shared Function GetRequesterDelegationCreationLastUpdated(ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets Employee audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetRequesterDelegationCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rObjMessage)
      objEmployee.Creation_Date = Format(Convert.ToDateTime(objEmployee.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objEmployee.LastUpdated_Date = Format(Convert.ToDateTime(objEmployee.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateRequesterDelegation(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()
      Call EmployeeDB.InsertUpdateRequesterDelegation(rObjEmployee, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetDelegateeList(ByVal rStrUserGroupID As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()
    If rStrDepartmentCode = GeneralManager.GetManagementDepartment Then
      rStrDepartmentCode = ""
    End If
    dtsThis = EmployeeDB.GetDelegateeList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrOrgStructCode, rStrDepartmentCode, objMessage)

    Return dtsThis

  End Function

  Public Shared Function SendEmailAddNewDelegation(ByVal rObjEmployee As Employee) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress
    '--- Get the recepient
    Dim objDelegatee As User = Nothing
    objDelegatee = UserManager.GetUser(rObjEmployee.Delegatee_ID, objMessage)
    If objMessage.MsgCode <> "" Then Return objMessage

    strEmailRecepient = objDelegatee.Email
    strEmailCC = ""

    '--- Get the subject
    strEmailSubject = "Delegation (<DelegationType>) on User Access Management"
    '--- Get the content of the Email template.
    strEmailMessage = "Dear <UserName>, <br><br>You have been assigned to to handle the <DelegationType> task for <RequesterName> within below period: <br><br>Period: <FromDate> to  <ToDate><br><br>Please click <a href='<domain>'>here</a> to login.<br><br>Best Regards,<br>Administrator<br><br>This is system generated e-mail.<br>Please do not reply to this e-mail address."

    strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

    'Replace the following with actual values

    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjEmployee.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjEmployee.Requester_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjEmployee.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjEmployee.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    '--- end of Email  to limited admin

    Return objMessage
  End Function

  Public Shared Function SendEmailStopDelegation(ByVal rObjEmployee As Employee) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress
    '--- Get the recepient
    Dim objDelegatee As User = Nothing
    objDelegatee = UserManager.GetUser(rObjEmployee.Delegatee_ID, objMessage)
    If objMessage.MsgCode <> "" Then Return objMessage

    strEmailRecepient = objDelegatee.Email
    strEmailCC = ""

    '--- Get the subject
    strEmailSubject = "Delegation (<DelegationType>) on User Access Management"
    '--- Get the content of the Email template.
    strEmailMessage = "Dear <UserName>, <br><br>Your assignment to to handle the <DelegationType> task for <RequesterName> within below period: <br><br>Period: <FromDate> to  <ToDate><br><br>has been cancelled.<br><br>Best Regards,<br>Administrator<br><br>This is system generated e-mail.<br>Please do not reply to this e-mail address."

    strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

    'Replace the following with actual values

    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjEmployee.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjEmployee.Requester_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjEmployee.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjEmployee.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    '--- end of Email  to limited admin

    Return objMessage
  End Function

  Public Shared Function SendExitReminderEmail(ByVal rIntDaysBefore As Integer) As MessageObject

    '----(ei ei)
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strLimitedAdminEmail As String = ""
    Dim strAllAdminEmail As String = ""
    Dim strItemProviderEmail As String = ""
    Dim strHREmail As String = ""
    Dim i As Integer
    Dim j As Integer
    Dim intDaysBefore As Integer = 0

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    lstEmployee = EmployeeDB.GetEmployeesByPhysicalLastDate(GeneralManager.GetCurrentCompanyCode, rIntDaysBefore, objMessage)
    If lstEmployee.Count = 0 Then Return objMessage


    'LIMITED ADMIN

    '--- Prepare recepient list of LimitedAdmin  
    If strLimitedAdminEmail = "" Then
      strLimitedAdminEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    Else
      strLimitedAdminEmail = strLimitedAdminEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    End If


    '---- ALLMODULES GROUP (UAM ADMINISTRATOR)
    If strAllAdminEmail = "" Then
      strAllAdminEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    Else
      strAllAdminEmail = strAllAdminEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    End If


    '--- Prepare  list of ItemProvider  
    If strItemProviderEmail = "" Then
      strItemProviderEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    Else
      strItemProviderEmail = strItemProviderEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    End If
    If strItemProviderEmail = "" Then
      strItemProviderEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    Else
      strItemProviderEmail = strItemProviderEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    End If
    If strItemProviderEmail = "" Then
      strItemProviderEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    Else
      strItemProviderEmail = strItemProviderEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    End If

    '--- Prepare  list of HR
    If strAllAdminEmail = "" Then
      strHREmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    Else
      strHREmail = strHREmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    End If

    For i = 0 To lstEmployee.Count - 1
      Dim objEmployee As Employee = lstEmployee(i)
      strEmailRecepient = ""
      strEmailCC = ""

      '--- Get the subject
      strEmailSubject = "Reminder of the employee's last day (<Employee_ID> - <Employee_Name>)"
      strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmployee.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmployee.Employee_Name)

      '--- Sending  Supervisor & HOD
      Dim objUserEmail As User
      Dim lstEmail As List(Of Employee)
      '--- Get recipient from User_Head
      objUserEmail = UserManager.GetUser(objEmployee.ReportingTo_ID, objMessage)
      If objUserEmail Is Nothing Then
        '--- if not exists, get it from Employee_Head

        lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.ReportingTo_ID, objMessage, "")
        For j = 0 To lstEmail.Count - 1
          If lstEmail(j).Email.Trim <> "" Then
            If strEmailRecepient = "" Then
              strEmailRecepient = lstEmail(j).Email.Trim
            Else
              strEmailRecepient = strEmailRecepient & ";" & lstEmail(j).Email.Trim
            End If
          End If
        Next
      Else
        If strEmailRecepient = "" Then
          strEmailRecepient = objUserEmail.Email.Trim
        Else
          strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
        End If
      End If

      If objEmployee.ReportingTo_ID <> objEmployee.HOD_ID Then
        '--- Get recipient from User_Head
        objUserEmail = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUserEmail Is Nothing Then
          '--- if not exists, get it from Employee_Head
          lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.HOD_ID, objMessage, "")
          For j = 0 To lstEmail.Count - 1
            If lstEmail(j).Email.Trim <> "" Then
              If strEmailCC = "" Then
                strEmailCC = lstEmail(j).Email.Trim
              Else
                strEmailCC = strEmailCC & ";" & lstEmail(j).Email.Trim
              End If
            End If
          Next
        Else
          If strEmailCC = "" Then
            strEmailCC = objUserEmail.Email.Trim
          Else
            strEmailCC = strEmailCC & ";" & objUserEmail.Email.Trim
          End If
        End If

      End If

      Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(objEmployee.ReportingTo_ID, objMessage)
      For ii = 0 To lstDelegatee.Count - 1
        objUserEmail = UserManager.GetUser(lstDelegatee(ii).Delegatee_ID, objMessage)
        If objUserEmail.Email.Trim <> "" Then
          If strEmailRecepient = "" Then
            strEmailRecepient = objUserEmail.Email.Trim
          Else
            strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
          End If
        End If
      Next


      If strEmailRecepient = "" Then
        strEmailRecepient = strAllAdminEmail & ";" & strLimitedAdminEmail & ";" & strItemProviderEmail
      Else
        strEmailRecepient = strEmailRecepient & ";" & strAllAdminEmail & ";" & strLimitedAdminEmail & ";" & strItemProviderEmail
      End If

      If strEmailCC = "" Then
        strEmailCC = strHREmail
      Else
        strEmailCC = strEmailCC & ";" & strHREmail
      End If

      strEmailMessage = GetEmailMessage(GeneralManager.GetEmailNoForSupervisor, objEmployee, objMessage)
      If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

      '--- Sending email to employee
      strEmailRecepient = objEmployee.Email
      strEmailCC = ""
      strEmailMessage = GetEmailMessage(GeneralManager.GetEmailNoForEmployee, objEmployee, objMessage)
        If strEmailRecepient <> "" Then
          If (GeneralManager.SendEmailWithDeliveryReport(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)) Then
            objEmployee.PhysicalLast_Reminder = GeneralManager.GetYesCode()
          Else
            objEmployee.PhysicalLast_Reminder = GeneralManager.GetNoCode()
          End If

          '---Update PhysicalLast_Reminder with email delivery status
          objEmployee.Action = "UPDATE"
          EmployeeDB.UpdatePhysicalLastReminder(objEmployee, objMessage)
        End If
    Next

    Return objMessage
  End Function

#End Region


#Region "Public Function (Email)"

  Public Shared Function GetEmployeeEmails(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeeEmails(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function InsertEmployeeEmail(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjEmployee.Employee_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjEmployee.Employee_Code), rObjEmployee.Employee_Code)
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call EmployeeDB.InsertEmployeeEmail(rObjEmployee, objMessage)


      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployeeEmails(ByVal rStrEmployeeID As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call EmployeeDB.DeleteEmployeeEmails(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, objMessage)


      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployeeEmail(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call EmployeeDB.DeleteEmployeeEmail(rObjEmployee, objMessage)


      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Private Function (Email Message)"

  Private Shared Function GetEmailMessage(ByVal rIntRecipientType As Integer, ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject) As String
    '----(ei ei)
    Dim strEmailMessage As String = ""
    Dim lstHandoverItemDetail As List(Of HandoverItem)

    If (rIntRecipientType = 1) Then

      '--- Compose email to send to employee
      Dim strSysNo As String = ExitClearanceDB.GetExitClearanceSysNo(GeneralManager.GetCurrentCompanyCode, rObjEmployee.Employee_ID, rObjMessage)
      If strSysNo <> "" Then
        Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = ExitClearanceDetailDB.GetExitClearanceChecklistDetails(GeneralManager.GetCurrentCompanyCode, strSysNo, rObjMessage)

        strEmailMessage = "Dear <Employee_Name>,<br><br>Your last day of service is today <PhysicalLast_Day>. Please prepare necessary loan items to be returned to the following deparments: Immediate Supervisor, IT Department, Corp Sec Department and HR&amp;Admin Department. <br><br>"
        strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<PhysicalLast_Day>", rObjEmployee.PhysicalLast_Date)

        '--------
        lstHandoverItemDetail = HandoverItemManager.GetHandoverItemDetailsByEmployeeID(rObjEmployee.Employee_ID, rObjMessage, "")
        Dim strHandoverItemDetail As String

        strHandoverItemDetail = ""
        If lstHandoverItemDetail.Count > 0 Then
          strHandoverItemDetail = strHandoverItemDetail + "List Of Issued Item <br> <table border='1' width='850px'> <tr> <th>Department</th><th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Issued Date</th></tr>"

          For Each objHandoverItem As HandoverItem In lstHandoverItemDetail
            strHandoverItemDetail = strHandoverItemDetail + "<tr><td><Department></td><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Date></td></tr>"
            strHandoverItemDetail = strHandoverItemDetail.Replace("<Department>", objHandoverItem.ItemProvider_Desc)
            strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Description>", objHandoverItem.Item_Description)
            strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
            strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
            strHandoverItemDetail = strHandoverItemDetail.Replace("<Qty>", objHandoverItem.Quantity)
            strHandoverItemDetail = strHandoverItemDetail.Replace("<Date>", objHandoverItem.Status_Date)
          Next
          strHandoverItemDetail = strHandoverItemDetail + "</table><br><br>"
        End If

        strEmailMessage = strEmailMessage + strHandoverItemDetail
        '------


        '--- Drawing checklist table
        Dim strPreviousDepartmentCode As String = "a"
        Dim strCurrentDepartmentCode As String = ""
        Dim blnSameDepartment As Boolean = False
        Dim intRowSpan As Integer = 1

        strEmailMessage = strEmailMessage & "<table border='1' cellpadding='4' cellspacing='0' width='850px'><tr><th style='width:'40%''>Department</th><th style='width:'60%''>Check List</th></tr>"
        For j = 1 To lstExitClearanceDetail.Count - 1
          Dim objExitClearanceDetail As ExitClearanceDetail = lstExitClearanceDetail(j)

          strCurrentDepartmentCode = objExitClearanceDetail.ExitClearanceCheckList_HandlerCode
          blnSameDepartment = strCurrentDepartmentCode.Equals(strPreviousDepartmentCode, StringComparison.CurrentCultureIgnoreCase)
          If blnSameDepartment Then
            strEmailMessage = strEmailMessage & "<tr><Empty_td><td><input id='<Checkbox_ID>' type='checkbox' />&nbsp;<CheckList_Desc></td></tr>"
            intRowSpan = intRowSpan + 1
          Else
            strEmailMessage = strEmailMessage.Replace("<rowspan>", intRowSpan)
            If (intRowSpan > 1) Then strEmailMessage = strEmailMessage.Replace("<Empty_td>", "")
            intRowSpan = 1
            strEmailMessage = strEmailMessage & "<tr><td rowspan='<rowspan>'><Department></td><td><input id='<Checkbox_ID>' type='checkbox' />&nbsp;<CheckList_Desc></td></tr>"
          End If

          '---finialize setting for last item
          If (j = lstExitClearanceDetail.Count - 1) Then
            strEmailMessage = strEmailMessage.Replace("<rowspan>", intRowSpan)
            If (intRowSpan > 1) Then strEmailMessage = strEmailMessage.Replace("<Empty_td>", "")
          End If

          'Replace the following with actual values
          strEmailMessage = strEmailMessage.Replace("<Department>", objExitClearanceDetail.ExitClearanceCheckList_HandlerDesc)
          strEmailMessage = strEmailMessage.Replace("<Checkbox_ID>", "Checkbox_" & j)
          strEmailMessage = strEmailMessage.Replace("<CheckList_Desc>", objExitClearanceDetail.ExitClearanceCheckList_Desc)

          strPreviousDepartmentCode = strCurrentDepartmentCode
        Next
        strEmailMessage = strEmailMessage & "</table>"

        strEmailMessage = strEmailMessage & "<br><br> <B>*please print this email*</B>"

      End If
    Else

      '--- Compose email to send to ItemProvider & Supervisor.
      strEmailMessage = "Dear All,<br><br>Last day of service of <Employee_Name> will be on <PhysicalLast_Day>. Please perform UAM exit clearance and ensure all lent items have been returned."

      'Replace the following with actual values
      strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjEmployee.Employee_Name)
      strEmailMessage = strEmailMessage.Replace("<PhysicalLast_Day>", rObjEmployee.PhysicalLast_Date)

      '--------
      lstHandoverItemDetail = HandoverItemManager.GetHandoverItemDetailsByEmployeeID(rObjEmployee.Employee_ID, rObjMessage, "")
      Dim strHandoverItemDetail As String

      strHandoverItemDetail = ""
      If lstHandoverItemDetail.Count > 0 Then
        strHandoverItemDetail = strHandoverItemDetail + "<br><br>List Of Issued Item <br> <table border='1' width='850px'> <tr> <th>Department</th><th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Issued Date</th></tr>"

        For Each objHandoverItem As HandoverItem In lstHandoverItemDetail
          strHandoverItemDetail = strHandoverItemDetail + "<tr><td><Department></td><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Date></td></tr>"
          strHandoverItemDetail = strHandoverItemDetail.Replace("<Department>", objHandoverItem.ItemProvider_Desc)
          strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Description>", objHandoverItem.Item_Description)
          strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
          strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
          strHandoverItemDetail = strHandoverItemDetail.Replace("<Qty>", objHandoverItem.Quantity)
          strHandoverItemDetail = strHandoverItemDetail.Replace("<Date>", objHandoverItem.Status_Date)
        Next
        strHandoverItemDetail = strHandoverItemDetail + "</table>"
      End If

      strEmailMessage = strEmailMessage + strHandoverItemDetail
      '------
      strEmailMessage = strEmailMessage & "<br><br>Please click <a href='<domain>'>here</a> "

      strEmailMessage = strEmailMessage.Replace("<domain>", GeneralManager.GetSystemPath() & "ExitClearanceBrowse.aspx")
    End If

    strEmailMessage = strEmailMessage & "<br><br> This is system generated e-mail.<br>Please do not reply to this e-mail address."

    Return strEmailMessage
  End Function

#End Region

End Class
