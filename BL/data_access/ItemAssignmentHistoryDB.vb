Imports System.Data.SqlClient

Public Class ItemAssignmentHistoryDB

#Region "Public Functions"
  Public Shared Sub InsertUpdateHistory(ByVal rObjItemHistory As ItemAssignmentHistory, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates item assignment history record.                  ---
    '-----------------------------------------------------------------------------------------
    Dim conSQL As SqlConnection
    Dim conSQLLocked As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlCmdLocked As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReaderLocked As SqlDataReader

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim strSysNo As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(rStrConnString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Try

      If (rObjItemHistory.Action = "INSERT") Then 'INSERT
        '-----------------Sys No-------------------------------------------------------------------------------
        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberItemAssignmentHistory "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemHistory.Company_Code

        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberItemAssignmentHistory "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemHistory.Company_Code

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()
          strPrefix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value) = False) Then
            strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          End If
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value) = False) Then
            strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          End If
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        strSysNo = strPrefix & Format(lngLastReadyNumber, strFormat) & strSuffix

      End If
      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If (rObjItemHistory.Action = "INSERT") Then 'INSERT
        strSQL = ""
        strSQL = strSQL & "Insert Into Item_Assignment_History ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Item_Assignment_SysNo, "
        strSQL = strSQL & "  Item_Type, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Asset_ID, "
        strSQL = strSQL & "  Serial_No,"
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @sys_no, "
        strSQL = strSQL & "  @item_type, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @asset_id, "
        strSQL = strSQL & "  @serial_no, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Item_Assignment_History "
        strSQL = strSQL & "Set    Item_Type             = @item_type, "
        strSQL = strSQL & "       Emp_ID                = @emp_id,"
        strSQL = strSQL & "       Asset_ID              = @asset_id,"
        strSQL = strSQL & "       Serial_No             = @serial_no, "
        strSQL = strSQL & "       Status                = @status "
        strSQL = strSQL & "Where  Company_Code          = @company_code and "
        strSQL = strSQL & "       Item_Assignment_SysNo = @sys_no "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjItemHistory.Company_Code)
      sqlCmd.Parameters.AddWithValue("@sys_no", strSysNo)
      sqlCmd.Parameters.AddWithValue("@item_type", rObjItemHistory.Item_Type)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjItemHistory.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@asset_id", rObjItemHistory.Asset_ID)
      sqlCmd.Parameters.AddWithValue("@serial_no", rObjItemHistory.Serial_No)
      sqlCmd.Parameters.AddWithValue("@status", rObjItemHistory.Item_Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjItemHistory.Created_By)

      sqlCmd.ExecuteNonQuery()

      trnSQLLocked.Commit()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQLLocked.Rollback()
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordItemAssignmentHistory"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingItemAssignmentHistory"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rObjItemHistory.SysNo
  End Sub
#End Region
End Class
