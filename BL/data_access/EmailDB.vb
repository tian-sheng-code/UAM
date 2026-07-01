Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data
Imports System.Net.Mail
Imports System.Web
Imports System.Xml


Public Class EmailDB


#Region "Private Functions"

#End Region


#Region "Email Log"

    Public Shared Sub InsertEmailLog(ByVal rObjArrEmail As Object,
                             rObjMailMessage As System.Net.Mail.MailMessage, ByRef rObjMessage As MessageObject, Optional isSent As Boolean = False)

        Dim strSQL As String = ""
        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""
        Dim strAutoEmailLogID As String = ""

        Using conSQL As New SqlConnection(GeneralManager.GetConnectionString())
            conSQL.Open()

            Using trnSQL As SqlTransaction = conSQL.BeginTransaction(IsolationLevel.ReadCommitted)
                Using sqlCmd As New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = 60
                    sqlCmd.Transaction = trnSQL

                    Try
                        strSQL = "UPDATE SYS_AutoNumberEmailLog SET LastReadyNumber = LastReadyNumber + 1 WHERE Company_Code = @Company_Code"
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
                        sqlCmd.ExecuteNonQuery()

                        strSQL = "SELECT Prefix, LastReadyNumber, Suffix, Format FROM SYS_AutoNumberEmailLog WHERE Company_Code = @Company_Code"
                        sqlCmd.CommandText = strSQL
                        Using sqlReaderLocked As SqlDataReader = sqlCmd.ExecuteReader()
                            If sqlReaderLocked.Read() Then
                                If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Prefix")) Then
                                    strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
                                End If
                                lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
                                If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Suffix")) Then
                                    strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
                                End If
                                If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Format")) Then
                                    strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
                                End If
                            End If
                        End Using

                        strAutoEmailLogID = strPrefix & Format(lngLastReadyNumber, strFormat) & strSuffix


                        strSQL = "INSERT INTO Email_Log (Company_Code, Email_LogSysNo, Trans_Type, Trans_SysNo, Email_From, Email_Recipient, Email_CC, Email_Subject, Email_Message, Email_Content, Email_Attachment, Email_Sent, Email_Created) " &
                             "VALUES (@company_code, @email_logsysno, @trans_type, @trans_sysno, @email_from, @email_recipient, @email_cc, @email_subject, @email_message, @email_content, @email_attachment, @sent_time, @created_time)"

                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
                        sqlCmd.Parameters.AddWithValue("@email_logsysno", strAutoEmailLogID)
                        sqlCmd.Parameters.AddWithValue("@trans_type", If(rObjArrEmail(6), ""))
                        sqlCmd.Parameters.AddWithValue("@trans_sysno", If(rObjArrEmail(7), ""))
                        sqlCmd.Parameters.AddWithValue("@email_from", If(rObjArrEmail(0), ""))
                        sqlCmd.Parameters.AddWithValue("@email_recipient", If(rObjArrEmail(1), ""))
                        sqlCmd.Parameters.AddWithValue("@email_cc", If(rObjArrEmail(3), ""))
                        sqlCmd.Parameters.AddWithValue("@email_subject", If(rObjArrEmail(4), ""))
                        sqlCmd.Parameters.AddWithValue("@email_message", If(rObjArrEmail(5), ""))
                        sqlCmd.Parameters.AddWithValue("@email_content", StrToByteArray(MailMessageExtensions.ToEml(rObjMailMessage)))
                        sqlCmd.Parameters.AddWithValue("@email_attachment", If(IIf(rObjArrEmail(10) <> "", rObjArrEmail(9), ""), ""))

                        sqlCmd.Parameters.AddWithValue("@sent_time", If(isSent, DateTime.Now, DBNull.Value))
                        sqlCmd.Parameters.AddWithValue("@created_time", DateTime.Now)

                        sqlCmd.ExecuteNonQuery()

                        trnSQL.Commit()

                    Catch ex As SqlException
                        trnSQL.Rollback()

                        Dim errorMessage As String = "Error occurred while executing SQL in InsertEmailLog:" & vbCrLf & ex.ToString()

                        If sqlCmd.CommandText IsNot Nothing Then
                            errorMessage = $"SQL Statement: {sqlCmd.CommandText}" & vbCrLf & vbCrLf & ex.ToString()
                        End If


                        ' Handle specific SQL error codes if needed
                        If (ex.Number = 2627 Or ex.Number = 2601) Then
                            rObjMessage.MsgCode = "DuplicationRecordEmailLog"
                            rObjMessage.MsgType = "W"
                        Else
                            rObjMessage.MsgCode = "InsertingEmailLog"
                            rObjMessage.MsgType = "E"
                        End If

                        rObjMessage.MsgNumber = ex.Number
                    Catch ex As Exception
                        rObjMessage.MsgCode = "GeneralInsertingEmailLog"
                        rObjMessage.MsgType = "E"

                        GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup,
                                     "InsertEmailLog General Error: " + If(rObjArrEmail(4), ""),
                                     $"{ex.ToString()}")

                    Finally

                    End Try
                End Using
            End Using
        End Using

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

    Public Shared Sub UpdateEmailLog(ByVal rstrAutoEmailLogID As String, ByRef rObjMessage As MessageObject, Optional retry_attempt As Integer = 0)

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
            strSQL = strSQL & "   And  Email_LogSysNo     = @email_logsysno "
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
            rObjMessage.MsgBody = ex.ToString

        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

        If Not (String.IsNullOrEmpty(rObjMessage.MsgCode)) Then

            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "UpdatingEmailLogSentDate:" + rstrAutoEmailLogID, rObjMessage.MsgBody)

            retry_attempt += 1
            If (isRetry_eligible(rObjMessage.MsgNumber, retry_attempt)) Then
                rObjMessage = New MessageObject
                System.Threading.Thread.Sleep((GeneralManager.GetSQLLockingTimeoutSecondConfig() * 1000))
                'wait(GeneralManager.GetSQLLockingTimeoutSecondConfig())
                UpdateEmailLog(rstrAutoEmailLogID, rObjMessage, retry_attempt)
            End If
        End If

    End Sub


    Public Shared Sub wait(ByVal second As Integer)
        Dim t = Task.Run(Async Function()
                             Await Task.Delay(second * 1000)
                         End Function)
    End Sub
    Public Shared Function isRetry_eligible(ex_num As Long, retry_attempt As Integer) As Boolean

        If Not (retry_attempt >= 3) Then

            Select Case ex_num
                Case 1205, -2, 3989, 3965, 3919, 3903

                    ' 1205 = Deadlock
                    ' -2 = TimeOut
                    ' 3989 = New request Is Not allowed to start because it should come with valid transaction descriptor
                    ' 3965 = The PROMOTE TRANSACTION request failed because there Is no local transaction active.
                    ' 3919 Cannot enlist in the transaction because the transaction has already been committed Or rolled back
                    ' The ROLLBACK TRANSACTION request has no corresponding BEGIN TRANSACTION.
                    Return True
                Case Else

            End Select

        End If

        Return False

    End Function


    Public Shared Sub UpdateEmailLog(ByVal rstrAutoEmailLogID As String, rObjMailMessage As System.Net.Mail.MailMessage, ByVal rObjArrEmail As Object, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & "Set    Email_Sent          = getdate(), "
            strSQL = strSQL & "  Email_Recipient = @email_recipient, "
            strSQL = strSQL & "  Email_CC=@email_cc, "
            strSQL = strSQL & "  Email_Subject=@email_subject, "
            strSQL = strSQL & "  Email_Message=@email_message, "
            strSQL = strSQL & "  Email_Content=@email_content, "
            strSQL = strSQL & "  Email_Attachment=@email_attachment "
            strSQL = strSQL & "Where  Company_Code        = @company_code "
            strSQL = strSQL & "   And  Email_LogSysNo     = @email_logsysno "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@email_logsysno", rstrAutoEmailLogID)
            sqlCmd.Parameters.AddWithValue("@email_recipient", If(rObjArrEmail(1), ""))
            sqlCmd.Parameters.AddWithValue("@email_cc", If(rObjArrEmail(3), ""))
            sqlCmd.Parameters.AddWithValue("@email_subject", If(rObjArrEmail(4), ""))
            sqlCmd.Parameters.AddWithValue("@email_message", If(rObjArrEmail(5), ""))
            sqlCmd.Parameters.AddWithValue("@email_content", StrToByteArray(MailMessageExtensions.ToEml(rObjMailMessage)))
            sqlCmd.Parameters.AddWithValue("@email_attachment", If(IIf(rObjArrEmail(10) <> "", rObjArrEmail(9), ""), ""))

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

    Public Shared Function GetEmailHistoryList(ByVal rStrCompanyCode As String, ByVal rStrTransType As String,
                             ByVal rStrTransNo As String, ByVal rStrEmailSubject As String,
                               ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                               ByVal rBlnUnsent As Boolean,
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
         select x.Company_Code, x.Email_LogSysNo, x.Email_Subject, x.Email_Created, x.Email_Sent, /*x.Email_Content,*/ a.Description as Trans_Type, x.Trans_SysNo
          from Email_Log x WITH (NOLOCK) 
            LEFT JOIN SYS_TransType a ON  x.Company_Code = a.Company_Code and x.Trans_Type = a.Code and a.Culture_Code = @culture_code 
            WHERE 
                x.Company_Code = @company_code
            and (a.Description like '%' + isnull(@trans_type,'') + '%')
            and (x.Trans_SysNo like '%' + isnull(@trans_sysno,'') + '%')
            and (x.Email_Subject like '%' + isnull(@email_subject,'') + '%')
            and (cast(CONVERT(varchar(10),x.Email_Created,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))
            and (@unsent = 0 OR x.Email_Sent IS NULL)
            order by 

        </string>.Value() & rStrSort
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@trans_type", IIf(rStrTransType = "", DBNull.Value, rStrTransType))
            sqlCmd.Parameters.AddWithValue("@trans_sysno", IIf(rStrTransNo = "", DBNull.Value, rStrTransNo))
            sqlCmd.Parameters.AddWithValue("@email_subject", IIf(rStrEmailSubject = "", DBNull.Value, rStrEmailSubject))
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
            sqlCmd.Parameters.AddWithValue("@unsent", IIf(rBlnUnsent, 1, 0))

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


    Public Shared Function GetEmailHistoryByEmailLogSysNo(ByVal rStrEmailLogSysNo As String, ByRef rObjMessage As MessageObject) As Email 'ok

        '--------------------------------------------------------------------------------------
        '---  1. This section binds email last history.                                     ---
        '--------------------------------------------------------------------------------------

        Dim objEmail As Email = Nothing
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
            strSQL = "Select Top 1 Email_LogSysNo,Trans_SysNo,Company_Code,Email_Subject,Email_Message, "
            strSQL &= "Email_Recipient, Email_CC, Email_Created, Email_Sent, Email_Attachment "
            strSQL &= "FROM Email_Log WITH (NOLOCK) "
            strSQL &= "WHERE Email_LogSysNo = @email_logsysno "
            strSQL &= "ORDER BY Email_Created DESC "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@email_logsysno", rStrEmailLogSysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objEmail = New Email()
                objEmail.Email_LogSysNo = sqlReader.GetString(sqlReader.GetOrdinal("Email_LogSysNo"))
                objEmail.Trans_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Trans_SysNo"))
                objEmail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmail.Email_Subject = sqlReader.GetString(sqlReader.GetOrdinal("Email_Subject"))
                objEmail.Email_Message = sqlReader.GetString(sqlReader.GetOrdinal("Email_Message"))
                objEmail.Email_Recipient = sqlReader.GetString(sqlReader.GetOrdinal("Email_Recipient"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_CC")).Equals(DBNull.Value)) Then
                    objEmail.Email_CC = sqlReader.GetString(sqlReader.GetOrdinal("Email_CC"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Created")).Equals(DBNull.Value)) Then
                    objEmail.Email_Created = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Created")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Sent")).Equals(DBNull.Value)) Then
                    objEmail.Email_Sent = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Sent")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Attachment")).Equals(DBNull.Value)) Then
                    objEmail.Email_Attachment = sqlReader.GetString(sqlReader.GetOrdinal("Email_Attachment"))
                End If
            End If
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

    Public Shared Function GetEmailHistory(ByVal rStrCompanyCode As String, ByVal rStrEmailLogSysNo As String, ByRef rObjMessage As MessageObject) As Email 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind email history record.                                       ---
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
         SELECT Company_Code, Email_LogSysNo, Email_Created, Email_Sent, Email_Content, Trans_Type, Trans_SysNo
         FROM Email_Log x WITH (NOLOCK) 
            WHERE 
           x.Company_Code = @company_code
            AND (x.Email_LogSysNo = @email_logsysno)
        </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@email_logsysno", rStrEmailLogSysNo)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("EmailManager", "GetEmailHistory", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using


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

    Public Shared Function GetLastEmailHistory(ByVal rStrCompanyCode As String, ByVal rStrTransSysNo As String, ByVal lstRecipient As List(Of String), ByRef rObjMessage As MessageObject) As Email 'ok

        '--------------------------------------------------------------------------------------
        '---  1. This section binds email last history.                                     ---
        '--------------------------------------------------------------------------------------

        Dim objEmail As Email = Nothing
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
            strSQL = "Select Top 1 Email_LogSysNo,Trans_SysNo,Company_Code,Email_Subject,Email_Message, "
            strSQL &= "Email_Recipient, Email_CC, Email_Created, Email_Sent, Email_Attachment "
            strSQL &= "FROM Email_Log "
            strSQL &= "WHERE Company_Code = @company_code "
            strSQL &= "And (Trans_SysNo = @trans_sysno) "
            strSQL &= "And ( "
            strSQL &= String.Join(" Or ", (From str In lstRecipient Select " CHARINDEX(" & "'" & str & "', Email_Recipient) > 0 ").ToList())
            strSQL &= " )"
            strSQL &= "ORDER BY Email_Created DESC "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@trans_sysno", rStrTransSysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objEmail = New Email()
                objEmail.Email_LogSysNo = sqlReader.GetString(sqlReader.GetOrdinal("Email_LogSysNo"))
                objEmail.Trans_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Trans_SysNo"))
                objEmail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmail.Email_Subject = sqlReader.GetString(sqlReader.GetOrdinal("Email_Subject"))
                objEmail.Email_Message = sqlReader.GetString(sqlReader.GetOrdinal("Email_Message"))
                objEmail.Email_Recipient = sqlReader.GetString(sqlReader.GetOrdinal("Email_Recipient"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_CC")).Equals(DBNull.Value)) Then
                    objEmail.Email_CC = sqlReader.GetString(sqlReader.GetOrdinal("Email_CC"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Created")).Equals(DBNull.Value)) Then
                    objEmail.Email_Created = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Created")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Sent")).Equals(DBNull.Value)) Then
                    objEmail.Email_Sent = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Sent")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Attachment")).Equals(DBNull.Value)) Then
                    objEmail.Email_Attachment = sqlReader.GetString(sqlReader.GetOrdinal("Email_Attachment"))
                End If
            End If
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

    Public Shared Function GetLastEmailHistoryByrStrTransSysNo(ByVal rStrCompanyCode As String, ByVal rStrTransSysNo As String, ByRef rObjMessage As MessageObject) As Email 'ok

        '--------------------------------------------------------------------------------------
        '---  1. This section binds email last history.                                     ---
        '--------------------------------------------------------------------------------------

        Dim objEmail As Email = Nothing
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
            strSQL = "SELECT Top 1 Email_LogSysNo,Trans_SysNo,Company_Code,Email_Subject,Email_Message, "
            strSQL &= "Email_Recipient, Email_CC, Email_Created, Email_Sent, Email_Attachment "
            strSQL &= "FROM Email_Log WITH (NOLOCK) "
            strSQL &= "WHERE Company_Code = @company_code "
            strSQL &= "AND (Trans_SysNo = @trans_sysno) "
            strSQL &= "ORDER BY Email_Created DESC "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@trans_sysno", rStrTransSysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objEmail = New Email()
                objEmail.Email_LogSysNo = sqlReader.GetString(sqlReader.GetOrdinal("Email_LogSysNo"))
                objEmail.Trans_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Trans_SysNo"))
                objEmail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmail.Email_Subject = sqlReader.GetString(sqlReader.GetOrdinal("Email_Subject"))
                objEmail.Email_Message = sqlReader.GetString(sqlReader.GetOrdinal("Email_Message"))
                objEmail.Email_Recipient = sqlReader.GetString(sqlReader.GetOrdinal("Email_Recipient"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_CC")).Equals(DBNull.Value)) Then
                    objEmail.Email_CC = sqlReader.GetString(sqlReader.GetOrdinal("Email_CC"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Created")).Equals(DBNull.Value)) Then
                    objEmail.Email_Created = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Created")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Sent")).Equals(DBNull.Value)) Then
                    objEmail.Email_Sent = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Email_Sent")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Attachment")).Equals(DBNull.Value)) Then
                    objEmail.Email_Attachment = sqlReader.GetString(sqlReader.GetOrdinal("Email_Attachment"))
                End If
            End If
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
