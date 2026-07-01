Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Linq
Imports System.Globalization

Public Class EmployeeManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetEmployees(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String, ByVal rStrOrgStructShortName As String, ByVal rStrStatus As String, ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String, ByVal rStrJoinedDateTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployees(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrPseudoID, rStrOrgStructShortName, rStrStatus, rStrReportingTo, rStrHODID, rStrJoinedDateFrom, rStrJoinedDateTo, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeesByDepartment(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeesByDepartment(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDepartmentCode, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeesByPseudoID(ByVal rStrPseudoID As String, ByRef rObjMessage As MessageObject) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeesByPseudoID(GeneralManager.GetCurrentCompanyCode, rStrPseudoID, rObjMessage)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeList(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrOrgStructShortName As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee List for Popup.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeeList(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrOrgStructShortName, rStrEmail, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function


  Public Shared Function GetSYS_EmployeeHeadStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetSYS_EmployeeHeadStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployee(ByVal rStrCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployee(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrConnString, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function


  Public Shared Function GetEmployee(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = GetEmployee(rStrCode, GeneralManager.GetConnectionString, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeByReportingTo(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployeeByReportingTo(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objEmployee Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeReportingTo(ByVal rStrEmpID As String, ByVal rStrReportingToID As String, ByRef rObjMessage As MessageObject) As Boolean
    Dim blnFlag As Boolean = False
    Try
      rObjMessage = New MessageObject()
      blnFlag = EmployeeDB.GetEmployeeReportingTo(GeneralManager.GetCurrentCompanyCode, rStrEmpID, rStrReportingToID, rObjMessage)
      Return blnFlag
    Catch ex As Exception
      Return blnFlag
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeHOD(ByVal rStrEmpID As String, ByVal rStrHODID As String, ByRef rObjMessage As MessageObject) As Boolean
    Dim blnFlag As Boolean = False
    Try
      rObjMessage = New MessageObject()
      blnFlag = EmployeeDB.GetEmployeeHOD(GeneralManager.GetCurrentCompanyCode, rStrEmpID, rStrHODID, rObjMessage)
      Return blnFlag
    Catch ex As Exception
      Return blnFlag
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeHOD_Requester(ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As String
    Dim strHOD As String = ""
    Try
      Dim objEmployee As Employee
      'Dim objReportingTo As Employee
      objEmployee = EmployeeManager.GetEmployee(rStrEmpID, rObjMessage)
      If objEmployee IsNot Nothing Then
        'If objEmployee.Employee_ID = GeneralManager.GetCurrentUserID Then
        '  objReportingTo = EmployeeManager.GetEmployee(objEmployee.HOD_ID, rObjMessage)
        'Else
        '  objReportingTo = EmployeeManager.GetEmployee(objEmployee.ReportingTo_ID, rObjMessage)
        'End If

        'If objReportingTo IsNot Nothing Then
        strHOD = objEmployee.HOD_ID
        'End If
      End If
      Return strHOD
    Catch ex As Exception
      Return strHOD
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeInformation(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployeeInformation(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeObjectProperty() As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = New Employee()
    objEmployee.Section_ID = "EMPLOYEEHEAD"

    Return objEmployee

  End Function

  Public Shared Function GetEmployeeCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets Employee audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetEmployeeCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      objEmployee.Creation_Date = Format(Convert.ToDateTime(objEmployee.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objEmployee.LastUpdated_Date = Format(Convert.ToDateTime(objEmployee.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateEmployee(ByVal rObjEmployee As Employee) As MessageObject
    Dim objMessage As MessageObject = Nothing

    Try
      objMessage = New MessageObject()
      objMessage = InsertUpdateEmployee(rObjEmployee, GeneralManager.GetConnectionString)
      Return objMessage
    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateEmployee(ByVal rObjEmployee As Employee, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objExistingEmployee As Employee = New Employee()
    Dim objEmployee As Employee = New Employee()
    Dim objuser As User = Nothing
    Dim objTelpExt As TelephoneNumber = New TelephoneNumber()

    Try

      objMessage = New MessageObject()
      'rObjEmployee.Employee_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjEmployee.Employee_Code), rObjEmployee.Employee_Code)
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID

      If rObjEmployee.Action = "UPDATE" Then
        objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)
        If objExistingEmployee Is Nothing Then objExistingEmployee = New Employee()
      End If

      '''''''
      Call EmployeeDB.InsertUpdateEmployee(rObjEmployee, rStrConnString, objMessage)
      '''''''

      'If rObjEmployee.Action = "UPDATE" Then 
      objMessage = InsertUpdateEmployeeOtherAction(rObjEmployee, objExistingEmployee)

      '--- release lock
      If (rObjEmployee.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjEmployee.Company_Code
        objLocking.Section_ID = GetEmployeeObjectProperty().Section_ID
        objLocking.Record_ID = rObjEmployee.Employee_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, rStrConnString, objMessage)
      End If
      '--- end of releasing lock
      objMessage.ReturnKey = rObjEmployee.Employee_ID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateEmployeeWrapper(ByVal rObjEmployee As Employee, ByVal rObjExistingEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objEmployee As Employee = New Employee()
    Dim objuser As User = Nothing
    Dim objTelpExt As TelephoneNumber = New TelephoneNumber()

    Try

      objMessage = New MessageObject()
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID

      If rObjExistingEmployee Is Nothing Then rObjExistingEmployee = New Employee()

      objMessage = EmployeeManager.InsertUpdateEmployee(rObjEmployee, GeneralManager.GetConnectionString)

      If objMessage.MsgNumber = 0 Then
        'get newly updated data from db
        objEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)

        objEmployee.Action = rObjEmployee.Action
        ''''''' email notification  
        If rObjEmployee.Action = "UPDATE" Then
          '"EMHD017"  - IT Group (to update email) 
          If rObjEmployee.Status = GeneralManager.GetStatusPending And (UserManager.GetIsRestrictedAccess("EMHD017", True)) = False Then
            EmployeeManager.SendEmailToHRNotification(objEmployee, rObjExistingEmployee, GeneralManager.GetGroupIT)
            '"EMHD016" - Admin Group (to update ext) 
          ElseIf rObjEmployee.Status = GeneralManager.GetStatusPending And (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False Then
            EmployeeManager.SendEmailToHRNotification(objEmployee, rObjExistingEmployee, GeneralManager.GetGroupADMIN)
            'HR update employee status to active
          ElseIf rObjEmployee.Status = GeneralManager.GetStatusActive And rObjExistingEmployee.Status = GeneralManager.GetStatusPending Then
            SendEmailToSupervisorNotification(objEmployee, rObjExistingEmployee)
          ElseIf rObjEmployee.Status <> GeneralManager.GetStatusInactive Then
            SendEmailEmployeeNotification(objEmployee, rObjExistingEmployee)
          End If

        Else 'new employee
          SendEmailEmployeeNotification(objEmployee, rObjExistingEmployee)
        End If
        ''''''' end email notification  

      End If

      objMessage.ReturnKey = rObjEmployee.Employee_ID
      Return objMessage
    Catch ex As SqlException
      objMessage.ReturnKey = rObjEmployee.Employee_ID
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateEmployeeOtherAction(ByVal rObjEmployee As Employee, ByVal rObjExistingEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = New MessageObject()
    Dim objuser As User = Nothing
    Dim objTelpExt As TelephoneNumber = New TelephoneNumber()

    Try
      If rObjExistingEmployee Is Nothing Then rObjExistingEmployee = New Employee()

      If rObjEmployee.Action = "UPDATE" And rObjEmployee.Status = GeneralManager.GetStatusActive Then
        'caroline added below on 6 Jan 2014 - related with Exit Clearance
        If rObjEmployee.PhysicalLast_Date <> "" Then
          If rObjExistingEmployee.PhysicalLast_Date = "" Then
            objMessage = ExitClearanceManager.InsertUpdateExitClearance(rObjEmployee, "INSERT")
          Else
            objMessage = ExitClearanceManager.InsertUpdateExitClearance(rObjEmployee, "UPDATE")
          End If
        Else
          If rObjExistingEmployee.PhysicalLast_Date <> "" Then
            objMessage = ExitClearanceManager.DeleteExitClearance(rObjEmployee)
          End If
        End If

        If rObjEmployee.Ext_Number <> rObjExistingEmployee.Ext_Number Then
          If rObjEmployee.Ext_Number IsNot Nothing And rObjEmployee.Ext_Number <> "" Then
            objTelpExt.Ext_No = rObjEmployee.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
          End If
          If rObjExistingEmployee.Ext_Number IsNot Nothing And rObjExistingEmployee.Ext_Number <> "" And rObjExistingEmployee.Status <> GeneralManager.GetStatusInactive Then
            objTelpExt.Ext_No = rObjExistingEmployee.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
          End If
        End If
      ElseIf rObjEmployee.Action = "UPDATE" And (rObjEmployee.Status = GeneralManager.GetStatusPending Or rObjEmployee.Status = GeneralManager.GetStatusActive) Then
        If rObjEmployee.Ext_Number <> rObjExistingEmployee.Ext_Number Then
          If rObjEmployee.Ext_Number IsNot Nothing And rObjEmployee.Ext_Number <> "" Then
            objTelpExt.Ext_No = rObjEmployee.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
          End If
          If rObjExistingEmployee.Ext_Number IsNot Nothing And rObjExistingEmployee.Ext_Number <> "" Then
            objTelpExt.Ext_No = rObjExistingEmployee.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
          End If
        End If
      ElseIf rObjEmployee.Action = "UPDATE" And rObjEmployee.Status = GeneralManager.GetStatusInactive Then
        If rObjExistingEmployee.Ext_Number IsNot Nothing And rObjExistingEmployee.Ext_Number <> "" Then
          objTelpExt.Ext_No = rObjExistingEmployee.Ext_Number
          objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
          TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
        End If
      ElseIf rObjEmployee.Action = "INSERT" Then
        If rObjEmployee.Ext_Number IsNot Nothing And rObjEmployee.Ext_Number <> "" Then
          objTelpExt.Ext_No = rObjEmployee.Ext_Number
          objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
          TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
        End If
      End If

      Return objMessage
    Catch ex As SqlException

      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployee(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call EmployeeDB.DeleteEmployee(rObjEmployee, objMessage)
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjEmployee.Company_Code
      objLocking.Section_ID = GetEmployeeObjectProperty().Section_ID
      objLocking.Record_ID = rObjEmployee.Employee_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetSYS_EmployeeHeadStatusList() As DataSet

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = EmployeeDB.GetSYS_EmployeeHeadStatusList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function IsHODInUsed(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Employee record.                                           ---
    '-----------------------------------------------------------------------------------------

    IsHODInUsed = False

    Try

      rObjMessage = New MessageObject()
      IsHODInUsed = EmployeeDB.IsHODInUsed(rStrEmployeeID, rObjMessage)
    Catch ex As Exception

      Throw
    End Try

  End Function

  Public Shared Function UpdateEmployeeHOD(ByVal rStrEmployeeID As String, ByVal rStrHODID As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee HOD Updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Try

      objMessage = New MessageObject()

      Call EmployeeDB.UpdateEmployeeHOD(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrHODID, objMessage)

      Return objMessage
    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateEmployeeReportingTo(ByVal rStrEmployeeID As String, ByVal rStrReportingTo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee HOD Updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Try

      objMessage = New MessageObject()

      Call EmployeeDB.UpdateEmployeeReportingTo(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrReportingTo, objMessage)

      Return objMessage
    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


#End Region

#Region "Public Methods (Email Notification)"

  Public Shared Function CompareEmployee(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As List(Of String)
    Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld, _
           "Employee_ID", "Employee_Name", "Alias_Name", "Bank_Account_Name", "Joined_Date", "OrgStruct_Short_Name", "Department_Desc", "PositionType_Desc", _
           "Designation", "Ext_Number", "DID_Number", "ReportingTo_Name", "HOD_Name", "Location", _
           "AD_Account", "Email", "PhysicalLast_Date", "OfficialLast_Date", "Remarks", "Status_Desc")
  End Function


  Public Shared Function CompareEmployeeTransferImport(ByVal rObjEmployee As EmployeeTransferHistory, ByVal rObjEmployeeOld As EmployeeTransferHistory) As List(Of String)
    Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld, _
            "Department_Desc", "PositionType_Desc", _
           "Designation", "ReportingTo_Name", "HOD_Name")

  End Function


  Public Shared Function CompareEmployeeImport(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As List(Of String)
    Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld, _
           "Employee_ID", "Employee_Name", "Bank_Account_Name", "Joined_Date", "Department_Desc", "PositionType_Desc", _
           "Designation", "ReportingTo_Name", "HOD_Name", "OfficialLast_Date")

  End Function


  Public Shared Function GetRowColor(ByVal rLstFields As List(Of String), ByVal rStrField As String, ByVal rStrBackColor As String, ByVal rStrBackColor2 As String) As String
    Return IIf(rLstFields.Contains(rStrField), rStrBackColor, rStrBackColor2)
  End Function

  Public Shared Function GetHTMLEmployeeRow(ByVal rStrLabel As String, ByVal rStrOldValue As String, ByVal rStrNewValue As String, ByVal rStrBackColor As String, Optional ByVal blnShowPrev As Boolean = True) As String
    If blnShowPrev Then Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrOldValue & "</td><td width=250>" & rStrNewValue & "</td></tr>"
    Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrNewValue & "</td></tr>"
  End Function

  Public Shared Function GetHTMLEmployeeDetail(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee, ByVal rStrCultureCode As String, Optional ByVal blnShowPrev As Boolean = True) As String
    Dim strHtml As String = ""
    Dim strBackColor1 As String = "#fde783"
    Dim strBackColor2 As String = "white"
    Dim lstChanges As List(Of String) = Nothing

    If rObjEmployee Is Nothing Then Return strHtml.ToString()

    lstChanges = CompareEmployee(rObjEmployee, rObjEmployeeOld)


    strHtml = strHtml & "<br><b><u>" & GeneralManager.GetGlobalResourceObject("Caption", "EmployeeDetails", rStrCultureCode) & "</u></b><br><br>"
    strHtml = strHtml & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"
    If blnShowPrev Then
      strHtml = strHtml & "<tr style ='background-color:#f4d028;' ><th width=150 >" & GeneralManager.GetGlobalResourceObject("Caption", "Field", rStrCultureCode) & " </th> <th width=250>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", rStrCultureCode) & "</th> <th width=250>" & GeneralManager.GetGlobalResourceObject("Caption", "After", rStrCultureCode) & "</th></tr>"
    Else
      'strHtml = strHtml & "<tr style ='background-color:#f4d028;' ><th width=150 >Field</th> <th width=250>After</th></tr>"
    End If

    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "EmployeeID", rStrCultureCode), rObjEmployeeOld.Employee_ID, rObjEmployee.Employee_ID, GetRowColor(lstChanges, "Employee_ID", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "EmployeeName", rStrCultureCode), rObjEmployeeOld.Employee_Name, rObjEmployee.Employee_Name, GetRowColor(lstChanges, "Employee_Name", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "AliasName", rStrCultureCode), rObjEmployeeOld.Alias_Name, rObjEmployee.Alias_Name, GetRowColor(lstChanges, "Alias_Name", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "BankAccountName", rStrCultureCode), rObjEmployeeOld.Bank_Account_Name, rObjEmployee.Bank_Account_Name, GetRowColor(lstChanges, "Bank_Account_Name", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "JoinedDate", rStrCultureCode), rObjEmployeeOld.Joined_Date, rObjEmployee.Joined_Date, GetRowColor(lstChanges, "Joined_Date", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "CompanyName", rStrCultureCode), rObjEmployeeOld.OrgStruct_Short_Name, rObjEmployee.OrgStruct_Short_Name, GetRowColor(lstChanges, "OrgStruct_Short_Name", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Department", rStrCultureCode), rObjEmployeeOld.Department_Desc, rObjEmployee.Department_Desc, GetRowColor(lstChanges, "Department_Desc", strBackColor1, strBackColor2), blnShowPrev)
    'position type
    Dim strOldPositionType As String = ""
    Dim strNewPositionType As String = ""
    Dim dtPositionType As DataTable = MasterManager.GetMasterListActive("SYSPOSITIONTYPE").Tables(0)
    If dtPositionType IsNot Nothing Then
      strOldPositionType = (From row In dtPositionType.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployeeOld.PositionType_Code And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
      strNewPositionType = (From row In dtPositionType.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployee.PositionType_Code And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
    End If
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "PositionType", rStrCultureCode), strOldPositionType, strNewPositionType, GetRowColor(lstChanges, "PositionType_Desc", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Position", rStrCultureCode), rObjEmployeeOld.Designation, rObjEmployee.Designation, GetRowColor(lstChanges, "Designation", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Ext", rStrCultureCode), rObjEmployeeOld.Ext_Number, rObjEmployee.Ext_Number, GetRowColor(lstChanges, "Ext_Number", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "DID", rStrCultureCode), rObjEmployeeOld.DID_Number, rObjEmployee.DID_Number, GetRowColor(lstChanges, "DID_Number", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "ReportingTo", rStrCultureCode), rObjEmployeeOld.ReportingTo_Name, rObjEmployee.ReportingTo_Name, GetRowColor(lstChanges, "ReportingTo_Name", strBackColor1, strBackColor2), blnShowPrev)

    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "HOD", rStrCultureCode), rObjEmployeeOld.HOD_Name, rObjEmployee.HOD_Name, GetRowColor(lstChanges, "HOD_Name", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Location", rStrCultureCode), rObjEmployeeOld.Location, rObjEmployee.Location, GetRowColor(lstChanges, "Location", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", rStrCultureCode), rObjEmployeeOld.AD_Account, rObjEmployee.AD_Account, GetRowColor(lstChanges, "AD_Account", strBackColor1, strBackColor2), blnShowPrev)
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Email", rStrCultureCode), rObjEmployeeOld.Email, rObjEmployee.Email, GetRowColor(lstChanges, "Email", strBackColor1, strBackColor2), blnShowPrev)

    If rObjEmployee.OfficialLast_Date <> "" Or rObjEmployeeOld.OfficialLast_Date <> "" Then
      strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "OfficialLastDate", rStrCultureCode), rObjEmployeeOld.OfficialLast_Date, rObjEmployee.OfficialLast_Date, GetRowColor(lstChanges, "OfficialLast_Date", strBackColor1, strBackColor2), blnShowPrev)
    End If

    If rObjEmployee.PhysicalLast_Date <> "" Or rObjEmployeeOld.PhysicalLast_Date <> "" Then
      strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "PhysicalLastDate", rStrCultureCode), rObjEmployeeOld.PhysicalLast_Date, rObjEmployee.PhysicalLast_Date, GetRowColor(lstChanges, "PhysicalLast_Date", strBackColor1, strBackColor2), blnShowPrev)
    End If

    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Remarks", rStrCultureCode), rObjEmployeeOld.Remarks, rObjEmployee.Remarks, GetRowColor(lstChanges, "Remarks", strBackColor1, strBackColor2), blnShowPrev)
    'status desc
    Dim strOldStatusDesc As String = ""
    Dim strNewStatusDesc As String = ""
    Dim dtEmpStatus As DataTable = MasterManager.GetMasterListActive("SYSEMPLOYEEHEADSTATUS").Tables(0)
    If dtEmpStatus IsNot Nothing Then
      strOldStatusDesc = (From row In dtEmpStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployeeOld.Status And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
      strNewStatusDesc = (From row In dtEmpStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployee.Status And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
    End If
    strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Status", rStrCultureCode), strOldStatusDesc, strNewStatusDesc, GetRowColor(lstChanges, "Status_Desc", strBackColor1, strBackColor2), blnShowPrev)

    strHtml = strHtml & "</table>"


    Return strHtml
  End Function

  Public Shared Function SendEmailEmployeeNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim i As Integer

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    Dim strEmailNotification As String = GeneralManager.GetYesCode
    Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rObjEmployee.OrgStruct_Code, objMessage)
    If objOrgStruct IsNot Nothing Then
      strEmailNotification = objOrgStruct.Email_Notification
    End If
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateSubject")

    '--- Get the content of the Email template.
    If rObjEmployee.Action = "INSERT" Then
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeNewMessage")
    Else
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateMessage")
    End If

    If rObjEmployee.OfficialLast_Date <> rObjEmployeeOld.OfficialLast_Date Or rObjEmployee.PhysicalLast_Date <> rObjEmployeeOld.PhysicalLast_Date Then
      If rObjEmployee.OfficialLast_Date = "" Then
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationCancelSubject")
      Else
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationSubject")
      End If

      'don't send email if Enable_Resignation_Email = false
      If rObjEmployee.PhysicalLast_Date = "" Then
        If rObjEmployeeOld.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
      Else
        If rObjEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
      End If

    ElseIf rObjEmployee.OfficialLast_Date <> "" Or rObjEmployee.PhysicalLast_Date <> "" Then
      If rObjEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
    End If


    objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    Dim lstChanges As List(Of String) = CompareEmployee(rObjEmployee, rObjEmployeeOld)
    Dim strEmployeeEmail As String = GetEmployeeEmailRecipients(rObjEmployee.Employee_ID, objMessage)

    If strEmailNotification = GeneralManager.GetYesCode Then
      If rObjEmployee.Action = "INSERT" Then
        '--- Get the recepient
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupADMIN, objMessage)

        strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
        strEmailCC = strEmailCC & ";" & GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

      ElseIf rObjEmployee.Status = GeneralManager.GetStatusPending Then
        '--- Get the recepient
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupADMIN, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

        strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim

      ElseIf rObjEmployee.PhysicalLast_Date <> rObjEmployeeOld.PhysicalLast_Date Then

        strEmailCC = strEmailCC & ";" & strEmployeeEmail

        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

        '----- SUPERVISOR/DELEGATEE
        strEmailRecepient = strEmailRecepient & ";" & GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)

        '---- HOD if not same as REPORTING TO
        If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
          strEmailRecepient = strEmailRecepient & ";" & GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)
        End If

        Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
        For i = 0 To lstDelegatee.Count - 1
          strEmailRecepient = strEmailRecepient & ";" & GetEmployeeEmailRecipients(lstDelegatee(i).Delegatee_ID, objMessage)
        Next

      Else
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
        strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
      End If
    End If

    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
    strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
    If rObjEmployee.Action = "INSERT" Then
      strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetCultureCode)))
      strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetENLanguage).ToLower())
      strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetCultureCode))
    Else
      strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode)))
      strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage).ToLower())
      strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode))
    End If

    strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

    strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
    strEmailMessage = strEmailMessage.Replace("<EmployeeEmail>", strEmployeeEmail.Replace(";", ", "))
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If rObjEmployee.Status = GeneralManager.GetStatusPending Or rObjEmployee.Action = "INSERT" Then
      strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False))
      strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, False))
    Else
      strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage))
      strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode))
    End If



    If strEmailRecepient <> "" And lstChanges.Count > 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

    Return objMessage
  End Function

  Public Shared Function SendEmailToITLyncNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee, ByVal rStrGroup As String) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailITUpdateADAccountSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailITUpdateADAccountMessage")


    If GeneralManager.GetITOperationsEmail <> "" Then

      strEmailRecepient = GeneralManager.GetITOperationsEmail
      strEmailCC = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupIT, objMessage)

      'Replace the following with actual values
      strEmailSubject = strEmailSubject.Replace("<EmpID>", rObjEmployee.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<EmpName>", rObjEmployee.Employee_Name)
      strEmailMessage = strEmailMessage.Replace("<EmpID>", rObjEmployee.Employee_ID)
      strEmailMessage = strEmailMessage.Replace("<EmpName>", rObjEmployee.Employee_Name)
      If rObjEmployeeOld.AD_Account.Trim <> "" Then
        strEmailMessage = strEmailMessage.Replace("<ADAccount>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetENLanguage) & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", GeneralManager.GetENLanguage) & ": " & rObjEmployeeOld.AD_Account & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "After", GeneralManager.GetENLanguage) & ": " & rObjEmployee.AD_Account)
        strEmailMessage = strEmailMessage.Replace("<ADAccount2>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetCultureCode) & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", GeneralManager.GetCultureCode) & ": " & rObjEmployeeOld.AD_Account & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "After", GeneralManager.GetCultureCode) & ": " & rObjEmployee.AD_Account)

      Else

        strEmailMessage = strEmailMessage.Replace("<ADAccount>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetENLanguage) & ": " & rObjEmployee.AD_Account)
        strEmailMessage = strEmailMessage.Replace("<ADAccount2>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetCultureCode) & ": " & rObjEmployee.AD_Account)

      End If


    End If

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

    Return objMessage
  End Function

  Public Shared Function SendEmailToHRNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee, ByVal rStrGroup As String) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateFromGroupMessage")

    Dim lstChanges As List(Of String)
    lstChanges = CompareEmployee(rObjEmployee, rObjEmployeeOld)

    If lstChanges.Count > 0 Then

      If strEmailRecepient = "" Then
        strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
      Else
        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
      End If
      objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

      If strEmailCC = "" Then
        strEmailCC = EmployeeManager.GetEmployeeEmailByUserGroup(rStrGroup, objMessage)
      Else
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(rStrGroup, objMessage) & ";" & objCurrentUser.Email.Trim
      End If

      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
      strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

      'Replace the following with actual values
      strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
      strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Update", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Update", GeneralManager.GetCultureCode)))

      strEmailMessage = strEmailMessage.Replace("<group>", rStrGroup.Replace("GROUP", ""))
      strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False))
      strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, False))
      strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    End If

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

    Return objMessage
  End Function

  Public Shared Function SendEmailToSupervisorNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As MessageObject
    Dim objMessage As MessageObject = New MessageObject()

    '--- Get the from
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress

    '--- Get the subject
    Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailSupervisorNotificationSubject")

    '--- Get the content of the Email template.
    Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailSupervisorNotificationMessage")
    Dim strReportingTo As String = ""

    ''--- Get the recepient
    Dim strEmailRecipient As String = String.Empty

    Dim objSupervisor As Employee

    If rObjEmployee.ReportingTo_ID <> "" Then
      objSupervisor = GetEmployee(rObjEmployee.ReportingTo_ID, objMessage)
      If objSupervisor IsNot Nothing Then
        strReportingTo = objSupervisor.Employee_Name
        strEmailRecipient = strEmailRecipient & ";" & GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)
      End If
    End If

    '---- HOD if not same as REPORTING TO
    If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
      strEmailRecipient = strEmailRecipient & ";" & GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)
    End If

    Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
    For i = 0 To lstDelegatee.Count - 1
      strEmailRecipient = strEmailRecipient & ";" & GetEmployeeEmailRecipients(lstDelegatee(i).Delegatee_ID, objMessage)
    Next

    '--- Get current user and CC
    Dim objCurrentUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    Dim strEmailCC As String = objCurrentUser.Email

    strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

    strEmailMessage = strEmailMessage.Replace("<Supervisor>", strReportingTo)
    strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
    strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False))
    strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, False))
    strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

    Return objMessage
  End Function

  Public Shared Function SendExitReminderEmail(ByVal rIntDaysBefore As Integer, Optional ByVal rStrNow As String = "") As MessageObject

    '----(ei ei)
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strLimitedAdminEmail As String = ""
    Dim strAllAdminEmail As String = ""
    Dim strItemProviderEmail As String = ""
    Dim strHREmail As String = ""
    Dim i As Integer
    Dim j As Integer
    Dim intDaysBefore As Integer = 0

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    lstEmployee = EmployeeDB.GetEmployeesByPhysicalLastDate(GeneralManager.GetCurrentCompanyCode, rIntDaysBefore, objMessage, rStrNow)
    If lstEmployee.Count = 0 Then Return objMessage


    'LIMITED ADMIN

    '--- Prepare recepient list of LimitedAdmin  
    If strLimitedAdminEmail = "" Then
      strLimitedAdminEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    Else
      strLimitedAdminEmail = strLimitedAdminEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
    End If


    '---- ALLMODULES GROUP (UAM ADMINISTRATOR)
    If strAllAdminEmail = "" Then
      strAllAdminEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    Else
      strAllAdminEmail = strAllAdminEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
    End If


    '--- Prepare  list of ItemProvider  
    If strItemProviderEmail = "" Then
      strItemProviderEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    Else
      strItemProviderEmail = strItemProviderEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    End If
    If strItemProviderEmail = "" Then
      strItemProviderEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    Else
      strItemProviderEmail = strItemProviderEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
    End If
    If strItemProviderEmail = "" Then
      strItemProviderEmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    Else
      strItemProviderEmail = strItemProviderEmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
    End If

    '--- Prepare  list of HR
    If strAllAdminEmail = "" Then
      strHREmail = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    Else
      strHREmail = strHREmail & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    End If

    For i = 0 To lstEmployee.Count - 1
      Dim objEmployee As Employee = lstEmployee(i)


      strEmailRecepient = ""
      strEmailCC = ""

      '--- Get the subject
      strEmailSubject = Resources.Message.EmailExitReminderSubject
      strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmployee.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmployee.Employee_Name)

      '--- Sending  Supervisor & HOD
      Dim objUserEmail As User
      Dim lstEmail As List(Of Employee)
      '--- Get recipient from User_Head
      objUserEmail = UserManager.GetUser(objEmployee.ReportingTo_ID, objMessage)
      If objUserEmail Is Nothing Then
        '--- if not exists, get it from Employee_Head

        lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.ReportingTo_ID, objMessage, "")
        For j = 0 To lstEmail.Count - 1
          If lstEmail(j).Email.Trim <> "" Then
            If strEmailRecepient = "" Then
              strEmailRecepient = lstEmail(j).Email.Trim
            Else
              strEmailRecepient = strEmailRecepient & ";" & lstEmail(j).Email.Trim
            End If
          End If
        Next
      Else
        If strEmailRecepient = "" Then
          strEmailRecepient = objUserEmail.Email.Trim
        Else
          strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
        End If
      End If

      If objEmployee.ReportingTo_ID <> objEmployee.HOD_ID Then
        '--- Get recipient from User_Head
        objUserEmail = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUserEmail Is Nothing Then
          '--- if not exists, get it from Employee_Head
          lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.HOD_ID, objMessage, "")
          For j = 0 To lstEmail.Count - 1
            If lstEmail(j).Email.Trim <> "" Then
              If strEmailCC = "" Then
                strEmailCC = lstEmail(j).Email.Trim
              Else
                strEmailCC = strEmailCC & ";" & lstEmail(j).Email.Trim
              End If
            End If
          Next
        Else
          If strEmailCC = "" Then
            strEmailCC = objUserEmail.Email.Trim
          Else
            strEmailCC = strEmailCC & ";" & objUserEmail.Email.Trim
          End If
        End If

      End If

      Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(objEmployee.ReportingTo_ID, objMessage)
      For ii = 0 To lstDelegatee.Count - 1
        objUserEmail = UserManager.GetUser(lstDelegatee(ii).Delegatee_ID, objMessage)
        If objUserEmail.Email.Trim <> "" Then
          If strEmailRecepient = "" Then
            strEmailRecepient = objUserEmail.Email.Trim
          Else
            strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
          End If
        End If
      Next


      If strEmailRecepient = "" Then
        strEmailRecepient = strAllAdminEmail & ";" & strLimitedAdminEmail & ";" & strItemProviderEmail
      Else
        strEmailRecepient = strEmailRecepient & ";" & strAllAdminEmail & ";" & strLimitedAdminEmail & ";" & strItemProviderEmail
      End If

      If strEmailCC = "" Then
        strEmailCC = strHREmail
      Else
        strEmailCC = strEmailCC & ";" & strHREmail
      End If

      strEmailMessage = GetEmailMessage(GeneralManager.GetEmailNoForSupervisor, objEmployee, objMessage)
      If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)

      '--- Sending email to employee
      strEmailRecepient = objEmployee.Email
      strEmailCC = ""
      strEmailMessage = GetEmailMessage(GeneralManager.GetEmailNoForEmployee, objEmployee, objMessage)
      If strEmailRecepient <> "" Then
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)

        '---Update PhysicalLast_Reminder with email delivery status
        objEmployee.PhysicalLast_Reminder = GeneralManager.GetYesCode()
        objEmployee.Action = "UPDATE"
        EmployeeDB.UpdatePhysicalLastReminder(objEmployee, objMessage)
      End If
    Next

    Return objMessage
  End Function

  Private Shared Function GetHandoverItems(ByVal rObjEmployee As Employee, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As String
    Dim strHandoverItemDetail As String = ""
    Dim lstHandoverItemDetail As List(Of HandoverItem)
    lstHandoverItemDetail = HandoverItemManager.GetHandoverItemDetailsByEmployeeID(rObjEmployee.Employee_ID, rObjMessage, "")
    If lstHandoverItemDetail.Count > 0 Then
      strHandoverItemDetail = strHandoverItemDetail + "<table border='1' width='850px' bordercolor='BLACK' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;'> <th>" & GeneralManager.GetGlobalResourceObject("Caption", "Department", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Qty", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "IssuedDate", rStrCultureCode) & "</th></tr>"

      For Each objHandoverItem As HandoverItem In lstHandoverItemDetail
        strHandoverItemDetail = strHandoverItemDetail + "<tr><td><Department></td><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Date></td></tr>"
        strHandoverItemDetail = strHandoverItemDetail.Replace("<Department>", objHandoverItem.ItemProvider_Desc)
        strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
        strHandoverItemDetail = strHandoverItemDetail.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail = strHandoverItemDetail.Replace("<Date>", objHandoverItem.Status_Date)
      Next
      strHandoverItemDetail = strHandoverItemDetail + "</table><br><br>"
    Else
      strHandoverItemDetail = GeneralManager.GetGlobalResourceObject("Message", "GridNoRecord", rStrCultureCode) + ".<br><br>"
    End If

    Return strHandoverItemDetail
  End Function

  Private Shared Function GetCheckList(ByVal rStrExitClearanceSysNo As String, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As String
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = ExitClearanceDetailDB.GetExitClearanceChecklistDetails(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rStrCultureCode, rObjMessage)
    '--- Drawing checklist table
    Dim strPreviousDepartmentCode As String = "a"
    Dim strCurrentDepartmentCode As String = ""
    Dim blnSameDepartment As Boolean = False
    Dim intRowSpan As Integer = 1
    Dim strCheckList As String = ""

    strCheckList = "<table border='1' cellpadding='4' cellspacing='0' width='850px' bordercolor='BLACK'><tr style ='background-color:#f4d028;'><th style='width:'40%''>" & GeneralManager.GetGlobalResourceObject("Caption", "Department", rStrCultureCode) & "</th><th style='width:'60%''>" & GeneralManager.GetGlobalResourceObject("Caption", "CheckList", rStrCultureCode) & "</th></tr>"
    For j = 1 To lstExitClearanceDetail.Count - 1
      Dim objExitClearanceDetail As ExitClearanceDetail = lstExitClearanceDetail(j)

      strCurrentDepartmentCode = objExitClearanceDetail.ExitClearanceCheckList_HandlerCode
      blnSameDepartment = strCurrentDepartmentCode.Equals(strPreviousDepartmentCode, StringComparison.CurrentCultureIgnoreCase)
      If blnSameDepartment Then
        strCheckList = strCheckList & "<tr><Empty_td><td><input id='<Checkbox_ID>' type='checkbox' />&nbsp;<CheckList_Desc></td></tr>"
        intRowSpan = intRowSpan + 1
      Else
        strCheckList = strCheckList.Replace("<rowspan>", intRowSpan)
        If (intRowSpan > 1) Then strCheckList = strCheckList.Replace("<Empty_td>", "")
        intRowSpan = 1
        strCheckList = strCheckList & "<tr><td rowspan='<rowspan>'><Department></td><td><input id='<Checkbox_ID>' type='checkbox' />&nbsp;<CheckList_Desc></td></tr>"
      End If

      '---finialize setting for last item
      If (j = lstExitClearanceDetail.Count - 1) Then
        strCheckList = strCheckList.Replace("<rowspan>", intRowSpan)
        If (intRowSpan > 1) Then strCheckList = strCheckList.Replace("<Empty_td>", "")
      End If
      'Replace the following with actual values
      strCheckList = strCheckList.Replace("<Department>", objExitClearanceDetail.ExitClearanceCheckList_HandlerDesc)
      strCheckList = strCheckList.Replace("<Checkbox_ID>", "Checkbox_" & j)
      strCheckList = strCheckList.Replace("<CheckList_Desc>", objExitClearanceDetail.ExitClearanceCheckList_Desc)

      strPreviousDepartmentCode = strCurrentDepartmentCode
    Next
    strCheckList = strCheckList & "</table>"

    Return strCheckList
  End Function
  Private Shared Function GetEmailMessage(ByVal rIntRecipientType As Integer, ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject) As String
    '----(ei ei) updated on 6/10/15
    Dim strEmailMessage As String = ""
    If (rIntRecipientType = 1) Then

      '--- Compose email to send to employee
      Dim strSysNo As String = ExitClearanceDB.GetExitClearanceSysNo(GeneralManager.GetCurrentCompanyCode, rObjEmployee.Employee_ID, rObjMessage)
      If strSysNo <> "" Then

        strEmailMessage = Resources.Message.EmailExitReminderToEmployeeMessage
        strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<PhysicalLast_Day>", rObjEmployee.PhysicalLast_Date)

        '--- Prepare HandoverItem
        strEmailMessage = strEmailMessage.Replace("<HandoverItems>", GetHandoverItems(rObjEmployee, GeneralManager.GetENLanguage, rObjMessage))
        strEmailMessage = strEmailMessage.Replace("<HandoverItems2>", GetHandoverItems(rObjEmployee, GeneralManager.GetUserCulture, rObjMessage))

        '--- Prepare CheckList
        strEmailMessage = strEmailMessage.Replace("<CheckList>", GetCheckList(strSysNo, GeneralManager.GetENLanguage, rObjMessage))
        strEmailMessage = strEmailMessage.Replace("<CheckList2>", GetCheckList(strSysNo, GeneralManager.GetUserCulture, rObjMessage))

      End If
    Else

      '--- Compose email to send to ItemProvider & Supervisor.
      strEmailMessage = Resources.Message.EmailExitReminderToOthersMessage
      strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjEmployee.Employee_Name)
      strEmailMessage = strEmailMessage.Replace("<PhysicalLast_Day>", rObjEmployee.PhysicalLast_Date)

      '--- Prepare HandoverItem
      strEmailMessage = strEmailMessage.Replace("<HandoverItems>", GetHandoverItems(rObjEmployee, GeneralManager.GetENLanguage, rObjMessage))
      strEmailMessage = strEmailMessage.Replace("<HandoverItems2>", GetHandoverItems(rObjEmployee, GeneralManager.GetUserCulture, rObjMessage))

      Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    End If

    Return strEmailMessage
  End Function

  Public Shared Function SendEmailAcknowledgementAccessUpdate(ByVal rObjStandardUser As StandardUser, ByVal rStrRoles As String) As MessageObject

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get recipient from User_Head
    Dim objUserEmail As User
    objUserEmail = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    strEmailRecepient = objUserEmail.Email.Trim

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeAcknowledgementOfUpdateAccessSubject")
    strEmailSubject = strEmailSubject.Replace("<Employee_ID>", rObjStandardUser.Employee_ID)
    strEmailSubject = strEmailSubject.Replace("<Employee_Name>", rObjStandardUser.User_Name)
    strEmailSubject = strEmailSubject.Replace("<Action>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", rObjStandardUser.Action, GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", rObjStandardUser.Action, GeneralManager.GetCultureCode)))
    strEmailSubject = strEmailSubject.Replace("<System_Name>", rObjStandardUser.System_Description)

    '--- Get the body Message
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeAcknowledgementOfUpdateAccessMessage")
    strEmailMessage = strEmailMessage.Replace("<Actor>", objUserEmail.User_Name)
    strEmailMessage = strEmailMessage.Replace("<Employee_ID>", rObjStandardUser.Employee_ID)
    strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjStandardUser.User_Name)
    strEmailMessage = strEmailMessage.Replace("<Action>", GeneralManager.GetGlobalResourceObject("Caption", rObjStandardUser.Action, GeneralManager.GetENLanguage).ToLower())
    strEmailMessage = strEmailMessage.Replace("<Action2>", GeneralManager.GetGlobalResourceObject("Caption", rObjStandardUser.Action, GeneralManager.GetCultureCode))
    strEmailMessage = strEmailMessage.Replace("<System_Name>", rObjStandardUser.System_Description)
    strEmailMessage = strEmailMessage.Replace("<Roles>", LCase(rStrRoles))
    strEmailMessage = strEmailMessage.Replace("<Effective_Date>", IIf(rObjStandardUser.Effective_Date <> "", rObjStandardUser.Effective_Date, Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)))


    '---- SendEmail
    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjStandardUser.Employee_ID)


    Return objMessage
  End Function

