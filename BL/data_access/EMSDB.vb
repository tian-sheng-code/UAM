Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports WebApiUtilities
Imports RestSharp
Imports Newtonsoft.Json
Imports System.ComponentModel



Public Class EMSDB
    Inherits BaseUserDB

#Region "Private Functions"


#End Region

#Region "Public Functions"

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

    Private Shared Sub ResetCredentialSession(objSystemAccess As SystemAccess)

        If WebApiManager.SessionExpired Or WebApiManager.ClientId <> objSystemAccess.EMS_Api_Client_Id Then
            WebApiManager.ConfigureWebApiClientCredentials(objSystemAccess.EMS_Api_Token_URL, "UAM", objSystemAccess.EMS_Api_Client_Id, objSystemAccess.EMS_Api_Client_Secret)
        End If

    End Sub

    Public Shared Function GetSAPCoA_Company(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetRoles                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim rtn As New List(Of SystemAccess)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                objSystemAccess.EMS_Api_URL = objSystemAccess.EMS_Api_URL.Replace("EMSWeb_Api", "E1MasterWeb_Api")

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "/BUCoAs/GetCoABU/", Method.GET, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, Nothing).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of List(Of CoABU))(data.ToString())

                    For Each bu In Results
                        Dim sy As New SystemAccess
                        sy.OrgStruct_Code = bu.Code
                        sy.OrgStruct_Desc = bu.Code
                        rtn.Add(sy)
                    Next

                Else
                    rObjMessage = ShowHttpReqestStatusInfo("GetSAPCoA_Company", objSystemAccess.EMS_Api_URL + "api/BUCoAs/GetCoABU/" + objSystemAccess.EMS_Project_Code)
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "GetSAPCoA_Company"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return rtn

    End Function


    Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of AuthCodeSectionSetupDTO) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetRoles                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim lstEMS As List(Of AuthCodeSectionSetupDTO) = New List(Of AuthCodeSectionSetupDTO)

        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                'Dim oauth As New OAuthHelper()

                'Dim ok As Boolean = oauth.GetOAuthToken(
                '    "https://Oauth.musimmas.com/jwtToken",
                '    "client_credentials",
                '    "UAM",
                '    String.Empty,
                '   objSystemAccess.EMS_Api_Client_Id,
                '     "pzW;=YxSzu^+!TZ"
                ')

                'If ok Then
                '    Console.WriteLine("AccessToken: " & oauth.AccessToken)
                '    Console.WriteLine("RefreshToken: " & oauth.RefreshToken)
                'Else
                '    Console.WriteLine("Error: " & oauth.LastErrorContent)
                'End If



                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/GetRoleAndSettings/" + objSystemAccess.EMS_Project_Code, Method.GET, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, Nothing).Result



                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of List(Of AuthCodeSectionSetupDTO))(data.ToString())
                    lstEMS = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("GetRoleAndSettings", objSystemAccess.EMS_Api_URL + "External/GetRoleAndSettings/" + objSystemAccess.EMS_Project_Code)
                End If

                Using (AppMonLogging.StepWithProfiler("EMS", "EMS_GetRoles", objSystemAccess))


                End Using
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetRoles"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstEMS

    End Function

    Public Shared Function GetIndividualRoles(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of ProjectIndividualRole) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetIndividualRoles                                                                     ---
        '-----------------------------------------------------------------------------------------


        Dim lstEMS As APIResp(Of ProjectIndividualRole) = New APIResp(Of ProjectIndividualRole)



        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim req1 = New With
                {
                  .pageNo = 0,
                  .pageSize = 9999,
                  .filters = "ProjectCode =""" + objSystemAccess.EMS_Project_Code + """",
                  .columns = "Id, Code, Name",
                  .sorts = "Name"
                }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "PageProjectIndividualRole/", Method.POST, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of APIResp(Of ProjectIndividualRole))(data.ToString())
                    lstEMS = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("PageProjectIndividualRole", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetIndividualRoles"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstEMS

    End Function

    Public Shared Function GetApplicationLabelText(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of ApplicationLabelText) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetIndividualRoles                                                                     ---
        '-----------------------------------------------------------------------------------------


        Dim lstAppLabel As APIResp(Of ApplicationLabelText) = New APIResp(Of ApplicationLabelText)



        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim req1 = New With
                {
                  .pageNo = 0,
                  .pageSize = 1,
                  .filters = "ProjectCode =""" + objSystemAccess.EMS_Project_Code + """",
                  .columns = "AuthorisationCodeLabelText, AuthoriserCodeLabelText"
                }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "PageProjectAccessRequestPageMapping/", Method.POST, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of APIResp(Of ApplicationLabelText))(data.ToString())
                    lstAppLabel = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("PageProjectAccessRequestPageMapping", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If
            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetApplicationLabelText"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstAppLabel

    End Function

    Public Shared Function GetUsers(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of EMS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetUsers                                                                     ---
        '-----------------------------------------------------------------------------------------
        Dim ls_objExternal As List(Of EMS) = New List(Of EMS)

        Dim lstEMSUsers As List(Of EmployeeProjectAccessInfoDTO) = New List(Of EmployeeProjectAccessInfoDTO)
        Dim lstAccessValue As List(Of AccessValueDTO) = New List(Of AccessValueDTO)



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
                                strSQL = strSQL & "From Request_Head_E1_Temp a LEFT JOIN User_Head B ON a.Emp_ID = b.User_ID "
                                strSQL = strSQL & "Where  (a.System_Code  = @system_code) and "
                                strSQL = strSQL & " (a.Emp_ID = @user_id or @user_id is null) and "
                                strSQL = strSQL & " (b.User_Name like @user_name or @user_name is null) and "
                                strSQL = strSQL & " (a.Email like @email or @email is null) and "
                                strSQL = strSQL & " (a.Status = @status or @status is null)  "
                                '------------------------------------------------------------------------------------------------

                                sqlCmd.CommandText = strSQL
                                sqlCmd.Parameters.Clear()
                                sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
                                sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
                                sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
                                sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))

                                Dim strStatus As String = ""
                                If rStrStatus = "Active" Then
                                    strStatus = "A"
                                ElseIf rStrStatus = "Inactive" Then
                                    strStatus = "I"
                                End If

                                sqlCmd.Parameters.AddWithValue("@status", IIf(strStatus = "", DBNull.Value, strStatus))


                                Using sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                                    While sqlReader.Read()

                                        Dim objExternal As New EMS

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
                                        objExternal.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim()
                                        objExternal.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")).Trim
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

                                            Dim emp_temp = JsonConvert.DeserializeObject(Of EmployeeAccess)(json)
                                            objExternal.EmployeeAccess = emp_temp

                                            Dim emp As New EmployeeProjectAccessInfoDTO
                                            emp.StaffId = emp_temp.StaffId
                                            emp.ProjectId = Convert.ToInt32(objSystemAccess.EMS_Project_Id)
                                            emp.ListAccessValue = emp_temp.AccessValue

                                            emp.EffectiveEndDate_UTC = sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date"))
                                            emp.Email = Employee.Email


                                            If sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim() = "A" Then
                                                emp.WFS_StatusCode = EMS.WFS_StatusCode_Active
                                            ElseIf sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim() = "I" Then
                                                emp.WFS_StatusCode = EMS.WFS_StatusCode_Inactive
                                            End If

                                            objExternal.EmployeeProjectAccessInfoDTO = emp

                                        End If

                                        ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                                        ls_objExternal.Add(objExternal)

                                    End While

                                    sqlReader.Close()

                                End Using

                            End Using

                        End Using
                    Catch ex As Exception

                        rObjMessage.MsgCode = "EMSDB_GetUsers"
                        rObjMessage.MsgType = "E"
                        rObjMessage.MsgBody = ex.ToString()

                    End Try

                Else

                    ResetCredentialSession(objSystemAccess)

                    Dim req1 = New With
                    {
                      .ProjectCode = objSystemAccess.EMS_Project_Code
                    }

                    Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "EmployeeProjectAccessDetail/", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                    If data IsNot Nothing Then

                        Dim Results = JsonConvert.DeserializeObject(Of List(Of EmployeeProjectAccessInfoDTO))(data.ToString())
                        lstEMSUsers = Results

                        Dim filterEMSUsers As List(Of EmployeeProjectAccessInfoDTO) = New List(Of EmployeeProjectAccessInfoDTO)
                        filterEMSUsers = lstEMSUsers
                        If Not String.IsNullOrEmpty(rStrUserID) Then
                            filterEMSUsers = (From p In filterEMSUsers
                                              Where p.StaffId = rStrUserID
                                              Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrUserName) Then
                            filterEMSUsers = (From p In filterEMSUsers
                                              Where p.EmployeeName.Contains(rStrUserName)
                                              Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrEmail) Then
                            filterEMSUsers = (From p In filterEMSUsers
                                              Where p.Email.Contains(rStrEmail)
                                              Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrStatus) Then
                            filterEMSUsers = (From p In filterEMSUsers
                                              Where p.WFS_StatusCode = If(rStrStatus = "Active", EMS.WFS_StatusCode_Active, EMS.WFS_StatusCode_Inactive)
                                              Select p).ToList()
                        End If

                        If Not String.IsNullOrEmpty(rStrSort) Then
                            If rStrSort.Contains("User_ID") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.StaffId).ToList()
                            End If
                            If rStrSort.Contains("User_ID DESC") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.StaffId Descending).ToList()
                            End If
                            If rStrSort.Contains("User_Name") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.EmployeeName).ToList()
                            End If
                            If rStrSort.Contains("User_Name DESC") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.EmployeeName Descending).ToList()
                            End If
                            If rStrSort.Contains("Email") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.Email).ToList()
                            End If
                            If rStrSort.Contains("Email DESC") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.Email Descending).ToList()
                            End If
                            If rStrSort.Contains("Status") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.WFS_StatusCode).ToList()
                            End If
                            If rStrSort.Contains("Status DESC") Then
                                filterEMSUsers = (From p In filterEMSUsers
                                                  Order By p.WFS_StatusCode Descending).ToList()
                            End If

                        End If

                        For Each lstEPA As EmployeeProjectAccessInfoDTO In filterEMSUsers

                            Dim objExternal As New EMS

                            objExternal.System_Code = rStrSystemCode
                            objExternal.System_Description = objSystemAccess.System_Description
                            objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                            objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                            objExternal.User_ID = lstEPA.StaffId
                            objExternal.User_Name = lstEPA.EmployeeName
                            'objExternal.Employee_ID = lstEPA.EmployeeId
                            objExternal.Employee_ID = lstEPA.StaffId 'use UAM ID format
                            objExternal.Email = lstEPA.Email
                            objExternal.Source_Table_Type = ""

                            If (lstEPA.WFS_StatusCode = EMS.WFS_StatusCode_Active) Then
                                objExternal.Status_User = "A"
                                objExternal.User_Login_ID = lstEPA.StaffId
                            Else
                                objExternal.Status_User = "I"
                            End If

                            If Not (lstEPA.AccessValue Is Nothing) Then
                                If Not String.IsNullOrEmpty(lstEPA.AccessValue.ToString()) Then
                                    Dim strAccessValue = JsonConvert.DeserializeObject(Of List(Of AccessValueDTO))(lstEPA.AccessValue.ToString())
                                    lstEPA.ListAccessValue = strAccessValue
                                End If
                            End If


                            objExternal.EmployeeProjectAccessInfoDTO = lstEPA
                            ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                            ls_objExternal.Add(objExternal)

                        Next
                    Else

                        rObjMessage = ShowHttpReqestStatusInfo("EmployeeProjectAccessDetail", JsonConvert.SerializeObject(req1, Formatting.Indented))

                    End If
                End If

            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return ls_objExternal

    End Function

    Public Shared Function GetUser(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As EMS 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetUser                                                                     ---
        '-----------------------------------------------------------------------------------------
        Dim objExternal As EMS = New EMS()

        Dim lstEMSUser As List(Of EmployeeProjectAccessInfoDTO) = New List(Of EmployeeProjectAccessInfoDTO)
        Dim lstAccessValue As List(Of AccessValueDTO) = New List(Of AccessValueDTO)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Dim employee As Employee = EmployeeManager.GetEmployee(rStrUserID, rObjMessage)

        If objSystemAccess IsNot Nothing And employee IsNot Nothing Then

            If Not (employee.Email Is Nothing) Then
                Dim arrEmail As String() = employee.Email.Split(New Char() {","c})
                If (arrEmail.Count > 0) Then
                    employee.Email = arrEmail(0).Trim()
                End If
            End If

            objExternal.System_Code = rStrSystemCode
            objExternal.System_Description = objSystemAccess.System_Description
            objExternal.System_CompanyName = objSystemAccess.System_CompanyName
            objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
            objExternal.User_ID = rStrUserID
            objExternal.User_Name = employee.Employee_Name
            objExternal.Employee_ID = employee.Employee_ID
            objExternal.Email = employee.Email
            objExternal.Status = ""



            If (rStrSourceTableType.Contains("_Temp")) Then

                Try
                    Using conSQL As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
                        conSQL.Open()

                        Using sqlCmd As SqlCommand = New SqlCommand()

                            Dim strSQL As String = ""
                            Dim i As Integer = 0
                            sqlCmd.Connection = conSQL

                            '------------------------------------------------------------------------------------------------
                            strSQL = ""
                            strSQL = strSQL & "Select * "
                            strSQL = strSQL & "From Request_Head_E1_Temp "
                            strSQL = strSQL & "Where  (Emp_ID      = @Emp_ID)     "
                            strSQL = strSQL & "   and (System_Code  = @system_code) "
                            strSQL = strSQL & "   and Company_Code  = @company_code "

                            '------------------------------------------------------------------------------------------------

                            sqlCmd.CommandText = strSQL
                            sqlCmd.Parameters.Clear()
                            sqlCmd.Parameters.AddWithValue("@Emp_ID", rStrUserID)
                            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
                            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)

                            Using sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                                While sqlReader.Read()

                                    objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
                                    objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                                    objExternal.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                                    objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
                                    objExternal.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                                    objExternal.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                                    objExternal.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim()
                                    objExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
                                    objExternal.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")).Trim

                                    Dim json = sqlReader.GetString(sqlReader.GetOrdinal("Content1")).Trim()
                                    If Not (String.IsNullOrEmpty(json)) Then
                                        Dim emp_temp = JsonConvert.DeserializeObject(Of EmployeeAccess)(json)

                                        objExternal.EmployeeAccess = emp_temp

                                        Dim emp As New EmployeeProjectAccessInfoDTO
                                        emp.StaffId = emp_temp.StaffId
                                        emp.ProjectId = Convert.ToInt32(objSystemAccess.EMS_Project_Id)
                                        emp.ListAccessValue = emp_temp.AccessValue

                                        emp.EffectiveEndDate_UTC = sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date"))
                                        emp.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email")).Trim()


                                        If sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim() = "A" Then
                                            emp.WFS_StatusCode = EMS.WFS_StatusCode_Active
                                            objExternal.Status_User = "A"
                                            objExternal.Status = "A"

                                        ElseIf sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim() = "I" Then
                                            emp.WFS_StatusCode = EMS.WFS_StatusCode_Inactive
                                            objExternal.Status_User = "I"
                                            objExternal.Status = "I"
                                        End If

                                        lstEMSUser.Add(emp)

                                    End If
                                End While

                                sqlReader.Close()

                            End Using

                        End Using

                    End Using
                Catch ex As Exception

                    rObjMessage.MsgCode = "EMSDB_GetUser"
                    rObjMessage.MsgType = "E"
                    rObjMessage.MsgBody = ex.ToString()

                End Try

            Else

                Try

                    ResetCredentialSession(objSystemAccess)

                    Dim req1 = New With
                    {
                      .ProjectCode = objSystemAccess.EMS_Project_Code,
                      .StaffId = If(rStrUserID Is Nothing, "XXX", rStrUserID)
                    }

                    Using (AppMonLogging.StepWithProfiler("EMS", "EMS_GetUser", objSystemAccess))

                        Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "EmployeeProjectAccessDetail/", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result


                        If Not (data Is Nothing) Then

                            Dim Results = JsonConvert.DeserializeObject(Of List(Of EmployeeProjectAccessInfoDTO))(data.ToString())

                            For Each lstEPA As EmployeeProjectAccessInfoDTO In Results

                                Dim EmployeeAccess As New EmployeeAccess()

                                EmployeeAccess.StaffId = IIf(String.IsNullOrEmpty(lstEPA.StaffId), lstEPA.EmployeeId, lstEPA.StaffId)
                                EmployeeAccess.ProjectCode = objSystemAccess.EMS_Project_Code

                                objExternal.Source_Table_Type = ""

                                If (lstEPA.WFS_StatusCode = EMS.WFS_StatusCode_Active) Then
                                    objExternal.Status_User = "A"
                                    objExternal.Status = "A"
                                    'only for assigned for active user
                                    objExternal.User_Login_ID = rStrUserID
                                Else
                                    objExternal.Status_User = "I"
                                    objExternal.Status = "I"
                                End If

                                If Not (lstEPA.AccessValue Is Nothing) Then
                                    If Not String.IsNullOrEmpty(lstEPA.AccessValue.ToString()) Then
                                        Dim lsAccessValueDTO = JsonConvert.DeserializeObject(Of List(Of AccessValueDTO))(lstEPA.AccessValue.ToString())
                                        lstEPA.ListAccessValue = lsAccessValueDTO
                                        EmployeeAccess.AccessValue = lsAccessValueDTO
                                    End If

                                End If


                                objExternal.EmployeeAccess = EmployeeAccess
                            Next

                            lstEMSUser = Results
                        Else
                            rObjMessage = ShowHttpReqestStatusInfo("EmployeeProjectAccessDetail", JsonConvert.SerializeObject(req1, Formatting.Indented))
                        End If

                    End Using
                Catch ex As Exception
                    rObjMessage.MsgCode = "EMSDB_GetUser"
                    rObjMessage.MsgType = "E"
                    rObjMessage.MsgBody = ex.ToString()
                Finally
                End Try

            End If

            If (lstEMSUser.Count > 0) Then

                objExternal.EmployeeProjectAccessInfoDTO = lstEMSUser(0)

                ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

                Return objExternal

            End If

        End If

        Return objExternal

    End Function

    Public Shared Function GetUserReport(dsRequest_HeadTemp As Request_Head, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Request_Head 'ok

        Try
            Dim objUser_Temp As New EMS
            Dim objUser_Existing As New EMS
            Dim lstIndividualRole As New APIResp(Of ProjectIndividualRole)
            Dim lsMasterRole As List(Of AuthCodeSectionSetupDTO) = New List(Of AuthCodeSectionSetupDTO)

            Dim lsdtAccessValue As New List(Of dtAccessValue)
            Dim lsdtAuthorisationCodeIndividualRoles As New List(Of dtAuthorisationCodeIndividualRoles)
            Dim lsdtAuthoriserCodeIndividualRoles As New List(Of dtAuthoriserCodeIndividualRoles)
            Dim lsdtDept As New List(Of dtDept)

            objUser_Temp = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserID, rObjMessage)
            objUser_Existing = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, "", rStrUserID, rObjMessage)
            lstIndividualRole = EMSManager.GetIndividualRoles(rStrSystemCode, rObjMessage)
            lsMasterRole = EMSManager.GetRoles(rStrSystemCode, rObjMessage)

            If (objUser_Temp.Status <> "") Then

                If Not (objUser_Temp.EmployeeAccess.AccessValue Is Nothing) Then
                    For Each o As AccessValueDTO In objUser_Temp.EmployeeAccess.AccessValue

                        ''''''''''''''''''''Role''''''''''''''''''''''

                        Dim dtAccessValue As New dtAccessValue

                        dtAccessValue.RoleCode = o.RoleCode
                        dtAccessValue.RoleName = o.RoleName
                        dtAccessValue.RoleID = o.RoleName

                        dtAccessValue.Selected = True

                        If Not (lsMasterRole Is Nothing) Then
                            dtAccessValue.RoleDesc = lsMasterRole.Where(Function(x) x.RoleName = o.RoleName).Select(Function(x) x.RoleDesc).FirstOrDefault
                        End If

                        lsdtAccessValue.Add(dtAccessValue)

                        ''''''''''''''''''''Role''''''''''''''''''''''


                        ''''''''''''''''''''Authorisation''''''''''''''''''''''

                        If Not (o.AuthorisationCodeIndividualRoles Is Nothing) Then
                            For Each Authorisation As String In o.AuthorisationCodeIndividualRoles
                                Dim dtAuthorisationCodeIndividualRoles As New dtAuthorisationCodeIndividualRoles

                                dtAuthorisationCodeIndividualRoles.Selected = True
                                dtAuthorisationCodeIndividualRoles.RoleID = o.RoleName
                                dtAuthorisationCodeIndividualRoles.AuthorisationCodeIndividualRoles_Name = Authorisation
                                dtAuthorisationCodeIndividualRoles.AuthorisationCodeIndividualRoles_Text = Authorisation

                                If Not (lstIndividualRole Is Nothing) Then
                                    Dim text As String = lstIndividualRole.dataSet.Where(Function(x) x.Code = Authorisation).Select(Function(x) x.Name).FirstOrDefault
                                    If Not (String.IsNullOrEmpty(text)) Then
                                        dtAuthorisationCodeIndividualRoles.AuthorisationCodeIndividualRoles_Text = text
                                    End If

                                End If

                                lsdtAuthorisationCodeIndividualRoles.Add(dtAuthorisationCodeIndividualRoles)
                            Next
                        End If

                        ''''''''''''''''''''Authorisation''''''''''''''''''''''


                        ''''''''''''''''''''Authoriser''''''''''''''''''''''

                        If Not (o.AuthoriserCodeIndividualRoles Is Nothing) Then
                            For Each Authoriser As String In o.AuthoriserCodeIndividualRoles
                                Dim dtAuthoriserCodeIndividualRoles As New dtAuthoriserCodeIndividualRoles

                                dtAuthoriserCodeIndividualRoles.Selected = True
                                dtAuthoriserCodeIndividualRoles.RoleID = o.RoleName
                                dtAuthoriserCodeIndividualRoles.AuthoriserCodeIndividualRoles_Name = Authoriser
                                dtAuthoriserCodeIndividualRoles.AuthoriserCodeIndividualRoles_Text = Authoriser

                                If Not (lstIndividualRole Is Nothing) Then
                                    Dim text As String = lstIndividualRole.dataSet.Where(Function(x) x.Code = Authoriser).Select(Function(x) x.Name).FirstOrDefault
                                    If Not (String.IsNullOrEmpty(text)) Then
                                        dtAuthoriserCodeIndividualRoles.AuthoriserCodeIndividualRoles_Text = text
                                    End If
                                End If

                                lsdtAuthoriserCodeIndividualRoles.Add(dtAuthoriserCodeIndividualRoles)
                            Next
                        End If


                        ''''''''''''''''''''Authoriser''''''''''''''''''''''

                        ''''''''''''''''''''BU''''''''''''''''''''''

                        If Not (o.E1BuDept Is Nothing) Then
                            For Each bu As AccessValueBuDeptDTO In o.E1BuDept

                                Dim Bu_Name = bu.Bu
                                Try
                                    Bu_Name = lsMasterRole _
                                        .FirstOrDefault(Function(x) x.RoleName = o.RoleName) _
                                        ?.AuthoriserCustomValue _
                                        ?.EligibleBuDeptList _
                                        .FirstOrDefault(Function(x) x.BuCode = bu.Bu) _
                                        ?.BuName

                                    Bu_Name = If(Bu_Name, bu.Bu)
                                Catch ex As Exception

                                End Try

                                Dim dtDept As New dtDept

                                dtDept.Bu = bu.Bu
                                dtDept.Bu_Desc = Bu_Name
                                dtDept.RoleID = o.RoleName
                                dtDept.Selected = True
                                dtDept.Dept_Desc = ""
                                dtDept.Dept_Text = ""

                                If Not (bu.Dept Is Nothing) Then

                                    If (bu.Dept.Count = 0) Then
                                        'company without specify dept
                                        lsdtDept.Add(dtDept)
                                    ElseIf (bu.Dept.Any(Function(x) x = "*")) Then

                                        Dim dtDept_ As New dtDept

                                        dtDept_.Bu = bu.Bu
                                        dtDept_.Bu_Desc = Bu_Name
                                        dtDept_.RoleID = o.RoleName
                                        dtDept_.Selected = True
                                        dtDept_.Dept_Desc = "All Departments"
                                        dtDept_.Dept_Text = "All Departments"
                                        lsdtDept.Add(dtDept_)


                                    Else

                                        For Each d As String In bu.Dept

                                            Dim dtDept_ As New dtDept

                                            dtDept_.Bu = bu.Bu
                                            dtDept_.Bu_Desc = Bu_Name
                                            dtDept_.RoleID = o.RoleName
                                            dtDept_.Selected = True
                                            dtDept_.Dept_Desc = d
                                            dtDept_.Dept_Text = d

                                            Try
                                                dtDept_.Dept_Text = lsMasterRole _
                                                        .FirstOrDefault(Function(x) x.RoleName = o.RoleName) _
                                                        ?.AuthoriserCustomValue _
                                                        ?.EligibleBuDeptList _
                                                        .FirstOrDefault(Function(x) x.BuCode = bu.Bu) _
                                                        ?.DepartmentList _
                                                        .FirstOrDefault(Function(x) x.Code = d) _
                                                        ?.Name

                                                dtDept_.Dept_Text = If(dtDept_.Dept_Text, d)
                                            Catch ex As Exception
                                            End Try

                                            lsdtDept.Add(dtDept_)
                                        Next
                                    End If

                                Else
                                    'company without specify dept
                                    lsdtDept.Add(dtDept)
                                End If



                            Next
                        End If

                        ''''''''''''''''''''BU''''''''''''''''''''''
                    Next
                End If

            End If

            If (objUser_Existing.Status <> "") Then

                If Not (objUser_Existing.EmployeeAccess.AccessValue Is Nothing) Then
                    For Each o As AccessValueDTO In objUser_Existing.EmployeeAccess.AccessValue

                        ''''''''''''''''''''Role''''''''''''''''''''''
                        If (lsdtAccessValue.Any(Function(x) x.RoleName = o.RoleName)) Then

                            Dim obj = lsdtAccessValue.FirstOrDefault(Function(x) x.RoleName = o.RoleName)
                            If Not (obj Is Nothing) Then obj.Existing = True

                        Else

                            Dim dtAccessValue As New dtAccessValue

                            dtAccessValue.RoleCode = o.RoleCode
                            dtAccessValue.RoleName = o.RoleName
                            dtAccessValue.RoleID = o.RoleName

                            dtAccessValue.Existing = True

                            If Not (lsMasterRole Is Nothing) Then
                                dtAccessValue.RoleDesc = lsMasterRole.Where(Function(x) x.RoleName = o.RoleName).Select(Function(x) x.RoleDesc).FirstOrDefault
                            End If

                            lsdtAccessValue.Add(dtAccessValue)

                        End If



                        ''''''''''''''''''''Role''''''''''''''''''''''


                        ''''''''''''''''''''Authorisation''''''''''''''''''''''

                        If Not (o.AuthorisationCodeIndividualRoles Is Nothing) Then
                            For Each Authorisation As String In o.AuthorisationCodeIndividualRoles

                                If (lsdtAuthorisationCodeIndividualRoles.Any(Function(x) x.RoleID = o.RoleName And x.AuthorisationCodeIndividualRoles_Name = Authorisation)) Then

                                    Dim obj = lsdtAuthorisationCodeIndividualRoles.FirstOrDefault(Function(x) x.RoleID = o.RoleName And x.AuthorisationCodeIndividualRoles_Name = Authorisation)
                                    If Not (obj Is Nothing) Then obj.Existing = True


                                Else
                                    Dim dtAuthorisationCodeIndividualRoles As New dtAuthorisationCodeIndividualRoles

                                    dtAuthorisationCodeIndividualRoles.Existing = True
                                    dtAuthorisationCodeIndividualRoles.RoleID = o.RoleName
                                    dtAuthorisationCodeIndividualRoles.AuthorisationCodeIndividualRoles_Name = Authorisation
                                    dtAuthorisationCodeIndividualRoles.AuthorisationCodeIndividualRoles_Text = Authorisation

                                    If Not (lstIndividualRole Is Nothing) Then
                                        Dim text As String = lstIndividualRole.dataSet.Where(Function(x) x.Code = Authorisation).Select(Function(x) x.Name).FirstOrDefault
                                        If Not (String.IsNullOrEmpty(text)) Then
                                            dtAuthorisationCodeIndividualRoles.AuthorisationCodeIndividualRoles_Text = text
                                        End If

                                    End If

                                    lsdtAuthorisationCodeIndividualRoles.Add(dtAuthorisationCodeIndividualRoles)
                                End If

                            Next
                        End If

                        ''''''''''''''''''''Authorisation''''''''''''''''''''''


                        ''''''''''''''''''''Authoriser''''''''''''''''''''''

                        If Not (o.AuthoriserCodeIndividualRoles Is Nothing) Then
                            For Each Authoriser As String In o.AuthoriserCodeIndividualRoles

                                If (lsdtAuthoriserCodeIndividualRoles.Any(Function(x) x.RoleID = o.RoleName And x.AuthoriserCodeIndividualRoles_Name = Authoriser)) Then

                                    Dim obj = lsdtAuthoriserCodeIndividualRoles.FirstOrDefault(Function(x) x.RoleID = o.RoleName And x.AuthoriserCodeIndividualRoles_Name = Authoriser)
                                    If Not (obj Is Nothing) Then obj.Existing = True

                                Else
                                    Dim dtAuthoriserCodeIndividualRoles As New dtAuthoriserCodeIndividualRoles

                                    dtAuthoriserCodeIndividualRoles.Existing = True
                                    dtAuthoriserCodeIndividualRoles.RoleID = o.RoleName
                                    dtAuthoriserCodeIndividualRoles.AuthoriserCodeIndividualRoles_Name = Authoriser
                                    dtAuthoriserCodeIndividualRoles.AuthoriserCodeIndividualRoles_Text = Authoriser

                                    If Not (lstIndividualRole Is Nothing) Then
                                        Dim text As String = lstIndividualRole.dataSet.Where(Function(x) x.Code = Authoriser).Select(Function(x) x.Name).FirstOrDefault
                                        If Not (String.IsNullOrEmpty(text)) Then
                                            dtAuthoriserCodeIndividualRoles.AuthoriserCodeIndividualRoles_Text = text
                                        End If
                                    End If

                                    lsdtAuthoriserCodeIndividualRoles.Add(dtAuthoriserCodeIndividualRoles)
                                End If

                            Next
                        End If


                        ''''''''''''''''''''Authoriser''''''''''''''''''''''

                        ''''''''''''''''''''BU''''''''''''''''''''''

                        If Not (o.E1BuDept Is Nothing) Then
                            For Each bu As AccessValueBuDeptDTO In o.E1BuDept

                                Dim Bu_Name = bu.Bu
                                Try
                                    Bu_Name = lsMasterRole _
                                        .FirstOrDefault(Function(x) x.RoleName = o.RoleName) _
                                        ?.AuthoriserCustomValue _
                                        ?.EligibleBuDeptList _
                                        .FirstOrDefault(Function(x) x.BuCode = bu.Bu) _
                                        ?.BuName

                                    Bu_Name = If(Bu_Name, bu.Bu)
                                Catch ex As Exception

                                End Try

                                Dim dtDept As New dtDept

                                dtDept.Bu = bu.Bu
                                dtDept.Bu_Desc = Bu_Name
                                dtDept.RoleID = o.RoleName
                                dtDept.Existing = True
                                dtDept.Dept_Desc = ""
                                dtDept.Dept_Text = ""

                                If Not (bu.Dept Is Nothing) Then

                                    If (bu.Dept.Count = 0) Then
                                        'company without specify dept
                                        Dim obj = lsdtDept.FirstOrDefault(Function(x) x.RoleID = dtDept.RoleID And x.Bu = dtDept.Bu And x.Dept_Desc = dtDept.Dept_Desc)
                                        If Not (obj Is Nothing) Then
                                            obj.Existing = True
                                        Else
                                            lsdtDept.Add(dtDept)
                                        End If


                                    ElseIf (bu.Dept.Any(Function(x) x = "*")) Then

                                        Dim obj = lsdtDept.FirstOrDefault(Function(x) x.RoleID = dtDept.RoleID And x.Bu = dtDept.Bu And x.Dept_Desc = "All Departments")
                                        If Not (obj Is Nothing) Then
                                            obj.Existing = True
                                        Else

                                            Dim dtDept_ As New dtDept

                                            dtDept_.Bu = bu.Bu
                                            dtDept_.Bu_Desc = Bu_Name
                                            dtDept_.RoleID = o.RoleName
                                            dtDept_.Existing = True
                                            dtDept_.Dept_Desc = "All Departments"
                                            dtDept_.Dept_Text = "All Departments"
                                            lsdtDept.Add(dtDept_)

                                        End If


                                    Else

                                        For Each d As String In bu.Dept

                                            Dim obj = lsdtDept.FirstOrDefault(Function(x) x.RoleID = dtDept.RoleID And x.Bu = dtDept.Bu And x.Dept_Desc = d)
                                            If Not (obj Is Nothing) Then
                                                obj.Existing = True
                                            Else

                                                Dim dtDept_ As New dtDept

                                                dtDept_.Bu = bu.Bu
                                                dtDept_.Bu_Desc = Bu_Name
                                                dtDept_.RoleID = o.RoleName
                                                dtDept_.Existing = True
                                                dtDept_.Dept_Desc = d
                                                dtDept_.Dept_Text = d

                                                Try
                                                    ' Provide a default if nothing is found
                                                    dtDept_.Dept_Text = lsMasterRole _
                                                        .FirstOrDefault(Function(x) x.RoleName = o.RoleName) _
                                                        ?.AuthoriserCustomValue _
                                                        ?.EligibleBuDeptList _
                                                        .FirstOrDefault(Function(x) x.BuCode = bu.Bu) _
                                                        ?.DepartmentList _
                                                        .FirstOrDefault(Function(x) x.Code = d) _
                                                        ?.Name


                                                    dtDept_.Dept_Text = If(dtDept_.Dept_Text, d)
                                                Catch ex As Exception

                                                End Try

                                                lsdtDept.Add(dtDept_)

                                            End If

                                        Next
                                    End If

                                Else
                                    'company without specify dept
                                    Dim obj = lsdtDept.FirstOrDefault(Function(x) x.RoleID = dtDept.RoleID And x.Bu = dtDept.Bu And x.Dept_Desc = dtDept.Dept_Desc)
                                    If Not (obj Is Nothing) Then
                                        obj.Existing = True
                                    Else
                                        lsdtDept.Add(dtDept)
                                    End If
                                End If



                            Next
                        End If

                        ''''''''''''''''''''BU''''''''''''''''''''''
                    Next
                End If

            End If

            Dim tb_AccessValue As New DataTable
            tb_AccessValue.Merge(ConvertToDataTable(lsdtAccessValue))

            Dim tb_Dept As New DataTable
            tb_Dept.Merge(ConvertToDataTable(lsdtDept))

            Dim tb_AuthorisationCodeIndividualRoles As New DataTable
            tb_AuthorisationCodeIndividualRoles.Merge(ConvertToDataTable(lsdtAuthorisationCodeIndividualRoles))

            Dim tb_AuthoriserCodeIndividualRoles As New DataTable
            tb_AuthoriserCodeIndividualRoles.Merge(ConvertToDataTable(lsdtAuthoriserCodeIndividualRoles))

            dsRequest_HeadTemp.AccessValue.Merge(tb_AccessValue)
            dsRequest_HeadTemp.Dept.Merge(tb_Dept)
            dsRequest_HeadTemp.AuthorisationCodeIndividualRoles.Merge(tb_AuthorisationCodeIndividualRoles)
            dsRequest_HeadTemp.AuthoriserCodeIndividualRoles.Merge(tb_AuthoriserCodeIndividualRoles)

        Catch ex As Exception

        End Try

        Return dsRequest_HeadTemp

    End Function


    Private Shared Function convertJsonStringToDataSet(jsonString As String) As DataSet
        If jsonString(0) = "[" And jsonString(jsonString.Length - 1) = "]" Then
            jsonString = jsonString.Substring(1, jsonString.Length - 2)
        End If
        Dim xd As New Xml.XmlDocument()
        jsonString = "{ ""rootNode"": {" + jsonString.Trim().TrimStart("{"c).TrimEnd("}"c) + "} }"
        xd = DirectCast(Newtonsoft.Json.JsonConvert.DeserializeXmlNode(jsonString), Xml.XmlDocument)
        Dim ds As New DataSet()
        ds.ReadXml(New Xml.XmlNodeReader(xd))
        Return ds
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

    Public Shared Function GetPageElementSetting(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrUserGroup As String, ByVal rStrDeleted As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EMS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetPageElementSetting                                          ---
        '-----------------------------------------------------------------------------------------

        Dim lstCMS As List(Of EMS) = New List(Of EMS)
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Try

            ResetCredentialSession(objSystemAccess)

            'Dim req1 = New With {
            '    .projectId = 74,
            '    .power = 9999
            '}


            Dim req1 = New With
            {
                .pageNo = 0,
                .pageSize = 9999,
                .filters = "ProjectCode =\""RCS\""",
                .columns = "Id, Code, Name",
                .sorts = "Name"
            }

            Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "PageAuthCodeSectionSetup", Method.POST, New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(req1)).Result

            If (data Is Nothing) Then
                rObjMessage = ShowHttpReqestStatusInfo("PageAuthCodeSectionSetup", JsonConvert.SerializeObject(req1, Formatting.Indented))
            End If



        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetPageElementSetting"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstCMS

    End Function

    Public Shared Function getPageProjectMaster(ByVal objSystemAccess As SystemAccess, ByVal strfilter As String, ByVal strcolumn As String, ByRef rObjMessage As MessageObject) As DataSet

        Dim rtn As DataSet = Nothing

        Try

            ResetCredentialSession(objSystemAccess)


            Dim req1 = New With
            {
                .pageNo = 0,
                .pageSize = 1,
                .filters = strfilter,
                .columns = strcolumn
            }

            Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "PageProjectMaster", Method.POST, New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(req1)).Result


            If (data Is Nothing) Then
                rObjMessage = ShowHttpReqestStatusInfo("getPageProjectMaster", JsonConvert.SerializeObject(req1, Formatting.Indented))
                Return rtn
            End If

            rtn = convertJsonStringToDataSet(JsonConvert.SerializeObject(data))

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_getPageProjectMaster"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()

            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "[" + GeneralManager.GetUAMSiteName + "] Err: EMSDB_getPageProjectMaster: ", ex.ToString())
        Finally
        End Try

        Return rtn

    End Function

    Public Shared Function getE1validationStatus(objSystemAccess As SystemAccess, ByVal url As String, ByVal content As EmployeeAccess, ByRef rObjMessage As MessageObject) As ValidationStatus

        '-----------------------------------------------------------------------------------------
        '---  1. GetPageElementSetting                                          ---
        '-----------------------------------------------------------------------------------------

        Dim rtn As ValidationStatus = Nothing

        Try

            ResetCredentialSession(objSystemAccess)

            Dim data = WebApiManager.InvokeWebApi(Of Object)(url, Method.POST,
                                                             New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(content)).Result

            If (data Is Nothing) Then
                rObjMessage = ShowHttpReqestStatusInfo("getE1validationStatus", "[" + url + "] " + JsonConvert.SerializeObject(content))
            Else
                rtn = JsonConvert.DeserializeObject(Of ValidationStatus)(data.ToString())
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_getE1validationStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally

        End Try

        Return rtn


    End Function

    Public Shared Sub UpdateEmployeeAccess(ByVal rStrSystemCode As String, ByVal content As EmployeeAccess, ByVal rStrDeleted As String, ByRef rObjMessage As MessageObject)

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

            Dim data As Object = Nothing


            Using (AppMonLogging.StepWithProfiler("EMS", "EMS_UpdateEmployeeAccess", input))
                data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/UpdateEmployeeAccess/",
                          IIf(rStrDeleted = "Y", Method.DELETE, Method.POST), New Dictionary(Of String, String)() From {
                          {"Content-Type", "application/json"}}, Nothing, JsonConvert.SerializeObject(content)).Result
            End Using


            If (data Is Nothing) Then
                rObjMessage = ShowHttpReqestStatusInfo("UpdateEmployeeAccess", JsonConvert.SerializeObject(content))
            Else
                'success
                If (rStrDeleted <> "Y") Then
                    ''GetE1DelegateEligibleProjects
                    AssignDelegationRole(content.StaffId, rObjMessage)
                End If


                'Dim strResult As String = JsonConvert.SerializeObject(data, Formatting.Indented)
            End If



        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_UpdateEmployeeAccess"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally

        End Try




    End Sub

    Public Shared Sub ReactiveEmployeeAccess(ByVal rStrSystemCode As String, ByVal EmpId As String, ByRef rObjMessage As MessageObject)


        Dim lstCMS As List(Of EMS) = New List(Of EMS)
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Try

            Dim objExternal = EMSDB.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, "", EmpId, rObjMessage)

            ResetCredentialSession(objSystemAccess)


            Dim input As String = JsonConvert.SerializeObject(objExternal.EmployeeAccess, Formatting.Indented)


            Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/UpdateEmployeeAccess/",
                                                              Method.POST,
                                                             New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(objExternal.EmployeeAccess)).Result

            If (data Is Nothing) Then
                rObjMessage = ShowHttpReqestStatusInfo("ReactiveEmployeeAccess", input)
            Else
                'success
                ''GetE1DelegateEligibleProjects
                AssignDelegationRole(EmpId, rObjMessage)

                Dim strResult As String = JsonConvert.SerializeObject(data, Formatting.Indented)
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "ReactiveEmployeeAccess"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally

        End Try




    End Sub
    Public Shared Sub AssignDelegationRole(ByVal Emp_ID As String, ByRef rObjMessage As MessageObject)

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(Emp_ID, rObjMessage)

        Try
            If Not (objEmployee Is Nothing) Then
                If Not (objEmployee.Email Is Nothing) Then
                    Dim arrEmail As String() = objEmployee.Email.Split(New Char() {","c})
                    If (arrEmail.Count > 0) Then
                        objEmployee.Email = arrEmail(0).Trim()
                    End If
                End If
            End If

            Dim rObjUser As New User
            rObjUser.User_ID = Emp_ID
            rObjUser.User_Name = objEmployee.Employee_Name
            rObjUser.Password = ""
            rObjUser.Email = objEmployee.Email
            rObjUser.Group_Code = GeneralManager.GetGroupDelegate

            Dim UserDelegate As User = UserManager.GetUserGroup(Emp_ID, GeneralManager.GetGroupDelegate, rObjMessage)

            If (EMSManager.GetE1DelegateEligibleProjects(Emp_ID, rObjMessage)).Count > 0 Then

                If (UserDelegate Is Nothing) Then
                    UserDB.InsertUserRole_UAM(rObjUser, rObjMessage)
                End If

            Else

                If Not (UserDelegate Is Nothing) Then
                    UserDB.deleteUserRole_UAM(rObjUser, rObjMessage)
                End If

            End If

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "[" + GeneralManager.GetUAMSiteName + "] Err: AssignDelegationRole: " + Emp_ID, ex.ToString())
        End Try


    End Sub

    Public Shared Sub InsertUpdateUser(ByVal rObjExternal As EMS, ByRef rObjMessage As MessageObject)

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


        'Dim objEmployeeAccess As New EmployeeAccess
        'objEmployeeAccess.StaffId = rObjExternal.Employee_ID
        'objEmployeeAccess.ProjectCode = objSystemAccess.EMS_Project_Code
        'Dim strResult As String = JsonConvert.SerializeObject(objEmployeeAccess, Formatting.Indented)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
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

    Public Shared Sub DeleteUser(ByVal rObjEPAInfo As EMS, ByVal rMassDisabled As Boolean, ByVal rStrSourceTableType As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjEPAInfo.Employee_ID, New MessageObject())

        If Not (objEmployee Is Nothing) Then
            If Not (objEmployee.Email Is Nothing) Then
                Dim arrEmail As String() = objEmployee.Email.Split(New Char() {","c})
                If (arrEmail.Count > 0) Then
                    objEmployee.Email = arrEmail(0).Trim()
                End If
            End If

        End If
        'Dim objEmployeeAccess As New EmployeeAccess
        'objEmployeeAccess.StaffId = rObjEPAInfo.StaffId
        'objEmployeeAccess.ProjectCode = objSystemAccess.EMS_Project_Code
        'Dim strResult As String = JsonConvert.SerializeObject(objEmployeeAccess, Formatting.Indented)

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
                sqlCmd.Parameters.AddWithValue("@user_id", rObjEPAInfo.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@System_Code", rStrSystemCode)
                sqlCmd.ExecuteNonQuery()

            Else
                '------------------------------------------------------------------------------------------------
                '--- delete from Actual Table (Insert to Temp Table with inactive status)
                ''------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = "if exists(select top 1 1 from Request_Head_E1" & GeneralManager.GetTemporaryTable & " where Emp_ID = @Emp_ID and System_Code = @System_Code) "
                strSQL = strSQL & "Delete from Request_Head_E1" & GeneralManager.GetTemporaryTable & " where Emp_ID = @Emp_ID and System_Code = @System_Code"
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
                sqlCmd.Parameters.AddWithValue("@System_Code", rStrSystemCode)
                sqlCmd.Parameters.AddWithValue("@Emp_ID", rObjEPAInfo.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@Email", objEmployee.Email)
                sqlCmd.Parameters.AddWithValue("@Status", "I")
                sqlCmd.Parameters.AddWithValue("@Created_By", GeneralManager.GetCurrentUserID)
                sqlCmd.Parameters.AddWithValue("@Created_Date", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig))
                sqlCmd.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
                sqlCmd.Parameters.AddWithValue("@Content1", JsonConvert.SerializeObject(rObjEPAInfo.EmployeeAccess))
                sqlCmd.Parameters.AddWithValue("@Content2", "")
                sqlCmd.Parameters.AddWithValue("@Content3", "")
                sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjEPAInfo.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjEPAInfo.Effective_Date))
                sqlCmd.ExecuteNonQuery()


            End If

            trnSQL.Commit()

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

    Public Shared Function TrackChange_EmployeeProjectAccessInfoDTO(existing As EmployeeProjectAccessInfoDTO, current As EmployeeProjectAccessInfoDTO) As Boolean
        Dim strExisting = JsonConvert.SerializeObject(existing)
        Dim strCurrent = JsonConvert.SerializeObject(current)

        If (strExisting.ToLower() <> strCurrent.ToLower()) Then
            Return True
        End If

        Return False
    End Function

#End Region

#Region "Public Functions (Delegation / On Behalf)"
    Public Shared Function CheckIsDelegationEligible(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Boolean 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. CheckIsDelegationEligible                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim bolEligible As Boolean = False

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)


                Dim req1 = New With
                    {
                      .StaffId = If(rStrUserID Is Nothing, "XXX", rStrUserID)
                    }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/Delegation/IsUserEligibleToAccessMenu", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    If data.ToString() = "Eligible" Then
                        bolEligible = True
                    End If
                Else
                    'rObjMessage = ShowHttpReqestStatusInfo("IsUserEligibleToAccessMenu", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_CheckIsDelegationEligible"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return bolEligible

    End Function

    Public Shared Function CheckIsOnBehalfEligible(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Boolean 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. CheckIsOnBehalfEligible                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim bolEligible As Boolean = False

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)


                Dim req1 = New With
                    {
                      .StaffId = If(rStrUserID Is Nothing, "XXX", rStrUserID)
                    }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/OnBehalf/IsUserEligibleToAccessMenu", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    If data.ToString() = "Eligible" Then
                        bolEligible = True
                    End If
                Else
                    'rObjMessage = ShowHttpReqestStatusInfo("IsUserEligibleToAccessMenu", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_CheckIsOnBehalfEligible"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return bolEligible

    End Function

    Public Shared Function ReturnDelegationEligibleEmployee(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeDTO) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. ReturnDelegationEligibleEmployee                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim epmDTO As New List(Of EmployeeDTO)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim req1 = New With
                    {
                      .StaffId = If(rStrUserID Is Nothing, "XXX", rStrUserID),
                      .ProjectCode = objSystemAccess.EMS_Project_Code
                    }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/Delegation/EmployeeListingWithApprovedAccess", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of List(Of EmployeeDTO))(data.ToString())
                    epmDTO = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("EmployeeListingWithApprovedAccess", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_ReturnDelegationEligibleEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return epmDTO

    End Function

    Public Shared Function ReturnOnBehalfEligibleEmployee(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeDTO) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. ReturnOnBehalfEligibleEmployee                                                                     ---
        '-----------------------------------------------------------------------------------------

        Dim epmDTO As New List(Of EmployeeDTO)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim req1 = New With
                    {
                      .StaffId = If(rStrUserID Is Nothing, "XXX", rStrUserID),
                      .ProjectCode = objSystemAccess.EMS_Project_Code
                    }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/OnBehalf/EmployeeListingWithApprovedAccess", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of List(Of EmployeeDTO))(data.ToString())
                    epmDTO = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("EmployeeListingWithApprovedAccess", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_ReturnOnBehalfEligibleEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return epmDTO

    End Function

    Public Shared Function GetE1DelegateEligibleProjects(ByVal rStrStaffID As String, ByRef rObjMessage As MessageObject) As List(Of EligibleProjects) 'ok


        Dim lstEMS As List(Of EligibleProjects) = New List(Of EligibleProjects)

        Try

            Dim lstSystemAccess = EMSManager.GetE1Sys(rObjMessage)
            For i = 0 To lstSystemAccess.Count - 1

                Dim objSystemAccess As SystemAccess = lstSystemAccess(i)
                If Not (String.IsNullOrEmpty(objSystemAccess.EMS_Api_URL)) Then

                    ResetCredentialSession(objSystemAccess)

                    Dim req1 = New With
                    {
                      .StaffId = rStrStaffID
                    }

                    Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/Delegation/EligibleProjects", Method.POST, New Dictionary(Of String, String)() From {
                            {"Content-Type", "application/json"}
                        }, Nothing, JsonConvert.SerializeObject(req1)).Result

                    If data IsNot Nothing Then

                        Dim Results = JsonConvert.DeserializeObject(Of List(Of EligibleProjects))(data.ToString())

                        lstEMS = Results
                    Else
                        rObjMessage = ShowHttpReqestStatusInfo("GetE1EligibleProjects", JsonConvert.SerializeObject(req1, Formatting.Indented))
                    End If

                    Return lstEMS

                End If

            Next

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetE1EligibleProjects"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstEMS

    End Function


    Public Shared Function GetDelegationEmployees(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of DelegationSettingInfoDTO) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. GetDelegationEmployees                                                                     ---
        '-----------------------------------------------------------------------------------------
        Dim lstEMS As APIResp(Of DelegationSettingInfoDTO) = New APIResp(Of DelegationSettingInfoDTO)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim req1 = New With
                {
                  .pageNo = 0,
                  .pageSize = 999999,
                  .filters = "ProjectMaster.Code =""" + objSystemAccess.EMS_Project_Code + """ AND DelegateeEmp.StaffId <> null and DelegatorEmp.StaffId =""" + GeneralManager.GetCurrentUserID + """",
                  .columns = "DelegatorEmp.StaffId as DelegatorStaffId, DelegatorEmp.FullName as DelegatorFullName, DelegateeEmp.StaffId as DelegateeStaffId, DelegateeEmp.FullName as DelegateeFullName, StartDate_UTC, EndDate_UTC"
                }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "PageDelegation", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of APIResp(Of DelegationSettingInfoDTO))(data.ToString())

                    For Each o As DelegationSettingInfoDTO In Results.dataSet

                        If Not (o.StartDate_UTC Is Nothing) Then
                            Dim st = TimeZoneInfo.ConvertTimeFromUtc(o.StartDate_UTC, TimeZoneInfo.Local)
                            o.StartDate = st.ToString("dd MMM yyyy")

                        End If

                        If Not (o.EndDate_UTC Is Nothing) Then
                            Dim en = TimeZoneInfo.ConvertTimeFromUtc(o.EndDate_UTC, TimeZoneInfo.Local)
                            o.EndDate = en.ToString("dd MMM yyyy")
                        End If

                    Next

                    lstEMS = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("PageDelegation", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetDelegationEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstEMS

    End Function

    Public Shared Function GetOnBehalfEmployees(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As APIResp(Of OnBehalfSettingInfoDTO) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. ReturnOnBehalfEligibleEmployee                                                                     ---
        '-----------------------------------------------------------------------------------------
        Dim lstEMS As APIResp(Of OnBehalfSettingInfoDTO) = New APIResp(Of OnBehalfSettingInfoDTO)

        Try

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            If objSystemAccess IsNot Nothing Then

                ResetCredentialSession(objSystemAccess)

                Dim req1 = New With
                {
                  .pageNo = 0,
                  .pageSize = 999999,
                  .filters = "ProjectMaster.Code =""" + objSystemAccess.EMS_Project_Code + """ AND OriginalEmp.StaffId <> null",
                  .columns = "OriginalEmp.StaffId as OriginalStaffId, OriginalEmp.FullName as OriginalFullName, RepresentativeEmp.StaffId as RepresentativeStaffId, RepresentativeEmp.FullName as RepresentativeFullName, StartDate_UTC, EndDate_UTC"
                }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "PageExternalOnBehalf", Method.POST, New Dictionary(Of String, String)() From {
                        {"Content-Type", "application/json"}
                    }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If data IsNot Nothing Then
                    Dim Results = JsonConvert.DeserializeObject(Of APIResp(Of OnBehalfSettingInfoDTO))(data.ToString())

                    For Each o As OnBehalfSettingInfoDTO In Results.dataSet

                        If Not (o.StartDate_UTC Is Nothing) Then
                            Dim st = TimeZoneInfo.ConvertTimeFromUtc(o.StartDate_UTC, TimeZoneInfo.Local)
                            o.StartDate = st.ToString("dd MMM yyyy")

                        End If

                        If Not (o.EndDate_UTC Is Nothing) Then
                            Dim en = TimeZoneInfo.ConvertTimeFromUtc(o.EndDate_UTC, TimeZoneInfo.Local)
                            o.EndDate = en.ToString("dd MMM yyyy")
                        End If


                    Next

                    lstEMS = Results
                Else
                    rObjMessage = ShowHttpReqestStatusInfo("PageExternalOnBehalf", JsonConvert.SerializeObject(req1, Formatting.Indented))
                End If

            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_GetOnBehalfEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try

        Return lstEMS

    End Function

    Public Shared Sub UpdateDelegation(ByVal rStrSystemCode As String, ByVal content As DelegationExternalReqDTO, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. GetPageElementSetting                                          ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        Try

            ResetCredentialSession(objSystemAccess)

            Using (AppMonLogging.StepWithProfiler("EMS", "EMS_UpdateDelegation", content))


                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/UpdateDelegationDetail",
                                                              Method.POST,
                                                             New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(content)).Result

                If data Is Nothing Then
                    rObjMessage = ShowHttpReqestStatusInfo("UpdateDelegationDetail", JsonConvert.SerializeObject(content, Formatting.Indented))
                Else
                    Dim strResult As String = JsonConvert.SerializeObject(data, Formatting.Indented)
                End If

            End Using



        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_UpdateDelegation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally
        End Try
    End Sub

    Public Shared Sub UpdateOnbehalf(ByVal rStrSystemCode As String, ByVal content As OnBehalfExternalReqDTO, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. GetPageElementSetting                                          ---
        '-----------------------------------------------------------------------------------------
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)


        Dim x = JsonConvert.SerializeObject(content)

        Try

            ResetCredentialSession(objSystemAccess)

            Using (AppMonLogging.StepWithProfiler("EMS", "EMS_UpdateOnbehalf", content))

                Dim data = WebApiManager.InvokeWebApi(Of Object)(objSystemAccess.EMS_Api_URL + "External/UpdateOnBehalfDetail/",
                                                                 Method.POST,
                                                             New Dictionary(Of String, String)() From {
                {"Content-Type", "application/json"}
            }, Nothing, JsonConvert.SerializeObject(content)).Result

                If data Is Nothing Then
                    rObjMessage = ShowHttpReqestStatusInfo("UpdateOnBehalfDetail", JsonConvert.SerializeObject(content, Formatting.Indented))
                Else
                    Dim strResult As String = JsonConvert.SerializeObject(data, Formatting.Indented)
                End If
            End Using


        Catch ex As Exception
            rObjMessage.MsgCode = "EMSDB_UpdateOnbehalf"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.ToString()
        Finally

        End Try

    End Sub

#End Region

#Region "Public Functions (User Group)"


#End Region

    Public Shared Sub EAS_EmployeeStatus(ByVal EmployeeID As String, ByVal IsEmployeeTerminated As Boolean, ByRef rObjMessage As MessageObject) 'ok

        If (GeneralManager.EAS_EmployeeStatus = "Y") Then
            Try

                If WebApiManager.SessionExpired Or WebApiManager.ClientId <> GeneralManager.GetE1_Api_Client_Id Then
                    WebApiManager.ConfigureWebApiClientCredentials(GeneralManager.GetE1_Api_Token_URL, GeneralManager.GetE1_UserID, GeneralManager.GetE1_Api_Client_Id, GeneralManager.GetE1_Api_Client_Secret)
                End If


                Dim req1 = New With
                {
                    .EmployeeID = EmployeeID,
                    .IsEmployeeTerminated = IsEmployeeTerminated
                }

                Dim data = WebApiManager.InvokeWebApi(Of Object)(GeneralManager.GetEAS_EmployeeStatus_API_URL, Method.POST, New Dictionary(Of String, String)() From {
                    {"Content-Type", "application/json"}
                }, Nothing, JsonConvert.SerializeObject(req1)).Result

                If (data Is Nothing) Then
                    ShowHttpReqestStatusInfo("EAS_EmployeeStatus", JsonConvert.SerializeObject(req1, Formatting.Indented))
                Else
                    If Not (JsonConvert.SerializeObject(data).Contains("Success") Or JsonConvert.SerializeObject(data).Contains("not found")) Then
                        GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "[" + GeneralManager.GetUAMSiteName + "] Err: Calling EAS_EmployeeStatus: " + GeneralManager.GetEAS_EmployeeStatus_API_URL, JsonConvert.SerializeObject(data))
                    Else

                        Dim rObjExternal As New External

                        rObjExternal.Company_Code = GeneralManager.GetLoginCompanyCode
                        rObjExternal.Request_ID = "EAS_" + EmployeeID
                        rObjExternal.User_ID = EmployeeID
                        rObjExternal.User_Name = ""
                        rObjExternal.Email = ""
                        rObjExternal.Status_User = GeneralManager.GetStatusActive
                        rObjExternal.Attributes = JsonConvert.SerializeObject(data)
                        rObjExternal.Active_From = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        rObjExternal.Created_By = "SYSTEM"
                        rObjExternal.LastUpdated_By = "SYSTEM"

                        If (IsEmployeeTerminated) Then
                            BaseUserDB.InsertUpdateRequestUser(rObjExternal, rObjMessage)
                        Else
                            BaseUserDB.DeleteRequestUser(rObjExternal, rObjMessage)
                        End If

                    End If
                End If

            Catch ex As Exception
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "[" + GeneralManager.GetUAMSiteName + "] Err: Calling EAS_EmployeeStatus: " + GeneralManager.GetEAS_EmployeeStatus_API_URL, ex.ToString())
            Finally
            End Try
        End If



    End Sub



    Public Shared Sub reGen_E1RequestAttribute()

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)

        conSQL.Open()


        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()


            '------------------------------------------------------------------------------------------------
            '--- delete from Actual Table (Insert to Temp Table with inactive status)
            ''------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = "Select ru.*, s.System_Code from Request_User ru "
            strSQL = strSQL & "Left Join Request_Head r on r.Request_ID = ru.Request_ID "
            strSQL = strSQL & "Left Join master_system s on s.System_Code = r.System_Code "
            strSQL = strSQL & "where ISNULL(EMS_Api_Client_Id,'') <> '' "
            strSQL = strSQL & "And isnull(cast(ru.[Attributes] as nvarchar(max)),'') = '' "

            sqlCmd.CommandText = strSQL

            '------------------------------------------------------------------------------------------------
            Using sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

                While sqlReader.Read()

                    Dim objExternal As New EMS

                    objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID")).Trim()
                    Dim objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, sqlReader.GetString(sqlReader.GetOrdinal("System_Code")).Trim(), "", objExternal.User_ID, Nothing)
                    If Not (objUser.EmployeeAccess Is Nothing) Then

                        objUser.EmployeeAccess.StaffId = objExternal.User_ID
                        Dim rObjExternal As New External

                        rObjExternal.Company_Code = GeneralManager.GetLoginCompanyCode
                        rObjExternal.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID")).Trim()
                        rObjExternal.User_ID = objExternal.User_ID
                        rObjExternal.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name")).Trim()
                        rObjExternal.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email")).Trim()
                        rObjExternal.Status_User = GeneralManager.GetStatusActive
                        rObjExternal.Attributes = JsonConvert.SerializeObject(objUser.EmployeeAccess)
                        rObjExternal.Created_By = "SYSTEM"
                        rObjExternal.LastUpdated_By = "SYSTEM"
                        rObjExternal.Active_From = Nothing
                        BaseUserDB.InsertUpdateRequestUser(rObjExternal, Nothing)

                    End If

                End While

                sqlReader.Close()

            End Using



        Catch ex As SqlException

        Catch ex2 As Exception

        Finally

            conSQL.Close()
            conSQL.Dispose()
        End Try


    End Sub
End Class
