Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports WebApiUtilities
Imports RestSharp
Imports Newtonsoft.Json
Imports System.ComponentModel


Public Class eIRDB

#Region "User Public Functions"

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As eIR

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As eIR = New eIR()


        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                Dim strSourceTable As String = String.Empty

                If rStrSourceTableType IsNot Nothing Then
                    If rStrSourceTableType.Contains(GeneralManager.GetTemporaryTable) Then
                        strSourceTable = "_Temp"
                    End If
                End If



                If Not String.IsNullOrEmpty(strSourceTable) Then
                    Try
                        Using conSQL As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
                            conSQL.Open()

                            Using sqlCmd As SqlCommand = New SqlCommand()

                                Dim strSQL As String = ""
                                Dim i As Integer = 0
                                sqlCmd.Connection = conSQL

                                '------------------------------------------------------------------------------------------------
                                strSQL = ""
                                strSQL = strSQL & "Select a.* "
                                strSQL = strSQL & "From Request_Head_E1_Temp a  "
                                strSQL = strSQL & "Where  (a.System_Code  = @system_code) and "
                                strSQL = strSQL & " (a.Emp_ID = @user_id ) "
                                '------------------------------------------------------------------------------------------------

                                sqlCmd.CommandText = strSQL
                                sqlCmd.Parameters.Clear()
                                sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
                                sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)

                                Using sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                                    While sqlReader.Read()

                                        Dim objExternal As New eIR

                                        objExternal.System_Code = rStrSystemCode
                                        objExternal.System_Description = objSystemAccess.System_Description
                                        objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                                        objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                                        objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID")).Trim()
                                        objExternal.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID")).Trim()
                                        objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
                                        objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                                        objExternal.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                                        objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
                                        objExternal.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                                        objExternal.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                                        objExternal.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim()
                                        objExternal.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID")).Trim()
                                        objExternal.Source_Table_Type = GeneralManager.GetTemporaryTable

                                        Dim Employee = EmployeeManager.GetEmployee(objExternal.Employee_ID, rObjMessage)

                                        If (Employee Is Nothing) Then
                                            Continue While
                                        End If

                                        If Not (Employee Is Nothing) Then
                                            If Not (Employee.Email Is Nothing) Then
                                                Dim arrEmail As String() = Employee.Email.Split(New Char() {","c})
                                                If (arrEmail.Count > 0) Then
                                                    Employee.Email = arrEmail(0).Trim()
                                                End If
                                            End If

                                        End If

                                        objExternal.User_Name = Employee.Employee_Name
                                        objExternal.Email = Employee.Email


                                        Dim json = sqlReader.GetString(sqlReader.GetOrdinal("Content1")).Trim()
                                        If Not (String.IsNullOrEmpty(json)) Then

                                            Dim emp_temp = JsonConvert.DeserializeObject(Of EIRUserProfile)(json)
                                            objExternal.EmployeeAccess = emp_temp

                                        End If

                                        ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                                        lstUser = objExternal

                                    End While

                                    sqlReader.Close()

                                End Using

                            End Using

                        End Using
                    Catch ex As Exception

                        rObjMessage.MsgCode = "UserProfileDB_GetUsers"
                        rObjMessage.MsgType = "E"
                        rObjMessage.MsgBody = ex.ToString()

                    End Try

                Else
                    ResetCredentialSession(objSystemAccess)

                    Dim sStrParams = String.Empty
                    sStrParams = String.Format("?EmployeeID={0}", rStrUserID)

                    If (sStrParams Is Nothing) Then
                        Return lstUser
                    End If

                    Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "UserProfile/getUserProfileByEmployeeID" + sStrParams, Method.GET, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                    }, Nothing, Nothing).Result

                    If data IsNot Nothing Then

                        Dim Results As New EIRUserProfile

                        Try
                            Results = JsonConvert.DeserializeObject(Of EIRUserProfile)(data.ToString())

                        Catch ex As Exception

                            rObjMessage.MsgCode = "UserProfileDB_GetUser"
                            rObjMessage.MsgType = "E"
                            rObjMessage.MsgBody = data.ToString()

                            Return lstUser
                        End Try

                        Dim objExternal As New eIR

                        objExternal.EmployeeAccess = Results
                        objExternal.System_Code = rStrSystemCode
                        objExternal.System_Description = objSystemAccess.System_Description
                        objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                        objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                        objExternal.User_ID = Results.EmployeeID
                        objExternal.User_Login_ID = Results.EmployeeID
                        objExternal.User_Name = Results.EmployeeName
                        objExternal.Employee_ID = Results.EmployeeID 'use UAM ID format
                        objExternal.Email = Results.Email
                        objExternal.Source_Table_Type = ""
                        If (Results.bitStatus = False) Then
                            objExternal.Status = "I"
                        Else
                            objExternal.Status = "A"
                        End If




                        ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                        lstUser = objExternal
                    Else
                        rObjMessage = ShowHttpReqestStatusInfo("getUserProfileByEmployeeID", objSystemAccess.EMS_Api_URL + "UserProfile/getUserProfileByEmployeeID")
                    End If
                End If

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "UserProfileDB_GetUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstUser


    End Function

    Public Shared Function GetUserList(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of eIR) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetUserList                                                                     ---
        '-----------------------------------------------------------------------------------------
        Dim ls_objExternal As List(Of eIR) = New List(Of eIR)
        Dim lstUsers As List(Of eIR) = New List(Of eIR)

        Try

            If objSystemAccess Is Nothing Then
                objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
            End If

            If objSystemAccess IsNot Nothing Then

                Dim strSourceTable As String = String.Empty

                If rStrSourceTableType IsNot Nothing Then
                    If rStrSourceTableType.Contains(GeneralManager.GetTemporaryTable) Then
                        strSourceTable = "_Temp"
                    End If
                End If

                If Not String.IsNullOrEmpty(strSourceTable) Then
                    Try
                        Using conSQL As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
                            conSQL.Open()

                            Using sqlCmd As SqlCommand = New SqlCommand()

                                Dim strSQL As String = ""
                                Dim i As Integer = 0
                                sqlCmd.Connection = conSQL

                                '------------------------------------------------------------------------------------------------
                                strSQL = ""
                                strSQL = strSQL & "Select a.* "
                                strSQL = strSQL & "From Request_Head_E1_Temp a LEFT JOIN employee_head B ON a.Emp_ID = b.Emp_ID "
                                strSQL = strSQL & "Where  (a.System_Code  = @system_code) and "
                                strSQL = strSQL & " (a.Emp_ID = @user_id or @user_id is null) and "
                                strSQL = strSQL & " (b.Emp_Name like @user_name or @user_name is null) and "
                                strSQL = strSQL & " (a.Email like @email or @email is null) and "
                                strSQL = strSQL & " (a.Status = @status or @status is null)  "
                                '------------------------------------------------------------------------------------------------

                                sqlCmd.CommandText = strSQL
                                sqlCmd.Parameters.Clear()
                                sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
                                sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
                                sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
                                sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))

                                Dim strStatus As String
                                If rStrStatus = "Active" Then
                                    strStatus = "A"
                                ElseIf rStrStatus = "Inactive" Then
                                    strStatus = "I"
                                Else
                                    strStatus = ""
                                End If

                                sqlCmd.Parameters.AddWithValue("@status", IIf(strStatus = "", DBNull.Value, strStatus))


                                Using sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                                    While sqlReader.Read()

                                        Dim objExternal As New eIR

                                        objExternal.System_Code = rStrSystemCode
                                        objExternal.System_Description = objSystemAccess.System_Description
                                        objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                                        objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                                        objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID")).Trim()
                                        objExternal.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID")).Trim()
                                        objExternal.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID")).Trim()
                                        objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
                                        objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                                        objExternal.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                                        objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
                                        objExternal.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                                        objExternal.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                                        objExternal.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim()
                                        objExternal.Source_Table_Type = GeneralManager.GetTemporaryTable

                                        Dim Employee = EmployeeManager.GetEmployee(objExternal.Employee_ID, rObjMessage)

                                        If (Employee Is Nothing) Then
                                            Continue While
                                        End If

                                        If Not (Employee Is Nothing) Then
                                            If Not (Employee.Email Is Nothing) Then
                                                Dim arrEmail As String() = Employee.Email.Split(New Char() {","c})
                                                If (arrEmail.Count > 0) Then
                                                    Employee.Email = arrEmail(0).Trim()
                                                End If
                                            End If

                                        End If

                                        objExternal.User_Name = Employee.Employee_Name
                                        objExternal.Email = Employee.Email


                                        Dim json = sqlReader.GetString(sqlReader.GetOrdinal("Content1")).Trim()
                                        If Not (String.IsNullOrEmpty(json)) Then

                                            Dim userProfile_temp = JsonConvert.DeserializeObject(Of EIRUserProfile)(json)
                                            objExternal.EmployeeAccess = userProfile_temp


                                        End If

                                        ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                                        ls_objExternal.Add(objExternal)

                                    End While

                                    sqlReader.Close()

                                End Using

                            End Using

                        End Using
                    Catch ex As Exception

                        rObjMessage.MsgCode = "UserProfileDB_GetUsers"
                        rObjMessage.MsgType = "E"
                        rObjMessage.MsgBody = ex.ToString()

                    End Try

                Else
                    ResetCredentialSession(objSystemAccess)

                    Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "UserProfile/getUserList", Method.GET, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                    }, Nothing, Nothing).Result

                    If data IsNot Nothing Then

                        Dim Results = JsonConvert.DeserializeObject(Of List(Of EIRUserProfile))(data.ToString())


                        Dim filterUsers As List(Of EIRUserProfile) = New List(Of EIRUserProfile)
                        filterUsers = Results
                        If Not String.IsNullOrEmpty(rStrUserID) Then
                            filterUsers = (From p In filterUsers
                                           Where p.EmployeeID = rStrUserID
                                           Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrUserName) Then
                            filterUsers = (From p In filterUsers
                                           Where p.EmployeeName.Contains(rStrUserName)
                                           Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrEmail) Then
                            filterUsers = (From p In filterUsers
                                           Where p.Email.Contains(rStrEmail)
                                           Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrStatus) Then
                            filterUsers = (From p In filterUsers
                                           Where p.bitStatus = If(rStrStatus = "Active", True, False)
                                           Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrSort) Then
                            If rStrSort.Contains("User_ID") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.EmployeeID).ToList()
                            End If
                            If rStrSort.Contains("User_ID DESC") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.EmployeeID Descending).ToList()
                            End If
                            If rStrSort.Contains("User_Name") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.EmployeeName).ToList()
                            End If
                            If rStrSort.Contains("User_Name DESC") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.EmployeeName Descending).ToList()
                            End If
                            If rStrSort.Contains("Email") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.Email).ToList()
                            End If
                            If rStrSort.Contains("Email DESC") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.Email Descending).ToList()
                            End If
                            If rStrSort.Contains("bitStatus") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.bitStatus).ToList()
                            End If
                            If rStrSort.Contains("bitStatus DESC") Then
                                filterUsers = (From p In filterUsers
                                               Order By p.bitStatus Descending).ToList()
                            End If

                        End If

                        For Each lstUP As EIRUserProfile In filterUsers

                            Dim objExternal As New eIR

                            objExternal.System_Code = rStrSystemCode
                            objExternal.System_Description = objSystemAccess.System_Description
                            objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                            objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                            objExternal.User_ID = lstUP.EmployeeID
                            objExternal.User_Login_ID = lstUP.EmployeeID
                            objExternal.User_Name = lstUP.EmployeeName
                            objExternal.Employee_ID = lstUP.EmployeeID 'use UAM ID format
                            objExternal.Email = lstUP.Email
                            objExternal.Source_Table_Type = ""
                            If (lstUP.bitStatus = False) Then
                                objExternal.Status = "I"
                            Else
                                objExternal.Status = "A"
                            End If
                            objExternal.EmployeeAccess = lstUP


                            ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                            ls_objExternal.Add(objExternal)

                        Next
                    Else

                        rObjMessage = ShowHttpReqestStatusInfo("getUserList", objSystemAccess.EMS_Api_URL + "UserProfile/getUserList")

                    End If
                End If

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "UserProfileDB_GetUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return ls_objExternal

    End Function

    Public Shared Sub InsertUpdateUser(ByVal rObjExternal As eIR, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, rObjMessage)
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjExternal.Employee_ID, New MessageObject())

        If Not (objEmployee Is Nothing) Then
            If Not (objEmployee.Email Is Nothing) Then
                Dim arrEmail As String() = objEmployee.Email.Split(New Char() {","c})
                If (arrEmail.Count > 0) Then
                    objEmployee.Email = arrEmail(0).Trim()
                End If
            End If

        End If

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            '--- delete from Actual Table (Insert to Temp Table with inactive status)
            ''------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = "if exists(select top 1 1 from Request_Head_E1" & GeneralManager.GetTemporaryTable & " where System_Code = @System_Code and Emp_ID = @Emp_ID) "
            strSQL = strSQL & "Delete from Request_Head_E1" & GeneralManager.GetTemporaryTable & " where System_Code = @System_Code and Emp_ID = @Emp_ID "
            strSQL = strSQL & "	INSERT INTO Request_Head_E1" & GeneralManager.GetTemporaryTable & " ( "
            strSQL = strSQL & "	  Company_Code, "
            strSQL = strSQL & "	  System_Code, "
            strSQL = strSQL & "   Emp_ID, "
            strSQL = strSQL & "	  Email, "
            strSQL = strSQL & "	  Status, "
            strSQL = strSQL & "	  Created_By, "
            strSQL = strSQL & "	  Creation_Date, "
            strSQL = strSQL & "	  LastUpdated_By, "
            strSQL = strSQL & "	  LastUpdated_Date, "
            strSQL = strSQL & "	  Content1, "
            strSQL = strSQL & "	  Content2, "
            strSQL = strSQL & "	  Content3, "
            strSQL = strSQL & "	  Effective_Date) "
            strSQL = strSQL & " Values ( "
            strSQL = strSQL & "	  @Company_Code, "
            strSQL = strSQL & "	  @System_Code, "
            strSQL = strSQL & "	  @Emp_ID, "
            strSQL = strSQL & "	  @Email, "
            strSQL = strSQL & "   @Status, "
            strSQL = strSQL & "	  @Created_By, "
            strSQL = strSQL & "	  @Created_Date, "
            strSQL = strSQL & "   @LastUpdated_By, "
            strSQL = strSQL & "   getdate(),"
            strSQL = strSQL & "	  @Content1, "
            strSQL = strSQL & "	  @Content2, "
            strSQL = strSQL & "	  @Content3, "
            strSQL = strSQL & "	  @Effective_Date) "
            sqlCmd.CommandText = strSQL

            '------------------------------------------------------------------------------------------------
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Company_Code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@System_Code", rObjExternal.System_Code)
            sqlCmd.Parameters.AddWithValue("@Emp_ID", rObjExternal.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@Email", objEmployee.Email)
            sqlCmd.Parameters.AddWithValue("@Status", rObjExternal.Status)
            sqlCmd.Parameters.AddWithValue("@Created_By", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@Created_Date", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig))
            sqlCmd.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@Content1", JsonConvert.SerializeObject(rObjExternal.EmployeeAccess))
            sqlCmd.Parameters.AddWithValue("@Content2", "")
            sqlCmd.Parameters.AddWithValue("@Content3", "")
            sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date))
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "InsertUpdateUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try


    End Sub

    Public Shared Sub UpdateEmployeeAccess(ByVal rStrSystemCode As String, ByVal content As EIRUserProfile, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. GetPageElementSetting                                          ---
        '-----------------------------------------------------------------------------------------

        Dim lstCMS As List(Of EMS) = New List(Of EMS)
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Try

            ResetCredentialSession(objSystemAccess)


            Dim input As String = JsonConvert.SerializeObject(content, Formatting.Indented)


            Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "UserProfile/insertOrUpdateUserProfile",
                                                              Method.POST,
                                                             New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(content)).Result




            If (data Is Nothing) Then

                rObjMessage = ShowHttpReqestStatusInfo("UpdateEmployeeAccess", JsonConvert.SerializeObject(content))
            Else
                'success

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_UpdateEmployeeAccess"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally

        End Try




    End Sub


    Public Shared Sub DeleteUser(ByVal objUser As eIR, ByVal rStrSourceTableType As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)


        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL



            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then

                '------------------------------------------------------------------------------------------------
                '--- Delete from temporary table
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete Request_Head_E1" & GeneralManager.GetTemporaryTable & " "
                strSQL = strSQL & "Where  Emp_ID  = @user_id and System_Code = @System_Code"
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", objUser.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@System_Code", rStrSystemCode)
                sqlCmd.ExecuteNonQuery()

                trnSQL.Commit()

            Else

                'insert inactive user profile to _temp and let transfereffectiveuser pickup
                InsertUpdateUser(objUser, rObjMessage)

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

    End Sub

    Public Shared Function UpdateUserStatus(ByVal rStrSystemCode As String, ByVal rEmployeeID As String, ByVal rStatus As Boolean, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. UpdateUserStatus                                                                     ---
        '-----------------------------------------------------------------------------------------
        Dim sMsg As String = String.Empty

        Dim lstCompany As List(Of eIRCompany) = New List(Of eIRCompany)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim sStrParams = String.Empty
                sStrParams = String.Format("?EmployeeID={0}&isActive={1}", rEmployeeID, rStatus)

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "UserProfile/setUserStatusbyEmployeeID" + sStrParams, Method.POST, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, Nothing).Result

                If data IsNot Nothing Then
                    sMsg = data.ToString()
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("UpdateUserStatus", objSystemAccess.EMS_Api_URL + "UserProfile/setUserStatusbyEmployeeID")
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "UserProfileDB_UpdateUserStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return sMsg


    End Function

    Public Shared Function GetCompanyList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of eIRCompany)

        '-----------------------------------------------------------------------------------------
        '---  1. GetCompanyList                                                                     ---
        '-----------------------------------------------------------------------------------------


        Dim lstCompany As List(Of eIRCompany) = New List(Of eIRCompany)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "UserProfile/getCompanyList", Method.GET, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, Nothing).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of List(Of eIRCompany))(data.ToString())
                    lstCompany = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("getCompanyList", objSystemAccess.EMS_Api_URL + "UserProfile/getCompanyList")
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "UserProfileDB_GetCompanyList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstCompany

    End Function
    Private Shared Sub ResetCredentialSession(objSystemAccess As SystemAccess)

        If WebApiManager.SessionExpired Or WebApiManager.ClientId <> objSystemAccess.EMS_Api_Client_Id Then
            WebApiManager.ConfigureWebApiClientCredentials(objSystemAccess.EMS_Api_Token_URL, "UAM", objSystemAccess.EMS_Api_Client_Id, objSystemAccess.EMS_Api_Client_Secret)
        End If

    End Sub

    Public Shared Function GetRoleList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of eIRRoles)

        '-----------------------------------------------------------------------------------------
        '---  1. GetRoles                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim lstRole As List(Of eIRRoles) = New List(Of eIRRoles)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "UserProfile/getRoleList", Method.GET, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, Nothing).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of List(Of eIRRoles))(data.ToString())
                    lstRole = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("getRoleList", objSystemAccess.EMS_Api_URL + "UserProfile/getRoleList")
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "UserProfileDB_GetRoles"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstRole

    End Function


    Public Shared Function ShowHttpReqestStatusInfo(ByVal api As String, param As String) As MessageObject

        Dim rObjMessage As New MessageObject

        Try
            Dim LastHttpIsSuccessful = WebApiManager.LastHttpIsSuccessful.ToString()
            Dim LastHttpStatusCode = WebApiManager.LastHttpStatusCode.ToString()
            Dim LastHttpStatusDescription = WebApiManager.LastHttpStatusDescription
            Dim LastErrorContent = WebApiManager.LastErrorContent


            rObjMessage.MsgCode = LastHttpStatusCode
            rObjMessage.MsgType = api
            rObjMessage.MsgBody = param
            rObjMessage.ReturnObject = LastErrorContent

            If LastHttpIsSuccessful.ToLower() = "false" Then
                Dim strMsg As String = "LastHttpStatusCode:" + LastHttpStatusCode + "<BR>" +
                    "LastHttpStatusDescription:" + LastHttpStatusDescription + "<BR><BR>" +
                    "Param: <BR>" + param + " <BR><BR>" +
                    "Error Description:  <BR>" + LastErrorContent + "<BR><BR>" +
                    "ClientId: " + WebApiManager.ClientId + "<BR>" +
                    "ClientSecret: " + WebApiManager.ClientSecret + "<BR>" +
                    "OAuthUrl: " + WebApiManager.OAuthUrl + "<BR>" +
                    "Password: " + WebApiManager.Password + "<BR>&nbsp;"

                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "[" + GeneralManager.GetUAMSiteName + "] Err: Calling EMS API: " + api, strMsg)
            End If
        Catch ex As Exception

        End Try

        Return rObjMessage

    End Function

    Public Shared Function GetUserReport(dsRequest_HeadTemp As eIRRequest_Head, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As eIRRequest_Head 'ok

        Try
            Dim objUser_Temp As New eIR
            Dim objUser_Existing As New eIR
            Dim lsMasterRole As List(Of eIRRoles) = New List(Of eIRRoles)
            Dim lsMasterCompany As List(Of eIRCompany) = New List(Of eIRCompany)
            Dim lsdtEIRRoles As New List(Of dtEIRRoles)
            Dim lsdtEIRCompany As New List(Of dtEIRCompany)

            objUser_Temp = eIRManager.GetUser(rStrSystemCode, rStrUserID, GeneralManager.GetTemporaryTable, rObjMessage)
            objUser_Existing = eIRManager.GetUser(rStrSystemCode, rStrUserID, "", rObjMessage)
            lsMasterRole = eIRManager.GetRoleList(rStrSystemCode)

            For Each o As eIRRoles In lsMasterRole

                Dim dtAccessValue As New dtEIRRoles

                dtAccessValue.Id = o.Id
                dtAccessValue.Name = o.Name
                dtAccessValue.RoleDescription = o.RoleDescription

                dtAccessValue.Selected = False

                If Not (objUser_Temp.EmployeeAccess Is Nothing) Then
                    If Not (objUser_Temp.EmployeeAccess.AssignedRoles Is Nothing) Then
                        If (objUser_Temp.EmployeeAccess.AssignedRoles.Any(Function(x) x.Id = o.Id)) Then
                            dtAccessValue.Selected = True
                        End If
                    End If
                End If


                dtAccessValue.Existing = False

                If Not (objUser_Existing.EmployeeAccess Is Nothing) Then
                    If Not (objUser_Existing.EmployeeAccess.AssignedRoles Is Nothing) Then
                        If (objUser_Existing.EmployeeAccess.AssignedRoles.Any(Function(x) x.Id = o.Id)) Then
                            dtAccessValue.Existing = True
                        End If
                    End If
                End If


                lsdtEIRRoles.Add(dtAccessValue)
            Next

            lsMasterCompany = eIRManager.GetCompanyList(rStrSystemCode)

            For Each o As eIRCompany In lsMasterCompany

                Dim dtAccessValue As New dtEIRCompany

                dtAccessValue.Company_Name = o.Company_Name
                dtAccessValue.Company_Code = o.Company_Code

                dtAccessValue.Selected = False

                If Not (objUser_Temp.EmployeeAccess Is Nothing) Then
                    If Not (objUser_Temp.EmployeeAccess.AssignedCompanies Is Nothing) Then
                        If (objUser_Temp.EmployeeAccess.AssignedCompanies.Any(Function(x) x.Company_Code = o.Company_Code)) Then
                            dtAccessValue.Selected = True
                        End If
                    End If
                End If

                dtAccessValue.Existing = False

                If Not (objUser_Existing.EmployeeAccess Is Nothing) Then
                    If Not (objUser_Existing.EmployeeAccess.AssignedCompanies Is Nothing) Then
                        If (objUser_Existing.EmployeeAccess.AssignedCompanies.Any(Function(x) x.Company_Code = o.Company_Code)) Then
                            dtAccessValue.Existing = True
                        End If
                    End If
                End If




                lsdtEIRCompany.Add(dtAccessValue)
            Next


            Dim tb_AccessValue As New DataTable
            tb_AccessValue.Merge(ConvertToDataTable(lsdtEIRRoles))

            Dim tb_Company As New DataTable
            tb_Company.Merge(ConvertToDataTable(lsdtEIRCompany))

            dsRequest_HeadTemp.AssignedRole.Merge(tb_AccessValue)
            dsRequest_HeadTemp.AssignCompany.Merge(tb_Company)

        Catch ex As Exception

        End Try

        Return dsRequest_HeadTemp

    End Function

    Private Shared Function ConvertToDataTable(Of T)(list As IList(Of T)) As DataTable
        Dim entityType As Type = GetType(T)
        Dim table As New DataTable()
        Dim properties As PropertyDescriptorCollection = TypeDescriptor.GetProperties(entityType)
        For Each prop As PropertyDescriptor In properties
            table.Columns.Add(prop.Name, If(Nullable.GetUnderlyingType(prop.PropertyType), prop.PropertyType))
        Next
        For Each item As T In list
            Dim row As DataRow = table.NewRow()
            For Each prop As PropertyDescriptor In properties
                row(prop.Name) = If(prop.GetValue(item), DBNull.Value)
            Next
            table.Rows.Add(row)
        Next
        Return table
    End Function
#End Region

End Class
