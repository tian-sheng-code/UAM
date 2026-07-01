Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class LockerDB

#Region "Private Functions"

  Private Shared Function GetLockerTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Floor"
        Return "a.Floor"
      Case "Floor DESC"
        Return "a.Floor DESC"
      Case "Location"
        Return "a.Location"
      Case "Location DESC"
        Return "a.Location DESC"
      Case "Locker_Code"
        Return "a.Locker_Code"
      Case "Locker_Code DESC"
        Return "a.Locker_Code DESC"
      Case "Status_Desc"
        Return "c.Description"
      Case "Status_Desc DESC"
        Return "c.Description DESC"
      Case "Emp_ID"
        Return "a.Issued_To"
      Case "Emp_ID DESC"
        Return "a.Issued_To DESC"
      Case "Emp_Name"
        Return "b.Emp_Name"
      Case "Emp_Name DESC"
        Return "b.Emp_Name DESC"
      Case Else
        Return "a.Locker_Code"
    End Select

  End Function

#End Region

#Region "Public Functions (Locker Master)"

  Public Shared Function GetLocker(ByVal rStrCompanyCode As String, _
                                        ByVal rStrLockerSysNo As String, _
                                        ByRef rObjMessage As MessageObject) As Locker

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objLocker As Locker = Nothing
    Dim strFloor As String = ""
    Dim strLocation As String = ""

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
      strSQL = strSQL & "Select a.Company_Code, a.Locker_SysNo, a.Floor, a.Location, a.Locker_Code, a.Remark, a.Status, "
      strSQL = strSQL & "       c.Description as Status_Desc, a.Issued_To as Emp_ID, b.Emp_Name,  "
      strSQL = strSQL & "       a.Created_By, d.User_Name as Created_By_Name, a.Creation_Date, a.LastUpdated_By, e.User_Name as LastUpdated_By_Name, a.LastUpdated_Date  "

      strSQL = strSQL & "From   Locker_Head as a "
      strSQL = strSQL & "   Left  Join Employee_Head as b ON a.Issued_To = b.Emp_ID "
      strSQL = strSQL & "   Left  Join SYS_LockerHeadStatus c on c.Code = a.Status and c.Culture_Code = @culture_code "
      strSQL = strSQL & "   Left  Join User_head as d ON a.Created_By = d.User_ID "
      strSQL = strSQL & "   Left  Join User_head as e ON a.LastUpdated_By = e.User_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Locker_SysNo = @locker_sysno)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@locker_sysno", rStrLockerSysNo)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      objLocker = New Locker()
      While sqlReader.Read()

        objLocker.Locker_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Locker_SysNo"))
        objLocker.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objLocker.Floor = sqlReader.GetString(sqlReader.GetOrdinal("Floor"))
        objLocker.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        objLocker.Locker_Code = sqlReader.GetString(sqlReader.GetOrdinal("Locker_Code"))
        objLocker.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objLocker.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        objLocker.Creation_date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then
          objLocker.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then
          objLocker.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        objLocker.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objLocker.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        objLocker.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then
          objLocker.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If
        objLocker.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objLocker.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

      End While
      sqlReader.Close()

      '------------------------------------------------------------------------------------------------


      '------------------------------------------------------------------------------------------------
      'Locker detail
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " Select a.Company_Code, a.Locker_SysNo, a.Floor, a.Location, a.Locker_Code, a.Remark, a.Status, "
      strSQL = strSQL & "       c.Description as Status_Desc, a.Issued_To as Emp_ID, b.Emp_Name,  "
      strSQL = strSQL & "       a.Created_By, d.User_Name as Created_By_Name, a.Creation_Date, a.LastUpdated_By, e.User_Name as LastUpdated_By_Name, a.LastUpdated_Date  "

      strSQL = strSQL & " From   Locker_Head as a "
      strSQL = strSQL & "   Left  Join Employee_Head as b ON a.Issued_To = b.Emp_ID "
      strSQL = strSQL & "   Left  Join SYS_LockerHeadStatus c on c.Code = a.Status and c.Culture_Code = @culture_code "
      strSQL = strSQL & "   Left  Join User_head as d ON a.Created_By = d.User_ID "
      strSQL = strSQL & "   Left  Join User_head as e ON a.LastUpdated_By = e.User_ID "
      strSQL = strSQL & " Where (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Floor = @floor) and  "
      strSQL = strSQL & "       (a.Location = @location)   "

      strSQL = strSQL & " Order By a.Locker_Code"
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@floor", objLocker.Floor)
      sqlCmd.Parameters.AddWithValue("@location", objLocker.Location)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        Dim objLockerDetail As Locker.LockerDetail = New Locker.LockerDetail()

        objLockerDetail.Locker_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Locker_SysNo"))
        objLockerDetail.Floor = sqlReader.GetString(sqlReader.GetOrdinal("Floor"))
        objLockerDetail.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        objLockerDetail.Locker_Code = sqlReader.GetString(sqlReader.GetOrdinal("Locker_Code"))
        objLockerDetail.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objLockerDetail.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        objLockerDetail.Creation_date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))

        objLockerDetail.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objLockerDetail.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        objLockerDetail.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then
          objLockerDetail.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If
        objLockerDetail.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objLockerDetail.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        If objLockerDetail.Status = GeneralManager.GetLockerStatusInactive Then Continue While
        objLocker.LockerList.Add(objLockerDetail)
      End While
      sqlReader.Close()
      '------------------------------------------------------------------------------------------------


    Catch ex As SqlException
      rObjMessage.MsgCode = "GetLocker"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objLocker

  End Function

  Public Shared Function GetLockerList(ByVal rStrCompanyCode As String, ByVal rStrLockerCode As String, ByVal rStrFloor As String, _
                                                ByVal rStrLocation As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String, _
                                                ByVal rStrStatus As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locker)


    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Car Park Browse screen.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objLocker As Locker
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstLocker As List(Of Locker) = New List(Of Locker)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Locker_SysNo, a.Floor, a.Location, a.Locker_Code, a.Remark, a.Status, "
      strSQL = strSQL & "       c.Description as Status_Desc, a.Issued_To as Emp_ID, b.Emp_Name,  "
      strSQL = strSQL & "       a.Created_By, d.User_Name as Created_By_Name, a.Creation_Date, a.LastUpdated_By, e.User_Name as LastUpdated_By_Name, a.LastUpdated_Date  "

      strSQL = strSQL & "From   Locker_Head as a "
      strSQL = strSQL & "   Left  Join Employee_Head as b ON a.Issued_To = b.Emp_ID "
      strSQL = strSQL & "   Left  Join SYS_LockerHeadStatus c on c.Code = a.Status and c.Culture_Code = @culture_code "
      strSQL = strSQL & "   Left  Join User_head as d ON a.Created_By = d.User_ID "
      strSQL = strSQL & "   Left  Join User_head as e ON a.LastUpdated_By = e.User_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Locker_Code like @locker_code or @locker_code is null) and "
      strSQL = strSQL & "       (a.Floor like @floor or @floor is null) and "
      strSQL = strSQL & "       (a.Location like @location or @location is null) and "
      strSQL = strSQL & "       (a.Issued_To like @emp_id or @emp_id is null) and "
      strSQL = strSQL & "       (b.Emp_Name like @emp_name or @emp_name is null) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) and "
      strSQL = strSQL & "       (a.Status <> @status_inactive) "
      strSQL = strSQL & "Order  By " & LockerDB.GetLockerTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
      sqlCmd.Parameters.Add("@locker_code", SqlDbType.VarChar).Value = IIf(rStrLockerCode Is Nothing, DBNull.Value, "%" & Trim(rStrLockerCode) & "%")
      sqlCmd.Parameters.Add("@floor", SqlDbType.VarChar).Value = IIf(rStrFloor Is Nothing, DBNull.Value, "%" & Trim(rStrFloor) & "%")
      sqlCmd.Parameters.Add("@location", SqlDbType.NVarChar).Value = IIf(rStrLocation Is Nothing, DBNull.Value, "%" & Trim(rStrLocation) & "%")
      sqlCmd.Parameters.Add("@emp_id", SqlDbType.NVarChar).Value = IIf(rStrEmpID Is Nothing, DBNull.Value, "%" & Trim(rStrEmpID) & "%")
      sqlCmd.Parameters.Add("@emp_name", SqlDbType.NVarChar).Value = IIf(rStrEmpName Is Nothing, DBNull.Value, "%" & Trim(rStrEmpName) & "%")
      sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing, DBNull.Value, rStrStatus)
      sqlCmd.Parameters.Add("@status_inactive", SqlDbType.VarChar).Value = GeneralManager.GetLockerStatusInactive
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objLocker = New Locker()

         objLocker.Locker_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Locker_SysNo"))
        objLocker.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objLocker.Floor = sqlReader.GetString(sqlReader.GetOrdinal("Floor"))
        objLocker.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        objLocker.Locker_Code = sqlReader.GetString(sqlReader.GetOrdinal("Locker_Code"))
        objLocker.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objLocker.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        objLocker.Creation_date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then
          objLocker.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then
          objLocker.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        objLocker.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objLocker.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        objLocker.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then
          objLocker.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If
        objLocker.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objLocker.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

        lstLocker.Add(objLocker)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetLockerList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstLocker

  End Function

  Public Shared Function GetLockerData(ByVal rStrCompanyCode As String, ByVal rStrLockerCode As String, ByVal rStrFloor As String, _
                                                ByVal rStrLocation As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String, _
                                                ByVal rStrStatus As String, _
                                                ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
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
      sqlCmd.CommandTimeout = 0
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select   a.Floor, a.Location, a.Locker_Code as [Locker Code], a.Remark,  "
      strSQL = strSQL & "       c.Description as [Status], a.Issued_To as [Employee ID], b.Emp_Name [Employee Name] "
      
      strSQL = strSQL & "From   Locker_Head as a "
      strSQL = strSQL & "   Left  Join Employee_Head as b ON a.Issued_To = b.Emp_ID "
      strSQL = strSQL & "   Left  Join SYS_LockerHeadStatus c on c.Code = a.Status and c.Culture_Code = @culture_code "
      strSQL = strSQL & "   Left  Join User_head as d ON a.Created_By = d.User_ID "
      strSQL = strSQL & "   Left  Join User_head as e ON a.LastUpdated_By = e.User_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Locker_Code like @locker_code or @locker_code is null) and "
      strSQL = strSQL & "       (a.Floor like @floor or @floor is null) and "
      strSQL = strSQL & "       (a.Location like @location or @location is null) and "
      strSQL = strSQL & "       (a.Issued_To like @emp_id or @emp_id is null) and "
      strSQL = strSQL & "       (b.Emp_Name like @emp_name or @emp_name is null) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null ) and "
      strSQL = strSQL & "       (a.Status <> @status_inactive) "
      strSQL = strSQL & "Order  By a.Locker_Code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
      sqlCmd.Parameters.Add("@locker_code", SqlDbType.VarChar).Value = IIf(rStrLockerCode Is Nothing Or rStrLockerCode = "", DBNull.Value, "%" & Trim(rStrLockerCode) & "%")
      sqlCmd.Parameters.Add("@floor", SqlDbType.VarChar).Value = IIf(rStrFloor Is Nothing Or rStrFloor = "", DBNull.Value, "%" & Trim(rStrFloor) & "%")
      sqlCmd.Parameters.Add("@location", SqlDbType.NVarChar).Value = IIf(rStrLocation Is Nothing Or rStrLocation = "", DBNull.Value, "%" & Trim(rStrLocation) & "%")
      sqlCmd.Parameters.Add("@emp_id", SqlDbType.NVarChar).Value = IIf(rStrEmpID Is Nothing Or rStrEmpID = "", DBNull.Value, "%" & Trim(rStrEmpID) & "%")
      sqlCmd.Parameters.Add("@emp_name", SqlDbType.NVarChar).Value = IIf(rStrEmpName Is Nothing Or rStrEmpName = "", DBNull.Value, "%" & Trim(rStrEmpName) & "%")
      sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing Or rStrStatus = "", DBNull.Value, rStrStatus)
      sqlCmd.Parameters.Add("@status_inactive", SqlDbType.VarChar).Value = GeneralManager.GetLockerStatusInactive
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingLocker"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function


  Public Shared Function GetLockerListByStatus(ByVal rStrCompanyCode As String, ByVal rStrLockerCode As String, ByVal rStrFloor As String, _
                                                ByVal rStrLocation As String, ByVal rStrStatus As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locker)


    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Car Park Browse screen.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objLocker As Locker
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstLocker As List(Of Locker) = New List(Of Locker)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Locker_SysNo, a.Floor, a.Location, a.Locker_Code, a.Remark, a.Status, "
      strSQL = strSQL & "       c.Description as Status_Desc, a.Issued_To as Emp_ID, b.Emp_Name,  "
      strSQL = strSQL & "       a.Created_By, d.User_Name as Created_By_Name, a.Creation_Date, a.LastUpdated_By, e.User_Name as LastUpdated_By_Name, a.LastUpdated_Date  "

      strSQL = strSQL & "From   Locker_Head as a "
      strSQL = strSQL & "   Left  Join Employee_Head as b ON a.Issued_To = b.Emp_ID "
      strSQL = strSQL & "   Left  Join SYS_LockerHeadStatus c on c.Code = a.Status and c.Culture_Code = @culture_code "
      strSQL = strSQL & "   Left  Join User_head as d ON a.Created_By = d.User_ID "
      strSQL = strSQL & "   Left  Join User_head as e ON a.LastUpdated_By = e.User_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Locker_Code like @locker_code or @locker_code is null) and "
      strSQL = strSQL & "       (a.Floor like @floor or @floor is null) and "
      strSQL = strSQL & "       (a.Location like @location or @location is null) and "
      strSQL = strSQL & "       (a.Status = @status_available) "
      strSQL = strSQL & "Order  By " & LockerDB.GetLockerTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
      sqlCmd.Parameters.Add("@locker_code", SqlDbType.VarChar).Value = IIf(rStrLockerCode Is Nothing, DBNull.Value, "%" & Trim(rStrLockerCode) & "%")
      sqlCmd.Parameters.Add("@floor", SqlDbType.VarChar).Value = IIf(rStrFloor Is Nothing, DBNull.Value, "%" & Trim(rStrFloor) & "%")
      sqlCmd.Parameters.Add("@location", SqlDbType.NVarChar).Value = IIf(rStrLocation Is Nothing, DBNull.Value, "%" & Trim(rStrLocation) & "%")
      sqlCmd.Parameters.Add("@status_available", SqlDbType.VarChar).Value = GeneralManager.GetLockerStatusAvailable
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objLocker = New Locker()

        objLocker.Locker_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Locker_SysNo"))
        objLocker.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objLocker.Floor = sqlReader.GetString(sqlReader.GetOrdinal("Floor"))
        objLocker.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        objLocker.Locker_Code = sqlReader.GetString(sqlReader.GetOrdinal("Locker_Code"))
        objLocker.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objLocker.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        objLocker.Creation_date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then
          objLocker.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then
          objLocker.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        objLocker.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objLocker.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        objLocker.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then
          objLocker.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If
        objLocker.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objLocker.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

        lstLocker.Add(objLocker)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetLockerList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstLocker

  End Function

  Public Shared Function GetLockerListByEmployeeID(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locker)


    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Car Park Browse screen.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objLocker As Locker
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstLocker As List(Of Locker) = New List(Of Locker)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Locker_SysNo, a.Floor, a.Location, a.Locker_Code, a.Remark, a.Status, "
      strSQL = strSQL & "       c.Description as Status_Desc, a.Issued_To as Emp_ID, b.Emp_Name,  "
      strSQL = strSQL & "       a.Created_By, d.User_Name as Created_By_Name, a.Creation_Date, a.LastUpdated_By, e.User_Name as LastUpdated_By_Name, a.LastUpdated_Date  "

      strSQL = strSQL & "From   Locker_Head as a "
      strSQL = strSQL & "   Left  Join Employee_Head as b ON a.Issued_To = b.Emp_ID "
      strSQL = strSQL & "   Left  Join SYS_LockerHeadStatus c on c.Code = a.Status and c.Culture_Code = @culture_code "
      strSQL = strSQL & "   Left  Join User_head as d ON a.Created_By = d.User_ID "
      strSQL = strSQL & "   Left  Join User_head as e ON a.LastUpdated_By = e.User_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Issued_To = @emp_id ) and "
      strSQL = strSQL & "       (a.Status <> @status_inactive) "
      strSQL = strSQL & "Order  By " & LockerDB.GetLockerTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
      sqlCmd.Parameters.Add("@emp_id", SqlDbType.NVarChar).Value = rStrEmpID
      sqlCmd.Parameters.Add("@status_inactive", SqlDbType.VarChar).Value = GeneralManager.GetLockerStatusInactive
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objLocker = New Locker()

        objLocker.Locker_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Locker_SysNo"))
        objLocker.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objLocker.Floor = sqlReader.GetString(sqlReader.GetOrdinal("Floor"))
        objLocker.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        objLocker.Locker_Code = sqlReader.GetString(sqlReader.GetOrdinal("Locker_Code"))
        objLocker.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objLocker.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
        objLocker.Creation_date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then
          objLocker.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then
          objLocker.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        objLocker.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objLocker.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
        objLocker.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then
          objLocker.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If
        objLocker.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objLocker.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

        lstLocker.Add(objLocker)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetLockerList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstLocker

  End Function


  Public Shared Sub InsertUpdateLocker(ByVal rObjLocker As Locker, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    sqlCmd = New SqlCommand()
    sqlCmd.Connection = conSQL
    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmd.Transaction = trnSQL

    sqlCmdLocked = New SqlCommand()
    sqlCmdLocked.Connection = conSQLLocked
    sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmdLocked.Transaction = trnSQLLocked

    Try

      If (rObjLocker.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberLocker "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberLocker "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjLocker.Company_Code

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()
          strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        trnSQLLocked.Commit()

        rObjLocker.Locker_SysNo = LockerManager.GetAutoLockerSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
        '------------------------------------------------------------------------------------------------
        '--- end auto number
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Locker_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Locker_SysNo, "
        strSQL = strSQL & "  Floor, "
        strSQL = strSQL & "  Location, "
        strSQL = strSQL & "  Locker_Code, "
        strSQL = strSQL & "  Remark, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Issued_To, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "

        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @locker_sysno, "
        strSQL = strSQL & "  @floor, "
        strSQL = strSQL & "  @location, "
        strSQL = strSQL & "  @locker_code, "
        strSQL = strSQL & "  @remark, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @issued_to, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Locker_Head "
        strSQL = strSQL & "Set    Floor                = @floor, "
        strSQL = strSQL & "       Location             = @location, "
        strSQL = strSQL & "       Locker_Code          = @locker_code, "
        strSQL = strSQL & "       Remark               = @remark, "
        strSQL = strSQL & "       Status               = @status, "
        strSQL = strSQL & "       Issued_To            = @issued_to, "

        strSQL = strSQL & "       LastUpdated_By       = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date     = getdate() "
        strSQL = strSQL & "Where  Company_Code         = @company_code and "
        strSQL = strSQL & "       Locker_SysNo         = @locker_sysno "

        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocker.Company_Code)
      sqlCmd.Parameters.AddWithValue("@locker_sysno", rObjLocker.Locker_SysNo)
      sqlCmd.Parameters.AddWithValue("@locker_code", rObjLocker.Locker_Code)
      sqlCmd.Parameters.AddWithValue("@floor", rObjLocker.Floor)
      sqlCmd.Parameters.AddWithValue("@location", rObjLocker.Location)
      sqlCmd.Parameters.AddWithValue("@remark", rObjLocker.Remark)
      sqlCmd.Parameters.AddWithValue("@status", rObjLocker.Status)
      sqlCmd.Parameters.AddWithValue("@issued_to", rObjLocker.Emp_ID)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjLocker.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjLocker.LastUpdated_By)


      sqlCmd.ExecuteNonQuery()

     
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordLocker"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingLocker"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteLocker(ByVal rObjLocker As Locker, ByRef rObjMessage As MessageObject)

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
      strSQL = strSQL & " Update  Locker_Head "
      strSQL = strSQL & " Set     Status = @status_inactive "
      strSQL = strSQL & " Where   Company_Code = @company_code and "
      strSQL = strSQL & "         Locker_SysNo    = @locker_sysno "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocker.Company_Code)
      sqlCmd.Parameters.AddWithValue("@locker_sysno", rObjLocker.Locker_SysNo)
      sqlCmd.Parameters.AddWithValue("@status_inactive", GeneralManager.GetLockerStatusInactive)


      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeleteLocker"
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

  Public Shared Sub DeleteLockers(ByVal rObjLocker As Locker, ByRef rObjMessage As MessageObject)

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
      strSQL = strSQL & " Update  Locker_Head "
      strSQL = strSQL & " Set     Status = @status_inactive "
      strSQL = strSQL & " Where   Company_Code = @company_code and "
      strSQL = strSQL & "         Floor    = @floor and "
      strSQL = strSQL & "         Location = @location "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocker.Company_Code)
      sqlCmd.Parameters.AddWithValue("@floor", rObjLocker.Floor)
      sqlCmd.Parameters.AddWithValue("@location", rObjLocker.Location)
      sqlCmd.Parameters.AddWithValue("@status_inactive", GeneralManager.GetLockerStatusInactive)


      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeleteLocker"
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

