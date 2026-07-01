Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class EmployeeTransferHistoryManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetEmployeeTransferHistoryObjectProperty() As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = New Employee()
    objEmployee.Section_ID = "EMPLOYEETRANSFERHISTORY"

    Return objEmployee

  End Function

  Public Shared Function GetEmployeeTransferHistoryPendingStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As EmployeeTransferHistory

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee Transfer History record.                        ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployeeTransferHistory = EmployeeTransferHistoryDB.GetEmployeeTransferHistoryPendingStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objEmployeeTransferHistory

    Catch ex As Exception
      Return objEmployeeTransferHistory
      Throw
    End Try

  End Function
  Public Shared Function GetEmployeeTransferHistoryAll(ByVal rStrCompanyCode As String, ByVal rIntDaysBefore As Integer, ByRef rObjMessage As MessageObject) As List(Of EmployeeTransferHistory)

    '-----------------------------------------------------------------------------------------
    '---  1. This section get Transfer Histories 1 day before commencement.                    ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployeeTransferHistory As List(Of EmployeeTransferHistory) = Nothing

    Try

      rObjMessage = New MessageObject()
      lstEmployeeTransferHistory = EmployeeTransferHistoryDB.GetEmployeeTransferHistoryAll(GeneralManager.GetCurrentCompanyCode, rIntDaysBefore, rObjMessage)
    Catch ex As Exception
      Throw
    End Try
    Return lstEmployeeTransferHistory
  End Function
  Public Shared Function ExecuteTransferDepartment(ByVal rIntDaysBefore As Integer) As MessageObject

    '-------------------------------------------------------------------------------------------------------------------------
    '---  1. This section executes the transfer department scheduler where the commencement day is before rIntDaysBefore.  ---
    '-------------------------------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objEmployee As Employee = Nothing
    Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing
    Dim objSystemAccess As SystemAccess = New SystemAccess()
    Dim objPendingSystemAccess As SystemAccess = New SystemAccess()

    Dim lstEmployeeTransferHistory As List(Of EmployeeTransferHistory) = Nothing
    Dim lstCurrentSystemAccessS As List(Of SystemAccess) = Nothing
    Dim lstDefaultSystems As List(Of String) = Nothing

    Dim blnSuccess As Boolean = True
    Dim i, j, k, m As Integer
    Dim intUpdateFail As Integer = 0

    Dim strEffectiveDate As String
    Dim strEffectiveTime As String

    Dim objTelpExt As TelephoneNumber = New TelephoneNumber()

    Try

      objMessage = New MessageObject()

      '--- Getting the employee list who affected to transfer 
      lstEmployeeTransferHistory = EmployeeTransferHistoryDB.GetEmployeeTransferHistoryAll(GeneralManager.GetCurrentCompanyCode, rIntDaysBefore, objMessage)
      For i = 0 To lstEmployeeTransferHistory.Count - 1

        '--- Create the transfer history object
        objEmployeeTransferHistory = lstEmployeeTransferHistory(i)
        '--- Create the employee object
        objEmployee = EmployeeManager.GetEmployee(objEmployeeTransferHistory.Employee_ID, objMessage)
        lstDefaultSystems = SystemAccessManager.GetDefaultSystemsByDepartment(objEmployee.OrgStruct_Code, objEmployeeTransferHistory.Department_Code, objMessage, "")


        '-- 1. Delete pending user request & approval if the system is not in default group
        Dim lstUserTemp As List(Of SystemAccess) = SystemAccessManager.GetSystemUsers("E", "", "", objEmployee.Employee_ID, "", "", GeneralManager.GetTemporaryTable, objMessage, "")
        For k = 0 To lstUserTemp.Count - 1
          objPendingSystemAccess = lstUserTemp(k)
          'Fransisca 17-06-2004 remove all system access right except for RCS 
          'If (Not lstDefaultSystems.Contains(objPendingSystemAccess.System_Code)) Then
          '--- 2.1 Delete any pending user request 

          strEffectiveDate = DateTime.Now.Date.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
          strEffectiveTime = DateTime.Now.ToString(GeneralManager.GetTimeEntryFormatConfig)
          objMessage = SystemAccessManager.UpdateSystemAccess(objPendingSystemAccess, strEffectiveDate, strEffectiveTime)
          If (objMessage.MsgCode <> "") Then
            SendSystemAccessFailEmail(objPendingSystemAccess, objEmployeeTransferHistory)
          End If

          '--- 2.2 Delete any approval request
          objMessage = ApprovalManager.DeleteApproval(objPendingSystemAccess.System_Code, objPendingSystemAccess.User_ID_Value)
          'End If
        Next


        '--- 2. Get System Access List & remove list to compare, changed Status to 'D(Deactivation)' 
        lstCurrentSystemAccessS = SystemAccessManager.GetSystemAccessS(objEmployee.Employee_ID, objMessage, "")
        For j = 0 To lstCurrentSystemAccessS.Count - 1
          objSystemAccess = lstCurrentSystemAccessS(j)

          'Fransisca 17-06-2004 remove all system access right except for RCS 
          'If (Not lstDefaultSystems.Contains(objSystemAccess.System_Code)) Then

          objSystemAccess.Action = "UPDATE"
          strEffectiveDate = DateTime.Now.Date.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
          strEffectiveTime = DateTime.Now.ToString(GeneralManager.GetTimeEntryFormatConfig)
          objMessage = SystemAccessManager.UpdateSystemAccess(objSystemAccess, strEffectiveDate, strEffectiveTime)

          If (objMessage.MsgCode <> "") Then
            Console.WriteLine("Error while disabling system access  of " + objSystemAccess.System_Description)
            intUpdateFail = intUpdateFail + 1
            SendSystemAccessFailEmail(objSystemAccess, objEmployeeTransferHistory)
          End If
          'End If
        Next




        '--- 3. Delete request item (status P(Pending), R(Rejected) V(Review) "
        Dim lstRequestItem As List(Of RequestItem) = RequestItemManager.GetRequestItems(objEmployee.Employee_ID, "", "", "", "", "", "", "", "", "", "", "", False, "", objMessage)
        For m = 0 To lstRequestItem.Count - 1
          If lstRequestItem(m).Status = GeneralManager.GetRequestItemStatusDraft Or lstRequestItem(m).Status = GeneralManager.GetRequestItemStatusPending Or lstRequestItem(m).Status = GeneralManager.GetRequestItemStatusRejected Then
            lstRequestItem(m).Status = GeneralManager.GetRequestItemStatusInactive

            objMessage = RequestItemManager.UpdateRequestStatus(lstRequestItem(m))
            If (objMessage.MsgCode <> "") Then
              SendItemRequestFailEmail(lstRequestItem(m), objEmployeeTransferHistory)
            End If

            objMessage = ApprovalManager.DeleteApprovalItems(lstRequestItem(m).Request_SysNo)
          End If
        Next

        '--- 4. Insert Requst Item to Revoke Businness App & Share folder
        lstRequestItem = Nothing
        lstRequestItem = RequestItemManager.GetRequestItemDetailsByItemCategory(objEmployee.Employee_ID, objMessage, "")
        Dim objRequesItem As RequestItem = New RequestItem()
        Dim objRequesItemRemarks As RequestItem = New RequestItem()
        Dim strRequestSysNo As String = ""

        If lstRequestItem.Count > 0 Then
          objRequesItem.Action = "INSERT" 
          objRequesItem.Company_Code = GeneralManager.GetCurrentCompanyCode
          objRequesItem.Request_By = GeneralManager.GetSystemDesc
          objRequesItem.Employee_ID = objEmployee.Employee_ID
          objRequesItem.Status = GeneralManager.GetRequestItemStatusFulfilled
          objRequesItem.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) 
          objRequesItem.Created_By = GeneralManager.GetSystemDesc
          objRequesItem.LastUpdated_By = GeneralManager.GetSystemDesc
          objMessage = RequestItemManager.InsertUpdateRequestItem(objRequesItem)
          strRequestSysNo = objMessage.ReturnKey


          For Each objRequesItemDetail As RequestItem In lstRequestItem
            objRequesItemDetail.Action = "INSERT"
            objRequesItemDetail.Request_SysNo = strRequestSysNo
            RequestItemManager.InsertUpdateRequestItemDetail(objRequesItemDetail)
          Next

          objRequesItemRemarks.Request_SysNo = strRequestSysNo
          objRequesItemRemarks.Action = "INSERT"
          objRequesItemRemarks.Provider_Code = GeneralManager.GetItemProviderITCode
          objRequesItemRemarks.Remark = "This item request is auto approved - Transfer of Department"
          objRequesItemRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
          objRequesItemRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
          objRequesItemRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
          RequestItemManager.InsertUpdateRequestItemRemark(objRequesItemRemarks)


          objRequesItemRemarks.Request_SysNo = strRequestSysNo
          objRequesItemRemarks.Action = "INSERT"
          objRequesItemRemarks.Provider_Code = GeneralManager.GetItemProviderHRCode
          objRequesItemRemarks.Remark = "This item request is auto approved - Transfer of Department"
          objRequesItemRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
          objRequesItemRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
          objRequesItemRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
          RequestItemManager.InsertUpdateRequestItemRemark(objRequesItemRemarks)


          objRequesItemRemarks.Request_SysNo = strRequestSysNo
          objRequesItemRemarks.Action = "INSERT"
          objRequesItemRemarks.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode
          objRequesItemRemarks.Remark = "This item request is auto approved - Transfer of Department"
          objRequesItemRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
          objRequesItemRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
          objRequesItemRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
          RequestItemManager.InsertUpdateRequestItemRemark(objRequesItemRemarks)
        End If



        '--- 5. send email to Item Provider
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim objMaster As Master 
        Dim strSystemPath As String = ""

        If strRequestSysNo <> "" Then

          objRequesItem = RequestItemManager.GetRequestItem(strRequestSysNo, objMessage)

          strEmailFrom = GeneralManager.GetEmailAddress
          '--- Get the recepient
          strEmailRecepient = ""
          strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
          
      

          '--- Get the subject
          strEmailSubject = My.Resources.Message_EmailItemRequestItemProviderSubject
          '--- Get the content of the Email template.
          strEmailMessage = "Dear <ItemProviderType>, <br><br>Below item request is already approved and may need your follow up<br><br>Request Information<br>Employee ID: <UserID><br>Employee Name: <UserName><br>Request Form: <RequestRefNo><br><br>Please click <a href='<domain>'>here</a> to view the item request.<br><ApproverInfo><br><br><br>Best Regards,<br>Administrator<br><br>This is system generated e-mail.<br>Please do not reply to this e-mail address."

          objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderITCode, "SYSITEMPROVIDER", objMessage)
          'Replace the following with actual values

          strSystemPath = GeneralManager.GetExeConfiguration("SYSTEM_PATH") & "RequestItemEntry.aspx?id=" & objRequesItem.Request_SysNo & "&eid=" & objEmployee.Employee_ID

          strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<Requester>", GeneralManager.GetSystemDesc)
          strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
          strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployee.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objRequesItem.Request_RefNo)
          strEmailMessage = strEmailMessage.Replace("<domain>", strSystemPath)
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", "This item request is auto approved - Transfer of Department")

          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)

        End If

        '--- 6. Update employee with new department info
        'If (intUpdateFail = 0) Then

        If objEmployee.Ext_Number <> objEmployeeTransferHistory.Ext_Number Then
          If objEmployee.Ext_Number IsNot Nothing And objEmployee.Ext_Number <> "" Then
            objTelpExt.Ext_No = objEmployee.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
          End If
          If objEmployeeTransferHistory.Ext_Number IsNot Nothing And objEmployeeTransferHistory.Ext_Number <> "" Then
            objTelpExt.Ext_No = objEmployeeTransferHistory.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
          End If
        End If


        objEmployee.Action = "UPDATE"
        objEmployee.Department_Code = objEmployeeTransferHistory.Department_Code
        objEmployee.ReportingTo_ID = objEmployeeTransferHistory.ReportingTo_ID
        objEmployee.HOD_ID = objEmployeeTransferHistory.HOD_ID
        objEmployee.Designation = objEmployeeTransferHistory.Designation
        objEmployee.PositionType_Code = objEmployeeTransferHistory.PositionType_Code
        objEmployee.Ext_Number = objEmployeeTransferHistory.Ext_Number
        objEmployee.DID_Number = objEmployeeTransferHistory.DID_Number
        objEmployee.Location = objEmployeeTransferHistory.Location
        objEmployee.Status = GeneralManager.GetStatusActive
        objMessage = EmployeeManager.InsertUpdateEmployee(objEmployee)



        '--- 7. Update the status in TransferHistory
        If (objMessage.MsgCode = "") Then
          objEmployeeTransferHistory.Status = GeneralManager.GetStatusActive
          objEmployeeTransferHistory.Action = "UPDATE"
          objMessage = EmployeeTransferHistoryManager.InsertUpdateEmployeeTransferHistory(objEmployeeTransferHistory)
        End If
        'Else
        'Console.WriteLine("Error in updating Employee Transfer Hisotry for " + objEmployee.Employee_Name)
        'End If
      Next
    Catch ex As Exception
      Throw
    End Try

    Return objMessage
  End Function
  Public Shared Function InsertUpdateEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs insert/update employee transfer history.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try
      rObjEmployeeTransferHistory.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployeeTransferHistory.LastUpdated_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()
      Call EmployeeTransferHistoryDB.InsertUpdateEmployeeTransferHistory(rObjEmployeeTransferHistory, objMessage)


      objMessage.ReturnKey = rObjEmployeeTransferHistory.Employee_ID
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete employee transfer history.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try
      objMessage = New MessageObject()
      Call EmployeeTransferHistoryDB.DeleteEmployeeTransferHistory(rObjEmployeeTransferHistory, objMessage)

    
      objMessage.ReturnKey = rObjEmployeeTransferHistory.Employee_ID
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SendEmailTransferDepartmentNotification(ByVal rObjEmployeeTransfer As EmployeeTransferHistory, ByVal rObjEmployee As Employee) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim i As Integer

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    Dim strEmailNotification As String = GeneralManager.GetYesCode
    Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rObjEmployee.OrgStruct_Code, objMessage)
    If objOrgStruct IsNot Nothing Then
      strEmailNotification = objOrgStruct.Email_Notification
    End If
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = "Notification Transfer of Department <EmployeeID>"
    '--- Get the content of the Email template.
    strEmailMessage = "<TransactionType>Employee <EmployeeID> - <EmployeeName> will be transferred from <EmployeeOldDepartment> to <EmployeeNewDepartment>. <br><br><u>Detail Information</u><br>Commencement Date: <EmployeeCommencementDate><br>Department: <EmployeeNewDepartment><br>Position Type: <EmployeeNewPositionType><br>Position: <EmployeeNewDesignation><br>Reporting To: <EmployeeNewReportingTo><br>HOD: <EmployeeNewHOD><br>Ext: <EmployeeNewExt><br>Floor: <EmployeeNewFloor><br><br>Please click <a href='<domain>'>here</a> to login if any follow up required.<br><br>Best Regards,<br><CurrentUserID><br><br>This is system generated e-mail.<br>Please do not reply to this e-mail address."

    '--- Get the recepient 

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    End If

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    End If

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    End If

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    End If  

    '-- Current Supervisor and HOD 
    If rObjEmployee.ReportingTo_ID <> "" Then
      Dim objUserEmail As User
      Dim lstEmail As List(Of Employee)

      lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.ReportingTo_ID, objMessage, "")
      For i = 0 To lstEmail.Count - 1
        If lstEmail(i).Email.Trim <> "" Then
          If strEmailCC = "" Then
            strEmailCC = lstEmail(i).Email.Trim
          Else
            strEmailCC = strEmailCC & ";" & lstEmail(i).Email.Trim
          End If
        End If
      Next
      If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
        lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.HOD_ID, objMessage, "")
        For i = 0 To lstEmail.Count - 1
          If lstEmail(i).Email.Trim <> "" Then
            If strEmailCC = "" Then
              strEmailCC = lstEmail(i).Email.Trim
            Else
              strEmailCC = strEmailCC & ";" & lstEmail(i).Email.Trim
            End If
          End If
        Next
      End If

      Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
      For i = 0 To lstDelegatee.Count - 1
        objUserEmail = UserManager.GetUser(lstDelegatee(i).Delegatee_ID, objMessage)
        If objUserEmail.Email.Trim <> "" Then
          If strEmailCC = "" Then
            strEmailCC = objUserEmail.Email.Trim
          Else
            strEmailCC = strEmailCC & ";" & objUserEmail.Email.Trim
          End If
        End If
      Next
    End If

    '-- New Supervisor and HOD 
    If rObjEmployeeTransfer.ReportingTo_ID <> "" Then
      Dim objUserEmail As User
      Dim lstEmail As List(Of Employee)

      lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployeeTransfer.ReportingTo_ID, objMessage, "")
      For i = 0 To lstEmail.Count - 1
        If lstEmail(i).Email.Trim <> "" Then
          If strEmailRecepient = "" Then
            strEmailRecepient = lstEmail(i).Email.Trim
          Else
            strEmailRecepient = strEmailRecepient & ";" & lstEmail(i).Email.Trim
          End If
        End If
      Next

      If rObjEmployeeTransfer.ReportingTo_ID <> rObjEmployeeTransfer.HOD_ID Then
        lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployeeTransfer.HOD_ID, objMessage, "")
        For i = 0 To lstEmail.Count - 1
          If lstEmail(i).Email.Trim <> "" Then
            If strEmailRecepient = "" Then
              strEmailRecepient = lstEmail(i).Email.Trim
            Else
              strEmailRecepient = strEmailRecepient & ";" & lstEmail(i).Email.Trim
            End If
          End If
        Next
      End If

      Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployeeTransfer.ReportingTo_ID, objMessage)
      For i = 0 To lstDelegatee.Count - 1
        objUserEmail = UserManager.GetUser(lstDelegatee(i).Delegatee_ID, objMessage)
        If objUserEmail.Email.Trim <> "" Then
          If strEmailRecepient = "" Then
            strEmailRecepient = objUserEmail.Email.Trim
          Else
            strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
          End If
        End If
      Next
    End If

    'cc to user
    objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    If objCurrentUser.Email.Trim <> "" Then
      If strEmailCC = "" Then
        strEmailCC = objCurrentUser.Email.Trim
      Else
        strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
      End If
    End If

    strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    If rObjEmployeeTransfer.Action = "INSERT" Then
      strEmailMessage = strEmailMessage.Replace("<TransactionType>", "There is a New Transfer of Department Information. <br/>")
    ElseIf rObjEmployeeTransfer.Action = "UPDATE" Then
      strEmailMessage = strEmailMessage.Replace("<TransactionType>", "There is an Update Transfer of Department Information. <br/>")
    Else
      strEmailMessage = strEmailMessage.Replace("<TransactionType>", "The below Transfer of Department Information has been deleted. <br/>")
    End If

    strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
    strEmailMessage = strEmailMessage.Replace("<EmployeeCommencementDate>", rObjEmployeeTransfer.Commencement_Date)
    strEmailMessage = strEmailMessage.Replace("<CompanyName>", rObjEmployee.OrgStruct_Short_Name)
    strEmailMessage = strEmailMessage.Replace("<EmployeeOldDepartment>", rObjEmployee.Department_Desc)
    strEmailMessage = strEmailMessage.Replace("<EmployeeNewDepartment>", rObjEmployeeTransfer.Department_Desc)
    strEmailMessage = strEmailMessage.Replace("<EmployeeNewPositionType>", rObjEmployeeTransfer.PositionType_Desc)
    strEmailMessage = strEmailMessage.Replace("<EmployeeNewDesignation>", rObjEmployeeTransfer.Designation)

    strEmailMessage = strEmailMessage.Replace("<EmployeeNewExt>", rObjEmployeeTransfer.Ext_Number)
    strEmailMessage = strEmailMessage.Replace("<EmployeeNewReportingTo>", rObjEmployeeTransfer.ReportingTo_Name)
    strEmailMessage = strEmailMessage.Replace("<EmployeeNewHOD>", rObjEmployeeTransfer.HOD_Name)
    strEmailMessage = strEmailMessage.Replace("<EmployeeNewFloor>", rObjEmployeeTransfer.Location)
    strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)

    Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(rObjEmployee.Employee_ID, objMessage, "")
    Dim strEmployeeEmail As String = String.Empty
    For i = 0 To lstEmployeeEmail.Count - 1
      If strEmployeeEmail = "" Then
        strEmployeeEmail = lstEmployeeEmail(i).Email
      Else
        strEmployeeEmail = strEmployeeEmail & "; " & lstEmployeeEmail(i).Email
      End If
    Next

    If strEmployeeEmail <> "" Then
      If strEmailCC = "" Then
        strEmailCC = strEmployeeEmail
      Else
        strEmailCC = strEmailCC & ";" & strEmployeeEmail.Trim
      End If
    End If

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    'Notify the staff
    If rObjEmployeeTransfer.Action <> "DELETE" Then
      strEmailRecepient = ""
      strEmailCC = ""
      If strEmployeeEmail <> "" Then
        If strEmailRecepient = "" Then
          strEmailRecepient = strEmployeeEmail
        Else
          strEmailRecepient = strEmailRecepient & ";" & strEmployeeEmail.Trim
        End If
      End If

      '--- Get the content of the Email template.
      strEmailMessage = "Please Please prepare not-in-use loan items to be returned to the following deparments: Immediate Supervisor, IT Department, Corp Sec Department and HR&amp;Admin Department by <EmployeeCommencementDate>.<br>Best Regards,<br><CurrentUserID><br><br>This is system generated e-mail.<br>Please do not reply to this e-mail address."
      strEmailMessage = strEmailMessage.Replace("<EmployeeCommencementDate>", rObjEmployeeTransfer.Commencement_Date)
      strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)

      If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
    End If
    '--- end of Email 

    Return objMessage
  End Function
  Public Shared Function SendSystemAccessFailEmail(ByVal rObjSystemAccess As SystemAccess, ByVal rObjTransferHistory As EmployeeTransferHistory) As MessageObject

    '----(ei ei)
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim i As Integer

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Prepare recepient list of LimitedAdmin  
    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    End If


    '--- Get the subject
    strEmailSubject = "Updating the access of <system_description> has failed"
    strEmailSubject = strEmailSubject.Replace("<system_description>", rObjSystemAccess.System_Description)

    '--- Get the content      
    Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemAccess.Employee_ID, objMessage)
    strEmailMessage = ""
    strEmailMessage = "Updating system access has failed when the employee was transfered to new department. Please see details below.<br><br>"
    strEmailMessage = strEmailMessage & "System Info <br><br>System Code: <system_code><br>System Description: <system_description><br>Organization Description: <orgstruct_desc><br>Company Name:<company_name><br><br>"
    strEmailMessage = strEmailMessage & "Employee Info<br><br>Employee ID:<emp_id><br>Employee Name:<emp_name><br>Department:<emp_dept_desc><br>Designation:<emp_designation><br><br>Transfer Department:<transfer_dept><br>Transfer Designation:<transfer_designation><br>"
    strEmailMessage = strEmailMessage & "<br><br> This is system generated e-mail.<br>Please do not reply to this e-mail address."
    strEmailMessage = strEmailMessage.Replace("<system_code>", rObjSystemAccess.System_Code)
    strEmailMessage = strEmailMessage.Replace("<system_description>", rObjSystemAccess.System_Description)
    strEmailMessage = strEmailMessage.Replace("<orgstruct_desc>", rObjSystemAccess.OrgStruct_Desc)
    strEmailMessage = strEmailMessage.Replace("<company_name>", rObjSystemAccess.System_CompanyName)
    strEmailMessage = strEmailMessage.Replace("<emp_id>", objEmployee.Employee_ID)
    strEmailMessage = strEmailMessage.Replace("<emp_name>", objEmployee.Employee_Name)
    strEmailMessage = strEmailMessage.Replace("<emp_dept_desc>", objEmployee.Department_Desc)
    strEmailMessage = strEmailMessage.Replace("<emp_designation>", objEmployee.Designation)
    strEmailMessage = strEmailMessage.Replace("<transfer_dept>", rObjTransferHistory.Department_Desc)
    strEmailMessage = strEmailMessage.Replace("<transfer_designation>", rObjTransferHistory.Designation)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    Return objMessage
  End Function

  Public Shared Function SendItemRequestFailEmail(ByVal rObjRequestItem As RequestItem, ByVal rObjTransferHistory As EmployeeTransferHistory) As MessageObject

    '----(ei ei)
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim i As Integer

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress
     
    '--- Prepare recepient list of LimitedAdmin  
    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    End If


    '--- Get the subject
    strEmailSubject = "Update the item request <ref_no> has failed"
    strEmailSubject = strEmailSubject.Replace("<ref_no>", rObjRequestItem.Request_RefNo)

    '--- Get the content      
    Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjTransferHistory.Employee_ID, objMessage)
    strEmailMessage = ""
    strEmailMessage = "Removing the item request has failed when the employee was transfered to new department. Please see details below.<br><br>"
    strEmailMessage = strEmailMessage & "Request Item Info <br><br>Request Ref. No: <ref_no><br>Employee Name: <emp_name><br>IT Status: <it_status><br>Admin Status: <admin_status><br>Cop.Sec. Status: <corpsec_status><br>Form Status: <form_status><br><br>"
    strEmailMessage = strEmailMessage & "Employee Info<br><br>Employee ID:<emp_id><br>Employee Name:<emp_name><br>Department:<emp_dept_desc><br>Designation:<emp_designation><br><br>Transfer Department:<transfer_dept><br>Transfer Designation:<transfer_designation><br>"
    strEmailMessage = strEmailMessage & "<br><br> This is system generated e-mail.<br>Please do not reply to this e-mail address."
    strEmailMessage = strEmailMessage.Replace("<ref_no>", rObjRequestItem.Request_RefNo)
    strEmailMessage = strEmailMessage.Replace("<it_status>", rObjRequestItem.IT_Status_Desc)
    strEmailMessage = strEmailMessage.Replace("<admin_status>", rObjRequestItem.Admin_Status_Desc)
    strEmailMessage = strEmailMessage.Replace("<corpsec_status>", rObjRequestItem.CorpSec_Status_Desc)
    strEmailMessage = strEmailMessage.Replace("<emp_id>", objEmployee.Employee_ID)
    strEmailMessage = strEmailMessage.Replace("<emp_name>", objEmployee.Employee_Name)
    strEmailMessage = strEmailMessage.Replace("<emp_dept_desc>", objEmployee.Department_Desc)
    strEmailMessage = strEmailMessage.Replace("<emp_designation>", objEmployee.Designation)
    strEmailMessage = strEmailMessage.Replace("<transfer_dept>", rObjTransferHistory.Department_Desc)
    strEmailMessage = strEmailMessage.Replace("<transfer_designation>", rObjTransferHistory.Designation)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    Return objMessage
  End Function

#End Region

End Class
