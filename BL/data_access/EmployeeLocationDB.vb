Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class EmployeeLocationDB

#Region "Private Functions"

    Private Shared Function GetEmployeeLocationTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Location_ID"
                Return "a.Location_ID"
            Case "Location_ID DESC"
                Return "a.Location_ID DESC"
            Case "Description"
                Return "a.Description"
            Case "Description DESC"
                Return "a.Description DESC"
            Case "Short_Description"
                Return "a.Short_Description"
            Case "Short_Description DESC"
                Return "a.Short_Description DESC"
            Case "Location_Type"
                Return "a.Location_Type"
            Case "Location_Type DESC"
                Return "a.Location_Type DESC"
            Case "Parent_Desc"
                Return "b.Description"
            Case "Parent_Desc DESC"
                Return "b.Description DESC"
            Case "Sequence"
                Return "a.Sequence"
            Case "Sequence DESC"
                Return "a.Sequence DESC"
            Case "Is_Active"
                Return "a.Is_Active"
            Case "Is_Active DESC"
                Return "a.Is_Active DESC"
            Case Else
        Return "a.Description"
    End Select

    End Function

    Private Shared Function LoadEmployeeLocation(ByVal rSqlReader As SqlDataReader) As EmployeeLocation
        Dim objEmployeeLocation As EmployeeLocation = New EmployeeLocation()

        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Company_Code")).Equals(DBNull.Value)) Then objEmployeeLocation.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Location_ID")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_ID = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Location_ID")).ToString
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then objEmployeeLocation.Description = rSqlReader.GetString(rSqlReader.GetOrdinal("Description"))
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Short_Description")).Equals(DBNull.Value)) Then objEmployeeLocation.Short_Description = rSqlReader.GetString(rSqlReader.GetOrdinal("Short_Description"))
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Location_Type")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_Type = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Type"))
    If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Parent_ID")).Equals(DBNull.Value)) Then objEmployeeLocation.Parent_ID = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Parent_ID")).ToString
    If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Parent_Description")).Equals(DBNull.Value)) Then objEmployeeLocation.Parent_Description = rSqlReader.GetString(rSqlReader.GetOrdinal("Parent_Description"))
    If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then objEmployeeLocation.Sequence = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Sequence"))
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Is_Active")).Equals(DBNull.Value)) Then objEmployeeLocation.Is_Active = rSqlReader.GetBoolean(rSqlReader.GetOrdinal("Is_Active"))
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then objEmployeeLocation.Created_By = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Created_By")).ToString
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Created_Date")).Equals(DBNull.Value)) Then objEmployeeLocation.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Created_Date"))
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Modified_By")).Equals(DBNull.Value)) Then objEmployeeLocation.LastUpdated_By = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Modified_By")).ToString
        If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Modified_Date")).Equals(DBNull.Value)) Then objEmployeeLocation.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Modified_Date"))
        'If Not (rSqlReader.GetValue(rSqlReader.GetOrdinal("Location_Full_Path")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_Full_Path = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Full_Path"))

        objEmployeeLocation.Section_ID = EmployeeLocationManager.GetEmployeeLocationObjectProperty.Section_ID

    Return objEmployeeLocation

    End Function

#End Region

