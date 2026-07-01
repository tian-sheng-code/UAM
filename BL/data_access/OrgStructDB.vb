Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class OrgStructDB

#Region "Private Functions"

    Private Shared Function GetOrgStructTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "OrgStruct_Code"
                Return "a.OrgStruct_Code"
            Case "OrgStruct_Code DESC"
                Return "a.OrgStruct_Code Desc"
            Case "Short_Name"
                Return "a.Short_Name"
            Case "Short_Name DESC"
                Return "a.Short_Name Desc"
            Case "OrgStruct_Description DESC"
                Return "a.OrgStruct_Description Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case Else 'Description
                Return "a.OrgStruct_Description"
        End Select

    End Function

    Private Shared Function GetOrgStructDeptTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Dept_Code"
                Return "a.Dept_Code"
            Case "Dept_Code DESC"
                Return "a.Dept_Code Desc"
            Case "Dept_Description DESC"
                Return "a.Dept_Description Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "Short_Name"
                Return "c.Short_Name"
            Case "Short_Name DESC"
                Return "c.Short_Name Desc"
            Case Else 'Description
                Return "a.Dept_Description"
        End Select

    End Function

    Private Shared Function GetOrgStructSysTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "System_Code"
                Return "a.System_Code"
            Case "System_Code DESC"
                Return "a.System_Code Desc"
            Case "System_Description DESC"
                Return "a.System_Description Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "Short_Name"
                Return "c.Short_Name"
            Case "Short_Name DESC"
                Return "c.Short_Name Desc"
            Case Else 'Description
                Return "a.System_Description"
        End Select

    End Function

#End Region

