Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data
Imports System.Net.Mail

Public Class EmailDB


#Region "Private Functions"

#End Region


#Region "Email Log"
  Public Shared Sub InsertEmailLog(ByVal rObjArrEmail As Object, _
                                   rObjMailMessage As System.Net.Mail.MailMessage, ByRef rObjMessage As MessageObject)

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
    Dim strAutoEmailLogID As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Try

      '--------------------------------------------------------------------------------------------------
      '--- Begin Generate New ID
      '--------------------------------------------------------------------------------------------------

      sqlCmdLocked = New SqlCommand()
      sqlCmdLocked.Connection = conSQLLocked
      sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmdLocked.Transaction = trnSQLLocked

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 Update SYS_AutoNumberEmailLog 
                 SET LastReadyNumber = LastReadyNumber + 1
                 WHERE Company_Code = @Company_Code
               </string>.Value
      '------------------------------------------------------------------------------------------------
      sqlCmdLocked.CommandText = strSQL
      sqlCmdLocked.Parameters.Clear()
      sqlCmdLocked.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmdLocked.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 SELECT *
                 FROM SYS_AutoNumberEmailLog 
                 WHERE Company_Code = @Company_Code
               </string>.Value
      '------------------------------------------------------------------------------------------------
      sqlCmdLocked.CommandText = strSQL
      sqlCmdLocked.Parameters.Clear()
      sqlCmdLocked.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)

      If trnSQLLocked Is Nothing Then
        sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
      Else
        sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
      End If

      While sqlReaderLocked.Read()
        If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Prefix")) Then strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
        lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
        If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Suffix")) Then strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
        If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Format")) Then strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
      End While
      sqlReaderLocked.Close()

      strAutoEmailLogID = strPrefix & Format(lngLastReadyNumber, strFormat) & strSuffix

      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update
      strSQL = ""
      strSQL = strSQL & "Insert Into Email_Log  ( "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  Email_LogSysNo, "
      strSQL = strSQL & "  Trans_Type, "
      strSQL = strSQL & "  Trans_SysNo, "
      strSQL = strSQL & "  Email_From, "
      strSQL = strSQL & "  Email_Recipient, "
      strSQL = strSQL & "  Email_CC, "
      strSQL = strSQL & "  Email_Subject, "
      strSQL = strSQL & "  Email_Message, "
      strSQL = strSQL & "  Email_Content, "
      strSQL = strSQL & "  Email_Attachment, "
      strSQL = strSQL & "  Email_Created ) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @email_logsysno, "
      strSQL = strSQL & "  @trans_type, "
      strSQL = strSQL & "  @trans_sysno, "
      strSQL = strSQL & "  @email_from, "
      strSQL = strSQL & "  @email_recipient, "
      strSQL = strSQL & "  @email_cc, "
      strSQL = strSQL & "  @email_subject, "
      strSQL = strSQL & "  @email_message, "
      strSQL = strSQL & "  @email_content, "
      strSQL = strSQL & "  @email_attachment, "
      strSQL = strSQL & "  getdate() "
      strSQL = strSQL & ") "


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@email_logsysno", strAutoEmailLogID)

      sqlCmd.Parameters.AddWithValue("@trans_type", rObjArrEmail(6))
      sqlCmd.Parameters.AddWithValue("@trans_sysno", rObjArrEmail(7))

      sqlCmd.Parameters.AddWithValue("@email_from", rObjArrEmail(0))
      sqlCmd.Parameters.AddWithValue("@email_recipient", rObjArrEmail(1))
      sqlCmd.Parameters.AddWithValue("@email_cc", rObjArrEmail(3))
      sqlCmd.Parameters.AddWithValue("@email_subject", rObjArrEmail(4))
      sqlCmd.Parameters.AddWithValue("@email_message", rObjArrEmail(5))
      sqlCmd.Parameters.AddWithValue("@email_content", StrToByteArray(MailMessageExtensions.ToEml(rObjMailMessage)))
      sqlCmd.Parameters.AddWithValue("@email_attachment", IIf(rObjArrEmail(10) <> "", rObjArrEmail(9), ""))

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()
      trnSQLLocked.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordEmailLog"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingEmailLog"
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

    rObjMessage.ReturnKey = strAutoEmailLogID

  End Sub

  Public Shared Function StrToByteArray(str As String) As Byte()
    Dim encoding As New System.Text.ASCIIEncoding()
    Return encoding.GetBytes(str)
  End Function 'StrToByteArray

  Public Shared Function ByteArrayToStr(arrByte As Byte()) As String
    Dim encoding As New System.Text.ASCIIEncoding()
    Return encoding.GetString(arrByte)
  End Function 'StrToByteArray

  Public Shared Sub UpdateEmailLog(ByVal rstrAutoEmailLogID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section updates user password.                                           ---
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
      strSQL = strSQL & "Update Email_Log "
      strSQL = strSQL & "Set    Email_Sent          = getdate() "
      strSQL = strSQL & "Where  Company_Code        = @company_code "
      strSQL = strSQL & "   and  Email_LogSysNo     = @email_logsysno "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@email_logsysno", rstrAutoEmailLogID)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingEmailLogSentDate"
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

#Region "Public Methods (Email History)"

  Public Shared Function GetEmailHistoryList(ByVal rStrCompanyCode As String, ByVal rStrTransType As String, _
                             ByVal rStrTransNo As String, ByVal rStrEmailSubject As String, _
                               ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                               ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim objDs As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      If rStrSort = "" Then rStrSort = "Email_Created DESC"
      If rStrSort = "Trans_SysNo" Then
        rStrSort = "x.Trans_SysNo"
      ElseIf rStrSort = "Trans_SysNo DESC" Then
        rStrSort = "x.Trans_SysNo DESC"
      ElseIf rStrSort = "Trans_Type" Then
        rStrSort = "a.Description"
      ElseIf rStrSort = "Trans_Type DESC" Then
        rStrSort = "a.Description DESC"
      ElseIf rStrSort = "Email_Created" Then
        rStrSort = "x.Email_Created"
      ElseIf rStrSort = "Email_Created DESC" Then
        rStrSort = "x.Email_Created DESC"
      Else
        rStrSort = "x." & rStrSort
      End If

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
         select x.Company_Code, x.Email_LogSysNo, x.Email_Subject, x.Email_Created, x.Email_Sent, x.Email_Content, a.Description as Trans_Type, x.Trans_SysNo
          from Email_Log x
            LEFT JOIN SYS_TransType a ON  x.Company_Code = a.Company_Code and x.Trans_Type = a.Code and a.Culture_Code = @culture_code 
            WHERE 
                x.Company_Code = @company_code
            and (a.Description like '%' + isnull(@trans_type,'') + '%')
            and (x.Trans_SysNo like '%' + isnull(@trans_sysno,'') + '%')
            and (x.Email_Subject like '%' + isnull(@email_subject,'') + '%')
            and (cast(CONVERT(varchar(10),x.Email_Created,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))
            order by 

        </string>.Value() & rStrSort
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetCultureCode)
      sqlCmd.Parameters.AddWithValue("@trans_type", IIf(rStrTransType = "", DBNull.Value, rStrTransType))
      sqlCmd.Parameters.AddWithValue("@trans_sysno", IIf(rStrTransNo = "", DBNull.Value, rStrTransNo))
      sqlCmd.Parameters.AddWithValue("@email_subject", IIf(rStrEmailSubject = "", DBNull.Value, rStrEmailSubject))
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(objDs)

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingEmailHistoryList"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objDs
  End Function

  Public Shared Function GetEmailHistory(ByVal rStrCompanyCode As String, ByVal rStrEmailLogSysNo As String, ByRef rObjMessage As MessageObject) As Email 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmail As New Email
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0

    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
         select Company_Code, Email_LogSysNo, Email_Subject, Email_Created, Email_Sent, Email_Content, Trans_Type, Trans_SysNo
          from Email_Log x
            WHERE 
           x.Company_Code = @company_code
            and (x.Email_LogSysNo = @email_logsysno)
           

        </string>.Value()

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@email_logsysno", rStrEmailLogSysNo)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmail = New Email()
        objEmail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmail.Email_Content_Byte = sqlReader.GetSqlBytes(sqlReader.GetOrdinal("Email_Content")).Buffer
        objEmail.Email_Content = ByteArrayToStr(objEmail.Email_Content_Byte)
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Sent")).Equals(DBNull.Value)) Then
          objEmail.Email_Sent = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Sent")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        

      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmailHistory"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmail

  End Function


#End Region
End Class
