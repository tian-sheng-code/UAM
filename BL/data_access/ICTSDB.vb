Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Imports Microsoft.VisualBasic

Public Class ICTSDB
  Inherits BaseUserDB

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

#End Region

#Region "User Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of ICTS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As ICTS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of ICTS) = New List(Of ICTS)
        Dim strSQL As String = ""
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.User_ID, a.User_Name, a.Phone, a.Mobile, a.Department_Code, a.Active_From, a.Active_Until, "
            strSQL = strSQL & "   a.Supervisor_ID, a.Email, a.Status, b.Description as xStatusDesc, a.Emp_ID, a.UserType_Code, c.Description as UserType_Desc "
            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & " , a.Effective_Date "
            End If
            strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "         Left Join SYS_UserType as c on a.UserType_Code = c.Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "Where  (a.User_ID like @user_id) and "
            strSQL = strSQL & "       (a.User_Name like @user_name) and "
            strSQL = strSQL & "       (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (NOT a.UserType_Code IN ('RSV','REP') OR a.User_ID NOT IN (SELECT x.User_ID FROM User_InsuredEntity" & rStrSourceTableType & " x) OR a.User_ID IN (SELECT x.User_ID FROM User_InsuredEntity" & rStrSourceTableType & " x JOIN Master_InsuredEntity y ON x.InsuredEntity_Code = y.Code AND y.Status = 'A' AND CHARINDEX(','+@uam_site_name+',', ','+y.UAM_Site_Name+',')>0 AND x.Company_Code = @company_code AND y.Company_Code = @company_code)) and "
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
            strSQL = strSQL & "Order  By " & ICTSDB.GetUserTableSortBy(rStrSort) & " "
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
            sqlCmd.Parameters.AddWithValue("@uam_site_name", GeneralManager.GetUAMSiteName())
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New ICTS()
                objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("UserType_Code")).Equals(DBNull.Value) Then
                    objUser.UserType_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserType_Code"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("UserType_Desc")).Equals(DBNull.Value) Then
                    objUser.UserType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserType_Desc"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value) Then
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value) Then
                    objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then
                    objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then
                    objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone")).Equals(DBNull.Value)) Then
                    objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Mobile")).Equals(DBNull.Value)) Then
                    objUser.Mobile = sqlReader.GetString(sqlReader.GetOrdinal("Mobile"))
                End If

                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Supervisor_ID")).Equals(DBNull.Value)) Then
                '  objUser.Supervisor_ID = sqlReader.GetString(sqlReader.GetOrdinal("Supervisor_ID"))
                'End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstUser.Count - 1
                    objUser = lstUser(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objUser.User_ID, rObjMessage)
                    'objUser.Approval_Status = objApproval.Status
                    'objUser.Approval_Status_Desc = objApproval.Status_Desc
                    'objUser.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                Next
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserList "
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUsers_AllSite(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of ICTS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As ICTS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of ICTS) = New List(Of ICTS)
        Dim strSQL As String = ""
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.User_ID, a.User_Name, a.Phone, a.Mobile, a.Department_Code, a.Active_From, a.Active_Until, "
            strSQL = strSQL & "   a.Supervisor_ID, a.Email, a.Status, b.Description as xStatusDesc, a.Emp_ID, a.UserType_Code, c.Description as UserType_Desc "
            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & " , a.Effective_Date "
            End If
            strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "         Left Join SYS_UserType as c on a.UserType_Code = c.Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "Where  (a.User_ID like @user_id) and "
            strSQL = strSQL & "       (a.User_Name like @user_name) and "
            strSQL = strSQL & "       (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (NOT a.UserType_Code IN ('RSV','REP') OR a.User_ID NOT IN (SELECT x.User_ID FROM User_InsuredEntity" & rStrSourceTableType & " x) OR a.User_ID IN (SELECT x.User_ID FROM User_InsuredEntity" & rStrSourceTableType & " x JOIN Master_InsuredEntity y ON x.InsuredEntity_Code = y.Code AND y.Status = 'A' AND x.Company_Code = @company_code AND y.Company_Code = @company_code)) and "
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
            strSQL = strSQL & "Order  By " & ICTSDB.GetUserTableSortBy(rStrSort) & " "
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
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New ICTS()
                objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("UserType_Code")).Equals(DBNull.Value) Then
                    objUser.UserType_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserType_Code"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("UserType_Desc")).Equals(DBNull.Value) Then
                    objUser.UserType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserType_Desc"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value) Then
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value) Then
                    objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then
                    objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then
                    objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone")).Equals(DBNull.Value)) Then
                    objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Mobile")).Equals(DBNull.Value)) Then
                    objUser.Mobile = sqlReader.GetString(sqlReader.GetOrdinal("Mobile"))
                End If

                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Supervisor_ID")).Equals(DBNull.Value)) Then
                '  objUser.Supervisor_ID = sqlReader.GetString(sqlReader.GetOrdinal("Supervisor_ID"))
                'End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstUser.Count - 1
                    objUser = lstUser(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objUser.User_ID, rObjMessage)
                    'objUser.Approval_Status = objApproval.Status
                    'objUser.Approval_Status_Desc = objApproval.Status_Desc
                    'objUser.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                Next
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserList "
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As ICTS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As ICTS = Nothing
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
      strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & " ISNULL(b.Description,'') AS Status_Desc, "
      strSQL = strSQL & " ISNULL(c.Description,'') AS UserType_Desc "
      'strSQL = strSQL & " ISNULL(d.Description,'') AS Department_Desc, "
      'strSQL = strSQL & " ISNULL(e.User_Name,'') AS Supervisor_Name "
      strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         Left Join SYS_UserType as c on a.UserType_Code = c.Code and a.Company_Code = c.Company_Code "
      'strSQL = strSQL & "         Left Join Master_Department as d on a.Department_Code = d.Code and a.Company_Code = d.Company_Code "
      'strSQL = strSQL & "         Left Join User_Head as e on a.Supervisor_ID = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.User_ID = @user_id) "
      '----------------------------------------------------------------------------------------------------
      ' user group
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select b.Code, b.Description, b.Description_Local as Remark, a.Active_From, a.Active_Until "
      strSQL = strSQL & "from User_Group" & rStrSourceTableType & " a "
      strSQL = strSQL & "  join Master_UserGroup b on a.Company_Code = b.Company_Code and a.Group_Code = b.Code "
      strSQL = strSQL & "where a.user_id = @user_id "
      strSQL = strSQL & "  and a.company_code = @company_code "
      strSQL = strSQL & "order by b.Description "
      '----------------------------------------------------------------------------------------------------
      ' insured entity
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select b.Code, b.Description, ISNULL(b.UAM_Site_Name,'') AS UAM_Site_Name "
      strSQL = strSQL & "from User_InsuredEntity" & rStrSourceTableType & " a "
      strSQL = strSQL & "  join Master_InsuredEntity b on a.Company_Code = b.Company_Code and a.InsuredEntity_Code = b.Code "
      strSQL = strSQL & "where a.user_id = @user_id "
      strSQL = strSQL & "  and a.company_code = @company_code "
      strSQL = strSQL & "  and CHARINDEX(','+@uam_site_name+',', ','+b.UAM_Site_Name+',')>0 "
      strSQL = strSQL & "order by b.Description "
      '----------------------------------------------------------------------------------------------------
      ' insured entity location
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select b.Code,b.Location_Code as Description, b.InsuredEntity_Code "
      strSQL = strSQL & "from User_InsuredEntityLocation" & rStrSourceTableType & " a "
      strSQL = strSQL & "  join Master_InsuredEntity_Detail b on a.Company_Code = b.Company_Code and a.InsuredEntityLocation_Code = b.Code "
      strSQL = strSQL & "  join Master_InsuredEntity c on b.Company_Code = c.Company_Code and b.InsuredEntity_Code = c.Code "
      strSQL = strSQL & "where a.user_id = @user_id "
      strSQL = strSQL & "  and a.company_code = @company_code "
      strSQL = strSQL & "  and CHARINDEX(','+@uam_site_name+',', ','+c.UAM_Site_Name+',')>0 "
      strSQL = strSQL & "order by b.Location_Code "
      '----------------------------------------------------------------------------------------------------
      ' class of insurance
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select b.Code, b.Description "
      strSQL = strSQL & "from User_ClassOfInsurance" & rStrSourceTableType & " a "
      strSQL = strSQL & "  join SYS_ClassOfInsurance b on a.Company_Code = b.Company_Code and a.ClassOfInsurance_Code = b.Code "
      strSQL = strSQL & "where a.user_id = @user_id "
      strSQL = strSQL & "  and a.company_code = @company_code "
      strSQL = strSQL & "order by b.Description "
      '----------------------------------------------------------------------------------------------------
      ' department group
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select b.Code,b.Department_Code, b.Group_Name as Description "
      strSQL = strSQL & "from User_Department_Group" & rStrSourceTableType & " a "
      strSQL = strSQL & "  join Master_Department_Group b on a.Company_Code = b.Company_Code and a.Department_Group_Code = b.Code "
      strSQL = strSQL & "where a.user_id = @user_id "
      strSQL = strSQL & "  and a.company_code = @company_code "
      strSQL = strSQL & "order by 2 "
      '----------------------------------------------------------------------------------------------------
      ' department 
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select a.Company_Code,IsNull(a.Department_Code,'') As Department_Code, IsNull(a.Supervisor_ID,'') As Supervisor_ID, "
      strSQL = strSQL & "       IsNull(b.Description,'') as Department_Desc, IsNull(c.User_Name,'') as Supervisor_Name "
      strSQL = strSQL & "from   User_Department" & rStrSourceTableType & " a "
      strSQL = strSQL & "       left join Master_Department As b on a.Department_Code=b.Code  AND a.Company_Code=b.Company_Code "
      strSQL = strSQL & "       left join User_Head As c         on a.Supervisor_ID=c.User_ID AND a.Company_Code=c.Company_Code "
      strSQL = strSQL & "where  a.Company_Code = @company_code and "
      strSQL = strSQL & "       a.User_ID = @user_id "
      strSQL = strSQL & "order by b.Description "
      '-----------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@uam_site_name", GeneralManager.GetUAMSiteName())
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()
        objUser = New ICTS()
        objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        objUser.System_Description = objSystemAccess.System_Description
        objUser.System_CompanyName = objSystemAccess.System_CompanyName
        objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not sqlReader.GetValue(sqlReader.GetOrdinal("Password")).Equals(DBNull.Value) Then
          objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
        End If
        If Not sqlReader.GetValue(sqlReader.GetOrdinal("UserType_Code")).Equals(DBNull.Value) Then
          objUser.UserType_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserType_Code"))
        End If
        If Not sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value) Then
          objUser.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If Not sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value) Then
          objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If
        If Not sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value) Then
          objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        objUser.Section_ID = ICTSManager.GetUserObjectProperty().Section_ID
        objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objUser.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objUser.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then
          objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then
          objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone")).Equals(DBNull.Value)) Then
          objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Mobile")).Equals(DBNull.Value)) Then
          objUser.Mobile = sqlReader.GetString(sqlReader.GetOrdinal("Mobile"))
        End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Supervisor_ID")).Equals(DBNull.Value)) Then
        '  objUser.Supervisor_ID = sqlReader.GetString(sqlReader.GetOrdinal("Supervisor_ID"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department_Code")).Equals(DBNull.Value)) Then
        '  objUser.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Department_Code"))
        'End If

        objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        'objUser.Supervisor_Name = sqlReader.GetString(sqlReader.GetOrdinal("Supervisor_Name"))
        objUser.UserType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserType_Desc"))
        'objUser.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Department_Desc"))

      End While

      '---user group
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objItem As ICTS.UserGroup = New ICTS.UserGroup()
        objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then
          objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then
          objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objUser.UserGroupList.Add(objItem)
      End While

      '---insured entity
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objItem As ICTS.InsuredEntity = New ICTS.InsuredEntity()
        objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objItem.UAM_Site_Name = sqlReader.GetString(sqlReader.GetOrdinal("UAM_Site_Name"))
        objUser.InsuredEntityList.Add(objItem)
      End While

      '---insured entity location
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objItem As ICTS.Location = New ICTS.Location()
        objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objItem.InsuredEntity_Code = sqlReader.GetString(sqlReader.GetOrdinal("InsuredEntity_Code"))
        objUser.LocationList.Add(objItem)
      End While

      '---class of insurance
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objItem As ICTS.ClassOfInsurance = New ICTS.ClassOfInsurance()
        objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objUser.ClassOfInsuranceList.Add(objItem)
      End While

      '---department group
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objItem As ICTS.DepartmentGroup = New ICTS.DepartmentGroup()
        objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objItem.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Department_Code"))
        objUser.DepartmentGroupList.Add(objItem)
      End While

      '---department
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objUserDepartment As ICTS.Department = New ICTS.Department()
        Dim strDeptCode As String = sqlReader.GetString(sqlReader.GetOrdinal("Department_Code"))
        objUserDepartment.Department_Code = strDeptCode
        objUserDepartment.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Department_Desc"))
        objUserDepartment.Supervisor_ID = sqlReader.GetString(sqlReader.GetOrdinal("Supervisor_ID"))
        objUserDepartment.Supervisor_Name = sqlReader.GetString(sqlReader.GetOrdinal("Supervisor_Name"))
        objUser.DepartmentList.Add(objUserDepartment)
      End While

      sqlReader.Close()

        If objUser IsNot Nothing Then
            ApprovalManager.FillApprovalStatus(objUser, rStrSourceTableType, rObjMessage)
        End If

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUser

  End Function


  Public Shared Sub InsertUpdateUser(ByVal rObjUser As ICTS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user record.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim strList As String

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)
    rObjUser.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjUser.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = "if exists(select top 1 1 from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id) "
          strSQL = strSQL & "Delete from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id "
        End If
        strSQL = strSQL & "Insert Into User_Head" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  UserType_Code, "
        strSQL = strSQL & "  User_Name, "
        strSQL = strSQL & "  Password, "
        strSQL = strSQL & "  Email, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Status, "
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  Phone, "
        strSQL = strSQL & "  Mobile, "
        'strSQL = strSQL & "  Department_Code, "
        'strSQL = strSQL & "  Supervisor_ID, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Active_From, "
        strSQL = strSQL & "  Active_Until, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @user_type_code, "
        strSQL = strSQL & "  @user_name, "
        strSQL = strSQL & "  @password, "
        strSQL = strSQL & "  @email, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @status, "
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @phone_no, "
        strSQL = strSQL & "  @mobile, "
        'strSQL = strSQL & "  @department_code, "
        'strSQL = strSQL & "  @supervisor_id, "
        strSQL = strSQL & "  @description, "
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
        strSQL = strSQL & "Update User_Head" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Set    User_Name        = @user_name, "
        strSQL = strSQL & "       UserType_Code    = @user_type_code, "
        'strSQL = strSQL & "       Supervisor_ID    = @supervisor_id, "
        'strSQL = strSQL & "       Department_Code  = @department_code, "
        strSQL = strSQL & "       Description      = @description, "
        strSQL = strSQL & "       Email            = @email, "
        strSQL = strSQL & "       Emp_ID           = @emp_id, "
        strSQL = strSQL & "       Status           = @status, "
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "       Phone            = @phone_no, "
        strSQL = strSQL & "       Mobile           = @mobile, "
        strSQL = strSQL & "       Active_From      = @active_from, "
        strSQL = strSQL & "       Active_Until     = @active_until, "
        strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date = getdate() "
        strSQL = strSQL & "Where  Company_Code     = @company_code and "
        strSQL = strSQL & "       User_ID          = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      'strSQL &= <string>

      '  delete User_Department<%= rObjUser.Source_Table_Type %>
      '  where Company_Code = @company_code
      '  and User_ID = @user_id

      '  insert into User_Department<%= rObjUser.Source_Table_Type %>
      '            (Company_Code, User_ID, Department_Code, Supervisor_ID, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
      '  values (@company_code, @user_id, @department_code, @supervisor_id, @created_by, getdate(), @lastupdated_by, getdate())

      '</string>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_type_code", rObjUser.UserType_Code)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
      sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
      sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@phone_no", rObjUser.Phone_No)
      sqlCmd.Parameters.AddWithValue("@mobile", rObjUser.Mobile)
      'sqlCmd.Parameters.AddWithValue("@department_code", rObjUser.Department_Code)
      'sqlCmd.Parameters.AddWithValue("@supervisor_id", rObjUser.Supervisor_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjUser.Description)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_From)))
      sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))
      sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
      sqlCmd.Parameters.AddWithValue("@creation_date", rObjUser.Creation_Date)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user group
      '---------------------------------------------------------------------------------------------------
      strList = ""
      For Each objItem As ICTS.UserGroup In rObjUser.UserGroupList
        strSQL = ""
        strSQL = strSQL & "if exists(select top 1 1 from user_group" & rObjUser.Source_Table_Type & " where Company_Code = @company_code and User_ID = @user_id and Group_Code = @code) "
        strSQL = strSQL & "update user_group" & rObjUser.Source_Table_Type & " set "
        strSQL = strSQL & "  active_from = @active_from, "
        strSQL = strSQL & "  active_until = @active_until, "
        strSQL = strSQL & "  lastUpdated_By = @created_by, "
        strSQL = strSQL & "  lastUpdated_Date = getdate() "
        strSQL = strSQL & "where Company_Code = @company_code "
        strSQL = strSQL & "  and User_ID = @user_id "
        strSQL = strSQL & "  and Group_Code = @code "
        strSQL = strSQL & "else "
        strSQL = strSQL & "insert into user_group" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Group_Code, "
        strSQL = strSQL & "  Active_From, "
        strSQL = strSQL & "  Active_Until, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @active_from, "
        strSQL = strSQL & "  @active_until, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
        sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList = strList & ",'" & objItem.Code.Replace("'", "''") & "'"
      Next

      strSQL = ""
      strSQL = strSQL & "delete user_group" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      strSQL = strSQL & "  and Group_Code not in (''" & strList & ")"
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user insured entity
      '---------------------------------------------------------------------------------------------------
      strList = ""
      For Each objItem As ICTS.InsuredEntity In rObjUser.InsuredEntityList
        strSQL = ""
        strSQL = strSQL & "if not exists(select top 1 1 from user_insuredentity" & rObjUser.Source_Table_Type & " where Company_Code = @company_code and User_ID = @user_id and InsuredEntity_Code = @code) "
        strSQL = strSQL & "insert into user_insuredentity" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  InsuredEntity_Code, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList = strList & ",'" & objItem.Code.Replace("'", "''") & "'"
      Next

      strSQL = ""
      strSQL = strSQL & "delete user_insuredentity" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      strSQL = strSQL & "  and InsuredEntity_Code not in (''" & strList & ")"
      strSQL = strSQL & "  and InsuredEntity_Code in (select code from Master_InsuredEntity where company_code=@company_code and CHARINDEX(','+@uam_site_name+',', ','+UAM_Site_Name+',')>0)"
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@uam_site_name", GeneralManager.GetUAMSiteName())
      sqlCmd.ExecuteNonQuery()
      '---------------------------------------------------------------------------------------------------
      ' save user insured entity location
      '---------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "delete user_insuredentitylocation" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()
      For Each objItem As ICTS.Location In rObjUser.LocationList
        strSQL = ""
        strSQL = strSQL & "insert into user_insuredentitylocation" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  InsuredEntityLocation_Code, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @location_code, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@location_code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()
      Next
      '---------------------------------------------------------------------------------------------------
      ' save user class of insurance
      '---------------------------------------------------------------------------------------------------
      strList = ""
      For Each objItem As ICTS.ClassOfInsurance In rObjUser.ClassOfInsuranceList
        strSQL = ""
        strSQL = strSQL & "if not exists(select top 1 1 from user_classofinsurance" & rObjUser.Source_Table_Type & " where Company_Code = @company_code and User_ID = @user_id and ClassOfInsurance_Code = @code) "
        strSQL = strSQL & "insert into user_classofInsurance" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  ClassOfInsurance_Code, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList = strList & ",'" & objItem.Code.Replace("'", "''") & "'"
      Next

      strSQL = ""
      strSQL = strSQL & "delete user_classofinsurance" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      strSQL = strSQL & "  and ClassOfInsurance_Code not in (''" & strList & ")"
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user department group
      '---------------------------------------------------------------------------------------------------
      strList = ""
      For Each objItem As ICTS.DepartmentGroup In rObjUser.DepartmentGroupList
        strSQL = ""
        strSQL = strSQL & "if not exists(select top 1 1 from user_department_group" & rObjUser.Source_Table_Type & " where Company_Code = @company_code and User_ID = @user_id and Department_Group_Code = @code) "
        strSQL = strSQL & "insert into user_department_group" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Department_Group_Code, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList = strList & ",'" & objItem.Code.Replace("'", "''") & "'"
      Next

      strSQL = ""
      strSQL = strSQL & "delete user_department_group" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      strSQL = strSQL & "  and Department_Group_Code not in (''" & strList & ")"
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save department
      '---------------------------------------------------------------------------------------------------
      strList = ""
      For Each objItem As ICTS.Department In rObjUser.DepartmentList
        strSQL = ""
        strSQL = strSQL & "if exists(select top 1 1 from user_department" & rObjUser.Source_Table_Type & " where Company_Code = @company_code and User_ID = @user_id and Department_Code = @code) "
        strSQL = strSQL & "update user_department" & rObjUser.Source_Table_Type & " set "
        strSQL = strSQL & "  Supervisor_ID = @supervisor_id, "
        strSQL = strSQL & "  lastUpdated_By = @created_by, "
        strSQL = strSQL & "  lastUpdated_Date = getdate() "
        strSQL = strSQL & "where Company_Code = @company_code "
        strSQL = strSQL & "  and User_ID = @user_id "
        strSQL = strSQL & "  and Department_Code = @code "
        strSQL = strSQL & "else "
        strSQL = strSQL & "insert into user_department" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Department_Code, "
        strSQL = strSQL & "  Supervisor_ID, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @supervisor_id, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Department_Code)
        sqlCmd.Parameters.AddWithValue("@supervisor_id", objItem.Supervisor_ID)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList = strList & ",'" & objItem.Department_Code.Replace("'", "''") & "'"
      Next

      strSQL = ""
      strSQL = strSQL & "delete user_department" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      strSQL = strSQL & "  and Department_Code not in (''" & strList & ")"
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjUser)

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
    Catch ex As Exception
      rObjMessage.MsgCode = "InsertingUpdatingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

    rObjMessage.ReturnKey = rObjUser.User_ID

  End Sub


  Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user record.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    'Dim strList As String

    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, strConnString, rObjMessage)
    rObjUser.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      strSQL = ""
      strSQL = strSQL & "Update User_Head" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "Set    "
      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
      End If
      strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date = getdate() "
      strSQL = strSQL & "Where  Company_Code     = @company_code and "
      strSQL = strSQL & "       Emp_ID           = @emp_id "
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
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "UpdateEffectiveDate"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "UpdateEffectiveDate"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Catch ex As Exception
      rObjMessage.MsgCode = "UpdateEffectiveDate"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

    rObjMessage.ReturnKey = rObjUser.User_ID

  End Sub

  Public Shared Sub DeleteUser(ByVal rObjUser As ICTS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = ""
        strSQL = strSQL & "Delete User_Department_Group" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        strSQL = strSQL & "Delete User_InsuredEntity" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        strSQL = strSQL & "Delete User_ClassOfInsurance" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        strSQL = strSQL & "Delete User_Group" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        strSQL = strSQL & "Delete User_Head" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        strSQL = strSQL & "Delete User_Department" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else

        Dim objUserTemp As ICTS = GetUser(rObjUser.System_Code, "", rObjUser.Company_Code, rObjUser.User_ID, Nothing)
        objUserTemp.Action = "INSERT"
        objUserTemp.Status = rObjUser.Status
        objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable()
        objUserTemp.Effective_Date = rObjUser.Effective_Date
        objUserTemp.Effective_Time = rObjUser.Effective_Time
        InsertUpdateUser(objUserTemp, Nothing)

      End If

      trnSQL.Commit()

      If rObjUser.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


      End If

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateUserStatus(ByVal rObjUser As ICTS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section updates user status.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)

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
      strSQL = strSQL & "Set    Status           = @status, "
      strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date = getdate() "
      strSQL = strSQL & "Where  User_ID          = @user_id and "
      strSQL = strSQL & "       Company_Code     = @company_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingUserStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

#End Region

#Region "Master Public Functions"

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByVal rStrStatus As String, ByVal rStrFilterField As String, ByVal rStrFilterValue As String, ByVal rStrFilterField2 As String, ByVal rStrFilterValue2 As String, ByRef rObjMessage As MessageObject) As DataSet

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlDa As SqlDataAdapter
    Dim ds As DataSet = New DataSet()
    Dim strSql As String
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    Dim descColumnName As String = "a.Description "
    If rStrSourceTable = "Master_Department_Group" Then
      descColumnName = "a.Group_Name as Description "
    ElseIf rStrSourceTable = "Master_InsuredEntity_Detail" Then
      descColumnName = "a.Location_Code as Description "
    End If

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSql = ""
      strSql = strSql & "select a.Code, " & descColumnName

      If (StandardUserDB.CheckColumnExists(rStrSystemCode, rStrSourceTable, "Description_Local", rObjMessage)) Then
                strSql = strSql & ",a.Description_Local as Remark, CAST(NULL AS DateTime) as Active_From, CAST(NULL AS DateTime) as Active_Until "
            Else
                strSql = strSql & ",'' as Remark, CAST(NULL AS DateTime) as Active_From, CAST(NULL AS DateTime) as Active_Until "
            End If

      strSql = strSql & "from " & rStrSourceTable & " as a "
      strSql = strSql & "where a.Company_Code = @company_code "
      strSql = strSql & " and @status in ('', a.Status) "
      If rStrFilterField <> "" Then
        If rStrFilterField = "UAM_Site_Name" Then
          strSql &= " and CHARINDEX(','+@filter_value+',', ','+" & rStrFilterField & "+',')>0"
        Else
	        strSql = strSql & " and " & rStrFilterField & " = @filter_value "
	      End If
      End If

      If rStrFilterField2 <> "" Then
        strSql = strSql & " and " & rStrFilterField2 & " = @filter_value2 "
      End If
      strSql = strSql & "order by 2 "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
      If rStrFilterField <> "" Then
        sqlCmd.Parameters.AddWithValue("@filter_value", rStrFilterValue)
      End If
      If rStrFilterField2 <> "" Then
        sqlCmd.Parameters.AddWithValue("@filter_value2", rStrFilterValue2)
      End If
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw ex
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return ds

  End Function

  Public Shared Function GetSupervisorList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrStatus As String, ByVal rStrDepartmentCode As String, ByRef rObjMessage As MessageObject) As DataSet

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlDa As SqlDataAdapter
    Dim ds As DataSet = New DataSet()
    Dim strSql As String

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSql = <string>

                select a.User_ID, a.User_Name 
                from User_Head as a 
                  join User_Department b on a.Company_Code = b.Company_Code and a.User_ID = b.User_ID
                where a.Company_Code = @company_code 
                  and @status in ('', a.Status)
                  and b.Department_Code = @department_code 
                  and a.UserType_Code = 'RSV'
                order by a.User_Name 

               </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
      sqlCmd.Parameters.AddWithValue("@department_code", rStrDepartmentCode)
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingSupervisorList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return ds

  End Function

  Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstICTSUser As List(Of ICTS) = New List(Of ICTS)
    Dim strSQL As String = ""
    Dim strCurrentCompanyCode As String = ""


    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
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

#End Region


End Class