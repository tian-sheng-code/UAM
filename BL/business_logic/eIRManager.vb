Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography
Imports System.DirectoryServices
Imports System.Text

Public Class eIRManager
    Inherits BaseUserManager

#Region "Constructors"

    Public Sub New()
    End Sub

#End Region

#Region "User Public Methods"

    Public Shared Function GetUserList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of eIR)

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds User List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim lstUserProfile As List(Of eIR) = New List(Of eIR)
        rObjMessage = New MessageObject()

        lstUserProfile = eIRDB.GetUserList(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrStatus, rObjMessage, rStrSort)
        Return lstUserProfile
    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As eIR

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As eIR = Nothing

        Try
            rObjMessage = New MessageObject()
            objUser = eIRDB.GetUser(rStrSystemCode, rStrUserID, rStrSourceTableType, rObjMessage)
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function UpdateUserStatus(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rBolStatus As Boolean) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user status update.                                          ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = Nothing
        objMessage = New MessageObject()
        Dim sMsg As String = String.Empty

        sMsg = eIRDB.UpdateUserStatus(rStrSystemCode, rStrEmployeeID, rBolStatus, objMessage)

        Return sMsg

    End Function

    Public Shared Function GetRoleList(ByVal rStrSystemCode As String) As List(Of eIRRoles)

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Role List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim lstRole As List(Of eIRRoles) = New List(Of eIRRoles)
        objMessage = New MessageObject()

        lstRole = eIRDB.GetRoleList(rStrSystemCode, objMessage)

        Return lstRole

    End Function

    Public Shared Function SubmitUser(ByVal rObjExternal As eIR) As MessageObject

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
            ElseIf rObjExternal.Action = GeneralManager.GetRequestReactivate Then
                strApprovalRequest = GeneralManager.GetRequestReactivate
            ElseIf rObjExternal.Action = GeneralManager.GetRequestDisable Then
                strApprovalRequest = GeneralManager.GetRequestDisable
            Else
                strApprovalRequest = GeneralManager.GetRequestNew
            End If

            Call eIRDB.InsertUpdateUser(rObjExternal, objMessage)



            Dim strEmpID As String
            Dim strUserID As String
            Dim strApprovalForm As String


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
            Return objMessage
            Throw
        Catch exMsg As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function TransferUser(ByVal rObjUser As eIR, ByVal rObjSystemAccess As SystemAccess) As MessageObject
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject

            If (rObjUser.EmployeeAccess.bitStatus = True) Then
                eIRDB.UpdateEmployeeAccess(rObjSystemAccess.System_Code, rObjUser.EmployeeAccess, objMessage)
            Else
                eIRDB.UpdateEmployeeAccess(rObjSystemAccess.System_Code, rObjUser.EmployeeAccess, objMessage)
            End If

            If (objMessage.MsgCode = "") Then

                rObjUser.Source_Table_Type = ""
                BaseUserManager.InsertUpdateApplicationUser(rObjUser)

                rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable

                eIRDB.DeleteUser(rObjUser, rObjUser.Source_Table_Type, rObjSystemAccess.System_Code, objMessage)
                objMessage = ApprovalManager.DeleteApproval(rObjSystemAccess.System_Code, rObjUser.Employee_ID)

            End If


            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try



    End Function

    Public Shared Function DeleteUser(ByVal rObjUser As eIR, ByVal rObjSystemAccess As SystemAccess, ByVal rMassDisabled As Boolean, ByVal rStrSourceTableType As String, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String) As MessageObject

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



            Call eIRDB.DeleteUser(rObjUser, rStrSourceTableType, rObjSystemAccess.System_Code, objMessage)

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




    Public Shared Function GetCompanyList(ByVal rStrSystemCode As String) As List(Of eIRCompany)

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Role List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim lstCompany As List(Of eIRCompany) = New List(Of eIRCompany)
        objMessage = New MessageObject()

        lstCompany = eIRDB.GetCompanyList(rStrSystemCode, objMessage)

        Return lstCompany

    End Function

    Private Shared Function GeneratePassword(ByVal rIntPasswordLength As Integer) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section generates a random password with the specified length.           ---
        '---  2. The password will only contain digits and letters                             ---
        '---     (either lowercase or uppercase)                                               ---
        '---  3. Example: generating a password of 6 chars                                     ---
        '---     Dim password As String = GeneratePassword(6)                                  ---
        '-----------------------------------------------------------------------------------------

        Dim strPassword As String = String.Empty
        Dim rnd As New Random()

        While strPassword.Length < rIntPasswordLength
            Select Case rnd.Next(3)
                Case 0
                    '--- Numeric Chars
                    strPassword += Convert.ToChar(rnd.Next(48, 58))
                Case 1
                    '--- Upper Chars
                    strPassword += Convert.ToChar(rnd.Next(65, 91))
                Case 2
                    '--- Lower Chars
                    strPassword += Convert.ToChar(rnd.Next(97, 123))
            End Select
        End While

        Return Convert.ToString(strPassword)

    End Function

    Private Shared Function GetMd5Hash(ByVal rStrInput As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section makes use of MD5 hashing algorithm to hash an input              ---
        '---     string and return the hash as a 32 character hexadecimal string               ---
        '---  2. MD5 is a one-way procedure, you can only encrypt it.                          ---
        '-----------------------------------------------------------------------------------------

        '--- Create a new instance of the MD5 object.
        Dim md5Hasher As MD5 = MD5.Create()

        '--- Convert the input string to a byte array and compute the hash.
        Dim data As Byte() = md5Hasher.ComputeHash(Encoding.[Default].GetBytes(rStrInput))

        '--- Create a new Stringbuilder to collect the bytes and create a string.
        Dim sBuilder As New StringBuilder()

        '--- Loop through each byte of the hashed data and format each one as a hexadecimal string.
        For i As Integer = 0 To data.Length - 1
            sBuilder.Append(data(i).ToString("x2"))
        Next

        '--- Return the hexadecimal string.
        Return sBuilder.ToString()

    End Function
#End Region

End Class
