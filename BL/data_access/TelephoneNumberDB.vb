Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class TelephoneNumberDB
#Region "Private Functions"

  Private Shared Function GetTelephoneNumberTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Ext_No"
        Return "a.Ext_No"
      Case "Ext_No DESC"
        Return "a.Ext_No Desc"
      Case "DID_No"
        Return "a.DID_No"
      Case "DID_No DESC"
        Return "a.DID_No Desc" 
      Case "Status_Desc"
        Return "b.Description"
      Case "Status_Desc DESC"
        Return "b.Description Desc" 
      Case "Emp_ID"
        Return "EH.Emp_ID"
      Case "Emp_ID DESC"
        Return "EH.Emp_ID Desc" 
      Case "Emp_Name"
        Return "EH.Emp_Name"
      Case "Emp_Name DESC"
        Return "EH.Emp_Name Desc" 
      Case "Floor"
        Return "EH.Location"
      Case "Floor DESC"
        Return "EH.Location Desc" 
      Case "OrgStruct_Desc"
        Return "OSH.OrgStruct_Description"
      Case "OrgStruct_Desc DESC"
        Return "OSH.OrgStruct_Description Desc" 
      Case "Dept_Desc"
        Return "OSD.Dept_Description"
      Case "Dept_Desc DESC"
        Return "OSD.Dept_Description Desc"
      Case Else
        Return "a.Ext_No"
    End Select 
  End Function
#End Region

