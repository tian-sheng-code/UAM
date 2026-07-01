Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.Diagnostics.Eventing
Imports System.Net.Http
Imports System.Runtime.Remoting
Imports System.Text
Imports System.Web.Script.Serialization
Imports Newtonsoft.Json
Imports NPOI.OpenXml4Net.OPC.Internal
Imports RestSharp
Imports WebApiUtilities

Public Class RCSDB

#Region "Private Functions"

    Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "account_name"
                Return "a.ncharAccountName"
            Case "account_name desc"
                Return "a.ncharAccountName DESC"
            Case "user_name"
                Return "a.ncharName"
            Case "user_name desc"
                Return "a.ncharName DESC"
            Case "user_login_id"
                Return "a.nvarcharUserID"
            Case "user_login_id desc"
                Return "a.nvarcharUserID DESC"
            Case "role_desc"
                Return "c.ncharRoleName"
            Case "role_desc desc"
                Return "c.ncharRoleName DESC"
            Case "department_desc"
                Return "d.ncharDepartmentName"
            Case "department_desc desc"
                Return "d.ncharDepartmentName DESC"
            Case "email"
                Return "b.ncharEmail"
            Case "email desc"
                Return "b.ncharEmail DESC"
            Case "status_user"
                Return "a.bitStatus"
            Case "status_user desc"
                Return "a.bitStatus DESC"
            Case "confirmation"
                Return "a.bitComfirm"
            Case "confirmation desc"
                Return "a.bitComfirm DESC"
            Case "allow_login"
                Return "a.bitLogin"
            Case "allow_login desc"
                Return "a.bitLogin DESC"
            Case "employee_id"
                Return "b.ncharEmployeeID"
            Case "employee_id desc"
                Return "b.ncharEmployeeID DESC"
            Case Else
                Return "a.ncharName"
        End Select

    End Function

    Private Shared Function GetRoleTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)

            Case "role_name"
                Return "a.ncharRoleName"
            Case "role_name desc"
                Return "a.ncharRoleName DESC"
            Case "role_desc"
                Return "a.nvarcharDescription"
            Case "role_desc desc"
                Return "a.nvarcharDescription DESC"
            Case Else
                Return "a.ncharRoleName"
        End Select

    End Function

    Private Shared Sub ResetCredentialSession(objSystemAccess As SystemAccess)

        If WebApiManager.SessionExpired Or WebApiManager.ClientId <> objSystemAccess.EMS_Api_Client_Id Then
            WebApiManager.ConfigureWebApiClientCredentials(objSystemAccess.EMS_Api_Token_URL, "UAM", objSystemAccess.EMS_Api_Client_Id, objSystemAccess.EMS_Api_Client_Secret)
        End If

    End Sub

    Private Shared Function ConvertToNullableBool(value As String) As Object
        If value = GeneralManager.GetYesCode Then
            Return True
        ElseIf value = GeneralManager.GetNoCode Then
            Return False
        Else
            Return Nothing
        End If
    End Function

    Private Shared Function ConvertToDbValue(val As String) As Object
        If val = GeneralManager.GetYesCode Then Return 1
        If val = GeneralManager.GetNoCode Then Return 0
        Return DBNull.Value
    End Function

    Private Shared Function ExecuteApi(objSystemAccess As SystemAccess, url As String, method As Method, Optional body As Object = Nothing, Optional logPrefix As String = "") As String

        Dim responseString As String = Nothing

        ResetCredentialSession(objSystemAccess)

        Dim jsonBody = If(body IsNot Nothing, JsonConvert.SerializeObject(body), Nothing)

        Dim responseWebAPI = WebApiManager.InvokeWebApi(Of Object)(url, method,
                                New Dictionary(Of String, String) From {{"Content-Type", "application/json"}},
                                Nothing, jsonBody).Result

        If responseWebAPI IsNot Nothing Then
            responseString = responseWebAPI.ToString()
            GeneralManager.Log($"{logPrefix} WebApi: {responseString}")
        End If

        If String.IsNullOrEmpty(responseString) Then

            Dim config = JsonConvert.DeserializeObject(Of OAuthApiConfig)(GeneralManager.GetOAuthApiConfig)
            Dim clientAPI As New OAuthApiClient(config.OAuthUrl, config.ClientId, config.ClientSecret, config.ClientHostName, config.DssAgentUrl)

            Dim oauthResponse = If(method = Method.GET,
                                       clientAPI.GetAsync(url).GetAwaiter().GetResult(),
                                       clientAPI.PostAsync(body, url).GetAwaiter().GetResult())

            If oauthResponse IsNot Nothing Then
                responseString = oauthResponse.ToString()
                GeneralManager.Log($"{logPrefix} OAuth: {responseString}")
            End If
        End If

        Return responseString
    End Function

    Private Shared Function BuildUrl(objSystemAccess As SystemAccess,
                                     endpoint As String,
                                     Optional queryParams As IEnumerable(Of KeyValuePair(Of String, Object)) = Nothing,
                                     Optional includeEmptyParams As Boolean = False) As String

        Dim baseUrl = $"{objSystemAccess.EMS_Api_URL.TrimEnd("/")}/{endpoint}?Company={Uri.EscapeDataString(objSystemAccess.Conn_DatabaseName)}"

        If queryParams Is Nothing OrElse queryParams.Count = 0 Then
            Return baseUrl
        End If

        Dim queryParts As New List(Of String)

        For Each kvp In queryParams
            If kvp.Value Is Nothing Then Continue For

            ' Handle multiple values (e.g. arrays, lists)
            If TypeOf kvp.Value Is IEnumerable(Of Object) AndAlso Not TypeOf kvp.Value Is String Then
                For Each item In CType(kvp.Value, IEnumerable(Of Object))
                    If item Is Nothing Then Continue For
                    Dim value = ConvertValue(item)
                    If includeEmptyParams OrElse Not String.IsNullOrWhiteSpace(value) Then
                        queryParts.Add($"{kvp.Key}={Uri.EscapeDataString(value)}")
                    End If
                Next
            Else
                Dim value = ConvertValue(kvp.Value)
                If includeEmptyParams OrElse Not String.IsNullOrWhiteSpace(value) Then
                    queryParts.Add($"{kvp.Key}={Uri.EscapeDataString(value)}")
                End If
            End If
        Next

        If queryParts.Count = 0 Then
            Return baseUrl
        End If

        Return $"{baseUrl}&{String.Join("&", queryParts)}"
    End Function

    Private Shared Function ConvertValue(value As Object) As String
        If value Is Nothing Then Return Nothing

        If TypeOf value Is Boolean Then
            Return value.ToString().ToLower() ' true / false
        End If

        If TypeOf value Is DateTime Then
            Return CType(value, DateTime).ToString("yyyy-MM-ddTHH:mm:ss")
        End If

        Return value.ToString()
    End Function

    Private Shared Function ExtractUserId(responseString As String) As Integer
        Dim item = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseString)

        If item IsNot Nothing AndAlso item.ContainsKey("intUserID") Then
            Return Convert.ToInt32(item("intUserID"))
        End If

        Return 0
    End Function

    Private Shared Function BuildUserOrdinals(r As SqlDataReader) As UserOrdinals

        Dim ord As New UserOrdinals()

        ord.UserID = r.GetOrdinal("intUserID")
        ord.UserLogin = r.GetOrdinal("nvarcharUserID")
        ord.UserName = r.GetOrdinal("ncharName")
        ord.Status = r.GetOrdinal("bitStatus")
        ord.RoleID = r.GetOrdinal("intRoleID")
        ord.RoleName = r.GetOrdinal("ncharRoleName")
        ord.JoinedDate = r.GetOrdinal("datetimeJoinedDate")
        ord.Confirm = r.GetOrdinal("bitComfirm")
        ord.ConfirmDate = r.GetOrdinal("datetimeComfirmationDate")
        ord.AccountName = r.GetOrdinal("ncharAccountName")
        ord.Login = r.GetOrdinal("bitLogin")
        ord.CompanyID = r.GetOrdinal("intCompanyID")
        ord.Attempt = r.GetOrdinal("intnAttempt")
        ord.FullName = r.GetOrdinal("nvarcharFullName")
        ord.BankAcc = r.GetOrdinal("nvarcharBankAccountNo")
        ord.ResignDate = r.GetOrdinal("datetimeResignationDate")
        ord.DeptID = r.GetOrdinal("intDepartmentID")
        ord.DeptName = r.GetOrdinal("ncharDepartmentName")
        ord.Email = r.GetOrdinal("ncharEmail")
        ord.EmpID = r.GetOrdinal("ncharEmployeeID")
        ord.EmpGroup = r.GetOrdinal("nvarcharEmployeeGroup")

        ' optional fields (safe check)
        ord.DeptHeadID = SafeGetOrdinal(r, "intDepartmentHeadID")
        ord.MobileNo = SafeGetOrdinal(r, "ncharMobileNo")
        ord.PhoneNo = SafeGetOrdinal(r, "ncharPhoneNo")
        ord.JobTitle = SafeGetOrdinal(r, "ncharJobTitle")
        ord.Description = SafeGetOrdinal(r, "nvarcharDescription")
        ord.EffectiveDate = SafeGetOrdinal(r, "Effective_Date")

        Return ord

    End Function

    Private Shared Sub MapUser(reader As SqlDataReader,
                           obj As RCS,
                           ord As UserOrdinals,
                           includeExtended As Boolean,
                           sourceTableType As String)

        obj.User_ID = reader.GetInt32(ord.UserID)
        obj.User_Login_ID = GetString(reader, ord.UserLogin)
        obj.User_Name = GetString(reader, ord.UserName)
        obj.Status_User = GetBool(reader, ord.Status)

        obj.Role_ID = GetInt(reader, ord.RoleID)
        obj.Role_Desc = GetString(reader, ord.RoleName)

        obj.Joined_Date = GetDate(reader, ord.JoinedDate)
        obj.Confirmation = GetBool(reader, ord.Confirm)
        obj.Confirmation_Date = GetDate(reader, ord.ConfirmDate)

        obj.Account_Name = GetString(reader, ord.AccountName)
        obj.Allow_Login = GetBool(reader, ord.Login)
        obj.Company_ID = GetInt(reader, ord.CompanyID)
        obj.Attempt = GetSmallInt(reader, ord.Attempt)

        obj.Full_Name = GetString(reader, ord.FullName)
        obj.Bank_Account_No = GetString(reader, ord.BankAcc)

        obj.Resignation_Date = GetDate(reader, ord.ResignDate)

        obj.Department_ID = GetInt(reader, ord.DeptID)
        obj.Department_Desc = GetString(reader, ord.DeptName)

        obj.Email = GetString(reader, ord.Email)
        obj.Employee_ID = GetString(reader, ord.EmpID)
        obj.Employee_Group = GetString(reader, ord.EmpGroup)

        ' ---------------- EXTENDED ONLY FOR GetUser ----------------
        If includeExtended Then

            If ord.DeptHeadID >= 0 AndAlso Not reader.IsDBNull(ord.DeptHeadID) Then
                obj.Department_Head_ID = reader.GetInt32(ord.DeptHeadID)
            End If

            If ord.MobileNo >= 0 Then obj.Mobile_No = GetString(reader, ord.MobileNo)
            If ord.PhoneNo >= 0 Then obj.Phone_No = GetString(reader, ord.PhoneNo)
            If ord.JobTitle >= 0 Then obj.Job_Title = GetString(reader, ord.JobTitle)
            If ord.Description >= 0 Then obj.Description = GetString(reader, ord.Description)

        End If

        ' ---------------- TEMP TABLE ----------------
        If sourceTableType = GeneralManager.GetTemporaryTable Then
            If ord.EffectiveDate >= 0 AndAlso Not reader.IsDBNull(ord.EffectiveDate) Then
                Dim dt = reader.GetDateTime(ord.EffectiveDate)
                obj.Effective_Date = Format(dt, GeneralManager.GetDateTimeEntryFormatConfig)
                obj.Effective_Time = Format(dt, GeneralManager.GetTimeEntryFormatConfig)
            End If
        End If

    End Sub

    Private Shared Function GetString(r As SqlDataReader, i As Integer) As String
        If r.IsDBNull(i) Then Return Nothing
        Return r.GetString(i).Trim()
    End Function

    Private Shared Function GetStringRaw(r As SqlDataReader, i As Integer) As String
        If r.IsDBNull(i) Then Return Nothing
        Return r.GetString(i)
    End Function

    Private Shared Function GetInt(r As SqlDataReader, i As Integer) As Integer
        If r.IsDBNull(i) Then Return 0
        Return r.GetInt32(i)
    End Function

    Private Shared Function GetSmallInt(r As SqlDataReader, i As Integer) As Integer
        If r.IsDBNull(i) Then Return 0
        Return r.GetInt16(i)
    End Function

    Private Shared Function GetBool(r As SqlDataReader, i As Integer) As Boolean
        If r.IsDBNull(i) Then Return False
        Return r.GetBoolean(i)
    End Function

    Private Shared Function GetDate(r As SqlDataReader, i As Integer) As String
        If r.IsDBNull(i) Then Return Nothing
        Return Format(r.GetDateTime(i), GeneralManager.GetDateTimeEntryFormatConfig)
    End Function

    Private Shared Function SafeGetOrdinal(r As SqlDataReader, name As String) As Integer
        Try
            Return r.GetOrdinal(name)
        Catch
            Return -1
        End Try
    End Function

    Private Shared Function ParseApiResponse(responseString As String, functionName As String) As ApiResponse(Of Object)

        If String.IsNullOrWhiteSpace(responseString) Then
            Throw New Exception($"{functionName}: Empty API response")
        End If

        Try

            Dim responseObj As ApiResponse(Of Object) = JsonConvert.DeserializeObject(Of ApiResponse(Of Object))(responseString)
            If responseObj Is Nothing Then
                Throw New Exception($"{functionName}: API response is null")
            End If

            If String.IsNullOrWhiteSpace(responseObj.Status) Then
                Throw New Exception($"{functionName}: Missing response status")
            End If

            If functionName = "InsertUserFromApi" OrElse functionName = "UpdateUserFromApi" Then

                If responseObj.Status.ToUpper() <> "SUCCESS" Then
                    Throw New Exception($"{functionName}: {responseObj.Message}")
                End If

                If responseObj.TblUserM Is Nothing Then
                    Throw New Exception($"{functionName}: tblUserM is missing")
                End If

                If responseObj.TblUserD Is Nothing Then
                    Throw New Exception($"{functionName}: tblUserD is missing")
                End If

            End If

            Return responseObj

        Catch ex As Exception

            Throw New Exception(
                    $"{functionName}: Invalid API response format - {ex.Message}",
                    ex)

        End Try

    End Function

    Private Shared Function HandleApiResponse(response As ApiResponse(Of Object), ByRef rObjMessage As MessageObject) As Boolean

        If response Is Nothing Then
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = "Null API response"
            Return False
        End If

        If response.Status IsNot Nothing AndAlso response.Status.ToLower() = "success" Then

            rObjMessage.MsgType = "S"
            rObjMessage.MsgBody = response.Message

            Return True

        Else

            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = response.Message

            GeneralManager.Log($"API Failed: {response.Message}")

            Return False

        End If

    End Function
#End Region

