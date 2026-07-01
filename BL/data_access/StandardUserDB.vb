Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Imports Microsoft.VisualBasic

Public Class StandardUserDB

#Region "Private Functions"

    Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "User_ID"
                Return "a.User_ID"
            Case "User_ID DESC"
                Return "a.User_ID Desc"
            Case "User_Name DESC"
                Return "a.User_Name Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "Email"
                Return "a.Email"
            Case "Email DESC"
                Return "a.Email Desc"
            Case Else 'User_Name
                Return "a.User_Name"
        End Select

    End Function

    Private Shared Function GetUserGroupTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Group_Code"
                Return "a.Group_Code"
            Case "Group_Code DESC"
                Return "a.Group_Code Desc"
            Case "Group_Desc DESC"
                Return "b.Description Desc"
            Case Else 'Group_Desc
                Return "b.Description"
        End Select

    End Function

    Private Shared Function GetUserSectionOwnerTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Section_ID"
                Return "a.Section_ID"
            Case "Section_ID DESC"
                Return "a.Section_ID Desc"
            Case "Section_Desc DESC"
                Return "b.Description Desc"
            Case Else 'Section_Desc
                Return "b.Description"
        End Select

    End Function

    Private Shared Function GetMasterUserGroupTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Code"
                Return "a.Code"
            Case "Code DESC"
                Return "a.Code Desc"
            Case "Description DESC"
                Return "a.Description Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "Sequence"
                Return "a.Sequence"
            Case "Sequence DESC"
                Return "a.Sequence Desc"
            Case Else 'Description
                Return "a.Description"
        End Select

    End Function

    Private Shared Function GetUsersByUserGroupTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "User_ID"
                Return "a.User_ID"
            Case "User_ID DESC"
                Return "a.User_ID Desc"
            Case "User_Name DESC"
                Return "b.User_Name Desc"
            Case Else 'Group_Desc
                Return "b.User_Name"
        End Select

    End Function

    Private Shared Function IsUAMSystem(ByVal rObjSystemAccess As SystemAccess) As Boolean
        If rObjSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") Or rObjSystemAccess.Conn_DatabaseName.Contains("UAM") Then
            Return True
        Else
            Return False
        End If
    End Function
#End Region