#Region "Public Functions (Organization Structure)"

    Public Shared Function GetOrgStructs(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.OrgStruct_Code, a.OrgStruct_Level_Code, a.Short_Name,a.defaultLocationID, "
            strSQL = strSQL & "       a.OrgStruct_Description, a.Status, b.Description as xStatusDesc "
            strSQL = strSQL & "From   OrgStruct_Head as a "
            strSQL = strSQL & "         Left Join SYS_OrgStructHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code like @code) and "
            strSQL = strSQL & "       (a.Short_Name like @description) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & OrgStructDB.GetOrgStructTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
            sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.OrgStruct_Level_Code = sqlReader.GetInt32(sqlReader.GetOrdinal("OrgStruct_Level_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))


                If (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocationID")).Equals(DBNull.Value)) Then
                    objOrgStruct.defaultLocationID = 0
                Else
                    objOrgStruct.defaultLocationID = sqlReader.GetInt32(sqlReader.GetOrdinal("defaultLocationID"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objOrgStruct.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objOrgStruct.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If

                lstOrgStruct.Add(objOrgStruct)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructs"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstOrgStruct

    End Function

    Public Shared Function GetOrgStruct(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocationID")).Equals(DBNull.Value)) Then
                    objOrgStruct.defaultLocationID = 0
                Else
                    objOrgStruct.defaultLocationID = sqlReader.GetInt32(sqlReader.GetOrdinal("defaultLocationID"))
                End If

                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.OrgStruct_Level_Code = sqlReader.GetInt32(sqlReader.GetOrdinal("OrgStruct_Level_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objOrgStruct.Parent_OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("Parent_OrgStruct_Code"))
                objOrgStruct.Email_Notification = sqlReader.GetString(sqlReader.GetOrdinal("Email_Notification"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Employee_Company")).Equals(DBNull.Value)) Then
                    objOrgStruct.Employee_Company = GeneralManager.GetNoCode
                Else
                    objOrgStruct.Employee_Company = sqlReader.GetString(sqlReader.GetOrdinal("Employee_Company"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("BankToken_Company")).Equals(DBNull.Value)) Then
                    objOrgStruct.BankToken_Company = GeneralManager.GetNoCode
                Else
                    objOrgStruct.BankToken_Company = sqlReader.GetString(sqlReader.GetOrdinal("BankToken_Company"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("LocalOperation_Company")).Equals(DBNull.Value)) Then
                    objOrgStruct.LocalOperation_Company = GeneralManager.GetNoCode
                Else
                    objOrgStruct.LocalOperation_Company = sqlReader.GetString(sqlReader.GetOrdinal("LocalOperation_Company"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("allow_employee_creation")).Equals(DBNull.Value)) Then
                    objOrgStruct.AllowEmployeeCreation = GeneralManager.GetNoCode
                Else
                    objOrgStruct.AllowEmployeeCreation = sqlReader.GetString(sqlReader.GetOrdinal("allow_employee_creation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ProcCust_Code")).Equals(DBNull.Value)) Then objOrgStruct.ProcCust_Code = sqlReader.GetString(sqlReader.GetOrdinal("ProcCust_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UEN")).Equals(DBNull.Value)) Then objOrgStruct.UEN = sqlReader.GetString(sqlReader.GetOrdinal("UEN"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStruct"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function
    Public Shared Function GetOrgStructByEmpID(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrConSQL As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConSQL)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head o "
            strSQL = strSQL & " Left Join Employee_Head e on e.OrgStruct_Code = o.OrgStruct_Code "
            strSQL = strSQL & "Where  (o.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (e.Emp_ID = @emp_ID) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_ID", IIf(String.IsNullOrEmpty(rStrEmpID),DBNull.Value,rStrEmpID))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocationID")).Equals(DBNull.Value)) Then
                    objOrgStruct.defaultLocationID = 0
                Else
                    objOrgStruct.defaultLocationID = sqlReader.GetInt32(sqlReader.GetOrdinal("defaultLocationID"))
                End If
                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.OrgStruct_Level_Code = sqlReader.GetInt32(sqlReader.GetOrdinal("OrgStruct_Level_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objOrgStruct.Parent_OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("Parent_OrgStruct_Code"))
                objOrgStruct.Email_Notification = sqlReader.GetString(sqlReader.GetOrdinal("Email_Notification"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetOrgStructByEmpID"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Function GetOrgStructByName(ByVal rStrCompanyCode As String, ByVal rStrName As String, ByVal rStrConSQL As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConSQL)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Short_Name = @name) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@name", rStrName)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocationID")).Equals(DBNull.Value)) Then
                    objOrgStruct.defaultLocationID = 0
                Else
                    objOrgStruct.defaultLocationID = sqlReader.GetInt32(sqlReader.GetOrdinal("defaultLocationID"))
                End If
                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.OrgStruct_Level_Code = sqlReader.GetInt32(sqlReader.GetOrdinal("OrgStruct_Level_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objOrgStruct.Parent_OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("Parent_OrgStruct_Code"))
                objOrgStruct.Email_Notification = sqlReader.GetString(sqlReader.GetOrdinal("Email_Notification"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStruct"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Function GetOrgStructByDesc(ByVal rStrCompanyCode As String, ByVal rStrName As String, ByVal rStrConSQL As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConSQL)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (orgstruct_description = @name) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@name", rStrName)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocationID")).Equals(DBNull.Value)) Then
                    objOrgStruct.defaultLocationID = 0
                Else
                    objOrgStruct.defaultLocationID = sqlReader.GetInt32(sqlReader.GetOrdinal("defaultLocationID"))
                End If
                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.OrgStruct_Level_Code = sqlReader.GetInt32(sqlReader.GetOrdinal("OrgStruct_Level_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objOrgStruct.Parent_OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("Parent_OrgStruct_Code"))
                objOrgStruct.Email_Notification = sqlReader.GetString(sqlReader.GetOrdinal("Email_Notification"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStruct"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function
    Public Shared Function GetOrgStructRunningNo() As String


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim rtn = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select prefix + RIGHT([format] + CAST((LastReadyNumber + 1) AS NVARCHAR), LEN([format])) from SYS_AutoNumberOrgStruct"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            rtn = sqlCmd.ExecuteScalar().ToString()


        Catch ex As SqlException

        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return rtn

    End Function



    Public Shared Sub UpdateOrgStructRunningNo()


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim rtn = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "update SYS_AutoNumberOrgStruct set LastReadyNumber=LastReadyNumber+1"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.ExecuteNonQuery()


        Catch ex As SqlException

        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try



    End Sub

    Public Shared Function GetOrgStructCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master audit information.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   OrgStruct_Head as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct()
                objOrgStruct.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objOrgStruct.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objOrgStruct.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objOrgStruct.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objOrgStruct.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objOrgStruct.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objOrgStruct.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objOrgStruct.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Function GetOrgStructList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       Status = @status "
            strSQL = strSQL & "Order  By Short_Name "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetOrgStructListWithFilter(ByVal rStrCompanyCode As String, ByVal IsEmployeeCompany As Boolean, ByVal IsBankTokenCompany As Boolean, ByVal IsLocalOperationCompany As Boolean, ByVal rStrBankCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       Status = @status "
            If IsEmployeeCompany = True Then
                strSQL = strSQL & " and Employee_Company = @yescode "
            End If
            If IsBankTokenCompany = True Then
                strSQL = strSQL & " and BankToken_Company = @yescode "
                'strSQL = strSQL & " and OrgStruct_Code in "
                'strSQL = strSQL & " (  select	Distinct OrgStruct_Code from Master_BankTokenEntityGroupDetail "
                'strSQL = strSQL & "   where Bank_Code = @bank_code or @bank_code is null) "
            End If
            If IsLocalOperationCompany = True Then
                strSQL = strSQL & " and LocalOperation_Company = @yescode "
            End If
            strSQL = strSQL & "Order  By OrgStruct_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@yescode", GeneralManager.GetYesCode)
            sqlCmd.Parameters.Add("@bank_code", SqlDbType.VarChar).Value = IIf(rStrBankCode = "", DBNull.Value, rStrBankCode)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetOrgStructL(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       Status = @status and  "
            strSQL = strSQL & "       OrgStruct_Code = @OrgStruct_Code "
            'strSQL = strSQL & "Order  By Short_Name "
            strSQL = strSQL & "UNION "
            strSQL = strSQL & "Select DISTINCT OH.* "
            strSQL = strSQL & "From   OrgStruct_Head OH "
            strSQL = strSQL & "       JOIN Employee_Head EH ON OH.OrgStruct_Code = EH.OrgStruct_Code AND OH.Company_Code = EH.Company_Code "
            strSQL = strSQL & "Where  OH.Company_Code = @company_code and "
            strSQL = strSQL & "       OH.Status = @status and  "
            strSQL = strSQL & "       HOD_ID = @UserID "
            'strSQL = strSQL & "Order  By Short_Name "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@OrgStruct_Code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@UserID", GeneralManager.GetCurrentUserID)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetSYS_OrgStructHeadStatusList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   SYS_OrgStructHeadStatus "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       Culture_Code = @culture_code "
            strSQL = strSQL & "Order  By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetSYS_OrgStructHeadStatus(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   SYS_OrgStructHeadStatus "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Code = @code) and "
            strSQL = strSQL & "       Culture_Code = @culture_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("Code")))
                '--- Standard
                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStruct"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Sub InsertUpdateOrgStruct(ByRef rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjOrgStruct.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into OrgStruct_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  OrgStruct_Code, "
                strSQL = strSQL & "  OrgStruct_Level_Code, "
                strSQL = strSQL & "  Short_Name, "
                strSQL = strSQL & "  OrgStruct_Description, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Parent_OrgStruct_Code, "
                strSQL = strSQL & "  Email_Notification, "
                strSQL = strSQL & "  Employee_Company, "
                strSQL = strSQL & "  BankToken_Company, "
                strSQL = strSQL & "  LocalOperation_Company, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date,"
                strSQL = strSQL & "  UEN,"
                strSQL = strSQL & "  ProcCust_Code) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @orgstruct_code, "
                strSQL = strSQL & "  @orgstruct_level_code, "
                strSQL = strSQL & "  @short_name, "
                strSQL = strSQL & "  @orgstruct_description, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @parent_orgstruct_code, "
                strSQL = strSQL & "  @email_notification, "
                strSQL = strSQL & "  @employee_company, "
                strSQL = strSQL & "  @banktoken_company, "
                strSQL = strSQL & "  @localoperation_company, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @uen,"
                strSQL = strSQL & "  @proccust_code"
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update OrgStruct_Head "
                strSQL = strSQL & "Set    OrgStruct_Level_Code  = @orgstruct_level_code, "
                strSQL = strSQL & "       Short_Name            = @short_name, "
                strSQL = strSQL & "       OrgStruct_Description = @orgstruct_description, "
                strSQL = strSQL & "       Status                = @status, "
                strSQL = strSQL & "       Parent_OrgStruct_Code = @parent_orgstruct_code, "
                strSQL = strSQL & "       Email_Notification    = @email_notification, "
                strSQL = strSQL & "       Employee_Company      = @employee_company, "
                strSQL = strSQL & "       BankToken_Company     = @banktoken_company, "
                strSQL = strSQL & "       LocalOperation_Company= @localoperation_company, "
                strSQL = strSQL & "       LastUpdated_By        = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date      = getdate(), "
                strSQL = strSQL & "       UEN                   = @uen, "
                strSQL = strSQL & "       ProcCust_Code         = @proccust_code "
                strSQL = strSQL & "Where  Company_Code          = @company_code and "
                strSQL = strSQL & "       OrgStruct_Code        = @orgstruct_code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            If (String.IsNullOrEmpty(rObjOrgStruct.OrgStruct_Code)) Then
                rObjOrgStruct.OrgStruct_Code = GetOrgStructRunningNo()
            End If
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_level_code", rObjOrgStruct.OrgStruct_Level_Code)
            sqlCmd.Parameters.AddWithValue("@short_name", rObjOrgStruct.Short_Name)
            sqlCmd.Parameters.AddWithValue("@orgstruct_description", rObjOrgStruct.OrgStruct_Desc)
            sqlCmd.Parameters.AddWithValue("@status", rObjOrgStruct.Status)
            sqlCmd.Parameters.AddWithValue("@parent_orgstruct_code", rObjOrgStruct.Parent_OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@email_notification", rObjOrgStruct.Email_Notification)
            sqlCmd.Parameters.AddWithValue("@employee_company", rObjOrgStruct.Employee_Company)
            sqlCmd.Parameters.AddWithValue("@banktoken_company", rObjOrgStruct.BankToken_Company)
            sqlCmd.Parameters.AddWithValue("@localoperation_company", rObjOrgStruct.LocalOperation_Company)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjOrgStruct.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjOrgStruct.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@proccust_code", rObjOrgStruct.ProcCust_Code)
            sqlCmd.Parameters.AddWithValue("@uen", rObjOrgStruct.UEN)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordOrgStruct"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingOrgStruct"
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

    Public Shared Function GetOrgStructDeptCodeNew_Numeric(ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim Dept_Code As String

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "SELECT max(CAST(Dept_Code AS INT)) + 1 as [Dept_Code]  FROM OrgStruct_Dept WHERE ISNUMERIC([Dept_Code]) = 1 "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            Dept_Code = sqlCmd.ExecuteScalar().ToString()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetOrgStructDeptCodeNew_Numeric"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return Dept_Code

    End Function

    Public Shared Sub DeleteOrgStruct(ByVal rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            'strSQL = ""
            'strSQL = strSQL & "Delete From OrgStruct_Head "
            'strSQL = strSQL & "Where  Company_Code    = @company_code and "
            'strSQL = strSQL & "       OrgStruct_Code  = @code "
            strSQL = ""
            strSQL = strSQL & "Update OrgStruct_Head "
            strSQL = strSQL & "Set    Status          = @status "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       OrgStruct_Code  = @code "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStruct"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function IsOrgStructInUsed(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a System Department.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnResult As Boolean = True
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   System_Dept "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)

            sqlReader = sqlCmd.ExecuteReader()
            blnResult = False
            If sqlReader.Read() Then
                blnResult = True
            End If
            sqlReader.Close()

            If blnResult = False Then

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   Employee_Head "
                strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
                strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) "

                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
                sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)

                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
                If sqlReader.Read() Then
                    blnResult = True
                End If
                sqlReader.Close()

            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsOrgStructInUsed"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnResult

    End Function

#End Region


#Region "Public Functions (Organization Structure - Department)"

    Public Shared Function GetOrgStructDeptList(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.OrgStruct_Code, c.Short_Name, a.Dept_Code, a.Dept_Description, "
            strSQL = strSQL & "       a.OrgStruct_Code + a.Dept_Code as Combination_Code, ISNULL(c.Short_Name,'') + ' - ' + a.Dept_Description as Combination_Description "
            strSQL = strSQL & "From   OrgStruct_Dept as a "
            strSQL = strSQL & "         Left Join SYS_OrgStructHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on c.Company_Code = a.Company_Code and c.OrgStruct_Code = a.OrgStruct_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By c.Short_Name, a.Dept_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetOrgStructDeptL(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrOrgStructDeptCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.OrgStruct_Code, c.Short_Name, a.Dept_Code, a.Dept_Description, "
            strSQL = strSQL & "       a.OrgStruct_Code + a.Dept_Code as Combination_Code, ISNULL(c.Short_Name,'') + ' - ' + a.Dept_Description as Combination_Description "
            strSQL = strSQL & "From   OrgStruct_Dept as a "
            strSQL = strSQL & "         Left Join SYS_OrgStructHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on c.Company_Code = a.Company_Code and c.OrgStruct_Code = a.OrgStruct_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) and  "
            strSQL = strSQL & "       (a.Dept_Code = @Dept_Code or @status is null) "
            strSQL = strSQL & "Order  By c.Short_Name, a.Dept_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Dept_Code", rStrOrgStructDeptCode)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetOrgStructDepts(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentName As String, ByVal rStrSystemCode As String, ByVal rStrStatus As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.OrgStruct_Code, c.Short_Name, a.Dept_Code, a.Dept_Description, "
            strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
            strSQL = strSQL & "From   OrgStruct_Dept as a "
            strSQL = strSQL & "         Left Join SYS_OrgStructHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on c.Company_Code = a.Company_Code and c.OrgStruct_Code = a.OrgStruct_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code = @code or @code is null) and "
            strSQL = strSQL & "       (c.Short_Name like @orgstruct_name or @orgstruct_name is null) and "
            strSQL = strSQL & "       (a.Dept_Description like @department_name or @department_name is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & OrgStructDB.GetOrgStructDeptTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@orgstruct_name", IIf(rStrOrgStructName = "", DBNull.Value, "%" & rStrOrgStructName & "%"))
            sqlCmd.Parameters.AddWithValue("@department_name", IIf(rStrDepartmentName = "", DBNull.Value, "%" & rStrDepartmentName & "%"))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct()
                objOrgStruct.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                objOrgStruct.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                objOrgStruct.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objOrgStruct.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objOrgStruct.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If

                lstOrgStruct.Add(objOrgStruct)
            End While

            sqlReader.Close()

            If rStrSystemCode <> "" Then
                Dim lstSelectedDepartment As List(Of SystemAccess) = New List(Of SystemAccess)
                Dim i, m As Integer
                Dim objDepartment As OrgStruct
                lstSelectedDepartment = SystemAccessManager.GetSystemDepts(rStrSystemCode, rObjMessage, "")


                For m = 0 To lstOrgStruct.Count - 1
                    objDepartment = lstOrgStruct.Item(m)

                    'If Item exist in System Dept, disable select button
                    objDepartment.Exist_Flag = True
                    objDepartment.CSS_Type = "cssButton"
                    For i = 0 To lstSelectedDepartment.Count - 1
                        If lstSelectedDepartment.Item(i).OrgStruct_Code = objDepartment.OrgStruct_Code And lstSelectedDepartment.Item(i).Department_Code = objDepartment.Department_Code Then
                            objDepartment.Exist_Flag = False
                            objDepartment.CSS_Type = "cssButtonDisabled"
                            Exit For
                        End If
                    Next
                Next

            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructDepts"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstOrgStruct

    End Function

    Public Shared Function GetOrgStructDept(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Dept "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (Dept_Code      = @dept_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@dept_code", rStrDeptCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                objOrgStruct.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructDept"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Sub InsertUpdateOrgStructDept(ByVal rObjOrgStruct As OrgStruct, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjOrgStruct.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into OrgStruct_Dept ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  OrgStruct_Code, "
                strSQL = strSQL & "  Dept_Code, "
                strSQL = strSQL & "  Dept_Description, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @orgstruct_code, "
                strSQL = strSQL & "  @dept_code, "
                strSQL = strSQL & "  @dept_description, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update OrgStruct_Dept "
                strSQL = strSQL & "Set    Dept_Description      = @dept_description, "
                strSQL = strSQL & "       Status                = @status, "
                strSQL = strSQL & "       LastUpdated_By        = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date      = getdate() "
                strSQL = strSQL & "Where  Company_Code          = @company_code and "
                strSQL = strSQL & "       OrgStruct_Code        = @orgstruct_code and "
                strSQL = strSQL & "       Dept_Code             = @dept_code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@dept_code", rObjOrgStruct.Department_Code)
            sqlCmd.Parameters.AddWithValue("@dept_description", rObjOrgStruct.Department_Desc)
            sqlCmd.Parameters.AddWithValue("@status", rObjOrgStruct.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjOrgStruct.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjOrgStruct.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordOrgStructDept"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingOrgStructDept"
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

    Public Shared Sub DeleteOrgStructDept(ByVal rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From OrgStruct_Dept "
            'strSQL = strSQL & "Update OrgStruct_Dept "
            'strSQL = strSQL & "Set    Status          = @status "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (Dept_Code      = @dept_code) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@dept_code", rObjOrgStruct.Department_Code)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStructDept"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteOrgStructDepts(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From OrgStruct_Head "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStructDept"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function IsDepartmentInUsed(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a System Department.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnResult As Boolean = True
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   System_Dept "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (Dept_Code      = @dept_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@dept_code", rStrDeptCode)
            sqlReader = sqlCmd.ExecuteReader()
            blnResult = False
            If sqlReader.Read() Then
                blnResult = True
            End If
            sqlReader.Close()

            If blnResult = False Then

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   Employee_Head "
                strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
                strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
                strSQL = strSQL & "       (Dept_Code      = @dept_code) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
                sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
                sqlCmd.Parameters.AddWithValue("@dept_code", rStrDeptCode)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
                If sqlReader.Read() Then
                    blnResult = True
                End If
                sqlReader.Close()

            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsDepartmentInUsed"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnResult

    End Function

    Public Shared Function GetOrgStructByShortName(ByVal rStrCompanyCode As String, ByVal rStrName As String, ByVal rStrConSQL As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConSQL)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_Head "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Short_Name = @name) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@name", rStrName)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocationID")).Equals(DBNull.Value)) Then
                    objOrgStruct.defaultLocationID = 0
                Else
                    objOrgStruct.defaultLocationID = sqlReader.GetInt32(sqlReader.GetOrdinal("defaultLocationID"))
                End If
                objOrgStruct.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.OrgStruct_Level_Code = sqlReader.GetInt32(sqlReader.GetOrdinal("OrgStruct_Level_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objOrgStruct.Parent_OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("Parent_OrgStruct_Code"))
                objOrgStruct.Email_Notification = sqlReader.GetString(sqlReader.GetOrdinal("Email_Notification"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStruct"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Function GetDeptList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject, Optional rStrOrgStruct_Code As String = Nothing) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Distinct a.Dept_Code as Code, a.Dept_Description as Description, a.Dept_Description + ' (' + h.Short_Name + ')' as FullDesc "
            strSQL = strSQL & "From   OrgStruct_Dept as a "
            strSQL = strSQL & "left join OrgStruct_Head h on h.OrgStruct_Code = a.OrgStruct_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code = @OrgStruct_Code or @OrgStruct_Code is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By a.Dept_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@OrgStruct_Code", IIf(String.IsNullOrEmpty(rStrOrgStruct_Code), DBNull.Value, rStrOrgStruct_Code))
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingDeptList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

#End Region



#Region "Public Functions (Organization Structure - Default System)"

    Public Shared Function GetDefaultSystemList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds default system list (RCS list)                                  ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.System_Code, a.System_Description "
            strSQL = strSQL & "From   Master_System as a "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) and "
            strSQL = strSQL & "       (a.Navigate_URL = @navigate_url or (a.Navigate_URL = @navigate_url2 and System_Description like @travel_app) or (a.Navigate_URL = @navigate_url3 and System_Description like @uam_app)  or (a.Navigate_URL = @navigate_url4 and System_Description like @eportal) or (a.Navigate_URL = @navigate_url5 and System_Description like @oas_app) or (a.Navigate_URL = @navigate_url6 and System_Description like @rcs_app))"
            strSQL = strSQL & "Order  By a.System_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@navigate_url", "RCSUserBrowse.aspx")
            sqlCmd.Parameters.AddWithValue("@navigate_url2", "HDPUserBrowse.aspx")
            sqlCmd.Parameters.AddWithValue("@travel_app", "%" & "Travel" & "%")
            sqlCmd.Parameters.AddWithValue("@navigate_url3", "StandardUserBrowse.aspx")
            sqlCmd.Parameters.AddWithValue("@uam_app", "%" & "UAM" & "%")
            sqlCmd.Parameters.AddWithValue("@navigate_url4", "ExternalUserBrowse.aspx")
            sqlCmd.Parameters.AddWithValue("@eportal", "%" & "%" & "portal" & "%")
            sqlCmd.Parameters.AddWithValue("@navigate_url5", "Standard3UserBrowse.aspx")
            sqlCmd.Parameters.AddWithValue("@oas_app", "%" & "%" & "oas" & "%")
            sqlCmd.Parameters.AddWithValue("@navigate_url6", "E1sysUserBrowse.aspx")
            sqlCmd.Parameters.AddWithValue("@rcs_app", "%" & "%" & "rcs" & "%")
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingDefaultSystemList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetOrgStructDefaultSystems(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrSystemName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.OrgStruct_Code, c.Short_Name, a.System_Code, a.System_Description, "
            strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
            strSQL = strSQL & "From   OrgStruct_DefaultSys as a "
            strSQL = strSQL & "         Left Join SYS_OrgStructHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on c.Company_Code = a.Company_Code and c.OrgStruct_Code = a.OrgStruct_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.OrgStruct_Code = @code or @code is null) and "
            strSQL = strSQL & "       (c.Short_Name like @orgstruct_name or @orgstruct_name is null) and "
            strSQL = strSQL & "       (a.System_Description like @system_name or @system_name is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & OrgStructDB.GetOrgStructSysTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@orgstruct_name", IIf(rStrOrgStructName = "", DBNull.Value, "%" & rStrOrgStructName & "%"))
            sqlCmd.Parameters.AddWithValue("@system_name", IIf(rStrSystemName = "", DBNull.Value, "%" & rStrSystemName & "%"))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct()
                objOrgStruct.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                objOrgStruct.Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                objOrgStruct.Default_System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objOrgStruct.Default_System_Desc = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objOrgStruct.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objOrgStruct.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If

                lstOrgStruct.Add(objOrgStruct)
            End While

            sqlReader.Close()



        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructDepts"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstOrgStruct

    End Function

    Public Shared Function GetOrgStructDefaultSystem(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_DefaultSys "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (System_Code    = @system_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Default_System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objOrgStruct.Default_System_Desc = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructDept"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function

    Public Shared Sub InsertUpdateOrgStructDefaultSystem(ByVal rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjOrgStruct.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into OrgStruct_DefaultSys ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  OrgStruct_Code, "
                strSQL = strSQL & "  System_Code, "
                strSQL = strSQL & "  System_Description, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @orgstruct_code, "
                strSQL = strSQL & "  @system_code, "
                strSQL = strSQL & "  @system_desc, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update OrgStruct_Dept "
                strSQL = strSQL & "Set    Dept_Description      = @system_desc, "
                strSQL = strSQL & "       Status                = @status, "
                strSQL = strSQL & "       LastUpdated_By        = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date      = getdate() "
                strSQL = strSQL & "Where  Company_Code          = @company_code and "
                strSQL = strSQL & "       OrgStruct_Code        = @orgstruct_code and "
                strSQL = strSQL & "       Dept_Code             = @system_code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjOrgStruct.Default_System_Code)
            sqlCmd.Parameters.AddWithValue("@system_desc", rObjOrgStruct.Default_System_Desc)
            sqlCmd.Parameters.AddWithValue("@status", rObjOrgStruct.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjOrgStruct.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjOrgStruct.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordOrgStructDept"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingOrgStructDept"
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

    Public Shared Sub DeleteOrgStructDefaultSystem(ByVal rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From OrgStruct_Dept "
            'strSQL = strSQL & "Update OrgStruct_Dept "
            'strSQL = strSQL & "Set    Status          = @status "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (System_Code    = @system_code) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjOrgStruct.Default_System_Code)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStructDept"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteOrgStructDefaultSystems(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From OrgStruct_DefaultSys "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStructDept"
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


#Region "Public Functions (Organization Structure - Dept Email Notification)"

    Public Shared Function GetOrgStructDeptNotifications(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------
        Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)
        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_DeptNotification "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then objOrgStruct.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then objOrgStruct.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objOrgStruct.Emp_Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                lstOrgStruct.Add(objOrgStruct)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetOrgStructDeptNotifications"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstOrgStruct

    End Function

    Public Shared Function GetOrgStructDeptNotification(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   OrgStruct_DeptNotification "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (Email          = @email) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
            sqlCmd.Parameters.AddWithValue("@email", rStrEmail)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objOrgStruct = New OrgStruct(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then objOrgStruct.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then objOrgStruct.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objOrgStruct.Emp_Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                objOrgStruct.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objOrgStruct.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOrgStructDeptNotification"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objOrgStruct

    End Function


    Public Shared Sub InsertUpdateOrgStructDeptNotification(ByVal rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjOrgStruct.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into OrgStruct_DeptNotification ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  OrgStruct_Code, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Emp_Name, "
                strSQL = strSQL & "  Email, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @orgstruct_code, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @emp_name, "
                strSQL = strSQL & "  @email, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update OrgStruct_DeptNotification "
                strSQL = strSQL & "Set    Emp_ID                = @emp_id, "
                strSQL = strSQL & "       Emp_Name              = @emp_name, "
                strSQL = strSQL & "       Status                = @status, "
                strSQL = strSQL & "       LastUpdated_By        = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date      = getdate() "
                strSQL = strSQL & "Where  Company_Code          = @company_code and "
                strSQL = strSQL & "       OrgStruct_Code        = @orgstruct_code and "
                strSQL = strSQL & "       Email                 = @email "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjOrgStruct.Emp_ID)
            sqlCmd.Parameters.AddWithValue("@emp_name", rObjOrgStruct.Emp_Name)
            sqlCmd.Parameters.AddWithValue("@email", rObjOrgStruct.Emp_Email)
            sqlCmd.Parameters.AddWithValue("@status", rObjOrgStruct.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjOrgStruct.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjOrgStruct.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordOrgStructDeptNotification"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingOrgStructDeptNotification"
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



    Public Shared Sub DeleteOrgStructDeptNotification(ByVal rObjOrgStruct As OrgStruct, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From OrgStruct_DeptNotification "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
            strSQL = strSQL & "       (Email          = @email) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjOrgStruct.Company_Code)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjOrgStruct.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@email", rObjOrgStruct.Emp_Email)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStructDeptNotification"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteOrgStructDeptNotifications(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From OrgStruct_DeptNotification "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingOrgStructDeptNotification"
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
