Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography
Imports System.ComponentModel

Public Class EMSManager
    Inherits BaseUserManager


#Region "Constructors"

    Public Sub New()
    End Sub

#End Region

#Region "Public Methods"
    Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of AuthCodeSectionSetupDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section master user roles.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstCMS As List(Of AuthCodeSectionSetupDTO) = New List(Of AuthCodeSectionSetupDTO)

        Try
            'Get Roles	https://oauthdev.musimmas.com/Roles/ListByProjectId
            rObjMessage = New MessageObject()
            lstCMS = EMSDB.GetRoles(rStrSystemCode, rObjMessage)
            Return lstCMS

        Catch ex As Exception
            Return lstCMS
            Throw
        End Try

    End Function

    Public Shared Function GetIndividualRoles(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section get individual roles setting.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstIndividualRoles As APIResp(Of ProjectIndividualRole) = New APIResp(Of ProjectIndividualRole)

        Try
            'Get Page Element Setting	https://e1sit.musimmas.com/EMSWeb_Api/api/PageAuthCodeSectionSetup
            rObjMessage = New MessageObject()
            lstIndividualRoles = EMSDB.GetIndividualRoles(rStrSystemCode, rObjMessage)
            Return lstIndividualRoles

        Catch ex As Exception
            Return lstIndividualRoles
            Throw
        End Try

    End Function

    Public Shared Function GetApplicationLabelText(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of ApplicationLabelText)

        '-----------------------------------------------------------------------------------------
        '---  1. This section get user role's application label.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstApplicationLabel As APIResp(Of ApplicationLabelText) = New APIResp(Of ApplicationLabelText)

        Try
            'Get Page Element Setting	https://e1sit.musimmas.com/EMSWeb_Api/api/PageAuthCodeSectionSetup
            rObjMessage = New MessageObject()
            lstApplicationLabel = EMSDB.GetApplicationLabelText(rStrSystemCode, rObjMessage)
            Return lstApplicationLabel

        Catch ex As Exception
            Return lstApplicationLabel
            Throw
        End Try

    End Function

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EMS)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstEMSUsers As List(Of EMS) = New List(Of EMS)

        Try

            rObjMessage = New MessageObject()
            lstEMSUsers = EMSDB.GetUsers(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrStatus, rObjMessage, rStrSort)


            Return lstEMSUsers

        Catch ex As Exception
            Return lstEMSUsers
            Throw
        End Try

    End Function

    Public Shared Function GetUser(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As EMS

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As EMS = New EMS()

        Try
            If (String.IsNullOrEmpty(rStrCompanyCode)) Then
                rStrCompanyCode = GeneralManager.GetCurrentCompanyCode
            End If

            If (String.IsNullOrEmpty(rStrSourceTableType)) Then
                rStrSourceTableType = ""
            End If

            rObjMessage = New MessageObject()

            objExternal = EMSDB.GetUser(rStrCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)


            Return objExternal

        Catch ex As Exception
            Return objExternal
            Throw
        End Try

    End Function

    Public Shared Sub UpdateEmployeeAccess(ByVal rStrSystemCode As String, ByVal content As EmployeeAccess, ByVal rStrDeleted As String, ByRef rObjMessage As MessageObject)

        Try

            rObjMessage = New MessageObject()
            EMSDB.UpdateEmployeeAccess(rStrSystemCode, content, rStrDeleted, rObjMessage)

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSManager_UpdateEmployeeAccess"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        End Try

    End Sub

    Public Shared Function getPageProjectMaster(ByVal objSystemAccess As SystemAccess, ByVal strfilter As String, ByVal strcolumn As String, ByRef rObjMessage As MessageObject) As DataSet

        Dim rtn As DataSet = Nothing

        rObjMessage = New MessageObject()
        rtn = EMSDB.getPageProjectMaster(objSystemAccess, strfilter, strcolumn, rObjMessage)
        Return rtn

    End Function

    Public Shared Function getE1validationStatus(ByVal objSystemAccess As SystemAccess, ByVal url As String, ByVal content As EmployeeAccess, ByRef rObjMessage As MessageObject) As ValidationStatus
        Dim rtn As ValidationStatus = Nothing

        rObjMessage = New MessageObject()
        rtn = EMSDB.getE1validationStatus(objSystemAccess, url, content, rObjMessage)
        Return rtn
    End Function

    Public Shared Function DeleteUser(ByVal rObjUser As EMS, ByVal rObjSystemAccess As SystemAccess, ByVal rMassDisabled As Boolean, ByVal rStrSourceTableType As String, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user deletion.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        'Dim objUserTemp As EMS = Nothing
        Dim objApproval As Approval = Nothing
        Dim objUser As User = Nothing

        Dim objSystemAccess As SystemAccess
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strEmailCC As String = ""
        Dim strDomainURL As String = ""
        Dim strApproverName As String = ""
        Try
            objMessage = New MessageObject()

            'objUserTemp = GetUser(GeneralManager.GetCurrentCompanyCode, rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID, objMessage)
            objSystemAccess = SystemAccessManager.GetServer(rObjSystemAccess.System_Code, objMessage)




            If Not (rObjUser.EmployeeAccess.AccessValue Is Nothing) Then
                Call EMSDB.DeleteUser(rObjUser, rMassDisabled, rStrSourceTableType, rObjSystemAccess.System_Code, objMessage)
            Else
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: DeleteUser - EmployeeAccess.AccessValue is nothing: " + "[" + rObjUser.Employee_ID.Trim + "][" + rObjUser.System_Code + "]", "")
            End If




            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, "", "", objMessage)
                objLastRequest.Previous_Status = objLastRequest.Request_Status
                objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
                SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)



            Else
                If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then
                    Dim objHistory As SystemAccess = New SystemAccess
                    objHistory.Company_Code = rObjSystemAccess.Company_Code
                    objHistory.System_Code = rObjSystemAccess.System_Code
                    objHistory.User_ID_Value = rObjSystemAccess.User_ID
                    objHistory.Request_Type = GeneralManager.GetRequestDelete
                    objHistory.Status_Value = rObjSystemAccess.Status
                    objMessage = SystemAccessManager.InsertHistory(objHistory, rStrEffectiveDate, rStrEffectiveTime)
                End If
                objSystemAccess.User_ID = rObjSystemAccess.User_ID
                objSystemAccess.Employee_ID = rObjSystemAccess.Employee_ID
                If rMassDisabled = True Then
                    objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                Else
                    objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                End If
                objSystemAccess.Requested_Effective_Date = IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime)

                objSystemAccess.Employee_ID = rObjUser.Employee_ID
                objSystemAccess.Employee_Name = rObjUser.User_Name

                SystemAccessManager.InsertRequest(objSystemAccess)

                Dim strEmpID As String
                Dim strUserID As String
                Dim strApprovalForm As String

                'Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
                'Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser("Request_Head_E1_Temp", rObjExternal.User_ID, objMessage)



                strEmpID = rObjUser.Employee_ID
                strUserID = rObjUser.Employee_ID
                strApprovalForm = rObjUser.Approval_Form

                Dim objRequest As SystemAccess = Nothing
                objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, "", "", objMessage)

                'save approval form
                If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then

                    If objRequest IsNot Nothing Then
                        objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
                        ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
                    End If
                End If
            End If

            '--- release lock
            objLocking = New Locking()
            objLocking.Company_Code = rObjSystemAccess.Company_Code
            objLocking.Section_ID = rObjSystemAccess.Section_ID
            objLocking.Record_ID = rObjSystemAccess.User_ID
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            '--- end of releasing lock

            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function TransferUser(ByVal rObjUser As EMS, ByVal rObjSystemAccess As SystemAccess) As MessageObject
        Dim objMessage As MessageObject = Nothing
        'Dim objUser As EmployeeProjectAccessInfoDTO
        Try
            'Transfer NCTSUser User
            'rObjUser.Action = "UPDATE"
            'objUser = EMSManager.GetUser(rObjSystemAccess.System_Code, "", rObjUser.StaffId, objMessage)
            'If objUser Is Nothing Then
            '    rObjUser.Action = "INSERT"
            'Else
            '    If objUser.User_ID = "" Then
            '        rObjUser.Action = "INSERT"
            '    End If
            'End If

            'rObjUser.Source_Table_Type = ""
            'EMSDB.InsertUpdateUser(rObjUser, objMessage)
            'rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable

            If (String.IsNullOrEmpty(rObjUser.EmployeeAccess.StaffId)) Then
                rObjUser.EmployeeAccess.StaffId = rObjUser.Employee_ID
            End If



            objMessage = New MessageObject

            If (objMessage.MsgCode = "") Then

                rObjUser.Source_Table_Type = ""
                BaseUserManager.InsertUpdateApplicationUser(rObjUser)

                rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable

                EMSDB.DeleteUser(rObjUser, False, GeneralManager.GetTemporaryTable, rObjSystemAccess.System_Code, objMessage)
                objMessage = ApprovalManager.DeleteApproval(rObjSystemAccess.System_Code, rObjUser.Employee_ID)

            End If

            If (rObjUser.Status_User = "I") Then
                EMSDB.UpdateEmployeeAccess(rObjSystemAccess.System_Code, rObjUser.EmployeeAccess, "Y", objMessage)
            Else
                EMSDB.UpdateEmployeeAccess(rObjSystemAccess.System_Code, rObjUser.EmployeeAccess, "", objMessage)
            End If


            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try



    End Function



