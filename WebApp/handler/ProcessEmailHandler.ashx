<%@ WebHandler Language="VB" Class="ProcessEmailHandler" %>

Imports System
Imports System.Web
Imports System.IO
Imports System.Collections.Generic
Imports Newtonsoft.Json
Imports EPSService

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
      Dim blnItemRequest As Boolean = objInputParams.RequestSysNo.Contains("REQ")
      Dim objUAMRequest As New UAMRequestParameter
      
      lstTrace.Add(data)
      
      If blnItemRequest Then
        objRequestItem = RequestItemManager.GetRequestItem(objInputParams.RequestSysNo.Trim(), objMessage)
        strCurRequestStatus = objRequestItem.Request_Status
        
        objUAMRequest.EmpID = objRequestItem.Employee_ID
        objUAMRequest.EmpName = objRequestItem.Employee_Name
        objUAMRequest.RequestNo = objRequestItem.Request_SysNo
        objUAMRequest.RequestStatus = objRequestItem.Request_Status
        objUAMRequest.RequestForm = objRequestItem.Request_RefNo
        objUAMRequest.RequesterName = objRequestItem.Requester_ByName
        objUAMRequest.RequestCategory = objRequestItem.Request_Category
        
        lstTrace.Add("GetRequestItem")
      Else
        objRequestSystem = SystemAccessManager.GetRequest(objInputParams.RequestSysNo.Trim(), objMessage)
        strCurRequestStatus = objRequestSystem.Request_Status
        
        objUAMRequest.EmpID = objRequestSystem.Employee_ID
        objUAMRequest.EmpName = objRequestSystem.Employee_Name
        objUAMRequest.RequestNo = objRequestSystem.Request_ID
        objUAMRequest.RequestStatus = objRequestSystem.Request_Status
        objUAMRequest.RequestForm = objRequestSystem.Request_ID
        objUAMRequest.RequesterName = objRequestSystem.Request_ByName
        objUAMRequest.SystemCode = objRequestSystem.System_Code 
        objUAMRequest.SystemDescription = objRequestSystem.System_Description
        
        lstTrace.Add("GetRequestSystem")
      End If
      
      '--- validate current user
      objApprover = UserManager.GetUserByEmail(objInputParams.ApproverEmail, objMessage)
      If objApprover IsNot Nothing Then
        lstTrace.Add("ValidUser")
        context.Session("gSessionLogin") = objApprover
        context.Session("gSessionLogin").Login = "Y"
        context.Session("gSessionLogin").Culture_Code = GeneralManager.GetCultureCode
        
        '---validate remark,substatus,filetype,approver email
        If ValidateRequest(objInputParams, strCurRequestStatus, lstError) Then

          lstTrace.Add("ValidateRequest")
          objInputParams.ApproverName = objApprover.User_Name
          If blnItemRequest Then
            objMessage = ProcessItemRequest(objInputParams, objRequestItem)
          Else
            objMessage = ProcessSystemRequest(objInputParams, objRequestSystem)
          End If
          
          If objMessage.MsgCode = "" Then
            lstTrace.Add("ProcessItem/SystemRequest")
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

  Private Function ValidateRequest(ByVal rObjInputParams As EPSInputParameter, ByVal rStrCurRequestStatus As String, ByRef lstError As List(Of String)) As Boolean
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
    End If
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
      If rObjRequestSystem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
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
End Class

