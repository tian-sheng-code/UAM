Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Linq
Imports System.Net
Imports System.IO
Imports System.Text
Imports Newtonsoft.Json

Public Class RequestItemManager

#Region "Constructors"

    Private Sub New()
    End Sub

#End Region

#Region "Public Functions (Request Item Head)"

    Public Shared Function GetAutoRequestItemID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

        Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

    End Function

    Public Shared Function GetRequestItem(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As RequestItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item record.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objRequestItem As RequestItem = Nothing
        Try

            rObjMessage = New MessageObject()

            objRequestItem = RequestItemDB.GetRequestItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)

            Return objRequestItem

        Catch ex As SqlException
            Return objRequestItem
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItems(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                            ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String,
                                            ByVal rStrReportingToID As String, ByVal rStrReportingToName As String,
                                            ByVal rStrHODID As String, ByVal rStrHODName As String,
                                            ByVal rStrRequestRefNo As String, ByVal rStrStatusDesc As String,
                                            ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                            ByVal rBlnNewEmployee As Boolean, ByVal rStrSort As String, ByRef rObjMessage As MessageObject,
                                            Optional ByVal rBlnShowAll As Boolean = False) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Records                             ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Try

            rObjMessage = New MessageObject()

            lstRequestItems = RequestItemDB.GetRequestItems(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrCompanyName, rStrDepartmentName, rStrReportingToID, rStrReportingToName, rStrHODID, rStrHODName, rStrRequestRefNo, rStrStatusDesc, rStrDateFrom, rStrDateTo, rBlnNewEmployee, rStrSort, rObjMessage, rBlnShowAll)


            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItemList(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                              ByVal rStrRequestRefNo As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                              ByVal rStrItemDetailStatus As String, ByVal rStrUserID As String,
                                              ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Item List for Popup.                               ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Try

            rObjMessage = New MessageObject()

            lstRequestItems = RequestItemDB.GetRequestItemList(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrRequestRefNo, rStrDateFrom, rStrDateTo, rStrItemDetailStatus, rStrUserID, rStrSort, rObjMessage)

            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateRequestItem(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Try

            objMessage = New MessageObject()
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID

            If rObjRequestItem.Action = "INSERT" Then
                rObjRequestItem.Created_By = GeneralManager.GetCurrentUserID
                rObjRequestItem.Request_By = GeneralManager.GetCurrentUserID
                Dim objEmployeeOnBehalf As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)
                If objEmployeeOnBehalf IsNot Nothing Then
                    If GeneralManager.GetCurrentUserID <> objEmployeeOnBehalf.ReportingTo_ID And GeneralManager.GetCurrentUserID <> objEmployeeOnBehalf.HOD_ID And GeneralManager.GetCurrentUserID <> rObjRequestItem.Employee_ID Then
                        'Dim objUserRequester As User = UserManager.GetUserGroup(rObjRequestItem.Employee_ID, GeneralManager.GetGroupRequester, objMessage)
                        'Dim lstSubordinate As List(Of Employee) = EmployeeManager.GetEmployees("", "", "", "", "", rObjRequestItem.Employee_ID, "", "", "", objMessage, "")
                        'If (objEmployeeOnBehalf.PositionType_Code = GeneralManager.GetPositionSupervisor Or lstSubordinate.Count > 1) And objUserRequester IsNot Nothing Then
                        '  rObjRequestItem.Request_By = rObjRequestItem.Employee_ID
                        'Else
                        '  rObjRequestItem.Request_By = objEmployeeOnBehalf.ReportingTo_ID
                        'End If
                        rObjRequestItem.Request_By = rObjRequestItem.Employee_ID
                        If GeneralManager.GetCurrentUserID <> "Admin" Then rObjRequestItem.OnBehalf_By = GeneralManager.GetCurrentUserID
                    End If
                End If
            Else
                '---Verify Requester
                VerifyUpdateRequester(rObjRequestItem)
            End If

            Call RequestItemDB.InsertUpdateRequestItem(rObjRequestItem, objMessage)
            '--- release lock
            If (rObjRequestItem.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjRequestItem.Company_Code
                objLocking.Section_ID = rObjRequestItem.Section_ID
                objLocking.Record_ID = rObjRequestItem.Request_SysNo
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            End If
            '--- end of releasing lock

            If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or
              rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Or
              rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or
              rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then

                Dim objMessageAction As MessageObject = Nothing
                Dim objApprovalAction As Approval = New Approval
                objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
                objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
                objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
                objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit 'Resources.Caption.RequestorSubmit 
                If rObjRequestItem.Previous_Status = "" Then rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusNew
                objApprovalAction.Previous_Status = rObjRequestItem.Previous_Status
                objApprovalAction.Next_Status = rObjRequestItem.Request_Status
                objApprovalAction.Action_Remarks = rObjRequestItem.Remark
                objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

            ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Then
                Dim objMessageAction As MessageObject = Nothing
                Dim objApprovalAction As Approval = New Approval
                objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
                objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
                objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
                objApprovalAction.Action_Description = GeneralManager.GetRequestorSave 'Resources.Caption.RequestorSave 
                If rObjRequestItem.Previous_Status = "" Then rObjRequestItem.Previous_Status = ""
                objApprovalAction.Previous_Status = rObjRequestItem.Previous_Status
                objApprovalAction.Next_Status = GeneralManager.GetRequestStatusNew
                objApprovalAction.Action_Remarks = rObjRequestItem.Remark
                objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

            End If

            objMessage.ReturnKey = rObjRequestItem.Request_SysNo


            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    'Public Shared Function UpdateRequestStatus(ByVal rObjRequestItem As RequestItem) As MessageObject

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section performs Request updating.                              ---
    '  '-----------------------------------------------------------------------------------------

    '  Dim objLocking As Locking = Nothing
    '  Dim objMessage As MessageObject = Nothing
    '  Dim strEmailFrom As String
    '  Dim strEmailRecepient As String = ""
    '  Dim strEmailCC As String = ""
    '  Dim strEmailSubject As String
    '  Dim strEmailMessage As String

    '  Dim strPassword As String = ""
    '  Dim strDomainURL As String = ""
    '  Dim rStrEffectiveDate As String = ""
    '  Dim rStrEffectiveTime As String = ""
    '  Dim strEmpID As String = ""
    '  Dim strUserID As String = ""
    '  Dim strEmailLimitedAdmin As String = ""
    '  Dim strRequestRefNo As String = rObjRequestItem.Request_RefNo
    '  Dim objApprovalForm As Approval = New Approval
    '  Dim objApproval As Approval
    '  Dim objUser As User = New User
    '  Dim objUser2 As User = Nothing
    '  'Dim objMaster As Master
    '  Dim lstDelegation As List(Of Approval) = New List(Of Approval)
    '  Dim lstUser As List(Of User) = New List(Of User)
    '  Dim rStrApprovalStatus As String
    '  Dim blnTopManagement As Boolean = False
    '  Dim blnHODTopManagement As Boolean = False

    '  Dim objRequesterInfo As Employee

    '  Try

    '    objMessage = New MessageObject()
    '    rObjRequestItem.Action = "UPDATE"
    '    rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID


    '    'if Prev Status is Pending HOD, and approved

    '    'If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '    '  Dim lstItemRequest As List(Of Approval) = New List(Of Approval)

    '    '  lstItemRequest = ApprovalManager.GetApprovalItems(rObjRequestItem.Request_SysNo, rObjRequestItem.Employee_ID, objMessage, "")
    '    '  For i = 0 To lstItemRequest.Count - 1
    '    '    If lstItemRequest.Item(i).Approver1_ID <> "" Then
    '    '      blnTopManagement = True
    '    '      If lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID Then
    '    '        blnHODTopManagement = True
    '    '      End If
    '    '      'If lstItemRequest.Item(i).HODApprover_By <> "" Then blnIsTopManagementApproval = True
    '    '      Exit For
    '    '    End If
    '    '  Next
    '    '  '--> check if any top management item
    '    '  If blnTopManagement = True Then
    '    '    '--> check if HOD also top management
    '    '    If blnHODTopManagement = True Then
    '    '      rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
    '    '    End If
    '    '  Else
    '    '    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
    '    '  End If

    '    'End If

    '    Dim blnShowTopManagement As Boolean = False
    '    blnShowTopManagement = RequestItemManager.CheckRequiredTopManagementApproval(rObjRequestItem.Request_SysNo, objMessage)


    '    Dim objApprovalAction As Approval
    '    Dim objMessageAction As MessageObject = Nothing
    '    objApprovalAction = New Approval
    '    objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
    '    objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objApprovalAction.Action_Remarks = rObjRequestItem.Remark
    '    objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
    '    objApprovalAction.Action_Description = ""
    '    objApprovalAction.Previous_Status = rObjRequestItem.Previous_Status
    '    objApprovalAction.Next_Status = rObjRequestItem.Request_Status
    '    If rObjRequestItem.Request_Category = GeneralManager.GetRequestITAdminCSItem Then
    '      If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODApprove   'Resources.Caption.HODApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover And blnHODTopManagement = True Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODTopManagementApprove   'Resources.Caption.HODTopMgtApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover And blnHODTopManagement = False Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
    '        objApprovalAction.Action_Description = GeneralManager.GetTopManagementApprove  'Resources.Caption.TopMgtApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODReject 'Resources.Caption.HODReject
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '        objApprovalAction.Action_Description = GeneralManager.GetTopManagementReject  'Resources.Caption.TopMgtReject
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '        objApprovalAction.Action_Description = GeneralManager.GetItemProviderReviewDone  'Resources.Caption.ItemProviderApprove
    '        objApprovalAction.Action_By = GeneralManager.GetSystemDesc
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCompleted Then
    '        objApprovalAction.Action = Resources.Caption.RequestCompleted
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCancelled Then
    '        objApprovalAction.Action = Resources.Caption.RequestCancelled
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled 'Resources.Caption.RequestCancelled
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Then
    '        objApprovalAction.Action = Resources.Caption.RequestorSave
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
    '        objApprovalAction.Previous_Status = ""
    '      End If
    '    Else
    '      If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODCorpSecApprove  'Resources.Caption.HODCorpSecApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
    '        objApprovalAction.Action_Description = GeneralManager.GetCorpSecApprove  'Resources.Caption.CorpSecApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '        objApprovalAction.Action_Description = GeneralManager.GetHODReject  'Resources.Caption.HODReject
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '        objApprovalAction.Action_Description = GeneralManager.GetCorpSecReject  'Resources.Caption.CorpSecReject
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
    '        objApprovalAction.Action_Description = GeneralManager.GetTopManagementApprove  'Resources.Caption.TopMgtApprove
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '        objApprovalAction.Action_Description = GeneralManager.GetTopManagementReject  'Resources.Caption.TopMgtReject
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCompleted Then
    '        objApprovalAction.Action = Resources.Caption.RequestCompleted
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCancelled Then
    '        objApprovalAction.Action = Resources.Caption.RequestCancelled
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestCancelled
    '      ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Then
    '        objApprovalAction.Action = Resources.Caption.RequestorSave
    '        objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
    '        objApprovalAction.Previous_Status = ""
    '      End If
    '    End If



    '    If objApprovalAction.Action_Description <> "" Then objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

    '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Request_By, objMessage)
    '    Dim objEmployeeHODChecking As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)
    '    Dim objHODUser As User = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
    '    Dim blnDelegate As Boolean = False
    '    Dim strEmailDelegatees As String = Nothing

    '    '--- Get delegatee's email
    '    lstDelegation = ApprovalManager.GetActiveDelegations(objEmployee.HOD_ID, objMessage)
    '    blnDelegate = IIf(lstDelegation.Count > 0, True, False)
    '    For d = 0 To lstDelegation.Count - 1
    '      If lstDelegation(d).Delegatee_ID <> "" Then
    '        objUser = UserManager.GetUser(lstDelegation(d).Delegatee_ID, objMessage)
    '        If strEmailDelegatees = "" Then
    '          strEmailDelegatees = objUser.Email
    '        Else
    '          strEmailDelegatees = strEmailDelegatees & ";" & objUser.Email
    '        End If
    '      End If
    '    Next


    '    Dim lstApproverList As List(Of String) = New List(Of String)


    '    objApproval = ApprovalManager.GetOutstandingApproval("Item", rObjRequestItem.Request_SysNo, objMessage)

    '    Dim strHODID As String = "-"
    '    Dim strHODName As String = "-"
    '    Dim strHODDate As String = "-"
    '    Dim strHODRemark As String = "-"
    '    Dim strTopManagementID As String = "-"
    '    Dim strTopManagementName As String = "-"
    '    Dim strTopManagementDate As String = "-"
    '    Dim strTopManagementRemark As String = "-"
    '    Dim objItemRequestStatus As SystemAccess = Nothing
    '    Dim strApprover1_IDByName As String = ""

    '    Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(rObjRequestItem.Request_SysNo, objMessage, "")
    '    For Each objApprovalAction In lstApprovalAction
    '      If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Or rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '        Exit For
    '      End If
    '      If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '        If objApproval.Approver1_ID = objEmployee.HOD_ID And blnShowTopManagement And rObjRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then
    '          strHODID = objApprovalAction.Action_By
    '          strHODName = objApprovalAction.Action_ByName
    '          strHODDate = objApprovalAction.Action_Date
    '          strHODRemark = objApprovalAction.Action_Remarks
    '          strTopManagementID = objApprovalAction.Action_By
    '          strTopManagementName = objApprovalAction.Action_ByName
    '          strTopManagementDate = objApprovalAction.Action_Date
    '          strTopManagementRemark = objApprovalAction.Action_Remarks

    '          objApprovalAction = New Approval()
    '          objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
    '          objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
    '          objApprovalAction.Action_Remarks = rObjRequestItem.Remark
    '          objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
    '          objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
    '          objApprovalAction.Previous_Status = rObjRequestItem.Previous_Status
    '          objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover
    '          objApprovalAction.Action_Description = GeneralManager.GetHODTopManagementApprove  'Resources.Caption.HODTopMgtApprove
    '          objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

    '          rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover

    '          Exit For
    '        Else
    '          strHODID = objApprovalAction.Action_By
    '          strHODName = objApprovalAction.Action_ByName
    '          strHODDate = objApprovalAction.Action_Date
    '          strHODRemark = objApprovalAction.Action_Remarks
    '          Exit For
    '        End If
    '      ElseIf objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
    '        strTopManagementID = objApprovalAction.Action_By
    '        strTopManagementName = objApprovalAction.Action_ByName
    '        strTopManagementDate = objApprovalAction.Action_Date
    '        strTopManagementRemark = objApprovalAction.Action_Remarks
    '      End If
    '    Next

    '    rStrApprovalStatus = rObjRequestItem.Request_Status

    '    '''' update Request item status
    '    Call RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)
    '    ReportManager.SaveItemApprovalForm(rObjRequestItem.Request_SysNo)

    '    If rObjRequestItem.Status = GeneralManager.GetRequestStatusCancelled Then Return objMessage


    '    If objApproval.Approver1_ID <> "" Then
    '      objUser2 = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '      strApprover1_IDByName = objUser2.User_Name
    '    End If

    '    If objApproval.Status = GeneralManager.GetRequestStatusPendingHandover Or _
    '      objApproval.Status = GeneralManager.GetRequestStatusCompleted Or _
    '      objApproval.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
    '      If strHODName = "-" Then
    '        strHODName = "N.A."
    '        strHODDate = "N.A."
    '        strHODRemark = "N.A."
    '      End If
    '      If strTopManagementName = "-" Then
    '        strTopManagementName = "N.A."
    '        strTopManagementDate = "N.A."
    '        strTopManagementRemark = "N.A."
    '      End If
    '    End If


    '    If rStrApprovalStatus = GeneralManager.GetRequestStatusPendingTopManagementApproval Or rStrApprovalStatus = GeneralManager.GetRequestStatusPendingCorpSecApproval Or rStrApprovalStatus = GeneralManager.GetRequestStatusPendingHandover Then

    '      '--- Approved 

    '      If rStrApprovalStatus = GeneralManager.GetRequestStatusPendingTopManagementApproval And objApproval.Approver1_ID <> objEmployee.HOD_ID Then
    '        'objApproval = ApprovalManager.GetOutstandingApproval("Item", rObjRequestItem.Request_SysNo, objMessage)

    '        '--- Send e-Mail 'Approval to' to first approver (Top Mgmt)

    '        Dim strApproverName As String = ""
    '        '--- Send email request for approval to the approver
    '        '--- Get the from
    '        strEmailFrom = GeneralManager.GetEmailAddress
    '        '--- Get the recepient
    '        strEmailCC = ""
    '        If (blnDelegate) Then strEmailCC = strEmailDelegatees
    '        If strEmailCC = "" Then
    '          strEmailCC = objHODUser.Email
    '        Else
    '          strEmailCC = strEmailCC & ";" & objHODUser.Email
    '        End If
    '        'End If

    '        objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        strEmailRecepient = objUser.Email
    '        strApproverName = objUser.User_Name

    '        '--- Get the subject
    '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalSubject")

    '        '--- Get the content of the Email template.
    '        If GeneralManager.GetApplyEPS Then
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage_EPS")
    '          Dim objUAMRequest As New UAMRequestParameter
    '          With objUAMRequest
    '            .EmpID = objApproval.User_ID
    '            .EmpName = objApproval.User_Name
    '            .RequestNo = rObjRequestItem.Request_SysNo
    '            .RequestStatus = rObjRequestItem.Request_Status
    '            .RequestForm = rObjRequestItem.Request_RefNo
    '            .RequestCategory = rObjRequestItem.Request_Category
    '            .RequesterName = rObjRequestItem.Request_ByName
    '          End With
    '          EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
    '        Else
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage")
    '        End If

    '        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
    '        strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

    '        'Replace the following with actual values 
    '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
    '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
    '        strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
    '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
    '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
    '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
    '        strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
    '        strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjRequestItem.Requester_ByName)

    '        objApprovalForm = Nothing
    '        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
    '        If objApprovalForm IsNot Nothing Then
    '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '        Else
    '          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '        End If


    '      ElseIf rStrApprovalStatus = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
    '        ApprovalManager.SendEmailItemApprovalMessageToGroup(GeneralManager.GetItemProviderCorporateSecretaryCode, rObjRequestItem.Request_SysNo, rObjRequestItem.Employee_ID, rObjRequestItem.Employee_Name)

    '      End If


    '      '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
    '      '--- Send Email to Requester (Approved Request)

    '      strEmailFrom = GeneralManager.GetEmailAddress
    '      '--- Get the recepient
    '      If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
    '        objRequesterInfo = EmployeeManager.GetEmployee(rObjRequestItem.OnBehalf_By, objMessage)
    '      Else
    '        objRequesterInfo = EmployeeManager.GetEmployee(rObjRequestItem.Request_By, objMessage)
    '      End If
    '      strEmailRecepient = objRequesterInfo.Email
    '      strEmailCC = ""
    '      If objEmployeeHODChecking IsNot Nothing Then
    '        If rObjRequestItem.Request_By = objEmployeeHODChecking.HOD_ID Then
    '          objUser = UserManager.GetUser(objEmployeeHODChecking.ReportingTo_ID, objMessage)
    '          If objUser IsNot Nothing Then strEmailCC = objUser.Email
    '        End If
    '      End If


    '      '--- Get the subject
    '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestApprovedSubject")
    '      '--- Get the content of the Email template.
    '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestApprovedMessage")

    '      'Replace the following with actual values 
    '      strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
    '      strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '      strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '      strEmailMessage = strEmailMessage.Replace("<Requester>", objRequesterInfo.Employee_Name)
    '      strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '      strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
    '      strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
    '      strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
    '      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

    '      'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
    '      '--- HOD Approval
    '      If rObjRequestItem.Request_Category = GeneralManager.GetRequestBankToken And rObjRequestItem.Request_Status = "H" Then
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestCorpSecApproverInfo", GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestCorpSecApproverInfo"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objEmployee.HOD_ID = strHODID, objEmployee.HOD_Name, objEmployee.HOD_Name & " (via " & strHODName & ")"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strTopManagementName)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rObjRequestItem.Remark)
    '        strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
    '        strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
    '      ElseIf strTopManagementName = "N.A." Or strTopManagementName = "-" Then
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & IIf(rStrApprovalStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval, GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), ""))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & IIf(rStrApprovalStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval, GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"), ""))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objEmployee.HOD_ID = strHODID, objUser.User_Name, objEmployee.HOD_Name & " (via " & objUser.User_Name & ")"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rObjRequestItem.Remark)
    '        If Not blnShowTopManagement Then
    '          strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
    '          strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
    '        End If
    '      Else
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestFirstLevelApproverInfo", GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestFirstLevelApproverInfo"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objEmployee.HOD_ID = strHODID, objEmployee.HOD_Name, objEmployee.HOD_Name & " (via " & strHODName & ")"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1ID>", IIf(objApproval.Approver1_ID = strTopManagementID, strApprover1_IDByName, strApprover1_IDByName & " (via " & strTopManagementName & ")"))
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rObjRequestItem.Remark)
    '        strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
    '        strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
    '      End If
    '      objApprovalForm = Nothing
    '      objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
    '      If objApprovalForm IsNot Nothing Then
    '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '      Else
    '        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '      End If


    '      If rStrApprovalStatus = GeneralManager.GetRequestStatusPendingHandover Then


    '        '--- Send Email to Item Provider

    '        Dim lstRequestItemDetails As List(Of RequestItem) = New List(Of RequestItem)
    '        '--- Check Corp Sec Items Included
    '        lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)

    '        '--- Get employee obj
    '        objEmployee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)

    '        strDomainURL = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rObjRequestItem.Request_SysNo & "&eid=" & rObjRequestItem.Employee_ID

    '        Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER").Tables(0)
    '        Dim strItemProviderTypeEN As String = ""
    '        Dim strItemProviderTypeOT As String = ""

    '        If lstRequestItemDetails.Count > 0 Then

    '          '--- Send email 'Follow up' to Item provider (Corporate secretary)

    '          strEmailFrom = GeneralManager.GetEmailAddress
    '          '--- Get the recepient
    '          strEmailRecepient = ""
    '          lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage, "", GeneralManager.GetStatusActive)
    '          For i = 0 To lstUser.Count - 1
    '            If strEmailRecepient = "" Then
    '              strEmailRecepient = lstUser(i).Email
    '            Else
    '              strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
    '            End If
    '          Next

    '          '--- Get the subject
    '          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")
    '          '--- Get the content of the Email template.
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")

    '          'objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
    '          strItemProviderTypeEN = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderCorporateSecretaryCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
    '          strItemProviderTypeOT = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderCorporateSecretaryCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

    '          'Replace the following with actual values
    '          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '          strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", strItemProviderTypeEN)
    '          strEmailMessage = strEmailMessage.Replace("<ItemProviderType2>", strItemProviderTypeOT)
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '          strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
    '          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
    '          strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
    '          strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
    '          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '          objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

    '          objApprovalForm = Nothing
    '          objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
    '          If objApprovalForm IsNot Nothing Then
    '            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '          Else
    '            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '          End If

    '        End If

    '        '--- Check IT item included
    '        lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderITCode, objMessage)
    '        If lstRequestItemDetails.Count > 0 Then

    '          '--- Send email 'Follow up' to Item provider (IT Helpdesk)
    '          strEmailFrom = GeneralManager.GetEmailAddress
    '          '--- Get the recepient
    '          strEmailRecepient = ""
    '          lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderITCode, objMessage, "", GeneralManager.GetStatusActive)
    '          For i = 0 To lstUser.Count - 1
    '            If strEmailRecepient = "" Then
    '              strEmailRecepient = lstUser(i).Email
    '            Else
    '              strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
    '            End If
    '          Next

    '          '--- Get the subject
    '          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")
    '          '--- Get the content of the Email template.
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")
    '          'objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderITCode, "SYSITEMPROVIDER", objMessage)
    '          strItemProviderTypeEN = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderITCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
    '          strItemProviderTypeOT = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderITCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

    '          'Replace the following with actual values

    '          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
    '          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", strItemProviderTypeEN)
    '          strEmailMessage = strEmailMessage.Replace("<ItemProviderType2>", strItemProviderTypeOT)
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
    '          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
    '          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
    '          strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
    '          strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
    '          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '          objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

    '          objApprovalForm = Nothing
    '          objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
    '          If objApprovalForm IsNot Nothing Then
    '            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '          Else
    '            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '          End If

    '        End If

    '        '--- Check Admin item include
    '        lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderHRCode, objMessage)
    '        If lstRequestItemDetails.Count > 0 Then
    '          '--- Send email for Item provider HR Admin

    '          strEmailFrom = GeneralManager.GetEmailAddress
    '          '--- Get the recepient
    '          strEmailRecepient = ""
    '          lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderHRCode, objMessage, "", GeneralManager.GetStatusActive)
    '          For i = 0 To lstUser.Count - 1
    '            If strEmailRecepient = "" Then
    '              strEmailRecepient = lstUser(i).Email
    '            Else
    '              strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
    '            End If
    '          Next

    '          '--- Get the subject
    '          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")
    '          '--- Get the content of the Email template.
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")
    '          'objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderHRCode, "SYSITEMPROVIDER", objMessage)
    '          strItemProviderTypeEN = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderHRCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
    '          strItemProviderTypeOT = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderHRCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

    '          'Replace the following with actual values

    '          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
    '          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", strItemProviderTypeEN)
    '          strEmailMessage = strEmailMessage.Replace("<ItemProviderType2>", strItemProviderTypeOT)
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
    '          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
    '          strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
    '          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
    '          strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
    '          strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
    '          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '          objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

    '          objApprovalForm = Nothing
    '          objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
    '          If objApprovalForm IsNot Nothing Then
    '            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '          Else
    '            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '          End If

    '        End If
    '      End If

    '      'ElseIf rStrApprovalStatus = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
    '      '  ApprovalManager.SendEmailItemApprovalMessageToGroup(GeneralManager.GetItemProviderCorporateSecretaryCode, rObjRequestItem.Request_SysNo, rObjRequestItem.Employee_ID, rObjRequestItem.Employee_Name)
    '    ElseIf rStrApprovalStatus = GeneralManager.GetRequestStatusRejected And rObjRequestItem.Previous_Status <> GeneralManager.GetRequestStatusPendingItemProviderReview Then

    '      '--- HOD/Top Management/CorpSec Rejected

    '      'Send Email to Requester (Rejected Request)
    '      'objApproval = ApprovalManager.GetOutstandingApproval("Item", rObjRequestItem.Request_SysNo, objMessage)


    '      strEmailFrom = GeneralManager.GetEmailAddress
    '      '--- Get the recepient
    '      If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
    '        objRequesterInfo = EmployeeManager.GetEmployee(rObjRequestItem.OnBehalf_By, objMessage)
    '      Else
    '        objRequesterInfo = EmployeeManager.GetEmployee(rObjRequestItem.Request_By, objMessage)
    '      End If
    '      strEmailRecepient = objRequesterInfo.Email

    '      'lstDelegation = GetActiveDelegations(objApproval.HODApprover_ID, objMessage)
    '      strEmailCC = ""
    '      '--- CC to delegatee
    '      If (blnDelegate) Then strEmailCC = strEmailDelegatees
    '      '--- CC to HOD
    '      If strEmailCC = "" Then
    '        strEmailCC = objHODUser.Email
    '      Else
    '        strEmailCC = strEmailCC & ";" & objHODUser.Email
    '      End If

    '      If objEmployeeHODChecking IsNot Nothing Then
    '        If rObjRequestItem.Request_By = objEmployeeHODChecking.HOD_ID Then
    '          objUser = UserManager.GetUser(objEmployeeHODChecking.ReportingTo_ID, objMessage)
    '          If objUser IsNot Nothing Then
    '            If strEmailCC = "" Then
    '              strEmailCC = objHODUser.Email
    '            Else
    '              strEmailCC = strEmailCC & ";" & objUser.Email
    '            End If
    '          End If
    '        End If
    '      End If
    '      Dim lstReviewResultReviewed As List(Of RequestItem) = New List(Of RequestItem)
    '      Dim strItemRequestType As String = ""
    '      lstReviewResultReviewed = ItemProviderReviewManager.GetItemProviderList(rObjRequestItem.Request_SysNo, GeneralManager.GetCultureCode, objMessage)

    '      For Each objReviewResultReviewed In lstReviewResultReviewed
    '        If objReviewResultReviewed.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed Then
    '          If strItemRequestType = "" Then
    '            strItemRequestType = objReviewResultReviewed.ItemProvider_Desc
    '          Else
    '            strItemRequestType &= "/" & objReviewResultReviewed.ItemProvider_Desc
    '          End If
    '        End If
    '      Next

    '      '--- Get the subject
    '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestRejectedSubject")
    '      '--- Get the content of the Email template.
    '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestRejectedMessage")
    '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
    '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rObjRequestItem.Request_SysNo & "&eid=" & objApproval.User_ID & "&type=O"

    '      'Replace the following with actual values
    '      strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
    '      strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '      strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)

    '      strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
    '      strEmailMessage = strEmailMessage.Replace("<Creator>", objRequesterInfo.Employee_Name)
    '      strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '      strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '      strEmailMessage = strEmailMessage.Replace("<Remark>", rObjRequestItem.Remark)
    '      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", rObjRequestItem.Request_RefNo)
    '      strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
    '      strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
    '      strEmailMessage = strEmailMessage.Replace("<ItemRequestType>", strItemRequestType)
    '      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

    '      If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
    '        'top management
    '        Dim strName2 As String
    '        strName2 = strApprover1_IDByName
    '        If objApproval.Approver1_ID <> strTopManagementID Then
    '          strName2 = strApprover1_IDByName & " (via " & strTopManagementName & ")"
    '        End If

    '        strEmailMessage = strEmailMessage.Replace("<Approver>", strName2)
    '      ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
    '        'corp sec
    '        strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
    '      Else
    '        'HOD
    '        strEmailMessage = strEmailMessage.Replace("<Approver>", IIf(objEmployee.HOD_ID = strHODID, objEmployee.HOD_Name, objEmployee.HOD_Name & " (via " & strHODName & ")"))
    '      End If

    '      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)



    '      objApprovalForm = Nothing
    '      objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
    '      If objApprovalForm IsNot Nothing Then
    '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '      Else
    '        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
    '      End If

    '    End If

    '    Return objMessage

    '  Catch ex As SqlException
    '    Return objMessage
    '    Throw
    '  End Try

    'End Function

    Public Shared Function UpdateRequestStatus(ByVal rObjRequestItem As RequestItem, Optional ByVal rBlnAutoAction As Boolean = False) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request updating.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""

        Dim strPassword As String = ""
        Dim strDomainURL As String = ""
        Dim rStrEffectiveDate As String = ""
        Dim rStrEffectiveTime As String = ""
        Dim strEmpID As String = ""
        Dim strUserID As String = ""
        Dim strEmailLimitedAdmin As String = ""
        Dim strRequestRefNo As String = rObjRequestItem.Request_RefNo
        Dim objApprovalForm As Approval = New Approval
        Dim objApproval As Approval
        Dim objUser As User = New User
        Dim objUser2 As User = Nothing
        'Dim objMaster As Master
        Dim lstDelegation As List(Of Approval) = New List(Of Approval)
        Dim lstUser As List(Of User) = New List(Of User)
        Dim blnTopManagement As Boolean = False
        Dim blnHODTopManagement As Boolean = False

        Try

            objMessage = New MessageObject()
            rObjRequestItem.Action = "UPDATE"
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            If rBlnAutoAction = True Then rObjRequestItem.LastUpdated_By = GeneralManager.GetSystemDesc

            'if Prev Status is Pending HOD, and approved

            'If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            '  Dim lstItemRequest As List(Of Approval) = New List(Of Approval)

            '  lstItemRequest = ApprovalManager.GetApprovalItems(rObjRequestItem.Request_SysNo, rObjRequestItem.Employee_ID, objMessage, "")
            '  For i = 0 To lstItemRequest.Count - 1
            '    If lstItemRequest.Item(i).Approver1_ID <> "" Then
            '      blnTopManagement = True
            '      If lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID Then
            '        blnHODTopManagement = True
            '      End If
            '      'If lstItemRequest.Item(i).HODApprover_By <> "" Then blnIsTopManagementApproval = True
            '      Exit For
            '    End If
            '  Next
            '  '--> check if any top management item
            '  If blnTopManagement = True Then
            '    '--> check if HOD also top management
            '    If blnHODTopManagement = True Then
            '      rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
            '    End If
            '  Else
            '    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
            '  End If

            'End If

            Dim blnTopMgmtGroup As Boolean = CheckTopMgmtGroup(rObjRequestItem.Employee_ID, rObjRequestItem.Request_By)
            Dim blnShowTopManagement As Boolean = False

            If Not blnTopMgmtGroup Then blnShowTopManagement = RequestItemManager.CheckRequiredTopManagementApproval(rObjRequestItem.Request_SysNo, objMessage)

            Dim objApprovalAction As Approval
            Dim objMessageAction As MessageObject = Nothing
            objApprovalAction = New Approval
            objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
            objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
            objApprovalAction.Action_Remarks = rObjRequestItem.Remark
            objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
            If rBlnAutoAction = True Then objApprovalAction.Action_By = GeneralManager.GetSystemDesc
            objApprovalAction.Action_Description = ""
            objApprovalAction.Previous_Status = rObjRequestItem.Previous_Status
            objApprovalAction.Next_Status = rObjRequestItem.Request_Status

            If rObjRequestItem.Request_Category = GeneralManager.GetRequestITAdminCSItem Then
                If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusNew And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit    'Resources.Caption.RequestorSubmit 
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODApprove   'Resources.Caption.HODApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover And blnHODTopManagement = True Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODTopManagementApprove   'Resources.Caption.HODTopMgtApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover And blnHODTopManagement = False Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    objApprovalAction.Action_Description = GeneralManager.GetTopManagementApprove  'Resources.Caption.TopMgtApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODReject 'Resources.Caption.HODReject
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
                    objApprovalAction.Action_Description = GeneralManager.GetTopManagementReject  'Resources.Caption.TopMgtReject
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                    objApprovalAction.Action_Description = GeneralManager.GetItemProviderReviewDone  'Resources.Caption.ItemProviderApprove
                    objApprovalAction.Action_By = GeneralManager.GetSystemDesc
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCompleted Then
                    objApprovalAction.Action = Resources.Caption.RequestCompleted
                    objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCancelled Then
                    objApprovalAction.Action = Resources.Caption.RequestCancelled
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled 'Resources.Caption.RequestCancelled
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Then
                    objApprovalAction.Action = Resources.Caption.RequestorSave
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
                    objApprovalAction.Previous_Status = ""
                End If
            Else
                If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusNew And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit    'Resources.Caption.RequestorSubmit 
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODCorpSecApprove  'Resources.Caption.HODCorpSecApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    objApprovalAction.Action_Description = GeneralManager.GetCorpSecApprove  'Resources.Caption.CorpSecApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODReject  'Resources.Caption.HODReject
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
                    objApprovalAction.Action_Description = GeneralManager.GetCorpSecReject  'Resources.Caption.CorpSecReject
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    objApprovalAction.Action_Description = GeneralManager.GetTopManagementApprove  'Resources.Caption.TopMgtApprove
                ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected Then
                    objApprovalAction.Action_Description = GeneralManager.GetTopManagementReject  'Resources.Caption.TopMgtReject
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCompleted Then
                    objApprovalAction.Action = Resources.Caption.RequestCompleted
                    objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCancelled Then
                    objApprovalAction.Action = Resources.Caption.RequestCancelled
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestCancelled
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Then
                    objApprovalAction.Action = Resources.Caption.RequestorSave
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
                    objApprovalAction.Previous_Status = ""
                End If
            End If
            If objApprovalAction.Action_Description <> "" Then objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

            Dim objRequester As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Request_By, objMessage)
            If objRequester Is Nothing Then
                objRequester = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)
                'If objRequester.ReportingTo_ID = rObjRequestItem.Request_By Or objRequester.HOD_ID = rObjRequestItem.Request_By Then

                'End If
            End If
            objApproval = ApprovalManager.GetOutstandingApproval("Item", rObjRequestItem.Request_SysNo, objMessage)
            If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And
               objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And blnShowTopManagement And
               rObjRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then

                objApprovalAction = New Approval()
                objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
                objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
                objApprovalAction.Action_Remarks = rObjRequestItem.Remark
                objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
                objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
                objApprovalAction.Previous_Status = rObjRequestItem.Previous_Status
                objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover
                objApprovalAction.Action_Description = GeneralManager.GetHODTopManagementApprove  'Resources.Caption.HODTopMgtApprove
                objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)
                rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
            End If

            '--- update Request item status
            Call RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)
            ReportManager.SaveItemApprovalForm(rObjRequestItem.Request_SysNo)

            If rObjRequestItem.Status = GeneralManager.GetRequestStatusCancelled Then Return objMessage
            ReminderManager.DeleteReminderLog(rObjRequestItem.Request_SysNo, "ITEM", objMessage)

            If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or
              rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Or
              rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then

                '--- Approved
                If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And objApproval.Approver1_ID <> objRequester.HOD_ID Then
                    'objApproval = ApprovalManager.GetOutstandingApproval("Item", rObjRequestItem.Request_SysNo, objMessage)
                    SendEmailToTopMgmt(rObjRequestItem, objApproval, objMessage)

                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
                    ApprovalManager.SendEmailItemApprovalMessageToGroup(GeneralManager.GetItemProviderCorporateSecretaryCode, rObjRequestItem.Request_SysNo, rObjRequestItem.Employee_ID, rObjRequestItem.Employee_Name)

                End If

                '--- Send Email to Requester (Approved Request)
                If Not blnTopMgmtGroup Then SendEmailToRequesterApprovedRequest(rObjRequestItem, objApproval, objMessage)

                If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                    '--- Send Email to Item Provider
                    SendEmailToItemProvider(rObjRequestItem, objApproval, objMessage)
                End If

            ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected And rObjRequestItem.Previous_Status <> GeneralManager.GetRequestStatusPendingItemProviderReview Then

                '--- HOD/Top Management/CorpSec Rejected
                SendEmailToRequesterRejectedRequest(rObjRequestItem, objApproval, objMessage)

            End If


            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function UpdateRequestEmailKey(ByVal rObjRequestItem As RequestItem) As MessageObject

        Dim objMessage As MessageObject = New MessageObject()

        Try

            RequestItemDB.UpdateRequestEmailKey(rObjRequestItem, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function VerifyUpdateRequester(ByRef rObjRequestItem As RequestItem) As MessageObject
        '-----------------------------------------------------------------------------------------
        '---  1. This section verifies to update Request_By, OnBehalf_By.                      ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = New MessageObject
        Dim objEmp As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)
        Dim lstSPVDelegatees As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(objEmp.ReportingTo_ID, objMessage)
        Dim lstHODDelegatees As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(objEmp.HOD_ID, objMessage)
        Dim blnSPVDelegatee As Boolean = (From obj In lstSPVDelegatees Where obj.Delegatee_ID = GeneralManager.GetCurrentUserID).Any()
        Dim blnHODDelegatee As Boolean = (From obj In lstHODDelegatees Where obj.Delegatee_ID = GeneralManager.GetCurrentUserID).Any()

        Dim lstRequesterDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjRequestItem.Request_By, objMessage)
        Dim blnRequesterDelegatee As Boolean = (From obj In lstRequesterDelegatee Where obj.Delegatee_ID = GeneralManager.GetCurrentUserID).Any()

        If blnSPVDelegatee Or blnHODDelegatee Or blnRequesterDelegatee Then
            '--- if current user is any delegatee of Emp's SPV or HOD, Requester
            rObjRequestItem.Request_By = rObjRequestItem.Employee_ID
            rObjRequestItem.OnBehalf_By = GeneralManager.GetCurrentUserID
        Else
            If rObjRequestItem.OnBehalf_By <> GeneralManager.GetCurrentUserID And rObjRequestItem.OnBehalf_By <> "" Then
                rObjRequestItem.Request_By = GeneralManager.GetCurrentUserID
                rObjRequestItem.OnBehalf_By = String.Empty
            End If
        End If

        Return objMessage
    End Function

    Public Shared Function GetRequestItemCreationLastUpdated(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As RequestItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section gets HandoverItem audit information.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objRequestItem As RequestItem = Nothing

        Try

            rObjMessage = New MessageObject()
            objRequestItem = RequestItemDB.GetRequestItemCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)
            objRequestItem.Creation_Date = Format(Convert.ToDateTime(objRequestItem.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            objRequestItem.LastUpdated_Date = Format(Convert.ToDateTime(objRequestItem.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

            Return objRequestItem

        Catch ex As Exception
            Return objRequestItem
            Throw
        End Try

    End Function

    Public Shared Function DeleteRequestItem(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete request item details.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim strEmailFrom As String
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strRequesterID As String = ""
        Dim strRequesterEmail As String = ""
        Dim strRequesterName As String = ""
        Dim strRequesterHOD As String = ""
        Dim lstUser As List(Of User) = New List(Of User)
        Dim objMaster As Master = Nothing
        Dim rStrRequestSysNo As String = ""
        Dim objHODUser As User
        Dim blnCancel As Boolean = False
        Try

            objMessage = New MessageObject()
            rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusCancelled

            Dim objRequestItemExisting As RequestItem = RequestItemManager.GetRequestItem(rObjRequestItem.Request_SysNo, objMessage)

            objMessage = RequestItemManager.UpdateRequestStatus(rObjRequestItem)
            If objMessage.MsgCode = "" And objRequestItemExisting.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                blnCancel = True
                EPSManager.CancelEPSEmailLink(rObjRequestItem.Email_Key, objMessage)
                'Send email to HOD that request is cancelled
                Dim strEmployeeName As String = ""
                Dim strRequesterByName As String = ""
                Dim objEmployee As Employee = EmployeeManager.GetEmployee(objRequestItemExisting.Employee_ID, objMessage)
                strEmployeeName = objEmployee.Employee_Name

                Dim objUser As User = UserManager.GetUser(objRequestItemExisting.Created_By, objMessage)
                strRequesterByName = objUser.User_Name

                Dim strApproverName As String = ""
                Dim blnRequesterItemProvider As Boolean = False

                '--- get Requester
                Dim objRequester As Employee = Nothing
                If Not String.IsNullOrEmpty(objRequestItemExisting.OnBehalf_By) Then
                    blnRequesterItemProvider = True
                    strRequesterID = objRequestItemExisting.OnBehalf_By
                    'objRequester = EmployeeManager.GetEmployee(objRequestItemExisting.OnBehalf_By, objMessage)
                Else
                    strRequesterID = objRequestItemExisting.Request_By
                    'objRequester = EmployeeManager.GetEmployee(objRequestItemExisting.Request_By, objMessage)
                End If
                objRequester = EmployeeManager.GetEmployee(strRequesterID, objMessage)
                If objRequester IsNot Nothing Then
                    strRequesterName = objRequester.Employee_Name
                    strRequesterHOD = objRequester.HOD_ID
                    'TOCHECK: 2017.12.27 Fixing on Employee email
                    'strRequesterEmail = objRequester.Employee_Email
                    strRequesterEmail = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, objMessage)
                Else
                    Dim objRequesterUser = UserManager.GetUser(strRequesterID, objMessage)
                    strRequesterName = objRequesterUser.User_Name
                    strRequesterEmail = objRequesterUser.Email
                End If

                '--- get HOD
                If blnRequesterItemProvider Then
                    objHODUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
                Else
                    objHODUser = UserManager.GetUser(strRequesterHOD, objMessage)
                End If

                strEmailFrom = GeneralManager.GetEmailAddress
                '--- Get the recepient
                If objHODUser IsNot Nothing Then
                    strEmailRecepient = objHODUser.Email
                    strApproverName = objHODUser.User_Name

                    Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHODUser.User_ID, objMessage)
                    Dim i As Integer
                    For i = 0 To lstObjApproval.Count - 1
                        objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
                        If strEmailCC = "" Then
                            strEmailCC = objUser.Email.Trim
                        Else
                            strEmailCC = strEmailCC & ";" & objUser.Email.Trim
                        End If
                    Next
                End If


                strEmailFrom = GeneralManager.GetEmailAddress



                '--- Get the subject
                strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestCancelHODSubject")
                '--- Get the content of the Email template.
                strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestCancelHODMessage")


                strEmailSubject = strEmailSubject.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                strEmailSubject = strEmailSubject.Replace("<UserName>", strEmployeeName)
                strEmailMessage = strEmailMessage.Replace("<Requester>", strRequesterByName)
                strEmailMessage = strEmailMessage.Replace("<HODName>", strApproverName)
                strEmailMessage = strEmailMessage.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                strEmailMessage = strEmailMessage.Replace("<UserName>", strEmployeeName)
                strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objRequestItemExisting.Request_RefNo)
                objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

                Dim objApproval As Approval = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
                If objApproval IsNot Nothing Then
                    GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                           strEmailCC, strEmailSubject, strEmailMessage,
                                                           objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                                           GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                Else
                    GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                             strEmailCC, strEmailSubject, strEmailMessage,
                                             GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                End If

            End If
            If objMessage.MsgCode = "" And (objRequestItemExisting.Status = GeneralManager.GetRequestItemStatusActive Or objRequestItemExisting.Status = GeneralManager.GetRequestStatusPendingHODApproval) Then
                Dim strEmployeeName As String = ""
                Dim strRequesterByName As String = ""
                Dim objEmployee As Employee = EmployeeManager.GetEmployee(objRequestItemExisting.Employee_ID, objMessage)
                strEmployeeName = objEmployee.Employee_Name

                Dim objUser As User = UserManager.GetUser(objRequestItemExisting.Created_By, objMessage)
                strRequesterByName = objUser.User_Name

                rStrRequestSysNo = rObjRequestItem.Request_SysNo
                Dim lstRequestItemDetails As List(Of RequestItem) = New List(Of RequestItem)
                lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rStrRequestSysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)
                If lstRequestItemDetails.Count > 0 Then
                    'Send email for Item provider Corporate secretary

                    strEmailFrom = GeneralManager.GetEmailAddress
                    '--- Get the recepient
                    'strEmailRecepient = ""
                    'lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage, "", GeneralManager.GetStatusActive)
                    'For i = 0 To lstUser.Count - 1
                    '  If strEmailRecepient = "" Then
                    '    strEmailRecepient = lstUser(i).Email
                    '  Else
                    '    strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
                    '  End If
                    'Next

                    strEmailRecepient = ""
                    strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage, rObjRequestItem.Request_SysNo)

                    '--- Get the subject
                    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestDeleteItemProviderSubject")
                    '--- Get the content of the Email template.
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestDeleteItemProviderMessage")
                    objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
                    'Replace the following with actual values

                    strEmailSubject = strEmailSubject.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserName>", strEmployeeName)
                    If blnCancel Then
                        strEmailSubject = strEmailSubject.Replace("<Status>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage))
                        strEmailSubject = strEmailSubject.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled"))
                    Else
                        strEmailSubject = strEmailSubject.Replace("<Status>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted", GeneralManager.GetENLanguage))
                        strEmailSubject = strEmailSubject.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted"))
                    End If
                    strEmailMessage = strEmailMessage.Replace("<Requester>", strRequesterByName)
                    strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                    strEmailMessage = strEmailMessage.Replace("<UserName>", strEmployeeName)
                    strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objRequestItemExisting.Request_RefNo)
                    strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItemExisting.Request_Category, GeneralManager.GetENLanguage))
                    strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItemExisting.Request_Category))
                    If blnCancel Then
                        strEmailMessage = strEmailMessage.Replace("<Status>", LCase(GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage)))
                        strEmailMessage = strEmailMessage.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled"))
                    Else
                        strEmailMessage = strEmailMessage.Replace("<Status>", LCase(GeneralManager.GetGlobalResourceObject("Caption", "Deleted", GeneralManager.GetENLanguage)))
                        strEmailMessage = strEmailMessage.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted"))
                    End If
                    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

                    'GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    Dim objApproval As Approval = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
                    If objApproval IsNot Nothing Then
                        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                               "", strEmailSubject, strEmailMessage,
                                                               objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                                               GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    Else
                        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                                 "", strEmailSubject, strEmailMessage,
                                                 GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    End If


                End If
                lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rStrRequestSysNo, GeneralManager.GetItemProviderITCode, objMessage)
                If lstRequestItemDetails.Count > 0 Then
                    'Send email for Item provider IT Helpdesk

                    strEmailFrom = GeneralManager.GetEmailAddress
                    '--- Get the recepient
                    'strEmailRecepient = ""
                    'lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderITCode, objMessage, "", GeneralManager.GetStatusActive)
                    'For i = 0 To lstUser.Count - 1
                    '  If strEmailRecepient = "" Then
                    '    strEmailRecepient = lstUser(i).Email
                    '  Else
                    '    strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
                    '  End If
                    'Next
                    strEmailRecepient = ""
                    strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)


                    '--- Get the subject
                    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestDeleteItemProviderSubject")
                    '--- Get the content of the Email template.
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestDeleteItemProviderMessage")
                    objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderITCode, "SYSITEMPROVIDER", objMessage)
                    'Replace the following with actual values

                    strEmailSubject = strEmailSubject.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserName>", strEmployeeName)
                    If blnCancel Then
                        strEmailSubject = strEmailSubject.Replace("<Status>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage))
                        strEmailSubject = strEmailSubject.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled"))
                    Else
                        strEmailSubject = strEmailSubject.Replace("<Status>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted", GeneralManager.GetENLanguage))
                        strEmailSubject = strEmailSubject.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted"))
                    End If

                    strEmailMessage = strEmailMessage.Replace("<Requester>", strRequesterByName)
                    strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                    strEmailMessage = strEmailMessage.Replace("<UserName>", strEmployeeName)
                    strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objRequestItemExisting.Request_RefNo)
                    strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItemExisting.Request_Category, GeneralManager.GetENLanguage))
                    strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItemExisting.Request_Category))
                    If blnCancel Then
                        strEmailMessage = strEmailMessage.Replace("<Status>", LCase(GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage)))
                        strEmailMessage = strEmailMessage.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled"))
                    Else
                        strEmailMessage = strEmailMessage.Replace("<Status>", LCase(GeneralManager.GetGlobalResourceObject("Caption", "Deleted", GeneralManager.GetENLanguage)))
                        strEmailMessage = strEmailMessage.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted"))
                    End If
                    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

                    'GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    Dim objApproval As Approval = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
                    If objApproval IsNot Nothing Then
                        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                               "", strEmailSubject, strEmailMessage,
                                                               objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                                               GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    Else
                        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                                 "", strEmailSubject, strEmailMessage,
                                                 GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    End If


                End If
                lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rStrRequestSysNo, GeneralManager.GetItemProviderHRCode, objMessage)
                If lstRequestItemDetails.Count > 0 Then
                    'Send email for Item provider HR Admin

                    strEmailFrom = GeneralManager.GetEmailAddress
                    '--- Get the recepient
                    'strEmailRecepient = ""
                    'lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderHRCode, objMessage, "", GeneralManager.GetStatusActive)
                    'For i = 0 To lstUser.Count - 1
                    '  If strEmailRecepient = "" Then
                    '    strEmailRecepient = lstUser(i).Email
                    '  Else
                    '    strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
                    '  End If
                    'Next
                    strEmailRecepient = ""
                    strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)


                    '--- Get the subject
                    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestDeleteItemProviderSubject")
                    '--- Get the content of the Email template.
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestDeleteItemProviderMessage")
                    objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderHRCode, "SYSITEMPROVIDER", objMessage)
                    'Replace the following with actual values

                    strEmailSubject = strEmailSubject.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserName>", strEmployeeName)
                    If blnCancel Then
                        strEmailSubject = strEmailSubject.Replace("<Status>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage))
                        strEmailSubject = strEmailSubject.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled"))
                    Else
                        strEmailSubject = strEmailSubject.Replace("<Status>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted", GeneralManager.GetENLanguage))
                        strEmailSubject = strEmailSubject.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted"))
                    End If
                    strEmailMessage = strEmailMessage.Replace("<Requester>", strRequesterByName)
                    strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objRequestItemExisting.Employee_ID)
                    strEmailMessage = strEmailMessage.Replace("<UserName>", strEmployeeName)
                    strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objRequestItemExisting.Request_RefNo)
                    strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItemExisting.Request_Category, GeneralManager.GetENLanguage))
                    strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItemExisting.Request_Category))
                    If blnCancel Then
                        strEmailMessage = strEmailMessage.Replace("<Status>", LCase(GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage)))
                        strEmailMessage = strEmailMessage.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Cancelled"))
                    Else
                        strEmailMessage = strEmailMessage.Replace("<Status>", LCase(GeneralManager.GetGlobalResourceObject("Caption", "Deleted", GeneralManager.GetENLanguage)))
                        strEmailMessage = strEmailMessage.Replace("<Status2>", GeneralManager.GetGlobalResourceObject("Caption", "Deleted"))
                    End If
                    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

                    'GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    Dim objApproval As Approval = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, objMessage)
                    If objApproval IsNot Nothing Then
                        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                               "", strEmailSubject, strEmailMessage,
                                                               objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                                               GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    Else
                        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                                 "", strEmailSubject, strEmailMessage,
                                                 GeneralManager.GetTransTypeRequest, objRequestItemExisting.Request_RefNo)
                    End If


                End If
            End If

            objLocking = New Locking()
            objLocking.Company_Code = rObjRequestItem.Company_Code
            objLocking.Section_ID = rObjRequestItem.Section_ID
            objLocking.Record_ID = rObjRequestItem.Request_SysNo
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function CreateRequestItem(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objRequestItemDetail As RequestItem = New RequestItem()
        Try

            objMessage = New MessageObject()
            rObjRequestItem.Action = "INSERT"
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjRequestItem.Created_By = GeneralManager.GetCurrentUserID
            rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            rObjRequestItem.Request_By = GeneralManager.GetCurrentUserID
            rObjRequestItem.Status = GeneralManager.GetStatusActive
            rObjRequestItem.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

            Dim objEmployeeOnBehalf As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)
            If objEmployeeOnBehalf IsNot Nothing Then
                If GeneralManager.GetCurrentUserID <> objEmployeeOnBehalf.ReportingTo_ID And GeneralManager.GetCurrentUserID <> objEmployeeOnBehalf.HOD_ID Then
                    rObjRequestItem.Request_By = objEmployeeOnBehalf.ReportingTo_ID
                    rObjRequestItem.OnBehalf_By = GeneralManager.GetCurrentUserID
                End If
            End If

            Call RequestItemDB.InsertUpdateRequestItem(rObjRequestItem, objMessage)
            rObjRequestItem.Request_SysNo = objMessage.ReturnKey
            If rObjRequestItem.Request_SysNo <> "" Then
                objRequestItemDetail.Action = "INSERT"
                objRequestItemDetail.Company_Code = rObjRequestItem.Company_Code
                objRequestItemDetail.Request_SysNo = rObjRequestItem.Request_SysNo
                objRequestItemDetail.Item_Code = rObjRequestItem.Item_Code
                objRequestItemDetail.Remark = ""
                objRequestItemDetail.Quantity = "1"
                objRequestItemDetail.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
                objRequestItemDetail.RequestItemDetail_Status = GeneralManager.GetRequestItemDetailStatusActive
                objRequestItemDetail.Remark = ""
                Call RequestItemDB.InsertUpdateRequestItemDetail(objRequestItemDetail, objMessage)

                rObjRequestItem.Provider_Code = GeneralManager.GetItemProviderITCode
                rObjRequestItem.Action = "INSERT"
                rObjRequestItem.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                rObjRequestItem.Provider_Review_By = GeneralManager.GetSystemDesc
                rObjRequestItem.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                Call RequestItemDB.InsertUpdateRequestItemRemark(rObjRequestItem, objMessage)

                rObjRequestItem.Provider_Code = GeneralManager.GetItemProviderHRCode
                rObjRequestItem.Action = "INSERT"
                rObjRequestItem.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                rObjRequestItem.Provider_Review_By = GeneralManager.GetSystemDesc
                rObjRequestItem.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                Call RequestItemDB.InsertUpdateRequestItemRemark(rObjRequestItem, objMessage)

                rObjRequestItem.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode
                rObjRequestItem.Action = "INSERT"
                rObjRequestItem.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                rObjRequestItem.Provider_Review_By = GeneralManager.GetSystemDesc
                rObjRequestItem.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                Call RequestItemDB.InsertUpdateRequestItemRemark(rObjRequestItem, objMessage)

                Dim objApprovalAction As Approval
                objApprovalAction = New Approval
                objApprovalAction.Request_ID = rObjRequestItem.Request_SysNo
                objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
                objApprovalAction.Action_Remarks = ""
                objApprovalAction.Action_By = GeneralManager.GetSystemDesc
                objApprovalAction.Action_Description = GeneralManager.GetSystemDesc
                objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusNew
                objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover
                objApprovalAction.Action_Description = GeneralManager.GetAutoCreated  'Resources.Caption.AutoCreatedRequest
                objMessage = ApprovalManager.InsertRequestAction(objApprovalAction)

                ReportManager.SaveItemApprovalForm(rObjRequestItem.Request_SysNo)
            End If

            objMessage.ReturnKey = rObjRequestItem.Request_SysNo


            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

#End Region

#Region "Public Functions (Request Item Detail)"

    Public Shared Function GetRequestItemDetail(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As RequestItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item record.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objRequestItem As RequestItem = Nothing
        Try

            rObjMessage = New MessageObject()

            objRequestItem = RequestItemDB.GetRequestItemDetail(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rObjMessage)

            Return objRequestItem

        Catch ex As SqlException
            Return objRequestItem
            Throw
        End Try

    End Function

    Public Shared Function GetSubscriptionDetails(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject, Optional ItemCode As String = "") As List(Of SubscriptionItem)


        Dim lstSubscriptionItem As List(Of SubscriptionItem) = New List(Of SubscriptionItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Dim lstFilter As List(Of String) = New List(Of String)
        Try

            rObjMessage = New MessageObject()



            lstSubscriptionItem = RequestItemDB.GetSubscriptionItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage, ItemCode)

            Return lstSubscriptionItem

        Catch ex As SqlException
            Return lstSubscriptionItem
            Throw
        End Try

    End Function

    Public Shared Sub UpdateSubscriptionItem(i As SubscriptionItem, ByRef rObjMessage As MessageObject)

        Try
            RequestItemDB.UpdateSubscriptionItem(i, rObjMessage)
        Catch ex As SqlException
            Throw
        End Try

    End Sub

    Public Shared Sub Subscription_GetMaster(ItemCategoryCode As String, ByRef objMessage As MessageObject)

        Try

            Dim origRequest As HttpWebRequest = DirectCast(HttpWebRequest.Create(DeploymentManager.DeploymentConfiguration("SubscriptionAPI_URL") + "/Subscription"), HttpWebRequest)
            origRequest.Headers.Add("Authorization", DeploymentManager.DeploymentConfiguration("SubscriptionAPI_Key"))
            origRequest.ContentType = "application/json"
            origRequest.AllowAutoRedirect = False
            origRequest.Method = "GET"
            Try
                Dim origResponse = DirectCast(origRequest.GetResponse(), HttpWebResponse)
                Dim Stream As Stream = origResponse.GetResponseStream()
                Dim sr As New StreamReader(Stream, Encoding.GetEncoding("utf-8"))
                Dim str As String = sr.ReadToEnd()

                Dim JSONObj = JsonConvert.DeserializeObject(Of SubscriptionMaster)(str)
                System.Web.HttpContext.Current.Session("SubscriptionMaster") = JSONObj

                If (JSONObj.Subscription.Count > 0) Then
                    For Each i As SubscriptionItem In JSONObj.Subscription
                        i.Subscription_Subcategory_Description = (From s In JSONObj.Subscription_Subcategory
                                                                  Where s.Subscription_Subcategory_ID = i.Subscription_Subcategory_ID
                                                                  Select s.Subscription_Subcategory_Description).FirstOrDefault()
                    Next

                    RequestItemDB.InsertSubscriptionItemHead(JSONObj.Subscription, ItemCategoryCode)
                End If


            Catch ex As WebException
                objMessage.MsgBody = ex.Message
            End Try

        Catch ex As Exception
            objMessage.MsgBody = ex.Message
        End Try


    End Sub
    Public Shared Function Subscription_GetSubscribed(EmployeeID As String) As List(Of SubscriptionItem)

        Dim lstSubscriptionItem As New List(Of SubscriptionItem)
        Dim origRequest As HttpWebRequest = DirectCast(HttpWebRequest.Create(DeploymentManager.DeploymentConfiguration("SubscriptionAPI_URL") + "/UserSubscription/" + EmployeeID), HttpWebRequest)
        origRequest.Headers.Add("Authorization", DeploymentManager.DeploymentConfiguration("SubscriptionAPI_Key"))

        origRequest.ContentType = "application/json"
        origRequest.AllowAutoRedirect = False
        origRequest.Method = "GET"
        Try
            Dim origResponse = DirectCast(origRequest.GetResponse(), HttpWebResponse)
            Dim Stream As Stream = origResponse.GetResponseStream()
            Dim sr As New StreamReader(Stream, Encoding.GetEncoding("utf-8"))
            Dim str As String = sr.ReadToEnd()

            lstSubscriptionItem = JsonConvert.DeserializeObject(Of List(Of SubscriptionItem))(str)

            Dim master As SubscriptionMaster = System.Web.HttpContext.Current.Session("SubscriptionMaster")

            For Each i As SubscriptionItem In lstSubscriptionItem

                i.Subscription_Category_Description = (From s In master.Subscription_Category
                                                       Where s.Subscription_Category_ID = i.Subscription_Category_ID
                                                       Select s.Subscription_Category_Description).FirstOrDefault()

                i.Subscription_Subcategory_Description = (From s In master.Subscription_Subcategory
                                                          Where s.Subscription_Subcategory_ID = i.Subscription_Subcategory_ID
                                                          Select s.Subscription_Subcategory_Description).FirstOrDefault()

                i.Subscription_Description = (From s In master.Subscription
                                              Where s.Subscription_ID = i.Subscription_ID
                                              Select s.Subscription_Description).FirstOrDefault()
            Next


        Catch ex As WebException
        End Try

        Return lstSubscriptionItem

    End Function
    Public Shared Sub Subscription_PostSubscription(ByRef s As SubscriptionItem, ByRef objMessage As MessageObject, ByVal sqlCmd As SqlCommand)


        Try

            's.Employee_ID = objRequestItem.Employee_ID
            's.Employee_Name = objRequestItem.Employee_Name
            s.Is_Active = IIf(s.Action.ToLower = "add", "true", "false")

            'objRequestItem.RequestItemAction_Desc = IIf(s.Action.ToLower = "add", "Subscription", "Unsubscribe")

            Dim origRequest As HttpWebRequest = DirectCast(HttpWebRequest.Create(DeploymentManager.DeploymentConfiguration("SubscriptionAPI_URL") + "/UserSubscription/" + s.Employee_ID), HttpWebRequest)
            origRequest.Headers.Add("Authorization", DeploymentManager.DeploymentConfiguration("SubscriptionAPI_Key"))
            origRequest.ContentType = "application/json"
            origRequest.AllowAutoRedirect = False
            origRequest.Method = "POST"

            Dim postdata = JsonConvert.SerializeObject(s)
            origRequest.ContentLength = postdata.Length

            Dim requestWriter As StreamWriter = New StreamWriter(origRequest.GetRequestStream())
            requestWriter.Write(postdata)
            requestWriter.Close()

            Dim origResponse = DirectCast(origRequest.GetResponse(), HttpWebResponse)
            Dim Stream As Stream = origResponse.GetResponseStream()
            Dim sr As New StreamReader(Stream, Encoding.GetEncoding("utf-8"))
            Dim str As String = sr.ReadToEnd()
            s.ResponseMsg = str
            Dim rtn = JsonConvert.DeserializeObject(Of SubscriptionResponse)(str)

            If (rtn.ErrorMessage <> "") Then
                ''send email..             
                If (s.Is_Active = "true") Then
                    s.ResponseStatus = GeneralManager.getSubscriptionAPIStatusFailSubscription
                Else
                    s.ResponseStatus = GeneralManager.getSubscriptionAPIStatusFailUnsubscribe
                End If

                objMessage.MsgBody = "Unsuccessful API call to OAS: " + rtn.ErrorMessage
                objMessage.MsgCode = "Unsuccessful API call to OAS: " + rtn.ErrorMessage

            Else
                If (s.Is_Active = "true") Then
                    s.ResponseStatus = GeneralManager.getSubscriptionAPIStatusSuccessSubscription
                Else
                    s.ResponseStatus = GeneralManager.getSubscriptionAPIStatusSuccessUnsubscribe
                End If

            End If

        Catch ex As Exception
            s.ResponseMsg = ex.Message
            If (s.Is_Active = "true") Then
                s.ResponseStatus = GeneralManager.getSubscriptionAPIStatusFailSubscription
            Else
                s.ResponseStatus = GeneralManager.getSubscriptionAPIStatusFailUnsubscribe
            End If

            objMessage.MsgCode = "Unsuccessful API call to OAS: " + ex.Message
            objMessage.MsgBody = "Unsuccessful API call to OAS: " + ex.Message

        End Try

        RequestItemDB.UpdateSubscriptionItem(s, objMessage, sqlCmd)

    End Sub
    Public Shared Sub Subscription_ExitClearance(Employee_ID As String)

        Try

            Dim origRequest As HttpWebRequest = DirectCast(HttpWebRequest.Create(DeploymentManager.DeploymentConfiguration("SubscriptionAPI_URL") + "/UserSubscription/0?Emp_ID=" + Employee_ID), HttpWebRequest)
            origRequest.Headers.Add("Authorization", DeploymentManager.DeploymentConfiguration("SubscriptionAPI_Key"))
            origRequest.ContentType = "application/json"
            origRequest.AllowAutoRedirect = False
            origRequest.Method = "PUT"
            origRequest.ContentLength = 0

            Dim origResponse = DirectCast(origRequest.GetResponse(), HttpWebResponse)
            Dim Stream As Stream = origResponse.GetResponseStream()
            Dim sr As New StreamReader(Stream, Encoding.GetEncoding("utf-8"))
            Dim str As String = sr.ReadToEnd()

            Dim rtn = JsonConvert.DeserializeObject(Of SubscriptionResponse)(str)



            If (rtn.ErrorMessage <> "" And Not rtn.ErrorMessage.Contains("does not exist in any subscription")) Then
                ''send email..
            Else
                Dim s As New SubscriptionItem
                s.ResponseStatus = "EC"
                s.Employee_ID = Employee_ID
                s.Request_SysNo = ""
                s.ItemCode = ""
                s.ResponseMsg = str

                Dim objMessage As New MessageObject

                RequestItemDB.UpdateSubscriptionItem(s, objMessage)
            End If




        Catch ex As Exception

        End Try

    End Sub



    Public Shared Function GetRequestItemDetails(ByVal rStrRequestSysNo As String, ByVal rStrItemProviderCode As String, ByVal rStrItemCategoryCode As String, ByVal rStrItemColumnCode As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Records                             ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Dim lstFilter As List(Of String) = New List(Of String)
        Try

            rObjMessage = New MessageObject()

            If rStrRequestSysNo = "" Then 'NEW
                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Or
             UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage) IsNot Nothing Or
             UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Then
                    lstFilter.Add(GeneralManager.GetItemFilterCommon)
                    lstFilter.Add(GeneralManager.GetItemFilterHR)
                    lstFilter.Add(GeneralManager.GetItemFilterCS)
                End If
                If (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, rObjMessage) IsNot Nothing Or
                  UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCommon, rObjMessage) IsNot Nothing) And lstFilter.Contains(GeneralManager.GetItemFilterCommon) = False Then
                    lstFilter.Add(GeneralManager.GetItemFilterCommon)
                End If
                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterHR, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterHR) = False Then
                    lstFilter.Add(GeneralManager.GetItemFilterHR)
                End If
                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCS, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterCS) = False Then
                    lstFilter.Add(GeneralManager.GetItemFilterCS)
                End If
            Else 'EDIT

                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Or
             UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage) IsNot Nothing Or
             UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, rObjMessage) IsNot Nothing Or
             UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Then
                    lstFilter.Add(GeneralManager.GetItemFilterCommon)
                    lstFilter.Add(GeneralManager.GetItemFilterHR)
                    lstFilter.Add(GeneralManager.GetItemFilterCS)
                End If
                If (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, rObjMessage) IsNot Nothing Or
                  UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCommon, rObjMessage) IsNot Nothing) And lstFilter.Contains(GeneralManager.GetItemFilterCommon) = False Then
                    lstFilter.Add(GeneralManager.GetItemFilterCommon)
                End If
                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterHR, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterHR) = False Then
                    lstFilter.Add(GeneralManager.GetItemFilterHR)
                End If
                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCS, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterCS) = False Then
                    lstFilter.Add(GeneralManager.GetItemFilterCS)
                End If

            End If

            lstRequestItems = RequestItemDB.GetRequestItemDetails(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProviderCode, rStrItemCategoryCode, rStrItemColumnCode, lstFilter, rObjMessage, rstrSort)

            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItemDetailHistorys(ByVal rStrEmployeeID As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Records                             ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Try

            rObjMessage = New MessageObject()

            lstRequestItems = RequestItemDB.GetRequestItemDetailHistorys(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrItemCode, rObjMessage, rstrSort)

            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItemDetailsForNotification(ByVal rStrRequestSysNo As String, ByVal rStrItemProvider As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Details Records                        ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)

        Try

            rObjMessage = New MessageObject()

            lstRequestItems = RequestItemDB.GetRequestItemDetailsForNotification(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProvider, rObjMessage)

            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItemDetailsByItemForm(ByVal rStrEmployeeID As String, ByVal rStrItemFormCode As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Records                             ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Try

            rObjMessage = New MessageObject()

            lstRequestItems = RequestItemDB.GetRequestItemDetailsByItemForm(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrItemFormCode, rObjMessage, rstrSort)

            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItemDetailsForHandover(ByVal rStrRequestSysNo As String, ByVal rStrItemProvider As String,
                                                            ByVal rStrItemDetailStatus As String, ByVal rStrEmpID As String,
                                                            ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Details Records                        ---
        '-----------------------------------------------------------------------------------------
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim lstHandoverItemsSplit As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim objHandover_MobilePhone As HandoverItem = New HandoverItem()

        Try

            rObjMessage = New MessageObject()

            lstHandoverItems = RequestItemDB.GetRequestItemDetailsForHandover(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProvider, rStrItemDetailStatus, rObjMessage)

            ''why need to add mobile here?
            'objHandover_MobilePhone = HandoverItemManager.GetHandoverItemDetail_MobilePhone(CStr(lstHandoverItems.Count + 1), rStrEmpID, rObjMessage)
            'If objHandover_MobilePhone IsNot Nothing Then lstHandoverItems.Add(objHandover_MobilePhone)

            Return lstHandoverItems

        Catch ex As SqlException
            Return lstHandoverItems
            Throw
        End Try

    End Function

    Public Shared Function GetTotalRequestItemDetailsForFulfillment(ByVal rStrRequestSysNo As String, ByVal rStrItemProvider As String, ByRef rObjMessage As MessageObject) As Integer

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get total request item for fulfillment.                 ---
        '-----------------------------------------------------------------------------------------
        Try

            rObjMessage = New MessageObject()

            Return RequestItemDB.GetTotalRequestItemDetailsForFulFillment(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProvider, rObjMessage)

        Catch ex As SqlException
            Throw
        End Try

    End Function

    Public Shared Function GetTotalRequestItemDetailsForHandover(ByVal rStrRequestSysNo As String, ByVal rStrItemProvider As String, ByRef rObjMessage As MessageObject) As Integer

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Details Records                        ---
        '-----------------------------------------------------------------------------------------
        Try

            rObjMessage = New MessageObject()

            Return RequestItemDB.GetTotalRequestItemDetailsForHandover(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProvider, rObjMessage)

        Catch ex As SqlException
            Throw
        End Try

    End Function



    Public Shared Function InsertUpdateRequestItemDetail(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode



            Call RequestItemDB.InsertUpdateRequestItemDetail(rObjRequestItem, objMessage)

            objMessage.ReturnKey = rObjRequestItem.Item_Code
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function



    Public Shared Function InsertRequestItemDetailHistory(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

            Call RequestItemDB.InsertRequestItemDetailHistory(rObjRequestItem, objMessage)

            objMessage.ReturnKey = rObjRequestItem.Item_Code
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function UpdateRequestItemDetailStatus(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request Item status updating.                           ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

            Call RequestItemDB.UpdateRequestItemDetailStatus(rObjRequestItem, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function DeleteRequestItemDetails(ByVal rStrRequestSysNo As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete request item details.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()

            Call RequestItemDB.DeleteRequestItemDetails(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function CheckItemUsedInRequest(ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check if item has been handed over.                              ---
        '-----------------------------------------------------------------------------------------

        Try

            CheckItemUsedInRequest = RequestItemDB.CheckItemUsedInRequest(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rObjMessage)

        Catch ex As SqlException

            Throw
        End Try

    End Function

    Public Shared Function CheckBankTokenRequestDetailFulfilled(ByVal rStrRequestSysNo As String, ByVal rStrEntityGroupCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check if item has been handed over.                              ---
        '-----------------------------------------------------------------------------------------

        Try

            CheckBankTokenRequestDetailFulfilled = RequestItemDB.CheckBankTokenRequestDetailFulfilled(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrEntityGroupCode, rObjMessage)

        Catch ex As SqlException

            Throw
        End Try

    End Function

    Public Shared Function CheckRequiredTopManagementApproval(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check if item has been handed over.                              ---
        '-----------------------------------------------------------------------------------------

        Try

            CheckRequiredTopManagementApproval = RequestItemDB.CheckRequiredTopManagementApproval(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)

        Catch ex As SqlException

            Throw
        End Try

    End Function

#End Region

#Region "Public Functions (Request Item Remark)"
    Public Shared Function GetRequestItemRemark(ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByRef rObjMessage As MessageObject) As RequestItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item record.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objRequestItem As RequestItem = Nothing
        Try

            rObjMessage = New MessageObject()

            objRequestItem = RequestItemDB.GetRequestItemRemark(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrProviderCode, rObjMessage)

            Return objRequestItem

        Catch ex As SqlException
            Return objRequestItem
            Throw
        End Try

    End Function

    Public Shared Function GetRequestItemRemarks(ByVal rStrRequestSysNo As String, ByVal rStrReviewStatus As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Request Item Records                             ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Try

            rObjMessage = New MessageObject()

            lstRequestItems = RequestItemDB.GetRequestItemRemarks(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrReviewStatus, rObjMessage)

            Return lstRequestItems

        Catch ex As SqlException
            Return lstRequestItems
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

            Call RequestItemDB.InsertUpdateRequestItemRemark(rObjRequestItem, objMessage)

            objMessage.ReturnKey = rObjRequestItem.Provider_Code
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    'Public Shared Function InsertUpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem, ByVal rStrEmpID As String, ByVal rStrEmpName As String, ByVal rObjApproval As Approval) As MessageObject

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section performs Request insertion.                              ---
    '  '-----------------------------------------------------------------------------------------

    '  Dim objLocking As Locking = Nothing
    '  Dim objMessage As MessageObject = Nothing

    '  Try

    '    objMessage = New MessageObject()
    '    rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    If rObjApproval IsNot Nothing Then
    '      rObjApproval.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
    '      If LCase(rObjApproval.Action_Description).Contains("reject") Then
    '        rObjApproval.Next_Status = GeneralManager.GetRequestStatusRejected
    '      Else : rObjApproval.Next_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
    '      End If

    '    End If

    '    Dim lstRequestItem As New List(Of RequestItem)
    '    lstRequestItem.Add(rObjRequestItem)
    '    Call RequestItemDB.InsertUpdateRequestItemRemarks(lstRequestItem, objMessage, rObjApproval)

    '    'objMessage = ApprovalManager.InsertRequestAction(rObjApproval)
    '    ReportManager.SaveItemApprovalForm(rObjRequestItem.Request_SysNo)

    '    If rObjRequestItem.Provider_Review_By <> GeneralManager.GetSystemDesc And rObjRequestItem.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending And rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Then
    '      ItemProviderReviewManager.SendEmailItemReviewToItemProvider(rObjRequestItem, rStrEmpID, rStrEmpName)
    '    End If
    '    If objMessage Is Nothing Then objMessage = New MessageObject
    '    objMessage.ReturnKey = rObjRequestItem.Provider_Code
    '    Return objMessage

    '  Catch ex As SqlException
    '    Return objMessage
    '    Throw
    '  End Try

    'End Function

    Public Shared Function InsertUpdateRequestItemRemarks(ByVal rLstRequestItem As List(Of RequestItem), ByVal rStrEmpID As String, ByVal rStrEmpName As String, Optional ByVal rObjApproval As Approval = Nothing) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request item remark insertion.                          ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim strRequestSysNo As String = ""
        Try

            objMessage = New MessageObject()

            If rObjApproval IsNot Nothing Then
                rObjApproval.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
                If LCase(rObjApproval.Action_Description).Contains("reject") Then
                    rObjApproval.Next_Status = GeneralManager.GetRequestStatusRejected
                Else : rObjApproval.Next_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
                End If
            End If

            For Each objRequestItem In rLstRequestItem
                objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            Next

            If rLstRequestItem.Count > 0 Then
                'get request sysno
                strRequestSysNo = rLstRequestItem(0).Request_SysNo

                'process all item remarks
                Call RequestItemDB.InsertUpdateRequestItemRemarks(rLstRequestItem, objMessage, rObjApproval)

                If objMessage.MsgCode = "" Then
                    'update item approval form
                    ReportManager.SaveItemApprovalForm(strRequestSysNo)

                    'notify item provider
                    For Each objRequestItem In rLstRequestItem
                        If objRequestItem.Provider_Review_By <> GeneralManager.GetSystemDesc And objRequestItem.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending And objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Then
                            ItemProviderReviewManager.SendEmailItemReviewToItemProvider(objRequestItem, rStrEmpID, rStrEmpName)
                        End If
                    Next
                End If
            End If

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteRequestItemRemarks(ByVal rStrRequestSysNo As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete request item details.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()

            Call RequestItemDB.DeleteRequestItemRemarks(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function UpdateRequestItemRemarksStatus(ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByVal rStrStatus As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete request item details.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()

            Call RequestItemDB.UpdateRequestItemRemarksStatus(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrProviderCode, rStrStatus, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

#End Region


#Region "Public Functions (Request Item Bank Token)"


    Public Shared Function GetBankTokenGroupList(ByVal rStrBankCode As String, ByVal rStrCompanyName As String,
                                                  ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim lstBankTokenRequestItem As List(Of RequestItem) = Nothing

        rObjMessage = New MessageObject()

        Try

            lstBankTokenRequestItem = RequestItemDB.GetBankTokenGroupList(GeneralManager.GetCurrentCompanyCode, rStrBankCode, rStrCompanyName, rStrSort, rObjMessage)
            Return lstBankTokenRequestItem

        Catch ex As SqlException
            Return lstBankTokenRequestItem
            Throw
        End Try

    End Function

    Public Shared Function GetBankTokenBankList(ByVal rStrOrgStructCode As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing
        Try
            objMessage = New MessageObject()

            dtsThis = RequestItemDB.GetBankTokenBankList(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)
            Return dtsThis
        Catch ex As SqlException
            Return dtsThis
            Throw
        End Try

    End Function

    Public Shared Function GetBankTokenCompanyList(ByVal rStrRequestSysNo As String, ByVal rStrBankTokenBankCode As String,
                                                   ByVal rStrBankTokenCompanyGroup As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing
        Try

            objMessage = New MessageObject()

            dtsThis = RequestItemDB.GetBankTokenCompanyList(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrBankTokenBankCode, rStrBankTokenCompanyGroup, objMessage)
            Return dtsThis
        Catch ex As SqlException
            Return dtsThis
            Throw
        End Try
    End Function

    Public Shared Function GetBankTokenRequestList(ByVal rStrRequestSysNo As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim lstBankTokenRequestItem As List(Of RequestItem) = Nothing

        objMessage = New MessageObject()
        Try
            lstBankTokenRequestItem = RequestItemDB.GetBankTokenRequestList(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, "", objMessage)
            Return lstBankTokenRequestItem
        Catch ex As SqlException
            Return lstBankTokenRequestItem
            Throw
        End Try
    End Function

    Public Shared Function GetBankTokenGroupRequestList(ByVal rStrRequestSysNo As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim lstBankTokenRequestItem As List(Of RequestItem) = Nothing

        objMessage = New MessageObject()
        Try
            lstBankTokenRequestItem = RequestItemDB.GetBankTokenGroupRequestList(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)
            Return lstBankTokenRequestItem
        Catch ex As SqlException
            Return lstBankTokenRequestItem
            Throw
        End Try
    End Function

    Public Shared Function GetHistoryBankTokenRequestList(ByVal rStrRequestSysNo As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim lstBankTokenRequestItem As List(Of RequestItem) = Nothing

        objMessage = New MessageObject()
        Try
            lstBankTokenRequestItem = RequestItemDB.GetHistoryBankTokenRequestList(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)
            Return lstBankTokenRequestItem
        Catch ex As SqlException
            Return lstBankTokenRequestItem
            Throw
        End Try
    End Function

    Public Shared Function GetPreviousBankTokenRequestList(ByVal rStrRequestSysNo As String) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim lstBankTokenRequestItem As List(Of RequestItem) = Nothing

        objMessage = New MessageObject()
        Try
            lstBankTokenRequestItem = RequestItemDB.GetPreviousBankTokenRequestList(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)
            Return lstBankTokenRequestItem
        Catch ex As SqlException
            Return lstBankTokenRequestItem
            Throw
        End Try
    End Function

    Public Shared Function GetPreviousBankTokenRequestSysNo(ByVal rStrEmpID As String, ByVal rStrLastRequestSysNo As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objMessage As MessageObject = Nothing
        Dim strResult As String = ""

        objMessage = New MessageObject()
        Try
            strResult = RequestItemDB.GetPreviousBankTokenRequestSysNo(GeneralManager.GetCurrentCompanyCode, rStrLastRequestSysNo, rStrEmpID, objMessage)
            Return strResult
        Catch ex As SqlException
            Return strResult
            Throw
        End Try
    End Function

    Public Shared Function GetBankTokenBank(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As RequestItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objBank As RequestItem = Nothing

        Try

            rObjMessage = New MessageObject()
            objBank = RequestItemDB.GetBankTokenBank(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
            Return objBank

        Catch ex As Exception
            Return objBank
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateRequestItemBankToken(ByVal rObjRequestItem As RequestItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

            Call RequestItemDB.InsertUpdateRequestItemBankToken(rObjRequestItem, objMessage)

            objMessage.ReturnKey = rObjRequestItem.Item_Code
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteRequestItemBankTokens(ByVal rStrRequestSysNo As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete request item details.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()

            Call RequestItemDB.DeleteRequestItemBankTokens(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

#End Region

#Region "Public Functions (Request Fulfillment)"

    Public Shared Function GetRequestItemListForFulFillment(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                                 ByVal rStrItemCode As String, ByVal rStrItemDesc As String,
                                                 ByVal rStrRequestStatus As String, ByVal rStrRequestDetailStatus As String,
                                                 ByVal rBlnFilterByItemProvider As Boolean, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Item list for fulfillment.                                               ---
        '-----------------------------------------------------------------------------------------



        Dim dtsThis As DataSet = Nothing

        rObjMessage = New MessageObject()
        Try
            dtsThis = RequestItemDB.GetRequestItemListForFulFillment(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrItemCode, rStrItemDesc, rStrRequestStatus,
                                                               rStrRequestDetailStatus, rBlnFilterByItemProvider, rObjMessage, rStrSort)

            Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
            Dim objGroupBTPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)


            For Each Row As DataRow In dtsThis.Tables(0).Rows
                If (Row("Item_Code").ToString() = "BTOKEN") Then
                    Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(Row("Request_SysNo").ToString(), rObjMessage)

                    If (BankTokenRequestType = "Non-Payroll" And objGroupBTNPayroll Is Nothing And objGroupBTPayroll IsNot Nothing) Then
                        Row.Delete()
                    ElseIf (BankTokenRequestType = "Payroll" And objGroupBTNPayroll IsNot Nothing And objGroupBTPayroll Is Nothing) Then
                        Row.Delete()
                    End If

                End If
            Next



            Return dtsThis
        Catch ex As SqlException
            Return dtsThis
            Throw
        End Try
    End Function


    Public Shared Function GetItemFulFillment(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet


        Dim dtsThis As DataSet = Nothing

        rObjMessage = New MessageObject()
        Try
            dtsThis = RequestItemDB.GetItemFulFillment(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID,
                                                       GeneralManager.GetRequestItemDetailStatusFulfilled, False, rObjMessage)
            Return dtsThis
        Catch ex As SqlException
            Return dtsThis
            Throw
        End Try
    End Function

    Public Shared Function SendEmailRequestItemFulfillment(ByVal rObjRequestItem As RequestItem) As MessageObject
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strDesc As String = ""
        Dim strEmailCC As String = ""
        Dim lstRequestItemDetail As List(Of RequestItem)
        Dim blnFlag As Boolean = False
        Dim objMessage As MessageObject = New MessageObject
        strEmailFrom = GeneralManager.GetEmailAddress

        strEmailRecepient = ""

        Dim objEmp As Employee = Nothing
        objEmp = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, objMessage)
        If objMessage.MsgCode <> "" Then Return objMessage

        Dim lstEmp As List(Of Employee)
        lstEmp = EmployeeManager.GetEmployeeEmails(rObjRequestItem.Employee_ID, objMessage, "")
        If lstEmp.Count > 0 Then
            If strEmailRecepient = "" Then
                strEmailRecepient = lstEmp.Item(0).Email.Trim
            Else
                strEmailRecepient = strEmailRecepient & ";" & lstEmp.Item(0).Email.Trim
            End If
        End If
        '2017.11.07 Fix send employee email only to primary email
        'For Each objEmpEmail As Employee In lstEmp
        '  strEmailRecepient = strEmailRecepient & objEmpEmail.Email & ";"
        'Next

        Dim objItem As Item = ItemManager.GetItem(rObjRequestItem.Item_Code, objMessage)
        Dim objItemCategory As Item = ItemManager.GetItemCategory(objItem.Category_Code, objMessage)
        Dim objMaster As Master = MasterManager.GetMaster(objItemCategory.ItemProvider_Code, "SYSITEMPROVIDER", objMessage)

        strEmailCC = ""
        If objItemCategory.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
            strEmailCC = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
        ElseIf objItemCategory.ItemProvider_Code = GeneralManager.GetItemProviderHRCode Then
            strEmailCC = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
        ElseIf objItemCategory.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then
            strEmailCC = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage, rObjRequestItem.Request_SysNo)
        End If
        Dim objCurrentUser As User = Nothing
        objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequestFulfillmentNotificationSubject")

        strEmailSubject = strEmailSubject.Replace("<Employee_ID>", rObjRequestItem.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmp.Employee_Name)

        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequestFulfillmentNotificationMessage")

        strEmailMessage = strEmailMessage.Replace("<Employee_Name>", objEmp.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<Request_RefNo>", rObjRequestItem.Request_RefNo)
        strEmailMessage = strEmailMessage.Replace("<LastUpdated_By_Name>", objCurrentUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<LastUpdated_Date>", rObjRequestItem.LastUpdated_Date)
        strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc>", objMaster.Description)

        strDesc = objItem.Desc & " (" & Replace(rObjRequestItem.BankToken_RefNo, "<br/>", " ,") & ") "

        If (objItem.Code.Contains(GeneralManager.getSubscriptionCategoryCode)) Then
            strDesc = objItem.Desc & " (" & rObjRequestItem.RequestItemAction_Desc & ")"
        ElseIf objItem.Code <> GeneralManager.GetItemBankTokenPhysical Then
            strDesc = rObjRequestItem.RequestItemAction_Desc & " " & objItem.Desc
        ElseIf rObjRequestItem.BankToken_RefNo <> "" Then
            strDesc = objItem.Desc & " (" & rObjRequestItem.BankToken_RefNo & ") "
        Else
            strDesc = objItem.Desc
        End If


        strEmailMessage = strEmailMessage.Replace("<Item_Description>", strDesc)
        'strEmailMessage = strEmailMessage.Replace("<Request_Action>", rObjRequestItem.RequestItemAction_Desc)
        strEmailMessage = strEmailMessage.Replace("<Remark>", rObjRequestItem.Fulfillment_Remark)

        Dim strRequestItemHeaderEN As String = ""
        Dim strRequestItemHeaderOT As String = ""
        Dim strRequestItemDetail As String = ""
        If rObjRequestItem.Item_Code = GeneralManager.GetItemBankTokenNonPhysical Then
            lstRequestItemDetail = RequestItemManager.GetBankTokenRequestList(rObjRequestItem.Request_SysNo)
            strRequestItemHeaderEN = "<table border='1' width='850px' cellpadding='4' cellspacing='0'> <tr> <th>" & GeneralManager.GetGlobalResourceObject("Caption", "Bank", GeneralManager.GetENLanguage) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Location", GeneralManager.GetENLanguage) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "CompanyGroup", GeneralManager.GetENLanguage) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Company", GeneralManager.GetENLanguage) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "AccessRights", GeneralManager.GetENLanguage) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Action", GeneralManager.GetENLanguage) & "</th></tr>"
            strRequestItemHeaderOT = "<table border='1' width='850px' cellpadding='4' cellspacing='0'> <tr> <th>" & GeneralManager.GetGlobalResourceObject("Caption", "Bank", GeneralManager.GetUserCulture) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Location", GeneralManager.GetUserCulture) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "CompanyGroup", GeneralManager.GetUserCulture) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Company", GeneralManager.GetUserCulture) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "AccessRights", GeneralManager.GetUserCulture) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Action", GeneralManager.GetUserCulture) & "</th></tr>"

            For Each objRequestItem As RequestItem In lstRequestItemDetail
                If objRequestItem.BankToken_Status_Code <> GeneralManager.GetRequestItemBankTokenStatusNoChange Then
                    strRequestItemDetail = strRequestItemDetail + "<tr><td><Bank_Desc></td><td><Location></td><td><Company_Group></td><td><Company></td><td><Access_Right></td><td><Action></td></tr>"
                    strRequestItemDetail = strRequestItemDetail.Replace("<Bank_Desc>", objRequestItem.BankToken_Bank_Desc)
                    strRequestItemDetail = strRequestItemDetail.Replace("<Location>", objRequestItem.BankToken_BankLocation_Code)
                    strRequestItemDetail = strRequestItemDetail.Replace("<Company_Group>", objRequestItem.BankToken_CompanyGroup_Desc)
                    strRequestItemDetail = strRequestItemDetail.Replace("<Company>", objRequestItem.BankToken_Company_Desc)
                    strRequestItemDetail = strRequestItemDetail.Replace("<Access_Right>", objRequestItem.BankToken_AccessRight_Desc)
                    strRequestItemDetail = strRequestItemDetail.Replace("<Action>", objRequestItem.BankToken_Status_Desc)

                End If
            Next
            strRequestItemDetail = strRequestItemDetail + "</table>"
        End If
        strEmailMessage = strEmailMessage.Replace("<RequestItem_Detail>", strRequestItemHeaderEN & strRequestItemDetail)
        strEmailMessage = strEmailMessage.Replace("<RequestItem_Detail2>", strRequestItemHeaderOT & strRequestItemDetail)

        Dim lstParameters As Dictionary(Of String, String) = New Dictionary(Of String, String)()
        lstParameters.Add("ParaRequestSysNo", rObjRequestItem.Request_SysNo)
        lstParameters.Add("ParaItemCode", rObjRequestItem.Item_Code)
        If Not String.IsNullOrEmpty(rObjRequestItem.BankToken_SysNo) Then lstParameters.Add("ParaItemSysNo", rObjRequestItem.BankToken_SysNo)


        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ReportManager.GetReportFile("Fulfillment_" & rObjRequestItem.Request_RefNo, "REQUESTFULFILLMENT_FORM", lstParameters)

        If strEmailRecepient <> "" Then
            If objApprovalForm Is Nothing Then
                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequestItem.Request_RefNo)
            Else
                GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequestItem.Request_RefNo)
            End If
        End If



        Return objMessage
    End Function




#End Region

#Region "Public Functions (Processing Request)"

    Public Shared Function GetRequestItemForProcessing(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                            ByVal rStrReportingToName As String, ByVal rStrHODName As String, ByVal rStrItemProvider As String,
                                            ByVal rStrRequestRefNo As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                            ByVal rStrUserID As String, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Item list for fulfillment.                                               ---
        '-----------------------------------------------------------------------------------------



        Dim lstRequestItem As List(Of RequestItem) = Nothing

        rObjMessage = New MessageObject()
        Try
            lstRequestItem = RequestItemDB.GetRequestItemForProcessing(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName,
                                                   rStrReportingToName, rStrHODName, rStrItemProvider, rStrRequestRefNo, rStrDateFrom, rStrDateTo,
                                                   rStrUserID, rStrSort, rObjMessage)
            Return lstRequestItem
        Catch ex As SqlException
            Return lstRequestItem
            Throw
        End Try
    End Function

#End Region


#Region "Public Functions (Employee Item)"

    Public Shared Function GetEmployeeItemStatus(ByVal rStrEmployeeID As String, ByVal rStrItemProviderCode As String,
                                                 ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Item list for fulfillment.                                               ---
        '-----------------------------------------------------------------------------------------



        Dim lstRequestItem As List(Of RequestItem) = Nothing

        rObjMessage = New MessageObject()
        Try
            lstRequestItem = RequestItemDB.GetEmployeeItemStatus(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrItemProviderCode, rStrSort, rObjMessage)
            Return lstRequestItem
        Catch ex As SqlException
            Return lstRequestItem
            Throw
        End Try
    End Function


    Public Shared Function GetEmployeeItemStatusSummary(ByVal rStrEmployeeID As String, ByVal rStrItemProviderCode As String,
                                                 ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Item list for fulfillment.                                               ---
        '-----------------------------------------------------------------------------------------



        Dim lstRequestItem As List(Of RequestItem) = Nothing

        rObjMessage = New MessageObject()
        Try
            lstRequestItem = RequestItemDB.GetEmployeeItemStatusSummary(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrItemProviderCode, rStrSort, rObjMessage)
            Return lstRequestItem
        Catch ex As SqlException
            Return lstRequestItem
            Throw
        End Try
    End Function

#End Region

#Region "Functions (Email)"

    Public Shared Sub SendEmailToTopMgmt(ByVal rObjRequestItem As RequestItem, ByVal rObjApproval As Approval, ByVal rObjMessage As MessageObject, Optional ByVal rStrEmailPrefix As String = "")
        '--- Send e-Mail 'Approval to' to first approver (Top Mgmt)
        Dim strEmailFrom As String
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strApproverName As String = ""
        Dim strDomainURL As String = ""
        Dim strRequesterID As String = ""
        Dim strRequesterEmail As String = ""
        Dim strRequesterName As String = ""
        Dim strRequesterHOD As String = ""
        Dim lstCC As New List(Of String)
        Dim objUser As User
        Dim blnRequesterItemProvider As Boolean = False

        '--- Send email request for approval to the approver

        'Dim objRequester As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Request_By, rObjMessage)
        'Dim objEmployeeHODChecking As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, rObjMessage)

        '--- get Requester
        Dim objRequester As Employee = Nothing
        If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
            blnRequesterItemProvider = True
            strRequesterID = rObjRequestItem.OnBehalf_By
        Else
            strRequesterID = rObjRequestItem.Request_By
        End If
        objRequester = EmployeeManager.GetEmployee(strRequesterID, rObjMessage)
        If objRequester IsNot Nothing Then
            strRequesterName = objRequester.Employee_Name
            strRequesterHOD = objRequester.HOD_ID
        Else
            Dim objRequesterUser = UserManager.GetUser(strRequesterID, rObjMessage)
            strRequesterName = objRequesterUser.User_Name
        End If

        '--- get HOD
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, rObjMessage)
        Dim objHODUser As User = Nothing
        If blnRequesterItemProvider Then
            objHODUser = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            objHODUser = UserManager.GetUser(strRequesterHOD, rObjMessage)
        End If

        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the recepient
        objUser = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
        strEmailRecepient = objUser.Email
        strApproverName = objUser.User_Name

        '--- Get delegatee's email
        'Dim objHODUser As User = UserManager.GetUser(objRequester.HOD_ID, rObjMessage)
        Dim lstDelegation As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjApproval.Approver1_ID, rObjMessage)
        If lstDelegation.Count = 0 Then
            lstCC.Add(objHODUser.Email)
        Else
            lstCC.AddRange((From obj In lstDelegation Select obj.Delegatee_Email).ToList())
        End If

        '--- HOD request for employee, CC to RSV
        If objEmployee IsNot Nothing Then
            If rObjRequestItem.Request_By = objEmployee.HOD_ID Then
                Dim objRSV As User = UserManager.GetUser(objEmployee.ReportingTo_ID, rObjMessage)
                If objRSV IsNot Nothing Then lstCC.Add(objRSV.Email)
            End If
        End If

        '--- Get CC
        strEmailCC = String.Join(";", lstCC)

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalSubject")



        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
        strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

        'Replace the following with actual values 
        strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.User_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.User_Name)

        '--- Get the content of the Email template.
        If GeneralManager.GetApplyEPS Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage_EPS")
            Dim objUAMRequest As New UAMRequestParameter
            With objUAMRequest
                .EmpID = rObjApproval.User_ID
                .EmpName = rObjApproval.User_Name
                .RequestNo = rObjRequestItem.Request_SysNo
                .RequestStatus = rObjRequestItem.Request_Status
                .RequestForm = rObjRequestItem.Request_RefNo
                .RequestCategory = rObjRequestItem.Request_Category
                .RequesterName = strRequesterName
            End With
            EPSManager.SetEPSEmailLink(strEmailMessage, rStrEmailPrefix, strEmailSubject, objUAMRequest, rObjMessage)
        Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage")
        End If

        strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
        strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", rObjRequestItem.Request_RefNo)
        strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
        strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
        strEmailMessage = strEmailMessage.Replace("<RequesterName>", strRequesterName)

        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, rObjMessage)
        If objApprovalForm IsNot Nothing Then
            rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                                 strEmailCC, strEmailSubject, strEmailMessage,
                                                                 objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                                 GeneralManager.GetTransTypeRequest, rObjRequestItem.Request_RefNo, rStrEmailPrefix)
        Else
            rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   GeneralManager.GetTransTypeRequest, rObjRequestItem.Request_RefNo, rStrEmailPrefix)
        End If
    End Sub

    Public Shared Sub SendEmailToItemProvider(ByVal rObjRequestItem As RequestItem, ByVal rObjApproval As Approval, ByVal rObjMessage As MessageObject)
        '--- Send Email to Item Provider

        Dim strEmailFrom As String
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strApproverName As String = ""
        Dim lstCC As New List(Of String)
        Dim lstUser As List(Of User)

        Dim strRequestRefNo As String = rObjRequestItem.Request_RefNo
        Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rObjRequestItem.Request_SysNo & "&eid=" & rObjRequestItem.Employee_ID

        '--- Check Corp Sec Items Included
        Dim lstRequestItemDetails As List(Of RequestItem) = New List(Of RequestItem)
        lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, rObjMessage)

        '--- Get employee obj
        Dim objRequester As User = Nothing
        If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
            objRequester = UserManager.GetUser(rObjRequestItem.OnBehalf_By, rObjMessage)
        Else
            objRequester = UserManager.GetUser(rObjRequestItem.Request_By, rObjMessage)
        End If
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, rObjMessage)

        Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER", String.Empty).Tables(0)
        Dim strItemProviderTypeEN As String = ""
        Dim strItemProviderTypeOT As String = ""

        If lstRequestItemDetails.Count > 0 Then

            '--- 'Follow up' email to (Corporate secretary)
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recepient
            lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderCorporateSecretaryCode, rObjMessage, "", GeneralManager.GetStatusActive)

            Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(rObjRequestItem.Request_SysNo, rObjMessage)

            If (BankTokenRequestType = "Non-Payroll") Then

                For Each objTopMgmt In lstUser.ToList
                    Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(objTopMgmt.User_ID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
                    If (objGroupBTNPayroll Is Nothing) Then
                        lstUser.Remove(objTopMgmt)
                    End If
                Next


            ElseIf (BankTokenRequestType = "Payroll") Then

                For Each objTopMgmt In lstUser.ToList
                    Dim objGroupBTPayroll As User = UserManager.GetUserGroup(objTopMgmt.User_ID, GeneralManager.GetGroupBTPayroll, rObjMessage)
                    If (objGroupBTPayroll Is Nothing) Then
                        lstUser.Remove(objTopMgmt)
                    End If
                Next

            End If

            strEmailRecepient = String.Join(";", (From obj In lstUser Select obj.Email).ToList())

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")
            '--- Get the content of the Email template.
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")

            'objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
            strItemProviderTypeEN = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderCorporateSecretaryCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            strItemProviderTypeOT = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderCorporateSecretaryCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)
            strEmailMessage = strEmailMessage.Replace("<Requester>", objRequester.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", strItemProviderTypeEN)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType2>", strItemProviderTypeOT)
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)
            strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
            strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            Dim objApprovalForm As Approval = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, rObjMessage)
            If objApprovalForm IsNot Nothing Then
                GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                       strEmailCC, strEmailSubject, strEmailMessage,
                                                       objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                       GeneralManager.GetTransTypeRequest, strRequestRefNo)
            Else
                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                         strEmailCC, strEmailSubject, strEmailMessage,
                                         GeneralManager.GetTransTypeRequest, strRequestRefNo)
            End If

        End If

        '--- Check IT item included
        lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderITCode, rObjMessage)
        If lstRequestItemDetails.Count > 0 Then

            '--- 'Follow up' email to (IT Helpdesk)
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recepient
            lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderITCode, rObjMessage, "", GeneralManager.GetStatusActive)
            strEmailRecepient = String.Join(";", (From obj In lstUser Select obj.Email).ToList())

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")

            '--- Get the content of the Email template.
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")

            strItemProviderTypeEN = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderITCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            strItemProviderTypeOT = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderITCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Requester>", objRequester.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", strItemProviderTypeEN)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType2>", strItemProviderTypeOT)
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
            strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            Dim objApprovalForm As Approval = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, rObjMessage)
            If objApprovalForm IsNot Nothing Then
                GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                       strEmailCC, strEmailSubject, strEmailMessage,
                                                       objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                       GeneralManager.GetTransTypeRequest, strRequestRefNo)
            Else
                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                         strEmailCC, strEmailSubject, strEmailMessage,
                                         GeneralManager.GetTransTypeRequest, strRequestRefNo)
            End If

        End If

        '--- Check Admin item include
        lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderHRCode, rObjMessage)
        If lstRequestItemDetails.Count > 0 Then
            '--- 'Follow up' email to (HR Admin)
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recepient
            lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderHRCode, rObjMessage, "", GeneralManager.GetStatusActive)
            strEmailRecepient = String.Join(";", (From obj In lstUser Select obj.Email).ToList())

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")
            '--- Get the content of the Email template.
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")

            strItemProviderTypeEN = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderHRCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            strItemProviderTypeOT = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = GeneralManager.GetItemProviderHRCode And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

            'Replace the following with actual values

            strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Requester>", objRequester.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", strItemProviderTypeEN)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType2>", strItemProviderTypeOT)
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
            strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            Dim objApprovalForm As Approval = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, rObjMessage)
            If objApprovalForm IsNot Nothing Then
                GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                       strEmailCC, strEmailSubject, strEmailMessage,
                                                       objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                       GeneralManager.GetTransTypeRequest, strRequestRefNo)
            Else
                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                         strEmailCC, strEmailSubject, strEmailMessage,
                                         GeneralManager.GetTransTypeRequest, strRequestRefNo)
            End If

        End If
    End Sub

    Public Shared Sub SendEmailToRequesterApprovedRequest(ByVal rObjRequestItem As RequestItem, ByVal rObjApproval As Approval, ByVal rObjMessage As MessageObject)
        '--- Send Email to Requester (Approved Request)

        Dim strEmailFrom As String
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strApproverName As String = ""
        Dim strDomainURL As String = ""
        Dim strRequestRefNo As String = rObjRequestItem.Request_RefNo
        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim strApprover1_IDByName As String = ""
        Dim strRequesterID As String = ""
        Dim strRequesterEmail As String = ""
        Dim strRequesterName As String = ""
        Dim strRequesterHOD As String = ""
        Dim objRequester As Employee = Nothing
        Dim blnRequesterItemProvider As Boolean = False
        Dim objUser As User
        Dim blnShowTopManagement As Boolean = RequestItemManager.CheckRequiredTopManagementApproval(rObjRequestItem.Request_SysNo, rObjMessage)


        '--- get Requester
        If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
            blnRequesterItemProvider = True
            strRequesterID = rObjRequestItem.OnBehalf_By
        Else
            strRequesterID = rObjRequestItem.Request_By
        End If
        objRequester = EmployeeManager.GetEmployee(strRequesterID, rObjMessage)
        If objRequester IsNot Nothing Then
            strRequesterName = objRequester.Employee_Name
            strRequesterHOD = objRequester.HOD_ID
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strRequesterEmail = objRequester.Employee_Email
            strRequesterEmail = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, rObjMessage)
        Else
            Dim objRequesterUser = UserManager.GetUser(strRequesterID, rObjMessage)
            strRequesterName = objRequesterUser.User_Name
            strRequesterEmail = objRequesterUser.Email
        End If

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, rObjMessage)
        'Dim objUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, rObjMessage)
        '--- get HOD
        Dim objHODUser As User = Nothing
        If blnRequesterItemProvider Then
            objHODUser = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            objHODUser = UserManager.GetUser(strRequesterHOD, rObjMessage)
        End If

        If rObjApproval.Approver1_ID <> "" Then
            Dim objUser2 As User = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            strApprover1_IDByName = objUser2.User_Name
        End If

        Dim dictApproval As Dictionary(Of String, String) = GetApprovalInfo(rObjRequestItem, rObjApproval, rObjMessage)
        If dictApproval IsNot Nothing Then
            dictApproval.TryGetValue("HODID", strHODID)
            dictApproval.TryGetValue("HODName", strHODName)
            dictApproval.TryGetValue("HODDate", strHODDate)
            dictApproval.TryGetValue("HODRemark", strHODRemark)
            dictApproval.TryGetValue("TopManagementID", strTopManagementID)
            dictApproval.TryGetValue("TopManagementName", strTopManagementName)
            dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
            dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
        End If

        '--- Get from
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the recepient 
        strEmailRecepient = strRequesterEmail

        '--- CC to RSV
        If objEmployee IsNot Nothing Then
            If rObjRequestItem.Request_By <> objEmployee.ReportingTo_ID Then
                objUser = UserManager.GetUser(objEmployee.ReportingTo_ID, rObjMessage)
                If objUser IsNot Nothing Then strEmailCC = objUser.Email
            End If
        End If

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestApprovedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestApprovedMessage")

        'Replace the following with actual values 
        strEmailSubject = strEmailSubject.Replace("<App>", rObjApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Requester>", strRequesterName)
        strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
        strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
        strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rObjMessage)

        'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
        '--- HOD Approval
        If rObjRequestItem.Request_Category = GeneralManager.GetRequestBankToken And rObjRequestItem.Request_Status = "H" Then
            If strHODID = "N.A." Or strHODID = "-" Then
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestFirstLevelApproverInfo", GeneralManager.GetENLanguage))
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestFirstLevelApproverInfo"))
                strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strTopManagementName)
                strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
                strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rObjRequestItem.Remark)
                strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
                strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
            Else
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestCorpSecApproverInfo", GeneralManager.GetENLanguage))
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestCorpSecApproverInfo"))
                strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objHODUser.User_ID = strHODID, objHODUser.User_Name, strHODName))
                strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
                strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)
                strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strTopManagementName)
                strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
                strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rObjRequestItem.Remark)
                strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
                strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
            End If


        ElseIf strTopManagementName = "N.A." Or strTopManagementName = "-" Then
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & IIf(rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval, GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), ""))
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & IIf(rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval, GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"), ""))
            strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objHODUser.User_ID = strHODID, objHODUser.User_Name, objHODUser.User_Name & " (via " & objUser.User_Name & ")"))
            strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rObjRequestItem.Remark)
            If Not blnShowTopManagement Then
                strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
                strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
            End If
        Else
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestFirstLevelApproverInfo", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestFirstLevelApproverInfo"))
            strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objHODUser.User_ID = strHODID, objHODUser.User_Name, strHODName))
            strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
            strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)
            strEmailMessage = strEmailMessage.Replace("<Approver1ID>", IIf(rObjApproval.Approver1_ID = strTopManagementID, strApprover1_IDByName, strTopManagementName))
            strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rObjRequestItem.Remark)
            strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage), "")
            strEmailMessage = strEmailMessage.Replace(GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetCultureCode), "")
        End If
        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, rObjMessage)
        If objApprovalForm IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                   GeneralManager.GetTransTypeRequest, strRequestRefNo)
        Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                     strEmailCC, strEmailSubject, strEmailMessage,
                                     GeneralManager.GetTransTypeRequest, strRequestRefNo)
        End If
    End Sub

    Public Shared Sub SendEmailToRequesterRejectedRequest(ByVal rObjRequestItem As RequestItem, ByVal rObjApproval As Approval, ByVal rObjMessage As MessageObject)
        '--- HOD/Top Management/CorpSec Rejected
        '--- Send Email to Requester (Rejected Request)

        Dim strEmailFrom As String
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strApproverName As String = ""
        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim strDomainURL As String = ""
        Dim strRequestRefNo As String = rObjRequestItem.Request_RefNo
        Dim strApprover1_IDByName As String = ""
        Dim strRequesterID As String = ""
        Dim strRequesterEmail As String = ""
        Dim strRequesterName As String = ""
        Dim strRequesterHOD As String = ""
        Dim lstCC As New List(Of String)
        Dim blnRequesterItemProvider As Boolean = False

        '--- get requester
        Dim objRequester As Employee = Nothing
        If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
            blnRequesterItemProvider = True
            strRequesterID = rObjRequestItem.OnBehalf_By
        Else
            strRequesterID = rObjRequestItem.Request_By
        End If
        objRequester = EmployeeManager.GetEmployee(strRequesterID, rObjMessage)
        If objRequester IsNot Nothing Then
            strRequesterName = objRequester.Employee_Name
            strRequesterHOD = objRequester.HOD_ID
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strRequesterEmail = objRequester.Employee_Email
            strRequesterEmail = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, rObjMessage)
        Else
            Dim objRequesterUser = UserManager.GetUser(strRequesterID, rObjMessage)
            strRequesterName = objRequesterUser.User_Name
            strRequesterEmail = objRequesterUser.Email
        End If

        '--- get HOD
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequestItem.Employee_ID, rObjMessage)
        Dim objHODUser As User = Nothing
        If blnRequesterItemProvider Then
            objHODUser = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            objHODUser = UserManager.GetUser(strRequesterHOD, rObjMessage)
        End If

        Dim objUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, rObjMessage)

        If rObjApproval.Approver1_ID <> "" Then
            Dim objAppover1 As User = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            strApprover1_IDByName = objAppover1.User_Name
        End If

        Dim dictApproval As Dictionary(Of String, String) = GetApprovalInfo(rObjRequestItem, rObjApproval, rObjMessage)
        If dictApproval IsNot Nothing Then
            dictApproval.TryGetValue("HODID", strHODID)
            dictApproval.TryGetValue("HODName", strHODName)
            dictApproval.TryGetValue("HODDate", strHODDate)
            dictApproval.TryGetValue("HODRemark", strHODRemark)
            dictApproval.TryGetValue("TopManagementID", strTopManagementID)
            dictApproval.TryGetValue("TopManagementName", strTopManagementName)
            dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
            dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
        End If

        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the recepient
        strEmailRecepient = strRequesterEmail

        '--- CC to delegatee
        Dim lstDelegation As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHODUser.User_ID, rObjMessage)
        If lstDelegation.Count = 0 Then
            lstCC.Add(objHODUser.Email)
        Else
            lstCC.AddRange((From obj In lstDelegation Select obj.Delegatee_Email).ToList())
        End If
        '--- CC to RSV
        If objEmployee IsNot Nothing Then
            If rObjRequestItem.Request_By = objEmployee.HOD_ID Then
                Dim objRSV As User = UserManager.GetUser(objEmployee.ReportingTo_ID, rObjMessage)
                If objRSV IsNot Nothing Then lstCC.Add(objRSV.Email)
            End If
        End If
        strEmailCC = String.Join(";", lstCC)

        Dim lstReviewResultReviewed As List(Of RequestItem) = New List(Of RequestItem)
        Dim strItemRequestType As String = ""
        lstReviewResultReviewed = ItemProviderReviewManager.GetItemProviderList(rObjRequestItem.Request_SysNo, GeneralManager.GetCultureCode, rObjMessage)
        strItemRequestType = String.Join("/", (From obj In lstReviewResultReviewed Where obj.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed Select obj.ItemProvider_Desc).ToList())
        'For Each objReviewResultReviewed In lstReviewResultReviewed
        '  If objReviewResultReviewed.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed Then
        '    If strItemRequestType = "" Then
        '      strItemRequestType = objReviewResultReviewed.ItemProvider_Desc
        '    Else
        '      strItemRequestType &= "/" & objReviewResultReviewed.ItemProvider_Desc
        '    End If
        '  End If
        'Next

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestRejectedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestRejectedMessage")
        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
        strDomainURL = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rObjRequestItem.Request_SysNo & "&eid=" & rObjApproval.User_ID & "&type=O"

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", rObjApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)

        strEmailMessage = strEmailMessage.Replace("<App>", rObjApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<Creator>", strRequesterName)
        strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Remark>", rObjRequestItem.Remark)
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", rObjRequestItem.Request_RefNo)
        strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category, GeneralManager.GetENLanguage))
        strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjRequestItem.Request_Category))
        strEmailMessage = strEmailMessage.Replace("<ItemRequestType>", strItemRequestType)

        If rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
            'top management
            Dim strName2 As String = strApprover1_IDByName
            If rObjApproval.Approver1_ID <> strTopManagementID Then
                strName2 = strTopManagementName
            End If
            strEmailMessage = strEmailMessage.Replace("<Approver>", strName2)
        ElseIf rObjRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
            'corp sec
            strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
        Else
            'HOD
            strEmailMessage = strEmailMessage.Replace("<Approver>", IIf(objHODUser.User_ID = strHODID, objHODUser.User_Name, strHODName))
        End If

        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequestItem.Request_SysNo, rObjMessage)
        If objApprovalForm IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                   GeneralManager.GetTransTypeRequest, strRequestRefNo)
        Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                     strEmailCC, strEmailSubject, strEmailMessage,
                                     GeneralManager.GetTransTypeRequest, strRequestRefNo)
        End If

    End Sub

    Public Shared Function GetApprovalInfo(ByVal rObjRequestItem As RequestItem, ByVal rObjApproval As Approval, ByRef rObjMessage As MessageObject) As Dictionary(Of String, String)
        If rObjRequestItem Is Nothing Or rObjApproval Is Nothing Then Return Nothing

        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDelegateName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDelegateeName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim strRequesterID As String = ""
        Dim strRequesterName As String = ""
        Dim strRequesterHOD As String = ""
        Dim strRequesterHODName As String = ""

        Dim dict As New Dictionary(Of String, String)

        Dim objRequester As Employee
        If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
            strRequesterID = rObjRequestItem.OnBehalf_By
        Else
            strRequesterID = rObjRequestItem.Request_By
        End If

        objRequester = EmployeeManager.GetEmployee(strRequesterID, rObjMessage)
        If objRequester IsNot Nothing Then
            strRequesterName = objRequester.Employee_Name
            strRequesterHOD = objRequester.HOD_ID
            strRequesterHODName = objRequester.HOD_Name
        Else
            Dim objRequesterUser = UserManager.GetUser(strRequesterID, rObjMessage)
            strRequesterName = objRequesterUser.User_Name
        End If

        Dim blnShowTopManagement As Boolean = RequestItemManager.CheckRequiredTopManagementApproval(rObjRequestItem.Request_SysNo, rObjMessage)
        Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(rObjRequestItem.Request_SysNo, rObjMessage, "")
        For Each objApprovalAction In lstApprovalAction
            If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusNew Or rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                Exit For
            End If
            If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                If rObjApproval.Approver1_ID = strRequesterHOD And blnShowTopManagement And rObjRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then
                    strHODID = objApprovalAction.Action_By
                    strHODName = objApprovalAction.Action_ByName
                    strHODDate = objApprovalAction.Action_Date
                    strHODRemark = objApprovalAction.Action_Remarks
                    strTopManagementID = objApprovalAction.Action_By
                    strTopManagementName = objApprovalAction.Action_ByName
                    strTopManagementDate = objApprovalAction.Action_Date
                    strTopManagementRemark = objApprovalAction.Action_Remarks
                    Exit For
                Else
                    strHODID = objApprovalAction.Action_By
                    strHODName = objApprovalAction.Action_ByName
                    strHODDate = objApprovalAction.Action_Date
                    strHODRemark = objApprovalAction.Action_Remarks
                    Exit For
                End If
            ElseIf objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
                strTopManagementID = objApprovalAction.Action_By
                strTopManagementName = objApprovalAction.Action_ByName
                strTopManagementDate = objApprovalAction.Action_Date
                strTopManagementRemark = objApprovalAction.Action_Remarks
            End If
        Next

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjApproval.Emp_ID, rObjMessage)
        '-- check requester is HOD
        If objEmployee.HOD_ID = rObjRequestItem.Request_By Then
            '--- retrieve HOD's SPV
            objEmployee = EmployeeManager.GetEmployee(rObjRequestItem.Request_By, rObjMessage)
        End If
        'strHODApprovalBy = objEmployee.HOD_Name

        '--- check HOD approver is delegatee or not
        If strHODID <> "-" Then
            If Not String.IsNullOrEmpty(rObjRequestItem.OnBehalf_By) Then
                '---HR request
                If objEmployee.HOD_ID <> strHODID Then
                    strHODName = objEmployee.HOD_Name & " (via " & strHODName & ")"
                End If
            Else
                '---SPV request
                If strRequesterHOD <> strHODID Then
                    strHODName = strRequesterHODName & " (via " & strHODName & ")"
                End If
            End If
        End If

        Dim blnFound As Boolean = False
        Dim lstUser As List(Of User) = ApprovalManager.GetTopManagementApprovers(rObjRequestItem.Request_SysNo, rObjMessage)

        'If lstUser.Count > 0 Then
        '  For Each objUser In lstUser
        '    strTopManagementApprovalBy = lstUser(0).User_Name
        '  Next
        'End If

        '--- check top mgmt approver is delegatee or not
        If strTopManagementID <> "-" And rObjRequestItem.Request_Category <> GeneralManager.GetRequestCategoryBankToken Then
            If lstUser.Count > 0 Then
                'For Each objUser In lstUser
                '  If objUser.User_ID = strTopManagementID Then
                '    blnFound = True
                '  End If
                'Next
                blnFound = (From obj In lstUser Where obj.User_ID = strTopManagementID Select obj).Any()
                If blnFound = False Then
                    strTopManagementName = lstUser(0).User_Name & " (via " & strTopManagementName & ")"
                End If
            End If
        End If

        If rObjApproval.Status = GeneralManager.GetRequestStatusPendingHandover Or
            rObjApproval.Status = GeneralManager.GetRequestStatusCompleted Or
            rObjApproval.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
            If strHODName = "-" Then
                strHODName = "N.A."
                strHODDate = "N.A."
                strHODRemark = "N.A."
            End If
        ElseIf rObjApproval.Status = GeneralManager.GetRequestStatusPendingHandover Or
          rObjApproval.Status = GeneralManager.GetRequestStatusCompleted Then
            If strTopManagementName = "-" Then
                strTopManagementName = "N.A."
                strTopManagementDate = "N.A."
                strTopManagementRemark = "N.A."
            End If
        End If

        dict.Add("HODID", strHODID)
        dict.Add("HODName", strHODName)
        dict.Add("HODDate", strHODDate)
        dict.Add("HODRemark", strHODRemark)
        dict.Add("TopManagementID", strTopManagementID)
        dict.Add("TopManagementName", strTopManagementName)
        dict.Add("TopManagementDate", strTopManagementDate)
        dict.Add("TopManagementRemark", strTopManagementRemark)

        Return dict

    End Function

    Public Shared Function CheckTopMgmtGroup(ByVal rStrEmpID As String, ByVal rStrRequesterID As String) As Boolean
        '--------------------------------------------------------------------------------'
        '--- This function return true if requester or employee is under TopMgmt group---'
        '--------------------------------------------------------------------------------'

        Dim lstTopMgmt As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupTopManagement, Nothing, "", GeneralManager.GetStatusActive)

        'if either requestor or employee is TOPMGMT
        Dim blnRequesterTopMgmt As Boolean = (From obj As User In lstTopMgmt Where obj.User_ID = rStrEmpID Or obj.User_ID = rStrRequesterID Select obj).Any()

        'if requestor is the HOD of himself
        If Not blnRequesterTopMgmt Then
            Dim objRequestor = EmployeeManager.GetEmployee(rStrRequesterID, Nothing)

            If objRequestor IsNot Nothing AndAlso objRequestor.HOD_ID = rStrRequesterID Then
                blnRequesterTopMgmt = True
            End If
        End If


        Return blnRequesterTopMgmt

    End Function

#End Region
End Class