<%@ WebHandler Language="VB" Class="ProcessEmailHandler" %>

Imports System
Imports System.Web
Imports System.IO
Imports System.Collections.Generic
Imports Newtonsoft.Json
Imports EPSService
Imports System.Linq

Public Class ProcessEmailHandler : Implements IHttpHandler, IRequiresSessionState

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        context.Response.ContentType = "text/plain"


        Dim request As HttpRequest = context.Request
        Dim response As HttpResponse = context.Response
        Dim strButtonControl As String = ""
        Dim strReturn As string =  "0"
        Dim objMessage As New MessageObject
        Dim objApprover As User = Nothing
        Dim strCurApprovalStatus As String = ""
        Dim strCurRequestStatus As String = ""
        Dim lstTrace As New List(Of String)
        Dim lstError As New List(Of String)

        Try

            Dim streamReader As StreamReader = New StreamReader(request.InputStream())
            Dim data As String = GeneralManager.PasswordDecryption(streamReader.ReadToEnd())
            Dim objInputParams As EPSInputParameter = JsonConvert.DeserializeObject(Of EPSInputParameter)(data)

            Dim objRequestItem As RequestItem = Nothing
            Dim objRequestSystem As SystemAccess = Nothing
            Dim objHandoverItem As HandoverItem = Nothing
            Dim objUAMRequest As New UAMRequestParameter
            Dim enumRequestType As EPSRequestType = -1


            If objInputParams.RequestSysNo.Contains("HO") Then
                enumRequestType = EPSRequestType.PURCHASE_REQUEST
            ElseIf objInputParams.RequestSysNo.Contains("REQ") Then
                enumRequestType = EPSRequestType.ITEM_REQUEST
            ElseIf objInputParams.RequestSysNo.ToUpper.Contains("BAC") Then
                enumRequestType = EPSRequestType.BANKACCOUNT_CONFIRMATION
            Else
                enumRequestType = EPSRequestType.SYSTEM_REQUEST
            End If
            objUAMRequest.RequestType = enumRequestType

            lstTrace.Add(data)



            '--- validate current user
            Select Case enumRequestType
                Case EPSRequestType.ITEM_REQUEST
                    objRequestItem = RequestItemManager.GetRequestItem(objInputParams.RequestSysNo.Trim(), objMessage)
                    strCurRequestStatus = objRequestItem.Request_Status

                    objUAMRequest.EmpID = objRequestItem.Employee_ID
                    objUAMRequest.EmpName = objRequestItem.Employee_Name
                    objUAMRequest.RequestNo = objRequestItem.Request_SysNo
                    objUAMRequest.RequestStatus = objRequestItem.Request_Status
                    objUAMRequest.RequestForm = objRequestItem.Request_RefNo
                    If Not String.IsNullOrEmpty(objRequestItem.OnBehalf_By) Then
                        Dim objOnBehalfUser As User = UserManager.GetUser(objRequestItem.OnBehalf_By, objMessage)
                        objUAMRequest.RequesterName = objOnBehalfUser.User_Name
                    Else
                        objUAMRequest.RequesterName = objRequestItem.Requester_ByName
                    End If
                    objUAMRequest.RequestCategory = objRequestItem.Request_Category

                    lstTrace.Add("GetRequestItem")

                Case EPSRequestType.SYSTEM_REQUEST
                    objRequestSystem = SystemAccessManager.GetRequest(objInputParams.RequestSysNo.Trim(), objMessage)
                    strCurRequestStatus = objRequestSystem.Request_Status

                    objUAMRequest.EmpID = objRequestSystem.Employee_ID
                    objUAMRequest.EmpName = objRequestSystem.Employee_Name
                    objUAMRequest.RequestNo = objRequestSystem.Request_ID
                    objUAMRequest.RequestStatus = objRequestSystem.Request_Status
                    objUAMRequest.RequestForm = objRequestSystem.Request_ID
                    If Not String.IsNullOrEmpty(objRequestSystem.OnBehalf_By) Then
                        Dim objOnBehalfUser As User = UserManager.GetUser(objRequestSystem.OnBehalf_By, objMessage)
                        objUAMRequest.RequesterName = objOnBehalfUser.User_Name
                    Else
                        objUAMRequest.RequesterName = objRequestSystem.Request_ByName
                    End If
                    objUAMRequest.SystemCode = objRequestSystem.System_Code
                    objUAMRequest.SystemDescription = objRequestSystem.System_Description

                    lstTrace.Add("GetRequestSystem")

                Case EPSRequestType.PURCHASE_REQUEST
                    objHandoverItem = HandoverItemManager.GetHandoverItem(objInputParams.RequestSysNo, objMessage, "")
                    If objHandoverItem IsNot Nothing Then
                        objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(objInputParams.RequestSysNo, "", objMessage, "")
                        objUAMRequest.EmpID = objHandoverItem.Employee_ID
                        objUAMRequest.EmpName = objHandoverItem.Employee_Name
                        objUAMRequest.RequestNo = objHandoverItem.Request_SysNo
                        objUAMRequest.RequestStatus = objHandoverItem.Status
                        objUAMRequest.RequestForm = objHandoverItem.Request_RefNo
                        objUAMRequest.HandoverItem = objHandoverItem
                    End If

                    lstTrace.Add("GetHandoverItem")

                Case EPSRequestType.BANKACCOUNT_CONFIRMATION

                    objUAMRequest.EmpID = objInputParams.RequestSysNo.Remove(0, 4)
                    objUAMRequest.EmpName = objInputParams.ApproverName
                    objUAMRequest.RequestNo = objInputParams.RequestSysNo
                    objUAMRequest.RequestStatus = objInputParams.RequestStatus
                    objUAMRequest.RequestForm = ""
                    objUAMRequest.HandoverItem = Nothing

                    lstTrace.Add("getBankAccountConfirmation")


            End Select

            objApprover = UserManager.GetUserByEmail(objInputParams.ApproverEmail, objMessage)

            If (enumRequestType = EPSRequestType.BANKACCOUNT_CONFIRMATION) Then
                objApprover = New User()
                objApprover.User_ID = objUAMRequest.EmpID
                objApprover.Employee_ID = objUAMRequest.EmpID
                objApprover.User_Name = objInputParams.ApproverName
                objApprover.Email = objInputParams.ApproverEmail


            End If



            If objApprover IsNot Nothing Then
                objInputParams.ApproverName = objApprover.User_Name
                lstTrace.Add("ValidUser")

                context.Session("gSessionLogin") = objApprover
                context.Session("gSessionLogin").Login = "Y"
                context.Session("gSessionLogin").Culture_Code = GeneralManager.GetCultureCode
                context.Session("gSessionLogin").Company_Code = "C001"
                '---validate remark,substatus,filetype,approver email
                Dim blnValid As Boolean = False
                If enumRequestType = EPSRequestType.PURCHASE_REQUEST Then
                    blnValid = ValidatePurchaseRequest(objInputParams, objHandoverItem, lstError)
                ElseIf enumRequestType = EPSRequestType.BANKACCOUNT_CONFIRMATION Then
                    blnValid = ValidateBankAccountConfirmationRequest(objApprover, objInputParams, lstError)
                Else
                    blnValid = ValidateRequest(objInputParams, strCurRequestStatus, lstError)
                End If
                lstTrace.Add("ValidateRequest")

                If blnValid Then
                    Select Case enumRequestType
                        Case EPSRequestType.ITEM_REQUEST
                            objMessage = ProcessItemRequest(objInputParams, objRequestItem)
                        Case EPSRequestType.SYSTEM_REQUEST
                            objMessage = ProcessSystemRequest(objInputParams, objRequestSystem)
                        Case EPSRequestType.PURCHASE_REQUEST
                            objMessage = ProcessPurchaseRequest(objInputParams, objHandoverItem)
                            objUAMRequest.HandoverItem = objHandoverItem
                        Case EPSRequestType.BANKACCOUNT_CONFIRMATION
                            If (objInputParams.ApprovalStatus.ToLower() = "confirmed" Or objInputParams.ApprovalStatus.ToLower() = "confirm") Then
                                EmployeeDB.UpdateBankAccountStatus(objApprover.Employee_ID, "C", objMessage)
                            ElseIf (objInputParams.ApprovalStatus.ToLower() = "rejected" Or objInputParams.ApprovalStatus.ToLower() = "reject") Then
                                EmployeeDB.UpdateBankAccountStatus(objApprover.Employee_ID, "R", objMessage)
                            End If
                    End Select

                    If objMessage.MsgCode = "" Then
                        Select Case enumRequestType
                            Case EPSRequestType.ITEM_REQUEST
                                lstTrace.Add("ProcessItem")
                            Case EPSRequestType.SYSTEM_REQUEST
                                lstTrace.Add("ProcessSystemRequest")
                            Case EPSRequestType.PURCHASE_REQUEST
                                lstTrace.Add("ProcessPurchseRequest")
                            Case EPSRequestType.BANKACCOUNT_CONFIRMATION
                                lstTrace.Add("ProcessBankAccountConfirmation")
                        End Select
                        strReturn = "1"
                    Else
                        lstTrace.Add(objMessage.MsgCode)
                        strReturn = String.Join(",", lstTrace.ToArray())
                    End If
                End If
            Else
                lstError.Add("InvalidUser")
            End If

            '--- email send to user
            If strReturn = "0" Then
                strReturn = "Error:" & String.Join(",", lstError.ToArray()) & ",Trace:" & String.Join(",", lstTrace.ToArray())
                EPSManager.SendGeneralErrorEmailToEPSUser(objInputParams.ApproverEmail, objUAMRequest, lstError, objMessage)
            ElseIf strReturn = "1" Then
                EPSManager.SendACKEmailToEPSUser(objInputParams, objUAMRequest, objMessage)
            End If

        Catch ex As Exception
            strReturn = "Error:" & ex.ToString() & ",Trace:" & String.Join(",", lstTrace.ToArray())
        End Try

        response.Write(strReturn)

    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property


    Private Function ValidateBankAccountConfirmationRequest(ByVal objApprover As User, ByVal rObjInputParams As EPSInputParameter, ByRef lstError As List(Of String)) As Boolean
        Dim blnValid As Boolean = True
        Dim strValidStatus As String = "rejected,reject,confirm,confirmed"
        If Array.IndexOf(strValidStatus.Split(","), rObjInputParams.ApprovalStatus.ToLower()) = -1 Then
            lstError.Add("InvalidApprovalStatus")
            blnValid = False
        End If
        If (rObjInputParams.ApprovalStatus.ToLower() = "reject" Or rObjInputParams.ApprovalStatus.ToLower() = "rejected") And rObjInputParams.Remarks.Length = 0 Then
            lstError.Add("RemarksRequired")
            blnValid = False
        End If

        Dim objMessage As New MessageObject

        Dim objemployee = EmployeeManager.GetEmployee(objApprover.Employee_ID, objMessage)

        If objMessage.MsgCode = "" Then

            If Not (objemployee.Email.ToLower.Contains(rObjInputParams.ApproverEmail.ToLower)) Then
                lstError.Add("Unauthorize email address")
                blnValid = False
            End If

        Else
            lstError.Add(objMessage.MsgCode)
            blnValid = False
        End If

        Dim tranNo = "BAC-" + objApprover.User_ID + "/P/" + rObjInputParams.TransNo
        Dim recordID = ReminderDB.BankAccountReminderLog_getRecord_Remark(objApprover.User_ID, "BANKACCOUNT", tranNo, objMessage)
        If objMessage.MsgCode = "" Then

            If (String.IsNullOrEmpty(recordID)) Then
                lstError.Add("This request has expired, EPS RequestNo: " & tranNo)
                blnValid = False
            End If

        Else
            lstError.Add(objMessage.MsgCode)
            blnValid = False
        End If

        Return blnValid

    End Function


    Private Function ValidateRequest(ByVal rObjInputParams As EPSInputParameter, ByVal rStrCurRequestStatus As String, ByRef lstError As List(Of String)) As Boolean
        Dim blnValid As Boolean = True
        Dim strValidStatus As String = "approved,rejected,approve,reject,confirm,confirmed"
        If Array.IndexOf(strValidStatus.Split(","), rObjInputParams.ApprovalStatus.ToLower()) = -1 Then
            lstError.Add("InvalidApprovalStatus")
            blnValid = False
        End If
        If (rObjInputParams.ApprovalStatus.ToLower() = "reject" Or rObjInputParams.ApprovalStatus.ToLower() = "rejected") And rObjInputParams.Remarks.Length = 0 Then
            lstError.Add("RemarksRequired")
            blnValid = False
        End If
        If rStrCurRequestStatus.ToLower() <> rObjInputParams.RequestStatus.ToLower() Then
            lstError.Add("InvalidRequestStatus")
            blnValid = False
        End If
        'If rObjInputPara.Files IsNot Nothing Then
        '  For Each kv As KeyValuePair(Of String, Byte()) In rObjInputPara.Files
        '    blnValid = blnValid And GeneralManager.CheckUploadedFileType(Path.GetExtension(kv.Key))
        '  Next
        'End If
        Dim objMessage As New MessageObject
        Dim strRequestType As String = IIf(rObjInputParams.RequestSysNo.Contains("REQ"), "Item", "System")
        Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval(strRequestType, rObjInputParams.RequestSysNo, objMessage)
        Dim lstValidEmail As new List(Of string)
        If rObjInputParams.RequestStatus = "P" Then

            'HOD's email validation
            If Not String.IsNullOrEmpty(objApproval.HODApprover_ID) Then
                Dim objHOD As User = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
                lstValidEmail.Add(objHOD.Email.ToLower())
                'check delegatee
                If Not String.IsNullOrEmpty(objApproval.HODDelegatee_ID) Then
                    Dim objHODDelegatee As User = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
                    If objHODDelegatee IsNot Nothing Then lstValidEmail.Add(objHODDelegatee.Email.ToLower())
                End If
            End If

        ElseIf rObjInputParams.RequestStatus = "V" Or rObjInputParams.RequestStatus = "T" Then

            'Top Mgmt or Application Owner's email validation      
            If Not String.IsNullOrEmpty(objApproval.Approver1_ID) Then
                Dim objApprover1 As User = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
                lstValidEmail.Add(objApprover1.Email.ToLower())
                'check delegatee
                If Not String.IsNullOrEmpty(objApproval.Delegatee1_ID) Then
                    Dim objDelegatee1 As User = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
                    If objDelegatee1 IsNot Nothing Then lstValidEmail.Add(objDelegatee1.Email.ToLower)
                End If
            End If


        ElseIf rObjInputParams.RequestStatus = GeneralManager.GetRequestStatusPendingAccountApproval Then

            'Top Mgmt or Application Owner's email validation      
            If Not String.IsNullOrEmpty(objApproval.Approver2_ID) Then
                Dim objApprover2 As User = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
                lstValidEmail.Add(objApprover2.Email.ToLower())
                'check delegatee
                If Not String.IsNullOrEmpty(objApproval.Delegatee2_ID) Then
                    Dim objDelegatee2 As User = UserManager.GetUser(objApproval.Delegatee2_ID, objMessage)
                    If objDelegatee2 IsNot Nothing Then lstValidEmail.Add(objDelegatee2.Email.ToLower)
                End If
            End If
        End If
        If lstValidEmail.IndexOf(rObjInputParams.ApproverEmail.ToLower()) = -1 Then
            blnValid = False
            lstError.Add("InvalidUser")
        End If

        Return blnValid

    End Function

    Private Function ValidatePurchaseRequest(ByVal rObjInputParams As EPSInputParameter, ByVal rObjHandoverItem As HandoverItem, ByRef lstError As List(Of String)) As Boolean
        If rObjHandoverItem Is Nothing Then Return False

        Dim blnValid As Boolean = True
        Dim strValidStatus As String = "approved,rejected,approve,reject"
        If Array.IndexOf(strValidStatus.Split(","), rObjInputParams.ApprovalStatus.ToLower()) = -1 Then
            lstError.Add("InvalidApprovalStatus")
            blnValid = False
        End If
        If (rObjInputParams.ApprovalStatus.ToLower() = "reject" Or rObjInputParams.ApprovalStatus.ToLower() = "rejected") And rObjInputParams.Remarks.Length = 0 Then
            lstError.Add("RemarksRequired")
            blnValid = False
        End If
        If Not rObjHandoverItem.HandoverItem_Detail.Where(Function(k) k.ItemDetail_Status = rObjInputParams.RequestStatus).Any() Then
            lstError.Add("InvalidRequestStatus")
            blnValid = False
        End If

        Dim lstValidEmail As New List(Of String)
        Dim objMessage As New MessageObject

        'email approval only for ITHOD
        Dim lstITHOD As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupITHOD, objMessage, "", GeneralManager.GetStatusActive)
        lstValidEmail.AddRange((From obj In lstITHOD Select obj.Email.ToLower()).ToList())
        'check delegatee
        For Each objITHOD In lstITHOD
            Dim lstApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objITHOD.Employee_ID, objMessage)
            For Each objApproval In lstApproval
                If Not String.IsNullOrEmpty(objApproval.HODDelegatee_ID) Then
                    Dim objHODDelegatee As User = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
                    If objHODDelegatee IsNot Nothing Then lstValidEmail.Add(objHODDelegatee.Email.ToLower())
                End If
            Next
        Next
        If lstValidEmail.IndexOf(rObjInputParams.ApproverEmail.ToLower()) = -1 Then
            blnValid = False
            lstError.Add("InvalidUser")
        End If

        Return blnValid

    End Function

    Private Function ProcessItemRequest(ByVal rObjInputParams As EPSInputParameter, ByVal rObjRequestItem As RequestItem) As MessageObject
        Dim objMessage As New MessageObject
        Dim blnShowTopManagement As Boolean = RequestItemManager.CheckRequiredTopManagementApproval(rObjInputParams.RequestSysNo, objMessage)
        rObjRequestItem.Remark = rObjInputParams.Remarks
        rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
        rObjRequestItem.Request_SysNo = rObjInputParams.RequestSysNo
        rObjRequestItem.Previous_Status = rObjRequestItem.Request_Status
        If rObjInputParams.ApprovalStatus.ToLower() = "approve" Or rObjInputParams.ApprovalStatus.ToLower() = "approved" Then
            If rObjRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
                If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
                ElseIf rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval
                Else
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
                End If
            Else
                If rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval And blnShowTopManagement Then
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval
                Else
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
                End If
            End If

        ElseIf rObjInputParams.ApprovalStatus.ToLower() = "reject" Or rObjInputParams.ApprovalStatus.ToLower() = "rejected" Then
            rObjRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
        End If
        objMessage = RequestItemManager.UpdateRequestStatus(rObjRequestItem)
        Return objMessage
    End Function

    Private Function ProcessSystemRequest(ByVal rObjInputParams As EPSInputParameter, ByVal rObjRequestSystem As SystemAccess) As MessageObject
        Dim objMessage As New MessageObject
        rObjRequestSystem.Remark = rObjInputParams.Remarks
        rObjRequestSystem.Company_Code = GeneralManager.GetCurrentCompanyCode
        rObjRequestSystem.Request_ID = rObjInputParams.RequestSysNo
        rObjRequestSystem.Previous_Status = rObjRequestSystem.Request_Status
        If rObjInputParams.ApprovalStatus.ToLower() = "approve" Or rObjInputParams.ApprovalStatus.ToLower() = "approved" Then
            If rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequestSystem.Approver2_By <> "" Then
                rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval

            ElseIf rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval Or
                   rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval

            Else
                rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
            End If
        ElseIf rObjInputParams.ApprovalStatus.ToLower() = "reject" Or rObjInputParams.ApprovalStatus.ToLower() = "rejected" Then
            rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusRejected
        End If

        SystemAccessManager.UpdateRequestStatus(rObjRequestSystem, rObjInputParams.Remarks)
        If rObjInputParams.ApprovalStatus.ToLower() = "approve" Or rObjInputParams.ApprovalStatus.ToLower() = "approved" Then
            ApprovalManager.TransferEffectiveUser(True, objMessage)
        End If
        Return objMessage
    End Function

    Private Function ProcessPurchaseRequest(ByVal rObjInputParams As EPSInputParameter, ByRef rObjHandoverItem As HandoverItem) As MessageObject
        Dim strActionCode As String = ""
        Dim strJSONItemList As String = rObjHandoverItem.ConvertToJSON({GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval}.ToList())
        Dim objMessage As New MessageObject

        For Each objItem As HandoverItem In rObjHandoverItem.HandoverItem_Detail
            'check 
            Dim strCurrentItemStatus As String = objItem.ItemDetail_Status
            objItem.Proc_RequiredApproval = True
            objItem.Send_Email = True
            Select Case rObjInputParams.ApprovalStatus.ToLower()
                Case "approve", "approved"
                    If strCurrentItemStatus = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval Then
                        objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing
                        strActionCode = GeneralManager.GetApprovalActionITHODApproved
                    Else
                        objItem.Proc_RequiredApproval = False 'existing item
                        objItem.Send_Email = False
                    End If
                Case "reject", "rejected"
                    If strCurrentItemStatus = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval Then
                        strActionCode = GeneralManager.GetApprovalActionITHODRejected
                        objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing
                    Else
                        objItem.Proc_RequiredApproval = False 'existing item
                        objItem.Send_Email = False
                    End If
            End Select
        Next

        objMessage = HandoverItemManager.InsertUpdateHandoverItem(rObjHandoverItem)
        If objMessage.MsgType = "" Then
            'insert approval action
            Dim objApprovalAction As Approval = New Approval
            objApprovalAction.Handover_SysNo = objMessage.ReturnKey
            objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
            objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
            objApprovalAction.Action_Remarks = rObjInputParams.Remarks
            objApprovalAction.Action_Code = strActionCode
            objApprovalAction.Item_List = strJSONItemList
            objMessage = PRManager.InsertApprovalAction(objApprovalAction, rObjHandoverItem)
        End If

        Return objMessage

    End Function
End Class