#End Region

#Region "Public Methods (Delegation)"

  Public Shared Function GetRequesterDelegation(ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = New Employee

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetRequesterDelegation(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rObjMessage)
      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetActiveRequesterDelegation(ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetActiveRequesterDelegation(GeneralManager.GetCurrentCompanyCode, rStrRequesterID, rObjMessage)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetRequesterDelegations(ByVal rStrRequesterID As String, ByVal rStrRequesterName As String, ByVal rStrDelegateeName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetRequesterDelegations(GeneralManager.GetCurrentCompanyCode, rStrRequesterID, rStrRequesterName, rStrDelegateeName, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetRequesterDelegationCreationLastUpdated(ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets Employee audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing

    Try

      rObjMessage = New MessageObject()
      objEmployee = EmployeeDB.GetRequesterDelegationCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rObjMessage)
      objEmployee.Creation_Date = Format(Convert.ToDateTime(objEmployee.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objEmployee.LastUpdated_Date = Format(Convert.ToDateTime(objEmployee.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objEmployee

    Catch ex As Exception
      Return objEmployee
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateRequesterDelegation(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objRequester As Employee
    Dim blnCheck As Boolean = True

    Try
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()

      Dim lstRequester As New List(Of Employee)


      lstRequester = EmployeeDB.GetRequesterDelegationByCriteria(rObjEmployee, objMessage)
      objRequester = EmployeeManager.GetEmployee(rObjEmployee.Requester_ID, objMessage)

      If rObjEmployee.Delegatee_ID = rObjEmployee.Requester_ID Or rObjEmployee.Delegatee_ID = "" Then
        objMessage.MsgCode = "CanNotAssignedSelectedDelegatee"
        'multiple delegation only for BOD
      ElseIf UserManager.GetAccessControl("RDEL009", objMessage) And objRequester.Department_Code = GeneralManager.GetManagementDepartment Then
        If rObjEmployee.Action = "INSERT" Then
          For Each obj In lstRequester

            If obj.Delegatee_ID = rObjEmployee.Delegatee_ID And obj.Requester_ID = rObjEmployee.Requester_ID Then
              objMessage.MsgCode = "DuplicationRecordDelegation"
              blnCheck = False
            End If
          Next
        End If
        If blnCheck Then
          Call EmployeeDB.InsertUpdateRequesterDelegation(rObjEmployee, objMessage)
          For Each objEmployee As Employee In lstRequester
            'if requester being delegated by other requester
            If objEmployee.Delegatee_ID = rObjEmployee.Requester_ID Then
              rObjEmployee.Requester_ID = objEmployee.Requester_ID
              Call EmployeeDB.InsertUpdateRequesterDelegation(rObjEmployee, objMessage)
            End If
          Next
        End If
      ElseIf lstRequester.Count > 0 And rObjEmployee.Action = "INSERT" Then
        If lstRequester.Item(0).Delegatee_ID = rObjEmployee.Requester_ID Then
          objMessage.MsgCode = "RequesterWasAssigned"
          objMessage.MsgBody = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode).Replace("<FromSomeone>", lstRequester.Item(0).Requester_Name).Replace("<ToSomeone>", rObjEmployee.Delegatee_Name)
        ElseIf lstRequester.Item(0).Requester_ID = rObjEmployee.Delegatee_ID Then
          objMessage.MsgCode = "DelegateeWasAssigned"
          objMessage.MsgBody = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode).Replace("<someone>", lstRequester.Item(0).Delegatee_Name)
        ElseIf lstRequester.Item(0).Delegatee_ID = rObjEmployee.Delegatee_ID And lstRequester.Item(0).Requester_ID = rObjEmployee.Requester_ID Then
          objMessage.MsgCode = "DuplicationRecordDelegation"
        Else
          objMessage.MsgCode = "CanNotAssignedSelectedDelegatee"
        End If
      Else
        Call EmployeeDB.InsertUpdateRequesterDelegation(rObjEmployee, objMessage)
      End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function DeleteRequesterDelegation(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()

      Dim lstRequester As New List(Of Employee)
      Call EmployeeDB.DeleteRequesterDelegation(rObjEmployee, objMessage)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetDelegateeList(ByVal rStrUserGroupID As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()
    If rStrDepartmentCode = GeneralManager.GetManagementDepartment Then
      rStrDepartmentCode = ""
    End If
    dtsThis = EmployeeDB.GetDelegateeList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrOrgStructCode, rStrDepartmentCode, objMessage)

    Return dtsThis

  End Function

  Public Shared Function SendEmailAddNewDelegation(ByVal rObjEmployee As Employee) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress
    '--- Get the recepient
    Dim objDelegatee As User = Nothing
    objDelegatee = UserManager.GetUser(rObjEmployee.Delegatee_ID, objMessage)
    If objMessage.MsgCode <> "" Then Return objMessage

    strEmailRecepient = objDelegatee.Email
    strEmailCC = ""

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailNewDelegationSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailNewDelegationMessage")

    strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<DelegationType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetCultureCode)))
    strEmailMessage = strEmailMessage.Replace("<DelegationType>", GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetENLanguage).ToLower())
    strEmailMessage = strEmailMessage.Replace("<DelegationType2>", GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetCultureCode))
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjEmployee.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjEmployee.Requester_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjEmployee.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjEmployee.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeDelegation, rObjEmployee.Requester_Name)

    '--- end of Email  to limited admin

    Return objMessage
  End Function

  Public Shared Function SendEmailStopDelegation(ByVal rObjEmployee As Employee) As MessageObject

    '---- This function send out cancellation of delegation for Requester

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress
    '--- Get the recepient
    Dim objDelegatee As User = Nothing
    objDelegatee = UserManager.GetUser(rObjEmployee.Delegatee_ID, objMessage)
    If objMessage.MsgCode <> "" Then Return objMessage

    strEmailRecepient = objDelegatee.Email
    strEmailCC = ""

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailStopDelegationSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailStopDelegationMessage")

    strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<DelegationType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetCultureCode)))
    strEmailMessage = strEmailMessage.Replace("<DelegationType>", GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetENLanguage).ToLower())
    strEmailMessage = strEmailMessage.Replace("<DelegationType2>", GeneralManager.GetGlobalResourceObject("Caption", "Requester", GeneralManager.GetCultureCode))
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjEmployee.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjEmployee.Requester_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjEmployee.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjEmployee.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeDelegation, rObjEmployee.Requester_Name)

    '--- end of Email  to limited admin

    Return objMessage
  End Function

  Public Shared Function GetRequesterDelegationByCriteria(ByVal rObjRequester As Employee, ByRef rObjMessage As MessageObject) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetRequesterDelegationByCriteria(rObjRequester, rObjMessage)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