#Region "Public Functions "

  Public Shared Function GetTelephoneNumber(ByVal rStrCompanyCode As String, _
                                      ByVal rStrCode As String, _
                                      ByRef rObjMessage As MessageObject) As TelephoneNumber

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objTelpNo As TelephoneNumber = Nothing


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
      strSQL = strSQL & "Select A.*,B.Description AS Status_Description, "
      strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
      strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name "
      strSQL = strSQL & "From   TelephoneNumber_Head as a "
      strSQL = strSQL & "Left  JOIN SYS_TelephoneNumberHeadStatus B ON A.status = B.code And B.Company_Code = a.Company_Code and B.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Ext_No       = @Ext_No)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Ext_No", rStrCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      objTelpNo = New TelephoneNumber()
      While sqlReader.Read()

        objTelpNo.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")) 
         
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_No")).Equals(DBNull.Value)) Then
          objTelpNo.Ext_No = sqlReader.GetString(sqlReader.GetOrdinal("Ext_No"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_No")).Equals(DBNull.Value)) Then
          objTelpNo.DID_No = sqlReader.GetString(sqlReader.GetOrdinal("DID_No"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
          objTelpNo.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objTelpNo.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Description")).Equals(DBNull.Value)) Then
          objTelpNo.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Description"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objTelpNo.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name")).Equals(DBNull.Value)) Then
          objTelpNo.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        End If
        If Not (sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objTelpNo.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objTelpNo.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objTelpNo.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        End If
        If Not (sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objTelpNo.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        End If
      End While
      sqlReader.Close() 

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTelephoneNumberHead"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objTelpNo

  End Function

  Public Shared Function GetTelephoneNumbers(ByVal rStrCompanyCode As String, _
                                              ByVal rStrExtNo As String, _
                                              ByVal rStrDIDNo As String, _
                                              ByVal rStrStatus As String, _
                                              ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of TelephoneNumber)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objTelpNo As TelephoneNumber
    Dim LstTelpNo As List(Of TelephoneNumber) = New List(Of TelephoneNumber)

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
      strSQL = strSQL & "Select A.*,B.Description AS Status_Description, "
      strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
      strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name "
      strSQL = strSQL & "From   TelephoneNumber_Head as a "
      strSQL = strSQL & "Left  JOIN SYS_TelephoneNumberHeadStatus B ON A.status = B.code And B.Company_Code = a.Company_Code and B.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code       = @company_code)  "
      strSQL = strSQL & "       and (a.Ext_No         = @Ext_No OR ISNULL(@Ext_No,'') = '' )  "
      strSQL = strSQL & "       and (a.DID_No         = @DID_No OR ISNULL(@DID_No,'') = '' )  "
      strSQL = strSQL & "       and (a.Status         = @Status OR ISNULL(@Status,'') = '' )  "
      strSQL = strSQL & "Order  By " & TelephoneNumberDB.GetTelephoneNumberTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Ext_No", IIf(rStrExtNo = Nothing, "", rStrExtNo))
      sqlCmd.Parameters.AddWithValue("@DID_No", IIf(rStrDIDNo = Nothing, "", rStrDIDNo))
      sqlCmd.Parameters.AddWithValue("@Status", IIf(rStrStatus = Nothing, "", rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objTelpNo = New TelephoneNumber()
        objTelpNo.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_No")).Equals(DBNull.Value)) Then
          objTelpNo.Ext_No = sqlReader.GetString(sqlReader.GetOrdinal("Ext_No"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_No")).Equals(DBNull.Value)) Then
          objTelpNo.DID_No = sqlReader.GetString(sqlReader.GetOrdinal("DID_No"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
          objTelpNo.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objTelpNo.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Description")).Equals(DBNull.Value)) Then
          objTelpNo.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Description"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objTelpNo.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name")).Equals(DBNull.Value)) Then
          objTelpNo.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        End If
        If Not (sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objTelpNo.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objTelpNo.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        End If
        If Not (sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objTelpNo.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        End If
        If Not (sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objTelpNo.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        End If

        LstTelpNo.Add(objTelpNo)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTelephoneNumberList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return LstTelpNo

  End Function

  Public Shared Function GetTelephoneNumberList(ByVal rStrCompanyCode As String, _
                                              ByVal rStrExtNo As String, _
                                              ByVal rStrDIDNo As String, _
                                              ByVal rStrStatus As String, _
                                              ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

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

      strSQL = <String>
                Select Ext_No
		                ,DID_No
		                ,b.Description Status_Desc
		                ,ISNULL(EH.Emp_ID,'') Emp_ID
		                ,ISNULL(Emp_Name,'') Emp_Name 
		                ,ISNULL(EH.Location,'')  Floor
		                ,ISNULL(OSH.OrgStruct_Description,'')  OrgStruct_Desc 
		                ,ISNULL(OSD.Dept_Description,'') Dept_Desc 
                    ,ISNULL(e.User_Name,'') as Created_By_Name 
                    ,ISNULL(f.User_Name,'') as LastUpdated_By_Name
                FROM TelephoneNumber_Head a
	                LEFT JOIN Employee_Head EH ON a.Ext_No = EH.Ext_Number AND a.Company_Code  = EH.Company_Code AND EH.Status = 'A' 
	                LEFT JOIN SYS_TelephoneNumberHeadStatus b ON  b.Code = a.Status  AND b.Company_Code  = a.Company_Code and b.Culture_Code = @culture_code 
	                LEFT JOIN OrgStruct_Head OSH ON OSH.OrgStruct_Code = EH.OrgStruct_Code AND  OSH.Company_Code = EH.Company_Code  
	                LEFT JOIN OrgStruct_Dept OSD ON OSD.OrgStruct_Code = EH.OrgStruct_Code AND OSD.Dept_Code =EH.Dept_Code  AND  OSD.Company_Code = EH.Company_Code 
                  Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code 
                  Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code 
                Where  (a.Company_Code       = @company_code)   
                              and (a.Ext_No         LIKE @Ext_No OR ISNULL(@Ext_No,'') = '' )   
                              and (a.DID_No         LIKE @DID_No OR ISNULL(@DID_No,'') = '' )  
                              and (a.Status         = @Status OR ISNULL(@Status,'') = '' ) 
      </String>.Value()

      strSQL = strSQL & " Order  By " & TelephoneNumberDB.GetTelephoneNumberTableSortBy(rStrSort) & " "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Ext_No", IIf(rStrExtNo = Nothing, "", "%" & rStrExtNo & "%"))
      sqlCmd.Parameters.AddWithValue("@DID_No", IIf(rStrDIDNo = Nothing, "", "%" & rStrDIDNo & "%"))
      sqlCmd.Parameters.AddWithValue("@Status", IIf(rStrStatus = Nothing, "", rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)


    Catch ex As SqlException
      rObjMessage.MsgCode = "GetTelephoneNumberList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Sub InsertUpdateTelephoneNumber(ByVal rObjTelephoneNumber As TelephoneNumber, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim strDIDNo As String = ""
    Dim objOldTelNum As TelephoneNumber = Nothing

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If (rObjTelephoneNumber.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into TelephoneNumber_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Ext_No, "
        strSQL = strSQL & "  DID_No, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  Status, " 
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( " 
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @Ext_No, "
        strSQL = strSQL & "  @DID_No, " 
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From   TelephoneNumber_Head "
        strSQL = strSQL & "    Where  Company_Code = @company_code), " 
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        strDIDNo = rObjTelephoneNumber.DID_No
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        objOldTelNum = GetTelephoneNumber(rObjTelephoneNumber.Company_Code, rObjTelephoneNumber.Ext_No, rObjMessage)
        strDIDNo = objOldTelNum.DID_No
        strSQL = ""
        strSQL = strSQL & "Update TelephoneNumber_Head "
        strSQL = strSQL & "Set    DID_No               = @New_DID_No, "
        strSQL = strSQL & "       status               = @status, "
        strSQL = strSQL & "       LastUpdated_By       = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date     = getdate() "
        strSQL = strSQL & "Where  Company_Code         = @company_code and "
                strSQL = strSQL & "       Ext_No               = @Ext_No "

                strSQL = strSQL & ";Update Employee_Head Set DID_Number=@New_DID_No, "
        strSQL = strSQL & "        LastUpdated_By       = @lastupdated_by, "
        strSQL = strSQL & "        LastUpdated_Date     = getdate() "
        strSQL = strSQL & "Where   Ext_Number           = @Ext_No And "
        strSQL = strSQL & "        DID_Number           = @DID_No "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjTelephoneNumber.Company_Code)
      sqlCmd.Parameters.AddWithValue("@Ext_No", rObjTelephoneNumber.Ext_No)
      sqlCmd.Parameters.AddWithValue("@DID_No", strDIDNo)
      If rObjTelephoneNumber.Action = "UPDATE" Then sqlCmd.Parameters.AddWithValue("@New_DID_No", rObjTelephoneNumber.DID_No)
      sqlCmd.Parameters.AddWithValue("@status", rObjTelephoneNumber.Status) 
      sqlCmd.Parameters.AddWithValue("@created_by", rObjTelephoneNumber.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjTelephoneNumber.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordTelephoneNumber"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingTelephoneNumber"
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


  Public Shared Sub UpdateTelephoneNumberStatus(ByVal rObjTelephoneNumber As TelephoneNumber, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master Item record.                              ---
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
      strSQL = strSQL & "Update TelephoneNumber_Head "
      strSQL = strSQL & "Set      "
      strSQL = strSQL & "       status               = @status, "
      strSQL = strSQL & "       LastUpdated_By       = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date     = getdate() "
      strSQL = strSQL & "Where  Company_Code         = @company_code and "
      strSQL = strSQL & "       Ext_No               = @Ext_No "

      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjTelephoneNumber.Company_Code)
      sqlCmd.Parameters.AddWithValue("@Ext_No", rObjTelephoneNumber.Ext_No)
      sqlCmd.Parameters.AddWithValue("@status", rObjTelephoneNumber.Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjTelephoneNumber.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingTelephoneNumber"
      rObjMessage.MsgType = "E"

      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub


  Public Shared Sub DeleteTelephoneNumber(ByVal rObjTelephoneNumber As TelephoneNumber, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes Item record.                                           ---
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
      strSQL = strSQL & " Delete From TelephoneNumber_Head "
      strSQL = strSQL & " Where Company_Code  = @company_code and "
      strSQL = strSQL & "       Ext_No        = @Ext_No "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjTelephoneNumber.Company_Code)
      sqlCmd.Parameters.AddWithValue("@Ext_No", rObjTelephoneNumber.Ext_No)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeleteItemTelephoneNumberHead"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function GetExtNoList(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrStatusCode As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                      ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL


      '------------------------------------------------------------------------------------------------

      If rStrStatusCode = GeneralManager.GetStatusActive Then
        strSQL = ""
        strSQL = strSQL & "Select A.Ext_No "
        strSQL = strSQL & "From   TelephoneNumber_Head as a "
        strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
        strSQL = strSQL & "       (a.Status <> @disposed_status) "
        strSQL = strSQL & "       and Ext_No not in ( "
        strSQL = strSQL & "         select ext_number "
        strSQL = strSQL & "         from Employee_Head "
        strSQL = strSQL & "         where status = @activeStat "
        strSQL = strSQL & "         and Emp_ID not in (select Emp_ID from ExitClearance_Head where status = @activeStat) "
        strSQL = strSQL & "         ) "
        If rStrEmployeeID IsNot Nothing Then
          strSQL = strSQL & "UNION "
          strSQL = strSQL & "Select A.Ext_No "
          strSQL = strSQL & "From   TelephoneNumber_Head as a "
          strSQL = strSQL & "Where  a.Company_Code         =  @company_code and "
          strSQL = strSQL & "       a.Ext_No               in (select Ext_Number from Employee_Head where Emp_ID = @emp_id)  "
        End If

      Else
        strSQL = ""
        strSQL = strSQL & "Select A.Ext_No "
        strSQL = strSQL & "From   TelephoneNumber_Head As a "
        strSQL = strSQL & "Where  (a.Company_Code = @company_code) And "
        ' If rStrStatusCode = "" Then
        strSQL = strSQL & "       (a.Status <> @disposed_status) "
      End If
      'strSQL = ""
      'strSQL = strSQL & "Select A.Ext_No "
      'strSQL = strSQL & "From   TelephoneNumber_Head As a "
      'strSQL = strSQL & "Where  (a.Company_Code = @company_code) And "
      '' If rStrStatusCode = "" Then
      'strSQL = strSQL & "       (a.Status <> @disposed_status) "
      'Else
      '  strSQL = strSQL & "       (a.Status       = @Status)  "
      'End If
      'strSQL = strSQL & "       (a.Status       = @Status)  "

      'If rStrEmployeeID IsNot Nothing Then
      '  strSQL = strSQL & "UNION "
      '  strSQL = strSQL & "Select A.Ext_Number "
      '  strSQL = strSQL & "From   Employee_Head As a "
      '  strSQL = strSQL & "Where  (a.Company_Code         =  @company_code) And "
      '  strSQL = strSQL & "       (a.emp_id               =  @emp_id) And   "
      '  strSQL = strSQL & "       (ISNULL(A.Ext_Number,'')<> '')     "

      '  strSQL = strSQL & "UNION "
      '  strSQL = strSQL & "Select A.Ext_Number "
      '  strSQL = strSQL & "From   Employee_TransferHistory as a "
      '  strSQL = strSQL & "Where  (a.Company_Code         =  @company_code) and "
      '  strSQL = strSQL & "       (a.emp_id               =  @emp_id) and   "
      '  strSQL = strSQL & "       (ISNULL(A.Ext_Number,'')<> '')   AND a.Status=@pendingStat  "
      'End If

      'strSQL = strSQL & "UNION "
      'strSQL = strSQL & "Select A.Ext_Number "
      'strSQL = strSQL & "From   Employee_Head as a "
      'strSQL = strSQL & "Where  (a.Company_Code                   =  @company_code) and "
      'strSQL = strSQL & "       (ISNULL(a.PhysicalLast_Date, '')  <>  '') and   "
      'strSQL = strSQL & "       (ISNULL(A.Ext_Number,'')<> '')   AND a.Status=@activeStat  "
      'strSQL = strSQL & "             AND A.Ext_Number not in ("
      'strSQL = strSQL & "                    Select A.Ext_Number"
      'strSQL = strSQL & "       			  From   Employee_Head as a "
      'strSQL = strSQL & "       			  Where  (a.Company_Code                   =  @company_code) and "
      'strSQL = strSQL & "       					 (ISNULL(a.PhysicalLast_Date, '')  =  '') and   "
      'strSQL = strSQL & "       					 (ISNULL(A.Ext_Number,'')<> '')   AND a.Status=@activeStat"
      'strSQL = strSQL & "      )"

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", rStrStatusCode)
      sqlCmd.Parameters.AddWithValue("@inactiveStat", GeneralManager.GetStatusInactive)
      sqlCmd.Parameters.AddWithValue("@disposed_status", GeneralManager.GetTelephoneExtensionStatusDisposed)
      sqlCmd.Parameters.AddWithValue("@activeStat", GeneralManager.GetStatusActive)
      If rStrEmployeeID IsNot Nothing Then sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
      If rStrEmployeeID IsNot Nothing Then sqlCmd.Parameters.AddWithValue("@pendingStat", GeneralManager.GetStatusPending)

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingExtNoList"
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


End Class
