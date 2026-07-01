Imports System.Data
Imports System.Data.SqlClient
Imports NPOI.SS.UserModel
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Linq
Imports System.Globalization
Imports System.Text
Imports System.Net
Imports Newtonsoft.Json
Imports System.IO
Imports System.Web
Imports System.Net.Mail
Imports System.Configuration

Public Enum ExcelDocumentFormat
    Xls
    Xlsx
End Enum
Public Class EmployeeManager

#Region "Constructors"

    Private Sub New()
    End Sub

#End Region



#Region "Public Methods"

    Public Shared Function GetEmployeesExceptDelegatee(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String,
                                                        ByVal rStrOrgStructCode As String, ByVal rStrStatus As String, ByVal rStrReportingTo As String,
                                                        ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String, ByVal rStrJoinedDateTo As String,
                                                        ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional ByVal rBlnIncludeDelegatee As Boolean = False) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Employee list except delegatee.                          ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployee = EmployeeDB.GetEmployees(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName,
                                                  rStrPseudoID, rStrOrgStructCode, "", rStrStatus,
                                                  rStrReportingTo, rStrHODID, rStrJoinedDateFrom,
                                                  rStrJoinedDateTo, GeneralManager.GetConnectionString, rObjMessage,
                                                  rStrSort, rBlnIncludeDelegatee)
            Return lstEmployee

        Catch ex As Exception
            Return lstEmployee
            Throw
        End Try

    End Function

    Public Shared Function GetEmployeesExceptPendingExitClearance(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String,
                                        ByVal rStrOrgStructShortName As String, ByVal rStrStatus As String, ByVal rStrReportingTo As String,
                                        ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String, ByVal rStrJoinedDateTo As String,
                                        ByRef rObjMessage As MessageObject, ByVal rBlnExcludePendingExitClearance As Boolean, ByVal rStrSort As String
                                        ) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strOrgStructCode As String = ""
        Dim objOrgStruct As OrgStruct = New OrgStruct()
        Try

            If Not String.IsNullOrEmpty(rStrOrgStructShortName) Then
                objOrgStruct = OrgStructManager.GetOrgStructByName(rStrOrgStructShortName, GeneralManager.GetConnectionString, New MessageObject())
                strOrgStructCode = objOrgStruct.OrgStruct_Code
            End If

            rObjMessage = New MessageObject()
            lstEmployee = EmployeeDB.GetEmployees(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName,
                                                  rStrPseudoID, strOrgStructCode, "", rStrStatus,
                                                  rStrReportingTo, rStrHODID, rStrJoinedDateFrom,
                                                  rStrJoinedDateTo, GeneralManager.GetConnectionString, rObjMessage,
                                                  rStrSort, True, rBlnExcludePendingExitClearance)
            Return lstEmployee

        Catch ex As Exception
            Return lstEmployee
            Throw
        End Try

    End Function


    Public Shared Function GetEmployees(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String,
                                        ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrStatus As String,
                                        ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String,
                                        ByVal rStrJoinedDateTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployee = GetEmployees(rStrEmployeeID, rStrEmployeeName, rStrPseudoID,
                                       rStrOrgStructCode, rStrDepartmentCode, rStrStatus,
                                       rStrReportingTo, rStrHODID, rStrJoinedDateFrom, rStrJoinedDateTo,
                                       GeneralManager.GetConnectionString, rObjMessage, rStrSort)
            Return lstEmployee

        Catch ex As Exception
            Return lstEmployee
            Throw
        End Try

    End Function


    Public Shared Function GetEmployees(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String,
                                      ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrStatus As String,
                                      ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String,
                                      ByVal rStrJoinedDateTo As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject,
                                      ByVal rStrSort As String,
                                      Optional ByVal rBlnIncludeDelegatee As Boolean = True,
                                      Optional ByVal rBlnExcludePendingExitClearance As Boolean = False,
                                      Optional ByVal rStrBankAccountStatus As String = "",
                                      Optional ByVal rStrBankAccountName As String = "",
                                      Optional ByVal rStrBankAccountBranch As String = "") As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployee = EmployeeDB.GetEmployees(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName,
                                            rStrPseudoID, rStrOrgStructCode, rStrDepartmentCode, rStrStatus,
                                            rStrReportingTo, rStrHODID, rStrJoinedDateFrom,
                                            rStrJoinedDateTo, rStrConnString, rObjMessage,
                                            rStrSort, rBlnIncludeDelegatee, rBlnExcludePendingExitClearance, rStrBankAccountStatus,
                                            rStrBankAccountName, rStrBankAccountBranch)
            Return lstEmployee

        Catch ex As Exception
            Return lstEmployee
            Throw
        End Try

    End Function

    Public Shared Function GetEmployees(rStrEmployeeID As String, rStrEmployeeName As String,
                                        rStrPseudoID As String, rStrBankAccountStatus As String,
                                        rStrJoinedDateFrom As String, rStrJoinedDateTo As String,
                                        rStrStatus As String, rStrBankAccountName As String,
                                        rStrBankAccountBranch As String, rObjMessage As MessageObject, rStrSort As String) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployee = GetEmployees(rStrEmployeeID, rStrEmployeeName, rStrPseudoID,
                                 "", "", rStrStatus,
                                 "", "", rStrJoinedDateFrom, rStrJoinedDateTo,
                                 GeneralManager.GetConnectionString, rObjMessage, rStrSort, True, False, rStrBankAccountStatus, rStrBankAccountName, rStrBankAccountBranch)
            Return lstEmployee

        Catch ex As Exception
            Return lstEmployee
            Throw
        End Try

    End Function

    Public Shared Function GetEmployeeBank(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String,
                                      ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrStatus As String,
                                      ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String,
                                      ByVal rStrJoinedDateTo As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject,
                                      ByVal rStrSort As String) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployee = EmployeeDB.GetEmployees(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName,
                                            rStrPseudoID, rStrOrgStructCode, rStrDepartmentCode, rStrStatus,
                                            rStrReportingTo, rStrHODID, rStrJoinedDateFrom,
                                            rStrJoinedDateTo, rStrConnString, rObjMessage,
                                            rStrSort)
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

    Public Shared Sub GetActiveEmployeeAllInstances(ByVal rStrEmpID As String, ByRef rDtsResult As DataSet)

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rStrEmpID, Nothing)
        If objEmployee Is Nothing Then objEmployee = New Employee()

        Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances
        Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")

        Dim dt As DataTable = Nothing
        If rDtsResult.Tables.Count = 0 Then
            dt = New DataTable()
            dt.Columns.Add("UAM_Instances")
            rDtsResult.Tables.Add(dt)
        End If
        If rDtsResult.Tables.Count > 0 Then dt = rDtsResult.Tables(0)

        Dim objMessage As MessageObject = New MessageObject
        For Each strInstances In lstUAMWebServicesInstances
            Dim strConnStr As String

            strConnStr = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstances), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstances), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstances), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstances)))

            Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, strConnStr, objMessage)
            If objEmp Is Nothing Then Continue For
            Dim blnFoundEmp As Boolean = True
            If objEmp.Status = GeneralManager.GetStatusInactive Then
                blnFoundEmp = False
            End If
            If objEmp.OfficialLast_Date <> "" Or objEmp.PhysicalLast_Date <> "" Then
                blnFoundEmp = False
            End If
            If blnFoundEmp Then


                Dim dtSystem As DataTable = New DataTable
                dtSystem.Columns.Add("UAM_Instances")

                Dim values() As Object = {strInstances}

                dtSystem.Rows.Add(values)
                dt.Merge(dtSystem)

            End If

        Next



    End Sub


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

    Public Shared Function GetEmpProfileHistory(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As List(Of EmpProfileHistory)
        Dim lsEmpProfileHistory As New List(Of EmpProfileHistory)

        Try

            rObjMessage = New MessageObject()
            lsEmpProfileHistory = EmployeeDB.GetEmpProfileHistory(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

            If lsEmpProfileHistory Is Nothing Then
                rObjMessage.MsgCode = "NoDataIsRetrieved"
            End If

            Return lsEmpProfileHistory

        Catch ex As Exception
            Return lsEmpProfileHistory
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

    Public Shared Function GetEmployeeByADAccount(ByVal rStrADAccount As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Employee record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing

        Try

            rObjMessage = New MessageObject()
            objEmployee = EmployeeDB.GetEmployeeByADAccount(GeneralManager.GetCurrentCompanyCode, rStrADAccount, rStrConnString, rObjMessage)
            Return objEmployee

        Catch ex As Exception
            Return objEmployee
            Throw
        End Try

    End Function


    Public Shared Function GetEmployeeData(ByVal rStrEmpID As String) As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = EmployeeDB.GetEmployeeData(GeneralManager.GetCurrentCompanyCode, rStrEmpID, objMessage)

        Return dtsThis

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

    Public Shared Function GetEmployeeHOD_RequesterDelegation(ByVal rStrEmpID As String, ByVal rStrHODID As String, ByRef rObjMessage As MessageObject) As Boolean
        Dim blnFlag As Boolean = False
        Try
            rObjMessage = New MessageObject()
            blnFlag = EmployeeDB.GetEmployeeHOD_RequesterDelegation(GeneralManager.GetCurrentCompanyCode, rStrEmpID, rStrHODID, rObjMessage)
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

    Public Shared Function GetEmployeeGroups() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("ID", GetType(String))

        Dim lstEmpGroup = GeneralManager.Items("EMPLOYEE_GROUP", "").Split(",")
        For Each strEmpGroup In lstEmpGroup
            If String.IsNullOrEmpty(strEmpGroup) Then Continue For
            Dim dr = dt.NewRow()
            dr("ID") = strEmpGroup
            dt.Rows.Add(dr)
        Next

        Return dt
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


    Public Shared Function GetMasterEmployeeBankObjectProperty() As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs configuration/setting of Employee property.               ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = New Employee()
        objEmployee.Section_ID = "EMPLOYEEBANK"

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

    Public Shared Function InsertUpdateEmployee(ByVal rObjEmployee As Employee, Optional modifiedType As String = "Employee Profile Update") As MessageObject
        Dim objMessage As MessageObject = Nothing

        Try
            objMessage = New MessageObject()
            objMessage = InsertUpdateEmployee(rObjEmployee, GeneralManager.GetConnectionString, modifiedType)
            Return objMessage
        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateEmployee(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, Optional modifiedType As String = "Employee Profile Update") As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Employee insertion/updating.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objExistingEmployee As Employee = New Employee()
        'Dim objEmployee As Employee = New Employee()
        Dim objuser As User = Nothing
        Dim objTelpExt As TelephoneNumber = New TelephoneNumber()

        Try

            objMessage = New MessageObject()
            'rObjEmployee.Employee_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjEmployee.Employee_Code), rObjEmployee.Employee_Code)
            If (String.IsNullOrEmpty(rObjEmployee.Created_By)) Then
                rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
                rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
            End If


            If rObjEmployee.Action = "UPDATE" Then
                objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)
                If objExistingEmployee Is Nothing Then objExistingEmployee = New Employee()
            End If

            '''''''
            Call EmployeeDB.InsertUpdateEmployee(rObjEmployee, rStrConnString, objMessage, modifiedType)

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

            'Update to AMS
            If rObjEmployee.Action = "UPDATE" Then
                'building card
                If rObjEmployee.BuildingCard_AssetID <> objExistingEmployee.BuildingCard_AssetID Then
                    'deploy new asset 
                    If Not String.IsNullOrEmpty(rObjEmployee.BuildingCard_AssetID) Then
                        objMessage = AMSWebServiceManager.DeployAsset(GeneralManager.GetBuildingAccessCardCode, rObjEmployee)
                    End If

                    'return asset 'Ready to deploy'
                    If Not String.IsNullOrEmpty(objExistingEmployee.BuildingCard_AssetID) Then
                        objMessage = AMSWebServiceManager.ReturnAsset(GeneralManager.GetBuildingAccessCardCode, objExistingEmployee)
                    End If
                End If
                'employee card
                If rObjEmployee.EmployeeCard_AssetID <> objExistingEmployee.EmployeeCard_AssetID Then
                    'deploy new asset
                    If Not String.IsNullOrEmpty(rObjEmployee.EmployeeCard_AssetID) Then
                        objMessage = AMSWebServiceManager.DeployAsset(GeneralManager.GetEmployeeCardCode, rObjEmployee)
                    End If

                    'return asset 'Ready to deploy'
                    If Not String.IsNullOrEmpty(objExistingEmployee.EmployeeCard_AssetID) Then
                        objMessage = AMSWebServiceManager.ReturnAsset(GeneralManager.GetEmployeeCardCode, objExistingEmployee)
                    End If
                End If


            Else
                If Not String.IsNullOrEmpty(rObjEmployee.BuildingCard_AssetID) Then
                    objMessage = AMSWebServiceManager.DeployAsset(GeneralManager.GetBuildingAccessCardCode, rObjEmployee)
                End If
                If Not String.IsNullOrEmpty(rObjEmployee.EmployeeCard_AssetID) Then
                    objMessage = AMSWebServiceManager.DeployAsset(GeneralManager.GetEmployeeCardCode, rObjEmployee)
                End If
            End If

            objMessage.ReturnKey = rObjEmployee.Employee_ID

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    'Public Shared Function InsertUpdateEmployeeInit(ByVal rObjEmployee As Employee, Optional ByVal fromAPI As Boolean = False) As MessageObject

    '    '-----------------------------------------------------------------------------------------
    '    '---  1. This section performs Employee insertion/updating.                              ---
    '    '-----------------------------------------------------------------------------------------

    '    Dim objLocking As Locking = Nothing
    '    Dim objMessage As MessageObject = Nothing

    '    Try


    '        Dim objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)
    '        If objExistingEmployee Is Nothing Then
    '            objExistingEmployee = New Employee
    '            rObjEmployee.Action = "INSERT"
    '        Else
    '            rObjEmployee.Action = "UPDATE"
    '        End If


    '        If rObjEmployee.Status = GeneralManager.GetStatusPending And
    '       (GeneralManager.GetAdminMandatory = "0" Or rObjEmployee.Ext_Number <> "") And
    '       (GeneralManager.GetITMandatory = "0" Or (rObjEmployee.EmployeeEmailList.Count > 0 And rObjEmployee.AD_Account <> "")) Then
    '            rObjEmployee.Status = GeneralManager.GetStatusActive
    '            rObjEmployee.Status_Desc = "Active"
    '        ElseIf rObjEmployee.Status = GeneralManager.GetEmployeeStatusRejected Then
    '            rObjEmployee.Status = GeneralManager.GetEmployeeStatusPendingReview
    '            rObjEmployee.Status_Desc = ""
    '        End If

    '        If Not String.IsNullOrEmpty(rObjEmployee.Pseudo_ID) Then
    '            Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployeesByPseudoID(rObjEmployee.Pseudo_ID, objMessage)
    '            If lstEmployee.Count > 0 Then
    '                For i As Integer = 0 To lstEmployee.Count - 1
    '                    If lstEmployee(i).Employee_ID <> rObjEmployee.Employee_ID Then
    '                        objMessage.MsgBody = Resources.Message.DuplicationRecordPseudoID
    '                        objMessage.ReturnKey = rObjEmployee.Pseudo_ID
    '                        Return objMessage
    '                    End If
    '                Next
    '            End If
    '        End If


    '        If rObjEmployee.AD_Account <> "" And objExistingEmployee.AD_Account = "" And
    '      objExistingEmployee.Status = GeneralManager.GetStatusPending And rObjEmployee.Status = GeneralManager.GetStatusActive And
    '      GeneralManager.GetADCheckDuplicateSetting = "1" Then

    '            Dim lstRCSSystemCode As List(Of String) = New List(Of String)
    '            Dim strRCSSystemCode As String = ""
    '            Dim intRCSUserID As Integer = 0
    '            lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(rObjEmployee.OrgStruct_Code, "RCSUserBrowse.aspx", objMessage)
    '            If lstRCSSystemCode.Count > 0 Then
    '                For i = 0 To lstRCSSystemCode.Count - 1
    '                    strRCSSystemCode = lstRCSSystemCode.Item(i)
    '                    intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, rObjEmployee.Employee_ID, objMessage)
    '                    If intRCSUserID <> 0 Then
    '                        Dim objRCS As RCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage)
    '                        If objRCS.User_Name <> "" Then
    '                            If objRCS.Status_User = True Then
    '                                objMessage.MsgBody = Resources.RCSMessage.DuplicationRecordADAccount
    '                                objMessage.ReturnKey = rObjEmployee.Employee_ID
    '                                Return objMessage
    '                            End If
    '                        Else
    '                            objMessage.MsgBody = Resources.RCSMessage.DuplicationRecordADAccount
    '                            objMessage.ReturnKey = rObjEmployee.Employee_ID
    '                            Return objMessage
    '                        End If
    '                    End If
    '                Next
    '            End If

    '        End If

    '        If rObjEmployee.AD_Account <> "" And GeneralManager.GetADMandatory = 1 And Not rObjEmployee.Status = GeneralManager.GetStatusInactive And rObjEmployee.PhysicalLast_Date = "" Then
    '            If Not (GeneralManager.GetConnectionString.Contains("_UAT")) Then
    '                If ADServerManager.ValidateADUser(rObjEmployee.AD_Account, objMessage) = False Then
    '                    If objMessage.MsgCode <> "" Then
    '                        objMessage.MsgBody = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode)
    '                    Else
    '                        objMessage.MsgBody = Resources.HDPMessage.InvalidUserID
    '                    End If
    '                    objMessage.ReturnKey = rObjEmployee.AD_Account
    '                    Return objMessage
    '                End If
    '            End If

    '        End If

    '        Dim chkRCS As Boolean = True
    '        Dim chkTravel As Boolean = True
    '        Dim chkUAM As Boolean = True
    '        Dim chkEPortal As Boolean = True
    '        Dim chkOAS As Boolean = True

    '        If rObjEmployee.PositionType_Code = GeneralManager.GetPositionTemporaryStaff Then
    '            chkRCS = False
    '            chkTravel = False
    '            chkUAM = False
    '            chkEPortal = True
    '        ElseIf rObjEmployee.PositionType_Code = GeneralManager.GetPositionNormalStaffNoAccess Then
    '            chkRCS = False
    '            chkTravel = False
    '            chkUAM = False
    '            chkEPortal = False
    '        ElseIf rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or
    '      rObjEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Or
    '      rObjEmployee.PositionType_Code = GeneralManager.GetPositionRequester Then
    '            chkRCS = True
    '            chkTravel = True
    '            chkUAM = True
    '            chkEPortal = True
    '        Else
    '            chkRCS = True
    '            chkTravel = True
    '            chkUAM = False
    '            chkEPortal = True
    '        End If


    '        If rObjEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusPending Then
    '            'lstPositionType_SelectedIndexChanged(Nothing, Nothing)
    '            If chkRCS = True Or chkTravel = True Or chkUAM = True Or chkEPortal = True Or chkOAS = True Then
    '                If rObjEmployee.EmployeeEmailList.Count = 0 Then
    '                    objMessage.MsgBody = Resources.Message.EmailRequired
    '                    objMessage.ReturnKey = rObjEmployee.Employee_ID
    '                    Return objMessage
    '                ElseIf rObjEmployee.AD_Account = "" And GeneralManager.GetADMandatory = 1 Then
    '                    objMessage.MsgBody = Resources.Message.ADAccountRequired
    '                    objMessage.ReturnKey = rObjEmployee.Employee_ID
    '                    Return objMessage
    '                End If
    '            End If
    '        End If

    '        If rObjEmployee.EmployeeEmailList.Count > 0 Then
    '            Dim ls = rObjEmployee.EmployeeEmailList.Where(Function(a) a.Primary = True).ToList()
    '            If (ls.Count > 1) Then
    '                objMessage.MsgBody = "Only 1 Primary Email is allowed"
    '                objMessage.ReturnKey = rObjEmployee.Employee_ID
    '                Return objMessage
    '            ElseIf (ls.Count < 1) Then
    '                objMessage.MsgBody = "No Primary Email selected"
    '                objMessage.ReturnKey = rObjEmployee.Employee_ID
    '                Return objMessage
    '            End If
    '        End If

    '        If GeneralManager.GetCheckValidEmailSetting = 1 Then

    '            For Each e In rObjEmployee.EmployeeEmailList
    '                If (e.Primary) Then
    '                    If (AuthenticationManager.EmailValidation(e.Email, objMessage)) Then

    '                        If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
    '                            objMessage.MsgBody = objMessage.MsgCode
    '                            objMessage.ReturnKey = e.Email
    '                            Return objMessage
    '                        End If

    '                    Else
    '                        objMessage.MsgBody = "Invalid Primary Email"
    '                        objMessage.ReturnKey = e.Email
    '                        Return objMessage
    '                    End If
    '                End If
    '            Next

    '        End If

    '        Dim clearBankAccountEmailReminder As Boolean = False
    '        rObjEmployee.BankAccount_Status = ""
    '        'only singapore instances or SIT
    '        If (GeneralManager.GetUAMSiteName().ToUpper = "UAM SG") Then

    '            If (rObjEmployee.Bank_Account_Name <> objExistingEmployee.Bank_Account_Name Or
    '            rObjEmployee.Bank_Account_No <> objExistingEmployee.Bank_Account_No Or
    '            rObjEmployee.Bank_Account_BankCode <> objExistingEmployee.Bank_Account_BankCode Or
    '            rObjEmployee.Bank_Account_ACHBranchCode <> objExistingEmployee.Bank_Account_ACHBranchCode Or
    '            rObjEmployee.Bank_Account_ACHBankCode <> objExistingEmployee.Bank_Account_ACHBankCode Or
    '            rObjEmployee.Bank_Account_BranchCode <> objExistingEmployee.Bank_Account_BranchCode) Then

    '                rObjEmployee.BankAccount_Status = "P"
    '                clearBankAccountEmailReminder = True
    '            End If

    '        End If

    '        ''''''''''''''''''''''Update to DB
    '        ctrEmployeeEmailBrowse.SaveEmails()


    '        objMessage.ReturnKey = rObjEmployee.Employee_ID
    '        objMessage.MsgBody = ""
    '        Return objMessage
    '    Catch ex As SqlException
    '        objMessage.MsgBody = ex.ToString()
    '        objMessage.ReturnKey = rObjEmployee.Employee_ID
    '        Return objMessage
    '        Throw
    '    End Try

    'End Function



    Public Shared Function InsertUpdateEmployeeWrapper(ByVal rObjEmployee As Employee, ByVal rObjExistingEmployee As Employee, Optional ByVal fromAPI As Boolean = False) As MessageObject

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

            If (String.IsNullOrEmpty(rObjEmployee.Created_By)) Then

                rObjEmployee.Created_By = GeneralManager.GetCurrentUserID
                rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID

            End If


            If rObjExistingEmployee Is Nothing Then rObjExistingEmployee = New Employee()


            objMessage = EmployeeManager.InsertUpdateEmployee(rObjEmployee, GeneralManager.GetConnectionString, "Employee Profile Update")


            If objMessage.MsgNumber = 0 Then
                'get newly updated data from db
                objEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)

                objEmployee.Action = rObjEmployee.Action
                ''''''' email notification  
                If rObjEmployee.Action = "UPDATE" Then

                    If Not (rObjEmployee.Email_Notify = "N") Then
                        If rObjEmployee.Status = GeneralManager.GetStatusPending And rObjExistingEmployee.Status = GeneralManager.GetEmployeeStatusPendingReview Then
                            SendEmailEmployeeNotification(objEmployee, rObjExistingEmployee)
                            '"EMHD017"  - IT Group (to update email) 
                        ElseIf rObjEmployee.Status = GeneralManager.GetStatusPending And (UserManager.GetIsRestrictedAccess("EMHD017", True)) = False Then
                            EmployeeManager.SendEmailToHRNotification(objEmployee, rObjExistingEmployee, GeneralManager.GetGroupIT)
                            '"EMHD016" - Admin Group (to update ext) 
                        ElseIf rObjEmployee.Status = GeneralManager.GetStatusPending And (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False Then
                            EmployeeManager.SendEmailToHRNotification(objEmployee, rObjExistingEmployee, GeneralManager.GetGroupAdminNotify)
                            'HR update employee status to active
                        ElseIf rObjEmployee.Status = GeneralManager.GetStatusActive And rObjExistingEmployee.Status = GeneralManager.GetStatusPending Then
                            SendEmailToSupervisorNotification(objEmployee, rObjExistingEmployee, GeneralManager.GetConnectionString, "", "")
                        ElseIf rObjEmployee.Status = GeneralManager.GetEmployeeStatusRejected Then
                            SendEmailToHRRejected(rObjEmployee)
                        ElseIf rObjEmployee.Status = GeneralManager.GetEmployeeStatusPendingReview Then
                            SendEmailToHRReview(objEmployee)
                        ElseIf rObjEmployee.Status <> GeneralManager.GetStatusInactive Then
                            SendEmailEmployeeNotification(objEmployee, rObjExistingEmployee)
                        ElseIf rObjEmployee.Status = GeneralManager.GetStatusInactive And rObjExistingEmployee.Status <> rObjEmployee.Status Then
                            'HR update employee status to inactive
                            SendEmailEmployeeNotification(objEmployee, rObjExistingEmployee)
                        End If
                    End If


                Else 'new employee
                    If rObjEmployee.Status = GeneralManager.GetEmployeeStatusPendingReview Then
                        SendEmailToHRReview(objEmployee)
                    Else
                        If Not (rObjEmployee.Email_Notify = "N") Then
                            SendEmailEmployeeNotification(objEmployee, rObjExistingEmployee)
                        End If
                    End If

                End If
                ''''''' end email notification  

                'send email to it infra to enable lync
                If objEmployee.Status = GeneralManager.GetStatusActive Then
                    If objEmployee.AD_Account <> rObjExistingEmployee.AD_Account Or objEmployee.Email <> rObjExistingEmployee.Email Then
                        'doesnt require anymore
                        'objMessage = EmployeeManager.SendEmailToITLyncNotification(objEmployee, rObjExistingEmployee, "")
                    End If
                End If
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

        If rObjExistingEmployee Is Nothing Then rObjExistingEmployee = New Employee()

        Try
            If HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request IsNot Nothing Then

                Dim serverName As String = HttpContext.Current.Request.ServerVariables("SERVER_NAME")
                Dim siteName As String = If(GeneralManager.SiteName, "")

                If Not serverName.ToLower().Contains("localhost") AndAlso Not siteName.ToLower().Contains("uat") Then

                    If rObjEmployee IsNot Nothing AndAlso is_ITEmployee(rObjEmployee) Then
                        Import_Employee_UAM(rObjEmployee.Employee_ID, "UAM_IT", objMessage)
                    End If

                End If
            End If


            If rObjEmployee.Action = "UPDATE" And rObjEmployee.Status = GeneralManager.GetStatusActive Then
                'caroline added below on 6 Jan 2014 - related with Exit Clearance
                If rObjEmployee.PhysicalLast_Date <> "" Then
                    If rObjExistingEmployee.PhysicalLast_Date = "" Then
                        objMessage = ExitClearanceManager.InsertUpdateExitClearance(rObjEmployee, "INSERT")
                        objTelpExt.Ext_No = rObjExistingEmployee.Ext_Number
                        objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
                        TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
                    Else
                        objMessage = ExitClearanceManager.InsertUpdateExitClearance(rObjEmployee, "UPDATE")
                    End If
                Else
                    If rObjExistingEmployee.PhysicalLast_Date <> "" Then
                        objMessage = ExitClearanceManager.DeleteExitClearance(rObjEmployee)
                        objTelpExt.Ext_No = rObjEmployee.Ext_Number
                        objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
                        TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)

                        'reset exit clearance reminder date
                        rObjEmployee.ExitClearance_ReminderDate = ""
                        rObjEmployee.Action = "UPDATE"
                        EmployeeDB.UpdateExitClearanceReminderDate(rObjEmployee, objMessage)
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
                If rObjExistingEmployee.Status <> GeneralManager.GetStatusInactive Then
                    If rObjEmployee.PhysicalLast_Date <> "" Then
                        If rObjExistingEmployee.PhysicalLast_Date = "" Then
                            objMessage = ExitClearanceManager.InsertUpdateExitClearance(rObjEmployee, "INSERT")

                        Else
                            objMessage = ExitClearanceManager.InsertUpdateExitClearance(rObjEmployee, "UPDATE")
                        End If
                    Else
                        If rObjExistingEmployee.PhysicalLast_Date <> "" Then
                            objMessage = ExitClearanceManager.DeleteExitClearance(rObjEmployee)

                            'reset exit clearance reminder date
                            rObjEmployee.ExitClearance_ReminderDate = ""
                            rObjEmployee.Action = "UPDATE"
                            EmployeeDB.UpdateExitClearanceReminderDate(rObjEmployee, objMessage)
                        End If
                    End If


                End If

                If rObjExistingEmployee.Status = GeneralManager.GetStatusActive Then
                    ''turn active to inactive
                    SendEmailToNotifyEmployeeInactive(rObjEmployee, rObjExistingEmployee, GeneralManager.GetConnectionString, "", "")

                End If

            ElseIf rObjEmployee.Action = "INSERT" Then
                If rObjEmployee.Ext_Number IsNot Nothing And rObjEmployee.Ext_Number <> "" Then
                    objTelpExt.Ext_No = rObjEmployee.Ext_Number
                    objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
                    TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
                End If
            End If

            If rObjEmployee.Action = "UPDATE" And rObjEmployee.Status <> rObjExistingEmployee.Status Then

                If (rObjEmployee.Status = GeneralManager.GetStatusInactive) Then
                    EMSDB.EAS_EmployeeStatus(rObjEmployee.Employee_ID, True, objMessage)
                Else
                    EMSDB.EAS_EmployeeStatus(rObjEmployee.Employee_ID, False, objMessage)
                End If

            End If


        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

        Return objMessage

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

    Public Shared Sub Import_Employee_UAM(ByVal strEmpID As String, ByVal instance As String, ByRef objMessage As MessageObject)
        Dim url = ""

        Try

            Dim e = GetEmployee(strEmpID, objMessage)

            Dim s As New Employee_Import
            s.Emp_Id = strEmpID
            s.Conn = GeneralManager.GetConnectionString

            Dim postdata = JsonConvert.SerializeObject(s)

            Dim plainTextBytes = System.Text.Encoding.UTF8.GetBytes(GeneralManager.GetAPI_TokenUserName & GeneralManager.GetAPI_TokenDelim & GeneralManager.GetAPI_TokenUserPassword)
            Dim auth = System.Convert.ToBase64String(plainTextBytes)

            url = HttpContext.Current.Request.Url.Scheme & "://" & HttpContext.Current.Request.Url.Authority & VirtualPathUtility.ToAbsolute($"/{instance}/api/employee/")

            If (e.Status = GeneralManager.GetStatusInactive) Then
                url = url & "DeactivateEmployee"
            Else
                url = url & "ImportEmployee"
            End If


            System.Net.ServicePointManager.ServerCertificateValidationCallback = Function(senderX, certificate, chain, sslPolicyErrors)
                                                                                     Return True
                                                                                 End Function


            Dim origRequest As HttpWebRequest = DirectCast(HttpWebRequest.Create(url), HttpWebRequest)
            origRequest.Headers.Add("Authorization", "Basic " + auth)
            origRequest.ContentType = "application/json"
            origRequest.AllowAutoRedirect = False
            origRequest.Method = "POST"

            origRequest.ContentLength = postdata.Length

            Dim requestWriter As StreamWriter = New StreamWriter(origRequest.GetRequestStream())
            requestWriter.Write(postdata)
            requestWriter.Close()

            Dim origResponse = DirectCast(origRequest.GetResponse(), HttpWebResponse)
            Dim Stream As Stream = origResponse.GetResponseStream()
            Dim sr As New StreamReader(Stream, Encoding.GetEncoding("utf-8"))
            Dim str As String = sr.ReadToEnd()
            Dim rtn = JsonConvert.DeserializeObject(Of List(Of Response))(str)

            If (rtn(0).Code <> "0") Then
                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Import_Employee_UAMIT Fail" + "URL: " & url & "<BR><BR>&nbsp;" & objMessage.MsgBody & "<BR><BR>&nbsp;" & postdata)
            End If

        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Import_Employee_UAMIT Fail - " & strEmpID + "URL: " & url & "<BR><BR>&nbsp;" & ex.ToString())
        End Try
    End Sub


    Public Shared Function HROneEmployeeAPI(e As HROneRetrievalModel, ByRef objMessage As MessageObject) As String

        Dim postdata As String = ""
        Dim url As String = ""
        Dim resultJson As String = ""

        Try

            postdata = JsonConvert.SerializeObject(e)

            Dim plainTextBytes = Encoding.UTF8.GetBytes(GeneralManager.GetAPI_TokenUserName & GeneralManager.GetAPI_TokenDelim & GeneralManager.GetAPI_TokenUserPassword)
            Dim auth = Convert.ToBase64String(plainTextBytes)



            Try
                If HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request IsNot Nothing Then
                    url = HttpContext.Current.Request.Url.Scheme & "://" &
                          HttpContext.Current.Request.Url.Authority &
                          VirtualPathUtility.ToAbsolute("/UAM_India/api/employee/HROneEmployeeAPI")
                Else
                    url = "https://" & GeneralManager.GetServerHost & "/UAM_India/api/employee/HROneEmployeeAPI"
                End If
            Catch ex As Exception
                Throw New Exception("Unable to determine API URL source. Please check config and context.")
            End Try

            ServicePointManager.ServerCertificateValidationCallback = Function(senderX, certificate, chain, sslPolicyErrors) True

            Dim request = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.ContentType = "application/json"
            request.Headers.Add("Authorization", "Basic " & auth)
            request.AllowAutoRedirect = False

            Using stream = request.GetRequestStream()
                Using writer As New StreamWriter(stream, Encoding.UTF8)
                    writer.Write(postdata)
                End Using
            End Using

            Using response = CType(request.GetResponse(), HttpWebResponse)
                Using responseStream = response.GetResponseStream()
                    Using reader As New StreamReader(responseStream, Encoding.UTF8)
                        resultJson = reader.ReadToEnd()
                        Dim rtn = JsonConvert.DeserializeObject(Of List(Of Response))(resultJson)

                        If rtn Is Nothing OrElse rtn.Count = 0 OrElse rtn(0).Code <> "0" Then
                            GeneralManager.sentEmail_direct(
                                GeneralManager.GetTechnicalSupportEmail_Secondary(),
                                "[" & GeneralManager.GetUAMSiteName() & "] HROneEmployeeAPI Fail",
                                resultJson & "<br><br>&nbsp;" & postdata
                            )
                            Return $"HROneEmployeeAPI Fail <br><br>&nbsp; {postdata} <br><br>&nbsp; rtn:{resultJson}"
                        End If

                        Return resultJson

                    End Using
                End Using
            End Using

        Catch ex As Exception
            GeneralManager.sentEmail_direct(
                GeneralManager.GetTechnicalSupportEmail_Backup(),
                "[" & GeneralManager.GetUAMSiteName() & "] HROneEmployeeAPI Fail",
                ex.ToString() & "<br><br>url:<br>" & url & "<br><br>Post Data:<br>" & postdata & "<br><br>resultJson:<br>" & resultJson
            )
            Return $"HROneEmployeeAPI Fail {resultJson} <br><br>&nbsp; {postdata}"
        End Try
    End Function


    Public Shared Function is_ITEmployee(ByVal rObjEmployee As Employee) As Boolean

        Dim objMessage As New MessageObject
        Dim strHOD = "--"
        Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup("HODIT", objMessage, "", GeneralManager.GetStatusActive)
        For i = 0 To lstUser.Count - 1
            strHOD = lstUser(i).User_ID
            Exit For
        Next

        If (rObjEmployee.Department_Desc.ToUpper() = "IT" Or
            rObjEmployee.Department_Desc.ToUpper().Contains("INFRA") Or
            rObjEmployee.Designation.ToUpper().Contains("INFRA") Or
            rObjEmployee.Designation.ToUpper().Contains("SAP ") Or
            rObjEmployee.Designation.ToUpper().Contains(" IT ") Or
            rObjEmployee.Designation.ToUpper().Contains("IT ") Or
            rObjEmployee.HOD_ID = strHOD) Then
            Return True
        End If

        Return False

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


    Public Shared Function UpdateEmployeeReporting(ByVal rStrEmployeeID As String, ByVal rStrReplacementId As String, ByVal rStrPosition As String) As MessageObject
        '-----------------------------------------------------------------------------------------
        '---  Unified function to update either HOD_ID or ReportingTo_ID based on position     ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As New MessageObject()
        Try
            Dim normalizedPos = rStrPosition.Trim().ToUpperInvariant()

            Dim isHOD = (normalizedPos = GeneralManager.GetPositionHOD.Trim().ToUpperInvariant())
            Dim isSupervisor = (normalizedPos = GeneralManager.GetPositionSupervisor.Trim().ToUpperInvariant())

            Dim lstEmployee = GetEmployeesExceptDelegatee("", "", "", "", GeneralManager.GetStatusActive,
                                                      If(isSupervisor, "", rStrEmployeeID),
                                                      If(isHOD, "", rStrEmployeeID),
                                                      "", "", objMessage, "", False)

            lstEmployee.RemoveAll(Function(a) String.Equals(a.Employee_ID, rStrEmployeeID, StringComparison.OrdinalIgnoreCase))

            For Each obj_e As Employee In lstEmployee

                Dim e = EmployeeManager.GetEmployee(obj_e.Employee_ID, Nothing)

                e.Action = "UPDATE"
                If isHOD Then
                    e.HOD_ID = rStrReplacementId
                Else
                    e.ReportingTo_ID = rStrReplacementId
                End If
                InsertUpdateEmployee(e, If(isHOD, "HOD Replacement", "ReportingTo Replacement"))
            Next

            If lstEmployee.Count > 0 Then
                SendEmployeeReplacementEmail(rStrPosition, rStrEmployeeID, rStrReplacementId)
            End If

            Return objMessage

        Catch ex As SqlException
            objMessage.MsgCode = "SQL Error during replacement update: " & ex.Message
            Return objMessage
        End Try
    End Function


    Public Shared Function UpdateEmployeeMobilePhoneNumber(ByVal rStrEmployeeID As String, ByVal rStrMobilePhoneNo As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Employee HOD Updating.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Try

            objMessage = New MessageObject()

            Dim e = GetEmployee(rStrEmployeeID, objMessage)
            e.Action = "UPDATE"
            e.Phone_Number = rStrMobilePhoneNo
            InsertUpdateEmployee(e, "Update PhoneNo")


            'Call EmployeeDB.UpdateEmployeeMobilePhoneNumber(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrMobilePhoneNo, objMessage)

            Return objMessage
        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

#End Region

#Region "Public Methods (Email Notification)"

    Public Shared Function CompareEmployee(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As List(Of String)
        Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld,
               "Employee_ID", "Employee_Name", "Alias_Name", "Bank_Account_Name", "Joined_Date", "OrgStruct_Short_Name", "Department_Desc", "PositionType_Desc",
               "Designation", "Ext_Number", "DID_Number", "Phone_Number", "ReportingTo_Name", "HOD_Name", IIf(GeneralManager.GetEmployeeLocationMaster(), "Location_Code", "Location"), "Employee_Group",
               "AD_Account", "Email", "PhysicalLast_Date", "OfficialLast_Date", "Remarks", "Status_Desc", "Building_Card", "BuildingCard_HandoverDate", "ExitClearance_ReminderDate",
               "Employee_Card", "EmployeeCard_HandoverDate", "Required_Email")
    End Function

    Public Shared Function CompareEmployeeBankDetail(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As List(Of String)
        Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld,
               "BankAccount_Status", "Bank_Account_BankCode", "Bank_Account_BranchCode", "Bank_Account_Name", "Bank_Account_No")

    End Function



    Public Shared Function CompareEmployeeTransferImport(ByVal rObjEmployee As EmployeeTransferHistory, ByVal rObjEmployeeOld As EmployeeTransferHistory) As List(Of String)
        Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld,
                "Department_Desc", "PositionType_Desc",
               "Designation", "ReportingTo_ID", "HOD_ID", "ReportingTo_Name", "HOD_Name")

    End Function


    Public Shared Function GetEmployeeIT_AllInstance() As IWorkbook

        ' create workbook
        Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
        Try

            Dim objMessage = New MessageObject()

            Dim strHOD = ""
            Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup("HODIT", objMessage, "", GeneralManager.GetStatusActive)
            For i = 0 To lstUser.Count - 1
                strHOD = lstUser(i).User_ID
                Exit For
            Next

            If (strHOD = "") Then
                wb = Nothing
                Return wb
            End If



            Dim dsResult = EmployeeDB.GetEmployeeIT_AllInstance(strHOD, objMessage)

            ExcelOutputManager.CreateWorksheetFromDataTable(wb, "List", dsResult.Tables(0))
        Catch ex As Exception
            wb = Nothing
            Return wb
        End Try

        Return wb

    End Function
    Public Shared Function CompareEmployeeImport(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As List(Of String)
        Return GeneralManager.CompareObject(rObjEmployee, rObjEmployeeOld,
               "Employee_ID", "Employee_Name", "Bank_Account_Name", "Joined_Date", "Department_Desc", "PositionType_Desc",
               "Designation", "ReportingTo_ID", "HOD_ID", "ReportingTo_Name", "HOD_Name", "OfficialLast_Date")

    End Function


    Public Shared Function GetRowColor(ByVal rLstFields As List(Of String), ByVal rStrField As String, ByVal rStrBackColor As String, ByVal rStrBackColor2 As String) As String
        Return IIf(rLstFields.Contains(rStrField), rStrBackColor, rStrBackColor2)
    End Function

    Public Shared Function GetHTMLEmployeeRow(ByVal rStrLabel As String, ByVal rStrOldValue As String, ByVal rStrNewValue As String, ByVal rStrBackColor As String, Optional ByVal blnShowPrev As Boolean = True) As String
        If blnShowPrev Then Return "<tr valign=top style='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrOldValue & "</td><td width=250>" & rStrNewValue & "</td></tr>"
        Return "<tr valign=top style='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrNewValue & "</td></tr>"
    End Function

    Public Shared Function GetHTMLEmployeeDetail(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee, ByVal rStrCultureCode As String, Optional ByVal blnShowPrev As Boolean = True, Optional ByVal blnShowBankAccountDetail As Boolean = False) As String
        Dim strHtml As String = ""
        Dim strBackColor1 As String = "#fde783"
        Dim strBackColor2 As String = "white"
        Dim lstChanges As List(Of String) = Nothing

        If rObjEmployee Is Nothing Then Return strHtml.ToString()

        lstChanges = CompareEmployee(rObjEmployee, rObjEmployeeOld)


        strHtml = strHtml & "<br><b><u>" & GeneralManager.GetGlobalResourceObject("Caption", "EmployeeDetails", rStrCultureCode) & "</u></b><br><br>"
        strHtml = strHtml & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"
        If blnShowPrev Then
            strHtml = strHtml & "<tr style='background-color:#f4d028;'><th width=150 >" & GeneralManager.GetGlobalResourceObject("Caption", "Field", rStrCultureCode) & " </th><th width=250>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", rStrCultureCode) & "</th><th width=250>" & GeneralManager.GetGlobalResourceObject("Caption", "After", rStrCultureCode) & "</th></tr>"
        Else
            'strHtml = strHtml & "<tr style='background-color:#f4d028;'><th width=150 >Field</th><th width=250>After</th></tr>"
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
        Dim dtPositionType As DataTable = MasterManager.GetMasterListActive("SYSPOSITIONTYPE", String.Empty).Tables(0)
        If dtPositionType IsNot Nothing Then
            strOldPositionType = (From row In dtPositionType.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployeeOld.PositionType_Code And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
            strNewPositionType = (From row In dtPositionType.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployee.PositionType_Code And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
        End If
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "PositionType", rStrCultureCode), strOldPositionType, strNewPositionType, GetRowColor(lstChanges, "PositionType_Desc", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Position", rStrCultureCode), rObjEmployeeOld.Designation, rObjEmployee.Designation, GetRowColor(lstChanges, "Designation", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "ReportingTo", rStrCultureCode), rObjEmployeeOld.ReportingTo_Name, rObjEmployee.ReportingTo_Name, GetRowColor(lstChanges, "ReportingTo_Name", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "HOD", rStrCultureCode), rObjEmployeeOld.HOD_Name, rObjEmployee.HOD_Name, GetRowColor(lstChanges, "HOD_Name", strBackColor1, strBackColor2), blnShowPrev)

        'If Not String.IsNullOrEmpty(rObjEmployeeOld.Employee_Group) Or Not String.IsNullOrEmpty(rObjEmployee.Employee_Group) Then
        '  strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "EmployeeGroup", rStrCultureCode), rObjEmployeeOld.Employee_Group, rObjEmployee.Employee_Group, GetRowColor(lstChanges, "Employee_Group", strBackColor1, strBackColor2), blnShowPrev)
        'End If
        If GeneralManager.GetEmployeeLocationMaster() Then
            strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Location", rStrCultureCode), rObjEmployeeOld.Location_Desc, rObjEmployee.Location_Desc, GetRowColor(lstChanges, "Location_Code", strBackColor1, strBackColor2), blnShowPrev)
        Else
            strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Location", rStrCultureCode), rObjEmployeeOld.Location, rObjEmployee.Location, GetRowColor(lstChanges, "Location", strBackColor1, strBackColor2), blnShowPrev)
        End If
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Ext", rStrCultureCode), rObjEmployeeOld.Ext_Number, rObjEmployee.Ext_Number, GetRowColor(lstChanges, "Ext_Number", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "DID", rStrCultureCode), rObjEmployeeOld.DID_Number, rObjEmployee.DID_Number, GetRowColor(lstChanges, "DID_Number", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "MobilePhoneNumber", rStrCultureCode), rObjEmployeeOld.Phone_Number, rObjEmployee.Phone_Number, GetRowColor(lstChanges, "Phone_Number", strBackColor1, strBackColor2), blnShowPrev)

        If GeneralManager.GetBuildingAccessCardVisibility() Then
            Dim strOldValue As String = rObjEmployeeOld.Building_Card & IIf(rObjEmployeeOld.BuildingCard_HandoverDate <> "", " <br>(" & GeneralManager.GetGlobalResourceObject("Caption", "HandoverDate", rStrCultureCode) & ": " & rObjEmployeeOld.BuildingCard_HandoverDate & ")", String.Empty)
            Dim strNewValue As String = rObjEmployee.Building_Card & IIf(rObjEmployee.BuildingCard_HandoverDate <> "", " <br>(" & GeneralManager.GetGlobalResourceObject("Caption", "HandoverDate", rStrCultureCode) & ": " & rObjEmployee.BuildingCard_HandoverDate & ")", String.Empty)
            strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetBuildingAccessCardLabel() & GeneralManager.GetGlobalResourceObject("Caption", GeneralManager.GetAccessCardCaption.Replace(" ", ""), rStrCultureCode), strOldValue, strNewValue, IIf(String.Compare(strOldValue, strNewValue, True) <> 0, strBackColor1, strBackColor2), blnShowPrev)
        End If
        If GeneralManager.GetEmployeeCardVisibility() Then
            Dim strOldValue As String = rObjEmployeeOld.Employee_Card & IIf(rObjEmployeeOld.EmployeeCard_HandoverDate <> "", " <br>(" & GeneralManager.GetGlobalResourceObject("Caption", "HandoverDate", rStrCultureCode) & ": " & rObjEmployeeOld.EmployeeCard_HandoverDate & ")", String.Empty)
            Dim strNewValue As String = rObjEmployee.Employee_Card & IIf(rObjEmployee.EmployeeCard_HandoverDate <> "", " <br>(" & GeneralManager.GetGlobalResourceObject("Caption", "HandoverDate", rStrCultureCode) & ": " & rObjEmployee.EmployeeCard_HandoverDate & ")", String.Empty)
            strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Employee Card", rStrCultureCode), strOldValue, strNewValue, IIf(String.Compare(strOldValue, strNewValue, True) <> 0, strBackColor1, strBackColor2), blnShowPrev)
        End If

        Dim strOldRequiredEmailDesc As String = ""
        Dim strNewRequiredEmailDesc As String = ""
        Dim dtYesNo As DataTable = MasterManager.GetMasterListActive("SYSYESNO", String.Empty).Tables(0)
        If dtYesNo IsNot Nothing Then
            strOldRequiredEmailDesc = (From row In dtYesNo.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployeeOld.Required_Email And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
            strNewRequiredEmailDesc = (From row In dtYesNo.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployee.Required_Email And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
        End If
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "RequiredEmail", rStrCultureCode), strOldRequiredEmailDesc, strNewRequiredEmailDesc, GetRowColor(lstChanges, "Required_Email", strBackColor1, strBackColor2), blnShowPrev)

        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", rStrCultureCode), rObjEmployeeOld.AD_Account, rObjEmployee.AD_Account, GetRowColor(lstChanges, "AD_Account", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Email", rStrCultureCode), rObjEmployeeOld.Email, rObjEmployee.Email, GetRowColor(lstChanges, "Email", strBackColor1, strBackColor2), blnShowPrev)

        If (blnShowBankAccountDetail) Then
            strHtml = strHtml & "<BankAccountDetail>"
        End If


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
        Dim dtEmpStatus As DataTable = MasterManager.GetMasterListActive("SYSEMPLOYEEHEADSTATUS", String.Empty).Tables(0)
        If dtEmpStatus IsNot Nothing Then
            strOldStatusDesc = (From row In dtEmpStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployeeOld.Status And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
            strNewStatusDesc = (From row In dtEmpStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjEmployee.Status And row.Field(Of String)("Culture_Code") = rStrCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
        End If
        strHtml = strHtml & GetHTMLEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Status", rStrCultureCode), strOldStatusDesc, strNewStatusDesc, GetRowColor(lstChanges, "Status_Desc", strBackColor1, strBackColor2), blnShowPrev)

        strHtml = strHtml & "</table>"


        Return strHtml
    End Function

    Public Shared Function GetHTMLEmployeeBankDetail(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee, ByVal rStrCultureCode As String, Optional ByVal blnShowPrev As Boolean = True) As String
        Dim strHtml As String = ""
        Dim strBackColor1 As String = "#fde783"
        Dim strBackColor2 As String = "white"
        Dim lstChanges As List(Of String) = Nothing

        If rObjEmployee Is Nothing Then Return strHtml.ToString()

        lstChanges = CompareEmployeeBankDetail(rObjEmployee, rObjEmployeeOld)

        strHtml = strHtml & GetHTMLEmployeeRow("Bank Account Status", rObjEmployeeOld.BankAccount_Status, rObjEmployee.BankAccount_Status, GetRowColor(lstChanges, "BankAccount_Status", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow("Bank Account Name", rObjEmployeeOld.Bank_Account_Name, rObjEmployee.Bank_Account_Name, GetRowColor(lstChanges, "Bank_Account_Name", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow("Bank Account Number", rObjEmployeeOld.Bank_Account_No, rObjEmployee.Bank_Account_No, GetRowColor(lstChanges, "Bank_Account_No", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow("Bank Code", rObjEmployeeOld.Bank_Account_BankCode, rObjEmployee.Bank_Account_BankCode, GetRowColor(lstChanges, "Bank_Account_BankCode", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLEmployeeRow("Branch Code", rObjEmployeeOld.Bank_Account_BranchCode, rObjEmployee.Bank_Account_BranchCode, GetRowColor(lstChanges, "Bank_Account_BranchCode", strBackColor1, strBackColor2), blnShowPrev)


        Return strHtml
    End Function
    Public Shared Function GetHTMLUAMInstancesRow(ByVal rStrValue As String, ByVal rStrBackColor As String) As String
        'If blnShowPrev Then Return "<tr valign=top style='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrOldValue & "</td><td width=250>" & rStrNewValue & "</td></tr>"
        Return "<tr valign=top style='background-color: " & rStrBackColor & ";'><td width=250>" & rStrValue & "</td></tr>"
    End Function

    Public Shared Function GetHTMLUAMInstancesList(ByVal dsUAMList As DataSet) As String
        Dim strHtml As String = ""
        Dim strBackColor1 As String = "#fde783"
        Dim strBackColor2 As String = "white"
        Dim lstChanges As List(Of String) = Nothing

        If dsUAMList Is Nothing Then Return strHtml.ToString()
        If dsUAMList.Tables.Count = 0 Then Return strHtml.ToString()
        If dsUAMList.Tables(0) Is Nothing Then Return strHtml.ToString()
        If dsUAMList.Tables(0).Rows.Count = 0 Then Return strHtml.ToString()

        Dim dtList As DataTable = dsUAMList.Tables(0)



        strHtml = strHtml & "<br><br><b><u>UAM List</u></b><br><br>"
        strHtml = strHtml & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"

        strHtml = strHtml & "<tr style='background-color:#f4d028;'><th width=150 > UAM Instances </th></tr>"

        For Each drRow As DataRow In dtList.Rows()
            strHtml = strHtml & GetHTMLUAMInstancesRow(drRow("UAM_Instances"), strBackColor2)

        Next

        strHtml = strHtml & "</table>"


        Return strHtml
    End Function

    Public Shared Function SendEmailEmployeeNotification_ConfirmBankAccount(ByVal Emp_ID As String) As MessageObject
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strEmailMessageHR As String = ""
        Dim strEmailMessageAdminIT As String = ""
        Dim strDomainURL As String = ""
        Dim strEmailCC As String = ""
        Dim objCurrentUser As User = Nothing
        Dim objMessage As MessageObject = New MessageObject
        Dim strEmailNotification As String = GeneralManager.GetYesCode

        Dim rObjEmployee = GetEmployee(Emp_ID, objMessage)

        If Not (rObjEmployee Is Nothing) Then
            Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rObjEmployee.OrgStruct_Code, objMessage)
            If objOrgStruct IsNot Nothing Then
                strEmailNotification = objOrgStruct.Email_Notification
            End If

            '--- Get the from
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the subject
            'strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateSubject")
            'strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
            'strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
            'strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode)))
            strEmailSubject = "Confirmation of Bank Account - " & rObjEmployee.Employee_ID & " " & rObjEmployee.Employee_Name


            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateMessage")

            objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
            strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHRManager, objMessage)

            strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

            Dim strBankAccountDetail = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountDetailMessage")

            strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", strBankAccountDetail)


            strEmailMessage = strEmailMessage.Replace("Dear All, <br><br>", "Dear All, <br><br>Bank account information for ")
            strEmailMessage = strEmailMessage.Replace("<LastDate>", "")
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", "Confirmed")
            strEmailMessage = strEmailMessage.Replace("<br><UAMList>", "")
            strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
            strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjEmployee.Employee_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", rObjEmployee.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)


            strEmailMessage = EmployeeManager.genEmailBankAccountDetailMessage_BankDetail(rObjEmployee, strEmailMessage, objMessage)

            'strEmailMessage = strEmailMessage.Replace("<Bank_Account_Name>", rObjEmployee.Bank_Account_Name)
            'strEmailMessage = strEmailMessage.Replace("<Bank_Name>", rObjEmployee.Bank_Account_BankName + " (" + rObjEmployee.Bank_Account_BankCode + ")")
            'strEmailMessage = strEmailMessage.Replace("<Branch_Name>", rObjEmployee.Bank_Account_BranchName + " (" + rObjEmployee.Bank_Account_BranchCode + ")")
            'strEmailMessage = strEmailMessage.Replace("<Bank_Account_No>", rObjEmployee.Bank_Account_No)

            If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

        End If


        Return objMessage
    End Function

    Public Shared Function getExitClearanceReceipientList(strEmailRecepient As String, ByVal rObjEmployee As Employee, objMessage As MessageObject) As String

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
        End If

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
        End If


        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
        End If

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)
        End If



        Dim lstHandover_CS As List(Of HandoverItem) = HandoverItemManager.GetHandoverItems(rObjEmployee.Employee_ID, "", "", "", "", "", GeneralManager.GetItemProviderCorporateSecretaryCode(), "", "", GeneralManager.GetStatusActive, GeneralManager.GetHandoverItemDetailStatusIssued, "", "", objMessage)
        If (lstHandover_CS IsNot Nothing) Then
            If (lstHandover_CS.Count > 0) Then
                strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupCSNotify, objMessage)
            End If
        End If




        '--- Sending  Supervisor & HOD
        Dim objUserEmail As User
        Dim lstEmail As List(Of Employee)
        '--- Get recipient from User_Head
        objUserEmail = UserManager.GetUser(rObjEmployee.ReportingTo_ID, objMessage)
        If objUserEmail Is Nothing Then
            '--- if not exists, get it from Employee_Head
            lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.ReportingTo_ID, objMessage, "")
            If lstEmail.Count > 0 Then
                If strEmailRecepient = "" Then
                    strEmailRecepient = lstEmail.Item(0).Email.Trim
                Else
                    strEmailRecepient = strEmailRecepient & ";" & lstEmail.Item(0).Email.Trim
                End If
            End If
            '2017.11.07 Fix send employee email only to primary email
            'strEmailRecepient = String.Join(";", (From e As Employee In lstEmail Select e.Email.Trim).ToArray())
        Else
            If strEmailRecepient = "" Then
                strEmailRecepient = objUserEmail.Email.Trim
            Else
                strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
            End If
        End If

        If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
            '--- Get recipient from User_Head
            objUserEmail = UserManager.GetUser(rObjEmployee.HOD_ID, objMessage)
            If objUserEmail Is Nothing Then
                '--- if not exists, get it from Employee_Head
                lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.HOD_ID, objMessage, "")
                If lstEmail.Count > 0 Then
                    If strEmailRecepient = "" Then
                        strEmailRecepient = lstEmail.Item(0).Email.Trim
                    Else
                        strEmailRecepient = strEmailRecepient & ";" & lstEmail.Item(0).Email.Trim
                    End If
                End If
                '2017.11.07 Fix send employee email only to primary email
                'strEmailCC = String.Join(";", (From e As Employee In lstEmail Select e.Email.Trim).ToArray())
            Else
                If strEmailRecepient = "" Then
                    strEmailRecepient = objUserEmail.Email.Trim
                Else
                    strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
                End If
            End If

        End If

        Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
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

        Return strEmailRecepient
    End Function

    Public Shared Function getExitClearanceReceipientList_Reminder(strEmailRecepient As String, ByVal rObjEmployee As Employee, ByVal objExitClearance As ExitClearance, objMessage As MessageObject) As String

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
        End If

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
        End If


        If objExitClearance.Admin_Status = GeneralManager.GetExitClearancePendingStatus Then
            If strEmailRecepient = "" Then
                strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
            Else
                strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
            End If
        End If

        If objExitClearance.Corsec_Status = GeneralManager.GetExitClearancePendingStatus Then
            If strEmailRecepient = "" Then
                strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupCSNotify, objMessage)
            Else
                strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupCSNotify, objMessage)
            End If
        End If

        'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, objMessage)

        If objExitClearance.Supervisor_Status = GeneralManager.GetExitClearancePendingStatus Then

            '--- Sending  Supervisor & HOD
            Dim objUserEmail As User
            Dim lstEmail As List(Of Employee)
            '--- Get recipient from User_Head
            objUserEmail = UserManager.GetUser(rObjEmployee.ReportingTo_ID, objMessage)
            If objUserEmail Is Nothing Then
                '--- if not exists, get it from Employee_Head
                lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.ReportingTo_ID, objMessage, "")
                If lstEmail.Count > 0 Then
                    If strEmailRecepient = "" Then
                        strEmailRecepient = lstEmail.Item(0).Email.Trim
                    Else
                        strEmailRecepient = strEmailRecepient & ";" & lstEmail.Item(0).Email.Trim
                    End If
                End If
                '2017.11.07 Fix send employee email only to primary email
                'strEmailRecepient = String.Join(";", (From e As Employee In lstEmail Select e.Email.Trim).ToArray())
            Else
                If strEmailRecepient = "" Then
                    strEmailRecepient = objUserEmail.Email.Trim
                Else
                    strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
                End If
            End If

            If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
                '--- Get recipient from User_Head
                objUserEmail = UserManager.GetUser(rObjEmployee.HOD_ID, objMessage)
                If objUserEmail Is Nothing Then
                    '--- if not exists, get it from Employee_Head
                    lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.HOD_ID, objMessage, "")
                    If lstEmail.Count > 0 Then
                        If strEmailRecepient = "" Then
                            strEmailRecepient = lstEmail.Item(0).Email.Trim
                        Else
                            strEmailRecepient = strEmailRecepient & ";" & lstEmail.Item(0).Email.Trim
                        End If
                    End If
                    '2017.11.07 Fix send employee email only to primary email
                    'strEmailCC = String.Join(";", (From e As Employee In lstEmail Select e.Email.Trim).ToArray())
                Else
                    If strEmailRecepient = "" Then
                        strEmailRecepient = objUserEmail.Email.Trim
                    Else
                        strEmailRecepient = strEmailRecepient & ";" & objUserEmail.Email.Trim
                    End If
                End If

            End If

            Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, objMessage)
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

        End If

        Return strEmailRecepient
    End Function

    'Public Shared Function SendEmailEmployeeNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As MessageObject
    '    Dim strEmailFrom As String = ""
    '    Dim strEmailRecepient As String = ""
    '    Dim strEmailSubject As String = ""
    '    Dim strEmailMessage As String = ""
    '    Dim strEmailMessageHR As String = ""
    '    Dim strEmailMessageAdminIT As String = ""
    '    Dim strDomainURL As String = ""
    '    Dim strEmailCC As String = ""
    '    Dim blnRecipientHROnly As Boolean = False
    '    Dim blnAdminIT As Boolean = False
    '    Dim blnHRIncluded As Boolean = False
    '    Dim blnSOPNotify As Boolean = False
    '    Dim objCurrentUser As User = Nothing
    '    Dim objMessage As MessageObject = New MessageObject
    '    Dim strEmailNotification As String = GeneralManager.GetYesCode
    '    Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rObjEmployee.OrgStruct_Code, objMessage)
    '    If objOrgStruct IsNot Nothing Then
    '        strEmailNotification = objOrgStruct.Email_Notification
    '    End If

    '    If rObjEmployee.Email_Notify = "N" Then
    '        strEmailNotification = GeneralManager.GetNoCode
    '    End If

    '    '--- Get the from
    '    strEmailFrom = GeneralManager.GetEmailAddress

    '    '--- Get the subject
    '    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateSubject")

    '    '--- Get the content of the Email template.
    '    If rObjEmployee.Action = "INSERT" Or (rObjEmployee.Action = "UPDATE" And rObjEmployee.Status = GeneralManager.GetStatusPending And rObjEmployeeOld.Status = GeneralManager.GetEmployeeStatusPendingReview) Then
    '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeNewMessage")
    '    Else
    '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateMessage")
    '    End If

    '    If rObjEmployee.OfficialLast_Date <> rObjEmployeeOld.OfficialLast_Date Or rObjEmployee.PhysicalLast_Date <> rObjEmployeeOld.PhysicalLast_Date Then
    '        If rObjEmployee.OfficialLast_Date = "" Then
    '            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationCancelSubject")
    '        Else
    '            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationSubject")
    '        End If

    '        'don't send email if Enable_Resignation_Email = false
    '        If rObjEmployee.PhysicalLast_Date = "" Then
    '            If rObjEmployeeOld.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
    '        Else
    '            If rObjEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
    '        End If

    '    ElseIf rObjEmployee.OfficialLast_Date <> "" Or rObjEmployee.PhysicalLast_Date <> "" Then
    '        If rObjEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
    '    End If


    '    objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    '    Dim lstChanges As List(Of String) = CompareEmployee(rObjEmployee, rObjEmployeeOld)
    '    Dim strEmployeeEmail As String = GetEmployeeEmailRecipients(rObjEmployee.Employee_ID, objMessage)


    '    If strEmailNotification = GeneralManager.GetYesCode Then

    '        If rObjEmployee.Action = "INSERT" Or
    '          (rObjEmployeeOld.Status = GeneralManager.GetEmployeeStatusPendingReview And rObjEmployee.Status = GeneralManager.GetStatusPending) Then
    '            '--- Get the recepient
    '            'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)

    '            '-- get IT group involved in notification email while create new employee 10152019
    '            'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupIT, objMessage)
    '            ' replace IT group to ITNotifyGrp
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)

    '            strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
    '            strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    '            blnHRIncluded = True
    '            'strEmailCC = strEmailCC & ";" & GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    '        ElseIf rObjEmployee.Status = GeneralManager.GetStatusPending Then
    '            '--- Get the recepient
    '            'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
    '            'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    '            '-- get IT group involved in notification email while create new employee 10152019
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)

    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)

    '            strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
    '            strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    '            blnHRIncluded = True

    '        ElseIf rObjEmployee.PhysicalLast_Date <> rObjEmployeeOld.PhysicalLast_Date Then

    '            strEmailCC = strEmailCC & ";" & strEmployeeEmail

    '            strEmailRecepient = getExitClearanceReceipientList(strEmailRecepient, rObjEmployee, objMessage)
    '            blnHRIncluded = True

    '        Else

    '            'update 
    '            'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    '            If Not (objCurrentUser Is Nothing) Then
    '                strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
    '            End If


    '            'IT & ADMIN request for UAM email notification(When there Is Employee update) 

    '            Dim ls_AdminIT As New List(Of String) From {"Employee_Name", "Joined_Date", "OrgStruct_Short_Name", "Department_Desc", "Ext_Number", "DID_Number", "Phone_Number", "ReportingTo_Name", "HOD_Name", IIf(GeneralManager.GetEmployeeLocationMaster(), "Location_Code", "Location"), "Building_Card", "Employee_Card"}

    '            If (lstChanges.Intersect(ls_AdminIT).Any()) Then
    '                blnAdminIT = True
    '            End If

    '            Dim ls_SOPNotify As New List(Of String) From {"Employee_Name", "OrgStruct_Short_Name", "Department_Desc"}

    '            If (lstChanges.Intersect(ls_SOPNotify).Any()) Then
    '                blnSOPNotify = True
    '            End If

    '            blnRecipientHROnly = True
    '        End If
    '    End If

    '    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
    '    strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

    '    'Replace the following with actual values
    '    strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    '    strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
    '    If rObjEmployee.Action = "INSERT" Then
    '        strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetCultureCode)))
    '        strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetENLanguage).ToLower())
    '        strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetCultureCode))
    '    Else
    '        strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode)))
    '        strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage).ToLower())
    '        strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode))
    '    End If

    '    strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
    '    strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

    '    strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
    '    strEmailMessage = strEmailMessage.Replace("<EmployeeEmail>", strEmployeeEmail.Replace(";", ", "))
    '    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    '    If rObjEmployee.Status = GeneralManager.GetStatusPending Or rObjEmployee.Action = "INSERT" Then
    '        strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False, True))
    '        strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, False, True))
    '    Else
    '        strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, True, True))
    '        strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, True, True))
    '    End If



    '    If blnRecipientHROnly = False Then
    '        If strEmailNotification = GeneralManager.GetYesCode Then
    '            If strEmailRecepient <> "" And lstChanges.Count > 0 Then
    '                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage.Replace("<UAMList>", "").Replace("<BankAccountDetail>", ""), GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
    '            End If
    '        End If

    '    End If

    '    Dim dsUAMlist As DataSet = New DataSet
    '    EmployeeManager.GetActiveEmployeeAllInstances(rObjEmployee.Employee_ID, dsUAMlist)
    '    strEmailMessage = strEmailMessage.Replace("<UAMList>", GetHTMLUAMInstancesList(dsUAMlist))
    '    'T & ADMIN request for UAM email notification(When there is Employee update) 

    '    If (blnAdminIT = True) Then
    '        strEmailRecepient = ""
    '        'strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupIT, objMessage)
    '        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
    '        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)

    '        If (blnSOPNotify = True) Then
    '            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetSOPNotify, objMessage)
    '        End If
    '        strEmailMessageAdminIT = strEmailMessage.Replace("<BankAccountDetail>", "")

    '        If strEmailRecepient <> "" And lstChanges.Count > 0 Then
    '            If strEmailNotification = GeneralManager.GetYesCode Then
    '                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessageAdminIT, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
    '            End If
    '        End If
    '    End If

    '    'content for HR only

    '    If (blnHRIncluded = False) Then
    '        strEmailRecepient = ""
    '        strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    '        'Cindy request no more bank account info
    '        strEmailMessageHR = strEmailMessage.Replace("<BankAccountDetail>", "")

    '        'If (GeneralManager.GetUAMSiteName().ToUpper = "UAM SG") Then

    '        '    If rObjEmployee.Status = GeneralManager.GetStatusPending Or rObjEmployee.Action = "INSERT" Then
    '        '        strEmailMessageHR = strEmailMessage.Replace("<BankAccountDetail>", GetHTMLEmployeeBankDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False))
    '        '    Else
    '        '        strEmailMessageHR = strEmailMessage.Replace("<BankAccountDetail>", GetHTMLEmployeeBankDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, True))
    '        '    End If

    '        'Else
    '        '    strEmailMessageHR = strEmailMessage.Replace("<BankAccountDetail>", "")
    '        'End If

    '        If strEmailRecepient <> "" And lstChanges.Count > 0 Then
    '            If strEmailNotification = GeneralManager.GetYesCode Then
    '                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessageHR, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
    '            End If

    '        End If

    '        'End If
    '    End If


    '    If strEmailNotification = GeneralManager.GetNoCode Then
    '        strEmailRecepient = objCurrentUser.Email.Trim()

    '        strEmailMessageHR = strEmailMessage.Replace("<BankAccountDetail>", "")

    '        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessageHR, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

    '    End If

    '    Return objMessage
    'End Function


    Public Shared Function SendEmailEmployeeNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee) As MessageObject
        Dim strEmailFrom As String = GeneralManager.GetEmailAddress()
        Dim strEmailRecepient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateSubject")
        Dim strEmailMessage As String = ""
        Dim strEmailMessageAdminIT As String = ""
        Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

        Dim objMessage As New MessageObject()
        Dim objCurrentUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID(), objMessage)

        Dim strEmailNotification As String = GeneralManager.GetYesCode
        Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rObjEmployee.OrgStruct_Code, objMessage)
        If objOrgStruct IsNot Nothing Then strEmailNotification = objOrgStruct.Email_Notification
        If rObjEmployee.Email_Notify = "N" Then strEmailNotification = GeneralManager.GetNoCode

        ' Determine message template
        If rObjEmployee.Action = "INSERT" OrElse (rObjEmployee.Action = "UPDATE" AndAlso rObjEmployee.Status = GeneralManager.GetStatusPending AndAlso rObjEmployeeOld.Status = GeneralManager.GetEmployeeStatusPendingReview) Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeNewMessage")
        Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeUpdateMessage")
        End If

        ' Handle resignation scenarios
        If rObjEmployee.OfficialLast_Date <> rObjEmployeeOld.OfficialLast_Date OrElse rObjEmployee.PhysicalLast_Date <> rObjEmployeeOld.PhysicalLast_Date Then
            strEmailSubject = If(rObjEmployee.OfficialLast_Date = "",
            GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationCancelSubject"),
            GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeResignationSubject"))

            If (rObjEmployee.PhysicalLast_Date = "" AndAlso rObjEmployeeOld.Enable_Resignation_Email = GeneralManager.GetNoCode) OrElse
           (rObjEmployee.PhysicalLast_Date <> "" AndAlso rObjEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode) Then
                Return New MessageObject()
            End If
        ElseIf rObjEmployee.OfficialLast_Date <> "" OrElse rObjEmployee.PhysicalLast_Date <> "" Then
            If rObjEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then Return New MessageObject()
        End If

        ' Prepare change list
        Dim lstChanges As List(Of String) = CompareEmployee(rObjEmployee, rObjEmployeeOld)
        Dim strEmployeeEmail As String = GetEmployeeEmailRecipients(rObjEmployee.Employee_ID, objMessage)

        ' Determine email recipients
        If strEmailNotification = GeneralManager.GetYesCode Then
            If rObjEmployee.Action = "INSERT" OrElse
           (rObjEmployeeOld.Status = GeneralManager.GetEmployeeStatusPendingReview AndAlso rObjEmployee.Status = GeneralManager.GetStatusPending) Then

                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)

                strEmailCC &= ";" & objCurrentUser.Email.Trim()
                strEmailCC &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

            ElseIf rObjEmployee.Status = GeneralManager.GetStatusPending Then
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, objMessage)
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, objMessage)

                strEmailCC &= ";" & objCurrentUser.Email.Trim()
                strEmailCC &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

            ElseIf rObjEmployee.PhysicalLast_Date <> rObjEmployeeOld.PhysicalLast_Date Then
                strEmailCC &= ";" & strEmployeeEmail
                strEmailRecepient = getExitClearanceReceipientList(strEmailRecepient, rObjEmployee, objMessage)

            Else

                'Normal employee profile Update

                If objCurrentUser IsNot Nothing Then strEmailCC &= ";" & objCurrentUser.Email.Trim()
                strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

                Dim ls_AdminIT As New List(Of String) From {
                    "Employee_Name", "Joined_Date", "OrgStruct_Short_Name", "Department_Desc",
                    "Ext_Number", "DID_Number", "Phone_Number", "ReportingTo_Name", "HOD_Name",
                    If(GeneralManager.GetEmployeeLocationMaster(), "Location_Code", "Location"),
                    "Building_Card", "Employee_Card"
                }

                If lstChanges.Intersect(ls_AdminIT).Any() Then
                    strEmailRecepient = ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITNotify, objMessage)
                    strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAdminNotify, objMessage)
                End If

                Dim ls_SOPNotify As New List(Of String) From {"Employee_Name", "OrgStruct_Short_Name", "Department_Desc"}

                If lstChanges.Intersect(ls_SOPNotify).Any() Then
                    strEmailRecepient &= ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetSOPNotify, objMessage)
                End If

            End If
        End If

        ' Subject replacements
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID).Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        If rObjEmployee.Action = "INSERT" Then
            strEmailSubject = strEmailSubject.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetCultureCode))
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetENLanguage).ToLower())
            strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetCultureCode))
        Else
            strEmailSubject = strEmailSubject.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode))
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage).ToLower())
            strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode))
        End If

        ' Common replacements
        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<EmployeeEmail>", strEmployeeEmail.Replace(";", ", "))
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

        ' Add UAM List BEFORE sending email
        Dim dsUAMlist As New DataSet
        EmployeeManager.GetActiveEmployeeAllInstances(rObjEmployee.Employee_ID, dsUAMlist)
        strEmailMessage = strEmailMessage.Replace("<UAMList>", GetHTMLUAMInstancesList(dsUAMlist))

        ' Add detail section
        If rObjEmployee.Status = GeneralManager.GetStatusPending OrElse rObjEmployee.Action = "INSERT" Then
            strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False, True))
            strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, False, True))
        Else
            strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, True, True))
            strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, True, True))
        End If

        ' Final email messages
        ' remove BankAccountDetail requested by HR Cindy
        strEmailMessage = strEmailMessage.Replace("<BankAccountDetail>", "")

        ' Main Email
        If strEmailNotification = GeneralManager.GetYesCode AndAlso strEmailRecepient <> "" AndAlso lstChanges.Count > 0 Then
            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
        End If

        ' Silent update fallback
        If strEmailNotification = GeneralManager.GetNoCode Then
            strEmailRecepient = objCurrentUser.Email.Trim()
            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
        End If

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
            If rObjEmployeeOld.AD_Account.Trim <> "" And rObjEmployeeOld.AD_Account.Trim <> rObjEmployee.AD_Account.Trim Then
                strEmailMessage = strEmailMessage.Replace("<ADAccount>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetENLanguage) & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", GeneralManager.GetENLanguage) & ": " & rObjEmployeeOld.AD_Account & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "After", GeneralManager.GetENLanguage) & ": " & rObjEmployee.AD_Account)
                strEmailMessage = strEmailMessage.Replace("<ADAccount2>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetCultureCode) & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", GeneralManager.GetCultureCode) & ": " & rObjEmployeeOld.AD_Account & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "After", GeneralManager.GetCultureCode) & ": " & rObjEmployee.AD_Account)
            Else
                strEmailMessage = strEmailMessage.Replace("<ADAccount>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetENLanguage) & ": " & rObjEmployee.AD_Account)
                strEmailMessage = strEmailMessage.Replace("<ADAccount2>", GeneralManager.GetGlobalResourceObject("Caption", "ADAccount", GeneralManager.GetCultureCode) & ": " & rObjEmployee.AD_Account)
            End If

            If rObjEmployeeOld.Email.Trim <> "" And rObjEmployeeOld.Email.Trim <> rObjEmployee.Email.Trim Then
                strEmailMessage = strEmailMessage.Replace("<Email>", GeneralManager.GetGlobalResourceObject("Caption", "Email", GeneralManager.GetENLanguage) & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", GeneralManager.GetENLanguage) & ": " & rObjEmployeeOld.Email & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "After", GeneralManager.GetENLanguage) & ": " & rObjEmployee.Email)
                strEmailMessage = strEmailMessage.Replace("<Email2>", GeneralManager.GetGlobalResourceObject("Caption", "Email", GeneralManager.GetCultureCode) & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "Before", GeneralManager.GetCultureCode) & ": " & rObjEmployeeOld.Email & "<br>" & GeneralManager.GetGlobalResourceObject("Caption", "After", GeneralManager.GetCultureCode) & ": " & rObjEmployee.Email)
            Else
                strEmailMessage = strEmailMessage.Replace("<Email>", GeneralManager.GetGlobalResourceObject("Caption", "Email", GeneralManager.GetENLanguage) & ": " & rObjEmployee.Email)
                strEmailMessage = strEmailMessage.Replace("<Email2>", GeneralManager.GetGlobalResourceObject("Caption", "Email", GeneralManager.GetCultureCode) & ": " & rObjEmployee.Email)
            End If

        End If

        If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

        Return objMessage
    End Function

    Public Shared Function SendEmailToHRReview(ByVal rObjEmployee As Employee) As MessageObject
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
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeReviewSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeReviewMessage")

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHRManager, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHRManager, objMessage)
        End If
        objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

        strEmailCC = objCurrentUser.Email

        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
        strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        If rObjEmployee.Action = "INSERT" Then
            strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetCultureCode)))
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetENLanguage).ToLower())
        Else
            strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetCultureCode)))
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Caption", "Updated", GeneralManager.GetENLanguage).ToLower())
        End If

        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
        strEmailMessage = strEmailMessage.Replace("<UAM>", GeneralManager.GetUAMSiteName())

        If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)

        Return objMessage
    End Function

    Public Shared Function SendEmailToHRRejected(ByVal rObjEmployee As Employee) As MessageObject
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
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeRejectedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeRejectedMessage")

        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHRManager, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHRManager, objMessage)
        End If
        objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

        strEmailCC = objCurrentUser.Email

        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
        strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        strEmailSubject = strEmailSubject.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetCultureCode)))

        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<TransactionType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Created", GeneralManager.GetCultureCode)))

        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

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
        If rObjEmployeeOld Is Nothing Then rObjEmployeeOld = New Employee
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

    Public Shared Function SendEmailToSupervisorNotification(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee,
                                                             ByVal rStrConnString As String, ByVal rStrNavigateUrl As String,
                                                             ByVal strEmailPrefix As String) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()
        Dim strCurrentUserID As String
        Dim strSOPAdmin As String = ""
        '--- Get the from
        Dim strEmailFrom As String = GeneralManager.GetEmailAddress

        '--- Get the subject
        Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailSupervisorNotificationSubject")

        '--- Get the content of the Email template.
        Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailSupervisorNotificationMessage")
        Dim strReportingTo As String = ""

        ''--- Get the recepient
        Dim strEmailRecipient As String = String.Empty
        Dim strEmailCC As String
        Dim objSupervisor As Employee

        If rObjEmployee.ReportingTo_ID <> "" Then
            objSupervisor = GetEmployee(rObjEmployee.ReportingTo_ID, rStrConnString, objMessage)
            If objSupervisor IsNot Nothing Then
                strReportingTo = objSupervisor.Employee_Name
                strEmailRecipient = strEmailRecipient & ";" & GetEmployeeEmailRecipients(rObjEmployee.ReportingTo_ID, rStrConnString, objMessage)
            End If
        End If

        '---- HOD if not same as REPORTING TO
        If rObjEmployee.ReportingTo_ID <> rObjEmployee.HOD_ID Then
            strEmailRecipient = strEmailRecipient & ";" & GetEmployeeEmailRecipients(rObjEmployee.HOD_ID, rStrConnString, objMessage)
        End If

        Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployee.ReportingTo_ID, rStrConnString, objMessage)
        For i = 0 To lstDelegatee.Count - 1
            strEmailRecipient = strEmailRecipient & ";" & GetEmployeeEmailRecipients(lstDelegatee(i).Delegatee_ID, rStrConnString, objMessage)
        Next



        '--- Get current user and CC
        strCurrentUserID = GeneralManager.GetCurrentUserID
        If strCurrentUserID = "" Then strCurrentUserID = "ADMIN"
        Dim objCurrentUser As User = UserManager.GetUser(strCurrentUserID, objMessage)

        strEmailCC = objCurrentUser.Email
        If rObjEmployeeOld Is Nothing Then rObjEmployeeOld = New Employee

        'strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, rStrConnString, objMessage)
        'strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, rStrConnString, objMessage)
        'strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, rStrConnString, objMessage)
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupAllModules, rStrConnString, objMessage)
        'strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, rStrConnString, objMessage)
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, rStrConnString, objMessage)
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupITADMIN, rStrConnString, objMessage)
        strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetSOPNotify, rStrConnString, objMessage)


        Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("/EmployeeEntry.aspx", rStrNavigateUrl) & "?id=" & rObjEmployee.Employee_ID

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

        If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID, strEmailPrefix)

        Return objMessage
    End Function

    Public Shared Function SendEmailToNotifyEmployeeInactive(ByVal rObjEmployee As Employee, ByVal rObjEmployeeOld As Employee,
                                                             ByVal rStrConnString As String, ByVal rStrNavigateUrl As String,
                                                             ByVal strEmailPrefix As String) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()
        Dim strCurrentUserID As String
        Dim strSOPAdmin As String = ""

        rObjEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, objMessage)
        rObjEmployee.Action = "UPDATE"
        rObjEmployee.Status = GeneralManager.GetStatusInactive

        '--- Get the from
        Dim strEmailFrom As String = GeneralManager.GetEmailAddress

        '--- Get the subject
        Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeDeactivatedNotificationSubject")

        '--- Get the content of the Email template.
        Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeDeactivatedNotificationMessage")
        Dim strReportingTo As String = ""

        ''--- Get the recepient
        Dim strEmailRecipient As String = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetSOPNotify, rStrConnString, objMessage)
        Dim strEmailCC As String




        '--- Get current user and CC
        strCurrentUserID = GeneralManager.GetCurrentUserID
        If strCurrentUserID = "" Then strCurrentUserID = "ADMIN"
        Dim objCurrentUser As User = UserManager.GetUser(strCurrentUserID, objMessage)

        strEmailCC = objCurrentUser.Email
        If rObjEmployeeOld Is Nothing Then rObjEmployeeOld = New Employee



        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)

        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<EmployeeDetail>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetENLanguage, False))
        strEmailMessage = strEmailMessage.Replace("<EmployeeDetail2>", GetHTMLEmployeeDetail(rObjEmployee, rObjEmployeeOld, GeneralManager.GetCultureCode, False))
        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)


        If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID, strEmailPrefix)

        Return objMessage
    End Function

    Public Shared Function SendExitReminderEmailBeforePhysicalLastDate(ByVal rIntDaysBefore As Integer, Optional ByVal rStrNow As String = "") As MessageObject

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
        Dim intDaysBefore As Integer = 0

        Dim objMessage As MessageObject = New MessageObject
        strEmailFrom = GeneralManager.GetEmailAddress

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        lstEmployee = EmployeeDB.GetEmployeesByPhysicalLastDate(GeneralManager.GetCurrentCompanyCode, rIntDaysBefore, objMessage, rStrNow)
        If lstEmployee.Count = 0 Then Return objMessage

        For i = 0 To lstEmployee.Count - 1
            Dim objEmployee As Employee = lstEmployee(i)

            strEmailRecepient = ""
            strEmailCC = ""

            '--- Get the subject
            strEmailSubject = Resources.Message.EmailExitReminderSubject
            strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmployee.Employee_ID)
            strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmployee.Employee_Name)

            Dim lstExitClearance = ExitClearanceDB.GetExitClearances(GeneralManager.GetCurrentCompanyCode, objEmployee.Employee_ID, "", "", "", "", "", GeneralManager.GetStatusActive, "", "", "", objMessage)
            If lstExitClearance.Count = 0 Then
                Continue For
            End If

            strEmailRecepient = getExitClearanceReceipientList_Reminder(strEmailRecepient, objEmployee, lstExitClearance(0), objMessage)
            strEmailMessage = GetEmailMessage(GeneralManager.GetEmailNoForSupervisor, objEmployee, objMessage)

            If Not objEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then
                If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)
            End If


            '--- Sending email to employee
            'TOCHECK: 2017.12.27 Fixing on Employee email
            strEmailRecepient = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, objMessage)
            'strEmailRecepient = objEmployee.Email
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

    Public Shared Function SendExitReminderEmailOnPhysicalLastDate(ByVal rIntDaysBefore As Integer, Optional ByVal rStrNow As String = "") As MessageObject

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
        'Dim j As Integer
        Dim intDaysBefore As Integer = 0

        Dim objMessage As MessageObject = New MessageObject
        strEmailFrom = GeneralManager.GetEmailAddress

        Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
        Dim strStartDate As String = Now().Date.ToString()
        Dim strEndDate As String = Now().Date.ToString()
        If rStrNow <> "" Then
            strStartDate = rStrNow
            strEndDate = rStrNow
        End If

        lstExitClearance = ExitClearanceDB.GetExitClearances(GeneralManager.GetCurrentCompanyCode, "", "", "", "", "", "", GeneralManager.GetStatusActive, strStartDate, strEndDate, "", objMessage)
        If lstExitClearance.Count = 0 Then Return objMessage

        For i = 0 To lstExitClearance.Count - 1

            Dim objExitClearance = lstExitClearance(i)

            Dim objEmployee As Employee = EmployeeManager.GetEmployee(objExitClearance.Employee_ID, objMessage)


            strEmailRecepient = ""
            strEmailCC = ""

            '--- Get the subject
            strEmailSubject = Resources.Message.EmailExitReminderSubject
            strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmployee.Employee_ID)
            strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmployee.Employee_Name)

            strEmailRecepient = getExitClearanceReceipientList_Reminder(strEmailRecepient, objEmployee, objExitClearance, objMessage)

            strEmailMessage = GetEmailMessage(GeneralManager.GetEmailNoForHOD, objEmployee, objMessage, objExitClearance)
            If strEmailRecepient <> "" Then

                If Not objEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then
                    objMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)
                End If

                If objMessage.MsgCode = "" Then
                    '---Update ReminderDate 
                    objEmployee.ExitClearance_ReminderDate = Now()
                    objEmployee.Action = "UPDATE"
                    EmployeeDB.UpdateExitClearanceReminderDate(objEmployee, objMessage)
                End If
            End If

        Next

        Return objMessage
    End Function

    Public Shared Function SendExitReminderEmailAfterPhysicalLastDate(ByVal rStrDate As String) As MessageObject

        Dim strEmailFrom As String = ""
        Dim strEmailRecipient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strDomainURL As String = ""
        Dim strEmailCC As String = ""
        Dim strLimitedAdminEmail As String = ""
        Dim strAllAdminEmail As String = ""
        Dim strItemProviderEmail As String = ""
        Dim strHREmail As String = ""
        Dim i As Integer
        Dim intDaysBefore As Integer = 0
        Dim strFilteredDate As String = ""

        Dim objMessage As MessageObject = New MessageObject
        strEmailFrom = GeneralManager.GetEmailAddress

        If rStrDate <> "" Then
            strFilteredDate = rStrDate
        Else
            strFilteredDate = Now.Date.ToString()
        End If

        Dim lstExitClearance As List(Of ExitClearance) = ExitClearanceDB.GetExitClearancesAfterPhysicalLastDate(strFilteredDate, objMessage)
        If lstExitClearance.Count = 0 Then Return objMessage

        For i = 0 To lstExitClearance.Count - 1

            Dim objExitClearance = lstExitClearance(i)

            Dim objEmployee As Employee = EmployeeManager.GetEmployee(objExitClearance.Employee_ID, objMessage)

            strEmailRecipient = ""
            strEmailCC = ""

            strEmailRecipient = getExitClearanceReceipientList_Reminder(strEmailRecipient, objEmployee, objExitClearance, objMessage)

            '--- Get the subject
            strEmailSubject = Resources.Message.EmailExitReminderAfterPhysicalLastDateSubject
            strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmployee.Employee_ID)
            strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmployee.Employee_Name)


            strEmailMessage = Resources.Message.EmailExitReminderAfterPhysicalLastDateMessage
            strEmailMessage = strEmailMessage.Replace("<Employee_Name>", objEmployee.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<PhysicalLast_Day>", objEmployee.PhysicalLast_Date)
            strEmailMessage = strEmailMessage.Replace("<HandoverItems>", GetHandoverItems(objEmployee, GeneralManager.GetENLanguage, objMessage, objExitClearance))
            strEmailMessage = strEmailMessage.Replace("<HandoverItems2>", GetHandoverItems(objEmployee, GeneralManager.GetUserCulture, objMessage, objExitClearance))

            strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            If strEmailRecipient <> "" Then
                If Not objEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode Then
                    objMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeReminder, objEmployee.Employee_ID)
                End If

                If objMessage.MsgCode = "" Then
                    '---Update ReminderDate 
                    objEmployee.ExitClearance_ReminderDate = strFilteredDate
                    objEmployee.Action = "UPDATE"
                    EmployeeDB.UpdateExitClearanceReminderDate(objEmployee, objMessage)
                End If
            End If

        Next

        Return objMessage
    End Function

    Public Shared Function SendEmployeeReplacementEmail(ByVal rStrPositionType As String, ByVal rStrEmpID As String, ByVal rStrReplacedEmpID As String) As MessageObject
        Dim blnSamePerson As Boolean = False
        Dim objMessage As MessageObject = New MessageObject()
        Dim strEmpName As String = ""
        Dim strReplacedEmpName As String = ""
        Dim strEmployeePosition As String = ""
        Dim strEmployeeList As String = ""

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rStrEmpID, objMessage)
        strEmpName = objEmployee.Employee_Name

        Dim objNewEmployee As Employee = EmployeeManager.GetEmployee(rStrReplacedEmpID, objMessage)
        strReplacedEmpName = objNewEmployee.Employee_Name

        If rStrPositionType = GeneralManager.GetPositionSupervisor Then
            strEmployeePosition = GeneralManager.GetGlobalResourceObject("Caption", "Supervisor", GeneralManager.GetCultureCode)
        ElseIf rStrPositionType = GeneralManager.GetPositionHOD Then
            strEmployeePosition = GeneralManager.GetGlobalResourceObject("Caption", "HOD", GeneralManager.GetCultureCode)
        End If

        '--- Get the from
        Dim strEmailFrom As String = GeneralManager.GetEmailAddress

        '--- Get the subject
        Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeReplacementSubject")

        '--- Get the content of the Email template.
        Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeReplacementMessage")

        ''--- Get the recepient HR group
        Dim strEmailRecipient As String = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

        '--- Get current user and CC
        Dim strEmailCC As String = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)

        Dim lstEmployee As List(Of Employee) = Nothing
        If rStrPositionType = GeneralManager.GetPositionSupervisor Then
            lstEmployee = GetEmployeesExceptDelegatee("", "", "", "", "a", rStrEmpID, "", "", "", objMessage, "", False)
        ElseIf rStrPositionType = GeneralManager.GetPositionHOD Then
            lstEmployee = GetEmployeesExceptDelegatee("", "", "", "", "a", "", rStrEmpID, "", "", objMessage, "", False)
        End If
        lstEmployee.RemoveAll(Function(a) UCase(a.Employee_ID) = UCase(rStrEmpID))

        If lstEmployee IsNot Nothing Then
            If lstEmployee.Count > 0 Then
                strEmployeeList = "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"
                strEmployeeList &= "<tr style='background-color:#f4d028;'><td style='width:300px'>" & GeneralManager.GetGlobalResourceObject("Caption", "EmployeeName", GeneralManager.GetENLanguage) & "</td></tr>"
                strEmployeeList &= String.Join("", (From obj In lstEmployee Select "<tr><td>" & obj.Employee_Name & "</td></tr>").ToList())
                strEmployeeList &= "</table>"
            Else
                strEmployeeList = GeneralManager.GetGlobalResourceObject("Message", "GridNoRecord", GeneralManager.GetENLanguage)
            End If
        End If

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rStrEmpID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", strEmpName)
        strEmailSubject = strEmailSubject.Replace("<EmployeePosition>", strEmployeePosition)

        strEmailMessage = strEmailMessage.Replace("<EmployeePosition>", strEmployeePosition)
        strEmailMessage = strEmailMessage.Replace("<ToEmployeeID>", rStrReplacedEmpID)
        strEmailMessage = strEmailMessage.Replace("<ToEmployeeName>", strReplacedEmpName)
        strEmailMessage = strEmailMessage.Replace("<FromEmployeeID>", rStrEmpID)
        strEmailMessage = strEmailMessage.Replace("<FromEmployeeName>", strEmpName)
        strEmailMessage = strEmailMessage.Replace("<EmployeeList>", strEmployeeList)

        If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeExit, rStrEmpID)

        Return objMessage
    End Function

    Private Shared Function GetHandoverItems(ByVal rObjEmployee As Employee, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject, Optional rObjExitClearance As ExitClearance = Nothing) As String
        Dim strHandoverItemDetail As String = ""
        Dim lstHandoverItemDetail As List(Of HandoverItem)
        lstHandoverItemDetail = HandoverItemManager.GetHandoverItemDetailsByEmployeeID(rObjEmployee.Employee_ID, rObjMessage, "")
        If lstHandoverItemDetail.Count > 0 Then
            strHandoverItemDetail = strHandoverItemDetail + "<table border='1' width='850px' bordercolor='BLACK' cellpadding='4' cellspacing='0'><tr style='background-color:#f4d028;'><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Department", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "Qty", rStrCultureCode) & "</th><th>" & GeneralManager.GetGlobalResourceObject("Caption", "IssuedDate", rStrCultureCode) & "</th></tr>"

            For Each objHandoverItem As HandoverItem In lstHandoverItemDetail

                Dim blnShow As Boolean = True
                '--- check the exit clearance list which is pending
                If rObjExitClearance IsNot Nothing Then
                    If objHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderHRCode Then
                        blnShow = rObjExitClearance.HR_Status = GeneralManager.GetExitClearancePendingStatus
                    ElseIf objHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then
                        blnShow = rObjExitClearance.Corsec_Status = GeneralManager.GetExitClearancePendingStatus
                    ElseIf objHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
                        blnShow = rObjExitClearance.IT_Status = GeneralManager.GetExitClearancePendingStatus
                    End If
                End If
                If blnShow Then
                    strHandoverItemDetail = strHandoverItemDetail + "<tr><td><Department></td><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Date></td></tr>"
                    strHandoverItemDetail = strHandoverItemDetail.Replace("<Department>", objHandoverItem.ItemProvider_Desc)
                    strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Description>", objHandoverItem.Item_Description)
                    strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
                    strHandoverItemDetail = strHandoverItemDetail.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br/> "))
                    strHandoverItemDetail = strHandoverItemDetail.Replace("<Qty>", objHandoverItem.Quantity)
                    strHandoverItemDetail = strHandoverItemDetail.Replace("<Date>", objHandoverItem.Status_Date)
                End If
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

        strCheckList = "<table border='1' cellpadding='4' cellspacing='0' width='850px' bordercolor='BLACK'><tr style='background-color:#f4d028;'><th style='width:' 40%''>" & GeneralManager.GetGlobalResourceObject("Caption", "Department", rStrCultureCode) & "</th><th style='width:' 60%''>" & GeneralManager.GetGlobalResourceObject("Caption", "CheckList", rStrCultureCode) & "</th></tr>"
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
            If objExitClearanceDetail.ExitClearanceCheckList_Desc = GeneralManager.GetExitClearanceEmailForwardingCode Then
                strCheckList = strCheckList.Replace("<CheckList_Desc>", GeneralManager.GetExitClearanceEmailForwardingDesc)
            ElseIf objExitClearanceDetail.ExitClearanceCheckList_Desc = GeneralManager.GetExitClearanceEmailForwardingITCode Then
                strCheckList = strCheckList.Replace("<CheckList_Desc>", GeneralManager.GetExitClearanceEmailForwardingITDesc)
            ElseIf objExitClearanceDetail.ExitClearanceCheckList_Desc = GeneralManager.GetExitClearanceKeepEmailInDistributionListCode Then
                strCheckList = strCheckList.Replace("<CheckList_Desc>", GeneralManager.GetExitClearanceKeepEmailInDistributionListDesc)
            ElseIf objExitClearanceDetail.ExitClearanceCheckList_Desc = GeneralManager.GetBuildingAccessCardCode Then
                strCheckList = strCheckList.Replace("<CheckList_Desc>", GeneralManager.GetBuildingAccessCardLabel)
            Else
                strCheckList = strCheckList.Replace("<CheckList_Desc>", objExitClearanceDetail.ExitClearanceCheckList_Desc)
            End If


            strPreviousDepartmentCode = strCurrentDepartmentCode
        Next
        strCheckList = strCheckList & "</table>"

        Return strCheckList
    End Function
    Private Shared Function GetEmailMessage(ByVal rIntRecipientType As Integer, ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject, Optional rObjExitClearance As ExitClearance = Nothing) As String
        '----(ei ei) updated on 11/01/17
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
        ElseIf rIntRecipientType = 2 Or rIntRecipientType = 3 Then

            '--- Compose email to send to ItemProvider & Supervisor.
            strEmailMessage = Resources.Message.EmailExitReminderToOthersMessage
            strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjEmployee.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<PhysicalLast_Day>", rObjEmployee.PhysicalLast_Date)

            '--- Prepare HandoverItem
            strEmailMessage = strEmailMessage.Replace("<HandoverItems>", GetHandoverItems(rObjEmployee, GeneralManager.GetENLanguage, rObjMessage, rObjExitClearance))
            strEmailMessage = strEmailMessage.Replace("<HandoverItems2>", GetHandoverItems(rObjEmployee, GeneralManager.GetUserCulture, rObjMessage, rObjExitClearance))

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

    Public Shared Function SendEmailAcknowledgementAccessUpdate(ByVal robjExternalUser As External, ByVal rStrRoles As String) As MessageObject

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
        strEmailSubject = strEmailSubject.Replace("<Employee_ID>", robjExternalUser.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<Employee_Name>", robjExternalUser.User_Name)
        strEmailSubject = strEmailSubject.Replace("<Action>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", robjExternalUser.Action, GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", robjExternalUser.Action, GeneralManager.GetCultureCode)))
        strEmailSubject = strEmailSubject.Replace("<System_Name>", robjExternalUser.System_Description)

        '--- Get the body Message
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeAcknowledgementOfUpdateAccessMessage")
        strEmailMessage = strEmailMessage.Replace("<Actor>", objUserEmail.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Employee_ID>", robjExternalUser.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<Employee_Name>", robjExternalUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Action>", GeneralManager.GetGlobalResourceObject("Caption", robjExternalUser.Action, GeneralManager.GetENLanguage).ToLower())
        strEmailMessage = strEmailMessage.Replace("<Action2>", GeneralManager.GetGlobalResourceObject("Caption", robjExternalUser.Action, GeneralManager.GetCultureCode))
        strEmailMessage = strEmailMessage.Replace("<System_Name>", robjExternalUser.System_Description)
        strEmailMessage = strEmailMessage.Replace("<Roles>", LCase(rStrRoles))
        strEmailMessage = strEmailMessage.Replace("<Effective_Date>", IIf(robjExternalUser.Effective_Date <> "", robjExternalUser.Effective_Date, Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)))


        '---- SendEmail
        If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, robjExternalUser.Employee_ID)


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

    Public Shared Function GetActiveRequesterDelegation(ByVal rStrRequesterID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployee = EmployeeDB.GetActiveRequesterDelegation(GeneralManager.GetCurrentCompanyCode, rStrRequesterID, rStrConnString, rObjMessage)
            Return lstEmployee

        Catch ex As Exception
            Return lstEmployee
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
            lstEmployee = GetActiveRequesterDelegation(rStrRequesterID, GeneralManager.GetConnectionString, rObjMessage)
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
            ElseIf UserManager.GetAccessControl("RDEL009", objMessage) And (objRequester.Department_Code = GeneralManager.GetManagementDepartment Or objRequester.Department_Code = "MGMO") Then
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


    Public Shared Function GetDelegateeList(ByVal rStrUserGroupID As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrDepartmentDesc As String) As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()
        If (rStrDepartmentCode = GeneralManager.GetManagementDepartment Or rStrDepartmentCode = "MGMO") Then
            rStrDepartmentCode = ""
        End If
        dtsThis = EmployeeDB.GetDelegateeList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrOrgStructCode, rStrDepartmentCode, rStrDepartmentDesc, objMessage)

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

    Public Shared Function genEmailBankAccountDetailMessage_BankDetail(emp As Employee, strEmailMessage As String, ByRef objMessage As MessageObject) As String

        Dim Objuser As New Employee
        Objuser = emp

        Dim objMasterEmployeeBank As Employee = EmployeeManager.GetMasterEmployeeBankByBranchCode(Objuser.Bank_Account_BranchCode, objMessage)

        If Not (String.IsNullOrEmpty(objMasterEmployeeBank.Bank_Account_BankName)) Then
            Objuser.Bank_Account_BankName = objMasterEmployeeBank.Bank_Account_BankName
            Objuser.Bank_Account_BankCode = objMasterEmployeeBank.Bank_Account_ACHBankCode
        End If
        For Each ls In objMasterEmployeeBank.EmployeeBankList
            If (ls.ACHBranch_Code = Objuser.Bank_Account_ACHBranchCode) Then
                Objuser.Bank_Account_BranchName = ls.Branch_Name
                Objuser.Bank_Account_BranchCode = ls.ACHBranch_Code
            End If
        Next

        strEmailMessage = strEmailMessage.Replace("<Bank_Account_Name>", Objuser.Bank_Account_Name)
        strEmailMessage = strEmailMessage.Replace("<Bank_Name>", Objuser.Bank_Account_BankName + " (" + Objuser.Bank_Account_BankCode + ")")
        strEmailMessage = strEmailMessage.Replace("<Branch_Name>", Objuser.Bank_Account_BranchName + " (" + Objuser.Bank_Account_BranchCode + ")")
        strEmailMessage = strEmailMessage.Replace("<Bank_Account_No>", Objuser.Bank_Account_No)

        Return strEmailMessage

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

    Public Shared Function GetEmployeeEmailRecipients(ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrSeparator As String = ";") As String
        'get email from employee
        '27-Dec-2017 Fixing on Employee email
        ' Check User table --> if have, take user email
        ' If no user --> check employee table, take first email ONLY
        ' SORTING ON EMPLOYEE EMAIL: a.[Primary] Desc,a.Email

        Dim strEmails As String = ""

        'get email from user
        Dim objUser As User = UserManager.GetUser(rStrEmployeeID, rStrConnString, rObjMessage)
        Dim objEmployee As Employee = GetEmployee(rStrEmployeeID, rStrConnString, rObjMessage)

        'if employee existing in this instance but resigned..
        If Not objEmployee Is Nothing Then
            If objEmployee.Status <> GeneralManager.GetStatusActive Then
                Return ""
            End If
        End If

        If Not objUser Is Nothing AndAlso Not String.IsNullOrEmpty(objUser.Email) AndAlso Not (rStrSeparator & strEmails & rStrSeparator).Contains(rStrSeparator & objUser.Email.Trim() & rStrSeparator) Then
            strEmails = objUser.Email.Trim()
        End If

        If strEmails <> "" Then
            If (objUser.Status = GeneralManager.GetStatusActive) Then
                Return strEmails
            End If
        End If

        Dim lstEmail As List(Of Employee) = GetEmployeeEmails(rStrEmployeeID, rStrConnString, rObjMessage, "")
        Dim arrEmails As String() = (From item In lstEmail Where Trim(item.Email) <> "" Select item.Email.Trim()).ToArray()

        If arrEmails.Count > 0 Then
            strEmails = arrEmails(0)
        End If

        Return strEmails

    End Function



    Public Shared Function GetEmployeeEmailRecipients(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrSeparator As String = ";") As String
        Return GetEmployeeEmailRecipients(rStrEmployeeID, GeneralManager.GetConnectionString, rObjMessage, rStrSeparator)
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

            objMessage.MsgCode = ex.Message
            objMessage.MsgType = "E"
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

    Public Shared Function GetEmployeeEmailByUserGroup(ByVal rStrUserGroupCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrRequest_SysNo As String = "") As String
        Dim strEmail As String = ""
        Try
            rObjMessage = New MessageObject()
            strEmail = EmployeeDB.GetEmployeeEmailByUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupCode, rStrConnString, rObjMessage, rStrRequest_SysNo)
            Return strEmail
        Catch ex As Exception
            Return strEmail
            Throw
        End Try

    End Function

    Public Shared Function GetEmployeeEmailByUserGroup(ByVal rStrUserGroupCode As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrRequest_SysNo As String = "") As String
        Dim strEmail As String = ""
        Try
            rObjMessage = New MessageObject()
            strEmail = GetEmployeeEmailByUserGroup(rStrUserGroupCode, GeneralManager.GetConnectionString, rObjMessage, rStrRequest_SysNo)
            Return strEmail
        Catch ex As Exception
            Return strEmail
            Throw
        End Try

    End Function
#End Region

#Region "Public Function (Employee Action)"

    Public Shared Function GetLastEmployeeAction(ByVal rStrEmployeeID As String, ByVal rStrActionCode As String, ByRef rObjMessage As MessageObject) As Employee
        Dim objEmployee As Employee = New Employee

        Try
            objEmployee = GetLastEmployeeAction(rStrEmployeeID, rStrActionCode, GeneralManager.GetConnectionString, rObjMessage)
            Return objEmployee
        Catch ex As Exception
            Return objEmployee
            Throw
        End Try

    End Function

    Public Shared Function GetLastEmployeeAction(ByVal rStrEmployeeID As String, ByVal rStrActionCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee Action data.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = New Employee

        Try

            rObjMessage = New MessageObject()
            objEmployee = EmployeeDB.GetLastEmployeeAction(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrActionCode, rStrConnString, rObjMessage)
            Return objEmployee

        Catch ex As Exception
            Return objEmployee
            Throw
        End Try

    End Function

    Public Shared Function InsertEmployeeAction(ByVal rObjEmployee As Employee) As MessageObject
        Dim objMessage As MessageObject = Nothing

        Try
            objMessage = New MessageObject()
            objMessage = InsertEmployeeAction(rObjEmployee, GeneralManager.GetConnectionString)
            Return objMessage
        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function InsertEmployeeAction(ByVal rObjEmployee As Employee, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Employee insertion/updating.                              ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()


            Call EmployeeDB.InsertEmployeeAction(rObjEmployee, GeneralManager.GetConnectionString, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

#End Region


#Region "Public Function (Employee Bank Account)"


    Public Shared Function GetMasterEmployeeBankByBranchCode(ByVal rStrBranchCode As String, ByRef rObjMessage As MessageObject) As Employee
        Dim objMasterEmployeeBank As Employee = New Employee
        Try
            objMasterEmployeeBank = GetMasterEmployeeBankByBranchCode(rStrBranchCode, GeneralManager.GetConnectionString, rObjMessage)
            Return objMasterEmployeeBank
        Catch ex As Exception
            Return objMasterEmployeeBank
            Throw
        End Try

    End Function


    Public Shared Function GetMasterEmployeeBankByBranchCode(ByVal rStrBranchCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Master Employee Bank data.                                             ---
        '-----------------------------------------------------------------------------------------
        Dim objMasterEmployeeBank As Employee = New Employee

        Try

            rObjMessage = New MessageObject()
            objMasterEmployeeBank = EmployeeDB.GetMasterEmployeeBankByBranchCode(GeneralManager.GetCurrentCompanyCode, rStrBranchCode, rStrConnString, rObjMessage)
            Return objMasterEmployeeBank

        Catch ex As Exception
            Return objMasterEmployeeBank
            Throw
        End Try

    End Function

    Public Shared Function GetMasterEmployeeBank(ByVal rStrBankCode As String, ByVal rStrBranchCode As String, ByRef rObjMessage As MessageObject) As Employee
        Dim objMasterEmployeeBank As Employee = New Employee
        Try
            objMasterEmployeeBank = GetMasterEmployeeBank(rStrBankCode, rStrBranchCode, GeneralManager.GetConnectionString, rObjMessage)
            Return objMasterEmployeeBank
        Catch ex As Exception
            Return objMasterEmployeeBank
            Throw
        End Try

    End Function

    Public Shared Function GetMasterEmployeeBank(ByVal rStrBankCode As String, ByVal rStrBranchCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Master Employee Bank data.                                             ---
        '-----------------------------------------------------------------------------------------
        Dim objMasterEmployeeBank As Employee = New Employee

        Try

            rObjMessage = New MessageObject()
            objMasterEmployeeBank = EmployeeDB.GetMasterEmployeeBank(GeneralManager.GetCurrentCompanyCode, rStrBankCode, rStrBranchCode, rStrConnString, rObjMessage)
            Return objMasterEmployeeBank

        Catch ex As Exception
            Return objMasterEmployeeBank
            Throw
        End Try

    End Function


    Public Shared Function GetMasterEmployeeBanks(ByVal rStrBankName As String, ByVal rStrBankCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)
        Dim lstEmployeeBank As List(Of Employee) = New List(Of Employee)
        Try
            lstEmployeeBank = GetMasterEmployeeBanks(rStrBankName, rStrBankCode, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
            Return lstEmployeeBank
        Catch ex As Exception
            Return lstEmployeeBank
            Throw
        End Try

    End Function

    Public Shared Function GetMasterEmployeeBanks(ByVal rStrBankName As String, ByVal rStrBankCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Employee Action data.                                             ---
        '-----------------------------------------------------------------------------------------
        Dim lstEmployeeBank As List(Of Employee) = New List(Of Employee)

        Try

            rObjMessage = New MessageObject()
            lstEmployeeBank = EmployeeDB.GetMasterEmployeeBanks(GeneralManager.GetCurrentCompanyCode, rStrBankName, rStrBankCode, rStrConnString, rObjMessage, rStrSort)
            Return lstEmployeeBank

        Catch ex As Exception
            Return lstEmployeeBank
            Throw
        End Try

    End Function



    Public Shared Function GetMasterEmployeeBanksForDropdown() As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Master Employee Bank (ACTIVE ONLY)                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = Nothing


        dtsThis = EmployeeDB.GetMasterEmployeeBanksForDropdown()

        Return dtsThis

    End Function

    Public Shared Function GetMasterEmployeeBankBranchsForDropdown(rStrBranchCode As String) As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Master Employee Bank (ACTIVE ONLY)                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = Nothing

        dtsThis = EmployeeDB.GetMasterEmployeeBankBranchsForDropdown(rStrBranchCode)

        Return dtsThis

    End Function


    Public Shared Function UpdateMasterEmployeeBank(ByVal rObjEmployee As Employee) As MessageObject
        Dim objMessage As MessageObject = Nothing

        Try
            objMessage = New MessageObject()

            objMessage = UpdateMasterEmployeeBank(rObjEmployee, GeneralManager.GetConnectionString)
            Return objMessage
        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function UpdateMasterEmployeeBank(ByVal rObjEmployee As Employee, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Employee insertion/updating.                              ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjEmployee.LastUpdated_By = GeneralManager.GetCurrentUserID
            rObjEmployee.Created_By = GeneralManager.GetCurrentUserID

            Call EmployeeDB.UpdateMasterEmployeeBank(rObjEmployee, rStrConnString, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function validateDefaultSystem_byPosition(ByVal objSystemAccess As SystemAccess, ByVal PositionType_Code As String, ByVal objMessage As MessageObject) As Boolean

        Dim rtn = False
        If (objSystemAccess.Navigate_Url.Contains("RCSUserBrowse")) Then

            If PositionType_Code = GeneralManager.GetPositionTemporaryStaff Or PositionType_Code = GeneralManager.GetPositionNormalStaffNoAccess Then

            Else
                rtn = True
            End If

        ElseIf (objSystemAccess.Navigate_Url.Contains("HDPUserBrowse")) Then

            If PositionType_Code = GeneralManager.GetPositionTemporaryStaff Or PositionType_Code = GeneralManager.GetPositionNormalStaffNoAccess Then

            Else
                rtn = True
            End If

        ElseIf (objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse")) Then

            If PositionType_Code = GeneralManager.GetPositionNormalStaffNoAccess Then
            Else
                rtn = True
            End If

        ElseIf (objSystemAccess.System_Description.ToUpper().Contains("UAM")) Then

            If PositionType_Code = GeneralManager.GetPositionHOD Or PositionType_Code = GeneralManager.GetPositionSupervisor Or PositionType_Code = GeneralManager.GetPositionRequester Then
                rtn = True
            End If

        ElseIf (objSystemAccess.EMS_Project_Code.Contains("E1-RCS")) Then

            rtn = True

        ElseIf (objSystemAccess.System_Description.ToUpper().Contains("OAS")) Then

            rtn = True

        End If

        Return rtn

    End Function
#End Region

End Class
