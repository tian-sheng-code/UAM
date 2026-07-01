Imports System.Data.SqlClient

Public Class ReminderManager

    Private strEmailPrefix As String = "[REMINDER]"

#Region "Public functions"

    Public Sub SendReminderEmail(ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section send reminder email.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim dctRequest As New Dictionary(Of String, String)
        Try
            Dim dctOutstanding As Dictionary(Of String, Dictionary(Of String, String)) = ReminderDB.GetOutstandingRequests(rObjMessage)
            If dctOutstanding.Count > 0 Then

                dctRequest = dctOutstanding("SYSTEM")
                ProcessItemOrSystem(False, dctRequest)
                GeneralManager.Log("ProcessSystem finish")

                If Not (GeneralManager.GetUAMSiteName = "UAM IT") Then

                    dctRequest = dctOutstanding("ITEM")
                    ProcessItemOrSystem(True, dctRequest)
                    GeneralManager.Log("ProcessItem finish")

                    dctRequest = dctOutstanding("ITEMPROVIDER")
                    ProcessItemProvider(dctRequest)
                    GeneralManager.Log("ProcessItemProvider finish")

                    dctRequest = dctOutstanding("HANDOVER")
                    ProcessHandoverItem(dctRequest)
                    GeneralManager.Log("ProcessHandoverItem finish")

                    dctRequest = dctOutstanding("BANKACCOUNT")
                    ProcessBankAccountConfirmation(dctRequest)
                    GeneralManager.Log("ProcessBankAccountConfirmation finish")

                End If

            End If
        Catch ex As Exception
            rObjMessage.MsgCode = "SendingReminderEmail"
            rObjMessage.MsgType = "E"
            'Throw
        End Try
    End Sub


    Public Shared Sub DeleteReminderLog(ByVal rStrRecordID As String, ByVal rStrType As String, ByRef rObjMessage As MessageObject)
        ReminderDB.DeleteReminderLog(rStrRecordID, rStrType, rObjMessage)
    End Sub

#End Region

#Region "Private functions"

    Public Sub ProcessItemOrSystem(ByVal rBlnItemRequest As Boolean, ByVal rDctRequest As Dictionary(Of String, String))
        Dim objMessage As New MessageObject
        For Each strKey In rDctRequest.Keys

            Try

                Dim strValue As String = rDctRequest(strKey)
                Dim objRequestItem As RequestItem = Nothing
                Dim objSystemAccess As SystemAccess = Nothing
                Dim strRequestRefNo As String = ""
                Dim strRequestSysNo As String = ""
                Dim blnSend As Boolean = False

                GeneralManager.Log($"ProcessItemOrSystem - strvalue: {strValue}")

                If rBlnItemRequest Then
                    objRequestItem = RequestItemManager.GetRequestItem(strKey, objMessage)
                    strRequestRefNo = objRequestItem.Request_RefNo
                    strRequestSysNo = objRequestItem.Request_SysNo
                Else
                    objSystemAccess = SystemAccessManager.GetRequest(strKey, objMessage)
                    strRequestRefNo = objSystemAccess.Request_ID
                    strRequestSysNo = objSystemAccess.Request_ID

                    If SystemAccessManager.CheckIsRequestRequiredReminder(strRequestSysNo, objMessage) = False And strValue = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                        Continue For
                    End If
                End If

                GeneralManager.Log($"ProcessItemOrSystem - strRequestSysNo: {strRequestSysNo}")

                Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval(IIf(rBlnItemRequest, "Item", "System"), strKey, objMessage)
                Dim strApproverID As String = ""
                Dim lstApprover As New List(Of String)
                Dim lstApproverID As New List(Of String)
                Select Case strValue
                    Case GeneralManager.GetRequestStatusPendingTopManagementApproval, GeneralManager.GetRequestStatusPendingApplicationOwnerApproval
                        Dim objApprover As User = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
                        lstApprover.Add(objApprover.Email)
                        lstApproverID.Add(objApproval.Approver1_ID)
                    Case GeneralManager.GetRequestStatusPendingHODApproval
                        Dim objApprover As User = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
                        lstApprover.Add(objApprover.Email)
                        lstApproverID.Add(objApproval.HODApprover_ID)
                    Case GeneralManager.GetRequestStatusPendingCorpSecApproval
                        Dim lstCorpSec As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupItemReviewerCS, objMessage, "", "")
                        lstApprover.AddRange((From obj In lstCorpSec Where obj.Email.Length > 0 Select obj.Email.Trim()).ToList())
                        lstApproverID.AddRange((From obj In lstCorpSec Where obj.Email.Length > 0 Select obj.Employee_ID.Trim()).ToList())
                    Case GeneralManager.GetRequestStatusPendingAccountApproval
                        Dim objApprover As User = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
                        lstApprover.Add(objApprover.Email)
                        lstApproverID.Add(objApproval.Approver2_ID)
                End Select

                '--- Resend email from history
                If lstApprover.Count > 0 Then
                    Dim objEmailHistory As Email = EmailManager.GetLastEmailHistory(strRequestRefNo, lstApprover, objMessage)
                    If objEmailHistory IsNot Nothing Then

                        GeneralManager.Log($"ProcessItemOrSystem - objEmailHistory: {objEmailHistory.Email_LogSysNo}")

                        objEmailHistory.Email_CC = ""
                        For Each strApproverID In lstApproverID
                            Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(strApproverID, objMessage)
                            Dim i As Integer
                            For i = 0 To lstObjApproval.Count - 1
                                Dim objUser As User = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
                                If objEmailHistory.Email_CC = "" Then
                                    objEmailHistory.Email_CC = objUser.Email.Trim
                                Else
                                    objEmailHistory.Email_CC = objEmailHistory.Email_CC & ";" & objUser.Email.Trim
                                End If
                            Next
                        Next

                        objMessage = GeneralManager.SendEmailFromHistory(GeneralManager.GetEmailAddress, strRequestSysNo, objEmailHistory, strEmailPrefix)
                        GeneralManager.Log($"ProcessItemOrSystem - objEmailHistory: {objEmailHistory.Email_LogSysNo} sent")
                        blnSend = True

                    End If
                End If
                '--- send new email 
                If Not blnSend Then
                    GeneralManager.Log($"ProcessItemOrSystem - send new email")
                    If rBlnItemRequest Then
                        Select Case strValue
                            Case GeneralManager.GetRequestStatusPendingTopManagementApproval
                                RequestItemManager.SendEmailToTopMgmt(objRequestItem, objApproval, objMessage, strEmailPrefix)
                            Case GeneralManager.GetRequestStatusPendingHODApproval
                                ApprovalManager.SendEmailItemApprovalMessageToHOD(strKey, objApproval.Emp_ID, objApproval.Emp_Name, strEmailPrefix)
                            Case GeneralManager.GetRequestStatusPendingCorpSecApproval
                                ApprovalManager.SendEmailItemApprovalMessageToGroup(GeneralManager.GetItemProviderCorporateSecretaryCode, strKey, objApproval.Emp_ID, objApproval.Emp_Name, strEmailPrefix)
                        End Select
                    Else
                        Select Case strValue
                            Case GeneralManager.GetRequestStatusPendingHODApproval
                                SystemAccessManager.SendEmailToHOD(objSystemAccess, objApproval, "", objMessage, strEmailPrefix)
                            Case GeneralManager.GetRequestStatusPendingApplicationOwnerApproval
                                SystemAccessManager.SendEmailToApplicationOwner(objSystemAccess, objApproval, "", objMessage, strEmailPrefix)
                            Case GeneralManager.GetRequestStatusPendingAccountApproval
                                SystemAccessManager.SendEmailToSecondApprover(objSystemAccess, objApproval, "", objMessage, strEmailPrefix)
                        End Select
                    End If
                    blnSend = True
                End If

                If blnSend And objMessage.MsgCode = "" Then
                    GeneralManager.Log($"strvalue: {strValue} : Email Sent")
                    InsertUpdateReminderLog(strKey, IIf(rBlnItemRequest, "ITEM", "SYSTEM"), "", objMessage)
                Else
                    GeneralManager.Log($"strvalue: {strValue} : {objMessage.MsgCode}")
                End If
            Catch ex As Exception
                GeneralManager.Log($"ProcessItemOrSystem - fatalerror: {strKey} {ex.Message}")
            End Try


        Next
    End Sub

    Private Sub ProcessItemProvider(ByVal rDctRequest As Dictionary(Of String, String))
        Dim objMessage As New MessageObject

        For Each strKey In rDctRequest.Keys



            Dim strValue As String = rDctRequest(strKey)
            Dim arrProvider As String() = strValue.Split(",")

            GeneralManager.Log($"strvalue: {strValue}")

            Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", strKey, objMessage)
            Dim objProviderRemark As RequestItem = Nothing

            For Each strProvider In arrProvider
                objProviderRemark = New RequestItem()
                objProviderRemark.Provider_Code = strProvider
                objProviderRemark.Request_SysNo = strKey
                objMessage = ItemProviderReviewManager.SendEmailItemReviewToItemProvider(objProviderRemark, objApproval.Emp_ID, objApproval.Emp_Name, strEmailPrefix)
                If objMessage.MsgCode = "" Then
                    GeneralManager.Log($"strvalue: {strValue} : Email Sent")
                    InsertUpdateReminderLog(strKey, "ITEMPROVIDER", "", objMessage)
                Else
                    GeneralManager.Log($"strvalue: {strValue} : {objMessage.MsgCode}")
                End If
            Next
        Next
    End Sub

    Private Sub ProcessHandoverItem(ByVal rDctRequest As Dictionary(Of String, String))
        Dim objMessage As New MessageObject

        For Each strKey In rDctRequest.Keys

            GeneralManager.Log($"strvalue: {strKey}")

            Dim objHandover As HandoverItem = HandoverItemManager.GetHandoverItem(strKey, objMessage)
            objHandover.Handover_SysNo = strKey
            Dim lstHandoverItemDetail As List(Of HandoverItem) = HandoverItemManager.GetHandoverItemDetails(strKey, "", objMessage, "")
            objHandover.HandoverItem_Detail = (From obj In lstHandoverItemDetail Where obj.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCollection).ToList()
            HandoverItemManager.SendEmailInsertUpdateHandoverItem(objHandover, objMessage, strEmailPrefix)
            If objMessage.MsgCode = "" Then
                GeneralManager.Log($"strvalue: {strKey} : Email Sent")
                InsertUpdateReminderLog(strKey, "HANDOVER", "", objMessage)
            Else
                GeneralManager.Log($"strvalue: {strKey} : {objMessage.MsgCode}")
            End If
        Next
    End Sub

    Private Sub ProcessBankAccountConfirmation(ByVal rDctRequest As Dictionary(Of String, String))
        Dim objMessage As New MessageObject

        For Each strEmp_ID In rDctRequest.Keys

            Dim isReminder = True
            Dim strEPSsysNo = ReminderDB.BankAccountReminderLog_getRecord_ID(strEmp_ID, "BANKACCOUNT", isReminder, objMessage)

            GeneralManager.Log($"ProcessBankAccountConfirmation EmpID: {strEmp_ID} EPSsysNo: {strEPSsysNo}")

            If objMessage.MsgCode = "" Then
                If (strEPSsysNo <> "") Then
                    ApprovalManager.SendEmailBankAccountRequestConfirmation(strEmp_ID, strEPSsysNo, objMessage, IIf(isReminder, strEmailPrefix, ""))

                    If objMessage.MsgCode = "" Then
                        GeneralManager.Log($"ProcessBankAccountConfirmation EmpID: {strEmp_ID} EPSsysNo: {strEPSsysNo} Email Sent")
                        InsertUpdateReminderLog(strEmp_ID, "BANKACCOUNT", strEPSsysNo, objMessage)
                    Else
                        GeneralManager.Log($"strvalue: {strEmp_ID} : {objMessage.MsgCode}")
                    End If

                End If
            End If
        Next
    End Sub

    Public Sub InsertUpdateReminderLog(ByVal rStrRecordID As String, ByVal rStrType As String, ByVal rStrRemark As String, ByRef rObjMessage As MessageObject)
        ReminderDB.InsertUpdateReminderLog(rStrRecordID, rStrType, rStrRemark, rObjMessage)
    End Sub


#End Region

End Class
