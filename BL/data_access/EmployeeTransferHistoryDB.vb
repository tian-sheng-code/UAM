Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class EmployeeTransferHistoryDB

#Region "Private Functions"

#End Region

#Region "Public Functions"

    Public Shared Function GetEmployeeTransferHistoryPendingStatus(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As EmployeeTransferHistory

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Employee Transfer History record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing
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
            strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.OrgStruct_Code, a.Sequence, a.Commencement_Date, a.Designation, a.Ext_Number, a.DID_Number, "
            strSQL = strSQL & "a.Location, a.Status, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, b.Dept_Description, "
            strSQL = strSQL & "a.HOD_ID, c.Emp_Name as HOD_Name, a.Position_Type, e.Description as Position_Type_Desc, a.Reporting_To , d.Emp_Name as Reporting_To_Name "
            strSQL = strSQL & "From  Employee_TransferHistory as a "
            strSQL = strSQL & "LEFT JOIN OrgStruct_Dept    as b on a.Company_Code = b.Company_Code and a.Dept_Code = b.Dept_Code and a.OrgStruct_Code = b.OrgStruct_Code "
            strSQL = strSQL & "LEFT JOIN Employee_Head		 as c on a.Company_Code = c.Company_Code and a.HOD_ID = c.Emp_ID "
            strSQL = strSQL & "LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.Reporting_To = d.Emp_ID "
            strSQL = strSQL & "LEFT JOIN SYS_PositionType  as e on a.Company_Code = e.Company_Code and a.Position_Type = e.Code and e.Culture_Code = @culture_code "
            strSQL = strSQL & "Where (a.Company_Code   = @company_code) and (a.Emp_ID = @emp_id) and (a.Status = @status) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = rStrEmpID
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusPending)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployeeTransferHistory = New EmployeeTransferHistory()
                objEmployeeTransferHistory.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployeeTransferHistory.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_id"))
                objEmployeeTransferHistory.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Commencement_Date")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Commencement_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Commencement_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objEmployeeTransferHistory.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                objEmployeeTransferHistory.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Description")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type_Desc")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type_Desc"))
                Else
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                        objEmployeeTransferHistory.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To_Name")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then

                    If GeneralManager.GetEmployeeLocationMaster Then
                        objEmployeeTransferHistory.Location_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                        Dim loc = EmployeeLocationManager.GetEmployeeLocation(objEmployeeTransferHistory.Location_Code, Nothing)
                        If (loc IsNot Nothing) Then
                            objEmployeeTransferHistory.Location = loc.Description
                        End If

                    Else
                        objEmployeeTransferHistory.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                    End If


                End If

                objEmployeeTransferHistory.Section_ID = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty.Section_ID
                objEmployeeTransferHistory.Action = "UPDATE"

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeTransferHistoryPendingStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployeeTransferHistory

    End Function

    Public Shared Function GetEmployeeTransferHistoryAll(ByVal rStrCompanyCode As String, ByVal rIntDaysBefore As Integer, ByRef rObjMessage As MessageObject, ByVal rstrNow As String) As List(Of EmployeeTransferHistory) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section retrieve transfer history records.  (                            ---
        '---     Added by Ei Ei
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeTransferHistory As EmployeeTransferHistory
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployeeTransferHistory As List(Of EmployeeTransferHistory) = New List(Of EmployeeTransferHistory)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.* "
            strSQL = strSQL & "FROM   Employee_TransferHistory As a "
            strSQL = strSQL & "WHERE  (a.Company_Code = @company_code) And "
            strSQL = strSQL & "       (DateDiff(d,@now,a.Commencement_Date)<= @days_before) And "
            strSQL = strSQL & "       (a.Status = 'P')"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@days_before", rIntDaysBefore)
            sqlCmd.Parameters.AddWithValue("@now", IIf(String.IsNullOrEmpty(rstrNow), DateTime.Now.ToString, rstrNow))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployeeTransferHistory = New EmployeeTransferHistory()
                objEmployeeTransferHistory.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployeeTransferHistory.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                objEmployeeTransferHistory.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Commencement_Date")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Commencement_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Commencement_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objEmployeeTransferHistory.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                lstEmployeeTransferHistory.Add(objEmployeeTransferHistory)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingTransferEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployeeTransferHistory

    End Function

    Public Shared Sub InsertUpdateEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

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

            If (rObjEmployeeTransferHistory.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Employee_TransferHistory ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Sequence, "
                strSQL = strSQL & "  Commencement_Date, "
                strSQL = strSQL & "  OrgStruct_Code, "
                strSQL = strSQL & "  Dept_Code,"
                strSQL = strSQL & "  HOD_ID,"
                strSQL = strSQL & "  Reporting_To,"
                strSQL = strSQL & "  Designation, "
                strSQL = strSQL & "  Ext_Number, "
                strSQL = strSQL & "  DID_Number, "
                strSQL = strSQL & "  Location, "
                strSQL = strSQL & "  Position_Type,"
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  (Select IsNull(Max(Sequence) + 1, 1) From Employee_TransferHistory where Company_Code = @company_code and Emp_id = @emp_id), "
                strSQL = strSQL & "  @commencement_date, "
                strSQL = strSQL & "  @orgstruct_code, "
                strSQL = strSQL & "  @dept_code, "
                strSQL = strSQL & "  @hod_id, "
                strSQL = strSQL & "  @reporting_to, "
                strSQL = strSQL & "  @designation, "
                strSQL = strSQL & "  @ext_number, "
                strSQL = strSQL & "  @did_number, "
                strSQL = strSQL & "  @location, "
                strSQL = strSQL & "  @position_type, "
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
                strSQL = strSQL & "Update Employee_TransferHistory "
                strSQL = strSQL & "Set    OrgStruct_Code    = @orgstruct_code, "
                strSQL = strSQL & "       Commencement_Date = @commencement_date,"
                strSQL = strSQL & "       Dept_Code         = @dept_code,"
                strSQL = strSQL & "       HOD_ID            = @hod_id,"
                strSQL = strSQL & "       Reporting_To      = @reporting_to,"
                strSQL = strSQL & "       Designation       = @designation, "
                strSQL = strSQL & "       Ext_Number        = @ext_number, "
                strSQL = strSQL & "       DID_Number        = @DID_number, "
                strSQL = strSQL & "       Location          = @location, "
                strSQL = strSQL & "       Position_Type     = @position_type,"
                strSQL = strSQL & "       Status            = @status, "
                strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date  = getdate() "
                strSQL = strSQL & "Where  Company_Code      = @company_code and "
                strSQL = strSQL & "       Emp_ID            = @emp_id and "
                strSQL = strSQL & "       Sequence          = @sequence "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployeeTransferHistory.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployeeTransferHistory.Employee_ID.ToUpper)
            If (rObjEmployeeTransferHistory.Action = "UPDATE") Then
                sqlCmd.Parameters.AddWithValue("@sequence", rObjEmployeeTransferHistory.Sequence)
            End If
            sqlCmd.Parameters.AddWithValue("@commencement_date", IIf(rObjEmployeeTransferHistory.Commencement_Date = "", DBNull.Value, rObjEmployeeTransferHistory.Commencement_Date))
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjEmployeeTransferHistory.OrgStruct_Code)
            sqlCmd.Parameters.AddWithValue("@dept_code", rObjEmployeeTransferHistory.Department_Code)
            sqlCmd.Parameters.AddWithValue("@hod_id", rObjEmployeeTransferHistory.HOD_ID)
            sqlCmd.Parameters.AddWithValue("@reporting_to", rObjEmployeeTransferHistory.ReportingTo_ID)
            sqlCmd.Parameters.AddWithValue("@designation", rObjEmployeeTransferHistory.Designation)
            sqlCmd.Parameters.AddWithValue("@ext_number", rObjEmployeeTransferHistory.Ext_Number)
            sqlCmd.Parameters.AddWithValue("@did_number", rObjEmployeeTransferHistory.DID_Number)

            If GeneralManager.GetEmployeeLocationMaster Then
                sqlCmd.Parameters.AddWithValue("@location", rObjEmployeeTransferHistory.Location_Code)
            Else
                sqlCmd.Parameters.AddWithValue("@location", rObjEmployeeTransferHistory.Location)
            End If


            sqlCmd.Parameters.AddWithValue("@position_type", rObjEmployeeTransferHistory.PositionType_Code)
            sqlCmd.Parameters.AddWithValue("@status", rObjEmployeeTransferHistory.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployeeTransferHistory.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployeeTransferHistory.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordEmployeeTransferHistory"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingEmployeeTransferHistory"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rObjEmployeeTransferHistory.Employee_ID
    End Sub

    Public Shared Sub DeleteEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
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

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From Employee_TransferHistory "
            strSQL = strSQL & "Where  Company_Code  = @company_code and "
            strSQL = strSQL & "       Emp_ID        = @emp_id and "
            strSQL = strSQL & "       Sequence      = @sequence and Status = 'P' "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployeeTransferHistory.Company_Code
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = rObjEmployeeTransferHistory.Employee_ID
            sqlCmd.Parameters.AddWithValue("@sequence", rObjEmployeeTransferHistory.Sequence)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingEmployeeTransferHistory"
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