#End Region

#Region "Public Function (Employee Email)"
  Public Shared Function GetEmployeeEmails(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try
      lstEmployee = GetEmployeeEmails(rStrEmployeeID, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
      Return lstEmployee
    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function


  Public Shared Function GetEmployeeEmails(ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Employee browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try

      rObjMessage = New MessageObject()
      lstEmployee = EmployeeDB.GetEmployeeEmails(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrConnString, rObjMessage, rStrSort)
      Return lstEmployee

    Catch ex As Exception
      Return lstEmployee
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeEmailRecipients(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrSeparator As String = ";") As String
    'get email from employee
    Dim lstEmail As List(Of Employee) = GetEmployeeEmails(rStrEmployeeID, rObjMessage, "")
    Dim arrEmails As String() = (From item In lstEmail Where Trim(item.Email) <> "" Select item.Email.Trim()).ToArray()

    Dim strEmails As String = String.Join(rStrSeparator, arrEmails)

    'get email from user
    Dim objUser As User = UserManager.GetUser(rStrEmployeeID, rObjMessage)
    If Not objUser Is Nothing AndAlso Not String.IsNullOrEmpty(objUser.Email) AndAlso Not (rStrSeparator & strEmails & rStrSeparator).Contains(rStrSeparator & objUser.Email.Trim() & rStrSeparator) Then
      strEmails = strEmails & rStrSeparator & objUser.Email.Trim()
    End If
    If strEmails.StartsWith(rStrSeparator) Then strEmails = strEmails.Substring(Len(rStrSeparator))

    Return strEmails
  End Function

  Public Shared Function InsertEmployeeEmail(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjEmployee.Employee_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjEmployee.Employee_Code), rObjEmployee.Employee_Code)
      rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
      rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call EmployeeDB.InsertEmployeeEmail(rObjEmployee, GeneralManager.GetConnectionString, objMessage)
      '--- release lock
      If (rObjEmployee.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjEmployee.Company_Code
        objLocking.Section_ID = rObjEmployee.Section_ID
        objLocking.Record_ID = rObjEmployee.Employee_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertEmployeeEmails(ByVal rLstEmployees As List(Of Employee), rStrAction As String) As MessageObject
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Try
      Return InsertEmployeeEmails(rLstEmployees, rStrAction, GeneralManager.GetConnectionString)
    Catch ex As Exception

      Throw
    End Try

  End Function

  Public Shared Function InsertEmployeeEmails(ByVal rLstEmployees As List(Of Employee), rStrAction As String, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      For Each objEmployee In rLstEmployees
        objEmployee.Action = rStrAction
        objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
        objEmployee.Created_By = GeneralManager.GetCurrentUserID
        objEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
        Call EmployeeDB.InsertEmployeeEmail(objEmployee, rStrConnString, objMessage)
      Next

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployeeEmails(ByVal rStrEmployeeID As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      objMessage = DeleteEmployeeEmails(rStrEmployeeID, GeneralManager.GetConnectionString) 
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployeeEmails(ByVal rStrEmployeeID As String, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call EmployeeDB.DeleteEmployeeEmails(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrConnString, objMessage)


      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteEmployeeEmail(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Employee deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call EmployeeDB.DeleteEmployeeEmail(rObjEmployee, objMessage)


      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetEmployeeEmailByUserGroup(ByVal rStrUserGroupCode As String, ByRef rObjMessage As MessageObject) As String
    Dim strEmail As String = ""
    Try
      rObjMessage = New MessageObject()
      strEmail = EmployeeDB.GetEmployeeEmailByUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupCode, rObjMessage)
      Return strEmail
    Catch ex As Exception
      Return strEmail
      Throw
    End Try

  End Function
#End Region



End Class
