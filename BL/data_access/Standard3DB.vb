Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web.UI

Imports Microsoft.VisualBasic

Public Class Standard3DB
    Inherits BaseUserDB

    Public Sub New()

    End Sub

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
            Case "Login_User_ID"
                Return "Login_User_ID"
            Case "Login_User_ID DESC"
                Return "Login_User_ID Desc"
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

    Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Standard3
        Dim objOptionField As Standard3 = New Standard3

        objOptionField.Login_User_ID_Exists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Department_Code_Exists = CheckDeptCodeColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Department_ID_Exists = CheckDeptIDColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Job_Title_Exists = CheckJobTitleColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Email_Authentication_Exists = CheckEmailAuthenticationColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Mobile_No_Exists = CheckMobileNoColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Phone_No_Exists = CheckPhoneNoColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Culture_Code_Exists = CheckCultureCodeColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.EmpCompany_Code_Exists = CheckEmpCompanyCodeColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Dept_Approver_Emp_ID_Exists = CheckDeptApproverEmpIDExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Company_Code_Exists = CheckCompanyCodeColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Company_ID_Exists = CheckCompanyIDColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Is_All_Groups_Exists = CheckOptionalColumnExists(rStrSystemCode, "User_Account", "Is_All_Groups", rObjMessage, objSystemAccess)
        objOptionField.Is_All_AssetCategories_Exists = CheckOptionalColumnExists(rStrSystemCode, "User_Account", "Is_All_Categories", rObjMessage, objSystemAccess)
        objOptionField.Is_All_Locations_Exists = CheckOptionalColumnExists(rStrSystemCode, "User_Account", "Is_All_Location", rObjMessage, objSystemAccess)
        objOptionField.Is_All_Companies_Exists = CheckOptionalColumnExists(rStrSystemCode, "User_Account", "Is_All_Companies", rObjMessage, objSystemAccess)

        objOptionField.User_Site_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_Site", rObjMessage, objSystemAccess)
        objOptionField.User_CompGroup_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_CompGroup", rObjMessage, objSystemAccess)
        objOptionField.User_AssetGroup_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_AssetGroup", rObjMessage, objSystemAccess)
        objOptionField.User_ItemGroup_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_Group", rObjMessage, objSystemAccess)
        objOptionField.User_AssetCategory_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_AssetCategory", rObjMessage, objSystemAccess)
        objOptionField.User_Location_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_Location", rObjMessage, objSystemAccess)
        objOptionField.User_Company_Exists = CheckOptionalTableExists(rStrSystemCode, "User_Account_Company", rObjMessage, objSystemAccess)

        Return objOptionField

    End Function

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrLoginUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of Standard3) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of Standard3) = New List(Of Standard3)
        Dim strSQL As String = ""
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If



        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage, objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT a.User_ID, a.Login_User_ID, a.Emp_ID, a.User_Name, a.Password, a.Job_Title, 
          a.Email, a.Email_Authentication, a.URL,  a.Mobile_No, a.Phone_No, 
          a.Is_Active, a.Active_From, a.Active_Until, a.Culture_ID, 
          a.HR_Authentication, a.HR_Com_Loc, a.HR_Department, 
          a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date,
          <%= IIf(objOptionalField.Dept_Approver_Emp_ID_Exists = True, "a.Dept_Approver_Emp_ID ", "''") %>  AS Dept_Approver_Emp_ID
    From User_Account<%= rStrSourceTableType %> a
        WHERE <%= IIf(objOptionalField.Login_User_ID_Exists = True, "a.Login_User_ID", "a.User_ID") %> LIKE @login_user_id
          AND a.User_Name LIKE @user_name
          AND (a.Is_Active = @is_active OR @is_active IS NULL)

      </string>.Value()



            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & " and (a.Emp_ID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   ))  "
            End If

            strSQL &= "Order By " & Standard3DB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@login_user_id", "%" & rStrLoginUserID & "%")
            sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New Standard3()
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Job_Title")) Then objUser.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("Job_Title"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("URL")) Then objUser.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("URL"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Mobile_No")) Then objUser.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("Mobile_No"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Phone_No")) Then objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then
                    objUser.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))
                    objUser.Status = IIf(objUser.Is_Active, "A", "I")
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetInt32(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Created_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Modified_By")) Then objUser.LastUpdated_By = sqlReader.GetInt32(sqlReader.GetOrdinal("Modified_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Modified_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Modified_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Approver_Emp_ID")) Then objUser.Dept_Approver_Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Approver_Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Culture_ID")) Then objUser.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_ID"))

                lstUser.Add(objUser)

            End While
            sqlReader.Close()

            'If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
            '  Dim objApproval As Approval
            '  For i = 0 To lstUser.Count - 1
            '    objUser = lstUser(i)
            '    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objUser.User_ID, rObjMessage)
            '    'objUser.Approval_Status = objApproval.Status
            '    'objUser.Approval_Status_Desc = objApproval.Status_Desc
            '    'objUser.Approver1_Remark = ""
            '    'If objApproval.Approver1_Remark <> "" Then
            '    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
            '    'End If
            '    'If objApproval.Approver2_Remark <> "" Then
            '    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
            '    'End If
            '    objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            '  Next
            'End If

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Standard3

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnLoginUserIDColumnExists As Boolean = True
        blnLoginUserIDColumnExists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

        If IsNumeric(rStrUserID) = False Then
            Dim objUserStandard3 As Standard3 = Standard3Manager.GetUserByLoginID(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
            If objUserStandard3 IsNot Nothing Then
                rStrUserID = objUserStandard3.User_ID

            End If

        End If

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            strSQL = <string>

     
        SELECT a.User_ID, a.Login_User_ID, a.Emp_ID, a.User_Name, a.Password, a.Job_Title, 
          a.Email, a.Email_Authentication, a.URL,  a.Mobile_No, a.Phone_No, 
          a.Is_Active, a.Active_From, a.Active_Until, a.Culture_ID, 
          a.HR_Authentication, a.HR_Com_Loc, a.HR_Department, 
          a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date
          <%= IIf(objOptionalField.Dept_Approver_Emp_ID_Exists = True, ",a.Dept_Approver_Emp_ID ", ",''") %>  AS Dept_Approver_Emp_ID
          <%= IIf(objOptionalField.Is_All_Groups_Exists = True, ",a.Is_All_Groups ", ",NULL") %>  AS Is_All_Groups
          <%= IIf(objOptionalField.Is_All_AssetCategories_Exists = True, ",a.Is_All_Categories ", ",NULL") %>  AS Is_All_Categories
         <%= IIf(objOptionalField.Is_All_Locations_Exists = True, ",a.Is_All_Location ", ",NULL") %>  AS Is_All_Location
         <%= IIf(objOptionalField.Is_All_Companies_Exists = True, ",a.Is_All_Companies ", ",NULL") %>  AS Is_All_Companies
          <%= IIf(rStrSourceTableType = GeneralManager.GetTemporaryTable, ",a.Effective_Date ", "") %> 
            FROM User_Account<%= rStrSourceTableType %> a
         WHERE @user_id IN (a.User_ID)
           <%= IIf(objOptionalField.Company_Code_Exists = True, "  AND a.Company_Code = @company_code ", "") %>

                     </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", "en-us")
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            While sqlReader.Read()
                objUser = New Standard3()
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Job_Title")) Then objUser.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("Job_Title"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("URL")) Then objUser.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("URL"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Mobile_No")) Then objUser.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("Mobile_No"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Phone_No")) Then objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUser.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetInt32(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Created_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Modified_By")) Then objUser.LastUpdated_By = sqlReader.GetInt32(sqlReader.GetOrdinal("Modified_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Modified_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Modified_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Approver_Emp_ID")) Then objUser.Dept_Approver_Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Approver_Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Culture_ID")) Then objUser.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_All_Groups")) Then
                    If sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_All_Groups")) = True Then
                        objUser.Is_All_Groups = GeneralManager.GetYesCode
                    Else
                        objUser.Is_All_Groups = GeneralManager.GetNoCode
                    End If
                Else
                    objUser.Is_All_Groups = GeneralManager.GetNoCode
                End If

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_All_Categories")) Then
                    If sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_All_Categories")) = True Then
                        objUser.Is_All_AssetCategories = GeneralManager.GetYesCode
                    Else
                        objUser.Is_All_AssetCategories = GeneralManager.GetNoCode
                    End If
                Else
                    objUser.Is_All_AssetCategories = GeneralManager.GetNoCode
                End If

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_All_Location")) Then
                    If sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_All_Location")) = True Then
                        objUser.Is_All_Locations = GeneralManager.GetYesCode
                    Else
                        objUser.Is_All_Locations = GeneralManager.GetNoCode
                    End If
                Else
                    objUser.Is_All_Locations = GeneralManager.GetNoCode
                End If


                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_All_Companies")) Then
                    If sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_All_Companies")) = True Then
                        objUser.Is_All_Companies = GeneralManager.GetYesCode
                    Else
                        objUser.Is_All_Companies = GeneralManager.GetNoCode
                    End If
                Else
                    objUser.Is_All_Companies = GeneralManager.GetNoCode
                End If


                If objUser.Is_Active = True Then
                    objUser.Status_User = GeneralManager.GetStatusActive
                Else
                    objUser.Status = GeneralManager.GetStatusInactive
                End If
                objUser.Section_ID = Standard3Manager.GetUserObjectProperty().Section_ID

                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If

            End While

            sqlReader.Close()

            '---user group
            If Not objUser Is Nothing Then
                sqlCmd.CommandText = <string>
          SELECT a.*,
            b.Description,
            <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, "User_Role", "Description_Local", rObjMessage), "b.Description_Local", "b.Description") %> as Remark 
          FROM User_Account_Role<%= rStrSourceTableType %> a
            LEFT JOIN User_Role b ON a.User_Role_ID = b.User_Role_ID 
          WHERE a.User_ID = @user_id
          and a.Is_Active = 1
          and b.Is_Active = 1
          ORDER by b.Description
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserGroup = New Standard3.UserGroup()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_Role_ID")) Then objItem.Account_Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_Role_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then objItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Role_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Role_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserGroupList.Add(objItem)
                End While

            End If

            sqlReader.Close()

            If Not objUser Is Nothing And objOptionalField.User_CompGroup_Exists Then
                sqlCmd.CommandText = <string>
          SELECT a.*    , b.Description     
          FROM User_Account_CompGroup<%= rStrSourceTableType %> a
        LEFT JOIN SYS_Code b on a.CLSCompany_Group = b.code_ID and b.Type = 'COMPANYGROUP'
           WHERE a.User_ID = @user_id
          and a.Is_Active = 1
          
     
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserCompGroup = New Standard3.UserCompGroup()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_CompGroup_ID")) Then objItem.Account_CompGroup_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_CompGroup_ID"))

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_Group")) Then objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("CLSCompany_Group"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserCompGroupList.Add(objItem)
                End While

                sqlReader.Close()

            End If

            If Not objUser Is Nothing And objOptionalField.User_AssetGroup_Exists Then
                sqlCmd.CommandText = <string>
          SELECT a.*,
            b.Description          
          FROM User_Account_AssetGroup<%= rStrSourceTableType %> a
            LEFT JOIN Master_AssetGroup b ON a.AssetGroup_ID = b.AssetGroup_ID 
          WHERE a.User_ID = @user_id
          and a.Is_Active = 1
          and b.Is_Active = 1
          ORDER by b.Description
          
     
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserAssetGroup = New Standard3.UserAssetGroup()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_AssetGroup_ID")) Then objItem.Account_AssetGroup_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_AssetGroup_ID"))

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AssetGroup_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("AssetGroup_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserAssetGroupList.Add(objItem)
                End While

                sqlReader.Close()

            End If

            If Not objUser Is Nothing And objOptionalField.User_ItemGroup_Exists Then
                sqlCmd.CommandText = <string>
          SELECT a.*,
            b.Description          
          FROM User_Account_Group<%= rStrSourceTableType %> a
            LEFT JOIN Master_Group b ON a.Group_ID = b.Group_ID 
          WHERE a.User_ID = @user_id
          and a.Is_Active = 1
          and b.Is_Active = 1
          ORDER by b.Description
          
     
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserItemGroup = New Standard3.UserItemGroup()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_Group_ID")) Then objItem.Account_ItemGroup_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_Group_ID"))

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Group_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserItemGroupList.Add(objItem)
                End While

                sqlReader.Close()

            End If

            If Not objUser Is Nothing And objOptionalField.User_AssetCategory_Exists Then
                sqlCmd.CommandText = <string>
          SELECT a.*,
            b.Description          
          FROM User_Account_AssetCategory<%= rStrSourceTableType %> a
            LEFT JOIN Master_AssetCategory b ON a.AssetCategory_ID = b.AssetCategory_ID 
          WHERE a.User_ID = @user_id
          and a.Is_Active = 1
          and b.Is_Active = 1
          ORDER by b.Description
          
     
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserAssetCategory = New Standard3.UserAssetCategory()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_AssetCategory_ID")) Then objItem.Account_AssetCategory_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_AssetCategory_ID"))

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AssetCategory_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("AssetCategory_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserAssetCategoryList.Add(objItem)
                End While

                sqlReader.Close()

            End If

            If Not objUser Is Nothing And objOptionalField.User_Location_Exists Then
                sqlCmd.CommandText = <string>

           SELECT a.*,
            case when b.User_ID is null then 'N' else 'Y' end  LocationValue, b.User_Account_Location_ID , b.Active_From, b.Active_Until       
          FROM Master_Location a
            LEFT JOIN User_Account_Location<%= rStrSourceTableType %> b ON a.Location_ID = b.Location_ID and b.Is_Active = 1 and b.User_ID = @user_id
          WHERE a.Is_Active = 1
          order by a.Description
          
     
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserLocation = New Standard3.UserLocation()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_Location_ID")) Then objItem.Account_Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_Location_ID"))

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Location_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Location_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LocationValue")) Then objItem.Location_Value = sqlReader.GetString(sqlReader.GetOrdinal("LocationValue"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Parent_ID")) Then objItem.Parent_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Parent_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserLocationList.Add(objItem)
                End While

                sqlReader.Close()

            End If



            If Not objUser Is Nothing And objOptionalField.User_Company_Exists Then
                sqlCmd.CommandText = <string>
          SELECT a.*, b.CLSCompany_Name     
          FROM User_Account_Company<%= rStrSourceTableType %> a
        LEFT JOIN Master_Company b on a.Company_ID = b.CLSCompany_ID
           WHERE a.User_ID = @user_id
          and a.Is_Active = 1
          
     
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As Standard3.UserCompany = New Standard3.UserCompany()

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_Company_ID")) Then objItem.Account_ItemCompany_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_Company_ID"))

                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Company_ID"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_Name")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("CLSCompany_Name"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    objUser.UserCompanyList.Add(objItem)
                End While

                sqlReader.Close()

            End If

            If Not objUser Is Nothing Then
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

    Public Shared Function GetUserByLoginID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrLoginUserID As String, ByRef rObjMessage As MessageObject) As Standard3

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnLoginUserIDColumnExists As Boolean = True
        blnLoginUserIDColumnExists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            strSQL = <string>

     
        SELECT a.User_ID, a.Login_User_ID, a.Emp_ID, a.User_Name, a.Password, a.Job_Title, 
          a.Email, a.Email_Authentication, a.URL,  a.Mobile_No, a.Phone_No, 
          a.Is_Active, a.Active_From, a.Active_Until, a.Culture_ID, 
          a.HR_Authentication, a.HR_Com_Loc, a.HR_Department, 
          a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date,
          <%= IIf(objOptionalField.Dept_Approver_Emp_ID_Exists = True, "a.Dept_Approver_Emp_ID ", "''") %>  AS Dept_Approver_Emp_ID
          <%= IIf(rStrSourceTableType = GeneralManager.GetTemporaryTable, ",a.Effective_Date ", "") %>
            FROM User_Account<%= rStrSourceTableType %> a
         WHERE a.Login_User_ID = @login_user_ID
           <%= IIf(objOptionalField.Company_Code_Exists = True, "  AND a.Company_Code = @company_code ", "") %>

                     </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@login_user_ID", rStrLoginUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", "en-us")
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            While sqlReader.Read()
                objUser = New Standard3()
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Job_Title")) Then objUser.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("Job_Title"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("URL")) Then objUser.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("URL"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Mobile_No")) Then objUser.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("Mobile_No"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Phone_No")) Then objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUser.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetInt32(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Created_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Modified_By")) Then objUser.LastUpdated_By = sqlReader.GetInt32(sqlReader.GetOrdinal("Modified_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Modified_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Modified_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Approver_Emp_ID")) Then objUser.Dept_Approver_Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Approver_Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Culture_ID")) Then objUser.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_ID"))

                objUser.Section_ID = Standard3Manager.GetUserObjectProperty().Section_ID

                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If

            End While

            sqlReader.Close()

            ''---user group
            'If Not objUser Is Nothing Then
            '  sqlCmd.CommandText = <string>
            '    SELECT a.*,
            '      b.Description          
            '    FROM User_Account_Role<%= rStrSourceTableType %> a
            '      LEFT JOIN User_Role b ON a.User_Role_ID = b.User_Role_ID 
            '    WHERE a.User_ID = @user_id
            '    and a.Is_Active = 1
            '    and b.Is_Active = 1
            '    ORDER by b.Description
            '  </string>.Value()
            '  sqlCmd.Parameters.AddWithValue("@user_id", objUser.User_ID)


            '  sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            '  While sqlReader.Read()
            '    Dim objItem As Standard3.UserGroup = New Standard3.UserGroup()

            '    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Account_Role_ID")) Then objItem.Account_Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Account_Role_ID"))

            '    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Role_ID")) Then objItem.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Role_ID"))
            '    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
            '    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
            '    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
            '    objUser.UserGroupList.Add(objItem)
            '  End While
            'End If

            'sqlReader.Close()

            objUser = GetUser(rStrSystemCode, rStrSourceTableType, rStrCompanyCode, objUser.User_ID, rObjMessage)

            If Not objUser Is Nothing Then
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
            strSQL = strSQL & "From   User_Account as a "
            strSQL = strSQL & strEmployeeChecking & " "
            strSQL = strSQL & "Order  By " & Standard3DB.GetUserTableSortBy("") & " "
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


    Public Shared Function GetUserRoles(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserGroup) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3.UserGroup
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of Standard3.UserGroup) = New List(Of Standard3.UserGroup)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT a.User_Role_ID, a.Description, a.Is_Active,
          a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date,
                        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, "User_Role", "Description_Local", rObjMessage), "a.Description_Local", "a.Description") %> as Remark 
        FROM User_Role a
        WHERE a.Description LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
      Order by a.Description
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New Standard3.UserGroup()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Role_ID")) Then objUser.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("User_Role_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUser.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUser.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then objUser.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                lstUser.Add(objUser)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserGroupList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUserSites(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserSite) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3.UserSite
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT a.Site_ID, a.Description, a.Is_Active,
          a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date
        FROM Master_Site a
        WHERE a.Description LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
          AND a.Is_Deleted = 0 
      Order by a.Description
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New Standard3.UserSite()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Site_ID")) Then objUser.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Site_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUser.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUser.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUser.Add(objUser)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserGroupSite"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetCompGroups(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserCompGroup) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUserCompGroup As Standard3.UserCompGroup
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUserCompGroup As List(Of Standard3.UserCompGroup) = New List(Of Standard3.UserCompGroup)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT DISTINCT a.CLSCompany_Group, a.Is_Active , b.Description 
        FROM Master_Company a
      LEFT JOIN SYS_Code b on a.CLSCompany_Group = b.code_ID and b.Type = 'COMPANYGROUP'
        WHERE a.CLSCompany_Group LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
      Order by b.Description
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUserCompGroup = New Standard3.UserCompGroup()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_Group")) Then objUserCompGroup.Code = sqlReader.GetString(sqlReader.GetOrdinal("CLSCompany_Group"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUserCompGroup.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserCompGroup.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUserCompGroup.Add(objUserCompGroup)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingCompGroups"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserCompGroup

    End Function

    Public Shared Function GetAssetGroups(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserAssetGroup) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUserAssetGroup As Standard3.UserAssetGroup
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUserAssetGroup As List(Of Standard3.UserAssetGroup) = New List(Of Standard3.UserAssetGroup)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT DISTINCT a.AssetGroup_ID, a.AssetGroup_Code, a.Description,
          a.Sequence, a.Is_Active, a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date,
          a.Location_ID 
        FROM Master_AssetGroup a
        WHERE a.Description LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
      Order by a.Description
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUserAssetGroup = New Standard3.UserAssetGroup()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AssetGroup_ID")) Then objUserAssetGroup.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("AssetGroup_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUserAssetGroup.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserAssetGroup.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUserAssetGroup.Add(objUserAssetGroup)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingAssetGroups"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserAssetGroup

    End Function

    Public Shared Function GetAssetCategories(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserAssetCategory) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUserAssetCategory As Standard3.UserAssetCategory
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUserAssetCategory As List(Of Standard3.UserAssetCategory) = New List(Of Standard3.UserAssetCategory)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        select a.AssetCategory_ID, b.Description + ' : ' + a.[Description] as AssetCategory_Description,
          a.AssetCategory_Code,  
          a.Sequence, a.Is_Active, a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date  
        from Master_AssetCategory a 
        LEFT JOIN Master_AssetGroup b on a.AssetGroup_ID = b.AssetGroup_ID
        WHERE b.Description + ' : ' + a.[Description] LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
          AND (b.Is_Active = @is_active OR @is_active IS NULL)
        Order by b.Description + ' : ' + a.[Description]
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUserAssetCategory = New Standard3.UserAssetCategory()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AssetCategory_ID")) Then objUserAssetCategory.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("AssetCategory_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AssetCategory_Description")) Then objUserAssetCategory.Description = sqlReader.GetString(sqlReader.GetOrdinal("AssetCategory_Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserAssetCategory.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUserAssetCategory.Add(objUserAssetCategory)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingAssetCategories"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserAssetCategory

    End Function

    Public Shared Function GetItemGroups(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserItemGroup) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUserItemGroup As Standard3.UserItemGroup
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUserItemGroup As List(Of Standard3.UserItemGroup) = New List(Of Standard3.UserItemGroup)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT DISTINCT a.Group_ID, a.Group_Code, a.Description,
          a.Sequence, a.Is_Active, a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date
        FROM Master_Group a
        WHERE a.Description LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
      Order by a.Description
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUserItemGroup = New Standard3.UserItemGroup()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_ID")) Then objUserItemGroup.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Group_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUserItemGroup.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserItemGroup.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUserItemGroup.Add(objUserItemGroup)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingItemGroups"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserItemGroup

    End Function

    Public Shared Function GetLocations(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserLocation) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUserLocation As Standard3.UserLocation
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUserLocation As List(Of Standard3.UserLocation) = New List(Of Standard3.UserLocation)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT DISTINCT a.Location_ID, a.Description, a.Short_Description,
          a.Location_Type, a.Parent_ID, a.[Sequence], a.Is_Active, a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date
        FROM Master_Location a
        WHERE a.Description LIKE @description
          AND (a.Is_Active = @is_active OR @is_active IS NULL)
      Order by a.Description
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUserLocation = New Standard3.UserLocation()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Location_ID")) Then objUserLocation.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Location_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUserLocation.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Parent_ID")) Then objUserLocation.Parent_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Parent_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserLocation.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUserLocation.Add(objUserLocation)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingLocations"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserLocation

    End Function

    Public Shared Function GetCompanies(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserCompany) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUserCompany As Standard3.UserCompany
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUserLocation As List(Of Standard3.UserCompany) = New List(Of Standard3.UserCompany)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        If (objSystemAccess.System_Description.ToUpper() = "AMS" Or objSystemAccess.System_Description.Contains("(MTS)")) Then
            Dim dt = AMSWebServiceManager.GetCompanyList(rObjMessage)
            For Each row As DataRow In dt.Rows
                objUserCompany = New Standard3.UserCompany()
                objUserCompany.Code = row("ID")
                objUserCompany.Description = row("Description")
                lstUserLocation.Add(objUserCompany)
            Next row

            Return lstUserLocation
        End If



        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>SELECT DISTINCT a.CLSCompany_ID, a.CLSCompany_Name, a.CLSCompany_Code, a.CLSCompany_Group,
                a.[Sequence], a.Is_Active, a.Created_By, a.Created_Date, a.Modified_By, a.Modified_Date
                FROM Master_Company a
                WHERE a.CLSCompany_Name LIKE @description
                AND (a.Is_Active = @is_active OR @is_active IS NULL) 
            </string>.Value()

            If (objSystemAccess.System_Description.ToUpper.Contains("LPS")) Then
                strSQL = strSQL + <string> and a.Is_Applicable = 1 </string>.Value()
            End If

            strSQL = strSQL + <string> Order by a.CLSCompany_Name</string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@is_active", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUserCompany = New Standard3.UserCompany()


                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_ID")) Then objUserCompany.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("CLSCompany_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_Name")) Then objUserCompany.Description = sqlReader.GetString(sqlReader.GetOrdinal("CLSCompany_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_Code")) Then objUserCompany.CompanyCode = sqlReader.GetString(sqlReader.GetOrdinal("CLSCompany_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("CLSCompany_Group")) Then objUserCompany.Group = sqlReader.GetString(sqlReader.GetOrdinal("CLSCompany_Group"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserCompany.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))

                lstUserLocation.Add(objUserCompany)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingCompanies"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserLocation

    End Function


    Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user password.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rObjUser.System_Code, rObjMessage)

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
            strSQL = strSQL & "Update User_Account" & rObjUser.Source_Table_Type & " "
            strSQL = strSQL & "Set     "
            If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
            End If
            strSQL = strSQL & "       Modified_By   = @lastupdated_by, "
            strSQL = strSQL & "       Modified_Date = getdate() "
            strSQL = strSQL & "Where   emp_id          = @emp_id  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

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

    Public Shared Sub InsertUpdateUser(ByVal rObjUser As Standard3, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user record.                                     ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim sqlReader As SqlDataReader
        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""
        Dim strList As String
        Dim strMappedCompanyCode As String = ""

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rObjUser.System_Code, rObjMessage)

        If objOptionalField.EmpCompany_Code_Exists Then
            strMappedCompanyCode = GetMappingCompanyCode(rObjUser.System_Code, rObjUser.Employee_ID, rObjMessage)
            If rObjMessage.MsgCode <> "" Then Return
        End If

        If objOptionalField.Company_ID_Exists Then
            rObjUser.Company_ID = GetMappingCompanyID(rObjUser.System_Code, rObjUser.Employee_ID, rObjMessage)
            If objOptionalField.Department_ID_Exists And rObjUser.Company_ID <> "" Then
                rObjUser.Department_ID = GetMappingDepartmentID(rObjUser.System_Code, rObjUser.Employee_ID, rObjUser.Company_ID, rObjMessage)
            End If
        End If


        If objOptionalField.User_Site_Exists Then
            Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)
            rObjUser.UserSiteList = GetMappingSitesByLocation(rObjUser.System_Code, rObjUser.Employee_ID, rObjMessage)
        End If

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

            If (rObjUser.Action = "INSERT") Then
                '------------------------------------------------------------------------------------------------
                ' INSERT
                '------------------------------------------------------------------------------------------------

                'If objOptionalField.Login_User_ID_Exists = False Then
                '  If String.IsNullOrEmpty(rObjUser.User_ID) Then rObjUser.User_ID = rObjUser.Employee_ID
                'Else
                '  If String.IsNullOrEmpty(rObjUser.User_ID) Then rObjUser.User_ID = rObjUser.Employee_ID 'GenerateNewID(rObjUser.System_Code, rObjUser.Company_Code, "USERHEAD")
                'End If

                strSQL = ""
                If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then

                    If objOptionalField.User_Site_Exists = True Then

                        strSQL = "if exists(select top 1 1 from User_Account_Site" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_Site" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If

                    If objOptionalField.User_CompGroup_Exists = True Then
                        strSQL = "if exists(select top 1 1 from User_Account_CompGroup" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_CompGroup" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If

                    If objOptionalField.User_AssetGroup_Exists = True Then
                        strSQL = "if exists(select top 1 1 from User_Account_AssetGroup" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_AssetGroup" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If


                    If objOptionalField.User_ItemGroup_Exists = True Then
                        strSQL = "if exists(select top 1 1 from User_Account_Group" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_Group" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If

                    If objOptionalField.User_AssetCategory_Exists = True Then
                        strSQL = "if exists(select top 1 1 from User_Account_AssetCategory" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_AssetCategory" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If


                    If objOptionalField.User_Location_Exists = True Then
                        strSQL = "if exists(select top 1 1 from User_Account_Location" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_Location" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If

                    If objOptionalField.User_Company_Exists = True Then
                        strSQL = "if exists(select top 1 1 from User_Account_Company" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                        strSQL = strSQL & "Delete from User_Account_Company" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                        sqlCmd.ExecuteNonQuery()
                    End If

                    sqlCmd.Parameters.Clear()
                    strSQL = "if exists(select top 1 1 from User_Account_Role" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id )) "
                    strSQL = strSQL & "Delete from User_Account_Role" & GeneralManager.GetTemporaryTable & " where User_ID in (select User_ID from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
                    sqlCmd.ExecuteNonQuery()

                    sqlCmd.Parameters.Clear()
                    strSQL = "if exists(select top 1 1 from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id) "
                    strSQL = strSQL & "Delete from User_Account" & GeneralManager.GetTemporaryTable & " where Login_User_ID = @login_user_id "
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)

                    sqlCmd.ExecuteNonQuery()

                End If


                strSQL = ""
                strSQL = strSQL & <string>

          INSERT INTO User_Account<%= rObjUser.Source_Table_Type %> 
          (
            Login_User_ID, Emp_ID, User_Name, Password, Job_Title, Email, Email_Authentication, URL,
            Mobile_No, Phone_No, Is_Active, Active_From, Active_Until, Culture_ID, 
            HR_Authentication, HR_Com_Loc, HR_Department, 
            Created_By, Created_Date, Modified_By, Modified_Date
               <%= IIf(objOptionalField.Dept_Approver_Emp_ID_Exists = True, ", Dept_Approver_Emp_ID ", "") %>
                                      <%= IIf(objOptionalField.Company_ID_Exists = True, ", Company_ID ", "") %>
                                      <%= IIf(objOptionalField.Department_ID_Exists = True, ", Department_ID ", "") %>
                                      <%= IIf(objOptionalField.Is_All_Groups_Exists = True, ", Is_All_Groups ", "") %>
                                      <%= IIf(objOptionalField.Is_All_AssetCategories_Exists = True, ", Is_All_Categories ", "") %>
                                      <%= IIf(objOptionalField.Is_All_Locations_Exists = True, ", Is_All_Location ", "") %>
                                      <%= IIf(objOptionalField.Is_All_Companies_Exists = True, ", Is_All_Companies ", "") %>
                                      <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", Effective_Date", "") %>
          ) VALUES (
            @login_user_id, @emp_id, @user_name, @password, @job_title, @email, @email_authentication, @URL, 
            @mobile_no, @phone_no, @is_active,@active_from, @active_until,@culture_id,
            @hr_Authentication, @hr_com_loc, @hr_department,
            @created_by, GETDATE(), @lastupdated_by, GETDATE()
            <%= IIf(objOptionalField.Dept_Approver_Emp_ID_Exists = True, ", @dept_approver_emp_id  ", "") %>
                                      <%= IIf(objOptionalField.Company_ID_Exists = True, ", @company_id ", "") %>
                                      <%= IIf(objOptionalField.Department_ID_Exists = True, ", @department_id ", "") %>
                                      <%= IIf(objOptionalField.Is_All_Groups_Exists = True, ", @is_all_groups ", "") %>
                                      <%= IIf(objOptionalField.Is_All_AssetCategories_Exists = True, ", @is_all_categories ", "") %>
                                      <%= IIf(objOptionalField.Is_All_Locations_Exists = True, ", @is_all_locations ", "") %>
                                      <%= IIf(objOptionalField.Is_All_Companies_Exists = True, ", @is_all_companies ", "") %>
                                      <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", @effective_date", "") %>
          
          )

        </string>.Value()

            Else
                '------------------------------------------------------------------------------------------------
                ' UPDATE
                '------------------------------------------------------------------------------------------------


                strSQL = <string>

          UPDATE User_Account<%= rObjUser.Source_Table_Type %> 
          SET Login_User_ID = @login_user_id,
              Emp_ID        = @emp_id,
              User_Name     = @user_name, 
              Job_Title     = @job_title,
              Email         = @email, 
              Email_Authentication = @email_authentication,
              URL           = @url,
              Mobile_No     = @mobile_no,
              Phone_No      = @phone_no,
              Is_Active     = @is_active, 
              Active_From   = @active_from,
              Active_Until  = @active_until,
              Culture_ID    = @culture_id,
              <%= IIf(objOptionalField.Dept_Approver_Emp_ID_Exists = True, "Dept_Approver_Emp_ID = @dept_approver_emp_id , ", "") %>
                             <%= IIf(objOptionalField.Company_ID_Exists = True, "Company_ID = @company_id , ", "") %>
                             <%= IIf(objOptionalField.Department_ID_Exists = True, "Department_ID = @department_id , ", "") %>
                             <%= IIf(objOptionalField.Is_All_Groups_Exists = True, "Is_All_Groups = @is_all_groups , ", "") %>
                             <%= IIf(objOptionalField.Is_All_AssetCategories_Exists = True, "Is_All_Categories = @is_all_categories , ", "") %>
                             <%= IIf(objOptionalField.Is_All_Locations_Exists = True, "Is_All_Location = @is_all_locations , ", "") %>
                             <%= IIf(objOptionalField.Is_All_Companies_Exists = True, "Is_All_Companies = @is_all_companies , ", "") %>
                             <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), "Effective_Date = @effective_date , ", "") %>
              Modified_By = @lastupdated_by,
              Modified_Date = GETDATE()
              
          WHERE User_ID = @user_id
     
                 </string>.Value()


            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
            sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)


            sqlCmd.Parameters.AddWithValue("@job_title", rObjUser.Job_Title)
            sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
            sqlCmd.Parameters.AddWithValue("@email_authentication", rObjUser.Email_Authentication)
            sqlCmd.Parameters.AddWithValue("@url", rObjUser.Navigate_URL)
            sqlCmd.Parameters.AddWithValue("@mobile_no", rObjUser.Mobile_No)
            sqlCmd.Parameters.AddWithValue("@phone_no", rObjUser.Phone_No)

            sqlCmd.Parameters.AddWithValue("@hr_Authentication", "0")
            sqlCmd.Parameters.AddWithValue("@hr_com_loc", "")
            sqlCmd.Parameters.AddWithValue("@hr_department", "")

            sqlCmd.Parameters.AddWithValue("@is_active", rObjUser.Is_Active)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_From)))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))

            sqlCmd.Parameters.AddWithValue("@culture_id", rObjUser.Culture_Code)


            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))
            sqlCmd.Parameters.AddWithValue("@dept_approver_emp_id", rObjUser.Dept_Approver_Emp_ID)

            sqlCmd.Parameters.AddWithValue("@company_id", rObjUser.Company_ID)
            sqlCmd.Parameters.AddWithValue("@department_id", rObjUser.Department_ID)

            If rObjUser.Is_All_Groups = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@is_all_groups", 1)
            Else
                sqlCmd.Parameters.AddWithValue("@is_all_groups", 0)
            End If

            If rObjUser.Is_All_AssetCategories = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@is_all_categories", 1)
            Else
                sqlCmd.Parameters.AddWithValue("@is_all_categories", 0)
            End If

            If rObjUser.Is_All_Companies = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@is_all_companies", 1)
            Else
                sqlCmd.Parameters.AddWithValue("@is_all_companies", 0)
            End If


            If rObjUser.Is_All_Locations = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@is_all_locations", 1)
            Else
                sqlCmd.Parameters.AddWithValue("@is_all_locations", 0)
            End If

            sqlCmd.ExecuteNonQuery()


            If (rObjUser.Action = "INSERT") Then
                strSQL = <string>

     
        SELECT a.User_ID FROM User_Account<%= rObjUser.Source_Table_Type %> a
         WHERE a.Login_User_ID = @login_user_ID
          
                 </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@login_user_ID", rObjUser.User_Login_ID)
                sqlCmd.Parameters.AddWithValue("@culture_code", "en-us")
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

                While sqlReader.Read()
                    rObjUser.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("User_ID"))

                End While
                sqlReader.Close()
            End If

            '---------------------------------------------------------------------------------------------------
            ' save user group
            '---------------------------------------------------------------------------------------------------
            strList = ""
            For Each objItem As Standard3.UserGroup In rObjUser.UserGroupList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_Role<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND User_Role_ID = @code) 
          UPDATE User_Account_Role<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND User_Role_ID = @code 
        ELSE 
          INSERT INTO User_Account_Role<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            User_Role_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            strSQL = <string>
        DELETE User_Account_Role<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND User_Role_ID NOT IN(''<%= strList %>)
               </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()



            '----------------------- save User Account site ------------------


            strList = ""
            For Each objItem As Standard3.UserSite In rObjUser.UserSiteList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_Site<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND Site_ID = @code) 
          UPDATE User_Account_Site<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND Site_ID = @code 
        ELSE 
          INSERT INTO User_Account_Site<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            Site_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            If objOptionalField.User_Site_Exists = True Then
                strSQL = <string>
        DELETE User_Account_Site<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND Site_ID NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()
            End If


            '------------------------------------------------------




            '----------------------- save User Account CompGroup ------------------


            strList = ""
            For Each objItem As Standard3.UserCompGroup In rObjUser.UserCompGroupList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_CompGroup<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND CLSCompany_Group = @code) 
          UPDATE User_Account_CompGroup<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND CLSCompany_Group = @code 
        ELSE 
          INSERT INTO User_Account_CompGroup<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            CLSCompany_Group, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            If objOptionalField.User_CompGroup_Exists = True Then

                strSQL = <string>
        DELETE User_Account_CompGroup<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND CLSCompany_Group NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()

            End If
            '------------------------------------------------------





            '----------------------- save User Account Asset Group ------------------


            strList = ""
            For Each objItem As Standard3.UserAssetGroup In rObjUser.UserAssetGroupList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_AssetGroup<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND AssetGroup_ID = @code) 
          UPDATE User_Account_AssetGroup<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND AssetGroup_ID = @code 
        ELSE 
          INSERT INTO User_Account_AssetGroup<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            AssetGroup_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            If objOptionalField.User_AssetGroup_Exists = True Then


                strSQL = <string>
        DELETE User_Account_AssetGroup<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND AssetGroup_ID NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()
            End If
            '------------------------------------------------------





            '----------------------- save User Account Item Group ------------------


            strList = ""
            For Each objItem As Standard3.UserItemGroup In rObjUser.UserItemGroupList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_Group<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND Group_ID = @code) 
          UPDATE User_Account_Group<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND Group_ID = @code 
        ELSE 
          INSERT INTO User_Account_Group<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            Group_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            If objOptionalField.User_ItemGroup_Exists = True Then


                strSQL = <string>
        DELETE User_Account_Group<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND Group_ID NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()
            End If
            '------------------------------------------------------



            '----------------------- save User Asset Category Group ------------------


            strList = ""
            For Each objItem As Standard3.UserAssetCategory In rObjUser.UserAssetCategoryList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_AssetCategory<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND AssetCategory_ID = @code) 
          UPDATE User_Account_AssetCategory<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND AssetCategory_ID = @code 
        ELSE 
          INSERT INTO User_Account_AssetCategory<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            AssetCategory_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            If objOptionalField.User_AssetCategory_Exists = True Then


                strSQL = <string>
        DELETE User_Account_AssetCategory<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND AssetCategory_ID NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()
            End If
            '------------------------------------------------------


            '----------------------- save User Location ------------------


            strList = ""
            For Each objItem As Standard3.UserLocation In rObjUser.UserLocationList
                If objItem.Location_Value.ToUpper = "Y" Then
                    strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_Location<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND Location_ID = @code) 
          UPDATE User_Account_Location<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND Location_ID = @code 
        ELSE 
          INSERT INTO User_Account_Location<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            Location_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                    sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                    sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                    sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                    sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                    sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                    sqlCmd.ExecuteNonQuery()

                    strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
                End If

            Next

            If objOptionalField.User_Location_Exists = True Then


                strSQL = <string>
        DELETE User_Account_Location<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND Location_ID NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()
            End If
            '------------------------------------------------------



            '----------------------- save User Account Company ------------------


            strList = ""
            For Each objItem As Standard3.UserCompany In rObjUser.UserCompanyList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Account_Company<%= rObjUser.Source_Table_Type %> WHERE  User_ID = @user_id AND Company_ID = @code) 
          UPDATE User_Account_Company<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until,
            Is_Active = @is_active, 
            Modified_By = @created_by, 
            Modified_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND Company_ID = @code 
        ELSE 
          INSERT INTO User_Account_Company<%= rObjUser.Source_Table_Type %>
          ( 
            User_ID, 
            Company_ID, 
            Active_From, 
            Active_Until,
            Is_Active, 
            Created_By, 
            Created_Date, 
            Modified_By, 
            Modified_Date 
          ) VALUES ( 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @is_active,
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
                sqlCmd.Parameters.AddWithValue("@is_active", GeneralManager.GetTrueBoolean)
                sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
                sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
            Next

            If objOptionalField.User_Company_Exists = True Then

                strSQL = <string>
        DELETE User_Account_Company<%= rObjUser.Source_Table_Type %>  
        WHERE  
           User_ID = @user_id 
          AND Company_ID NOT IN(''<%= strList %>)
               </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()

            End If
            '------------------------------------------------------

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

    Public Shared Sub DeleteUser(ByVal rObjUser As Standard3, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rObjUser.System_Code, rObjMessage)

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

                If objOptionalField.User_Site_Exists = True Then
                    strSQL = strSQL & <string>
                   
          DELETE User_Account_Site<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
           
                 </string>.Value() & strSQL
                End If

                If objOptionalField.User_CompGroup_Exists = True Then
                    strSQL = strSQL & <string>
                   
          DELETE User_Account_CompGroup<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
           
                 </string>.Value() & strSQL
                End If

                If objOptionalField.User_AssetGroup_Exists = True Then
                    strSQL = strSQL & <string>
                   
          DELETE User_Account_AssetGroup<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
           
                 </string>.Value() & strSQL
                End If

                If objOptionalField.User_AssetCategory_Exists = True Then
                    strSQL = strSQL & <string>
                   
          DELETE User_Account_AssetCategory<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
           
                 </string>.Value() & strSQL
                End If

                If objOptionalField.User_ItemGroup_Exists = True Then
                    strSQL = strSQL & <string>
                   
          DELETE User_Account_Group<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
           
                 </string>.Value() & strSQL
                End If

                If objOptionalField.User_Company_Exists = True Then
                    strSQL = strSQL & <string>
                   
          DELETE User_Account_Company<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
           
                 </string>.Value() & strSQL
                End If


                strSQL = strSQL & <string>
                   
          DELETE User_Account_Role<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
             
          DELETE User_Account<%= rObjUser.Source_Table_Type %>
          WHERE 
             User_ID = @user_id 
      
                 </string>.Value()



                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()

            Else

                Dim objUserTemp As Standard3 = GetUser(rObjUser.System_Code, "", rObjUser.Company_Code, rObjUser.User_ID, Nothing)
                objUserTemp.Action = "INSERT"
                objUserTemp.Status = rObjUser.Status
                objUserTemp.Is_Active = GeneralManager.GetFalseBoolean
                objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable()
                objUserTemp.Effective_Date = rObjUser.Effective_Date
                objUserTemp.Effective_Time = rObjUser.Effective_Time
                InsertUpdateUser(objUserTemp, Nothing)

            End If

            trnSQL.Commit()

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

    Public Shared Sub UpdateUserPassword(ByVal rObjUser As Standard3, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user password.                                           ---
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

            If rBlnSendEmail = False Then
                strSQL = ""
                strSQL = strSQL & "Update User_Account "
                strSQL = strSQL & "Set    Password         = @password "
                strSQL = strSQL & "Where  User_ID          = @user_id "
            Else
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_Account "
                strSQL = strSQL & "Set    Password         = @password, "
                strSQL = strSQL & "       Modified_By   = @lastupdated_by, "
                strSQL = strSQL & "       Modified_Date = getdate() "
                strSQL = strSQL & "Where  User_ID          = @user_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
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



    Public Shared Sub UpdateUserStatus(ByVal rObjUser As Standard3, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user status.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rObjUser.System_Code, rObjMessage)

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
            strSQL = <string>

        UPDATE User_Account
        SET Is_Active = @is_active,
        Modified_By = @lastupdated_by
        Modified_Date = GETDATE()
        WHERE User_ID = @user_id
     

               </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@is_active", rObjUser.Is_Active)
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

    Public Shared Function CheckLoginUserIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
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

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Login_User_ID'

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

    Public Shared Function CheckDeptCodeColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckDeptCodeColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Dept_Code'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckDeptCodeColumnExists = True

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

        Return CheckDeptCodeColumnExists

    End Function

    Public Shared Function CheckDeptIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckDeptIDColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Department_ID'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckDeptIDColumnExists = True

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

        Return CheckDeptIDColumnExists

    End Function

    Public Shared Function CheckJobTitleColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckJobTitleColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Job_Title'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckJobTitleColumnExists = True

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

        Return CheckJobTitleColumnExists

    End Function

    Public Shared Function CheckEmailAuthenticationColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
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

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Email_Authentication'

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

    Public Shared Function CheckMobileNoColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckMobileNoColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Mobile_No'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckMobileNoColumnExists = True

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

        Return CheckMobileNoColumnExists

    End Function

    Public Shared Function CheckPhoneNoColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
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

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Phone_No'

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

    Public Shared Function CheckCultureCodeColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckCultureCodeColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Culture_Code'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckCultureCodeColumnExists = True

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

        Return CheckCultureCodeColumnExists

    End Function

    Public Shared Function CheckEmpCompanyCodeColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether EmpCompany_Code exists.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckEmpCompanyCodeColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'EmpCompany_Code'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckEmpCompanyCodeColumnExists = True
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

        Return CheckEmpCompanyCodeColumnExists

    End Function

    Public Shared Function CheckCompanyCodeColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether EmpCompany_Code exists.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckCompanyCodeColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Company_Code'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckCompanyCodeColumnExists = True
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

        Return CheckCompanyCodeColumnExists

    End Function


    Public Shared Function CheckCompanyIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether EmpCompany_Code exists.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckCompanyIDColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Company_ID'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckCompanyIDColumnExists = True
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

        Return CheckCompanyIDColumnExists

    End Function


    Public Shared Function CheckDeptApproverEmpIDExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckDeptApproverEmpIDExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Account' AND COLUMN_NAME = 'Dept_Approver_Emp_ID'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckDeptApproverEmpIDExists = True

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

        Return CheckDeptApproverEmpIDExists

    End Function


    Public Shared Function CheckOptionalColumnExists(ByVal rStrSystemCode As String, ByVal rStrTableName As String, ByVal rStrColumnName As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckOptionalColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        If (objSystemAccess.System_Description.ToUpper() = "AMS" Or objSystemAccess.System_Description.Contains("(MTS)")) Then
            If (rStrTableName = "User_Account" And rStrColumnName = "Is_All_Location") Then
                Return False
            End If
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


    Public Shared Function CheckOptionalTableExists(ByVal rStrSystemCode As String, ByVal rStrTableName As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckOptionalTableExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        If (objSystemAccess.System_Description.ToUpper() = "AMS" Or objSystemAccess.System_Description.Contains("(MTS)")) Then
            If (rStrTableName = "User_Account_CompGroup" Or rStrTableName = "User_Account_Location") Then
                Return False
            End If
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @table_name

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@table_name", rStrTableName)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckOptionalTableExists = True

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

        Return CheckOptionalTableExists

    End Function

    Public Shared Function GetMappingCompanyCode(ByVal rStrSystemCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section get the mapping company code from CDG.Master_Code                ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strCode As String = ""
        Dim sqlReader As SqlDataReader
        Dim objSystemAccess As SystemAccess

        Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
        Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(objEmp.OrgStruct_Code, rObjMessage)

        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>
        SELECT Code FROM Master_Code WHERE Section_Code='EMPCOMPANY' And UAM_Code = @uam_code
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@uam_code", objOrgStruct.Short_Name)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            If sqlReader.Read() Then
                strCode = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                sqlReader.Close()
            Else
                sqlReader.Close()
                'show user err msg
                rObjMessage.MsgCode = "GettingMappingCompanyCode"
                rObjMessage.MsgType = "E"
                'insert new company to CDG
                sqlCmd.CommandText = "spInsertEmpCompany"
                sqlCmd.CommandType = CommandType.StoredProcedure
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@CompanyShortName ", objOrgStruct.Short_Name)
                sqlCmd.Parameters.AddWithValue("@CompanyDescription", objOrgStruct.OrgStruct_Desc)
                sqlCmd.ExecuteNonQuery()

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingMappingCompanyCode"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strCode

    End Function


    Public Shared Function GetLocationID(ByVal rStrSystemCode As String, ByVal strLocationDescription As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section get the mapping company code from OAS.Location               ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strCode As String = ""
        Dim sqlReader As SqlDataReader
        Dim objSystemAccess As SystemAccess

        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>
        SELECT Location_ID FROM [Master_Room_Location] WHERE Description=@description And Is_Deleted = 0 and Is_Active = 1
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", strLocationDescription)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            If sqlReader.Read() Then
                strCode = sqlReader.GetInt32(sqlReader.GetOrdinal("Location_ID"))
                sqlReader.Close()
            Else
                sqlReader.Close()
            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingLocationID"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strCode

    End Function


    Public Shared Function GetMappingCompanyID(ByVal rStrSystemCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section get the mapping company code from CDG.Master_Code                ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strCode As String = ""
        Dim sqlReader As SqlDataReader
        Dim objSystemAccess As SystemAccess

        Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
        Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(objEmp.OrgStruct_Code, rObjMessage)

        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>
        SELECT Company_ID FROM Master_Company WHERE Company_Name=@company_name And Is_Deleted = 0 and Is_Active = 1
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_name", objOrgStruct.OrgStruct_Desc)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            If sqlReader.Read() Then
                strCode = sqlReader.GetInt32(sqlReader.GetOrdinal("Company_ID"))
                sqlReader.Close()
            Else
                sqlReader.Close()


            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingMappingCompanyID"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strCode

    End Function
    Public Shared Sub InsertDepartment(ByVal rObjUser As Standard3, ByVal rStrDepartmentDescription As String, ByVal rIntCompanyID As Integer, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user status.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objOptionalField As Standard3
        objOptionalField = GetOptionalFieldStatus(rObjUser.System_Code, rObjMessage)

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
            strSQL = <string>

                 Insert into Master_Department (Description,Company_ID,Is_Active,Is_Deleted,Created_By,Created_Date,Modified_By,Modified_Date)
      VALUES (@description,@company_id,1,0,@created_by,GETDATE(),@modified_by,GETDATE())
    

               </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@description", rStrDepartmentDescription)
            sqlCmd.Parameters.AddWithValue("@company_id", rIntCompanyID)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@modified_by", rObjUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As Exception
            trnSQL.Rollback()
            rObjMessage.MsgCode = "InsertingDepartment"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub


    Public Shared Function GetMappingDepartmentID(ByVal rStrSystemCode As String, ByVal rStrEmpID As String, ByVal rStrCompanyID As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section get the mapping company code from CDG.Master_Code                ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strCode As String = ""
        Dim sqlReader As SqlDataReader
        Dim objSystemAccess As SystemAccess

        Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
        Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(objEmp.OrgStruct_Code, rObjMessage)

        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>
        select * from Master_Department
        where Description = @dept_description and Company_ID in (Select Company_ID from Master_Company where Company_Name = @company_name)
        and Is_Deleted = 0 and Is_Active = 1
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_name", objOrgStruct.OrgStruct_Desc)
            sqlCmd.Parameters.AddWithValue("@dept_description", objEmp.Department_Desc)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            If sqlReader.Read() Then
                strCode = sqlReader.GetInt32(sqlReader.GetOrdinal("Department_ID"))
                sqlReader.Close()
            Else
                sqlReader.Close()
                strSQL = <string>

                 Insert into Master_Department (Description,Company_ID,Is_Active,Is_Deleted,Created_By,Created_Date,Modified_By,Modified_Date)
      VALUES (@description,@company_id,1,0,@created_by,GETDATE(),@modified_by,GETDATE())
    

               </string>.Value()
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@description", objEmp.Department_Desc)
                sqlCmd.Parameters.AddWithValue("@company_id", rStrCompanyID)
                sqlCmd.Parameters.AddWithValue("@created_by", 1)
                sqlCmd.Parameters.AddWithValue("@modified_by", 1)
                sqlCmd.ExecuteNonQuery()



                strSQL = <string>
        select * from Master_Department
        where Description = @dept_description and Company_ID in (Select Company_ID from Master_Company where Company_Name = @company_name)
        and Is_Deleted = 0 and Is_Active = 1
      </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_name", objOrgStruct.OrgStruct_Desc)
                sqlCmd.Parameters.AddWithValue("@dept_description", objEmp.Department_Desc)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                If sqlReader.Read() Then
                    strCode = sqlReader.GetInt32(sqlReader.GetOrdinal("Department_ID"))
                    sqlReader.Close()
                End If
            End If



        Catch ex As Exception
            rObjMessage.MsgCode = "GettingMappingDepartmentID"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strCode

    End Function


    Public Shared Function RemoveDigits(ByVal rStrInitial As String) As String
        Dim nonNumericCharacters As New System.Text.RegularExpressions.Regex("[\d]")
        Dim numericOnlyString As String = nonNumericCharacters.Replace(rStrInitial, String.Empty)
        Return numericOnlyString
    End Function

    Public Shared Function GetMappingSites(ByVal rStrSystemCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As List(Of Standard3.UserSite)

        '-----------------------------------------------------------------------------------------
        '---  1. This section get the mapping company code from CDG.Master_Code                ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)
        Dim sqlReader As SqlDataReader
        Dim objSystemAccess As SystemAccess



        Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
        Dim strUAMSiteMap = GeneralManager.Items("UAM_SITE_MAP") 'UAM SG=ICOF-,MMH-,MXM-,ISC-,IS-|UAM Malaysia=ICOF,MM,MMOF|UAM Vietnam=IVN-|UAM Europe=CAMP-,CAMP-T,IGER-,IMBI-,MCB-,MCS-,MIB-,MIB-T,MSCH-,MSCH-T
        Dim strInstance As String = ""
        Dim arrUAMSiteMap = strUAMSiteMap.Split("|")
        For Each strItem In arrUAMSiteMap
            Dim strCheck As String = strItem & ","
            If strCheck.Contains(RemoveDigits(objEmp.Employee_ID) & ",") Then
                Dim arr1 = strItem.Split("=")
                strInstance = arr1(0)
                If arr1(0) = "UAM SG" Then strInstance = "UAM"
                Exit For
            End If
        Next



        Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(objEmp.OrgStruct_Code, rObjMessage)
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)


        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = " select * from master_site where Uam_site_code + ',' like @uam_code "

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@uam_code", IIf(strInstance = "", DBNull.Value, "%" & strInstance & "%"))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            If sqlReader.Read() Then
                Dim objUserSite As Standard3.UserSite = New Standard3.UserSite

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Site_ID")) Then objUserSite.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Site_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Site_ID")) Then objUserSite.Account_Site_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Site_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUserSite.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserSite.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))
                lstUserSite.Add(objUserSite)
                sqlReader.Close()
            Else
                sqlReader.Close()
                'show user err msg
                rObjMessage.MsgCode = "GettingMappingSites"
                rObjMessage.MsgType = "E"

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingMappingSites"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserSite

    End Function


    Public Shared Function GetMappingSitesByLocation(ByVal rStrSystemCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As List(Of Standard3.UserSite)

        '-----------------------------------------------------------------------------------------
        '---  1. This section get the mapping company code from CDG.Master_Code                ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)
        Dim sqlReader As SqlDataReader
        Dim objSystemAccess As SystemAccess

        Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = " SELECT distinct a.Site_ID, b.Description, b.Is_Active  "
            strSQL = strSQL & " from [Master_Room_Location] a "
            strSQL = strSQL & " LEFT JOIN Master_Site b on a.Site_ID = b.Site_ID "
            strSQL = strSQL & " Where a.Location_ID = @location_id "

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@location_id", objEmp.Location_Code)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
            If sqlReader.Read() Then
                Dim objUserSite As Standard3.UserSite = New Standard3.UserSite

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Site_ID")) Then objUserSite.Code = sqlReader.GetInt32(sqlReader.GetOrdinal("Site_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Site_ID")) Then objUserSite.Account_Site_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Site_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUserSite.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Is_Active")) Then objUserSite.Is_Active = sqlReader.GetBoolean(sqlReader.GetOrdinal("Is_Active"))
                lstUserSite.Add(objUserSite)
                sqlReader.Close()
            Else
                sqlReader.Close()
                'show user err msg
                rObjMessage.MsgCode = "GettingMappingSites"
                rObjMessage.MsgType = "E"

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingMappingSites"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserSite

    End Function
#End Region

#Region "Master Public Functions"




    Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByVal rStrType As String, ByRef rObjMessage As MessageObject) As DataSet

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlDa As SqlDataAdapter
        Dim ds As DataSet = New DataSet()
        Dim strSql As String

        Dim blnLoginUserIDColumnExists As Boolean = True
        blnLoginUserIDColumnExists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSql = <string>
        SELECT a.Code_ID as Code, a.Description 
        FROM <%= rStrSourceTable %> AS a 
        WHERE a.Is_Active = 1
          <%= IIf(rStrSourceTable = "SYS_Code", " AND a.Type = @type ", "  ") %>
        ORDER by 2 

      </string>.Value()
            '------------------------------------------------------------------------------------------------



            sqlCmd.CommandText = strSql
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@type", rStrType)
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

    Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------
        Return ""
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstStandard3User As List(Of Standard3) = New List(Of Standard3)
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