#End Region

#Region "Public Methods (User Group)"


#End Region

#Region "Delegation and On Behalf"


    Public Shared Function GetE1DelegateEligibleProjects(ByVal User_ID As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

        '-----------------------------------------------------------------------------------------
        '---  1. This section check delegation eligible.                                            ---
        '-----------------------------------------------------------------------------------------

        If (String.IsNullOrEmpty(User_ID)) Then
            User_ID = GeneralManager.GetCurrentUserID
        End If

        Dim lstObjSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim lstEMS As List(Of EligibleProjects) = New List(Of EligibleProjects)

        Try
            rObjMessage = New MessageObject()

            lstEMS = EMSDB.GetE1DelegateEligibleProjects(User_ID, rObjMessage)

            'If (GeneralManager.GetCurrentUserID.ToLower() = "admin") Then
            '    Return GetE1Sys(rObjMessage)
            'End If

            If Not (lstEMS.Count > 0) Then
                Return lstObjSystemAccess
            Else
                lstObjSystemAccess = GetE1Sys(rObjMessage)

                For Each s As SystemAccess In lstObjSystemAccess.ToList
                    Dim blnFound = (From obj In lstEMS Where obj.Name = s.EMS_Project_Code).Any()
                    If blnFound = False Then
                        lstObjSystemAccess.Remove(s)
                    End If
                Next
            End If

            Return lstObjSystemAccess

        Catch ex As Exception
            Return lstObjSystemAccess
            Throw
        End Try

    End Function

    Public Shared Function CheckIsDelegationEligible(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check delegation eligible.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim bolEligible As Boolean = False

        Try
            rObjMessage = New MessageObject()
            bolEligible = EMSDB.CheckIsDelegationEligible(rStrSystemCode, rStrUserID, rObjMessage)
            Return bolEligible

        Catch ex As Exception
            Return bolEligible
            Throw
        End Try


    End Function

    Public Shared Function CheckIsOnBehalfEligible(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check on behalf eligible.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim bolEligible As Boolean = False

        Try
            rObjMessage = New MessageObject()
            bolEligible = EMSDB.CheckIsOnBehalfEligible(rStrSystemCode, rStrUserID, rObjMessage)
            Return bolEligible

        Catch ex As Exception
            Return bolEligible
            Throw
        End Try


    End Function

    Public Shared Function ReturnDelegationEligibleEmployee(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Return Delegation Eligible Employee                                       ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New List(Of EmployeeDTO)

        Try
            rObjMessage = New MessageObject()
            empDTO = EMSDB.ReturnDelegationEligibleEmployee(rStrSystemCode, GeneralManager.GetCurrentUserID, rObjMessage)
            Return empDTO

        Catch ex As Exception
            Return empDTO
            Throw
        End Try

    End Function

    Public Shared Function ReturnDelegationEligibleEmployeeCurrentUser(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Return Delegation Eligible Employee                                       ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New List(Of EmployeeDTO)

        Try
            rObjMessage = New MessageObject()
            empDTO = EMSDB.ReturnDelegationEligibleEmployee(rStrSystemCode, GeneralManager.GetCurrentUserID, rObjMessage)

            If Not (GeneralManager.GetCurrentUserID.ToLower() = "admin") Then
                Dim lsRepresentative = empDTO.Where(Function(x) x.StaffId = GeneralManager.GetCurrentUserID).ToList()
                empDTO = lsRepresentative
            End If

            Return empDTO.OrderBy(Function(x) x.FullName).ToList()

        Catch ex As Exception
            Return empDTO
            Throw
        End Try

    End Function

    Public Shared Function ReturnDelegationEligibleEmployeeWithoutCurrentUser(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Return Delegation Eligible Employee                                       ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New List(Of EmployeeDTO)

        Try
            rObjMessage = New MessageObject()
            empDTO = EMSDB.ReturnDelegationEligibleEmployee(rStrSystemCode, GeneralManager.GetCurrentUserID, rObjMessage)

            Dim lsRepresentative = empDTO _
            .Where(Function(x) x.StaffId <> GeneralManager.GetCurrentUserID()) _
            .OrderBy(Function(x) x.FullName) _
            .ToList()

            empDTO = lsRepresentative

            Return empDTO

        Catch ex As Exception
            Return empDTO
            Throw
        End Try

    End Function

    Public Shared Function ReturnOnBehalfEligibleEmployee(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Return OnBehalf Eligible Employee                               ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New List(Of EmployeeDTO)

        Try
            rObjMessage = New MessageObject()
            empDTO = EMSDB.ReturnOnBehalfEligibleEmployee(rStrSystemCode, GeneralManager.GetCurrentUserID, rObjMessage)
            Return empDTO

        Catch ex As Exception
            Return empDTO
            Throw
        End Try

    End Function

    Public Shared Function GetDelegationEmployees(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of DelegationSettingInfoDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Get On Behalf Employees                              ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New APIResp(Of DelegationSettingInfoDTO)

        Try
            rObjMessage = New MessageObject()

            empDTO = EMSDB.GetDelegationEmployees(rStrSystemCode, rObjMessage)

            Return empDTO

        Catch ex As Exception
            Return empDTO
            Throw
        End Try

    End Function

    Public Shared Function GetOnBehalfEmployees(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of OnBehalfSettingInfoDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Get On Behalf Employees                              ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New APIResp(Of OnBehalfSettingInfoDTO)

        Try
            rObjMessage = New MessageObject()
            empDTO = EMSDB.GetOnBehalfEmployees(rStrSystemCode, rObjMessage)

            Return empDTO

        Catch ex As Exception
            Return empDTO
            Throw
        End Try

    End Function

    Public Shared Function GetOnBehalfEmployeesList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of OnBehalfSettingInfoDTO)

        '-----------------------------------------------------------------------------------------
        '---  1. This section Get On Behalf Employees                              ---
        '-----------------------------------------------------------------------------------------

        Dim empDTO As New APIResp(Of OnBehalfSettingInfoDTO)

        Try
            rObjMessage = New MessageObject()
            empDTO = EMSDB.GetOnBehalfEmployees(rStrSystemCode, rObjMessage)
            Return empDTO.dataSet

        Catch ex As Exception
            Return empDTO.dataSet
            Throw
        End Try

    End Function

    Public Shared Sub UpdateDelegation(ByVal rStrSystemCode As String, ByVal content As DelegationExternalReqDTO, ByRef rObjMessage As MessageObject)

        Try

            rObjMessage = New MessageObject()
            EMSDB.UpdateDelegation(rStrSystemCode, content, rObjMessage)


        Catch ex As Exception
            rObjMessage.MsgCode = "EMSManager_UpdateDelegation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        End Try

    End Sub

    Public Shared Sub UpdateOnbehalf(ByVal rStrSystemCode As String, ByVal content As OnBehalfExternalReqDTO, ByRef rObjMessage As MessageObject)

        Try

            rObjMessage = New MessageObject()
            EMSDB.UpdateOnbehalf(rStrSystemCode, content, rObjMessage)


        Catch ex As Exception
            rObjMessage.MsgCode = "EMSManager_UpdateOnbehalf"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        End Try

    End Sub
#End Region

    Public Shared Function SubmitUser(ByVal rObjExternal As EMS) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Server insertion/updating.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objApproval As Approval = Nothing
        Dim objExternalTemp As EMS = Nothing
        Dim objExternalLive As EMS = Nothing
        Dim objUser As User = Nothing
        Dim strApprovalRequest As String = ""
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strEmailCC As String = ""


        Try

            objMessage = New MessageObject()
            rObjExternal.Created_By = GeneralManager.GetCurrentUserID
            rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
            rObjExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, objMessage)

            If rObjExternal.Action = "UPDATE" Then
                strApprovalRequest = GeneralManager.GetRequestModify
            Else
                strApprovalRequest = GeneralManager.GetRequestNew
            End If

            Call EMSDB.InsertUpdateUser(rObjExternal, objMessage)

            'ApprovalManager.FillApprovalStatus(rObjExternal, GeneralManager.GetTemporaryTable, objMessage)


            Dim strEmpID As String
            Dim strUserID As String
            Dim strApprovalForm As String

            'Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
            'Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser("Request_Head_E1_Temp", rObjExternal.User_ID, objMessage)



            strEmpID = rObjExternal.Employee_ID
            strUserID = rObjExternal.User_ID
            strApprovalForm = rObjExternal.Approval_Form

            Dim objRequest As SystemAccess = Nothing
            'save approval form
            If strApprovalForm <> "" And rObjExternal.Action <> "INSERT" Then
                objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
                If objRequest IsNot Nothing Then
                    objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
                    ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
                End If
            End If


            Dim strRequestID As String = ""
            objSystemAccess.User_ID = rObjExternal.User_ID
            objSystemAccess.Employee_ID = rObjExternal.Employee_ID

            If objMessage.MsgCode = "" Then
                If objExternalTemp IsNot Nothing Then
                    objSystemAccess.Previous_Status = objExternalTemp.Approval_Status
                End If

                If rObjExternal.Action = "INSERT" And rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    objSystemAccess.Employee_ID = rObjExternal.Employee_ID
                    objSystemAccess.Request_Type = strApprovalRequest
                    objSystemAccess.Requested_Effective_Date = IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time)
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                    objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
                    SystemAccessManager.InsertRequest(objSystemAccess)
                    rObjExternal.Request_ID = objSystemAccess.Request_ID
                ElseIf rObjExternal.Action = "UPDATE" And rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    If rObjExternal.Request_ID = "" Then
                        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjExternal.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
                        If objLastRequest IsNot Nothing Then
                            objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
                            rObjExternal.Request_ID = objLastRequest.Request_ID
                        End If
                    End If
                    objSystemAccess.Request_ID = rObjExternal.Request_ID
                    objSystemAccess.Request_By = objRequest.Request_By
                    objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
                    SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

                    objSystemAccess.Requested_Effective_Date = rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time
                    objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
                    SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

                    objSystemAccess.Status = GeneralManager.GetStatusActive
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                    SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
                Else
                    objSystemAccess.Employee_ID = rObjExternal.Employee_ID
                    objSystemAccess.Request_Type = strApprovalRequest
                    objSystemAccess.Requested_Effective_Date = IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time)
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                    objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
                    SystemAccessManager.InsertRequest(objSystemAccess)
                    rObjExternal.Request_ID = objSystemAccess.Request_ID
                End If



                BaseUserManager.InsertUpdateRequestUser(rObjExternal)
            End If

            '--- release lock
            'If (rObjExternal.Action = "UPDATE") Then
            objLocking = New Locking()
            objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
            objLocking.Section_ID = rObjExternal.Section_ID
            objLocking.Record_ID = rObjExternal.User_ID
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            'End If

            Return objMessage

        Catch ex As SqlException
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] E1SysUserEntry SubmitUser" + ex.ToString())
            Return objMessage
            Throw
        Catch exMsg As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] E1SysUserEntry SubmitUser" + exMsg.ToString())
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjUser As EMS) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objMessage As MessageObject = New MessageObject
        Try

            objMessage = New MessageObject()
            objMessage = InsertUpdateUserWithoutApproval(rObjUser, GeneralManager.GetConnectionString)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjUser As EMS, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Server insertion/updating.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objMessageResult As MessageObject = Nothing
        Dim objApproval As Approval = Nothing
        Dim objUserTemp As EMS = Nothing

        Dim objUser As User = Nothing
        Dim strApprovalRequest As String = GeneralManager.GetRequestNew
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Try

            objMessage = New MessageObject()
            objMessageResult = New MessageObject()
            rObjUser.Created_ByName = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_ByName = GeneralManager.GetCurrentUserID
            objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rStrConnString, objMessage)
            If objUser IsNot Nothing Then
                rObjUser.Created_By = 1
                rObjUser.LastUpdated_By = 1
            End If
            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, objMessage)
            objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval

            ''Insert/Update to Temp Table
            'If rObjUser.Action = "INSERT" Then
            '    'INSERT
            '    strApprovalRequest = GeneralManager.GetRequestNew
            '    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '    'Dim UserID As String = ""
            '    'UserID = EMSManager.GetUserIDByEmployeeID(rObjUser.System_Code, rObjUser.Employee_ID, objMessage, rStrConnString)

            '    'intUserID = GetUserIDByADAccount(rObjRCS.System_Code, rObjRCS.Account_Name, objMessage)

            '    rObjUser.Action = "INSERT"
            '    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable

            '    'If UserID <> "" Then
            '    '    'objMessage.MsgCode = "DuplicationRecordUser"
            '    '    'objMessage.MsgType = "W"
            '    '    'Return objMessage
            '    '    rObjUser.Action = "UPDATE"
            '    '    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '    'Else
            '    '    rObjUser.Action = "INSERT"
            '    '    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '    'End If

            'Else
            '    strApprovalRequest = GeneralManager.GetRequestModify
            '    'UPDATE
            '    If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
            '        'UPDATE, from TEMP screen
            '        rObjUser.Action = "UPDATE"
            '        rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '    Else
            '        'UPDATE, from Actual screen

            '        objUserTemp = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.Employee_ID, objMessage)
            '        If Not (String.IsNullOrEmpty(objUserTemp.Status)) Then
            '            rObjUser.Action = "UPDATE"
            '            rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '        Else
            '            rObjUser.Action = "INSERT"
            '            rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '        End If

            '    End If
            'End If


            Call EMSDB.InsertUpdateUser(rObjUser, objMessageResult)
            If objMessageResult.MsgCode <> "" Then Return objMessageResult
            Dim strRequestID As String = ""
            objSystemAccess.User_ID = rObjUser.User_ID
            If objMessage.MsgCode = "" Then
                If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    objSystemAccess.Employee_ID = rObjUser.Employee_ID
                    objSystemAccess.Request_Type = strApprovalRequest
                    objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                    objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
                    objMessage = SystemAccessManager.InsertRequest(objSystemAccess, rStrConnString)
                    strRequestID = objMessage.ReturnKey
                End If
            End If
            If objMessage.MsgCode <> "" Then Return objMessage

            If objMessage.MsgCode <> "" Then Return objMessage
            Dim objHistory As SystemAccess = New SystemAccess
            objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
            objHistory.System_Code = rObjUser.System_Code
            objHistory.User_ID_Value = rObjUser.Employee_ID
            If strApprovalRequest = GeneralManager.GetRequestNew Then
                objHistory.Request_Type = GeneralManager.GetRequestNew
            Else
                objHistory.Request_Type = GeneralManager.GetRequestModify
            End If

            objHistory.Request_ID = strRequestID
            objHistory.Status_Value = rObjUser.Status_User

            objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time, rStrConnString)


            '--- release lock
            If (rObjUser.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
                objLocking.Section_ID = rObjUser.Section_ID
                objLocking.Record_ID = rObjUser.User_ID
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            End If
            If objMessage.MsgCode = "" Then
                objMessage = objMessageResult
            End If
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetUserIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrUserEmployeeID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Server record.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As New EMS
        rObjMessage = New MessageObject()

        Try

            objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserEmployeeID, rObjMessage)
            If Not (String.IsNullOrEmpty(objUser.Status)) Then
                Return objUser.Employee_ID
            Else
                objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, "", rStrUserEmployeeID, rObjMessage)
                If Not (String.IsNullOrEmpty(objUser.Status)) Then
                    Return objUser.Employee_ID
                End If
            End If

        Catch ex As Exception
            Return ""
            Throw
        End Try

        Return ""
    End Function

    Public Shared Function InsertUpdateUserOnly(ByVal rObjRCS As RCS, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Server insertion/updating.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objMessageResult As MessageObject = Nothing
        Dim objApproval As Approval = Nothing
        Dim objRCSLive As RCS = Nothing
        Dim objRCSTemp As RCS = Nothing

        Dim objUser As User = Nothing
        Dim strApprovalRequest As String = ""
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Try

            objMessage = New MessageObject()
            objMessageResult = New MessageObject()
            rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
            rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
            objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rStrConnString, objMessage)
            If objUser IsNot Nothing Then
                rObjRCS.Created_By = 1
                rObjRCS.LastUpdated_By = 1
            End If
            Dim objSystemAccess As SystemAccess = New SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, objMessage)
            objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval



            Call RCSDB.InsertUpdateUser(rObjRCS, rStrConnString, objMessageResult)
            If objMessageResult.MsgCode <> "" Then Return objMessageResult

            '--- release lock
            If (rObjRCS.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
                objLocking.Section_ID = rObjRCS.Section_ID
                objLocking.Record_ID = rObjRCS.User_ID
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            End If
            If objMessage.MsgCode = "" Then
                objMessage = objMessageResult
            End If
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetE1Sys(ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstObjSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

        Try

            rObjMessage = New MessageObject()
            Dim rtn = SystemAccessManager.GetServers("", "", "", GeneralManager.GetStatusActive, rObjMessage, "")

            For Each s As SystemAccess In rtn
                If s.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
                    lstObjSystemAccess.Add(s)
                End If
            Next

            Return lstObjSystemAccess

        Catch ex As Exception
            Return lstObjSystemAccess
            Throw
        End Try

    End Function
End Class
