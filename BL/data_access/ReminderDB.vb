Imports System.Data.SqlClient

Public Class ReminderDB

    Public Shared Function GetOutstandingRequests(ByRef rObjMessage As MessageObject) As Dictionary(Of String, Dictionary(Of String, String))

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds outstanding Item, System Request and Handover records.     ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim dctResult As New Dictionary(Of String, Dictionary(Of String, String))
        Dim dctRequest As New Dictionary(Of String, String)
        Dim strSQL As String = ""
        Dim strKey As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = 0
            '--------------------------------------------------------------------------------------
            strSQL =
              <string>
          ---Item Request
          SELECT a.Request_SysNo,a.Request_Status  
          FROM Request_Item_Head as a 
	          LEFT JOIN Reminder_Log as b ON a.Request_SysNo=b.Record_ID  
          WHERE 
            DATEDIFF(DAY,a.LastUpdated_Date,GETDATE()) >= @reminder_days 
	          AND a.Request_Status IN (@pending_HOD, @pending_TopMgmt,@pending_CorpSec) 
	          AND a.Status = @status
	          AND (b.Last_Reminder IS NULL OR (DATEDIFF(DAY,b.Last_Reminder,GetDate()) >= @reminder_days))
              AND (b.ExpireDate IS NULL OR b.ExpireDate >= CAST(GETDATE() AS DATE))
          ORDER BY a.Request_SysNo 	
          
          ---Item Provider Review
          ;SELECT DISTINCT a.Request_SysNo,
                  ISNULL(STUFF((SELECT ',' + Provider_Code as [text()] 
                         FROM Request_Item_Remark rm 
                         WHERE a.Request_SysNo = rm.Request_SysNo AND rm.Reviewed_Status=@pending_item 
                         FOR XML PATH('')),1,1,''),'') as Provider_Code 
          FROM Request_Item_Head as a 
            LEFT JOIN Request_Item_Remark as b ON a.Request_SysNo=b.Request_SysNo 
            LEFT JOIN Reminder_Log as c        ON a.Request_SysNo=c.Record_ID  
          WHERE 
            DATEDIFF(DAY,a.LastUpdated_Date,GETDATE()) >= @reminder_days 
            AND a.Request_Status = @pending_itemprovider_review
            AND a.Status = @status
	          AND (c.Last_Reminder IS NULL OR (DATEDIFF(DAY,c.Last_Reminder,GetDate()) >= @reminder_days))
          ORDER BY a.Request_SysNo 
	          
          ---System Request
          ;SELECT a.Request_ID,a.Request_Status  
          FROM Request_Head as a 
            LEFT JOIN Reminder_Log as b ON a.Request_ID=b.Record_ID  
          WHERE 
            DATEDIFF(DAY,a.LastUpdated_Date,GETDATE()) >= @reminder_days 
            AND a.Request_Status IN (@pending_HOD, @pending_AppOwner, @pending_AccountApproval) 
            AND a.Status = @status
            AND (b.Last_Reminder IS NULL OR (DATEDIFF(DAY,b.Last_Reminder,GetDate()) >= @reminder_days))
            AND (b.ExpireDate IS NULL OR b.ExpireDate >= CAST(GETDATE() AS DATE))
          ORDER BY a.Request_ID 
        
         ---Bank Account Confirmation
          ;SELECT a.Emp_ID as Request_ID,a.BankAccount_Status as Request_Status 
		  from 
			employee_Head a
			inner join Employee_Email e on a.Emp_ID = e.Emp_ID and e.[Primary] = 'Y'
		  	LEFT JOIN Reminder_Log as b ON a.Emp_ID=b.Record_ID and b.Reminder_Type = 'BANKACCOUNT'  
		      where a.BankAccount_Status = 'P'
		      and DATEDIFF(DAY,a.Joined_Date,GetDate()) >= 0
		      and not isnull(a.AD_Acct,'') = ''
		      and not isnull(a.BankAccount_No,'') = ''
		      AND (b.ExpireDate IS NULL OR b.ExpireDate >= CAST(GETDATE() AS DATE))
		      AND a.Status not in ('I')
          
         ---Handover
         ;SELECT DISTINCT a.Handover_SysNo,b.HandoverItemDetail_Status,a.LastUpdated_Date  
          FROM Handover_Item_Head as a 
            LEFT JOIN Handover_Item_Detail as b ON a.Handover_SysNo = b.Handover_SysNo 
            LEFT JOIN Reminder_Log as c         ON a.Handover_SysNo=c.Record_ID
          WHERE 
            DATEDIFF(DAY,a.LastUpdated_Date,GETDATE()) >= @reminder_days
            AND a.Status = @status 
            AND b.HandoverItemDetail_Status = @pending_collection
            AND (c.Last_Reminder IS NULL OR (DATEDIFF(DAY,c.Last_Reminder,GetDate()) >= @reminder_days))
          ORDER BY a.Handover_SysNo 	          
        </string>.Value
            '--------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@pending_HOD", GeneralManager.GetRequestStatusPendingHODApproval)
            sqlCmd.Parameters.AddWithValue("@pending_TopMgmt", GeneralManager.GetRequestStatusPendingTopManagementApproval)
            sqlCmd.Parameters.AddWithValue("@pending_CorpSec", GeneralManager.GetRequestStatusPendingCorpSecApproval)
            sqlCmd.Parameters.AddWithValue("@pending_item", GeneralManager.GetItemProviderReviewStatusPending)
            sqlCmd.Parameters.AddWithValue("@pending_itemprovider_review", GeneralManager.GetRequestStatusPendingItemProviderReview)
            sqlCmd.Parameters.AddWithValue("@pending_AppOwner", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
            sqlCmd.Parameters.AddWithValue("@pending_AccountApproval", GeneralManager.GetRequestStatusPendingAccountApproval)
            sqlCmd.Parameters.AddWithValue("@pending_collection", GeneralManager.GetHandoverItemDetailStatusPendingCollection)
            sqlCmd.Parameters.AddWithValue("@reminder_days", GeneralManager.GetReminderDays)

            sqlReader = sqlCmd.ExecuteReader()
            While (sqlReader.Read())
                strKey = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                If Not dctRequest.ContainsKey(strKey) Then dctRequest.Add(strKey, sqlReader.GetString(sqlReader.GetOrdinal("Request_Status")))
            End While
            dctResult.Add("ITEM", dctRequest)

            dctRequest = New Dictionary(Of String, String)
            sqlReader.NextResult()
            While (sqlReader.Read())
                strKey = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                If Not dctRequest.ContainsKey(strKey) Then dctRequest.Add(strKey, sqlReader.GetString(sqlReader.GetOrdinal("Provider_Code")))
            End While
            dctResult.Add("ITEMPROVIDER", dctRequest)

            dctRequest = New Dictionary(Of String, String)
            sqlReader.NextResult()
            While (sqlReader.Read())
                strKey = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
                If Not dctRequest.ContainsKey(strKey) Then dctRequest.Add(strKey, sqlReader.GetString(sqlReader.GetOrdinal("Request_Status")))
            End While
            dctResult.Add("SYSTEM", dctRequest)

            dctRequest = New Dictionary(Of String, String)
            sqlReader.NextResult()
            While (sqlReader.Read())
                strKey = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
                If Not dctRequest.ContainsKey(strKey) Then dctRequest.Add(strKey, sqlReader.GetString(sqlReader.GetOrdinal("Request_Status")))
            End While
            dctResult.Add("BANKACCOUNT", dctRequest)

            dctRequest = New Dictionary(Of String, String)
            sqlReader.NextResult()
            While (sqlReader.Read())
                strKey = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                If Not dctRequest.ContainsKey(strKey) Then dctRequest.Add(strKey, sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status")))
            End While
            dctResult.Add("HANDOVER", dctRequest)

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOutstandingRequest"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try
        Return dctResult
    End Function

    Public Shared Sub InsertUpdateReminderLog(ByVal rStrRecordID As String, ByVal rStrReminderType As String, ByVal rStrRemark As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates reminder log record.                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            'sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            '------------------------------------------------------------------------------------------------
            strSQL =
              <string>

                  IF NOT EXISTS(SELECT * FROM Reminder_Log WHERE Reminder_Type = @reminder_type AND Record_ID = @record_id)
                    BEGIN
                        INSERT INTO Reminder_Log (Reminder_Type, Record_ID, Last_Reminder, ExpireDate, Remark)
                        VALUES (@reminder_type, @record_id, GETDATE(), DATEADD(DAY, 10, CAST(GETDATE() AS DATE)), @Remark)
                    END
                    ELSE
                    BEGIN
                        UPDATE Reminder_Log 
                        SET Last_Reminder = GETDATE(),
                            Remark = @Remark
                        WHERE Reminder_Type = @reminder_type 
                          AND Record_ID = @record_id
                    END

              </string>.Value

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@reminder_type", rStrReminderType)
            sqlCmd.Parameters.AddWithValue("@record_id", rStrRecordID)
            sqlCmd.Parameters.AddWithValue("@Remark", rStrRemark)
            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordReminderLog"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingReminderLog"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function BankAccountReminderLog_getRecord_ID(ByVal rStrRecordID As String, ByVal rStrReminderType As String, ByRef isReminder As Boolean, ByRef rObjMessage As MessageObject) As String


        Dim strSQL As String = ""
        Dim rtn As String = ""
        Dim currentDate As Date = Date.Today

        Using conSQL As New SqlConnection(GeneralManager.GetConnectionString)
            Try
                conSQL.Open()

                Using sqlCmd As New SqlCommand()
                    sqlCmd.Connection = conSQL

                    strSQL =
                  <string>
                    SELECT * FROM Reminder_Log WHERE Record_ID = @record_id AND Reminder_Type = @reminder_type
                   </string>.Value

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@reminder_type", rStrReminderType)
                    sqlCmd.Parameters.AddWithValue("@record_id", rStrRecordID)

                    Using sqlAdapter As New SqlDataAdapter(sqlCmd)

                        Dim dataTable As New DataTable()
                        sqlAdapter.Fill(dataTable)

                        If dataTable.Rows.Count > 0 Then

                            rtn = (From row In dataTable.AsEnumerable()
                                   Where (Not row.Field(Of DateTime?)("Last_Reminder").HasValue OrElse
                                      (currentDate - row.Field(Of DateTime?)("Last_Reminder").Value.Date).Days >= 3) AndAlso
                                      row.Field(Of DateTime?)("ExpireDate").HasValue AndAlso
                                      row.Field(Of DateTime?)("ExpireDate").Value.Date >= currentDate
                                   Select row.Field(Of String)("Remark")).FirstOrDefault()

                        Else
                            isReminder = False ' 1st sending
                            rtn = "BAC-0"
                        End If

                    End Using
                End Using

            Catch ex As SqlException
                rObjMessage.MsgNumber = ex.Number
                Return ""
            End Try
        End Using

        Return rtn

    End Function

    Public Shared Sub DeleteReminderLog(ByVal rStrRecordID As String, ByVal rStrReminderType As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates reminder log record.                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            'sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            '------------------------------------------------------------------------------------------------
            strSQL =
              <string>
     
          DELETE Reminder_Log WHERE Reminder_Type=@reminder_type AND Record_ID=@record_id 
        </string>.Value

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@reminder_type", rStrReminderType)
            sqlCmd.Parameters.AddWithValue("@record_id", rStrRecordID)
            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException

            rObjMessage.MsgCode = "DeletingReminderLog"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function BankAccountReminderLog_getRecord_Remark(ByVal rStrRecordID As String, ByVal rStrReminderType As String, ByRef rStrRemark As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates reminder log record.                             ---
        '-----------------------------------------------------------------------------------------


        Dim strSQL As String = ""
        Dim rtn = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try
                conSQL.Open()

                Using sqlCmd2 = New SqlCommand()
                    sqlCmd2.Connection = conSQL

                    strSQL =
                      <string>
                       SELECT Record_ID 
                            FROM 
                                Reminder_Log
                            WHERE 
                       Record_ID = @record_id
                       and Reminder_Type = @reminder_type
                       and Remark = @Remark
                       </string>.Value

                    sqlCmd2.CommandText = strSQL
                    sqlCmd2.Parameters.Clear()
                    sqlCmd2.Parameters.AddWithValue("@reminder_type", rStrReminderType)
                    sqlCmd2.Parameters.AddWithValue("@record_id", rStrRecordID)
                    sqlCmd2.Parameters.AddWithValue("@Remark", rStrRemark)
                    rtn = System.Convert.ToString(sqlCmd2.ExecuteScalar())

                End Using

            Catch ex As SqlException
                rObjMessage.MsgNumber = ex.Number
                Return ""
            End Try
        End Using

        Return rtn



    End Function

    Public Shared Sub DeleteReminderLog_BankAccount(ByVal rStrRecordID As String, ByVal rStrReminderType As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates reminder log record.                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            'sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            '------------------------------------------------------------------------------------------------

            strSQL = ""
            strSQL = strSQL & "DELETE Reminder_Log WHERE Reminder_Type=@reminder_type  "
            strSQL = strSQL & " and (Record_ID like '%' + @record_id  + '%')"


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@reminder_type", rStrReminderType)
            sqlCmd.Parameters.AddWithValue("@record_id", rStrRecordID)
            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException

            rObjMessage.MsgCode = "DeletingReminderLog"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub
End Class