#End Region



#Region "Public Functions (Locker Assignment)"


  Public Shared Sub InsertUpdateLockerAssignmentDetail(ByVal rObjLocker As Locker, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    sqlCmd = New SqlCommand()
    sqlCmd.Connection = conSQL
    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmd.Transaction = trnSQL

    sqlCmdLocked = New SqlCommand()
    sqlCmdLocked.Connection = conSQLLocked
    sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmdLocked.Transaction = trnSQLLocked

    Try

      If (rObjLocker.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberLockerAssignmentDetail "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberLockerAssignmentDetail "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjLocker.Company_Code

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()
          strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        trnSQLLocked.Commit()

        rObjLocker.Locker_Assignment_SysNo = LockerManager.GetAutoLockerAssignmentDetailSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
        '------------------------------------------------------------------------------------------------
        '--- end auto number
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Locker_AssignmentDetail ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Locker_Assignment_SysNo, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Locker_SysNo, "
        strSQL = strSQL & "  Action, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @locker_assignment_sysno, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @locker_sysno, "
        strSQL = strSQL & "  @action, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Locker_AssignmentDetail "
        strSQL = strSQL & "Set    Emp_ID                = @emp_id, "
        strSQL = strSQL & "       Locker_SysNo             = @locker_sysno, "
        strSQL = strSQL & "       Action          = @action, "
       
        strSQL = strSQL & "       LastUpdated_By       = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date     = getdate() "
        strSQL = strSQL & "Where  Company_Code         = @company_code and "
        strSQL = strSQL & "       Locker_Assignment_SysNo         = @locker_assignment_sysno "

        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocker.Company_Code)
      sqlCmd.Parameters.AddWithValue("@locker_assignment_sysno", rObjLocker.Locker_Assignment_SysNo)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjLocker.Emp_ID)
      sqlCmd.Parameters.AddWithValue("@locker_sysno", rObjLocker.Locker_SysNo)
      sqlCmd.Parameters.AddWithValue("@action", rObjLocker.Locker_Assignment_Action)
     
      sqlCmd.Parameters.AddWithValue("@created_by", rObjLocker.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjLocker.LastUpdated_By)


      sqlCmd.ExecuteNonQuery()


      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordLockerAssignment"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingLockerAssignment"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()

      rObjMessage.ReturnKey = rObjLocker.Locker_Assignment_SysNo
    End Try

  End Sub
#End Region

End Class