#Region "Private Function for Insert/Update User"
    Private Const TEMP_TABLE_USER_ID_OFFSET As Integer = 1000
    Private Const SQL_DUPLICATE_KEY_ERROR As Integer = 2627
    Private Const SQL_CONSTRAINT_ERROR As Integer = 2601

    ''' <summary>
    ''' Gets the next available User ID, checking both main and temporary tables if needed
    ''' </summary>
    Private Shared Function GetNextUserID(conSQL As SqlConnection, trnSQL As SqlTransaction, sourceTableType As String) As Integer
        Dim maxID As Integer = GetMaxIDFromTable(conSQL, trnSQL, "tblUserM")

        If sourceTableType = GeneralManager.GetTemporaryTable Then
            Dim tempMaxID As Integer = GetMaxIDFromTable(conSQL, trnSQL, "tblUserM" & GeneralManager.GetTemporaryTable)
            If tempMaxID > maxID Then
                maxID = tempMaxID
            End If
            maxID += TEMP_TABLE_USER_ID_OFFSET
        End If

        Return maxID + 1
    End Function

    ''' <summary>
    ''' Retrieves the maximum User ID from a specified table
    ''' </summary>
    Private Shared Function GetMaxIDFromTable(conSQL As SqlConnection, trnSQL As SqlTransaction, tableName As String) As Integer
        Using sqlCmd As New SqlCommand("SELECT COALESCE(MAX(intUserID), 0) as intUserID FROM " & tableName, conSQL, trnSQL)
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

            Using sqlReader = sqlCmd.ExecuteReader()
                If sqlReader.Read Then
                    Return sqlReader.GetInt32(0)
                End If
            End Using
        End Using

        Return 0
    End Function

    ''' <summary>
    ''' Executes INSERT or UPDATE on the user master table
    ''' </summary>
    Private Shared Sub ExecuteUserMasterUpdate(conSQL As SqlConnection, trnSQL As SqlTransaction, rObjRCS As RCS)
        Dim isInsert As Boolean = rObjRCS.Action = "INSERT"
        Dim tablePrefix As String = "tblUserM" & rObjRCS.Source_Table_Type

        Dim strSQL As String = If(isInsert,
            BuildUserMasterInsertSQL(tablePrefix, rObjRCS.Source_Table_Type),
            BuildUserMasterUpdateSQL(tablePrefix, rObjRCS.Source_Table_Type))

        Using sqlCmd As New SqlCommand(strSQL, conSQL, trnSQL)
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            AddUserMasterParameters(sqlCmd, rObjRCS)
            sqlCmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Builds parameterized INSERT statement for user master table
    ''' </summary>
    Private Shared Function BuildUserMasterInsertSQL(tablePrefix As String, sourceTableType As String) As String
        Dim sb As New StringBuilder()

        sb.AppendLine("INSERT INTO " & tablePrefix & " (")
        If sourceTableType = GeneralManager.GetTemporaryTable Then
            sb.AppendLine("  intUserID,")
        End If
        sb.AppendLine("  nvarcharUserID,")
        sb.AppendLine("  ncharName,")
        sb.AppendLine("  nvarcharFullName,")
        sb.AppendLine("  nvarcharBankAccountNo,")
        sb.AppendLine("  nvarcharEmployeeGroup,")
        sb.AppendLine("  intRoleID,")
        sb.AppendLine("  bitComfirm,")
        sb.AppendLine("  datetimeJoinedDate,")
        sb.AppendLine("  datetimeComfirmationDate,")
        sb.AppendLine("  datetimeResignationDate,")
        sb.AppendLine("  bitStatus,")
        sb.AppendLine("  ncharAccountName,")
        sb.AppendLine("  bitLogin,")
        sb.AppendLine("  intCompanyID,")
        If sourceTableType = GeneralManager.GetTemporaryTable Then
            sb.AppendLine("  Effective_Date,")
        End If
        sb.AppendLine("  nvarcharLastUserName,")
        sb.AppendLine("  intLastUserID,")
        sb.AppendLine("  smalldatetimeTimeStamp")
        sb.AppendLine(")")

        sb.AppendLine("VALUES (")
        If sourceTableType = GeneralManager.GetTemporaryTable Then
            sb.AppendLine("  @user_id,")
        End If
        sb.AppendLine("  @user_login_id,")
        sb.AppendLine("  @user_name,")
        sb.AppendLine("  @full_name,")
        sb.AppendLine("  @bank_account_no,")
        sb.AppendLine("  @emp_group,")
        sb.AppendLine("  @role_id,")
        sb.AppendLine("  @confirm,")
        sb.AppendLine("  @joined_date,")
        sb.AppendLine("  @confirmation_date,")
        sb.AppendLine("  @resignation_date,")
        sb.AppendLine("  @status,")
        sb.AppendLine("  @account_name,")
        sb.AppendLine("  @login,")
        sb.AppendLine("  @company_id,")
        If sourceTableType = GeneralManager.GetTemporaryTable Then
            sb.AppendLine("  @Effective_Date,")
        End If
        sb.AppendLine("  @last_user_name,")
        sb.AppendLine("  @last_user_id,")
        sb.AppendLine("  GETDATE()")
        sb.AppendLine(")")

        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Builds parameterized UPDATE statement for user master table
    ''' </summary>
    Private Shared Function BuildUserMasterUpdateSQL(tablePrefix As String, sourceTableType As String) As String
        Dim sb As New StringBuilder()

        sb.AppendLine("UPDATE " & tablePrefix)
        sb.AppendLine("SET ncharName = @user_name,")
        sb.AppendLine("    nvarcharFullName = @full_name,")
        sb.AppendLine("    nvarcharBankAccountNo = @bank_account_no,")
        sb.AppendLine("    nvarcharEmployeeGroup = @emp_group,")
        sb.AppendLine("    nvarcharUserID = @user_login_id,")
        sb.AppendLine("    intRoleID = @role_id,")
        sb.AppendLine("    bitComfirm = @confirm,")
        sb.AppendLine("    datetimeJoinedDate = @joined_date,")
        sb.AppendLine("    datetimeComfirmationDate = @confirmation_date,")
        sb.AppendLine("    datetimeResignationDate = @resignation_date,")
        sb.AppendLine("    bitStatus = @status,")
        sb.AppendLine("    bitLogin = @login,")
        sb.AppendLine("    intCompanyID = @company_id,")
        sb.AppendLine("    intnAttempt = @attempt,")
        If sourceTableType = GeneralManager.GetTemporaryTable Then
            sb.AppendLine("    Effective_Date = @Effective_Date,")
        End If
        sb.AppendLine("    nvarcharLastUserName = @last_user_name,")
        sb.AppendLine("    intLastUserID = @last_user_id,")
        sb.AppendLine("    smalldatetimeTimeStamp = GETDATE()")
        sb.AppendLine("WHERE intUserID = @user_id")

        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Adds parameters to user master SQL command
    ''' </summary>
    Private Shared Sub AddUserMasterParameters(sqlCmd As SqlCommand, rObjRCS As RCS)
        With sqlCmd.Parameters
            .AddWithValue("@user_id", rObjRCS.User_ID)
            .AddWithValue("@user_login_id", rObjRCS.User_Login_ID)
            .AddWithValue("@account_name", rObjRCS.Account_Name)
            .AddWithValue("@user_name", rObjRCS.User_Name)
            .AddWithValue("@full_name", rObjRCS.Full_Name)

            ' Bank account handling
            Dim bankAccount As String = GetBankAccountForSite(rObjRCS.Bank_Account_No)
            .AddWithValue("@bank_account_no", bankAccount)

            .AddWithValue("@bank_code", "")
            .AddWithValue("@branch_code", "")
            .AddWithValue("@emp_group", GetNullableString(rObjRCS.Employee_Group))
            .AddWithValue("@role_id", GetNullableInteger(rObjRCS.Role_ID))
            .AddWithValue("@confirm", rObjRCS.Confirmation)
            .AddWithValue("@joined_date", DBNull.Value)
            .AddWithValue("@confirmation_date", DBNull.Value)
            .AddWithValue("@resignation_date", DBNull.Value)
            .AddWithValue("@company_id", DBNull.Value)
            .AddWithValue("@status", rObjRCS.Status_User)
            .AddWithValue("@login", rObjRCS.Allow_Login)

            ' Reset attempt count if login is allowed
            Dim attempt As Integer = If(rObjRCS.Allow_Login, 0, rObjRCS.Attempt)
            .AddWithValue("@attempt", attempt)

            .AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
            .AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
            .AddWithValue("@Effective_Date", FormatEffectiveDate(rObjRCS.Effective_Date, rObjRCS.Effective_Time))
        End With
    End Sub

    ''' <summary>
    ''' Executes INSERT or UPDATE on the user details table
    ''' </summary>
    Private Shared Sub ExecuteUserDetailsUpdate(conSQL As SqlConnection, trnSQL As SqlTransaction, rObjRCS As RCS)
        Dim isInsert As Boolean = rObjRCS.Action = "INSERT"
        Dim tablePrefix As String = "tblUserD" & rObjRCS.Source_Table_Type

        ' Skip insert if User_ID is 0
        If isInsert AndAlso rObjRCS.User_ID = 0 Then
            Return
        End If

        Dim strSQL As String = If(isInsert,
            BuildUserDetailsInsertSQL(tablePrefix),
            BuildUserDetailsUpdateSQL(tablePrefix))

        Using sqlCmd As New SqlCommand(strSQL, conSQL, trnSQL)
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            AddUserDetailsParameters(sqlCmd, rObjRCS)
            sqlCmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Builds parameterized INSERT statement for user details table
    ''' </summary>
    Private Shared Function BuildUserDetailsInsertSQL(tablePrefix As String) As String
        Return String.Format(
            "INSERT INTO {0} (" & vbCrLf &
            "  intUserID, ncharEmployeeID, ncharEmail, ncharMobileNo, ncharPhoneNo," & vbCrLf &
            "  ncharJobTitle, nvarcharDescription, intDepartmentID, intDepartmentHeadID," & vbCrLf &
            "  nvarcharLastUserName, intLastUserID, smalldatetimeTimeStamp)" & vbCrLf &
            "VALUES (" & vbCrLf &
            "  @user_id, @employee_id, @email, @mobile_no, @phone_no," & vbCrLf &
            "  @job_title, @description, @department_id, @department_head_id," & vbCrLf &
            "  @last_user_name, @last_user_id, GETDATE())",
            tablePrefix)
    End Function

    ''' <summary>
    ''' Builds parameterized UPDATE statement for user details table
    ''' </summary>
    Private Shared Function BuildUserDetailsUpdateSQL(tablePrefix As String) As String
        Return String.Format(
            "UPDATE {0} SET " & vbCrLf &
            "  ncharEmployeeID = @employee_id," & vbCrLf &
            "  ncharEmail = @email," & vbCrLf &
            "  ncharMobileNo = @mobile_no," & vbCrLf &
            "  ncharPhoneNo = @phone_no," & vbCrLf &
            "  ncharJobTitle = @job_title," & vbCrLf &
            "  nvarcharDescription = @description," & vbCrLf &
            "  intDepartmentID = @department_id," & vbCrLf &
            "  intDepartmentHeadID = @department_head_id," & vbCrLf &
            "  nvarcharLastUserName = @last_user_name," & vbCrLf &
            "  intLastUserID = @last_user_id," & vbCrLf &
            "  smalldatetimeTimeStamp = GETDATE()" & vbCrLf &
            "WHERE intUserID = @user_id",
            tablePrefix)
    End Function

    ''' <summary>
    ''' Adds parameters to user details SQL command
    ''' </summary>
    Private Shared Sub AddUserDetailsParameters(sqlCmd As SqlCommand, rObjRCS As RCS)
        With sqlCmd.Parameters
            .AddWithValue("@user_id", rObjRCS.User_ID)
            .AddWithValue("@employee_id", rObjRCS.Employee_ID)
            .AddWithValue("@email", rObjRCS.Email)
            .AddWithValue("@mobile_no", "")
            .AddWithValue("@phone_no", "")
            .AddWithValue("@job_title", "")
            .AddWithValue("@description", rObjRCS.Description)
            .AddWithValue("@department_id", GetNullableInteger(rObjRCS.Department_ID))
            .AddWithValue("@department_head_id", GetNullableInteger(rObjRCS.Department_Head_ID))
            .AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
            .AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
        End With
    End Sub

    ''' <summary>
    ''' Gets bank account number based on site, returns empty string if not applicable
    ''' </summary>
    Private Shared Function GetBankAccountForSite(bankAccountNo As String) As String
        Dim allowedSites As String() = {"UAM MMSH", "UAM MMDG", "UAM MMTJ", "UAM MMZJ"}
        Dim siteName As String = GeneralManager.GetUAMSiteName().ToUpper()

        Return If(allowedSites.Contains(siteName), bankAccountNo, "")
    End Function

    ''' <summary>
    ''' Returns DBNull.Value if string is empty, otherwise returns the string value
    ''' </summary>
    Private Shared Function GetNullableString(value As String) As Object
        Return If(String.IsNullOrEmpty(value), DBNull.Value, value)
    End Function

    ''' <summary>
    ''' Returns DBNull.Value if integer is 0, otherwise returns the integer value
    ''' </summary>
    Private Shared Function GetNullableInteger(value As Integer) As Object
        Return If(value = 0, DBNull.Value, value)
    End Function

    ''' <summary>
    ''' Formats the effective date and time
    ''' </summary>
    Private Shared Function FormatEffectiveDate(effectiveDate As String, effectiveTime As String) As String
        If String.IsNullOrEmpty(effectiveDate) Then
            Return Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " &
                   Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        Else
            Return effectiveDate & " " & effectiveTime
        End If
    End Function

    ''' <summary>
    ''' Handles SQL exceptions with appropriate error messaging
    ''' </summary>
    Private Shared Sub HandleSqlException(sqlEx As SqlException, rObjMessage As MessageObject)
        Select Case sqlEx.Number
            Case SQL_DUPLICATE_KEY_ERROR, SQL_CONSTRAINT_ERROR
                rObjMessage.MsgCode = "DuplicationRecordUser"
                rObjMessage.MsgType = "W"
            Case Else
                rObjMessage.MsgCode = "InsertingUpdatingUser"
                rObjMessage.MsgType = "E"
        End Select
        rObjMessage.MsgNumber = sqlEx.Number
    End Sub
#End Region

#Region "Public Functions (User)"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String,
                                    ByVal rStrAccountName As String, ByVal rStrUserID As String, ByVal rStrUserName As String,
                                    ByVal rStrEmail As String, ByVal rStrDepartment As String,
                                    ByVal rStrRole As String, ByVal rStrStatus As String,
                                    ByVal rStrConfirm As String, ByVal rStrLogin As String,
                                    ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of RCS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objRCS As RCS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstRCS As List(Of RCS) = New List(Of RCS)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

            Try
                conSQL.Open()

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select a.*, b.ncharEmail, b.ncharEmployeeID,b.intDepartmentID , c.ncharRoleName, d.ncharDepartmentName "
                strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
                strSQL = strSQL & "         Left Join tblUserD" & rStrSourceTableType & " as b on a.intUserID = b.intUserID "
                strSQL = strSQL & "         Left Join tblRole as c on c.intRoleID = a.intRoleID "
                strSQL = strSQL & "         Left Join tblDepartment as d on d.intDepartmentID = b.intDepartmentID "
                strSQL = strSQL & "Where  (a.ncharAccountName like @account_name or @account_name is null) and "
                strSQL = strSQL & "       (a.nvarcharUserID = @user_id or @user_id is null) and "
                strSQL = strSQL & "       (a.ncharName like @user_name or @user_name is null) and "
                strSQL = strSQL & "       (b.ncharEmail like @email or @email is null) and "
                strSQL = strSQL & "       (c.ncharRoleName like @role or @role is null) and "
                strSQL = strSQL & "       (d.ncharDepartmentName like @department or @department is null) and "
                strSQL = strSQL & "       (a.bitComfirm = @confirm or @confirm is null) and "
                strSQL = strSQL & "       (a.bitLogin = @login or @login is null) and "
                If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                    strSQL = strSQL & "  (b.ncharEmployeeID in ( "
                    For i = 0 To lstEmployeeMaster.Count - 1
                        If i <> 0 Then
                            strSQL = strSQL & ","
                        End If
                        strSQL = strSQL & " @emp_id" & i.ToString & " "
                    Next
                    strSQL = strSQL & "   )) and "
                End If
                strSQL = strSQL & "       (a.bitStatus = @status or @status is null)  "
                strSQL = strSQL & "Order  By " & RCSDB.GetUserTableSortBy(rStrSort) & " "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
                sqlCmd.Parameters.AddWithValue("@account_name", IIf(rStrAccountName = "", DBNull.Value, "%" & rStrAccountName & "%"))
                sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
                sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
                sqlCmd.Parameters.AddWithValue("@role", IIf(rStrRole = "", DBNull.Value, "%" & rStrRole & "%"))
                sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))

                sqlCmd.Parameters.AddWithValue("@status", ConvertToDbValue(rStrStatus))
                sqlCmd.Parameters.AddWithValue("@confirm", ConvertToDbValue(rStrConfirm))
                sqlCmd.Parameters.AddWithValue("@login", ConvertToDbValue(rStrLogin))

                If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                    For i = 0 To lstEmployeeMaster.Count - 1
                        sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                    Next
                End If
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                Dim ord = BuildUserOrdinals(sqlReader)

                While sqlReader.Read()
                    Dim obj As New RCS()

                    obj.System_Code = rStrSystemCode
                    obj.System_Description = objSystemAccess.System_Description
                    obj.System_CompanyName = objSystemAccess.System_CompanyName

                    MapUser(sqlReader, obj, ord, False, rStrSourceTableType)

                    lstRCS.Add(obj)
                End While

                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUsers"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

        Else
            Try
                lstRCS = GetUsersFromApi(objSystemAccess, rStrSourceTableType, rStrAccountName, rStrUserID,
                                        rStrUserName, rStrEmail, rStrDepartment, rStrRole,
                                        rStrStatus, rStrConfirm, rStrLogin, lstEmployeeMaster, rObjMessage)
            Catch ex As Exception
                rObjMessage.MsgCode = "GettingUsers_API"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw
            End Try

        End If

        If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
            For Each obj In lstRCS
                ApprovalManager.FillApprovalStatus(obj, rStrSourceTableType, rObjMessage)
                obj.Source_Table_Type = GeneralManager.GetTemporaryTable
            Next
        End If

        Return lstRCS

    End Function

    Public Shared Function GetAccessDataSet(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Group Company list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------

            strSQL = "Select * From ( "
            strSQL = strSQL & "select cast(a.intUserID as varchar) as UserID, b.ncharRoleName "
            strSQL = strSQL & " from tblUserM" & rStrSourceTableType & " a"
            strSQL = strSQL & "   LEFT JOIN tblRole as b on a.intRoleID = b.intRoleID"
            strSQL = strSQL & ") as Result "
            strSQL = strSQL & " Where UserID = @user_id "
            strSQL = strSQL & " order by UserID, ncharRoleName "

            sqlCmd.CommandType = CommandType.Text
            '------------------------------------------------------------------------------------------------
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)

            sqlCmd.CommandText = strSQL
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As Integer, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As RCS 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objRCS As RCS = New RCS()
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader

        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select a.*, b.ncharEmail, b.intDepartmentID, b.ncharEmployeeID, b.ncharMobileNo, b.ncharPhoneNo, b.ncharJobTitle, b.nvarcharDescription, c.ncharRoleName, d.ncharDepartmentName, b.intDepartmentHeadID "
                strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
                strSQL = strSQL & "         Left Join tblUserD" & rStrSourceTableType & " as b on a.intUserID = b.intUserID "
                strSQL = strSQL & "         Left Join tblRole as c on c.intRoleID = a.intRoleID "
                strSQL = strSQL & "         Left Join tblDepartment as d on d.intDepartmentID = b.intDepartmentID "
                strSQL = strSQL & "Where  (a.intUserID = @user_id) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                Dim ord = BuildUserOrdinals(sqlReader)

                While sqlReader.Read()
                    objRCS.System_Code = rStrSystemCode
                    objRCS.System_Description = objSystemAccess.System_Description
                    objRCS.System_CompanyName = objSystemAccess.System_CompanyName

                    MapUser(sqlReader, objRCS, ord, True, rStrSourceTableType)
                End While
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUser"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

        Else
            Try
                objRCS = GetUserFromApi(objSystemAccess, rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

            Catch ex As Exception
                rObjMessage.MsgCode = "GettingUser_API"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
            End Try
        End If

        ApprovalManager.FillApprovalStatus(objRCS, rStrSourceTableType, rObjMessage)

        Return objRCS

    End Function

    Public Shared Sub InsertUpdateUser(ByVal rObjRCS As RCS, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, rObjMessage)
        rObjRCS.System_Description = objSystemAccess.System_Description

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            'Using conSQL As New SqlConnection(GeneralManager.GetServerConnectionString(
            '    objSystemAccess.Conn_ServerName,
            '    objSystemAccess.Conn_DatabaseName,
            '    objSystemAccess.Conn_UserId,
            '    objSystemAccess.Conn_Password))

            '    conSQL.Open()

            '    Using trnSQL = conSQL.BeginTransaction()
            '        Try
            '            ' Ensure User_ID is set for insert operations
            '            If rObjRCS.Action = "INSERT" Then
            '                If rObjRCS.User_ID = 0 Then
            '                    rObjRCS.User_ID = GetNextUserID(conSQL, trnSQL, rObjRCS.Source_Table_Type)
            '                End If
            '            End If

            '            ' Execute main user record operation
            '            ExecuteUserMasterUpdate(conSQL, trnSQL, rObjRCS)

            '            ' Execute user details operation
            '            ExecuteUserDetailsUpdate(conSQL, trnSQL, rObjRCS)

            '            trnSQL.Commit()

            '            ' Post-transaction operations
            '            BaseUserManager.InsertUpdateApplicationUser(rObjRCS)
            '            rObjMessage.ReturnKey = rObjRCS.User_ID

            '        Catch sqlEx As SqlException
            '            trnSQL.Rollback()
            '            HandleSqlException(sqlEx, rObjMessage)
            '            Throw

            '        Catch ex As Exception
            '            trnSQL.Rollback()
            '            rObjMessage.MsgCode = "InsertingUpdatingUser"
            '            rObjMessage.MsgType = "E"
            '            Throw
            '        End Try
            '    End Using
            'End Using

            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""
            Dim sqlReader As SqlDataReader

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()
            Dim trnSQL = conSQL.BeginTransaction()

            Try
                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmd.Transaction = trnSQL

                '--- Insert / Update

                If (rObjRCS.Action = "INSERT") Then 'INSERT
                    '------------------------------------------------------------------------------------------------
                    If rObjRCS.User_ID = "0" Then
                        strSQL = ""
                        strSQL = " Select coalesce(MAX(intUserID), 0) as intUserID FROM tblUserM"
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlReader = sqlCmd.ExecuteReader()
                        If sqlReader.Read = True Then
                            rObjRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID")) + 1
                        End If
                        sqlReader.Close()
                        strSQL = ""
                        strSQL = " Select coalesce(MAX(intUserID), 0) as intUserID FROM tblUserM" & GeneralManager.GetTemporaryTable
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlReader = sqlCmd.ExecuteReader()
                        If sqlReader.Read = True Then
                            If sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID")) + 1 > rObjRCS.User_ID Then
                                rObjRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID")) + 1
                            End If
                        End If
                        sqlReader.Close()
                        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then rObjRCS.User_ID = rObjRCS.User_ID + 1000
                    End If

                    strSQL = ""
                    strSQL = strSQL & "INSERT INTO tblUserM" & rObjRCS.Source_Table_Type & " ( "
                    If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                        strSQL = strSQL & "  intUserID, "
                    End If
                    strSQL = strSQL & "  nvarcharUserID,"
                    strSQL = strSQL & "  ncharName, "
                    strSQL = strSQL & "  nvarcharFullName, "
                    strSQL = strSQL & "  nvarcharBankAccountNo, "
                    strSQL = strSQL & "  nvarcharEmployeeGroup, "
                    strSQL = strSQL & "  intRoleID, "
                    strSQL = strSQL & "  bitComfirm, "
                    strSQL = strSQL & "  datetimeJoinedDate, "
                    strSQL = strSQL & "  datetimeComfirmationDate, "
                    strSQL = strSQL & "  datetimeResignationDate, "
                    strSQL = strSQL & "  bitStatus, "
                    strSQL = strSQL & "  ncharAccountName, "
                    strSQL = strSQL & "  bitLogin, "
                    strSQL = strSQL & "  intCompanyID, "
                    If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                        strSQL = strSQL & "   Effective_Date, "
                    End If
                    strSQL = strSQL & "  nvarcharLastUserName, "
                    strSQL = strSQL & "  intLastUserID, "
                    strSQL = strSQL & "  smalldatetimeTimeStamp "
                    strSQL = strSQL & "  ) "
                    strSQL = strSQL & "Values ( "
                    If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                        strSQL = strSQL & "   @user_id,"
                    End If
                    strSQL = strSQL & "  @user_login_id, "
                    strSQL = strSQL & "  @user_name, "
                    strSQL = strSQL & "  @full_name, "
                    strSQL = strSQL & "  @bank_account_no, "
                    strSQL = strSQL & "  @emp_group, "
                    strSQL = strSQL & "  @role_id, "
                    strSQL = strSQL & "  @confirm, "
                    strSQL = strSQL & "  @joined_date, "
                    strSQL = strSQL & "  @confirmation_date, "
                    strSQL = strSQL & "  @resignation_date, "
                    strSQL = strSQL & "  @status, "
                    strSQL = strSQL & "  @account_name, "
                    strSQL = strSQL & "  @login, "
                    strSQL = strSQL & "  @company_id, "
                    If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                        strSQL = strSQL & "   @Effective_Date,"
                    End If
                    strSQL = strSQL & "  @last_user_name, "
                    strSQL = strSQL & "  @last_user_id, "
                    strSQL = strSQL & "  getdate() "
                    strSQL = strSQL & ") "
                    '------------------------------------------------------------------------------------------------
                Else 'UPDATE
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Update tblUserM" & rObjRCS.Source_Table_Type & " "
                    strSQL = strSQL & "Set      ncharName                   = @user_name, "
                    strSQL = strSQL & "         nvarcharFullName            = @full_name, "
                    strSQL = strSQL & "         nvarcharBankAccountNo       = @bank_account_no, "
                    strSQL = strSQL & "         nvarcharEmployeeGroup       = @emp_group, "
                    strSQL = strSQL & "         nvarcharUserID              = @user_login_id, "
                    strSQL = strSQL & "         intRoleID                   = @role_id, "
                    strSQL = strSQL & "         bitComfirm                  = @confirm, "
                    strSQL = strSQL & "         datetimeJoinedDate          = @joined_date, "
                    strSQL = strSQL & "         datetimeComfirmationDate    = @confirmation_date, "
                    strSQL = strSQL & "         datetimeResignationDate     = @resignation_date, "
                    strSQL = strSQL & "         bitStatus                   = @status, "
                    strSQL = strSQL & "         bitLogin                    = @login, "
                    strSQL = strSQL & "         intCompanyID                = @company_id, "
                    strSQL = strSQL & "         intnAttempt                 = @attempt, "
                    If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                        strSQL = strSQL & "       Effective_Date              = @Effective_Date, "
                    End If
                    strSQL = strSQL & "         nvarcharLastUserName        = @last_user_name, "
                    strSQL = strSQL & "         intLastUserID               = @last_user_id, "
                    strSQL = strSQL & "         smalldatetimeTimeStamp      = getdate() "
                    strSQL = strSQL & "Where  intUserID                     = @user_id "
                    '------------------------------------------------------------------------------------------------
                End If


                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                sqlCmd.Parameters.AddWithValue("@user_login_id", rObjRCS.User_Login_ID)
                sqlCmd.Parameters.AddWithValue("@account_name", rObjRCS.Account_Name)
                sqlCmd.Parameters.AddWithValue("@user_name", rObjRCS.User_Name)

                sqlCmd.Parameters.AddWithValue("@full_name", rObjRCS.Full_Name)
                If (GeneralManager.GetUAMSiteName().ToUpper = "UAM MMSH" Or GeneralManager.GetUAMSiteName().ToUpper = "UAM MMDG" Or GeneralManager.GetUAMSiteName().ToUpper = "UAM MMTJ" Or GeneralManager.GetUAMSiteName().ToUpper = "UAM MMZJ") Then
                    sqlCmd.Parameters.AddWithValue("@bank_account_no", rObjRCS.Bank_Account_No)
                Else
                    sqlCmd.Parameters.AddWithValue("@bank_account_no", "")
                End If

                sqlCmd.Parameters.AddWithValue("@bank_code", "")
                sqlCmd.Parameters.AddWithValue("@branch_code", "")
                sqlCmd.Parameters.AddWithValue("@emp_group", IIf(rObjRCS.Employee_Group = "", DBNull.Value, rObjRCS.Employee_Group))
                sqlCmd.Parameters.AddWithValue("@role_id", IIf(rObjRCS.Role_ID = 0, DBNull.Value, rObjRCS.Role_ID))
                sqlCmd.Parameters.AddWithValue("@confirm", rObjRCS.Confirmation)

                sqlCmd.Parameters.AddWithValue("@joined_date", DBNull.Value)
                sqlCmd.Parameters.AddWithValue("@confirmation_date", DBNull.Value)
                sqlCmd.Parameters.AddWithValue("@resignation_date", DBNull.Value)
                sqlCmd.Parameters.AddWithValue("@company_id", DBNull.Value)
                sqlCmd.Parameters.AddWithValue("@status", rObjRCS.Status_User)
                sqlCmd.Parameters.AddWithValue("@login", rObjRCS.Allow_Login)

                If rObjRCS.Allow_Login = True Then rObjRCS.Attempt = 0
                sqlCmd.Parameters.AddWithValue("@attempt", rObjRCS.Attempt)
                sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
                sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
                sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time))

                sqlCmd.ExecuteNonQuery()


                If (rObjRCS.Action = "INSERT") Then 'INSERT
                    If rObjRCS.Source_Table_Type = "" Then
                        strSQL = ""
                        strSQL = " Select coalesce(MAX(intUserID), 0) as intUserID FROM tblUserM"
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlReader = sqlCmd.ExecuteReader()
                        If sqlReader.Read = True Then
                            rObjRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
                        End If
                        sqlReader.Close()
                    End If


                    If rObjRCS.User_ID <> 0 Then
                        '------------------------------------------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "INSERT INTO tblUserD" & rObjRCS.Source_Table_Type & " ( "
                        strSQL = strSQL & "  intUserID, "
                        strSQL = strSQL & "  ncharEmployeeID, "
                        strSQL = strSQL & "  ncharEmail, "
                        strSQL = strSQL & "  ncharMobileNo, "
                        strSQL = strSQL & "  ncharPhoneNo, "
                        strSQL = strSQL & "  ncharJobTitle, "
                        strSQL = strSQL & "  nvarcharDescription, "
                        strSQL = strSQL & "  intDepartmentID, "
                        strSQL = strSQL & "  intDepartmentHeadID, "
                        strSQL = strSQL & "  nvarcharLastUserName, "
                        strSQL = strSQL & "  intLastUserID, "
                        strSQL = strSQL & "  smalldatetimeTimeStamp "
                        strSQL = strSQL & "  ) "
                        strSQL = strSQL & "Values ( "
                        strSQL = strSQL & "  @user_id, "
                        strSQL = strSQL & "  @employee_id, "
                        strSQL = strSQL & "  @email, "
                        strSQL = strSQL & "  @mobile_no, "
                        strSQL = strSQL & "  @phone_no, "
                        strSQL = strSQL & "  @job_title, "
                        strSQL = strSQL & "  @description, "
                        strSQL = strSQL & "  @department_id, "
                        strSQL = strSQL & "  @department_head_id, "
                        strSQL = strSQL & "  @last_user_name, "
                        strSQL = strSQL & "  @last_user_id, "
                        strSQL = strSQL & "  getdate() "
                        strSQL = strSQL & ") "
                    End If

                    '------------------------------------------------------------------------------------------------
                Else 'UPDATE
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Update tblUserD" & rObjRCS.Source_Table_Type & " "
                    strSQL = strSQL & "Set      ncharEmployeeID             = @employee_id, "
                    strSQL = strSQL & "         ncharEmail                  = @email, "
                    strSQL = strSQL & "         ncharMobileNo               = @mobile_no, "
                    strSQL = strSQL & "         ncharPhoneNo                = @phone_no, "
                    strSQL = strSQL & "         ncharJobTitle               = @job_title, "
                    strSQL = strSQL & "         nvarcharDescription         = @description, "
                    strSQL = strSQL & "         intDepartmentID             = @department_id, "
                    strSQL = strSQL & "         intDepartmentHeadID         = @department_head_id, "
                    strSQL = strSQL & "         nvarcharLastUserName        = @last_user_name, "
                    strSQL = strSQL & "         intLastUserID               = @last_user_id, "
                    strSQL = strSQL & "         smalldatetimeTimeStamp      = getdate() "
                    strSQL = strSQL & "Where  intUserID                     = @user_id "
                    '------------------------------------------------------------------------------------------------
                End If

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                sqlCmd.Parameters.AddWithValue("@employee_id", rObjRCS.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@email", rObjRCS.Email)
                sqlCmd.Parameters.AddWithValue("@mobile_no", "")
                sqlCmd.Parameters.AddWithValue("@phone_no", "")
                sqlCmd.Parameters.AddWithValue("@job_title", "")
                sqlCmd.Parameters.AddWithValue("@description", rObjRCS.Description)
                sqlCmd.Parameters.AddWithValue("@department_id", IIf(rObjRCS.Department_ID = 0, DBNull.Value, rObjRCS.Department_ID))
                sqlCmd.Parameters.AddWithValue("@department_head_id", IIf(rObjRCS.Department_Head_ID = 0, DBNull.Value, rObjRCS.Department_Head_ID))
                sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
                sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                trnSQL.Commit()

                BaseUserManager.InsertUpdateApplicationUser(rObjRCS)

                rObjMessage.ReturnKey = rObjRCS.User_ID
            Catch ex As SqlException
                trnSQL.Rollback()
                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "DuplicationRecordUser"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "InsertingUpdatingUser"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number
                Throw
            Catch exMsg As Exception
                trnSQL.Rollback()
                rObjMessage.MsgCode = "InsertingUpdatingUser"
                rObjMessage.MsgType = "E"
                Throw
            Finally
                trnSQL.Dispose()
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            If (rObjRCS.Action = "INSERT") Then 'INSERT                
                InsertUserFromApi(objSystemAccess, rObjRCS, rObjMessage)
            Else
                UpdateUserFromApi(objSystemAccess, rObjRCS, rObjMessage)
            End If

            BaseUserManager.InsertUpdateApplicationUser(rObjRCS)

            rObjMessage.ReturnKey = rObjRCS.User_ID
        End If

    End Sub

    Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, rObjMessage)

        If (String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL)) Then
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()
            Dim trnSQL = conSQL.BeginTransaction()

            Try
                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmd.Transaction = trnSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update tblUserM" & rObjUser.Source_Table_Type & " "
                strSQL = strSQL & "Set  Effective_Date              = @Effective_Date,   "
                strSQL = strSQL & "     nvarcharLastUserName        = @last_user_name, "
                strSQL = strSQL & "     smalldatetimeTimeStamp      = getdate() "
                strSQL = strSQL & "Where  intUserID                 IN (select intUserID from  tblUserD" & rObjUser.Source_Table_Type & "   where ncharEmployeeID =  @emp_id )"
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@last_user_name", rObjUser.LastUpdated_ByName)
                sqlCmd.Parameters.AddWithValue("@last_user_id", rObjUser.LastUpdated_By)
                sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

                sqlCmd.ExecuteNonQuery()
                trnSQL.Commit()

                rObjMessage.ReturnKey = rObjUser.User_ID
            Catch ex As SqlException
                trnSQL.Rollback()
                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "UpdateEffectiveDate"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "UpdateEffectiveDate"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                trnSQL.Dispose()
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            Try
                UpdateUserTempEffectiveDateFromApi(objSystemAccess, rObjUser, rObjMessage)

            Catch ex As Exception
                rObjMessage.MsgCode = "UpdateEffectiveDate_API"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
            End Try
        End If


    End Sub

    Public Shared Sub UpdateUserHOD(ByVal rSystemCode As String, ByVal rIntDepartmentHeadID As Integer, ByVal rIntReplacementDepartmentHeadID As Integer, ByVal rStrLastUpdatedBy As String, ByVal rStrLastUpdatedByName As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            strSQL = ""
            strSQL = strSQL & "Update tblUserD "
            strSQL = strSQL & "Set      intDepartmentHeadID         = @replacement_department_head_id, "
            strSQL = strSQL & "         nvarcharLastUserName        = @last_user_name, "
            strSQL = strSQL & "         intLastUserID               = @last_user_id, "
            strSQL = strSQL & "         smalldatetimeTimeStamp      = getdate() "
            strSQL = strSQL & "Where  intDepartmentHeadID           = @department_head_id "
            '------------------------------------------------------------------------------------------------


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@replacement_department_head_id", rIntReplacementDepartmentHeadID)
            sqlCmd.Parameters.AddWithValue("@department_head_id", rIntDepartmentHeadID)
            sqlCmd.Parameters.AddWithValue("@last_user_name", rStrLastUpdatedByName)
            sqlCmd.Parameters.AddWithValue("@last_user_id", rStrLastUpdatedBy)

            sqlCmd.ExecuteNonQuery()


            strSQL = ""
            '------------------------------------------------------------------------------------------------
            strSQL = strSQL & "Update tblDeputyDepartmentHead "
            strSQL = strSQL & "Set      intDepartmentHeadID         = @replacement_department_head_id, "
            strSQL = strSQL & "         smalldatetimeUpdate      = getdate() "
            strSQL = strSQL & "Where  intDepartmentHeadID           = @department_head_id "
            '------------------------------------------------------------------------------------------------


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@replacement_department_head_id", rIntReplacementDepartmentHeadID)
            sqlCmd.Parameters.AddWithValue("@department_head_id", rIntDepartmentHeadID)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUser"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingUser"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function CheckActiveHODUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rIntUserID As Integer, ByRef rObjMessage As MessageObject) As Boolean 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim blnResult As Boolean = False
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   tblUserM as a "
            strSQL = strSQL & "         Inner Join tblUserD as b on a.intUserID = b.intDepartmentHeadID "
            strSQL = strSQL & "         Inner Join tblRole as c on c.intRoleID = a.intRoleID and c.bitDepartmentHeadRole = 1 "
            strSQL = strSQL & "Where  (a.intUserID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rIntUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                blnResult = True
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnResult

    End Function

    Public Shared Function GetUserIDByADAccount(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrADAccount As String, ByRef rObjMessage As MessageObject) As Integer 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim intResult As Integer = 0
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
                strSQL = strSQL & "Where  (a.ncharAccountName = @ad_account) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@ad_account", rStrADAccount)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                If sqlReader.Read() Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intUserID")).Equals(DBNull.Value)) Then
                        intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
                    End If
                End If
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUser"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            Try
                intResult = GetUserIDByADAccountFromApi(objSystemAccess, rStrSystemCode, rStrSourceTableType, rStrADAccount, rObjMessage)
            Catch ex As Exception
                rObjMessage.MsgCode = "GetUserIDByADAccountFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw

            End Try
        End If


        Return intResult

    End Function

    Public Shared Function GetUserIDByLoginID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserLoginID As String, ByRef rObjMessage As MessageObject) As Integer 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim intResult As Integer = 0
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
                strSQL = strSQL & "Where  (a.nvarcharUserID = @user_login_id) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_login_id", rStrUserLoginID)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                If sqlReader.Read() Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intUserID")).Equals(DBNull.Value)) Then
                        intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
                    End If
                End If
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUser"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            Try
                intResult = GetUserIDByLoginIDFromApi(objSystemAccess, rStrSystemCode, rStrSourceTableType, rStrUserLoginID, rObjMessage)
            Catch ex As Exception
                rObjMessage.MsgCode = "GetUserIDByLoginIDFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw

            End Try
        End If


        Return intResult

    End Function

    Public Shared Function GetUserIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Integer 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim intResult As Integer = 0
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader

        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select intUserID, ncharEmployeeID "
                strSQL = strSQL & "From    tblUserD" & rStrSourceTableType & "  "
                strSQL = strSQL & "Where  (ncharEmployeeID = @user_login_id) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_login_id", rStrUserEmployeeID)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                If sqlReader.Read() Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intUserID")).Equals(DBNull.Value)) Then
                        intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
                    End If
                End If
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUser"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            Try
                intResult = GetUserIDByEmployeeIDFromApi(objSystemAccess, rStrSystemCode, rStrSourceTableType, rStrUserEmployeeID, rObjMessage)
            Catch ex As Exception
                rObjMessage.MsgCode = "GetUserIDByEmployeeIDFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw

            End Try
        End If


        Return intResult

    End Function

    Public Shared Sub DeleteUser(ByVal rObjRCS As RCS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()
            Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmd.Transaction = trnSQL

                If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    '------------------------------------------------------------------------------------------------
                    '--- Delete from temporary table
                    '------------------------------------------------------------------------------------------------

                    strSQL = ""
                    strSQL = strSQL & "Delete FROM tblUSERD" & rObjRCS.Source_Table_Type & " "
                    strSQL = strSQL & "Where  intUserID      = @user_id "
                    '------------------------------------------------------------------------------------------------
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                    sqlCmd.ExecuteNonQuery()


                    strSQL = ""
                    strSQL = strSQL & "Delete FROM tblUserM" & rObjRCS.Source_Table_Type & " "
                    strSQL = strSQL & "Where  intUserID      = @user_id "
                    '------------------------------------------------------------------------------------------------
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                    sqlCmd.ExecuteNonQuery()

                Else
                    '------------------------------------------------------------------------------------------------
                    '--- delete from Actual Table (Insert to Temp Table with inactive status)
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = "if exists(select top 1 1 from tblUserM" & GeneralManager.GetTemporaryTable & " where intUserID = @user_id) "
                    strSQL = strSQL & "Delete from tblUserM" & GeneralManager.GetTemporaryTable & " where intUserID = @user_id "
                    strSQL = strSQL & "Insert into tblUserM" & GeneralManager.GetTemporaryTable & " ( "
                    strSQL = strSQL & "  intUserID, "
                    strSQL = strSQL & "  nvarcharUserID,"
                    strSQL = strSQL & "  ncharName, "
                    strSQL = strSQL & "  nvarcharFullName, "
                    strSQL = strSQL & "  nvarcharBankAccountNo, "
                    strSQL = strSQL & "  nvarcharEmployeeGroup, "
                    strSQL = strSQL & "  intRoleID, "
                    strSQL = strSQL & "  bitComfirm, "
                    strSQL = strSQL & "  datetimeJoinedDate, "
                    strSQL = strSQL & "  datetimeComfirmationDate, "
                    strSQL = strSQL & "  datetimeResignationDate, "
                    strSQL = strSQL & "  bitStatus, "
                    strSQL = strSQL & "  ncharAccountName, "
                    strSQL = strSQL & "  bitLogin, "
                    strSQL = strSQL & "  intCompanyID, "
                    strSQL = strSQL & "   Effective_Date, "
                    strSQL = strSQL & "  nvarcharLastUserName, "
                    strSQL = strSQL & "  intLastUserID, "
                    strSQL = strSQL & "  smalldatetimeTimeStamp "
                    strSQL = strSQL & "  ) "
                    strSQL = strSQL & "Values ( "
                    strSQL = strSQL & "  @user_id, "
                    strSQL = strSQL & "  @user_login_id, "
                    strSQL = strSQL & "  @user_name, "
                    strSQL = strSQL & "  @full_name, "
                    strSQL = strSQL & "  @bank_account_no, "
                    strSQL = strSQL & "  @emp_group, "
                    strSQL = strSQL & "  @role_id, "
                    strSQL = strSQL & "  @confirm, "
                    strSQL = strSQL & "  @joined_date, "
                    strSQL = strSQL & "  @confirmation_date, "
                    strSQL = strSQL & "  @resignation_date, "
                    strSQL = strSQL & "  @status, "
                    strSQL = strSQL & "  @account_name, "
                    strSQL = strSQL & "  @login, "
                    strSQL = strSQL & "  @company_id, "
                    strSQL = strSQL & "   @Effective_Date,"
                    strSQL = strSQL & "  @last_user_name, "
                    strSQL = strSQL & "  @last_user_id, "
                    strSQL = strSQL & "  getdate() "
                    strSQL = strSQL & ") "
                    '------------------------------------------------------------------------------------------------
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                    sqlCmd.Parameters.AddWithValue("@user_login_id", rObjRCS.User_Login_ID)
                    sqlCmd.Parameters.AddWithValue("@account_name", rObjRCS.Account_Name)
                    sqlCmd.Parameters.AddWithValue("@user_name", rObjRCS.User_Name)

                    sqlCmd.Parameters.AddWithValue("@full_name", rObjRCS.Full_Name)
                    If (GeneralManager.GetUAMSiteName().ToUpper = "UAM MMSH" Or GeneralManager.GetUAMSiteName().ToUpper = "UAM MMDG" Or GeneralManager.GetUAMSiteName().ToUpper = "UAM MMTJ" Or GeneralManager.GetUAMSiteName().ToUpper = "UAM MMZJ") Then
                        sqlCmd.Parameters.AddWithValue("@bank_account_no", rObjRCS.Bank_Account_No)
                    Else
                        sqlCmd.Parameters.AddWithValue("@bank_account_no", "")
                    End If

                    'sqlCmd.Parameters.AddWithValue("@bank_code", rObjRCS.Bank_Code)
                    sqlCmd.Parameters.AddWithValue("@bank_code", "")
                    'sqlCmd.Parameters.AddWithValue("@branch_code", rObjRCS.Branch_Code)
                    sqlCmd.Parameters.AddWithValue("@branch_code", "")
                    sqlCmd.Parameters.AddWithValue("@emp_group", IIf(rObjRCS.Employee_Group = "", DBNull.Value, rObjRCS.Employee_Group))
                    sqlCmd.Parameters.AddWithValue("@role_id", IIf(rObjRCS.Role_ID = 0, DBNull.Value, rObjRCS.Role_ID))
                    sqlCmd.Parameters.AddWithValue("@confirm", rObjRCS.Confirmation)
                    'sqlCmd.Parameters.AddWithValue("@joined_date", IIf(rObjRCS.Joined_Date = "", DBNull.Value, rObjRCS.Joined_Date))
                    'sqlCmd.Parameters.AddWithValue("@confirmation_date", IIf(rObjRCS.Confirmation_Date = "", DBNull.Value, rObjRCS.Confirmation_Date))
                    '      sqlCmd.Parameters.AddWithValue("@resignation_date", IIf(rObjRCS.Resignation_Date = "", DBNull.Value, rObjRCS.Resignation_Date))
                    '      sqlCmd.Parameters.AddWithValue("@company_id", IIf(rObjRCS.Company_ID = 0, DBNull.Value, rObjRCS.Company_ID))
                    sqlCmd.Parameters.AddWithValue("@joined_date", DBNull.Value)
                    sqlCmd.Parameters.AddWithValue("@confirmation_date", DBNull.Value)
                    sqlCmd.Parameters.AddWithValue("@resignation_date", DBNull.Value)
                    sqlCmd.Parameters.AddWithValue("@company_id", DBNull.Value)
                    sqlCmd.Parameters.AddWithValue("@status", False)
                    sqlCmd.Parameters.AddWithValue("@login", rObjRCS.Allow_Login)

                    sqlCmd.Parameters.AddWithValue("@attempt", rObjRCS.Attempt)
                    sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
                    sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
                    sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time))

                    sqlCmd.ExecuteNonQuery()

                    strSQL = ""
                    strSQL = strSQL & "if not exists(select top 1 1 from tblUserD" & GeneralManager.GetTemporaryTable & " where intUserID = @user_id) "
                    strSQL = strSQL & "Insert into tblUserD" & GeneralManager.GetTemporaryTable & " ( "
                    strSQL = strSQL & "  intUserID, "
                    strSQL = strSQL & "  ncharEmployeeID, "
                    strSQL = strSQL & "  ncharEmail, "
                    strSQL = strSQL & "  ncharMobileNo, "
                    strSQL = strSQL & "  ncharPhoneNo, "
                    strSQL = strSQL & "  ncharJobTitle, "
                    strSQL = strSQL & "  nvarcharDescription, "
                    strSQL = strSQL & "  intDepartmentID, "
                    strSQL = strSQL & "  intDepartmentHeadID, "
                    strSQL = strSQL & "  nvarcharLastUserName, "
                    strSQL = strSQL & "  intLastUserID, "
                    strSQL = strSQL & "  smalldatetimeTimeStamp "
                    strSQL = strSQL & "  ) "
                    strSQL = strSQL & "Values ( "
                    strSQL = strSQL & "  @user_id, "
                    strSQL = strSQL & "  @employee_id, "
                    strSQL = strSQL & "  @email, "
                    strSQL = strSQL & "  @mobile_no, "
                    strSQL = strSQL & "  @phone_no, "
                    strSQL = strSQL & "  @job_title, "
                    strSQL = strSQL & "  @description, "
                    strSQL = strSQL & "  @department_id, "
                    strSQL = strSQL & "  @department_head_id, "
                    strSQL = strSQL & "  @last_user_name, "
                    strSQL = strSQL & "  @last_user_id, "
                    strSQL = strSQL & "  getdate() "
                    strSQL = strSQL & ") "
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()

                    sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                    sqlCmd.Parameters.AddWithValue("@employee_id", rObjRCS.Employee_ID)
                    sqlCmd.Parameters.AddWithValue("@email", rObjRCS.Email)
                    'sqlCmd.Parameters.AddWithValue("@mobile_no", rObjRCS.Mobile_No)
                    'sqlCmd.Parameters.AddWithValue("@phone_no", rObjRCS.Phone_No)
                    'sqlCmd.Parameters.AddWithValue("@job_title", rObjRCS.Job_Title)
                    sqlCmd.Parameters.AddWithValue("@mobile_no", "")
                    sqlCmd.Parameters.AddWithValue("@phone_no", "")
                    sqlCmd.Parameters.AddWithValue("@job_title", "")
                    sqlCmd.Parameters.AddWithValue("@description", rObjRCS.Description)
                    sqlCmd.Parameters.AddWithValue("@department_id", IIf(rObjRCS.Department_ID = 0, DBNull.Value, rObjRCS.Department_ID))
                    sqlCmd.Parameters.AddWithValue("@department_head_id", IIf(rObjRCS.Department_Head_ID = 0, DBNull.Value, rObjRCS.Department_Head_ID))
                    sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
                    sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)

                    sqlCmd.ExecuteNonQuery()


                End If

                trnSQL.Commit()
                If rObjRCS.Source_Table_Type <> GeneralManager.GetTemporaryTable Then

                End If

            Catch ex As SqlException
                trnSQL.Rollback()
                rObjMessage.MsgCode = "DeletingUser"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                trnSQL.Dispose()
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            Try

                If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    'DeleteUserTemp
                    DeleteUserTempFromApi(objSystemAccess, rObjRCS, rObjMessage)
                Else
                    'DeleteUser
                    DeleteUserFromApi(objSystemAccess, rObjRCS, rObjMessage)
                End If
            Catch ex As Exception
                rObjMessage.MsgCode = "DeletingUserFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw
            End Try
        End If

    End Sub

    Public Shared Sub UpdateUserStatus(ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()
            Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmd.Transaction = trnSQL


                '------------------------------------------------------------------------------------------------
                '--- Delete User Head
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update tblUserM "
                strSQL = strSQL & "set    bitStatus     = @status "
                strSQL = strSQL & "Where  UserID     = @user_id "
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@status", rObjRCS.Status_User)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
                sqlCmd.ExecuteNonQuery()

                trnSQL.Commit()

            Catch ex As SqlException
                trnSQL.Rollback()
                rObjMessage.MsgCode = "UpdatingUserStatus"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                trnSQL.Dispose()
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            Try
                UpdateUserStatusFromApi(objSystemAccess, rObjRCS, rObjMessage)
            Catch ex As Exception
                rObjMessage.MsgCode = "UpdatingUserStatusFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw

            End Try
        End If

    End Sub

    Public Shared Function GetUserListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As DataSet 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records based on Requester.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim strEmployeeChecking As String = ""
        Dim i As Integer = 0
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "A", rStrRequesterID, "", "", "", rObjMessage, "")

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                If lstEmployee.Count > 0 Then
                    For i = 0 To lstEmployee.Count - 1
                        If strEmployeeChecking = "" Then
                            strEmployeeChecking = "Where b.ncharEmployeeID in ( "
                        Else
                            strEmployeeChecking = strEmployeeChecking & " , "
                        End If
                        strEmployeeChecking = strEmployeeChecking & " @emp_id" & i
                    Next
                    strEmployeeChecking = strEmployeeChecking & " )"
                End If

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select a.ncharName + '(' + b.ncharEmployeeID + ')' as Description, a.intUserID as Code "
                strSQL = strSQL & "From   tblUserM as a "
                strSQL = strSQL & "         Left Join tblUserD as b on a.intUserID = b.intUserID "
                strSQL = strSQL & strEmployeeChecking & " "
                strSQL = strSQL & "Order  By " & RCSDB.GetUserTableSortBy("") & " "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()

                If lstEmployee.Count > 0 Then
                    For i = 0 To lstEmployee.Count - 1
                        sqlCmd.Parameters.AddWithValue("@emp_id" & i, lstEmployee(i).Employee_ID)
                    Next
                End If
                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)


            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUsers"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

        Else
            Try

                Dim dt As New DataTable()
                dt.Columns.Add("Code", GetType(Integer))
                dt.Columns.Add("Description", GetType(String))

                dtsThis.Tables.Add(dt)

            Catch ex As Exception
                rObjMessage.MsgCode = "GettingUsers_API"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw
            End Try
        End If

        Return dtsThis

    End Function

    Public Shared Function GetHODUserList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess

        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        If objSystemAccess IsNot Nothing AndAlso Not String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            Try
                Dim dt As New DataTable()

                dt.Columns.Add("Code", GetType(Integer))
                dt.Columns.Add("Description", GetType(String))

                dtsThis.Tables.Add(dt)
                Return dtsThis
            Catch ex As Exception
                rObjMessage.MsgCode = "GettingUsers_API"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw
            End Try
        End If

        If Not objSystemAccess Is Nothing Then

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "select a.intUserID as Code, a.ncharName as Description "
                strSQL = strSQL & "From   tblUserM a "
                strSQL = strSQL & "       INNER JOIN tblRole b on a.intRoleID = b.intRoleID and bitDepartmentHeadRole = 1 "
                strSQL = strSQL & " where a.bitStatus = 1 "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL

                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingMasterList"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

        Else

            conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "select '' Code, '' Description "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingMasterList"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try
        End If

        Return dtsThis

    End Function

#End Region

#Region "Public Functions from API"
    Private Shared Function GetUsersFromApi(objSystemAccess As SystemAccess, rStrSourceTableType As String, rStrAccountName As String, rStrUserID As String,
                                            rStrUserName As String, rStrEmail As String, rStrDepartment As String, rStrRole As String,
                                        rStrStatus As String, rStrConfirm As String, rStrLogin As String,
                                        lstEmployeeMaster As List(Of Employee), rObjMessage As MessageObject) As List(Of RCS)

        Dim url = BuildUrl(objSystemAccess, "GetUsers")

        ' Build request body
        Dim requestBody = New With {
            .isTemp = (rStrSourceTableType = GeneralManager.GetTemporaryTable),
            .nvarcharUserID = rStrUserID,
            .ncharAccountName = rStrAccountName,
            .ncharName = rStrUserName,
            .ncharEmail = rStrEmail,
            .ncharRoleName = rStrRole,
            .ncharDepartmentName = rStrDepartment,
            .bitStatus = ConvertToNullableBool(rStrStatus),
            .bitComfirm = ConvertToNullableBool(rStrConfirm),
            .bitLogin = ConvertToNullableBool(rStrLogin),
            .employeeIds = If(lstEmployeeMaster IsNot Nothing AndAlso lstEmployeeMaster.Count > 0 AndAlso GeneralManager.GetFilterData = 1,
                            lstEmployeeMaster.Select(Function(x) x.Employee_ID).ToList(),
                            New List(Of String)())
        }

        Dim responseString = ExecuteApi(objSystemAccess, url, Method.POST, requestBody, "GetUsers")

        If String.IsNullOrEmpty(responseString) Then Return New List(Of RCS)

        Dim apiResponse = JsonConvert.DeserializeObject(Of RCSUserResponse)(responseString)

        If apiResponse?.data Is Nothing Then Return New List(Of RCS)

        Return apiResponse.data.
                    Select(Function(x) MapToRCS(x, objSystemAccess, objSystemAccess.System_Code, rStrSourceTableType)).
                    ToList()
    End Function

    Private Shared Function GetUserFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrSourceTableType As String, rStrUserID As Integer, rObjMessage As MessageObject) As RCS

        Dim url = BuildUrl(objSystemAccess, "GetUser",
                        New Dictionary(Of String, Object) From {
                            {"isTemp", rStrSourceTableType = GeneralManager.GetTemporaryTable},
                            {"intUserID", rStrUserID}
                        })

        Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetUser")

        If String.IsNullOrEmpty(responseString) Then Return New RCS()

        Dim item = JsonConvert.DeserializeObject(Of RCSUserDto)(responseString)

        If item Is Nothing Then Return New RCS()

        Return MapToRCS(item, objSystemAccess, rStrSystemCode, rStrSourceTableType)

    End Function

    Private Shared Function MapToRCS(item As RCSUserDto, objSystemAccess As SystemAccess, rStrSystemCode As String, rStrSourceTableType As String) As RCS

        Dim objRCS As New RCS With {
                .System_Code = rStrSystemCode,
                .System_Description = objSystemAccess.System_Description,
                .System_CompanyName = objSystemAccess.System_CompanyName,
                .User_ID = item.intUserID,
                .User_Login_ID = If(item.nvarcharUserID, "").Trim(),
                .User_Name = If(item.ncharName, "").Trim(),
                .Status_User = item.bitStatus.GetValueOrDefault(),
                .Role_ID = item.intRoleID.GetValueOrDefault(),
                .Role_Desc = If(item.ncharRoleName, "").Trim(),
                .Confirmation = item.bitComfirm.GetValueOrDefault(),
                .Account_Name = If(item.ncharAccountName, "").Trim(),
                .Allow_Login = item.bitLogin.GetValueOrDefault(),
                .Company_ID = item.intCompanyID.GetValueOrDefault(),
                .Attempt = item.intnAttempt.GetValueOrDefault(),
                .Full_Name = item.nvarcharFullName,
                .Bank_Account_No = item.nvarcharBankAccountNo,
                .Department_ID = item.intDepartmentID.GetValueOrDefault(),
                .Department_Desc = If(item.ncharDepartmentName, "").Trim(),
                .Department_Head_ID = item.intDepartmentHeadID.GetValueOrDefault(),
                .Email = If(item.ncharEmail, "").Trim(),
                .Employee_ID = If(item.ncharEmployeeID, "").Trim(),
                .Employee_Group = item.nvarcharEmployeeGroup,
                .Mobile_No = If(item.ncharMobileNo, "").Trim(),
                .Phone_No = If(item.ncharPhoneNo, "").Trim(),
                .Job_Title = If(item.ncharJobTitle, "").Trim(),
                .Description = item.nvarcharDescription
            }

        If item.datetimeJoinedDate.HasValue Then
            objRCS.Joined_Date = Format(item.datetimeJoinedDate.Value, GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        If item.datetimeComfirmationDate.HasValue Then
            objRCS.Confirmation_Date = Format(item.datetimeComfirmationDate.Value, GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        If item.datetimeResignationDate.HasValue Then
            objRCS.Resignation_Date = Format(item.datetimeResignationDate.Value, GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
            If item.Effective_Date.HasValue Then
                objRCS.Effective_Date = Format(item.Effective_Date.Value, GeneralManager.GetDateTimeEntryFormatConfig)
                objRCS.Effective_Time = Format(item.Effective_Date.Value, GeneralManager.GetTimeEntryFormatConfig)
            End If
        End If

        Return objRCS
    End Function

    Private Shared Function GetUserIDByADAccountFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrSourceTableType As String, rStrADAccount As String, rObjMessage As MessageObject) As Integer
        Try
            Dim url = BuildUrl(objSystemAccess, "GetUserByADAccount",
                        New Dictionary(Of String, Object) From {
                            {"isTemp", rStrSourceTableType = GeneralManager.GetTemporaryTable},
                            {"ncharAccountName", rStrADAccount}
                        })

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetUserByADAccount")

            If String.IsNullOrEmpty(responseString) Then Return 0

            Return ExtractUserId(responseString)

        Catch ex As Exception

            rObjMessage.MsgCode = "GetUserByADAccount_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("GetUserByADAccount Error: " & ex.ToString())
            Throw
        End Try
        'Dim intResult As Integer = 0
        'Dim responseString As String = Nothing

        'Dim url As String = objSystemAccess.EMS_Api_URL.TrimEnd("/") &
        '"/GetUserByADAccount?Company=" & objSystemAccess.Conn_DatabaseName &
        '"&isTemp=" & (rStrSourceTableType = GeneralManager.GetTemporaryTable).ToString().ToLower() &
        '"&ncharAccountName=" & Uri.EscapeDataString(rStrADAccount)

        'Try

        '    ' === 1. Try normal WebApi ===
        '    ResetCredentialSession(objSystemAccess)

        '    Dim responseWebAPI = WebApiManager.InvokeWebApi(Of Object)(url, Method.GET,
        '    New Dictionary(Of String, String) From {{"Content-Type", "application/json"}}, Nothing, Nothing).Result

        '    If responseWebAPI IsNot Nothing Then
        '        responseString = responseWebAPI.ToString()
        '        GeneralManager.Log("WebApiManager GetUserByADAccount: " & responseString)
        '    End If

        '    ' === 2. Fallback to OAuth ===
        '    If String.IsNullOrEmpty(responseString) Then

        '        Dim config = JsonConvert.DeserializeObject(Of OAuthApiConfig)(GeneralManager.GetOAuthApiConfig)
        '        Dim clientAPI As New OAuthApiClient(config.OAuthUrl, config.ClientId, config.ClientSecret, config.ClientHostName, config.DssAgentUrl)
        '        Dim oauthResponse = clientAPI.GetAsync(url).GetAwaiter().GetResult()

        '        If oauthResponse IsNot Nothing Then
        '            responseString = oauthResponse.ToString()
        '            GeneralManager.Log("OAuthApiClient GetUserByADAccount: " & responseString)
        '        End If

        '    End If

        '    ' === 3. Map response ===
        '    If Not String.IsNullOrEmpty(responseString) Then

        '        Dim item = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseString)

        '        If item IsNot Nothing AndAlso item.ContainsKey("intUserID") Then
        '            intResult = Convert.ToInt32(item("intUserID"))
        '        End If

        '    End If

        'Catch ex As Exception

        '    rObjMessage.MsgCode = "GetUserByADAccount_API"
        '    rObjMessage.MsgType = "E"
        '    rObjMessage.MsgBody = ex.Message

        '    GeneralManager.Log("GetUserByADAccountFromApi Error: " & ex.ToString())

        '    Throw

        'End Try

        'Return intResult

    End Function

    Private Shared Function GetUserIDByLoginIDFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrSourceTableType As String, rStrUserLoginID As String, rObjMessage As MessageObject) As Integer
        Try
            Dim url = BuildUrl(objSystemAccess, "GetUserByLoginID",
                        New Dictionary(Of String, Object) From {
                            {"isTemp", rStrSourceTableType = GeneralManager.GetTemporaryTable},
                            {"nvarcharUserID", rStrUserLoginID}
                        })

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetUserIDByLoginID")

            If String.IsNullOrEmpty(responseString) Then Return 0

            Return ExtractUserId(responseString)

        Catch ex As Exception

            rObjMessage.MsgCode = "GetUserIDByLoginID_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("GetUserIDByLoginID Error: " & ex.ToString())
            Throw
        End Try
        'Dim intResult As Integer = 0
        'Dim responseString As String = Nothing

        'Dim url As String = objSystemAccess.EMS_Api_URL.TrimEnd("/") &
        '"/GetUserIDByLoginID?Company=" & objSystemAccess.Conn_DatabaseName &
        '"&isTemp=" & (rStrSourceTableType = GeneralManager.GetTemporaryTable).ToString().ToLower() &
        '"&nvarcharUserID=" & Uri.EscapeDataString(rStrUserLoginID)

        'Try

        '    ' === 1. Try normal WebApi ===
        '    ResetCredentialSession(objSystemAccess)

        '    Dim responseWebAPI = WebApiManager.InvokeWebApi(Of Object)(url, Method.GET,
        '    New Dictionary(Of String, String) From {{"Content-Type", "application/json"}}, Nothing, Nothing).Result

        '    If responseWebAPI IsNot Nothing Then
        '        responseString = responseWebAPI.ToString()
        '        GeneralManager.Log("WebApiManager GetUserIDByLoginID: " & responseString)
        '    End If

        '    ' === 2. Fallback to OAuth ===
        '    If String.IsNullOrEmpty(responseString) Then

        '        Dim config = JsonConvert.DeserializeObject(Of OAuthApiConfig)(GeneralManager.GetOAuthApiConfig)
        '        Dim clientAPI As New OAuthApiClient(config.OAuthUrl, config.ClientId, config.ClientSecret, config.ClientHostName, config.DssAgentUrl)
        '        Dim oauthResponse = clientAPI.GetAsync(url).GetAwaiter().GetResult()

        '        If oauthResponse IsNot Nothing Then
        '            responseString = oauthResponse.ToString()
        '            GeneralManager.Log("OAuthApiClient GetUserIDByLoginID: " & responseString)
        '        End If

        '    End If

        '    ' === 3. Map response ===
        '    If Not String.IsNullOrEmpty(responseString) Then

        '        Dim item = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(responseString)

        '        If item IsNot Nothing AndAlso item.ContainsKey("intUserID") Then
        '            intResult = Convert.ToInt32(item("intUserID"))
        '        End If

        '    End If

        'Catch ex As Exception

        '    rObjMessage.MsgCode = "GetUserIDByLoginID_API"
        '    rObjMessage.MsgType = "E"
        '    rObjMessage.MsgBody = ex.Message

        '    GeneralManager.Log("GetUserIDByLoginIDFromApi Error: " & ex.ToString())

        '    Throw

        'End Try

        'Return intResult

    End Function

    Private Shared Function GetUserIDByEmployeeIDFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrSourceTableType As String, rStrUserEmployeeID As String, rObjMessage As MessageObject) As Integer
        Try
            Dim url = BuildUrl(objSystemAccess, "GetUserByEmployeeID",
                        New Dictionary(Of String, Object) From {
                            {"isTemp", rStrSourceTableType = GeneralManager.GetTemporaryTable},
                            {"ncharEmployeeID", rStrUserEmployeeID}
                        })

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetUserIDByEmployeeID")

            If String.IsNullOrEmpty(responseString) Then Return 0

            Return ExtractUserId(responseString)

        Catch ex As Exception

            rObjMessage.MsgCode = "GetUserIDByLoginID_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("GetUserIDByLoginID Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function UpdateUserStatusFromApi(objSystemAccess As SystemAccess, ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject) As Boolean
        Try
            Dim url = BuildUrl(objSystemAccess, "UpdateUserStatus")

            Dim userId As Integer = 0
            Integer.TryParse(rObjRCS.User_ID?.ToString(), userId)

            Dim requestBody = New With {
                .intUserID = userId,
                .bitStatus = rObjRCS.Status_User
            }

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.POST, requestBody, "UpdateUserStatus")

            Dim responseObj = ParseApiResponse(responseString, "UpdateUserStatusFromApi")

            Return HandleApiResponse(responseObj, rObjMessage)

        Catch ex As Exception

            rObjMessage.MsgCode = "UpdateUserStatus_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("UpdateUserStatus Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function UpdateUserTempEffectiveDateFromApi(objSystemAccess As SystemAccess, ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject) As Boolean
        Try
            Dim url = BuildUrl(objSystemAccess, "UpdateUserTempEffectiveDate")

            Dim requestBody = New With {
                .Effective_Date = IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig),
                                      rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time),
                .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                .ncharEmployeeID = rObjRCS.Employee_ID
            }

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.POST, requestBody, "UpdateUserTempEffectiveDate")

            Dim responseObj = ParseApiResponse(responseString, "UpdateUserTempEffectiveDateFromApi")

            Return HandleApiResponse(responseObj, rObjMessage)

        Catch ex As Exception

            rObjMessage.MsgCode = "UpdateUserTempEffectiveDate_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("UpdateUserTempEffectiveDate Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function DeleteUserTempFromApi(objSystemAccess As SystemAccess, ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject) As Boolean
        Try

            Dim userId As Integer = 0
            Integer.TryParse(rObjRCS.User_ID?.ToString(), userId)

            Dim url = BuildUrl(objSystemAccess, "DeleteUserTemp", New Dictionary(Of String, Object) From {{"intUserID", userId}})

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.DELETE, Nothing, "DeleteUserTemp")

            Dim responseObj = ParseApiResponse(responseString, "DeleteUserTempFromApi")

            Return HandleApiResponse(responseObj, rObjMessage)

        Catch ex As Exception

            rObjMessage.MsgCode = "DeleteUserTemp_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("DeleteUserTemp Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function DeleteUserFromApi(objSystemAccess As SystemAccess, ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject) As Boolean
        Try
            Dim url = BuildUrl(objSystemAccess, "DeleteUser")

            '========================
            ' Validate User ID
            '========================
            Dim userId As Integer
            If Not Integer.TryParse(rObjRCS.User_ID?.ToString(), userId) Then
                Throw New Exception("Invalid User_ID")
            End If

            '========================
            ' Site-based bank logic (same as SQL)
            '========================
            Dim siteName = GeneralManager.GetUAMSiteName().ToUpper()
            Dim allowBankSites = New String() {"UAM MMSH", "UAM MMDG", "UAM MMTJ", "UAM MMZJ"}

            Dim bankAccount As String = If(allowBankSites.Contains(siteName), rObjRCS.Bank_Account_No, "")

            '========================
            ' Effective Date logic (same as VB)
            '========================
            Dim effectiveDate As Object

            If String.IsNullOrWhiteSpace(rObjRCS.Effective_Date) Then
                effectiveDate = DateTime.Now.ToString($"{GeneralManager.GetDateTimeEntryFormatConfig()} {GeneralManager.GetTimeEntryFormatConfig()}")
            Else
                effectiveDate = $"{rObjRCS.Effective_Date} {rObjRCS.Effective_Time}"
            End If

            '========================
            ' Build payload (STRICT mapping to SQL)
            '========================
            Dim requestBody = New With {
                .tblUserM = New With {
                    .intUserID = userId,
                    .nvarcharUserID = rObjRCS.User_Login_ID,
                    .ncharName = rObjRCS.User_Name,
                    .nvarcharFullName = rObjRCS.Full_Name,
                    .nvarcharBankAccountNo = bankAccount,
                    .nvarcharEmployeeGroup = If(String.IsNullOrWhiteSpace(rObjRCS.Employee_Group), Nothing, rObjRCS.Employee_Group),
                    .intRoleID = If(rObjRCS.Role_ID = 0, CType(Nothing, Object), rObjRCS.Role_ID),
                    .bitComfirm = rObjRCS.Confirmation,
                    .datetimeJoinedDate = Nothing,
                    .datetimeComfirmationDate = Nothing,
                    .datetimeResignationDate = Nothing,
                    .bitStatus = False,
                    .ncharAccountName = rObjRCS.Account_Name,
                    .bitLogin = rObjRCS.Allow_Login,
                    .intCompanyID = Nothing,
                    .Effective_Date = effectiveDate,
                    .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                    .intLastUserID = rObjRCS.LastUpdated_By,
                    .smalldatetimeTimeStamp = Nothing
                },
                    .tblUserD = New With {
                    .intUserID = userId,
                    .ncharEmployeeID = rObjRCS.Employee_ID,
                    .ncharEmail = rObjRCS.Email,
                    .ncharMobileNo = "",
                    .ncharPhoneNo = "",
                    .ncharJobTitle = "",
                    .nvarcharDescription = rObjRCS.Description,
                    .intDepartmentID = If(rObjRCS.Department_ID = 0, CType(Nothing, Object), rObjRCS.Department_ID),
                    .intDepartmentHeadID = If(rObjRCS.Department_Head_ID = 0, CType(Nothing, Object), rObjRCS.Department_Head_ID),
                    .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                    .intLastUserID = rObjRCS.LastUpdated_By,
                    .smalldatetimeTimeStamp = Nothing
                }
            }

            '========================
            ' API Call
            '========================
            Dim responseString = ExecuteApi(objSystemAccess, url, Method.DELETE, requestBody, "DeleteUser")

            Dim responseObj = ParseApiResponse(responseString, "DeleteUserFromApi")

            Return HandleApiResponse(responseObj, rObjMessage)

        Catch ex As Exception

            rObjMessage.MsgCode = "DeleteUser_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("DeleteUser Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function InsertUserFromApi(objSystemAccess As SystemAccess, ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject) As Boolean
        Try
            Dim url = BuildUrl(objSystemAccess, "InsertUser")

            '========================
            ' Validate User ID
            '========================
            Dim userId As Integer
            If Not Integer.TryParse(rObjRCS.User_ID?.ToString(), userId) Then
                Throw New Exception("Invalid User_ID")
            End If

            '========================
            ' Site-based bank logic (same as SQL)
            '========================
            Dim siteName = GeneralManager.GetUAMSiteName().ToUpper()
            Dim allowBankSites = New String() {"UAM MMSH", "UAM MMDG", "UAM MMTJ", "UAM MMZJ"}

            Dim bankAccount As String = If(allowBankSites.Contains(siteName), rObjRCS.Bank_Account_No, "")

            '========================
            ' Effective Date logic (same as VB)
            '========================
            Dim effectiveDate As Object

            If String.IsNullOrWhiteSpace(rObjRCS.Effective_Date) Then
                effectiveDate = DateTime.Now.ToString($"{GeneralManager.GetDateTimeEntryFormatConfig()} {GeneralManager.GetTimeEntryFormatConfig()}")
            Else
                effectiveDate = $"{rObjRCS.Effective_Date} {rObjRCS.Effective_Time}"
            End If

            '========================
            ' Build payload (STRICT mapping to SQL)
            '========================
            Dim requestBody = New With {
                .isTemp = (rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable),
                .tblUserM = New With {
                    .intUserID = userId,
                    .nvarcharUserID = rObjRCS.User_Login_ID,
                    .ncharName = rObjRCS.User_Name,
                    .nvarcharFullName = rObjRCS.Full_Name,
                    .nvarcharBankAccountNo = bankAccount,
                    .nvarcharEmployeeGroup = If(String.IsNullOrWhiteSpace(rObjRCS.Employee_Group), Nothing, rObjRCS.Employee_Group),
                    .intRoleID = If(rObjRCS.Role_ID = 0, CType(Nothing, Object), rObjRCS.Role_ID),
                    .bitComfirm = rObjRCS.Confirmation,
                    .datetimeJoinedDate = Nothing,
                    .datetimeComfirmationDate = Nothing,
                    .datetimeResignationDate = Nothing,
                    .bitStatus = rObjRCS.Status_User,
                    .ncharAccountName = rObjRCS.Account_Name,
                    .bitLogin = rObjRCS.Allow_Login,
                    .intCompanyID = Nothing,
                    .Effective_Date = effectiveDate,
                    .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                    .intLastUserID = rObjRCS.LastUpdated_By,
                    .smalldatetimeTimeStamp = Nothing
                },
                    .tblUserD = New With {
                    .intUserID = userId,
                    .ncharEmployeeID = rObjRCS.Employee_ID,
                    .ncharEmail = rObjRCS.Email,
                    .ncharMobileNo = "",
                    .ncharPhoneNo = "",
                    .ncharJobTitle = "",
                    .nvarcharDescription = rObjRCS.Description,
                    .intDepartmentID = If(rObjRCS.Department_ID = 0, CType(Nothing, Object), rObjRCS.Department_ID),
                    .intDepartmentHeadID = If(rObjRCS.Department_Head_ID = 0, CType(Nothing, Object), rObjRCS.Department_Head_ID),
                    .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                    .intLastUserID = rObjRCS.LastUpdated_By,
                    .smalldatetimeTimeStamp = Nothing
                }
            }

            '========================
            ' API Call
            '========================
            Dim responseString = ExecuteApi(objSystemAccess, url, Method.POST, requestBody, "InsertUser")

            Dim responseObj = ParseApiResponse(responseString, "InsertUserFromApi")

            Dim responseUserId As Integer = responseObj.TblUserM.intUserID
            rObjRCS.User_ID = responseUserId

            Return HandleApiResponse(responseObj, rObjMessage)

        Catch ex As Exception

            rObjMessage.MsgCode = "InsertUser_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("InsertUser Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function UpdateUserFromApi(objSystemAccess As SystemAccess, ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject) As Boolean
        Try
            Dim url = BuildUrl(objSystemAccess, "UpdateUser")

            '========================
            ' Validate User ID
            '========================
            Dim userId As Integer
            If Not Integer.TryParse(rObjRCS.User_ID?.ToString(), userId) Then
                Throw New Exception("Invalid User_ID")
            End If

            '========================
            ' Site-based bank logic (same as SQL)
            '========================
            Dim siteName = GeneralManager.GetUAMSiteName().ToUpper()
            Dim allowBankSites = New String() {"UAM MMSH", "UAM MMDG", "UAM MMTJ", "UAM MMZJ"}

            Dim bankAccount As String = If(allowBankSites.Contains(siteName), rObjRCS.Bank_Account_No, "")

            '========================
            ' Effective Date logic (same as VB)
            '========================
            Dim effectiveDate As Object

            If String.IsNullOrWhiteSpace(rObjRCS.Effective_Date) Then
                effectiveDate = DateTime.Now.ToString($"{GeneralManager.GetDateTimeEntryFormatConfig()} {GeneralManager.GetTimeEntryFormatConfig()}")
            Else
                effectiveDate = $"{rObjRCS.Effective_Date} {rObjRCS.Effective_Time}"
            End If

            '========================
            ' Build payload (STRICT mapping to SQL)
            '========================
            Dim requestBody = New With {
                .isTemp = (rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable),
                .tblUserM = New With {
                    .intUserID = userId,
                    .nvarcharUserID = rObjRCS.User_Login_ID,
                    .ncharName = rObjRCS.User_Name,
                    .nvarcharFullName = rObjRCS.Full_Name,
                    .nvarcharBankAccountNo = bankAccount,
                    .nvarcharEmployeeGroup = If(String.IsNullOrWhiteSpace(rObjRCS.Employee_Group), Nothing, rObjRCS.Employee_Group),
                    .intRoleID = If(rObjRCS.Role_ID = 0, CType(Nothing, Object), rObjRCS.Role_ID),
                    .bitComfirm = rObjRCS.Confirmation,
                    .datetimeJoinedDate = Nothing,
                    .datetimeComfirmationDate = Nothing,
                    .datetimeResignationDate = Nothing,
                    .bitStatus = rObjRCS.Status_User,
                    .ncharAccountName = rObjRCS.Account_Name,
                    .bitLogin = rObjRCS.Allow_Login,
                    .intCompanyID = Nothing,
                    .Effective_Date = effectiveDate,
                    .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                    .intLastUserID = rObjRCS.LastUpdated_By,
                    .smalldatetimeTimeStamp = Nothing
                },
                    .tblUserD = New With {
                    .intUserID = userId,
                    .ncharEmployeeID = rObjRCS.Employee_ID,
                    .ncharEmail = rObjRCS.Email,
                    .ncharMobileNo = "",
                    .ncharPhoneNo = "",
                    .ncharJobTitle = "",
                    .nvarcharDescription = rObjRCS.Description,
                    .intDepartmentID = If(rObjRCS.Department_ID = 0, CType(Nothing, Object), rObjRCS.Department_ID),
                    .intDepartmentHeadID = If(rObjRCS.Department_Head_ID = 0, CType(Nothing, Object), rObjRCS.Department_Head_ID),
                    .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                    .intLastUserID = rObjRCS.LastUpdated_By,
                    .smalldatetimeTimeStamp = Nothing
                }
            }

            '========================
            ' API Call
            '========================
            Dim responseString = ExecuteApi(objSystemAccess, url, Method.POST, requestBody, "UpdateUser")

            Dim responseObj = ParseApiResponse(responseString, "UpdateUserFromApi")

            Return HandleApiResponse(responseObj, rObjMessage)

        Catch ex As Exception

            rObjMessage.MsgCode = "UpdateUser_API"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("UpdateUser Error: " & ex.ToString())
            Throw
        End Try

    End Function

    Private Shared Function GetCompanysFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrCompanyName As String, rObjMessage As MessageObject) As List(Of RCS)

        Try
            Dim url = BuildUrl(objSystemAccess, "GetCompanies")

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetCompanies")

            If String.IsNullOrWhiteSpace(responseString) Then
                Return New List(Of RCS)
            End If

            Dim apiResponse As CompanyApiWrapper = JsonConvert.DeserializeObject(Of CompanyApiWrapper)(responseString)

            If apiResponse Is Nothing OrElse apiResponse.data Is Nothing Then
                Return New List(Of RCS)
            End If

            Dim result As New List(Of RCS)

            For Each item In apiResponse.data

                Dim objRCS As New RCS()

                ' ===== mapping =====
                objRCS.Company_ID = item.intCompanyID
                objRCS.Company_Desc = If(item.ncharCompanyName, "").Trim()

                ' system info
                objRCS.System_Code = rStrSystemCode
                objRCS.System_Description = objSystemAccess.System_Description
                objRCS.System_CompanyName = objSystemAccess.System_CompanyName

                result.Add(objRCS)

            Next

            Return result

        Catch ex As Exception

            rObjMessage.MsgCode = "GetCompanysFromApi"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("GetCompanysFromApi Error: " & ex.ToString())

            Throw

        End Try

    End Function

    Private Shared Function GetDepartmentsFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrDepartmentName As String, rObjMessage As MessageObject) As List(Of RCS)

        Try

            Dim url = BuildUrl(objSystemAccess,
                           "GetDepartments",
                           New Dictionary(Of String, Object) From {
                               {"ncharDepartmentName", If(String.IsNullOrWhiteSpace(rStrDepartmentName), "", rStrDepartmentName)}
                           },
                           True)

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetDepartments")

            If String.IsNullOrWhiteSpace(responseString) Then
                Return New List(Of RCS)
            End If

            Dim apiResponse As DepartmentApiResponse = JsonConvert.DeserializeObject(Of DepartmentApiResponse)(responseString)

            If apiResponse Is Nothing OrElse apiResponse.data Is Nothing Then
                Return New List(Of RCS)
            End If

            Return MapDepartmentsToRcs(apiResponse.data, objSystemAccess, rStrSystemCode)

        Catch ex As Exception

            rObjMessage.MsgCode = "GetDepartmentsFromApi"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log(ex.ToString())

            Throw

        End Try

    End Function

    Private Shared Function MapDepartmentsToRcs(data As List(Of DepartmentApiDto), objSystemAccess As SystemAccess, rStrSystemCode As String) As List(Of RCS)

        Dim result As New List(Of RCS)

        For Each item In data

            Dim obj As New RCS()

            obj.System_Code = rStrSystemCode
            obj.System_Description = objSystemAccess.System_Description
            obj.System_CompanyName = objSystemAccess.System_CompanyName

            obj.Department_ID = item.intDepartmentID
            obj.Department_Desc = If(item.ncharDepartmentName, "").Trim()

            result.Add(obj)

        Next

        Return result

    End Function

    Private Shared Sub InsertUpdateDepartmentApi(objSystemAccess As SystemAccess, rObjRCS As RCS, ByRef rObjMessage As MessageObject)

        Try

            Dim endpoint As String = If(rObjRCS.Action = "INSERT", "InsertDepartment", "UpdateDepartment")

            Dim url As String = BuildUrl(objSystemAccess, endpoint)

            Dim requestBody = New With {
                .intDepartmentID = rObjRCS.Department_ID,
                .ncharDepartmentName = rObjRCS.Department_Desc,
                .nvarcharDepartmentDescription = rObjRCS.Department_Desc,
                .bitStatus = rObjRCS.Status_User,
                .nvarcharLastUserName = rObjRCS.LastUpdated_ByName,
                .intLastUserID = rObjRCS.LastUpdated_By
            }

            Dim responseString As String = ExecuteApi(objSystemAccess, url, Method.POST, requestBody, endpoint)

            If String.IsNullOrWhiteSpace(responseString) Then
                Throw New Exception("Empty API response.")
            End If

            Dim apiResponse As ApiResponse(Of Object) = JsonConvert.DeserializeObject(Of ApiResponse(Of Object))(responseString)

            If apiResponse Is Nothing Then
                Throw New Exception("Invalid API response.")
            End If

            If Not String.Equals(apiResponse.Status, "success", StringComparison.OrdinalIgnoreCase) Then
                Throw New Exception(If(apiResponse.Message, "Insert/Update Department failed."))
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "InsertUpdateDepartmentApi"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            GeneralManager.Log("InsertUpdateDepartmentApi Error: " & ex.ToString())
            Throw
        End Try
    End Sub

    Private Shared Function GetRolesFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, rStrRoleName As String, rStrRoleDesc As String, rStrSort As String, rObjMessage As MessageObject) As List(Of RCS)

        Try

            Dim url = BuildUrl(objSystemAccess,
                       "GetRoles",
                       New Dictionary(Of String, Object) From {
                           {"ncharRoleName", If(String.IsNullOrWhiteSpace(rStrRoleName), "", rStrRoleName)},
                           {"nvarcharDescription", If(String.IsNullOrWhiteSpace(rStrRoleDesc), "", rStrRoleDesc)}
                       },
                       True)

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetRoles")

            If String.IsNullOrWhiteSpace(responseString) Then
                Return New List(Of RCS)
            End If

            Dim apiResponse As ApiResponse(Of List(Of RoleApiDto)) = JsonConvert.DeserializeObject(Of ApiResponse(Of List(Of RoleApiDto)))(responseString)

            If apiResponse Is Nothing OrElse apiResponse.Data Is Nothing Then
                Return New List(Of RCS)
            End If

            Return MapRoles(apiResponse.Data, objSystemAccess, rStrSystemCode)

        Catch ex As Exception

            rObjMessage.MsgCode = "GetRolesFromApi"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            GeneralManager.Log(ex.ToString())
            Throw

        End Try

    End Function

    Private Shared Function MapRoles(data As IEnumerable(Of RoleApiDto), objSystemAccess As SystemAccess, rStrSystemCode As String) As List(Of RCS)

        Return data.
        OrderBy(Function(x) If(x.ncharRoleName, "").Trim()).
        Select(Function(item) New RCS With {
            .System_Code = rStrSystemCode,
            .System_Description = objSystemAccess.System_Description,
            .System_CompanyName = objSystemAccess.System_CompanyName,
            .Role_ID = item.intRoleID,
            .Role_Name = If(item.ncharRoleName, "").Trim(),
            .Role_Desc = If(item.nvarcharDescription, "").Trim()
        }).
        ToList()
    End Function

    Private Shared Function GetRoleListItemFromApi(objSystemAccess As SystemAccess, rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As DataSet

        Try
            Dim dtsThis = ConvertRoleListToDataSet()

            Dim url = BuildUrl(objSystemAccess,
                       "GetRole",
                       New Dictionary(Of String, Object) From {
                           {"intRoleID", rIntRoleID}
                       })

            Dim responseString = ExecuteApi(objSystemAccess, url, Method.GET, Nothing, "GetRole")

            If String.IsNullOrWhiteSpace(responseString) Then
                Return dtsThis
            End If

            Dim apiResponse = Nothing
            If rIntRoleID > 0 Then
                'single role
                Dim role As RoleMasterDto = JsonConvert.DeserializeObject(Of RoleMasterDto)(responseString)
                If role IsNot Nothing Then
                    dtsThis.Tables(0).Rows.Add(role.Code, If(role.Description, "").Trim(), If(role.Remark, "").Trim())
                End If
            Else
                'multiple roles
                apiResponse = JsonConvert.DeserializeObject(Of ApiResponse(Of List(Of RoleMasterDto)))(responseString)
                If apiResponse IsNot Nothing AndAlso apiResponse.Data IsNot Nothing Then
                    For Each item In apiResponse.Data
                        dtsThis.Tables(0).Rows.Add(item.Code, If(item.Description, "").Trim(), If(item.Remark, "").Trim())
                    Next
                End If
            End If

            Return dtsThis

        Catch ex As Exception

            rObjMessage.MsgCode = "GetRoleListItemFromApi"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("GetRoleListItemFromApi Error: " & ex.ToString())

            Throw

        End Try

    End Function

    Private Shared Function GetRoleListFromApi(objSystemAccess As SystemAccess, rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        Try
            Dim lstRole As List(Of RCS) = GetRolesFromApi(objSystemAccess, rStrSystemCode, "", "", "", rObjMessage)

            Return ConvertRoleListToDataSet(lstRole)

        Catch ex As Exception

            rObjMessage.MsgCode = "GetRoleListFromApi"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message

            GeneralManager.Log("GetRoleListFromApi Error: " & ex.ToString())

            Throw

        End Try

    End Function

    Private Shared Function ConvertRoleListToDataSet(Optional lstRole As IEnumerable(Of RCS) = Nothing) As DataSet

        Dim dtsThis As New DataSet()
        Dim dtRole As New DataTable("tblRole")

        dtRole.Columns.Add("Code", GetType(Integer))
        dtRole.Columns.Add("Description", GetType(String))
        dtRole.Columns.Add("Remark", GetType(String))

        If lstRole IsNot Nothing Then
            For Each item In lstRole
                dtRole.Rows.Add(item.Role_ID, If(item.Role_Name, "").Trim(), If(item.Role_Desc, "").Trim())
            Next
        End If

        dtsThis.Tables.Add(dtRole)

        Return dtsThis

    End Function
#End Region

#Region "Public Functions (Department)"

    Public Shared Sub InsertUpdateDepartment(ByVal rObjRCS As RCS, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, rObjMessage)

        rObjRCS.System_Description = objSystemAccess.System_Description

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then

            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""
            'Dim sqlReader As SqlDataReader

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()
            Dim trnSQL = conSQL.BeginTransaction()

            Try
                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmd.Transaction = trnSQL

                '--- Insert / Update
                If rObjRCS.Action = "INSERT" Then

                    strSQL = ""
                    strSQL = strSQL & "INSERT INTO tblDepartment ( "
                    strSQL = strSQL & "  ncharDepartmentName,"
                    strSQL = strSQL & "  nvarcharDepartmentDescription, "
                    strSQL = strSQL & "  bitStatus, "
                    strSQL = strSQL & "  nvarcharLastUserName, "
                    strSQL = strSQL & "  intLastUserID, "
                    strSQL = strSQL & "  smalldatetimeTimeStamp "
                    strSQL = strSQL & "  ) "
                    strSQL = strSQL & "Values ( "

                    strSQL = strSQL & "  @department_name, "
                    strSQL = strSQL & "  @department_description, "
                    strSQL = strSQL & "  @status, "
                    strSQL = strSQL & "  @last_user_name, "
                    strSQL = strSQL & "  @last_user_id, "
                    strSQL = strSQL & "  getdate() "
                    strSQL = strSQL & ") "
                    '------------------------------------------------------------------------------------------------
                Else 'UPDATE
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Update tblDepartment "
                    strSQL = strSQL & "Set      ncharDepartmentName             = @department_name, "
                    strSQL = strSQL & "         nvarcharDepartmentDescription   = @department_description, "
                    strSQL = strSQL & "         bitStatus                       = @status, "
                    strSQL = strSQL & "         nvarcharLastUserName            = @last_user_name, "
                    strSQL = strSQL & "         intLastUserID                   = @last_user_id, "
                    strSQL = strSQL & "         smalldatetimeTimeStamp          = getdate() "
                    strSQL = strSQL & "Where  intDepartmentID                   = @department_id "
                    '------------------------------------------------------------------------------------------------
                End If

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@department_name", rObjRCS.Department_Desc)
                sqlCmd.Parameters.AddWithValue("@department_description", rObjRCS.Department_Desc)
                sqlCmd.Parameters.AddWithValue("@department_id", IIf(rObjRCS.Department_ID = 0, DBNull.Value, rObjRCS.Department_ID))

                sqlCmd.Parameters.AddWithValue("@status", rObjRCS.Status_User)

                sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
                sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)

                sqlCmd.ExecuteNonQuery()

                trnSQL.Commit()

            Catch ex As SqlException
                trnSQL.Rollback()
                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "DuplicationRecordDepartment"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "InsertingUpdatingDepartment"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                trnSQL.Dispose()
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else
            InsertUpdateDepartmentApi(objSystemAccess, rObjRCS, rObjMessage)
        End If

    End Sub

    Public Shared Function GetDepartmentList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select intDepartmentID as Code, ncharDepartmentName as Description "
            strSQL = strSQL & "From   tblDepartment "
            strSQL = strSQL & "Where  bitStatus = 1 "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind user group records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        '========================================================
        ' SQL MODE
        '========================================================
        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then

            Dim objRCS As RCS
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim sqlReader As SqlDataReader
            Dim lstRCS As List(Of RCS) = New List(Of RCS)
            Dim strSQL As String = ""
            Dim i As Integer = 0

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   tblDepartment as a "
                strSQL = strSQL & "Where  (LTRIM(RTRIM(a.ncharDepartmentName)) = @department_name or @department_name is null) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                'sqlCmd.Parameters.AddWithValue("@department_name", IIf(rStrDepartmentName = "", DBNull.Value, rStrDepartmentName))
                sqlCmd.Parameters.AddWithValue("@department_name", IIf(rStrDepartmentName = "", DBNull.Value, rStrDepartmentName))
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                While sqlReader.Read()
                    objRCS = New RCS()
                    objRCS.System_Code = rStrSystemCode
                    objRCS.System_Description = objSystemAccess.System_Description
                    objRCS.System_CompanyName = objSystemAccess.System_CompanyName
                    objRCS.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
                        objRCS.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName"))
                    End If

                    lstRCS.Add(objRCS)
                End While
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUserDepartments"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

            Return lstRCS
        Else
            '========================================================
            ' API MODE
            '========================================================
            Return GetDepartmentsFromApi(objSystemAccess, rStrSystemCode, rStrDepartmentName, rObjMessage)
        End If

    End Function
#End Region

#Region "Public Functions (Company)"

    Public Shared Function GetCompanyList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then

            Dim dtsThis As DataSet = New DataSet
            Dim sqlAdapter As SqlDataAdapter
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select intCompanyID as Code, ncharCompanyName as Description "
                strSQL = strSQL & "From   tblCompany "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL

                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingMasterList"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

            Return dtsThis
        Else
            Try

                Dim dtsThis As New DataSet()
                Dim dtCompany As New DataTable("tblCompany")

                dtCompany.Columns.Add("Code", GetType(Integer))
                dtCompany.Columns.Add("Description", GetType(String))

                Dim lstCompany As List(Of RCS) = GetCompanysFromApi(objSystemAccess, rStrSystemCode, "", rObjMessage)

                If lstCompany IsNot Nothing Then
                    For Each objRCS As RCS In lstCompany
                        dtCompany.Rows.Add(objRCS.Company_ID, objRCS.Company_Desc)
                    Next
                End If

                dtsThis.Tables.Add(dtCompany)

                Return dtsThis

            Catch ex As Exception

                rObjMessage.MsgCode = "GetCompanyListFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message

                Throw

            End Try
        End If

    End Function

    Public Shared Function GetCompanys(ByVal rStrSystemCode As String, ByVal rStrCompanyName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind user group records.                                            ---
        '-----------------------------------------------------------------------------------------
        Dim lstRCS As List(Of RCS) = New List(Of RCS)
        Dim objRCS As RCS
        Dim objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim sqlReader As SqlDataReader
            Dim strSQL As String = ""
            Dim i As Integer = 0

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   tblCompany"
                'strSQL = strSQL & "Where  (LTRIM(RTRIM(a.ncharCompanyName)) like @company_name or isnull(@company_name,'') = '') "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_name", IIf(rStrCompanyName = "", DBNull.Value, "%" & rStrCompanyName & "%"))
                'sqlCmd.Parameters.AddWithValue("@company_name", IIf(rStrCompanyName = "", DBNull.Value, rStrCompanyName))
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                While sqlReader.Read()
                    objRCS = New RCS()
                    objRCS.System_Code = rStrSystemCode
                    objRCS.System_Description = objSystemAccess.System_Description
                    objRCS.System_CompanyName = objSystemAccess.System_CompanyName
                    objRCS.Company_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intCompanyID"))
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharCompanyName")).Equals(DBNull.Value)) Then
                        objRCS.Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharCompanyName"))
                    End If

                    lstRCS.Add(objRCS)
                End While
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUserCompanys"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try
        Else

            Try

                lstRCS = GetCompanysFromApi(objSystemAccess, rStrSystemCode, rStrCompanyName, rObjMessage)

            Catch ex As Exception

                rObjMessage.MsgCode = "GetCompanysFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message

                Throw
            End Try
        End If


        Return lstRCS

    End Function

#End Region

#Region "Public Functions (Role)"

    Public Shared Function GetRoleList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)


        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then


            Dim dtsThis As DataSet = New DataSet
            Dim sqlAdapter As SqlDataAdapter
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""


            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select intRoleID as Code, RTRIM(LTRIM(ncharRoleName)) as Description, RTRIM(LTRIM(nvarcharDescription)) as Remark "
                strSQL = strSQL & "From   tblRole "
                strSQL = strSQL & "Where  bitStatus = 1 ORDER BY RTRIM(LTRIM(ncharRoleName))"
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL

                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingMasterList"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

            Return dtsThis
        Else
            Return GetRoleListFromApi(objSystemAccess, rStrSystemCode, rObjMessage)
        End If

    End Function

    Public Shared Function GetRoleListItem(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)


        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then

            Dim dtsThis As DataSet = New DataSet
            Dim sqlAdapter As SqlDataAdapter
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim strSQL As String = ""

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select intRoleID as Code, RTRIM(LTRIM(ncharRoleName)) as Description, RTRIM(LTRIM(nvarcharDescription)) as Remark "
                strSQL = strSQL & "From   tblRole "
                strSQL = strSQL & "Where  bitStatus = 1 AND intRoleID ='" & rIntRoleID & "'"
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL

                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingMasterList"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

            Return dtsThis
        Else
            Try

                Return GetRoleListItemFromApi(objSystemAccess, rIntRoleID, rObjMessage)

            Catch ex As Exception

                rObjMessage.MsgCode = "GetRoleListItemFromApi"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message

                Throw

            End Try

        End If

    End Function

    Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByVal rStrRoleName As String, ByVal rStrRoleDesc As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind user group records.                                            ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        If String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL) Then
            Dim objRCS As RCS
            Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand
            Dim sqlReader As SqlDataReader
            Dim lstRCS As List(Of RCS) = New List(Of RCS)
            Dim strSQL As String = ""
            Dim i As Integer = 0

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   tblRole as a "
                strSQL = strSQL & "Where  (a.ncharRoleName like @role_name or @role_name is null) and "
                strSQL = strSQL & "       (a.nvarcharDescription like @role_desc or @role_desc is null) and "
                strSQL = strSQL & "       a.bitStatus = 1 "
                strSQL = strSQL & "Order  By " & RCSDB.GetRoleTableSortBy(rStrSort) & " "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@role_name", IIf(rStrRoleName = "", DBNull.Value, "%" & rStrRoleName & "%"))
                sqlCmd.Parameters.AddWithValue("@role_desc", IIf(rStrRoleDesc = "", DBNull.Value, "%" & rStrRoleDesc & "%"))
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                While sqlReader.Read()
                    objRCS = New RCS()
                    objRCS.System_Code = rStrSystemCode
                    objRCS.System_Description = objSystemAccess.System_Description
                    objRCS.System_CompanyName = objSystemAccess.System_CompanyName
                    objRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
                        objRCS.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName")).Trim()
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescription")).Equals(DBNull.Value)) Then
                        objRCS.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescription")).Trim()
                    End If
                    lstRCS.Add(objRCS)
                End While
                sqlReader.Close()

            Catch ex As SqlException
                rObjMessage.MsgCode = "GettingUserRoles"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try

            Return lstRCS
        Else
            Return GetRolesFromApi(objSystemAccess, rStrSystemCode, rStrRoleName, rStrRoleDesc, rStrSort, rObjMessage)
        End If


    End Function

    Public Shared Function GetRole(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As RCS

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind user group record.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objRCS As RCS = New RCS()
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   tblRole "
            strSQL = strSQL & "Where  (intRoleID = @role_id ) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@role_id", rIntRoleID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRCS = New RCS()
                objRCS.System_Code = rStrSystemCode
                objRCS.System_Description = objSystemAccess.System_Description
                objRCS.System_CompanyName = objSystemAccess.System_CompanyName
                objRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
                    objRCS.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
                    objRCS.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescription")).Equals(DBNull.Value)) Then
                    objRCS.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescription"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnView")).Equals(DBNull.Value)) Then
                    objRCS.Role_Announcement_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnView"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnAdd")).Equals(DBNull.Value)) Then
                    objRCS.Role_Announcement_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnEdit")).Equals(DBNull.Value)) Then
                    objRCS.Role_Announcement_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnEdit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnDelete")).Equals(DBNull.Value)) Then
                    objRCS.Role_Announcement_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnDelete"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVView")).Equals(DBNull.Value)) Then
                    objRCS.Role_CashVoucher_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVView"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVAdd")).Equals(DBNull.Value)) Then
                    objRCS.Role_CashVoucher_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVEdit")).Equals(DBNull.Value)) Then
                    objRCS.Role_CashVoucher_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVEdit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVDelete")).Equals(DBNull.Value)) Then
                    objRCS.Role_CashVoucher_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVDelete"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTView")).Equals(DBNull.Value)) Then
                    objRCS.Role_Transactions_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTView"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTAdd")).Equals(DBNull.Value)) Then
                    objRCS.Role_Transactions_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTEdit")).Equals(DBNull.Value)) Then
                    objRCS.Role_Transactions_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTEdit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTDelete")).Equals(DBNull.Value)) Then
                    objRCS.Role_Transactions_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTDelete"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRView")).Equals(DBNull.Value)) Then
                    objRCS.Role_Reports_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRView"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRAdd")).Equals(DBNull.Value)) Then
                    objRCS.Role_Reports_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitREdit")).Equals(DBNull.Value)) Then
                    objRCS.Role_Reports_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitREdit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRDelete")).Equals(DBNull.Value)) Then
                    objRCS.Role_Reports_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRDelete"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAView")).Equals(DBNull.Value)) Then
                    objRCS.Role_Administration_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAView"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAAdd")).Equals(DBNull.Value)) Then
                    objRCS.Role_Administration_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAEdit")).Equals(DBNull.Value)) Then
                    objRCS.Role_Administration_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAEdit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitADelete")).Equals(DBNull.Value)) Then
                    objRCS.Role_Administration_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitADelete"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitGlobalView")).Equals(DBNull.Value)) Then
                    objRCS.Role_Global_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitGlobalView"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitUserRole")).Equals(DBNull.Value)) Then
                    objRCS.Role_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitUserRole"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitDepartmentHeadRole")).Equals(DBNull.Value)) Then
                    objRCS.Role_Department_Head = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitDepartmentHeadRole"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAccountantRole")).Equals(DBNull.Value)) Then
                    objRCS.Role_Accountant = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAccountantRole"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitManagementRole")).Equals(DBNull.Value)) Then
                    objRCS.Role_Management = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitManagementRole"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminAccPanel")).Equals(DBNull.Value)) Then
                    objRCS.Role_Custodian_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminAccPanel"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminHRPanel")).Equals(DBNull.Value)) Then
                    objRCS.Role_HR_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminHRPanel"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminPanel")).Equals(DBNull.Value)) Then
                    objRCS.Role_Admin_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminPanel"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminGeneral")).Equals(DBNull.Value)) Then
                    objRCS.Role_Admin_General_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminGeneral"))
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserRole"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objRCS

    End Function

    Public Shared Sub InsertUpdateRole(ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim sqlReader As SqlDataReader

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)
        rObjRCS.System_Description = objSystemAccess.System_Description
        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            '--- Insert / Update

            If (rObjRCS.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "INSERT INTO tblRole("
                strSQL = strSQL & "  ncharRoleName, "
                strSQL = strSQL & "  nvarcharDescription, "
                strSQL = strSQL & "  bitStatus, "
                strSQL = strSQL & "  bitCVView, "
                strSQL = strSQL & "  bitCVADD, "
                strSQL = strSQL & "  bitCVEdit, "
                strSQL = strSQL & "  bitCVDelete, "
                strSQL = strSQL & "  bitTView, "
                strSQL = strSQL & "  bitTAdd, "
                strSQL = strSQL & "  bitTEdit, "
                strSQL = strSQL & "  bitTDelete, "
                strSQL = strSQL & "  bitRView, "
                strSQL = strSQL & "  bitRAdd, "
                strSQL = strSQL & "  bitREdit, "
                strSQL = strSQL & "  bitRDelete, "
                strSQL = strSQL & "  bitGlobalView, "
                strSQL = strSQL & "  bitAccountantRole, "
                strSQL = strSQL & "  bitManagementRole, "
                strSQL = strSQL & "  bitDepartmentHeadRole, "
                strSQL = strSQL & "  bitUserRole, "
                strSQL = strSQL & "  bitAnnView, "
                strSQL = strSQL & "  bitAnnAdd, "
                strSQL = strSQL & "  bitAnnEdit, "
                strSQL = strSQL & "  bitAnnDelete, "
                strSQL = strSQL & "  bitAView, "
                strSQL = strSQL & "  bitAAdd, "
                strSQL = strSQL & "  bitAEdit, "
                strSQL = strSQL & "  bitADelete, "
                strSQL = strSQL & "  nvarcharLastUserName, "
                strSQL = strSQL & "  intLastUserID, "
                strSQL = strSQL & "  smalldatetimeTimeStamp, "
                strSQL = strSQL & "  bitAdminAccPanel, "
                strSQL = strSQL & "  bitAdminHRPanel, "
                strSQL = strSQL & "  bitAdminPanel, "
                strSQL = strSQL & "  bitAdminGeneral "
                strSQL = strSQL & ") "
                strSQL = strSQL & "VALUES ("
                strSQL = strSQL & "  @ncharRoleName, "
                strSQL = strSQL & "  @nvarcharDescription, "
                strSQL = strSQL & "  @bitStatus, "
                strSQL = strSQL & "  @bitCVView, "
                strSQL = strSQL & "  @bitCVADD, "
                strSQL = strSQL & "  @bitCVEdit, "
                strSQL = strSQL & "  @bitCVDelete, "
                strSQL = strSQL & "  @bitTView, "
                strSQL = strSQL & "  @bitTAdd, "
                strSQL = strSQL & "  @bitTEdit, "
                strSQL = strSQL & "  @bitTDelete, "
                strSQL = strSQL & "  @bitRView, "
                strSQL = strSQL & "  @bitRAdd, "
                strSQL = strSQL & "  @bitREdit, "
                strSQL = strSQL & "  @bitRDelete, "
                strSQL = strSQL & "  @bitGlobalView, "
                strSQL = strSQL & "  @bitAccountantRole, "
                strSQL = strSQL & "  @bitManagementRole, "
                strSQL = strSQL & "  @bitDepartmentHeadRole, "
                strSQL = strSQL & "  @bitUserRole, "
                strSQL = strSQL & "  @bitAnnView, "
                strSQL = strSQL & "  @bitAnnAdd, "
                strSQL = strSQL & "  @bitAnnEdit, "
                strSQL = strSQL & "  @bitAnnDelete, "
                strSQL = strSQL & "  @bitAView, "
                strSQL = strSQL & "  @bitAAdd, "
                strSQL = strSQL & "  @bitAEdit, "
                strSQL = strSQL & "  @bitADelete, "
                strSQL = strSQL & "  @nvarcharLastUserName, "
                strSQL = strSQL & "  @intLastUserID, "
                strSQL = strSQL & "  Getdate(), "
                strSQL = strSQL & "  @bitAdminAccPanel, "
                strSQL = strSQL & "  @bitAdminHRPanel,"
                strSQL = strSQL & "  @bitAdminPanel,"
                strSQL = strSQL & "  @bitAdminGeneral"
                strSQL = strSQL & ")"

                sqlCmd.CommandText = strSQL

                '------------------------------------------------------------------------------------------------

            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "UPDATE tblRole "
                strSQL = strSQL & "SET    ncharRoleName           = @ncharRoleName, "
                strSQL = strSQL & "       nvarcharDescription     = @nvarcharDescription, "
                strSQL = strSQL & "       bitStatus               = @bitStatus, "
                strSQL = strSQL & "       bitCVView               = @bitCVView, "
                strSQL = strSQL & "       bitCVAdd                = @bitCVAdd, "
                strSQL = strSQL & "       bitCVEdit               = @bitCVEdit, "
                strSQL = strSQL & "       bitCVDelete             = @bitCVDelete, "
                strSQL = strSQL & "       bitTView                = @bitTView, "
                strSQL = strSQL & "       bitTAdd                 = @bitTAdd, "
                strSQL = strSQL & "       bitTEdit                = @bitTEdit, "
                strSQL = strSQL & "       bitTDelete              = @bitTDelete, "
                strSQL = strSQL & "       bitRView                = @bitRView, "
                strSQL = strSQL & "       bitRAdd                 = @bitRAdd, "
                strSQL = strSQL & "       bitREdit                = @bitREdit, "
                strSQL = strSQL & "       bitRDelete              = @bitRDelete, "
                strSQL = strSQL & "       bitAnnView              = @bitAnnView, "
                strSQL = strSQL & "       bitAnnAdd               = @bitAnnAdd, "
                strSQL = strSQL & "       bitAnnEdit              = @bitAnnEdit, "
                strSQL = strSQL & "       bitAnnDelete            = @bitAnnDelete, "
                strSQL = strSQL & "       bitAView                = @bitAView, "
                strSQL = strSQL & "       bitAAdd                 = @bitAAdd, "
                strSQL = strSQL & "       bitAEdit                = @bitAEdit, "
                strSQL = strSQL & "       bitADelete              = @bitADelete, "
                strSQL = strSQL & "       bitGlobalView           = @bitGlobalView, "
                strSQL = strSQL & "       bitAccountantRole       = @bitAccountantRole, "
                strSQL = strSQL & "       bitManagementRole       = @bitManagementRole, "
                strSQL = strSQL & "       bitDepartmentHeadRole   = @bitDepartmentHeadRole, "
                strSQL = strSQL & "       bitUserRole             = @bitUserRole, "
                strSQL = strSQL & "       bitAdminAccPanel        = @bitAdminAccPanel, "
                strSQL = strSQL & "       bitAdminGeneral         = @bitAdminGeneral, "
                strSQL = strSQL & "       bitAdminPanel           = @bitAdminPanel, "
                strSQL = strSQL & "       bitAdminHRPanel         = @bitAdminHRPanel, "
                strSQL = strSQL & "       nvarcharLastUserName    = @nvarcharLastUserName, "
                strSQL = strSQL & "       intLastUserID           = @intLastUserID, "
                strSQL = strSQL & "       smalldatetimeTimeStamp  = GetDate() "
                strSQL = strSQL & "WHERE  intRoleID               = @intRoleID "

                sqlCmd.CommandText = strSQL
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.Parameters.Clear()


            sqlCmd.Parameters.AddWithValue("@ncharRoleName", rObjRCS.Role_Name)
            If Trim(rObjRCS.Role_Desc).Length <= 0 Then
                sqlCmd.Parameters.AddWithValue("@nvarcharDescription", DBNull.Value)
            Else
                sqlCmd.Parameters.AddWithValue("@nvarcharDescription", rObjRCS.Role_Desc)
            End If
            sqlCmd.Parameters.AddWithValue("@bitStatus", rObjRCS.Status_User)
            ' Cash voucher excess limit
            sqlCmd.Parameters.AddWithValue("@bitCVView", rObjRCS.Role_CashVoucher_View)
            sqlCmd.Parameters.AddWithValue("@bitCVAdd", rObjRCS.Role_CashVoucher_Add)
            sqlCmd.Parameters.AddWithValue("@bitCVEdit", rObjRCS.Role_CashVoucher_Edit)
            sqlCmd.Parameters.AddWithValue("@bitCVDelete", rObjRCS.Role_CashVoucher_Delete)
            ' Transaction excess limit
            sqlCmd.Parameters.AddWithValue("@bitTView", rObjRCS.Role_Transactions_View)
            sqlCmd.Parameters.AddWithValue("@bitTAdd", rObjRCS.Role_Transactions_Add)
            sqlCmd.Parameters.AddWithValue("@bitTEdit", rObjRCS.Role_Transactions_Edit)
            sqlCmd.Parameters.AddWithValue("@bitTDelete", rObjRCS.Role_Transactions_Delete)
            ' Report Excess limit
            sqlCmd.Parameters.AddWithValue("@bitRView", rObjRCS.Role_Reports_View)
            sqlCmd.Parameters.AddWithValue("@bitRAdd", rObjRCS.Role_Reports_Add)
            sqlCmd.Parameters.AddWithValue("@bitREdit", rObjRCS.Role_Reports_Edit)
            sqlCmd.Parameters.AddWithValue("@bitRDelete", rObjRCS.Role_Reports_Delete)

            'Announcement excess limit
            sqlCmd.Parameters.AddWithValue("@bitAnnView", rObjRCS.Role_Announcement_View)
            sqlCmd.Parameters.AddWithValue("@bitAnnAdd", rObjRCS.Role_Announcement_Add)
            sqlCmd.Parameters.AddWithValue("@bitAnnEdit", rObjRCS.Role_Announcement_Edit)
            sqlCmd.Parameters.AddWithValue("@bitAnnDelete", rObjRCS.Role_Announcement_Delete)
            'Administration excess limit
            sqlCmd.Parameters.AddWithValue("@bitAView", rObjRCS.Role_Administration_View)
            sqlCmd.Parameters.AddWithValue("@bitAAdd", rObjRCS.Role_Administration_Add)
            sqlCmd.Parameters.AddWithValue("@bitAEdit", rObjRCS.Role_Administration_Edit)
            sqlCmd.Parameters.AddWithValue("@bitADelete", rObjRCS.Role_Administration_Delete)

            sqlCmd.Parameters.AddWithValue("@intRoleID", rObjRCS.Role_ID)
            ' 
            sqlCmd.Parameters.AddWithValue("@bitGlobalView", rObjRCS.Role_Global_View)
            sqlCmd.Parameters.AddWithValue("@bitAccountantRole", rObjRCS.Role_Accountant)
            sqlCmd.Parameters.AddWithValue("@bitManagementRole", rObjRCS.Role_Management)
            sqlCmd.Parameters.AddWithValue("@bitDepartmentHeadRole", rObjRCS.Role_Department_Head)
            sqlCmd.Parameters.AddWithValue("@bitUserRole", rObjRCS.Role_User)

            'Limitation group for administration excess
            sqlCmd.Parameters.AddWithValue("@bitAdminAccPanel", rObjRCS.Role_Custodian_Panel)
            sqlCmd.Parameters.AddWithValue("@bitAdminGeneral", rObjRCS.Role_Admin_General_Panel)
            sqlCmd.Parameters.AddWithValue("@bitAdminPanel", rObjRCS.Role_Admin_Panel)
            sqlCmd.Parameters.AddWithValue("@bitAdminHRPanel", rObjRCS.Role_HR_Panel)
            ' Audit purpose
            sqlCmd.Parameters.AddWithValue("nvarcharLastUserName", rObjRCS.LastUpdated_ByName)
            sqlCmd.Parameters.AddWithValue("intLastUserID", rObjRCS.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()
            If (rObjRCS.Action = "INSERT") Then
                strSQL = ""
                strSQL = " Select coalesce(MAX(intRoleID), 0) as intRoleID FROM tblRole"
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlReader = sqlCmd.ExecuteReader()
                If sqlReader.Read = True Then
                    rObjRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
                End If
                sqlReader.Close()
            End If


            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUserGroup"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingUserGroup"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rObjRCS.Role_ID
    End Sub

    Public Shared Sub DeleteRole(ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)
        rObjRCS.System_Description = objSystemAccess.System_Description
        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL



            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "UPDATE tblRole "
            strSQL = strSQL & "SET    bitStatus               = @bitStatus, "
            strSQL = strSQL & "       nvarcharLastUserName    = @nvarcharLastUserName, "
            strSQL = strSQL & "       intLastUserID           = @intLastUserID, "
            strSQL = strSQL & "       smalldatetimeTimeStamp  = GetDate() "
            strSQL = strSQL & "WHERE  intRoleID               = @intRoleID "

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()


            sqlCmd.Parameters.AddWithValue("@bitStatus", rObjRCS.Status_User)
            sqlCmd.Parameters.AddWithValue("@intRoleID", rObjRCS.Role_ID)
            sqlCmd.Parameters.AddWithValue("@nvarcharLastUserName", rObjRCS.LastUpdated_ByName)
            sqlCmd.Parameters.AddWithValue("@intLastUserID", rObjRCS.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingRole"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

#End Region

End Class