#Region "User Public Functions"

    Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As StandardUser
        Dim objOptionField As StandardUser = New StandardUser

        Dim blnLoginUserIDColumnExists As Boolean = True
        Dim blnEmailAuthenticationColumnExists As Boolean = True
        Dim blnCultureCodeColumnExists As Boolean = True

        objOptionField.Login_User_ID_Exists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Email_Authentication_Exists = CheckEmailAuthenticationColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Phone_No_Exists = CheckPhoneNoColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)

        Return objOptionField

    End Function
    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of StandardUser) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If
        lstEmployeeMaster = New List(Of Employee)

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        Dim objOptionalField As StandardUser
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage, objSystemAccess)

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.User_ID, a.User_Name, "
            ' If objSystemAccess.System_Description.Contains("Procurement") = True Then
            If objOptionalField.Phone_No_Exists Then
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.Email, a.Emp_ID, a.Phone_No, a.Effective_Date "
                Else
                    strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.Email, a.Emp_ID, a.Phone_No "
                End If
            Else
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.Email, a.Emp_ID, a.Effective_Date "
                Else
                    strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.Email, a.Emp_ID "
                End If
            End If

            strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
            If blnUAM Then strSQL = strSQL & "  and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.User_ID like @user_id) and "
            strSQL = strSQL & "       (a.User_Name like @user_name) and "
            strSQL = strSQL & "       (a.Company_Code = @company_code) and "
            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage, objSystemAccess)) Then
                strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
            End If
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & "  (a.Emp_ID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   )) and "
            End If
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & StandardUserDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", "%" & rStrUserID & "%")
            sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()


                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.System_Code = rStrSystemCode
                objStandardUser.Source_Table_Type = rStrSourceTableType
                objStandardUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objStandardUser.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objStandardUser.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objStandardUser.Email = ""
                Else
                    objStandardUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objStandardUser.Employee_ID = ""
                Else
                    objStandardUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objStandardUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objStandardUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If

                If objSystemAccess.System_Description.Contains("Procurement") = True Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone_No")).Equals(DBNull.Value)) Then
                        objStandardUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
                    End If
                End If
                lstStandardUser.Add(objStandardUser)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstStandardUser.Count - 1
                    objStandardUser = lstStandardUser(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objStandardUser.User_ID, rObjMessage)
                    'objStandardUser.Approval_Status = objApproval.Status
                    'objStandardUser.Approval_Status_Desc = objApproval.Status_Desc
                    'objStandardUser.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objStandardUser.Approver1_Remark = objStandardUser.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objStandardUser.Approver1_Remark = objStandardUser.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                Next
            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstStandardUser

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objOptionalField As StandardUser
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "
            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (DeploymentInstanceAccess = 'NORMAL') and "
            End If
            strSQL = strSQL & "       (User_ID = @user_id) "

            '------------------------------------------------------------------------------------------------



            strSQL = <string>

      SELECT a.Company_Code, a.User_ID,<%= IIf(objOptionalField.Login_User_ID_Exists = True, "a.Login_User_ID", "a.User_ID") %>  AS Login_User_ID, 
          a.Password, a.User_Name,
          a.Email, <%= IIf(objOptionalField.Email_Authentication_Exists = True, "a.Email_Authentication", "''") %>  AS Email_Authentication, 
          <%= IIf(objOptionalField.Phone_No_Exists = True, "a.Phone_No", "''") %>  AS Phone_No, 
          a.Status, a.Active_From, a.Active_Until, a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, a.Emp_ID
          <%= IIf(rStrSourceTableType = GeneralManager.GetTemporaryTable, ",a.Effective_Date ", "") %>
           FROM User_Head<%= rStrSourceTableType %> a
        WHERE @user_id IN (a.User_ID, a.Emp_ID)
          AND a.Company_Code = @company_code

      </string>.Value()

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = 'NORMAL') "
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.System_Code = rStrSystemCode
                objStandardUser.Source_Table_Type = rStrSourceTableType
                objStandardUser.System_Description = objSystemAccess.System_Description
                objStandardUser.System_CompanyName = objSystemAccess.System_CompanyName
                objStandardUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
                objStandardUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                objStandardUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Authentication")).Equals(DBNull.Value)) Then
                    objStandardUser.Email_Authentication = ""
                Else
                    objStandardUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objStandardUser.Employee_ID = ""
                Else
                    objStandardUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                objStandardUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_From = ""
                Else
                    objStandardUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_Until = ""
                Else
                    objStandardUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                objStandardUser.Section_ID = StandardUserManager.GetUserObjectProperty().Section_ID
                objStandardUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objStandardUser.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objStandardUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objStandardUser.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objStandardUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objStandardUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If

                'If objSystemAccess.System_Description.Contains("Procurement") = True Then
                '  If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone_No")).Equals(DBNull.Value)) Then
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Phone_No")).Equals(DBNull.Value)) Then
                    objStandardUser.Phone_No = ""
                Else
                    objStandardUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
                End If

                '  End If
                'End If
            End While
            sqlReader.Close()
            If objStandardUser IsNot Nothing Then ApprovalManager.FillApprovalStatus(objStandardUser, rStrSourceTableType, rObjMessage)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function

    Public Shared Function GetUserCreationLastUpdated(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user audit information.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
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
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   User_Head as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess ) "
            End If

            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = c.DeploymentInstanceAccess ) "
            End If

            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = 'NORMAL') "
            End If

            strSQL = strSQL & "       (a.User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser()
                objStandardUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objStandardUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objStandardUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objStandardUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objStandardUser.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objStandardUser.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function

    Public Shared Function GetUsersByUserGroup(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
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
            strSQL = strSQL & "select a.Group_Code, a.User_ID, b.User_Name as xUserName, b.Email  "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID and a.Company_Code = b.Company_Code "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
            End If

            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Group_Code = @group_code) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
            End If

            strSQL = strSQL & "       (convert(varchar,a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) "
            strSQL = strSQL & "Order  By " & StandardUserDB.GetUsersByUserGroupTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrUserGroupID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xUserName")).Equals(DBNull.Value)) Then
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                Else
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("xUserName"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objUser.Email = ""
                Else
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserGroups"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function


    Public Shared Function IsUserActive(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section checks if user is active                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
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
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   User_Head "
            strSQL = strSQL & "Where  (User_ID = @user_id) and "
            strSQL = strSQL & "       (Status = 'A') and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (DeploymentInstanceAccess = 'NORMAL') and "
            End If

            strSQL = strSQL & "       (convert(varchar,Active_From,112)  <= convert(varchar,GetDate(),112) or Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,Active_Until,112) >= convert(varchar,GetDate(),112) or Active_Until is null) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsUserActive"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function


    Public Shared Sub InsertUpdateUser(ByVal rObjStandardUser As StandardUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user record.                                     ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim conSQLLocked As SqlConnection
        Dim sqlCmdLocked As SqlCommand
        Dim sqlReaderLocked As SqlDataReader

        Dim strSQL As String = ""

        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""

        Dim objOptionalField As StandardUser
        objOptionalField = GetOptionalFieldStatus(rObjStandardUser.System_Code, rObjMessage)


        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rStrConnString, rObjMessage)
        rObjStandardUser.System_Description = objSystemAccess.System_Description
        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        conSQLLocked = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQLLocked.Open()
        Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

        Try

            '--------------------------------------------------------------------------------------------------
            '--- Begin Generate New ID
            '--------------------------------------------------------------------------------------------------

            If (GeneralManager.GetIsAutoNumberUserHeadConfig And rObjStandardUser.Action = "INSERT") Then

                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberUserHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberUserHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)

                If trnSQLLocked Is Nothing Then
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
                Else
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
                End If

                While sqlReaderLocked.Read()
                    strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
                    lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
                    strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
                    strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
                End While
                sqlReaderLocked.Close()

                rObjStandardUser.User_ID = StandardUserManager.GetAutoUserID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

            End If

            '--------------------------------------------------------------------------------------------------
            '--- End Generate New ID
            '--------------------------------------------------------------------------------------------------

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update



            If (rObjStandardUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_Head" & rObjStandardUser.Source_Table_Type & " ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                If objOptionalField.Login_User_ID_Exists = True Then
                    strSQL = strSQL & " Login_User_ID,"
                End If
                strSQL = strSQL & "  User_Name, "
                strSQL = strSQL & "  Password, "
                strSQL = strSQL & "  Email, "
                If objOptionalField.Email_Authentication_Exists = True Then
                    strSQL = strSQL & " Email_Authentication,"
                End If
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Status, "
                If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "   Effective_Date, "
                End If
                'If objSystemAccess.System_Description.Contains("Procurement") = True Then
                If objOptionalField.Phone_No_Exists = True Then
                    strSQL = strSQL & "   Phone_No, "
                End If

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " DeploymentInstanceAccess, "
                End If

                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                If objOptionalField.Login_User_ID_Exists = True Then
                    strSQL = strSQL & " @login_user_id,"
                End If
                strSQL = strSQL & "  @user_name, "
                strSQL = strSQL & "  @password, "
                strSQL = strSQL & "  @email, "
                If objOptionalField.Email_Authentication_Exists = True Then
                    strSQL = strSQL & " @email_authentication,"
                End If
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @status, "
                If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "   @Effective_Date,"
                End If
                'If objSystemAccess.System_Description.Contains("Procurement") = True Then
                If objOptionalField.Phone_No_Exists = True Then
                    strSQL = strSQL & "   @phone_no, "
                End If

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " 'NORMAL', "
                End If

                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_Head" & rObjStandardUser.Source_Table_Type & " "
                strSQL = strSQL & "Set    User_Name        = @user_name, "
                If objOptionalField.Login_User_ID_Exists = True Then
                    strSQL = strSQL & " Login_User_ID         = @login_user_id, "
                End If
                strSQL = strSQL & "       Email            = @email, "
                If objOptionalField.Email_Authentication_Exists = True Then
                    strSQL = strSQL & "   Email_Authentication     = @email_authentication,"
                End If
                strSQL = strSQL & "       Emp_ID           = @emp_id, "
                strSQL = strSQL & "       Status           = @status, "
                If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
                End If
                'If objSystemAccess.System_Description.Contains("Procurement") = True Then
                If objOptionalField.Phone_No_Exists = True Then
                    strSQL = strSQL & "       Phone_No = @phone_no, "
                End If

                strSQL = strSQL & "       Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " DeploymentInstanceAccess = 'NORMAL' and "
                End If

                strSQL = strSQL & "       User_ID          = @user_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@login_user_id", IIf(rObjStandardUser.User_Login_ID = "", rObjStandardUser.User_ID, rObjStandardUser.User_Login_ID))
            sqlCmd.Parameters.AddWithValue("@user_name", rObjStandardUser.User_Name)
            sqlCmd.Parameters.AddWithValue("@password", rObjStandardUser.Password)
            sqlCmd.Parameters.AddWithValue("@email", rObjStandardUser.Email)
            sqlCmd.Parameters.AddWithValue("@email_authentication", rObjStandardUser.Email_Authentication)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjStandardUser.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@phone_no", rObjStandardUser.Phone_No)
            sqlCmd.Parameters.AddWithValue("@status", rObjStandardUser.Status)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjStandardUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjStandardUser.Active_From)))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjStandardUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjStandardUser.Active_Until)))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjStandardUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@creation_date", rObjStandardUser.Creation_Date)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time))

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

            If (GeneralManager.GetIsAutoNumberUserHeadConfig And rObjStandardUser.Action = "INSERT") Then
                trnSQLLocked.Commit()
            End If

            BaseUserManager.InsertUpdateApplicationUser(rObjStandardUser)

        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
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
            trnSQLLocked.Rollback()
            rObjMessage.MsgCode = "InsertingUpdatingUser"
            rObjMessage.MsgType = "E"
            Throw
        Finally
            trnSQLLocked.Dispose()
            conSQLLocked.Close()
            conSQLLocked.Dispose()
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

        rObjMessage.ReturnKey = rObjStandardUser.User_ID

    End Sub

    Public Shared Sub DeleteUser(ByVal rObjStandardUser As StandardUser, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objOptionalField As StandardUser
        objOptionalField = GetOptionalFieldStatus(rObjStandardUser.System_Code, rObjMessage)


        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                '------------------------------------------------------------------------------------------------
                '--- Delete from temporary table
                '------------------------------------------------------------------------------------------------
                '------------------------------------------------------------------------------------------------
                '--- Delete User Section Owner
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From User_SectionOwner" & rObjStandardUser.Source_Table_Type & " "
                strSQL = strSQL & "Where  Company_Code = @company_code and "
                strSQL = strSQL & "       User_ID      = @user_id "
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                sqlCmd.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                '--- Delete User Access Control
                '------------------------------------------------------------------------------------------------
                'strSQL = ""
                'strSQL = strSQL & "Delete From User_AccessControl" & rObjStandardUser.Source_Table_Type & " "
                'strSQL = strSQL & "Where  Company_Code   = @company_code and "
                'strSQL = strSQL & "       UserGroup_ID   = @user_id and "
                'strSQL = strSQL & "       UserGroup_Type = 'U' "
                ''------------------------------------------------------------------------------------------------
                'sqlCmd.CommandText = strSQL
                'sqlCmd.Parameters.Clear()
                'sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                'sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                'sqlCmd.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                '--- Delete User Group
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From User_Group" & rObjStandardUser.Source_Table_Type & " "
                strSQL = strSQL & "Where  Company_Code = @company_code and "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Group" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " DeploymentInstanceAccess = 'NORMAL' and "
                End If

                strSQL = strSQL & "       User_ID      = @user_id "
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                sqlCmd.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                '--- Delete User Head
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From User_Head" & rObjStandardUser.Source_Table_Type & " "
                strSQL = strSQL & "Where  Company_Code = @company_code and "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " (DeploymentInstanceAccess = 'NORMAL') and "
                End If

                strSQL = strSQL & "       User_ID      = @user_id "
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                sqlCmd.ExecuteNonQuery()

            Else

                '------------------------------------------------------------------------------------------------
                '--- delete from Actual Table (Insert to Temp Table with inactive status)
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = "if exists(select top 1 1 from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id) "
                strSQL = strSQL & "Delete from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id "
                strSQL = strSQL & "Insert Into User_Head" & GeneralManager.GetTemporaryTable & " ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                If objOptionalField.Login_User_ID_Exists = True Then
                    strSQL = strSQL & " Login_User_ID,"
                End If
                strSQL = strSQL & "  User_Name, "
                strSQL = strSQL & "  Password, "
                strSQL = strSQL & "  Email, "
                If objOptionalField.Email_Authentication_Exists = True Then
                    strSQL = strSQL & " Email_Authentication,"
                End If
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                'If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "   Effective_Date, "
                'End If
                If objOptionalField.Phone_No_Exists = True Then
                    ' If objSystemAccess.System_Description.Contains("Procurement") = True Then
                    strSQL = strSQL & "   Phone_No, "
                End If

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head" & GeneralManager.GetTemporaryTable, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " DeploymentInstanceAccess, "
                End If


                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                If objOptionalField.Login_User_ID_Exists = True Then
                    strSQL = strSQL & " @login_user_id,"
                End If
                strSQL = strSQL & "  @user_name, "
                strSQL = strSQL & "  @password, "
                strSQL = strSQL & "  @email, "
                If objOptionalField.Email_Authentication_Exists = True Then
                    strSQL = strSQL & " @email_authentication,"
                End If
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                'If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "   @Effective_Date,"
                'End If
                'If objSystemAccess.System_Description.Contains("Procurement") = True Then
                If objOptionalField.Phone_No_Exists = True Then
                    strSQL = strSQL & "   @phone_no, "
                End If

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head" & GeneralManager.GetTemporaryTable, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " 'NORMAL', "
                End If

                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@login_user_id", rObjStandardUser.User_Login_ID)

                sqlCmd.Parameters.AddWithValue("@user_name", rObjStandardUser.User_Name)
                sqlCmd.Parameters.AddWithValue("@password", rObjStandardUser.Password)
                sqlCmd.Parameters.AddWithValue("@email", rObjStandardUser.Email)
                sqlCmd.Parameters.AddWithValue("@email_authentication", rObjStandardUser.Email_Authentication)

                sqlCmd.Parameters.AddWithValue("@emp_id", rObjStandardUser.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@status", rObjStandardUser.Status)
                sqlCmd.Parameters.AddWithValue("@phone_no", rObjStandardUser.Phone_No)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjStandardUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjStandardUser.Active_From)))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjStandardUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjStandardUser.Active_Until)))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjStandardUser.Created_By)
                sqlCmd.Parameters.AddWithValue("@creation_date", rObjStandardUser.Creation_Date)
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
                sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time))
                sqlCmd.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                '-----Delete User Group Temp table
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = "if exists(select top 1 1 from User_Group" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id) "
                strSQL = strSQL & "Delete from User_Group" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id "
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                sqlCmd.ExecuteNonQuery()

            End If

            trnSQL.Commit()

            If rObjStandardUser.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


                Dim lstGroupStandardUser As List(Of StandardUser) = New List(Of StandardUser)
                Dim objGroupStandardUser As StandardUser = Nothing
                Dim objGroupInsert As StandardUser = Nothing
                lstGroupStandardUser = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, rObjStandardUser.Source_Table_Type, rObjStandardUser.User_ID, rObjMessage, "")
                For Each objGroupStandardUser In lstGroupStandardUser
                    objGroupStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                    'rObjMessage = IFUNDManager.InsertUserGroupLinkComp(objCompany)
                    StandardUserDB.InsertUpdateUserGroup(objGroupStandardUser, rObjMessage)
                    objGroupInsert = StandardUserManager.GetUserGroup(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objGroupStandardUser.Group_Code, rObjMessage)
                    objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objGroupInsert.Action = "INSERT"
                    StandardUserDB.InsertUpdateUserGroup(objGroupInsert, rObjMessage)
                Next

                Dim lstSectionStandardUser As List(Of StandardUser) = New List(Of StandardUser)
                Dim objSectionStandardUser As StandardUser = Nothing
                Dim objSectionInsert As StandardUser = Nothing
                lstSectionStandardUser = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, rObjMessage, "")
                For Each objSectionStandardUser In lstSectionStandardUser
                    objSectionInsert = StandardUserManager.GetUserSectionOwner(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objSectionStandardUser.Section_ID, rObjMessage)
                    objSectionInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objSectionInsert.Action = "INSERT"
                    StandardUserDB.InsertUpdateUserSectionOwner(objSectionInsert, rObjMessage)
                Next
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

    Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user password.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update User_Head" & rObjUser.Source_Table_Type & " "
            strSQL = strSQL & "Set     "
            If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
            End If
            strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date = getdate() "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "

            If (CheckOptionalColumnExists(rObjUser.System_Code, "User_Head" & rObjUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       emp_id          = @emp_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdateEffectiveDate"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateUserPassword(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user password.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rBlnSendEmail = False Then
                strSQL = ""
                strSQL = strSQL & "Update User_Head "
                strSQL = strSQL & "Set    Password         = @password "
                strSQL = strSQL & "Where  User_ID          = @user_id "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " and (DeploymentInstanceAccess = 'NORMAL')"
                End If

            Else
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_Head "
                strSQL = strSQL & "Set    Password         = @password, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  User_ID          = @user_id "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " and (DeploymentInstanceAccess = 'NORMAL')"
                End If
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@password", rObjStandardUser.Password)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingUserPassword"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateUserStatus(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user password.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update User_Head "
            strSQL = strSQL & "Set    Status          = @status, "
            strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date = getdate() "
            strSQL = strSQL & "Where  User_ID          = @user_id "

            If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (DeploymentInstanceAccess = 'NORMAL')"
            End If

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@status", rObjStandardUser.Status)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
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
        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            If lstEmployee.Count > 0 Then
                For i = 0 To lstEmployee.Count - 1
                    If strEmployeeChecking = "" Then
                        strEmployeeChecking = "Where Emp_ID in ( "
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
            strSQL = strSQL & "Select User_Name + '(' + Emp_ID + ')' as Description, User_ID as Code "
            strSQL = strSQL & "From   User_Head as a "
            strSQL = strSQL & strEmployeeChecking & " "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                If (String.IsNullOrEmpty(strEmployeeChecking)) Then
                    strSQL = strSQL & " where   (a.DeploymentInstanceAccess = 'NORMAL') "
                Else
                    strSQL = strSQL & " and (a.DeploymentInstanceAccess = 'NORMAL') "
                End If

            End If

            strSQL = strSQL & "Order  By " & StandardUserDB.GetUserTableSortBy("") & " "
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

        Return dtsThis

    End Function


    Public Shared Function CheckLoginUserIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckLoginUserIDColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Head' AND COLUMN_NAME = 'Login_User_ID'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckLoginUserIDColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckLoginUserIDColumnExists

    End Function

    Public Shared Function CheckEmailAuthenticationColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckEmailAuthenticationColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Head' AND COLUMN_NAME = 'Email_Authentication'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckEmailAuthenticationColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckEmailAuthenticationColumnExists

    End Function


    Public Shared Function CheckPhoneNoColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckPhoneNoColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Head' AND COLUMN_NAME = 'Phone_No'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckPhoneNoColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckPhoneNoColumnExists

    End Function

    Public Shared Function CheckOptionalColumnExists(ByVal rStrSystemCode As String, ByVal rStrTableName As String, ByVal rStrColumnName As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckOptionalColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @table_name AND COLUMN_NAME = @column_name

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@table_name", rStrTableName)
            sqlCmd.Parameters.AddWithValue("@column_name", rStrColumnName)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckOptionalColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckOptionalColumnExists

    End Function


#End Region

#Region "User Group Public Functions"

    Public Shared Function GetUserGroups(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.User_ID, a.Group_Code, b.Description as xGroupDesc, a.Active_From, a.Active_Until,  b.Description_Local as Remark "
            strSQL = strSQL & "From   User_Group" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join Master_UserGroup as b on a.Group_Code = b.Code and a.Company_Code = b.Company_Code "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
            End If

            strSQL = strSQL & "Where  (a.Company_Code =  @company_code) And "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " a.DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       (a.User_ID      =  @user_id) "
            strSQL = strSQL & "Order  By " & StandardUserDB.GetUserGroupTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            'sqlCmd.Parameters.AddWithValue("@inactive_status", GeneralManager.GetStatusInactive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.System_Code = rStrSystemCode
                objStandardUser.Source_Table_Type = rStrSourceTableType
                objStandardUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                objStandardUser.Group_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("xGroupDesc")).Equals(DBNull.Value)) Then
                    objStandardUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                Else
                    objStandardUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xGroupDesc"))
                End If
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objStandardUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objStandardUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)

                lstStandardUser.Add(objStandardUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserGroups"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstStandardUser

    End Function

    Public Shared Function GetUserGroup(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user group record.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as xGroupDesc,  b.Description_Local as Remark "
            strSQL = strSQL & "From   User_Group" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join Master_UserGroup as b on a.Group_Code = b.Code and a.Company_Code = b.Company_Code "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
            End If



            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group" & rStrSourceTableType, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " a.DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       (a.Group_Code   = @group_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrGroupCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.System_Code = rStrSystemCode
                objStandardUser.Source_Table_Type = rStrSourceTableType
                objStandardUser.System_Description = objSystemAccess.System_Description
                objStandardUser.System_CompanyName = objSystemAccess.System_CompanyName
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                objStandardUser.Section_ID = StandardUserManager.GetUserObjectProperty().Section_ID
                objStandardUser.Group_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("xGroupDesc")).Equals(DBNull.Value)) Then
                    objStandardUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                Else
                    objStandardUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xGroupDesc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_From = ""
                Else
                    objStandardUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_Until = ""
                Else
                    objStandardUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objStandardUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objStandardUser.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objStandardUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objStandardUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function

    Public Shared Function GetUserGroupCreationLastUpdated(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user group audit information.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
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
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
            End If

            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
            End If

            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Group_Code   = @group_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrGroupCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser()
                objStandardUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objStandardUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objStandardUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objStandardUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objStandardUser.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objStandardUser.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserGroupCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function

    Public Shared Sub InsertUpdateUserGroup(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "")

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user group record.                               ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strUserProvider As String = ""
        Dim objSystemAccess As SystemAccess
        Dim sqlReader As SqlDataReader
        Dim strConnString As String = rStrConnString
        If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, strConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If (rObjStandardUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_Group" & rObjStandardUser.Source_Table_Type & " ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                strSQL = strSQL & "  Group_Code, "
                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                strSQL = strSQL & "  Created_By, "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Group" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  DeploymentInstanceAccess, "
                End If

                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @group_code, "
                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                strSQL = strSQL & "  @created_by, "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Group" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  'NORMAL', "
                End If

                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_Group" & rObjStandardUser.Source_Table_Type & " "
                strSQL = strSQL & "Set    Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       User_ID          = @user_id and "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Group" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  DeploymentInstanceAccess = 'NORMAL' and "
                End If

                strSQL = strSQL & "       Group_Code       = @group_code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@group_code", rObjStandardUser.Group_Code)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjStandardUser.Active_From = "", DBNull.Value, rObjStandardUser.Active_From))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjStandardUser.Active_Until = "", DBNull.Value, rObjStandardUser.Active_Until))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjStandardUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@creation_date", rObjStandardUser.Creation_Date)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()



            If GeneralManager.CheckColumnExists(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password), "User_ItemProvider", "ItemProvider_Code") Then


                strSQL = ""
                strSQL &= "DELETE FROM User_ItemProvider "
                strSQL &= "WHERE Company_Code = @company_code AND User_ID = @user_id"

                sqlCmd.CommandText = strSQL
                'ex = {"Invalid object name 'User_ItemProvider'."}
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                sqlCmd.ExecuteNonQuery()

                Dim groupCodes As New List(Of String)

                strSQL = ""
                strSQL &= "SELECT Group_Code FROM User_Group "
                strSQL &= "WHERE Company_Code = @company_code AND User_ID = @user_id"

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)

                sqlReader = sqlCmd.ExecuteReader()

                While sqlReader.Read()
                    groupCodes.Add(sqlReader("Group_Code").ToString())
                End While
                sqlReader.Close()

                For Each groupCode As String In groupCodes
                    Select Case groupCode
                        Case GeneralManager.GetGroupItemProviderIT
                            strUserProvider = GeneralManager.GetItemProviderITCode
                        Case GeneralManager.GetGroupItemProviderHR
                            strUserProvider = GeneralManager.GetItemProviderHRCode
                        Case GeneralManager.GetGroupItemProviderCS
                            strUserProvider = GeneralManager.GetItemProviderCorporateSecretaryCode
                        Case Else
                            strUserProvider = ""
                    End Select

                    If rObjStandardUser.Source_Table_Type = "" AndAlso strUserProvider <> "" Then
                        strSQL = ""
                        strSQL &= "IF NOT EXISTS ("
                        strSQL &= "  SELECT 1 FROM User_ItemProvider "
                        strSQL &= "  WHERE Company_Code = @company_code "
                        strSQL &= "    AND User_ID = @user_id "
                        strSQL &= "    AND ItemProvider_Code = @itemprovider_code"
                        strSQL &= ") "
                        strSQL &= "BEGIN "
                        strSQL &= "  INSERT INTO User_ItemProvider ("
                        strSQL &= "    Company_Code, User_ID, ItemProvider_Code, "
                        strSQL &= "    Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date"
                        strSQL &= "  ) VALUES ("
                        strSQL &= "    @company_code, @user_id, @itemprovider_code, "
                        strSQL &= "    @created_by, GETDATE(), @lastupdated_by, GETDATE()"
                        strSQL &= "  ) "
                        strSQL &= "END "

                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                        sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                        sqlCmd.Parameters.AddWithValue("@itemprovider_code", strUserProvider)
                        sqlCmd.Parameters.AddWithValue("@created_by", rObjStandardUser.Created_By)
                        sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)

                        sqlCmd.ExecuteNonQuery()
                    End If
                Next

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

    End Sub

    Public Shared Sub DeleteUserGroup(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "")

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user group record.                                       ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strUserProvider As String = ""
        Dim objSystemAccess As SystemAccess
        Dim strConnString As String = rStrConnString
        If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, strConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rObjStandardUser.Source_Table_Type = "" And (rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProvider Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderIT Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderHR Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderCS) Then
                '------------------------------------------------------------------------------------------------
                '--- Delete User Item Provider
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From User_ItemProvider "
                strSQL = strSQL & "Where  Company_Code = @company_code and "
                strSQL = strSQL & "       User_ID      = @user_id "
                If rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderIT Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderHR Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                    strSQL = strSQL & "  and ItemProvider_Code = @itemprovider_code "
                End If
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
                If rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderIT Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderHR Or rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                    If rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderIT Then
                        strUserProvider = GeneralManager.GetItemProviderITCode
                    ElseIf rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderHR Then
                        strUserProvider = GeneralManager.GetItemProviderHRCode
                    ElseIf rObjStandardUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                        strUserProvider = GeneralManager.GetItemProviderCorporateSecretaryCode
                    End If
                    sqlCmd.Parameters.AddWithValue("@itemprovider_code", strUserProvider)
                End If
                sqlCmd.ExecuteNonQuery()

            End If


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_Group" & rObjStandardUser.Source_Table_Type & " "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id and "

            If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_Group" & rObjStandardUser.Source_Table_Type, "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & "  DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       Group_Code   = @group_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@group_code", rObjStandardUser.Group_Code)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingUserGroup"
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