#Region "Public Functions (EmployeeLocation)"


    Public Shared Function GetEmployeeLocation(ByVal rStrCompanyCode As String,
                                        ByVal rStrLocationID As String,
                                        ByRef rObjMessage As MessageObject) As EmployeeLocation

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeLocation As EmployeeLocation = Nothing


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
            strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       isnull(b.Description,'') as Parent_Description "
      strSQL = strSQL & "From   Master_EmployeeLocation as a "
            strSQL = strSQL & "Left  Join Master_EmployeeLocation as b on a.Parent_ID = b.Location_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Location_ID = @location_id)  "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@location_id", rStrLocationID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            objEmployeeLocation = New EmployeeLocation()
            While sqlReader.Read()
                objEmployeeLocation = LoadEmployeeLocation(sqlReader)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeLocation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployeeLocation

    End Function

    Public Shared Function GetLocationsByCountryGroup(ByVal rStrDescription As String, ByVal rStrCountry As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim strSQL As String = ""


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = ""
            strSQL = strSQL & "
                    WITH RecursiveCTE AS (
                    SELECT 
                        Location_ID, 
                        Description, 
                        Location_Type, 
                        Parent_ID,
                        CASE 
                            WHEN Location_Type = 'COUNTRY' THEN Description 
                            ELSE NULL 
                        END AS Country
                    FROM Master_EmployeeLocation where Is_Active = 1
    
                    UNION ALL
    
                    SELECT 
                        l.Location_ID, 
                        l.Description, 
                        l.Location_Type, 
                        l.Parent_ID,
                        r.Country
                    FROM Master_EmployeeLocation l
                    INNER JOIN RecursiveCTE r ON l.Parent_ID = r.Location_ID
	                where Is_Active = 1
                )

                SELECT 
                    Location_ID, 
                    Description, 
                    Location_Type, 
                    Parent_ID, 
                    Country
                FROM RecursiveCTE
                WHERE Location_Type not in ('DATACENTER','MEETINGROOM')
                and isnull(Country,'') <> ''
                and (Description like @description or @description is null) 
                and (Country like @country or @country is null) 
                ORDER BY country, Location_ID;

                    "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@description", SqlDbType.NVarChar).Value = IIf(rStrDescription Is Nothing, DBNull.Value, "%" & Trim(rStrDescription) & "%")
            sqlCmd.Parameters.Add("@country", SqlDbType.NVarChar).Value = IIf(rStrCountry Is Nothing, DBNull.Value, "%" & Trim(rStrCountry) & "%")

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                Dim objEmployeeLocation As EmployeeLocation = New EmployeeLocation()

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_ID")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Location_ID")).ToString
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then objEmployeeLocation.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Type")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_Type = sqlReader.GetString(sqlReader.GetOrdinal("Location_Type"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Parent_ID")).Equals(DBNull.Value)) Then objEmployeeLocation.Parent_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Parent_ID")).ToString
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Country")).Equals(DBNull.Value)) Then objEmployeeLocation.Parent_Description = sqlReader.GetString(sqlReader.GetOrdinal("Country"))
                objEmployeeLocation.Section_ID = EmployeeLocationManager.GetEmployeeLocationObjectProperty.Section_ID

                lstItem.Add(objEmployeeLocation)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeLocationList_BySiteID"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem

    End Function

    Public Shared Function GetEmployeeLocations(ByVal rStrCompanyCode As String, ByVal rStrLocationID As String, ByVal rStrDescription As String,
                                                ByVal rStrShortDescription As String, ByVal rStrLocationType As String,
                                                ByVal rStrParentLocation_Description As String, ByVal rStrIsActive As String,
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EmployeeLocation)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeLocation As EmployeeLocation
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       isnull(b.Description,'') as Parent_Description "
      strSQL = strSQL & "From   Master_EmployeeLocation as a "
            strSQL = strSQL & "Left  Join Master_EmployeeLocation as b on a.Parent_ID = b.Location_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Location_ID like @location_id or @location_id is null) and "
            strSQL = strSQL & "       (a.Description like @description or @description is null) and "
            strSQL = strSQL & "       (a.Short_Description like @short_description or @short_description is null) and "
            strSQL = strSQL & "       (a.Location_Type like @location_type or @location_type is null) and "
      strSQL = strSQL & "       (b.Description like @parentlocation_description or @parentlocation_description is null)  and "
      strSQL = strSQL & "       (a.Is_Active like @is_active or @is_active is null) "
            strSQL = strSQL & "Order  By " & EmployeeLocationDB.GetEmployeeLocationTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@location_id", SqlDbType.VarChar).Value = IIf(rStrLocationID Is Nothing, DBNull.Value, "%" & rStrLocationID & "%")
            sqlCmd.Parameters.Add("@description", SqlDbType.NVarChar).Value = IIf(rStrDescription Is Nothing, DBNull.Value, "%" & Trim(rStrDescription) & "%")
            sqlCmd.Parameters.Add("@short_description", SqlDbType.NVarChar).Value = IIf(rStrShortDescription Is Nothing, DBNull.Value, "%" & Trim(rStrShortDescription) & "%")
            sqlCmd.Parameters.Add("@location_type", SqlDbType.VarChar).Value = IIf(rStrLocationType Is Nothing, DBNull.Value, "%" & rStrLocationType & "%")
            sqlCmd.Parameters.Add("@parentlocation_description", SqlDbType.VarChar).Value = IIf(rStrParentLocation_Description Is Nothing, DBNull.Value, "%" & rStrParentLocation_Description & "%")
      sqlCmd.Parameters.Add("@is_active", SqlDbType.Bit).Value = IIf(rStrIsActive Is Nothing, DBNull.Value, IIf(rStrIsActive = GeneralManager.GetYesCode, 1, IIf(rStrIsActive = GeneralManager.GetNoCode, 0, DBNull.Value)))


      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objEmployeeLocation = LoadEmployeeLocation(sqlReader)
                lstItem.Add(objEmployeeLocation)

            End While
            sqlReader.Close()

        Catch ex As SqlException
      rObjMessage.MsgCode = "GetEmployeeMasterLocations"
      rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem

    End Function


    Public Shared Function GetEmployeeLocationList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeLocation As EmployeeLocation
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       isnull(b.Description,'') as Parent_Description "
            strSQL = strSQL & "From   Master_EmployeeLocation as a "
            strSQL = strSQL & "Left  Join Master_EmployeeLocation as b on a.Parent_ID = b.Location_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Location_Type = '' or a.Location_Type is null or a.Location_Type not in ('MEETINGROOM','DATACENTER')) and "
            strSQL = strSQL & "       (a.Is_Active = 1) "
            strSQL = strSQL & "Order  By a.Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)


            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objEmployeeLocation = LoadEmployeeLocation(sqlReader)
                lstItem.Add(objEmployeeLocation)

            End While
            sqlReader.Close()

        Catch ex As SqlException
      rObjMessage.MsgCode = "GetEmployeeMasterLocationList"
      rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem

    End Function

    Public Shared Function GetEmployeeLocationList_byType(ByVal rStrType As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeLocation As EmployeeLocation
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       isnull(b.Description,'') as Parent_Description "
            strSQL = strSQL & "From   Master_EmployeeLocation as a "
            strSQL = strSQL & "Left  Join Master_EmployeeLocation as b on a.Parent_ID = b.Location_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Location_Type = @Location_Type or isnull(@Location_Type,'') = '' ) and "
            strSQL = strSQL & "       (a.Is_Active = 1) "
            strSQL = strSQL & "Order  By a.Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@Location_Type", SqlDbType.VarChar).Value = IIf(rStrType Is Nothing, DBNull.Value, rStrType)


            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objEmployeeLocation = LoadEmployeeLocation(sqlReader)
                lstItem.Add(objEmployeeLocation)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeLocationList_byType"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem

    End Function

    Public Shared Function GetEmployeeLocationList_BySiteID(ByVal strSiteID As Integer, ByVal strEmp_ID As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeLocation As EmployeeLocation
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim strSQL As String = ""

        Dim ItemConfig As Dictionary(Of String, String) = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode, Nothing)
        Dim lstLocationCode As List(Of EmployeeLocation) = New List(Of EmployeeLocation)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = ""
            strSQL = strSQL & "
                    ;WITH ret AS( 
                        SELECT * 
                        FROM Master_EmployeeLocation 
                        WHERE (Location_ID = @ID OR ISNULL(@ID,'') = '') 

                        UNION ALL 

                        SELECT t.* 
                        FROM Master_EmployeeLocation t 
                        INNER JOIN ret r ON t.Parent_ID = r.Location_ID 
                    ) 

                    SELECT DISTINCT a.*, ISNULL(b.Description, '') AS Parent_Description  
                    FROM ret AS a  
                    LEFT JOIN Master_EmployeeLocation AS b 
                        ON a.Parent_ID = b.Location_ID 
                        AND a.Company_Code = b.Company_Code  
                    WHERE a.Location_Type NOT IN ('MEETINGROOM', 'DATACENTER')

                    UNION

                    SELECT DISTINCT a.*, ISNULL(b.Description, '') AS Parent_Description   
                    FROM Master_EmployeeLocation a
                    LEFT JOIN Master_EmployeeLocation AS b 
                        ON a.Parent_ID = b.Location_ID 
                        AND a.Company_Code = b.Company_Code  
                    WHERE a.Location_ID = (
                        CASE 
                            WHEN ISNULL(@Emp_ID, '') <> '' 
                            THEN (SELECT TOP 1 Location_Code FROM Employee_Head WHERE Emp_ID = @Emp_ID)
                            ELSE NULL
                        END
                    )
                    AND ISNULL(@Emp_ID, '') <> ''
                    "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@ID", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(strSiteID), DBNull.Value, strSiteID)
            sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(strEmp_ID), DBNull.Value, strEmp_ID)


            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objEmployeeLocation = LoadEmployeeLocation(sqlReader)
                lstItem.Add(objEmployeeLocation)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeLocationList_BySiteID"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem
    End Function

    Public Shared Function GetLocationTypeList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)


    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
    '-----------------------------------------------------------------------------------------
    Dim objEmployeeLocation As EmployeeLocation
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select distinct isnull(a.Location_Type,'') as Location_Type "
      strSQL = strSQL & "From   Master_EmployeeLocation as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Is_Active = 1) "
      strSQL = strSQL & "Order  By Location_Type "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)


      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objEmployeeLocation = New EmployeeLocation()
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Type")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_Type = sqlReader.GetString(sqlReader.GetOrdinal("Location_Type"))
        lstItem.Add(objEmployeeLocation)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetLocationTypeList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItem

  End Function


  Public Shared Function GetParentLocationList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)


    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
    '-----------------------------------------------------------------------------------------
    Dim objEmployeeLocation As EmployeeLocation
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select distinct isnull(a.Description,'') as Description "
      strSQL = strSQL & "From   Master_EmployeeLocation as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Is_Active = 1) "
      strSQL = strSQL & "       and a.Location_ID in (Select Parent_ID from Master_EmployeeLocation Where Is_Active = 1) "
      strSQL = strSQL & "Order  By Description "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)


      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objEmployeeLocation = New EmployeeLocation()
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then objEmployeeLocation.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        lstItem.Add(objEmployeeLocation)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetParentLocationList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItem

  End Function


    Public Shared Function InsertUpdateEmployeeLocation(ByVal rObjEmployeeLocation As EmployeeLocation, ByRef rObjMessage As MessageObject) As String


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim rtn As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " insert into Master_EmployeeLocation "
            strSQL = strSQL & "(Company_Code, Location_ID, Description, Short_Description, Location_Type, Parent_ID, Sequence, Is_Active, Created_By, Created_Date, Modified_By, Modified_Date) "
            strSQL = strSQL & " OUTPUT Inserted.Location_ID "
            strSQL = strSQL & " Select @Company_Code, (select isnull(max(Location_ID),0) + 1 from Master_EmployeeLocation), @Description, @Description,	null,null,999, 1,0,GETDATE(),0,getdate() "


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@Company_Code", "C001")
            sqlCmd.Parameters.AddWithValue("@Description", rObjEmployeeLocation.Description)

            rtn = sqlCmd.ExecuteScalar().ToString

        Catch ex As SqlException
            rObjMessage.MsgCode = "InsertUpdateEmployeeLocation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return rtn

    End Function

    Public Shared Sub DeleteItemCorporateCard(ByVal rObjItemCorporateCard As ItemCorporateCard, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & " Delete From Item_CorporateCard_Head "
            strSQL = strSQL & " Where Company_Code = @company_code and "
            strSQL = strSQL & "       Item_Code    = @item_code "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCorporateCard.Company_Code)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemCorporateCard.Item_Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteItemCorporateCard"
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

End Class
