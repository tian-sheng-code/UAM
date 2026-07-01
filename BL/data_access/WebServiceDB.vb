Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class WebServiceDB



  Public Shared Function GetApplicationListByADAccount(ByVal rStrCompanyCode As String, ByVal rStrADAccount As String, ByVal rStrSystemDesc As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                      ---
    '-----------------------------------------------------------------------------------------
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    Dim strConsolidatedSystem As String = GeneralManager.GetUAMWebServicesConsolidatedSystem
    Dim lstConsolidatedSystem As String() = strConsolidatedSystem.Split(",")
    Dim i As Integer = 0
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim dtsResult As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""
    Dim strEmpID As String = ""
    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing

    If lstUAMWebServicesInstances.Count > 0 Then

      For Each strInstances In lstUAMWebServicesInstances

        strConnStr = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances)))

        objEmployee = EmployeeManager.GetEmployeeByADAccount(rStrADAccount, strConnStr, rObjMessage)
        If objEmployee IsNot Nothing Then
          strEmpID = objEmployee.Employee_ID
          If strEmpID <> "" Then Exit For
        End If
      Next
      If strEmpID <> "" Then
        For Each strInstances In lstUAMWebServicesInstances
          dtsThis = New DataSet

          conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances))))
          conSQL.Open()

          Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
           
            strSQL = strSQL & " Select DISTINCT isnull(d.Description, isnull(b.System_Description,'')) as System_Description, isnull(d.System_Type, isnull(b.System_Type,'WEB')) as System_Type, "
            strSQL = strSQL & " ISNULL(d.System_Add, isnull(b.System_Add,'')) as System_Add,'' as System_Group, ISNULL(d.System_Icon, isnull(b.System_Icon,'')) as System_Icon  "

            strSQL = strSQL & " from ExternalApp_User as a "
            strSQL = strSQL & " left Join Master_System b on a.Company_Code = b.company_code and a.System_Code = b.System_Code "
            strSQL = strSQL & " left Join Master_SystemGroup c on b.Company_Code = c.company_code and b.System_GroupCode = c.Code "
            strSQL = strSQL & " LEFT JOIN ("
            strSQL = strSQL & "   select Distinct  ce.Emp_ID, cc.* from CorpPass_UserRole ca"
            strSQL = strSQL & "   LEFT JOIN CorpPass_Role cb ON cb.Code = ca.UserRole_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Application cc ON cc.Code = cb.App_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Agency cd ON cd.Code = cc.Agency_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_User ce ON ce.User_ID = ca.User_ID "
            strSQL = strSQL & " ) as d ON d.System_Code = a.System_Code and d.Emp_ID = a.Emp_ID "
            strSQL = strSQL & " Where b.Company_Code = @company_code and "
            strSQL = strSQL & "       b.Status= @status_active and "
            strSQL = strSQL & "       a.Status= @status_active and "
            strSQL = strSQL & "       (a.Emp_ID = @emp_id or @emp_id is null) and "
            strSQL = strSQL & "       b.System_Description like @search and "
            strSQL = strSQL & "       (b.System_GroupCode is null or b.System_GroupCode = '') "
            strSQL = strSQL & "Union All "
            strSQL = strSQL & " Select DISTINCT isnull(c.Description,'') as System_Description, isnull(d.System_Type, isnull(b.System_Type,'WEB')) as System_Type,  "
            strSQL = strSQL & " 'GROUP:' + b.System_GroupCode as System_Add, '' as System_Group, isnull(d.System_Icon,(Select top(1) z.System_Icon from Master_System as z where z.system_Code = b.System_Code)) as System_Icon  "
            strSQL = strSQL & " from ExternalApp_User as a "
            strSQL = strSQL & " left Join Master_System b on a.Company_Code = b.company_code and a.System_Code = b.System_Code "
            strSQL = strSQL & " left Join Master_SystemGroup c on b.Company_Code = c.company_code and b.System_GroupCode = c.Code "
            strSQL = strSQL & " LEFT JOIN ("
            strSQL = strSQL & "   select Distinct  ce.Emp_ID, cc.* from CorpPass_UserRole ca"
            strSQL = strSQL & "   LEFT JOIN CorpPass_Role cb ON cb.Code = ca.UserRole_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Application cc ON cc.Code = cb.App_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Agency cd ON cd.Code = cc.Agency_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_User ce ON ce.User_ID = ca.User_ID "
            strSQL = strSQL & " ) as d ON d.System_Code = a.System_Code and d.Emp_ID = a.Emp_ID "
            strSQL = strSQL & " Where b.Company_Code = @company_code and "
            strSQL = strSQL & "       b.Status = @status_active and "
            strSQL = strSQL & "       a.Status= @status_active and "
            strSQL = strSQL & "       (a.Emp_ID = @emp_id or @emp_id is null) and "
            strSQL = strSQL & "       b.System_Description like @search and "
            strSQL = strSQL & "       (b.System_GroupCode is not null or b.System_GroupCode <> '') "
            If lstConsolidatedSystem.Count > 0 Then
              i = 0
              strSQL = strSQL & "     and  b.System_GroupCode not in ( "
              For Each strTemp In lstConsolidatedSystem
                If i > 0 Then strSQL = strSQL & " , "
                strSQL = strSQL & " @system" & i.ToString
                i = i + 1
              Next
              strSQL = strSQL & " ) "
            End If
            strSQL = strSQL & "Union All "
            strSQL = strSQL & " Select DISTINCT isnull(c.Description,'') as System_Description, isnull(d.System_Type, isnull(b.System_Type,'WEB')) as System_Type,  "
            strSQL = strSQL & " ISNULL(d.System_Add, isnull(b.System_Add,'')) as System_Add, '' as System_Group, isnull(d.System_Icon,(Select top(1) z.System_Icon from Master_System as z where z.system_Code = b.System_Code)) as System_Icon  "
            strSQL = strSQL & " from ExternalApp_User as a "
            strSQL = strSQL & " left Join Master_System b on a.Company_Code = b.company_code and a.System_Code = b.System_Code "
            strSQL = strSQL & " left Join Master_SystemGroup c on b.Company_Code = c.company_code and b.System_GroupCode = c.Code "
            strSQL = strSQL & " LEFT JOIN ("
            strSQL = strSQL & "   select Distinct  ce.Emp_ID, cc.* from CorpPass_UserRole ca"
            strSQL = strSQL & "   LEFT JOIN CorpPass_Role cb ON cb.Code = ca.UserRole_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Application cc ON cc.Code = cb.App_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Agency cd ON cd.Code = cc.Agency_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_User ce ON ce.User_ID = ca.User_ID "
            strSQL = strSQL & " ) as d ON d.System_Code = a.System_Code and d.Emp_ID = a.Emp_ID "
            strSQL = strSQL & " Where b.Company_Code = @company_code and "
            strSQL = strSQL & "       b.Status = @status_active and "
            strSQL = strSQL & "       a.Status= @status_active and "
            strSQL = strSQL & "       (a.Emp_ID = @emp_id or @emp_id is null) and "
            strSQL = strSQL & "       b.System_Description like @search and "
            strSQL = strSQL & "       (b.System_GroupCode is not null or b.System_GroupCode <> '') "
            If lstConsolidatedSystem.Count > 0 Then
              i = 0
              strSQL = strSQL & "     and  b.System_GroupCode in ( "
              For Each strTemp In lstConsolidatedSystem
                If i > 0 Then strSQL = strSQL & " , "
                strSQL = strSQL & " @system" & i.ToString
                i = i + 1
              Next
              strSQL = strSQL & " ) "
            End If
            strSQL = strSQL & " Order By System_Description "
            
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@emp_id", strEmpID)
            sqlCmd.Parameters.AddWithValue("@search", "%" & rStrSystemDesc & "%")
            i = 0
            For Each strTemp In lstConsolidatedSystem
              sqlCmd.Parameters.AddWithValue("@system" & i.ToString, lstConsolidatedSystem(i))
              i = i + 1
            Next

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            If dtsThis.Tables.Count > 0 Then
              If dtsThis.Tables(0).Rows.Count > 0 Then
                If dtsResult.Tables.Count = 0 Then
                  dtsResult.Tables.Add(dtsThis.Tables(0).Select("", "System_Description").CopyToDataTable())
                  dtsResult.Tables(0).PrimaryKey = New DataColumn() {dtsResult.Tables(0).Columns(0)}
                Else
                  'Dim drRow As DataRow
                  'Dim drResult As DataRow
                  'Dim i As Integer = 0
                  'For i = dtsThis.Tables(0).Rows.Count - 1 To 0 Step -1
                  '  drRow = dtsThis.Tables(0).Rows(i)
                  '  Dim blnFound As Boolean = False
                  '  For Each drResult In dtsResult.Tables(0).Rows
                  '    If drRow("System_Description") = drResult("System_Description") Then
                  '      blnFound = True
                  '      dtsThis.Tables(0).Rows.RemoveAt(i)
                  '      Exit For
                  '    End If

                  '  Next

                  'Next
                  'If dtsThis.Tables(0).Rows.Count > 0 Then dtsResult.Tables(0).Merge(dtsThis.Tables(0).Select("", "System_Description").CopyToDataTable())
                  dtsResult.Tables(0).Merge(dtsThis.Tables(0).Select("", "System_Description").CopyToDataTable())
                End If
              Else
                If dtsResult.Tables.Count = 0 Then dtsResult.Tables.Add(dtsThis.Tables(0).Clone())
              End If
            End If

          Catch ex As SqlException
            rObjMessage.MsgCode = "GetApplicationListByADAccount"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
          Finally
            conSQL.Close()
            conSQL.Dispose()
          End Try
        Next

        'combine with Master_System_Deactivate
        GetSystemDeactivationList(strEmpID, rStrSystemDesc, dtsResult)

      End If

    End If

    Return dtsResult

  End Function

  Public Shared Function GetApplicationListByGroup(ByVal rStrCompanyCode As String, ByVal rStrADAccount As String, ByVal rStrGroupCode As String, ByVal rStrSearch As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds application list by system group.                          ---
    '-----------------------------------------------------------------------------------------
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim dtsResult As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""
    Dim strEmpID As String = ""
    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing

    Dim strConsolidatedSystem As String = GeneralManager.GetUAMWebServicesConsolidatedSystem
    Dim lstConsolidatedSystem As String() = strConsolidatedSystem.Split(",")
    Dim i As Integer = 0
    If lstUAMWebServicesInstances.Count > 0 Then

      For Each strInstances In lstUAMWebServicesInstances

        strConnStr = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances)))

        objEmployee = EmployeeManager.GetEmployeeByADAccount(rStrADAccount, strConnStr, rObjMessage)
        If objEmployee IsNot Nothing Then
          strEmpID = objEmployee.Employee_ID
          If strEmpID <> "" Then Exit For
        End If
      Next
      If strEmpID <> "" Then
        For Each strInstances In lstUAMWebServicesInstances
          dtsThis = New DataSet

          conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances))))
          conSQL.Open()

          Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            '------------------------------------------------------------------------------------------------
            'strSQL = ""
            'strSQL = " Select a.System_Code,isnull(d.Description, isnull(b.System_Description,'')) as System_Description,isnull(d.System_Type, isnull(b.System_Type,'WEB')) as System_Type,  "
            'strSQL = strSQL & " ISNULL(d.System_Add, isnull(b.System_Add,'')) as System_Add    "
            'strSQL = strSQL & " from ExternalApp_User as a "
            'strSQL = strSQL & " left Join Master_System b on a.Company_Code = b.company_code and a.System_Code = b.System_Code "
            'strSQL = strSQL & " LEFT JOIN ("
            'strSQL = strSQL & "   select Distinct  ce.Emp_ID, cc.* from CorpPass_UserRole ca"
            'strSQL = strSQL & "   LEFT JOIN CorpPass_Role cb ON cb.Code = ca.UserRole_Code "
            'strSQL = strSQL & "   LEFT JOIN CorpPass_Application cc ON cc.Code = cb.App_Code "
            'strSQL = strSQL & "   LEFT JOIN CorpPass_Agency cd ON cd.Code = cc.Agency_Code "
            'strSQL = strSQL & "   LEFT JOIN CorpPass_User ce ON ce.User_ID = ca.User_ID "
            'strSQL = strSQL & " ) as d ON d.System_Code = a.System_Code and d.Emp_ID = a.Emp_ID "
            'strSQL = strSQL & " Where a.Company_Code = @company_code and "
            'strSQL = strSQL & "       a.Status = @status_active and "
            'strSQL = strSQL & "       a.Emp_ID = @emp_id and "
            'strSQL = strSQL & "       b.System_GroupCode  = @group_Code "
            'strSQL = strSQL & " Order By b.System_Description"


            '------------------------------------------------------------------------------------------------
            'Master System - Non iFUND
            '------------------------------------------------------------------------------------------------
            strSQL = "select distinct isnull(d.Description, isnull(b.System_Description,'')) as System_Description, isnull(d.System_Type, isnull(b.System_Type,'WEB')) as System_Type,  "
            strSQL = strSQL & " ISNULL(d.System_Add, isnull(b.System_Add,'')) as System_Add    "
            strSQL = strSQL & " from ExternalApp_User as a "
            strSQL = strSQL & " left Join Master_System b on a.Company_Code = b.company_code and a.System_Code = b.System_Code "
            strSQL = strSQL & " LEFT JOIN ("
            strSQL = strSQL & "   select Distinct  ce.Emp_ID, cc.* from CorpPass_UserRole ca"
            strSQL = strSQL & "   LEFT JOIN CorpPass_Role cb ON cb.Code = ca.UserRole_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Application cc ON cc.Code = cb.App_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Agency cd ON cd.Code = cc.Agency_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_User ce ON ce.User_ID = ca.User_ID "
            strSQL = strSQL & " ) as d ON d.System_Code = a.System_Code and d.Emp_ID = a.Emp_ID "
            strSQL = strSQL & " Where b.Company_Code = @Company_Code and "
            strSQL = strSQL & "       b.Status = @status_active and "
            strSQL = strSQL & "       a.Status= @status_active and "
            strSQL = strSQL & "       (a.Emp_ID = @emp_id or @emp_id is null) and "
            strSQL = strSQL & "       b.System_GroupCode  = @Group_Code and "
            strSQL = strSQL & "       b.System_Description  like @search   "

            If lstConsolidatedSystem.Count > 0 Then
              i = 0
              strSQL = strSQL & "     and  b.System_GroupCode not in ( "
              For Each strTemp In lstConsolidatedSystem
                If i > 0 Then strSQL = strSQL & " , "
                strSQL = strSQL & " @system" & i.ToString
                i = i + 1
              Next
              strSQL = strSQL & " ) "
            End If

            '------------------------------------------------------------------------------------------------
            'Master System - iFUND
            '------------------------------------------------------------------------------------------------
            strSQL = strSQL & " Union All "
            strSQL = strSQL & " select distinct isnull(d.Description,isnull(z.Description,'')) as System_Description, isnull(d.System_Type, isnull(b.System_Type,'WEB')) as System_Type,  "
            strSQL = strSQL & " ISNULL(d.System_Add, isnull(b.System_Add,'')) as System_Add    "
            strSQL = strSQL & " from ExternalApp_User as a "
            strSQL = strSQL & " left Join Master_System b on a.Company_Code = b.company_code and a.System_Code = b.System_Code "
            strSQL = strSQL & " Left Join Master_SystemGroup as z on z.company_code = b.Company_Code and z.Code = b.System_GroupCode "
            strSQL = strSQL & " LEFT JOIN ("
            strSQL = strSQL & "   select Distinct  ce.Emp_ID, cc.* from CorpPass_UserRole ca"
            strSQL = strSQL & "   LEFT JOIN CorpPass_Role cb ON cb.Code = ca.UserRole_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Application cc ON cc.Code = cb.App_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_Agency cd ON cd.Code = cc.Agency_Code "
            strSQL = strSQL & "   LEFT JOIN CorpPass_User ce ON ce.User_ID = ca.User_ID "
            strSQL = strSQL & " ) as d ON d.System_Code = a.System_Code and d.Emp_ID = a.Emp_ID "
            strSQL = strSQL & " Where b.Company_Code = @Company_Code and "
            strSQL = strSQL & "       b.Status = @status_active and "
            strSQL = strSQL & "       a.Status= @status_active and "
            strSQL = strSQL & "       (a.Emp_ID = @emp_id or @emp_id is null) and "
            strSQL = strSQL & "       b.System_GroupCode  = @Group_Code and "
            strSQL = strSQL & "       b.System_Description  like @search   "



            If lstConsolidatedSystem.Count > 0 Then
              strSQL = strSQL & "     and  b.System_GroupCode  in ( "
              i = 0
              For Each strTemp In lstConsolidatedSystem
                If i > 0 Then strSQL = strSQL & " , "
                strSQL = strSQL & " @system" & i.ToString
                i = i + 1
              Next
              strSQL = strSQL & " ) "
            End If

            '------------------------------------------------------------------------------------------------



            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@emp_id", strEmpID)
            sqlCmd.Parameters.AddWithValue("@group_Code", rStrGroupCode)
            sqlCmd.Parameters.AddWithValue("@search", "%" & rStrSearch & "%")
            i = 0
            For Each strTemp In lstConsolidatedSystem
              sqlCmd.Parameters.AddWithValue("@system" & i.ToString, lstConsolidatedSystem(i))
              i = i + 1
            Next

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            If dtsThis.Tables.Count > 0 Then
              If dtsThis.Tables(0).Rows.Count > 0 Then
                If dtsResult.Tables.Count = 0 Then
                  dtsResult.Tables.Add(dtsThis.Tables(0).Select("", "System_Description").CopyToDataTable())
                  dtsResult.Tables(0).PrimaryKey = New DataColumn() {dtsResult.Tables(0).Columns(0)}
                Else
                  dtsResult.Tables(0).Merge(dtsThis.Tables(0).Select("", "System_Description").CopyToDataTable())
                End If
              Else
                If dtsResult.Tables.Count = 0 Then dtsResult.Tables.Add(dtsThis.Tables(0).Clone())
              End If
            End If

          Catch ex As SqlException
            rObjMessage.MsgCode = "GetApplicationListByGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
          Finally
            conSQL.Close()
            conSQL.Dispose()
          End Try
        Next
      End If

    End If

    Return dtsResult

  End Function

  Public Shared Function GetConnStrByADAccount(ByVal rStrCompanyCode As String, ByVal rStrADAccount As String, ByRef rObjMessage As MessageObject) As ArrayList

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                      ---
    '-----------------------------------------------------------------------------------------
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    'Dim conSQL As SqlConnection
    'Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim dtsResult As DataSet = New DataSet
    'Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""
    Dim strEmpID As String = ""
    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing
    Dim lstConnString As ArrayList = New ArrayList



    If lstUAMWebServicesInstances.Count > 0 Then

      For Each strInstances In lstUAMWebServicesInstances

        strConnStr = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances)))
        lstConnString.Add(strInstances & ": " & strConnStr)
        'objEmployee = EmployeeManager.GetEmployeeByADAccount(rStrADAccount, strConnStr, rObjMessage)
        'If objEmployee IsNot Nothing Then
        '  strEmpID = objEmployee.Employee_ID
        '  If strEmpID <> "" Then Exit For
        'End If
      Next


    End If


    Return lstConnString

  End Function

  Public Shared Sub GetSystemDeactivationList(ByVal rStrEmpID As String, ByVal rStrSystemDesc As String, ByRef rDtsResult As DataSet)

    Dim objEmployee As Employee = EmployeeManager.GetEmployee(rStrEmpID, Nothing)
    If objEmployee Is Nothing Then objEmployee = New Employee()

    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")



    Dim dt As DataTable = Nothing
    If rDtsResult.Tables.Count = 0 Then
      dt = New DataTable()
      dt.Columns.Add("System_Description")
      'dt.Columns.Add("System_Code")
      dt.Columns.Add("System_Type")
      dt.Columns.Add("System_Add")
      dt.Columns.Add("System_Group")
      dt.Columns.Add("System_Icon")
      rDtsResult.Tables.Add(dt)
    End If
    If rDtsResult.Tables.Count > 0 Then dt = rDtsResult.Tables(0)



    For Each strInstances In lstUAMWebServicesInstances
      Dim strConnStr As String

      strConnStr = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances)))

      Dim lstSystem As List(Of SystemDeactivate) = SystemDeactivateManager.GetSystemDeactivates(strConnStr, rStrSystemDesc, "", "", GeneralManager.GetStatusActive, Nothing, "")
      Dim lstResult As New List(Of String)
      For Each objSystem As SystemDeactivate In lstSystem
        Dim strExceptionList As String = "DistributionList,ICTS"
        ' -- Distribution list is not an application, need to be excluded from the list
        ' -- ICTS is included in this list for email notification. Will be listed under Master System
        If strExceptionList.Contains(objSystem.System_Template) Then Continue For
        If objSystem.System_Description.Contains("UAM") Then Continue For '-- UAM will be included under Master System
        If objSystem.System_Description.Contains("User Management") Then Continue For '-- UM will be included under Master System
        If objSystem.System_Description.Contains("GIMS") Then Continue For '-- GIMS is part of UM

        Dim objMessage As MessageObject = New MessageObject()
        Dim blnFoundEmp As Boolean = SystemDeactivateDB.CheckEmployeeSystemAccount(objSystem, rStrEmpID, objMessage)
        If blnFoundEmp Then
          ', objSystem.System_Code
          Dim dtSystem As DataTable = New DataTable
          dtSystem.Columns.Add("System_Description")
          'dtSystem.Columns.Add("System_Code")
          dtSystem.Columns.Add("System_Type")
          dtSystem.Columns.Add("System_Add")
          dtSystem.Columns.Add("System_Group")
          dtSystem.Columns.Add("System_Icon")

          'Dim blnSame As Boolean = False
          'For Each drRow As DataRow In dt.Rows
          '  If drRow("System_Description") = objSystem.System_Description Then
          '    blnSame = True
          '    Exit For
          '  End If
          'Next
          'If blnSame = False Then
          Dim values() As Object = {objSystem.System_Description, objSystem.System_Type, objSystem.System_Add, objSystem.System_GroupCode, objSystem.System_Icon}
          ' dt.Rows.Add(values)
          dtSystem.Rows.Add(values)
          dt.Merge(dtSystem)
          'End If

        End If

      Next
    Next



  End Sub

  Protected Shared Function GetLocationList(ByVal strConnString As String, ByVal strSite As String, ByVal rObjMessage As MessageObject) As List(Of EmployeeLocation)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
    '-----------------------------------------------------------------------------------------

    Dim objEmployeeLocation As EmployeeLocation
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(strConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "WITH child(Location_ID, Description) "
      strSQL = strSQL & "AS( "
      strSQL = strSQL & "     SELECT Location_ID, Description "
      strSQL = strSQL & "     FROM Master_EmployeeLocation "
      'strSQL = strSQL & "     WHERE Parent_ID in (Select Location_ID from Master_EmployeeLocation where Description = @location_description) "
      strSQL = strSQL & "     WHERE Parent_ID in ( @location_description) "
      strSQL = strSQL & "       And Is_Active = 1 "
      strSQL = strSQL & "   UNION ALL "
      strSQL = strSQL & "     SELECT e.Location_ID, e.Description "
      strSQL = strSQL & "     FROM child JOIN Master_EmployeeLocation e ON child.Location_ID = e.Parent_ID "
      strSQL = strSQL & "     WHERE e.Is_Active = 1 "
      strSQL = strSQL & "), "
      strSQL = strSQL & " a AS ( "
      strSQL = strSQL & "   select * from child "
      strSQL = strSQL & ") "
      strSQL = strSQL & "SELECT * from a "
      strSQL = strSQL & "union "
      strSQL = strSQL & "Select Location_ID, Description from Master_EmployeeLocation where Location_ID in ( @location_description) "
      'strSQL = strSQL & "Select Location_ID, Description from Master_EmployeeLocation where Location_ID in (Select Location_ID from Master_EmployeeLocation where Description = @location_description) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@location_description", SqlDbType.VarChar).Value = IIf(strSite Is Nothing, DBNull.Value, strSite)


      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objEmployeeLocation = New EmployeeLocation()

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_ID")).Equals(DBNull.Value)) Then objEmployeeLocation.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Location_ID")).ToString
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then objEmployeeLocation.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))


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

    Return Nothing
  End Function

  Protected Shared Function GetEmployeeUAMInstanceName(strInstance As String) As String()
    'Static lstUAMSiteMap As Dictionary(Of String, String) = Nothing

    ''get mapping of UAM Site
    'If lstUAMSiteMap Is Nothing Then
    '  lstUAMSiteMap = New Dictionary(Of String, String)()
    Dim strUAMSiteMap = GeneralManager.Items("UAM_SITE_MAP") 'UAM SG=ICOF-,MMH-,MXM-,ISC-,IS-|UAM Malaysia=ICOF,MM,MMOF|UAM Vietnam=IVN-|UAM Europe=CAMP-,CAMP-T,IGER-,IMBI-,MCB-,MCS-,MIB-,MIB-T,MSCH-,MSCH-T

    Dim arrUAMSiteMap = strUAMSiteMap.Split("|")
    For Each strItem In arrUAMSiteMap
      Dim arr1 = strItem.Split("=")
            If arr1(0).Replace(" ", "_").ToUpper = strInstance.ToUpper Or (strInstance = "UAM" And arr1(0) = "UAM SG") Or (strInstance = "UAM" And arr1(0) = "UAM_SG") Then
                Dim arr2 = arr1(1).Split(",")
                Return arr2
            End If
        Next
    'End If

    Return Nothing
  End Function


  Protected Shared Function GetUAMInstanceNameByEmployeeCode(strEmployeeCode As String) As String

    ''get mapping of UAM Site based on EmployeeID
    '"UserAccessManagement2=ICOF-,MMH-"
    Dim strUAMSiteMap = GeneralManager.Items("UAM_SITE_MAP") 'UAM SG=ICOF-,MMH-,MXM-,ISC-,IS-|UAM Malaysia=ICOF,MM,MMOF|UAM Vietnam=IVN-|UAM Europe=CAMP-,CAMP-T,IGER-,IMBI-,MCB-,MCS-,MIB-,MIB-T,MSCH-,MSCH-T
    Dim strInstance As String = ""
    Dim arrUAMSiteMap = strUAMSiteMap.Split("|")
    For Each strItem In arrUAMSiteMap
      Dim arr1 = strItem.Split("=")
      Dim arr2 = arr1(1).Split(",")
      For Each strItemPrefix In arr2
        If strEmployeeCode.Contains(strItemPrefix) Then
          strInstance = arr1(0)
                    If strInstance = "UAM SG" Or strInstance = "UAM_SG" Then
                        strInstance = "UAM"
                    End If
                    Return strInstance
        End If
      Next
    Next

    Return Nothing
  End Function

  Public Shared Function GetEmployeeDataByADAccount(ByVal rStrADAccount As String, ByRef rObjMessage As MessageObject) As DataSet
    'Pass in parameter à Window Login User
    'Return Information à Name, Company, Department Name
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    Dim strEmpID As String = ""
    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing

    For Each strInstances In lstUAMWebServicesInstances

      strConnStr = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances)))

      objEmployee = EmployeeManager.GetEmployeeByADAccount(rStrADAccount, strConnStr, rObjMessage)
      If objEmployee IsNot Nothing Then
        strEmpID = objEmployee.Employee_ID
        If strEmpID <> "" Then Exit For
      End If
    Next
    Return Nothing
  End Function

  Public Shared Function GetAllEmployeeData(ByVal rStrCompanyCode As String, ByVal rStrSite As String, ByVal rStrName As String, ByVal rStrCompany As String, ByVal rStrDepartment As String, ByVal rStrHODOnly As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds application list by system group.                          ---
    '-----------------------------------------------------------------------------------------
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
    'If rStrSite <> "" Then strUAMWebServicesInstances = rStrSite
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim dtsResult As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing

    Dim strConsolidatedSystem As String = GeneralManager.GetUAMWebServicesConsolidatedSystem
    Dim lstConsolidatedSystem As String() = strConsolidatedSystem.Split(",")
    Dim i As Integer = 0
    If lstUAMWebServicesInstances.Count > 0 Then
      For Each strInstances In lstUAMWebServicesInstances
        'Dim arrEmpCode As String() = GetEmployeeUAMInstanceName(strInstances)
        'If arrEmpCode Is Nothing Then Continue For
        Dim ItemConfig As Dictionary(Of String, String) = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode, Nothing)

        Dim arrEmpCode As String() = GetEmployeeUAMInstanceName(strInstances)
        If arrEmpCode Is Nothing Then Continue For

        Dim lstLocationCode As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim objEmployeeLocation As EmployeeLocation

        If ItemConfig.Item("EMPLOYEE_LOCATION_MASTER") Then
          lstLocationCode = GetLocationList(GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances))), rStrSite, rObjMessage)
        Else
          If rStrSite <> "" Then
            objEmployeeLocation = New EmployeeLocation
            objEmployeeLocation.Location_ID = rStrSite
            objEmployeeLocation.Description = rStrSite
            lstLocationCode.Add(objEmployeeLocation)
          End If

        End If



        dtsThis = New DataSet

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances))))
        conSQL.Open()

        Try

          sqlCmd = New SqlCommand()
          sqlCmd.Connection = conSQL
          strSQL = ""
          strSQL = strSQL & "select a.Emp_ID, a.Emp_Name, b.OrgStruct_Description, c.Dept_Description, "
          strSQL = strSQL & "       case a.Position_Type when 'HOD' then 'Y' else 'N' end as HOD,   "
          If GeneralManager.GetEmployeeLocationMaster Then
            strSQL = strSQL & "       d.Description as Location,  "
          Else
            strSQL = strSQL & "       a.Location,  "
          End If
          strSQL = strSQL & "       isnull((Select Top 1 e.Email From Employee_Email e "
          strSQL = strSQL & "       WHERE e.Company_Code = a.company_code and a.Emp_ID = e.Emp_ID "
          strSQL = strSQL & "       ORDER BY [Primary] DESC, e.Email asc),'') as Email, "
          strSQL = strSQL & "        Ext_Number, DID_Number, isnull(Phone_Number,'') as Mobile_Number  "
          strSQL = strSQL & "from Employee_Head as a "
          strSQL = strSQL & "         LEFT JOIN OrgStruct_Head as b on a.OrgStruct_Code = b.OrgStruct_Code "
          strSQL = strSQL & "         LEFT JOIN OrgStruct_Dept as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Dept_Code = c.Dept_Code "
          strSQL = strSQL & "         LEFT JOIN Master_EmployeeLocation as d ON d.Location_ID = a.Location_Code  "
                    strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
                    strSQL = strSQL & " and  (b.LocalOperation_Company = 'Y') "
                    strSQL = strSQL & " and   (a.Emp_Name       like @emp_name) "
          strSQL = strSQL & " and   (b.OrgStruct_Description     like @company) "
          strSQL = strSQL & " and   (c.Dept_Description    like @department) "
          strSQL = strSQL & " and  a.Status = @status_active "
          If rStrHODOnly = GeneralManager.GetYesCode Then
            strSQL = strSQL & " and   (a.Position_Type    ='HOD' ) "
          End If
          If arrEmpCode IsNot Nothing Then
            strSQL = strSQL & " and ( "
            For i = 0 To arrEmpCode.Count - 1
              If i = 0 Then
                strSQL = strSQL & " a.Emp_ID like @emp_id_code" & i.ToString & " "
              Else
                strSQL = strSQL & " or a.Emp_ID like @emp_id_code" & i.ToString & " "
              End If
            Next
            strSQL = strSQL & " ) "

          End If

          If ItemConfig.Item("EMPLOYEE_LOCATION_MASTER") And lstLocationCode.Count > 0 Then
            strSQL = strSQL & " and ( "
            For i = 0 To lstLocationCode.Count - 1
              If i = 0 Then
                strSQL = strSQL & " a.Location_Code like @location_code" & i.ToString & " "
              Else
                strSQL = strSQL & " or a.Location_Code like @location_code" & i.ToString & " "
              End If
            Next
            strSQL = strSQL & " ) "
          Else
            If rStrSite <> "" Then
              strSQL = strSQL & "   and    a.Location = @location  "
            End If

          End If



          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
          sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrName & "%")
          sqlCmd.Parameters.AddWithValue("@company", "%" & rStrCompany & "%")
          sqlCmd.Parameters.AddWithValue("@department", "%" & rStrDepartment & "%")
          If arrEmpCode IsNot Nothing Then
            For i = 0 To arrEmpCode.Count - 1
              sqlCmd.Parameters.AddWithValue("@emp_id_code" & i.ToString, arrEmpCode(i) & "%")
            Next
          End If

          sqlCmd.Parameters.AddWithValue("@location", rStrSite)
          For i = 0 To lstLocationCode.Count - 1
              sqlCmd.Parameters.AddWithValue("@location_code" & i.ToString, lstLocationCode(i).Location_ID)
            Next


          sqlAdapter = New SqlDataAdapter(sqlCmd)
          sqlAdapter.Fill(dtsThis)

          If dtsThis.Tables.Count > 0 Then
            If dtsThis.Tables(0).Rows.Count > 0 Then
              If dtsResult.Tables.Count = 0 Then
                dtsResult.Tables.Add(dtsThis.Tables(0).Select("", "Emp_ID").CopyToDataTable())
                dtsResult.Tables(0).PrimaryKey = New DataColumn() {dtsResult.Tables(0).Columns(0)}
              Else

                dtsResult.Tables(0).Merge(dtsThis.Tables(0).Select("", "Emp_ID").CopyToDataTable())
              End If
            Else
              If dtsResult.Tables.Count = 0 Then dtsResult.Tables.Add(dtsThis.Tables(0).Clone())
            End If
          End If

        Catch ex As SqlException
          rObjMessage.MsgCode = "GetAllEmployeeData"
          rObjMessage.MsgType = "E"
          rObjMessage.MsgNumber = ex.Number
          Throw
        Finally
          conSQL.Close()
          conSQL.Dispose()
        End Try
      Next
    End If


    Return dtsResult

  End Function



  Public Shared Function GetAllCompanyDepartment(ByVal rStrCompanyCode As String, ByVal rStrSite As String, ByVal rStrCompany As String, ByVal rStrDepartment As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Company Department                          ---
    '-----------------------------------------------------------------------------------------
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
    If rStrSite <> "" Then strUAMWebServicesInstances = rStrSite
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim dtsResult As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing

    Dim strConsolidatedSystem As String = GeneralManager.GetUAMWebServicesConsolidatedSystem
    Dim lstConsolidatedSystem As String() = strConsolidatedSystem.Split(",")
    Dim i As Integer = 0
    If lstUAMWebServicesInstances.Count > 0 Then
      For Each strInstances In lstUAMWebServicesInstances
        Dim arrEmpCode As String() = GetEmployeeUAMInstanceName(strInstances)
        If arrEmpCode Is Nothing Then Continue For

        dtsThis = New DataSet

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances))))
        conSQL.Open()

        Try

          sqlCmd = New SqlCommand()
          sqlCmd.Connection = conSQL
          strSQL = ""
          strSQL = strSQL & "select a.OrgStruct_Code, a.OrgStruct_Description, a.Short_Name, b.Dept_Code, b.Dept_Description  "
          strSQL = strSQL & "from OrgStruct_Head a "
          strSQL = strSQL & "         LEFT JOIN OrgStruct_Dept b on a.OrgStruct_Code = b.OrgStruct_Code "
          strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
          strSQL = strSQL & " and   (a.OrgStruct_Description   = @company or @company is null) "
          strSQL = strSQL & " and   (b.Dept_Description    like @department) "
          strSQL = strSQL & " and  a.Status = @status_active "
          strSQL = strSQL & " and  b.Status = @status_active "
          strSQL = strSQL & " and a.Orgstruct_Code in ( "
          strSQL = strSQL & "     Select OrgStruct_Code from Employee_Head "
          strSQL = strSQL & "     Where 1=0 "
          For i = 0 To arrEmpCode.Count - 1
            strSQL = strSQL & " or Emp_ID like @emp_id_code" & i.ToString & " "
          Next
          strSQL = strSQL & " ) "

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
          sqlCmd.Parameters.AddWithValue("@company", IIf(rStrCompany = "", DBNull.Value, rStrCompany))
          sqlCmd.Parameters.AddWithValue("@department", "%" & rStrDepartment & "%")
          For i = 0 To arrEmpCode.Count - 1
            sqlCmd.Parameters.AddWithValue("@emp_id_code" & i.ToString, arrEmpCode(i) & "%")
          Next


          sqlAdapter = New SqlDataAdapter(sqlCmd)
          sqlAdapter.Fill(dtsThis)

          If dtsThis.Tables.Count > 0 Then
            If dtsThis.Tables(0).Rows.Count > 0 Then
              If dtsResult.Tables.Count = 0 Then
                dtsResult.Tables.Add(dtsThis.Tables(0).Select("", "OrgStruct_Code").CopyToDataTable())
                dtsResult.Tables(0).PrimaryKey = New DataColumn() {dtsResult.Tables(0).Columns(0), dtsResult.Tables(0).Columns(3)}
              Else

                dtsResult.Tables(0).Merge(dtsThis.Tables(0).Select("", "OrgStruct_Code").CopyToDataTable())
              End If
            Else
              If dtsResult.Tables.Count = 0 Then dtsResult.Tables.Add(dtsThis.Tables(0).Clone())
            End If
          End If

        Catch ex As SqlException
          rObjMessage.MsgCode = "GetAllCompanyDepartment"
          rObjMessage.MsgType = "E"
          rObjMessage.MsgNumber = ex.Number
          Throw
        Finally
          conSQL.Close()
          conSQL.Dispose()
        End Try
      Next
    End If


    Return dtsResult

  End Function


  Public Shared Function GetEmployeeDetailList(dtEmpID As DataTable, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. For RCS with bank account info (create bank file through RCS)                        ---
    '-----------------------------------------------------------------------------------------
    GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)
    Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
    'If rStrSite <> "" Then strUAMWebServicesInstances = rStrSite
    Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim dtsResult As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    Dim strConnStr As String = ""
    Dim objEmployee As Employee = Nothing

    Dim i As Integer = 0

    For i = 0 To dtEmpID.Rows.Count - 1
      Dim strEmpID As String = dtEmpID.Rows(i).Item("EmpID")
      Dim strUAMInstance As String = ""
      If strEmpID <> "" Then
        strUAMInstance = GetUAMInstanceNameByEmployeeCode(strEmpID)
        If strUAMInstance <> "" Then
          dtsThis = New DataSet
                    Dim strUAMInstance_AppConfig = strUAMInstance.Replace("UAM ", "UAM_")
                    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strUAMInstance_AppConfig), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strUAMInstance_AppConfig), DeploymentManager.DeploymentConfiguration("DB_USERID", strUAMInstance_AppConfig), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strUAMInstance_AppConfig))))
                    conSQL.Open()

          Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            strSQL = ""
            strSQL = strSQL & " select a.Emp_ID, a.Emp_Name, a.BankAccount_Name, c.Bank_Code, c.Bank_Short_Name,  b.Branch_Code, b.Branch_Description, b.Swift_Code, "
            strSQL = strSQL & "      a.BankAccount_No, d.OrgStruct_Description, d.Short_Name, e.Dept_Description   "
            strSQL = strSQL & " from Employee_Head as a "
            strSQL = strSQL & "       LEFT JOIN Master_BankBranch as b ON a.BankAccount_BranchCode = b.Branch_Code and a.BankAccount_ACHBranchCode = b.ACHBranch_Code and a.BankAccount_BankCode = b.Bank_Code "
            strSQL = strSQL & "       LEFT JOIN Master_Bank as c ON b.Bank_Code = c.Bank_Code "
            strSQL = strSQL & "       LEFT JOIN OrgStruct_head as d on d.OrgStruct_Code = a.OrgStruct_Code  "
            strSQL = strSQL & "       LEFT JOIN OrgStruct_Dept as e on e.Dept_Code = a.Dept_Code and e.OrgStruct_Code = a.OrgStruct_Code "
            strSQL = strSQL & " Where a.Emp_ID = @emp_id_code "
            'strSQL = strSQL & "    and  a.Status = @status_active "

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@emp_id_code", strEmpID)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            If dtsThis.Tables.Count > 0 Then
              If dtsThis.Tables(0).Rows.Count > 0 Then
                If dtsResult.Tables.Count = 0 Then
                  dtsResult.Tables.Add(dtsThis.Tables(0).Select("", "Emp_ID").CopyToDataTable())
                  dtsResult.Tables(0).PrimaryKey = New DataColumn() {dtsResult.Tables(0).Columns(0)}
                Else

                  dtsResult.Tables(0).Merge(dtsThis.Tables(0).Select("", "Emp_ID").CopyToDataTable())
                End If
              Else
                If dtsResult.Tables.Count = 0 Then dtsResult.Tables.Add(dtsThis.Tables(0).Clone())
              End If
            End If

          Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeDetailList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
          Finally
            conSQL.Close()
            conSQL.Dispose()
          End Try

        End If
      End If
    Next

    Return dtsResult

  End Function


End Class