#Region "User Section Owner Public Functions"

    Public Shared Function GetCurrentUserSectionOwners(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds current user and section owner records.                    ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Section_ID, b.Description as xSectionDesc "
            strSQL = strSQL & "From   User_SectionOwner" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_AccessControlSection as b on a.Section_ID = b.Code and a.Company_Code = b.Company_Code "
            If blnUAM Then strSQL = strSQL & "  and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingCurrentUserSectionOwners"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetUserSectionOwners(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and section owner records.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.User_ID, a.Section_ID, b.Description as xSectionDesc "
            strSQL = strSQL & "From   User_SectionOwner" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_AccessControlSection as b on a.Section_ID = b.Code and a.Company_Code = b.Company_Code "
            If blnUAM Then strSQL = strSQL & " and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID = @user_id) "
            strSQL = strSQL & "Order  By " & StandardUserDB.GetUserSectionOwnerTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.Section_ID = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                objStandardUser.System_Code = rStrSystemCode
                objStandardUser.Source_Table_Type = rStrSourceTableType
                If (sqlReader.GetValue(sqlReader.GetOrdinal("xSectionDesc")).Equals(DBNull.Value)) Then
                    objStandardUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                Else
                    objStandardUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xSectionDesc"))
                End If

                lstStandardUser.Add(objStandardUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserSectionOwners"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstStandardUser

    End Function

    Public Shared Function GetUserSectionOwner(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user section owner record.                                 ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as xSectionDesc "
            strSQL = strSQL & "From   User_SectionOwner" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_AccessControlSection as b on a.Section_ID = b.Code and a.Company_Code = b.Company_Code "
            If blnUAM Then strSQL = strSQL & "  and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Section_ID    = @section_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@section_id", rStrSectionID)
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objStandardUser.Source_Table_Type = rStrSourceTableType
                objStandardUser.System_Code = rStrSystemCode
                objStandardUser.System_Description = objSystemAccess.System_Description
                objStandardUser.System_CompanyName = objSystemAccess.System_CompanyName
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.MSection_ID = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                objStandardUser.Section_ID = StandardUserManager.GetUserObjectProperty().Section_ID

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xSectionDesc")).Equals(DBNull.Value)) Then
                    objStandardUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                Else
                    objStandardUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xSectionDesc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_From = ""
                Else
                    objStandardUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_Until = ""
                Else
                    objStandardUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserSectionOwner"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function

    Public Shared Function GetUserSectionOwnerCreationLastUpdated(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user section owner audit information.                      ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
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
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   User_SectionOwner as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Section_ID    = @section_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@section_id", rStrSectionID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser()
                objStandardUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objStandardUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objStandardUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objStandardUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objStandardUser.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objStandardUser.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserSectionOwnerCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objStandardUser

    End Function

    Public Shared Sub InsertUpdateUserSectionOwner(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user section owner record.                       ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If (rObjStandardUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_SectionOwner" & rObjStandardUser.Source_Table_Type & " ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                strSQL = strSQL & "  Section_ID, "
                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @section_id, "
                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_SectionOwner" & rObjStandardUser.Source_Table_Type & " "
                strSQL = strSQL & "Set    Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       User_ID          = @user_id and "
                strSQL = strSQL & "       Section_ID        = @section_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@section_id", rObjStandardUser.MSection_ID)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjStandardUser.Active_From = "", DBNull.Value, rObjStandardUser.Active_From))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjStandardUser.Active_Until = "", DBNull.Value, rObjStandardUser.Active_Until))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjStandardUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@creation_date", rObjStandardUser.Creation_Date)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUserSectionOwner"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingUserSectionOwner"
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

    Public Shared Sub DeleteUserSectionOwner(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user section owner record.                               ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_SectionOwner" & rObjStandardUser.Source_Table_Type & " "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id and "
            strSQL = strSQL & "       Section_ID   = @section_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjStandardUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@section_id", rObjStandardUser.MSection_ID)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingUserSectionOwner"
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

#Region "Access Control Public Functions"

    Public Shared Function GetAccessControlUser(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrObjectID As String, ByVal rStrAccessValue As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user access control information.                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnReturn As Boolean = False

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Count(*) as xCount "
            strSQL = strSQL & "From   User_AccessControl "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Object_ID      = @object_id) and "
            strSQL = strSQL & "       (UserGroup_ID   = @usergroup_id) and "
            strSQL = strSQL & "       (UserGroup_Type = 'U') and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       (Access_Value   = @access_value) and "
            strSQL = strSQL & "       (convert(varchar,Active_From,112)  <= convert(varchar,GetDate(),112) or Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,Active_Until,112) >= convert(varchar,GetDate(),112) or Active_Until is null) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@object_id", rStrObjectID)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
            sqlCmd.Parameters.AddWithValue("@access_value", rStrAccessValue)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                If (sqlReader.GetInt32(sqlReader.GetOrdinal("xCount")) = 0) Then
                    blnReturn = False
                Else
                    blnReturn = True
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            Return blnReturn
            rObjMessage.MsgCode = "GettingAccessControlUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnReturn

    End Function

    Public Shared Function GetAccessControlGroup(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrObjectID As String, ByVal rStrAccessValue As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds group access control information.                          ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnReturn As Boolean = False

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Count(*) as xCount "
            strSQL = strSQL & "From   User_Group as a, User_AccessControl as b "
            strSQL = strSQL & "Where  (a.User_ID        = @usergroup_id) and "
            strSQL = strSQL & "       (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (convert(varchar, a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar, a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) and "
            strSQL = strSQL & "       (a.Company_Code   = b.Company_Code) and "
            strSQL = strSQL & "       (a.Group_Code     = b.UserGroup_ID) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "User_Group", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & "  a.DeploymentInstanceAccess = b.DeploymentInstanceAccess and "
                strSQL = strSQL & "  a.DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       (b.UserGroup_Type = 'G') and "
            strSQL = strSQL & "       (convert(varchar, b.Active_From,112)  <= convert(varchar,GetDate(),112) or b.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar, b.Active_Until,112) >= convert(varchar,GetDate(),112) or b.Active_Until is null) and "
            strSQL = strSQL & "       (b.Object_ID      = @object_id) and "
            strSQL = strSQL & "       (b.Access_Value   = @access_value) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@object_id", rStrObjectID)
            sqlCmd.Parameters.AddWithValue("@access_value", rStrAccessValue)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                If (sqlReader.GetInt32(sqlReader.GetOrdinal("xCount")) = 0) Then
                    blnReturn = False
                Else
                    blnReturn = True
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            Return blnReturn
            rObjMessage.MsgCode = "GettingAccessControlGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnReturn

    End Function

    Public Shared Function GetAccessControls(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String,
                                             ByVal rStrObjectDesc As String,
                                             ByVal rStrUserGroupType As String,
                                             ByVal rStrUserGroupID As String,
                                             ByVal rStrUserGroupName As String,
                                             ByVal rStrAccessValue As String,
                                             ByRef rObjMessage As MessageObject,
                                             ByVal rStrSort As String) As List(Of StandardUser)
        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user/group access level records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            Select Case rStrUserGroupType
                Case "U"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.User_Name As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join User_Head b                         on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.User_ID "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess)  "
                    End If

                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If

                    strSQL = strSQL & "       (b.User_Name      like @usergroup_name) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case "G"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.description As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join Master_UserGroup b                  on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.Code "


                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
                    End If

                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & "  (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If

                    strSQL = strSQL & "       (b.description    like @usergroup_name) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case ""
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.User_Name As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join User_Head b                         on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.User_ID "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
                    End If

                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If

                    strSQL = strSQL & "       (b.User_Name      like @usergroup_name) "
                    strSQL = strSQL & "Union "
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.description As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join Master_UserGroup b                  on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.Code "


                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " and (a.DeploymentInstanceAccess = b.DeploymentInstanceAccess) "
                    End If


                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code"
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code"
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "


                    If (CheckOptionalColumnExists(rStrSystemCode, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If

                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "
                    strSQL = strSQL & "       (b.description    like @usergroup_name) "
                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
            End Select

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", IIf(rStrUserGroupType = "", DBNull.Value, rStrUserGroupType))
            sqlCmd.Parameters.AddWithValue("@access_value", IIf(rStrAccessValue = "", DBNull.Value, rStrAccessValue))
            sqlCmd.Parameters.AddWithValue("@object_desc", "%" & rStrObjectDesc & "%")
            sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & rStrUserGroupID & "%")
            sqlCmd.Parameters.AddWithValue("@usergroup_name", "%" & rStrUserGroupName & "%")
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser()
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.UserGroup_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID")) 'Refers to User ID or Group ID
                objStandardUser.UserGroup_Type = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
                objStandardUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Object_ID"))
                objStandardUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroup_Type_Desc")).Equals(DBNull.Value)) Then
                    objStandardUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
                Else
                    objStandardUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type_Desc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Object_Desc")).Equals(DBNull.Value)) Then
                    objStandardUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Object_ID"))
                Else
                    objStandardUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Object_Desc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroup_Name")).Equals(DBNull.Value)) Then
                    objStandardUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID"))
                Else
                    objStandardUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value_Desc")).Equals(DBNull.Value)) Then
                    objStandardUser.Access_Value_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
                Else
                    objStandardUser.Access_Value_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value_Desc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_From = ""
                Else
                    objStandardUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objStandardUser.Active_Until = ""
                Else
                    objStandardUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                End If
                lstStandardUser.Add(objStandardUser)
            End While

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingAccessControls"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstStandardUser

    End Function

    Public Shared Function GetUserOrGroup(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserGroupType As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user / group records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            Select Case rStrUserGroupType
                Case "U"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code,  "
                    strSQL = strSQL & "       a.User_ID as UserGroup_ID, "
                    strSQL = strSQL & "       a.User_Name as UserGroup_Name, "
                    strSQL = strSQL & "       a.Status,"
                    strSQL = strSQL & "       b.Description as Status_Desc, "
                    strSQL = strSQL & "       'U' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c WHERE c.Company_Code = a.Company_Code AND c.Code = 'U' and c.Culture_Code = @culture_code) as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   User_Head as a "
                    strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a.Company_Code   =    @company_code)     and "
                    strSQL = strSQL & "       (a.User_ID        like @usergroup_id)     and "
                    strSQL = strSQL & "       (a.User_Name      like @usergroup_name)   and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If

                    strSQL = strSQL & "       (a.Status = @status or @status is null) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case "G"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code,  "
                    strSQL = strSQL & "       a.Code as UserGroup_ID, "
                    strSQL = strSQL & "       a.Description as UserGroup_Name, "
                    strSQL = strSQL & "       a.Status,"
                    strSQL = strSQL & "       b.Description as Status_Desc,  "
                    strSQL = strSQL & "       'G' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c WHERE c.Company_Code = a.Company_Code AND c.Code = 'G' and c.Culture_Code = @culture_code ) as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   Master_UserGroup as a "
                    strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a.Company_Code =    @company_code)     and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If


                    strSQL = strSQL & "       (a.Code         like @usergroup_id)     and "
                    strSQL = strSQL & "       (a.Description  like @usergroup_name)   and "
                    strSQL = strSQL & "       (a.Status = @status or @status is null) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case ""
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code,  "
                    strSQL = strSQL & "       a.User_ID as UserGroup_ID, "
                    strSQL = strSQL & "       a.User_Name as UserGroup_Name, "
                    strSQL = strSQL & "       a.Status,"
                    strSQL = strSQL & "       b.Description as Status_Desc, "
                    strSQL = strSQL & "       'U' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c WHERE c.Company_Code = a.Company_Code AND c.Code = 'U' and c.Culture_Code = @culture_code ) as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   User_Head as a "
                    strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a.Company_Code   =    @company_code)     and "
                    strSQL = strSQL & "       (a.User_ID        like @usergroup_id)     and "
                    strSQL = strSQL & "       (a.User_Name      like @usergroup_name)   and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "User_Head", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
                    End If
                    strSQL = strSQL & "       (a.Status = @status or @status is null) "
                    strSQL = strSQL & "UNION ALL "
                    strSQL = strSQL & "Select a1.Company_Code,  "
                    strSQL = strSQL & "       a1.Code as UserGroup_ID, "
                    strSQL = strSQL & "       a1.Description as UserGroup_Name, "
                    strSQL = strSQL & "       a1.Status,"
                    strSQL = strSQL & "       b1.Description as Status_Desc,  "
                    strSQL = strSQL & "       'G' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c1 WHERE c1.Company_Code = a1.Company_Code AND c1.Code = 'G' and c.Culture_Code = @culture_code ) as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   Master_UserGroup as a1 "
                    strSQL = strSQL & "         Left Join SYS_MasterStatus as b1 on a1.Status = b1.Code and a1.Company_Code = b1.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a1.Company_Code =    @company_code)     and "

                    If (CheckOptionalColumnExists(rStrSystemCode, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                        strSQL = strSQL & " (a1.DeploymentInstanceAccess = 'NORMAL') and "
                    End If

                    strSQL = strSQL & "       (a1.Code         like @usergroup_id)     and "
                    strSQL = strSQL & "       (a1.Description  like @usergroup_name)   and "
                    strSQL = strSQL & "       (a1.Status = @status or @status is null) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
                    '------------------------------------------------------------------------------------------------
            End Select

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & rStrUserGroupID & "%")
            sqlCmd.Parameters.AddWithValue("@usergroup_name", "%" & rStrUserGroupName & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objStandardUser = New StandardUser()
                objStandardUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objStandardUser.UserGroup_Type = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
                objStandardUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type_Desc"))
                objStandardUser.UserGroup_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID"))
                objStandardUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Name"))
                objStandardUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objStandardUser.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objStandardUser.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                lstStandardUser.Add(objStandardUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserOrGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstStandardUser

    End Function

    Public Shared Function IsAccessControlExist(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject) As Integer
        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether Access Control already exists                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Count(*) "
            strSQL = strSQL & "From   User_AccessControl "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "
            strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "

            If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (DeploymentInstanceAccess = 'NORMAL') and "
            End If

            strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
            strSQL = strSQL & "       Object_ID        = @object_id and "
            strSQL = strSQL & "       Access_Value     = @access_value "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjStandardUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjStandardUser.UserGroup_Type)
            sqlCmd.Parameters.AddWithValue("@object_id", rObjStandardUser.Object_ID)
            sqlCmd.Parameters.AddWithValue("@access_value", rObjStandardUser.Access_Value)

            'Return true if exist (>1), false if not exist (<0)
            Return (Convert.ToInt32(sqlCmd.ExecuteScalar) > 0)

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "GettingIsAccessControlExist"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Sub InsertUpdateAccessControl(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user/group access control.                       ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If (rObjStandardUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_AccessControl ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  UserGroup_ID, "
                strSQL = strSQL & "  UserGroup_Type, "
                strSQL = strSQL & "  Object_ID,"
                strSQL = strSQL & "  Access_Value,"
                strSQL = strSQL & "  Active_From,"
                strSQL = strSQL & "  Active_Until,"

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  DeploymentInstanceAccess,"
                End If

                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @usergroup_id, "
                strSQL = strSQL & "  @usergroup_type, "
                strSQL = strSQL & "  @object_id,"
                strSQL = strSQL & "  @access_value,"
                strSQL = strSQL & "  @active_from,"
                strSQL = strSQL & "  @active_until,"


                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  'NORMAL', "
                End If

                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_AccessControl "
                strSQL = strSQL & "Set    Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
                strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "

                If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  DeploymentInstanceAccess= 'NORMAL' and "
                End If

                strSQL = strSQL & "       Object_ID        = @object_id and "
                strSQL = strSQL & "       Access_Value     = @access_value "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjStandardUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjStandardUser.UserGroup_Type)
            sqlCmd.Parameters.AddWithValue("@object_id", rObjStandardUser.Object_ID)
            sqlCmd.Parameters.AddWithValue("@access_value", rObjStandardUser.Access_Value)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjStandardUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjStandardUser.Active_From)))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjStandardUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjStandardUser.Active_Until)))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjStandardUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjStandardUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUserGroup"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingAccessControl"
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

    Public Shared Sub DeleteAccessControl(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user /group access control record.                       ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete User_AccessControl "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "
            strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
            strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
            strSQL = strSQL & "       Object_ID        = @object_id and "

            If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & "  DeploymentInstanceAccess= 'NORMAL' and "
            End If

            strSQL = strSQL & "       Access_Value     = @access_value "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjStandardUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjStandardUser.UserGroup_Type)
            sqlCmd.Parameters.AddWithValue("@object_id", rObjStandardUser.Object_ID)
            sqlCmd.Parameters.AddWithValue("@access_value", rObjStandardUser.Access_Value)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingAccessControl"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteUserAccessControl(ByVal rObjStandardUser As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user /group access control record.                       ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------

            strSQL = ""

            strSQL = strSQL & "Delete User_AccessControl "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "
            strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "

            If (CheckOptionalColumnExists(rObjStandardUser.System_Code, "User_AccessControl", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & "  DeploymentInstanceAccess= 'NORMAL' and "
            End If

            strSQL = strSQL & "       UserGroup_Type   = @usergroup_type "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjStandardUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjStandardUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjStandardUser.UserGroup_Type)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingAccessControl"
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

#Region "Master Public Functions"
    Public Shared Function CheckColumnExists(ByVal rStrSystemCode As String, ByVal rStrTableName As String, ByVal rStrColumnName As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckColumnExists = False
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '<%= rStrTableName %>' AND COLUMN_NAME = '<%= rStrColumnName %>'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckColumnExists

    End Function


    Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim blnStatusField As Boolean = True
        blnStatusField = CheckColumnExists(rStrSystemCode, MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table, "status", rObjMessage)

        Dim blnDeploymentInstanceAccess As Boolean = True
        blnDeploymentInstanceAccess = CheckColumnExists(rStrSystemCode, MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table, "DeploymentInstanceAccess", rObjMessage)


        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
        SELECT *,
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, rStrSourceTable, "Remarks", rObjMessage), "Remarks", "Description_Local") %> as Remark
        FROM <%= MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table %>
        Where  Company_Code = @company_code 
        <%= IIf(blnStatusField, " and   (status      <> @inactive_status)", "") %>
                         <%= IIf(blnDeploymentInstanceAccess, " and DeploymentInstanceAccess = 'NORMAL'", "") %>
        Order  By Sequence

      </string>.Value()

            '      strSQL = ""
            '      strSQL = strSQL & "Select * "
            'strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " "
            'strSQL = strSQL & "Where  Company_Code = @company_code  "
            'If blnStatusField = True Then strSQL = strSQL & "    and   (status      <> @inactive_status)  "
            'strSQL = strSQL & "Order  By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@inactive_status", GeneralManager.GetStatusInactive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            For Each dt As DataTable In dtsThis.Tables

                If dt.Columns.Contains("Sequence") Then

                    Dim rowsToRemove As New List(Of DataRow)


                    For Each row As DataRow In dt.Rows

                        Dim sequenceValue As Integer = If(row.IsNull("Sequence"), 0, Convert.ToInt32(row("Sequence")))

                        If sequenceValue < 0 Then

                            rowsToRemove.Add(row)
                        End If
                    Next

                    For Each rowToRemove As DataRow In rowsToRemove
                        dt.Rows.Remove(rowToRemove)
                    Next
                End If
            Next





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

    Public Shared Function GetSYS_AccessControlList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrObjectDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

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

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Code, Description "
            strSQL = strSQL & "From   SYS_AccessControlObject "
            strSQL = strSQL & "Where  Description like @object_desc "
            strSQL = strSQL & "Union "
            strSQL = strSQL & "Select Menu_ID as Code, 'Menu - ' + Description as Description "
            strSQL = strSQL & "From   Menu_Head "
            strSQL = strSQL & "Where  'Menu - ' + Description like @object_desc and "
            strSQL = strSQL & "       Company_Code = @company_code "
            If blnUAM Then strSQL = strSQL & "       and Culture_Code=@culture_code "
            If rStrSort <> "" Or rStrSort <> String.Empty Then
                strSQL = strSQL & "Order  By " & rStrSort
            End If
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@object_desc", "%" & rStrObjectDesc & "%")
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingSysAccessControlList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""
        Dim strCurrentCompanyCode As String = ""


        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.CommandTimeout = 15
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select DISTINCT Company_Code  "
            strSQL = strSQL & "From   Company_Head as a Order by Company_Code"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                strCurrentCompanyCode = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingCurrentCompanyCode"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strCurrentCompanyCode

    End Function

    Public Shared Function GetMasterUserGroups(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As StandardUser
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstMaster As List(Of StandardUser) = New List(Of StandardUser)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.Code, a.Description, a.Sequence, "
            strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
            strSQL = strSQL & "From   Master_UserGroup as a "
            strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
            If blnUAM Then strSQL = strSQL & "  and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Code like @code) and "
            strSQL = strSQL & "       (a.Description like @description) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (a.DeploymentInstanceAccess = 'NORMAL') and "
            End If

            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & StandardUserDB.GetMasterUserGroupTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objMaster = New StandardUser()
                objMaster.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objMaster.System_Code = rStrSystemCode
                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.Group_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                objMaster.Group_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objMaster.Group_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objMaster.Group_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                lstMaster.Add(objMaster)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasters"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstMaster

    End Function

    Public Shared Function GetMasterUserGroup(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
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
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   Master_UserGroup "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "

            If (CheckOptionalColumnExists(rStrSystemCode, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " (DeploymentInstanceAccess = 'NORMAL') and "
            End If

            strSQL = strSQL & "       (Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objMaster = New StandardUser()
                objMaster.System_Code = rStrSystemCode

                '--- Standard
                objMaster.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objMaster.Group_Description_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))

                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.Group_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                objMaster.Group_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                '        objMaster.Section_ID = MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMaster"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objMaster

    End Function

    Public Shared Function GetSYS_UserHeadStatus(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As StandardUser = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Dim blnUAM As Boolean = IsUAMSystem(objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()


        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   SYS_UserHeadStatus "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Code = @code) "
            If blnUAM Then strSQL = strSQL & "       and Culture_Code = @culture_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            If blnUAM Then sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objMaster = New StandardUser()
                '--- Standard
                objMaster.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objMaster.Group_Description_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.Group_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMaster"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objMaster

    End Function

    Public Shared Sub InsertUpdateMasterUserGroup(ByVal rObjMaster As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjMaster.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Master_UserGroup ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Code, "
                strSQL = strSQL & "  Description, "
                strSQL = strSQL & "  Description_Local, "
                strSQL = strSQL & "  Sequence, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "

                If (CheckOptionalColumnExists(objSystemAccess.System_Code, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  DeploymentInstanceAccess, "
                End If

                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date),"
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @code, "
                strSQL = strSQL & "  @description, "
                strSQL = strSQL & "  @description_local, "
                strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
                strSQL = strSQL & "    From   Master_UserGroup"
                strSQL = strSQL & "    Where  Company_Code = @company_code "
                strSQL = strSQL & "  ), "
                strSQL = strSQL & "  @status, "

                If (CheckOptionalColumnExists(objSystemAccess.System_Code, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & "  'NORMAL', "
                End If

                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update Master_UserGroup "
                strSQL = strSQL & "Set    Description       = @description, "
                strSQL = strSQL & "       Description_Local = @description_local, "
                strSQL = strSQL & "       Sequence          = @sequence, "
                strSQL = strSQL & "       Status            = @status, "
                strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date  = getdate() "
                strSQL = strSQL & "Where  Company_Code      = @company_code and "

                If (CheckOptionalColumnExists(objSystemAccess.System_Code, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                    strSQL = strSQL & " DeploymentInstanceAccess = 'NORMAL' and "
                End If

                strSQL = strSQL & "       Code              = @code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Group_Code)
            sqlCmd.Parameters.AddWithValue("@description", rObjMaster.Group_Desc)
            sqlCmd.Parameters.AddWithValue("@description_local", rObjMaster.Group_Description_Local)
            sqlCmd.Parameters.AddWithValue("@status", rObjMaster.Group_Status)
            sqlCmd.Parameters.AddWithValue("@sequence", rObjMaster.Group_Sequence)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjMaster.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjMaster.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordMaster"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingMaster"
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

    Public Shared Sub DeleteMasterUserGroup(ByVal rStrSystemCode As String, ByVal rObjMaster As StandardUser, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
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

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From Master_UserGroup "
            strSQL = strSQL & "Where  Company_Code = @company_code and "

            If (CheckOptionalColumnExists(objSystemAccess.System_Code, "Master_UserGroup", "DeploymentInstanceAccess", rObjMessage)) Then
                strSQL = strSQL & " DeploymentInstanceAccess = 'NORMAL' and "
            End If

            strSQL = strSQL & "       Code         = @code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Group_Code)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingMaster"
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