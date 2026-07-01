Imports System.IO
Imports NPOI.HSSF.UserModel
Imports NPOI.SS.UserModel
Imports NPOI.XSSF.UserModel
Imports System.Data.SqlClient
Imports System.Data
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Web
 
Public Class EmployeeImportManager
  Dim lstAllMsg As List(Of String) = New List(Of String)()
  Dim lstErrorDB As List(Of String) = New List(Of String)()
  Dim lstNewEmployee As List(Of String) = New List(Of String)
  Dim mapHeader As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()
  Dim lstEmployeeWarning As List(Of Employee) = New List(Of Employee)()
  Dim GlstEmployeeExcel As List(Of Employee) = New List(Of Employee)()
  Dim GstrEmpID As String

#Region "Private" 

  Private Const Color_LightYellow = "#fde783"
  Private Const Color_White = "WHITE"
  Private Const Color_Red = "RED"

  Private Function GetMapHeader(ByVal rstrHeader As String) As Integer
    If rstrHeader.ToUpper = "UAMInstance".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_UAMInstance)
    If rstrHeader.ToUpper = "EmployeeID".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_EmployeeID)
    If rstrHeader.ToUpper = "EmployeeName".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_EmployeeName)
    If rstrHeader.ToUpper = "BankAccountName".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_BankAccountName)
    If rstrHeader.ToUpper = "HireDate".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_HireDate)
    If rstrHeader.ToUpper = "DeptDesc".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_DeptDesc)
    If rstrHeader.ToUpper = "UAMAccess".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_UAMAccess)
    If rstrHeader.ToUpper = "PositionDesc".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_PositionDesc)
    If rstrHeader.ToUpper = "Supervisor".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_Supervisor)
    If rstrHeader.ToUpper = "HOD".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_HOD)
    If rstrHeader.ToUpper = "LastDate".ToUpper Then Return mapHeader(GeneralManager.GetEmployeeExcelHeaderMap_LastDate)

    Return ""
  End Function

  Private Function GetEmployeeRecordFromExcel(ByVal rStrEmployeeID As String, ByVal rStrUAMInstance As String) As Employee
    Dim objEmployee As Employee = Nothing

    If GlstEmployeeExcel Is Nothing Then Return objEmployee

    For Each objEmployee In GlstEmployeeExcel
      If objEmployee.Employee_ID = rStrEmployeeID Then
        If (rStrUAMInstance = objEmployee.UAM_Instance Or objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_Both) And _
          objEmployee.UAM_Instance <> GeneralManager.GetUAMInstanceUAM_NA Then
          Return objEmployee
        End If
      End If 
    Next
    Return Nothing
    'Return New Employee
  End Function

  Private Function GetEmployeeListFromExcel() As List(Of Employee)
    Return GlstEmployeeExcel
  End Function


#End Region

#Region "Import Data"

  Public Sub ImportData(ByRef rlstAllMsg As List(Of String))
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)()
    Dim lstEmployeeExcel As List(Of Employee) = New List(Of Employee)()
    Dim ObjMessage As MessageObject = New MessageObject()

    Dim strNow As String = Now().ToString(GeneralManager.GetDateTimeFullFormatConfig)
    Dim strDestination As String = GeneralManager.GetUAMExcelPath() & "PROCESSED\" & strNow.Replace(":", "-")
    Dim strProcessFolderPath As String = GeneralManager.GetUAMExcelPath() & "PROCESSING\"
    Dim strFailedFolderPath As String = GeneralManager.GetUAMExcelPath() & "FAILED\" & strNow.Replace(":", "-")

    Dim strError As String = ""
    Dim strNewEmp As String = ""
    Dim blnShowHeader As Boolean = True

    Dim filePaths_Process() As String = Nothing
    Dim filePaths() As String = Nothing

    Try

      'creating processing folder
      If Not Directory.Exists(strProcessFolderPath) Then
        Directory.CreateDirectory(strProcessFolderPath)
      End If


      filePaths_Process = Directory.GetFiles(strProcessFolderPath)
      filePaths = Directory.GetFiles(GeneralManager.GetUAMExcelPath())

      'delete all files in processing folder
      'For Each filePath As String In filePaths_Process
      '  File.Delete(filePath)
      'Next

      'stop if processing folder has file 
      If filePaths_Process.Length > 0 Then
        Exit Sub
      End If

      'copy file to processing folder
      For Each filePath As String In filePaths
        File.Copy(filePath, strProcessFolderPath & "\" & Path.GetFileName(filePath), True)
        File.Delete(filePath)
      Next
      filePaths_Process = Directory.GetFiles(strProcessFolderPath)

      'read file from processing folder
      For Each filePath As String In filePaths_Process
        lstAllMsg.Clear()
        rlstAllMsg.Clear()
        lstErrorDB.Clear()
        lstNewEmployee.Clear()
        GlstEmployeeExcel.Clear()
        GstrEmpID = ""
        strError = ""
        strNewEmp = ""

        If filePath.ToLower().EndsWith(".xls") Or filePath.ToLower().EndsWith(".xlsx") Then
          strError = ValidateExcelFileName(Path.GetFileName(filePath))
          blnShowHeader = False
          If strError = "" Then
            blnShowHeader = True
            LoadEmployeeExcelFile(Path.GetFileName(filePath), filePath, False, ObjMessage)
            If GlstEmployeeExcel.Count > 0 Then
              lstEmployeeExcel = GetEmployeeListFromExcel()
              lstEmployee = ProcessData(GlstEmployeeExcel, True, ObjMessage)
            End If

            If lstEmployee.Count > 0 Then
              ImportEmployeeData(lstEmployee, lstErrorDB, lstNewEmployee, ObjMessage)
            End If

            If lstEmployeeWarning.Count > 0 Then
              AdditionalWarningMessage(ObjMessage)
            End If

          End If

          If lstErrorDB.Count > 0 Then
            lstAllMsg.AddRange(lstErrorDB)
          End If

          If rlstAllMsg.Count > 0 Then
            lstAllMsg.AddRange(rlstAllMsg)
          End If

          For Each strMsg In lstAllMsg
            strError = strError & strMsg
          Next

          'creating back up folder
          If Not Directory.Exists(strDestination) Then
            Directory.CreateDirectory(strDestination)
          End If

          If strError <> "" Then
            ObjMessage = SendEmailImportNotification(filePath, strDestination, strError, strNow, blnShowHeader)

          End If

          For Each strMsg In lstNewEmployee
            strNewEmp = strNewEmp & strMsg
          Next

          If lstNewEmployee.Count > 0 Then
            ObjMessage = SendEmailCreationNewEmployee(Path.GetFileName(filePath), strNewEmp, strNow)
          End If

          'copy file to backup folder
          File.Copy(filePath, strDestination & "\" & Path.GetFileName(filePath), True)

          'delete file in processing folder
          File.Delete(filePath)
        End If
      Next

      'ApprovalManager.TransferEffectiveUser(True, ObjMessage)
      GlstEmployeeExcel = New List(Of Employee)()

    Catch ex As Exception
      'creating failed folder

      If Not Directory.Exists(strFailedFolderPath) Then
        Directory.CreateDirectory(strFailedFolderPath)
      End If

      'copy file to failed folder
      filePaths_Process = Directory.GetFiles(strProcessFolderPath)
      For Each filePath As String In filePaths_Process
        File.Copy(filePath, strFailedFolderPath & "\" & Path.GetFileName(filePath), True)
      Next

      For Each filePath As String In filePaths
        'File.SetAttributes(filePath, FileAttributes.Normal)
        File.Delete(filePath)
      Next

      For Each filePath As String In filePaths_Process
        'File.SetAttributes(filePath, FileAttributes.Normal)
        File.Delete(filePath)
      Next
      strError = ""
      strError = ObjMessage.MsgCode
      'strError = strError.Replace("The given key was not present in the dictionary", Resources.Message.EmployeeImport_HeaderFileDoesNotMatch)
      SendEmailErrorMessage("Time: " & strNow & _
                                 "<br/><br/>EmpID: " & GstrEmpID & _
                                 "<br/><br/>Error: " & ex.Message.ToString & _
                                 "<br/><br/>ObjMessage MsgCode: " & ObjMessage.MsgCode & _
                                 "<br><br/>ObjMessage MsgBody: " & ObjMessage.MsgBody & _
                                 "<br/><br/>StackTrace: " & ex.StackTrace.ToString)
      SendEmailErrorNotification("Time: " & strNow & _
                                 "<br/><br/>Detail: " & ex.Message.ToString)
      GlstEmployeeExcel = New List(Of Employee)()
      Throw ex
    End Try
  End Sub

  Private Sub ImportEmployeeData(ByVal rLstEmployee As List(Of Employee), ByVal rlstError As List(Of String), ByVal rLstNew As List(Of String), ByRef rObjMessage As MessageObject)
    Dim ObjMessage As MessageObject = New MessageObject()
    Dim objExistingEmployee As Employee
    Dim objExistingEmployeeOther As Employee
    Dim lstExistingEmployee As List(Of Employee) = New List(Of Employee)
    Dim lstEmailEmployee As List(Of Employee) = New List(Of Employee)
    Dim lstEmployeeExcel As List(Of Employee) = New List(Of Employee)


    Dim lstChanges As List(Of String) = New List(Of String)
    Dim lstChanges_Transfer As List(Of String) = New List(Of String)
    Dim lstChanges_Temp As List(Of String) = New List(Of String)
    'Dim blnValid As Boolean = False
    Dim strMsg As String = ""
    Dim strFullMsg As String = ""
    Dim strAction As String = ""
    Dim strConnString As String = ""
    Dim strConnString2 As String = ""


    Dim strAddMsg As String = "<br/>"
    Dim strTemp As String = "<br/>"
    Dim strBackColor As String = Color_White
    Dim strHighlightColor As String = Color_LightYellow  'light yellow 

    Dim objExistingEmployeeTransfer As EmployeeTransferHistory = Nothing
    Dim objEmployeeTransfer As EmployeeTransferHistory = New EmployeeTransferHistory()

    Dim objMaster As Master = New Master()

    Dim blnCancelTransfer As Boolean
    Dim blnExisting As Boolean

    Try
      rlstError.Clear()
      rLstNew.Clear()
      For Each objEmployee In rLstEmployee
        'blnValid = False
        GstrEmpID = objEmployee.Employee_ID
        objEmployee.Created_By = GeneralManager.GetSystemDesc
        objEmployee.LastUpdated_By = GeneralManager.GetSystemDesc

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        lstSystemAccess = MasterManager.GetSYS_UAMInstance(objEmployee.UAM_Instance, ObjMessage)

        ' 
        For Each objSystemAccess As SystemAccess In lstSystemAccess
          strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
          lstChanges = New List(Of String)
          blnCancelTransfer = False
          objEmployeeTransfer = New EmployeeTransferHistory()

          If objEmployee.OfficialLast_Date = GeneralManager.GetOfficialLastDate_Default Then
            objEmployee.OfficialLast_Date = ""
            objEmployee.PhysicalLast_Date = ""
            objEmployee.PhysicalLast_Reminder = ""
            objEmployee.Enable_Resignation_Email = ""
          End If

          objEmployee.ReportingTo_Name = GetEmployeeName(objEmployee.ReportingTo_ID, objSystemAccess.System_Code, strConnString)
          objEmployee.HOD_Name = GetEmployeeName(objEmployee.HOD_ID, objSystemAccess.System_Code, strConnString)


          objExistingEmployee = Nothing
          objExistingEmployee = EmployeeManager.GetEmployee(objEmployee.Employee_ID, strConnString, ObjMessage)


          If objExistingEmployee IsNot Nothing Then

            lstChanges = EmployeeManager.CompareEmployeeImport(objEmployee, objExistingEmployee)

            objExistingEmployeeTransfer = Nothing
            objExistingEmployeeTransfer = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryPendingStatus(objEmployee.Employee_ID, strConnString, ObjMessage)

            If objEmployee.Department_Code = objExistingEmployee.Department_Code And objExistingEmployeeTransfer IsNot Nothing Then
              EmployeeTransferHistoryManager.DeleteEmployeeTransferHistory(objExistingEmployeeTransfer, strConnString)
              blnCancelTransfer = True
            End If

            If Not blnCancelTransfer And _
              (lstChanges.Contains("Department_Desc") Or objExistingEmployeeTransfer IsNot Nothing) And _
               objExistingEmployee.Status = GeneralManager.GetStatusActive Then

              lstChanges_Transfer = New List(Of String)
              objEmployeeTransfer.Company_Code = objEmployee.Company_Code
              objEmployeeTransfer.Employee_ID = objEmployee.Employee_ID
              objEmployeeTransfer.Sequence = "999"
              objEmployeeTransfer.OrgStruct_Code = objEmployee.OrgStruct_Code
              objEmployeeTransfer.Department_Code = objEmployee.Department_Code
              objEmployeeTransfer.Department_Desc = objEmployee.Department_Desc
              objEmployeeTransfer.HOD_ID = objEmployee.HOD_ID
              objEmployeeTransfer.HOD_Name = objEmployee.HOD_Name
              objEmployeeTransfer.ReportingTo_ID = objEmployee.ReportingTo_ID
              objEmployeeTransfer.ReportingTo_Name = objEmployee.ReportingTo_Name
              objEmployeeTransfer.Designation = objEmployee.Designation
              objEmployeeTransfer.PositionType_Code = objEmployee.PositionType_Code
              objEmployeeTransfer.PositionType_Desc = objEmployee.PositionType_Desc
              objEmployeeTransfer.Status = "P"
              objEmployeeTransfer.Created_By = objEmployee.Created_By
              objEmployeeTransfer.LastUpdated_By = objEmployee.Created_By

              If objExistingEmployeeTransfer IsNot Nothing Then
                objEmployeeTransfer.Action = "UPDATE"
                objEmployeeTransfer.Commencement_Date = objExistingEmployeeTransfer.Commencement_Date
                objEmployeeTransfer.Ext_Number = objExistingEmployeeTransfer.Ext_Number
                objEmployeeTransfer.DID_Number = objExistingEmployeeTransfer.DID_Number
                objEmployeeTransfer.Location = objExistingEmployeeTransfer.Location
                objEmployeeTransfer.Sequence = objExistingEmployeeTransfer.Sequence
                lstChanges_Transfer = EmployeeManager.CompareEmployeeTransferImport(objEmployeeTransfer, objExistingEmployeeTransfer)
              Else
                objEmployeeTransfer.Action = "INSERT"
                objEmployeeTransfer.Ext_Number = objExistingEmployee.Ext_Number
                objEmployeeTransfer.DID_Number = objExistingEmployee.DID_Number
                objEmployeeTransfer.Location = objExistingEmployee.Location

                If objExistingEmployeeTransfer Is Nothing Then objExistingEmployeeTransfer = New EmployeeTransferHistory()
                objExistingEmployeeTransfer.Department_Desc = objExistingEmployee.Department_Desc
                objExistingEmployeeTransfer.PositionType_Desc = objExistingEmployee.PositionType_Desc
                objExistingEmployeeTransfer.Designation = objExistingEmployee.Designation
                objExistingEmployeeTransfer.ReportingTo_Name = objExistingEmployee.ReportingTo_Name
                objExistingEmployeeTransfer.HOD_Name = objExistingEmployee.HOD_Name
                lstChanges_Transfer = EmployeeManager.CompareEmployeeTransferImport(objEmployeeTransfer, objExistingEmployeeTransfer)
              End If

              If lstChanges_Transfer.Count > 0 Or objEmployeeTransfer.Action = "INSERT" Then
                EmployeeTransferHistoryDB.InsertUpdateEmployeeTransferHistory(objEmployeeTransfer, strConnString, ObjMessage)
              Else
                objEmployeeTransfer.Action = ""
              End If


            ElseIf lstChanges.Count > 0 And _
              (objExistingEmployee.Status = GeneralManager.GetStatusActive Or objExistingEmployee.Status = GeneralManager.GetStatusPending) Then
              objEmployee.Action = "UPDATE"
              objEmployee.Alias_Name = objExistingEmployee.Alias_Name
              objEmployee.Ext_Number = objExistingEmployee.Ext_Number
              objEmployee.DID_Number = objExistingEmployee.DID_Number
              objEmployee.Location = objExistingEmployee.Location
              objEmployee.AD_Account = objExistingEmployee.AD_Account
              objEmployee.Remarks = objExistingEmployee.Remarks
              objEmployee.Status = objExistingEmployee.Status

              If objEmployee.OfficialLast_Date <> "" Then
                objEmployee.PhysicalLast_Date = objExistingEmployee.PhysicalLast_Date
              End If


            ElseIf objExistingEmployee.Status = GeneralManager.GetStatusInactive Then
              strTemp = ""
              strTemp = objExistingEmployee.Status

              objEmployee.Action = "UPDATE"
              If objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_MMH Then
                lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_Others, ObjMessage)

              ElseIf objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_Others Then
                lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_MMH, ObjMessage)
              End If

              'always 1 loop only
              For Each objSystemAccess2 As SystemAccess In lstSystemAccess
                strConnString2 = GeneralManager.GetServerConnectionString(objSystemAccess2.Conn_ServerName, objSystemAccess2.Conn_DatabaseName, objSystemAccess2.Conn_UserId, objSystemAccess2.Conn_Password)
                objExistingEmployeeOther = Nothing
                objExistingEmployeeOther = EmployeeManager.GetEmployee(objEmployee.Employee_ID, strConnString2, ObjMessage)

                blnExisting = False
                If objExistingEmployeeOther IsNot Nothing Then
                  If objExistingEmployeeOther.Status <> GeneralManager.GetStatusInactive Then blnExisting = True
                End If

                If blnExisting Then
                  objEmployee.Alias_Name = objExistingEmployeeOther.Alias_Name
                  objEmployee.Ext_Number = objExistingEmployeeOther.Ext_Number
                  objEmployee.DID_Number = objExistingEmployeeOther.DID_Number
                  objEmployee.Location = objExistingEmployeeOther.Location
                  objEmployee.AD_Account = objExistingEmployeeOther.AD_Account
                  objEmployee.Remarks = objExistingEmployeeOther.Remarks

                  objEmployee.Status = objExistingEmployeeOther.Status
                  objMaster = Nothing
                  objMaster = MasterManager.GetMaster(objEmployee.Status, "SYSMASTERSTATUS", ObjMessage)
                  If objMaster IsNot Nothing Then objEmployee.Status_Desc = objMaster.Description

                  'objExistingEmployeeOther.Status = strTemp
                  'objMaster = Nothing
                  'objMaster = MasterManager.GetMaster(objExistingEmployeeOther.Status, "SYSMASTERSTATUS", ObjMessage)
                  'If objMaster IsNot Nothing Then objExistingEmployeeOther.Status_Desc = objMaster.Description

                  lstChanges.Add("Status_Desc")

                  lstEmailEmployee = EmployeeManager.GetEmployeeEmails(objExistingEmployeeOther.Employee_ID, strConnString2, ObjMessage, "")
                Else
                  objExistingEmployee = EmployeeManager.GetEmployee(objEmployee.Employee_ID, strConnString, ObjMessage)
                  objEmployee.Alias_Name = objExistingEmployee.Alias_Name
                  objEmployee.Ext_Number = objExistingEmployee.Ext_Number
                  objEmployee.DID_Number = objExistingEmployee.DID_Number
                  objEmployee.Location = objExistingEmployee.Location
                  objEmployee.AD_Account = objExistingEmployee.AD_Account
                  objEmployee.Remarks = objExistingEmployee.Remarks

                  lstEmailEmployee = EmployeeManager.GetEmployeeEmails(objExistingEmployee.Employee_ID, strConnString, ObjMessage, "")

                  If objExistingEmployee.Status = GeneralManager.GetStatusInactive _
                    And lstEmailEmployee.Count > 0 And _
                    objEmployee.AD_Account <> "" Then
                    objMaster = MasterManager.GetMaster(objExistingEmployee.Status, "SYSMASTERSTATUS", ObjMessage)
                    If objMaster IsNot Nothing Then objExistingEmployee.Status_Desc = objMaster.Description

                    objEmployee.Status = GeneralManager.GetStatusActive
                    objMaster = Nothing
                    objMaster = MasterManager.GetMaster(objEmployee.Status, "SYSMASTERSTATUS", ObjMessage)
                    If objMaster IsNot Nothing Then objEmployee.Status_Desc = objMaster.Description

                    lstChanges.Add("Status_Desc")
                  Else
                    objEmployee.Status = objExistingEmployee.Status
                  End If
                End If
              Next

            End If

            'new employee without official last date will insert to UAM 
          ElseIf objEmployee.OfficialLast_Date = "" Then
            Dim objOrgStruct As OrgStruct = New OrgStruct()
            Dim blnOther As Boolean = False

            objEmployee.Action = "INSERT"

            lstSystemAccess = New List(Of SystemAccess)

            If objEmployee.Status = "" Then
              objEmployee.Status = GeneralManager.GetStatusPending
            Else
              strTemp = ""
              strTemp = objEmployee.Status
            End If

            If objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_MMH Then
              lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_Others, ObjMessage)

            ElseIf objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_Others Then
              lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_MMH, ObjMessage)
            End If

            'always 1 loop only
            For Each objSystemAccess2 As SystemAccess In lstSystemAccess

              strConnString2 = GeneralManager.GetServerConnectionString(objSystemAccess2.Conn_ServerName, objSystemAccess2.Conn_DatabaseName, objSystemAccess2.Conn_UserId, objSystemAccess2.Conn_Password)
              objExistingEmployeeOther = Nothing
              objExistingEmployeeOther = EmployeeManager.GetEmployee(objEmployee.Employee_ID, strConnString2, ObjMessage)
              If objExistingEmployeeOther IsNot Nothing Then
                blnOther = True
                objEmployee.Alias_Name = objExistingEmployeeOther.Alias_Name
                objEmployee.Ext_Number = objExistingEmployeeOther.Ext_Number
                objEmployee.DID_Number = objExistingEmployeeOther.DID_Number
                objEmployee.Location = objExistingEmployeeOther.Location
                objEmployee.AD_Account = objExistingEmployeeOther.AD_Account
                objEmployee.Remarks = objExistingEmployeeOther.Remarks

                objEmployee.Status = objExistingEmployeeOther.Status
                objMaster = Nothing
                objMaster = MasterManager.GetMaster(objEmployee.Status, "SYSMASTERSTATUS", ObjMessage)
                If objMaster IsNot Nothing Then objEmployee.Status_Desc = objMaster.Description

                objExistingEmployeeOther.Status = strTemp
                objMaster = Nothing
                objMaster = MasterManager.GetMaster(objExistingEmployeeOther.Status, "SYSMASTERSTATUS", ObjMessage)
                If objMaster IsNot Nothing Then objExistingEmployeeOther.Status_Desc = objMaster.Description

                lstChanges.Add("Status_Desc")

                lstEmailEmployee = EmployeeManager.GetEmployeeEmails(objExistingEmployeeOther.Employee_ID, strConnString2, ObjMessage, "")

              End If
            Next

            If Not blnOther Then 
              objOrgStruct = OrgStructManager.GetOrgStruct(objEmployee.OrgStruct_Code, strConnString, ObjMessage)
              If objOrgStruct IsNot Nothing Then
                If objOrgStruct.AllowEmployeeCreation = GeneralManager.GetNoCode Then
                  strFullMsg = GetMessageDetail(objEmployee.Employee_ID & " " & objEmployee.Employee_Name, Resources.Caption._Error, _
                                          objSystemAccess.System_Description, String.Format(Resources.Message.EmployeeImport_FieldIsInvalid, Resources.Caption.UAMInstance), _
                                          "", Color_Red)
                  objEmployee.Action = ""
                End If
              End If
            End If
          End If


          strAddMsg = "<br/>"
          strMsg = ""
          strBackColor = Color_White


          If objEmployee.Action <> "" Or objEmployeeTransfer.Action <> "" Or blnCancelTransfer Then

            If objEmployee.Action <> "" Then 'insert/ update Employee_Head
                            ObjMessage = EmployeeManager.InsertUpdateEmployee(objEmployee, strConnString, "Import Employee")
                            If lstEmailEmployee.Count > 0 Then
                EmployeeManager.DeleteEmployeeEmails(objEmployee.Employee_ID, strConnString)
                ObjMessage = EmployeeManager.InsertEmployeeEmails(lstEmailEmployee, "INSERT", strConnString)
                lstEmailEmployee = New List(Of Employee)
              End If
            End If

            If ObjMessage.MsgCode <> "" Then
              strFullMsg = GetMessageDetail(objEmployee.Employee_ID & " " & objEmployee.Employee_Name, Resources.Caption._Error, _
                                            objSystemAccess.System_Description, ObjMessage.MsgCode, _
                                            "", Color_Red)

            Else
              If objEmployeeTransfer.Action = "INSERT" Then
                strAction = Resources.Caption.TransferDept
              ElseIf objEmployeeTransfer.Action = "UPDATE" Then
                strAction = Resources.Caption.TransferDept

              ElseIf objEmployee.Action = "INSERT" Then
                strAction = Resources.Caption.Creation
              ElseIf objEmployee.Action = "UPDATE" Then
                strAction = Resources.Caption.Updated
                If objExistingEmployee.OfficialLast_Date <> objEmployee.OfficialLast_Date Then
                  strHighlightColor = Color_LightYellow 'light yellow 
                  If objExistingEmployee.OfficialLast_Date <> "" And objEmployee.OfficialLast_Date = "" Then
                    strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_CancellationOfResignation, strHighlightColor)
                    If objExistingEmployee.PhysicalLast_Date <> "" Then
                      ObjMessage = ExitClearanceManager.DeleteExitClearance(objEmployee, strConnString)
                      strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_CancellationOfExitClearance, strHighlightColor) 

                      ObjMessage = ExitClearanceManager.SendEmailCancellationEmployeeResignation(objEmployee, objSystemAccess.System_Description)

                    End If
                  ElseIf objExistingEmployee.OfficialLast_Date = "" And objEmployee.OfficialLast_Date <> "" Then
                    strAddMsg = strAddMsg & GetMessageStyle(String.Format(Resources.Message.EmployeeImport_OfficialLastDayIsUpdatedWithoutPhysicalLastDay, objSystemAccess.System_Description), strHighlightColor)
                  ElseIf objEmployee.PhysicalLast_Date <> "" Then
                    strAddMsg = strAddMsg & GetMessageStyle(String.Format(Resources.Message.EmployeeImport_OfficialLastDayIsUpdatedWithPhysicalLastDay, objSystemAccess.System_Description), strHighlightColor)
                  End If
                End If
              End If
              If blnCancelTransfer Then 
                strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_TransferDepartmentIsCancelled, strHighlightColor)

              End If

              lstChanges_Temp = New List(Of String)
              strFullMsg = ""
              Dim blnValid As Boolean = False

              ''''' replacing ID and Name
              If lstChanges_Transfer.Contains("ReportingTo_ID") Then
                lstChanges_Transfer.Remove("ReportingTo_ID")
                If Not lstChanges_Transfer.Contains("ReportingTo_Name") Then lstChanges_Transfer.Add("ReportingTo_Name")
              ElseIf Not lstChanges_Transfer.Contains("ReportingTo_ID") And lstChanges_Transfer.Contains("ReportingTo_Name") Then
                lstChanges_Transfer.Remove("ReportingTo_Name")
              End If

              If lstChanges_Transfer.Contains("HOD_ID") Then
                lstChanges_Transfer.Remove("HOD_ID")
                If Not lstChanges_Transfer.Contains("HOD_Name") Then lstChanges_Transfer.Add("HOD_Name")
              ElseIf Not lstChanges_Transfer.Contains("HOD_ID") And lstChanges_Transfer.Contains("HOD_Name") Then
                lstChanges_Transfer.Remove("HOD_Name")
              End If

              If lstChanges.Contains("ReportingTo_ID") Then
                lstChanges.Remove("ReportingTo_ID")
                If Not lstChanges.Contains("ReportingTo_Name") Then lstChanges.Add("ReportingTo_Name")
              ElseIf Not lstChanges.Contains("ReportingTo_ID") And lstChanges.Contains("ReportingTo_Name") Then
                lstChanges.Remove("ReportingTo_Name")
              End If

              If lstChanges.Contains("HOD_ID") Then
                lstChanges.Remove("HOD_ID")
                If Not lstChanges.Contains("HOD_Name") Then lstChanges.Add("HOD_Name")
              ElseIf Not lstChanges.Contains("HOD_ID") And lstChanges.Contains("HOD_Name") Then
                lstChanges.Remove("HOD_Name")
              End If
              ''''' end of replacing ID and Name 

              If objEmployeeTransfer.Action = "UPDATE" Then
                strMsg = Resources.Message.EmployeeImport_EmployeeTransferChangesMessage
                lstChanges_Temp = GeneralManager.CompareObjectWithValue(objExistingEmployeeTransfer, objEmployeeTransfer, lstChanges_Transfer.ToArray)
                strMsg = strMsg.Replace("<Fields>", GetChangesDetail(lstChanges_Temp).Replace("_", " "))
                If objExistingEmployeeTransfer.Commencement_Date = "" Then strAddMsg = strAddMsg & GetMessageStyle(String.Format(Resources.Message.EmployeeImport_UpdateTransferDate, objSystemAccess.System_Description), strHighlightColor)
                If lstChanges_Temp.Count > 0 Then blnValid = True
              ElseIf objEmployeeTransfer.Action = "INSERT" Then
                blnValid = True
                strMsg = Resources.Message.EmployeeImport_EmployeeTransferNewMessage
                lstChanges_Temp = GeneralManager.CompareObjectWithValue(objExistingEmployeeTransfer, objEmployeeTransfer, lstChanges_Transfer.ToArray)
                strMsg = strMsg.Replace("<Fields>", GetChangesDetail(lstChanges_Temp).Replace("_", " "))
                strAddMsg = strAddMsg & GetMessageStyle(String.Format(Resources.Message.EmployeeImport_UpdateTransferDate, objSystemAccess.System_Description), strHighlightColor)

              ElseIf objEmployee.Action = "UPDATE" Then
                strMsg = Resources.Message.EmployeeImport_EmployeeChangesMessage
                lstChanges_Temp = GeneralManager.CompareObjectWithValue(objExistingEmployee, objEmployee, lstChanges.ToArray)
                strMsg = strMsg.Replace("<Fields>", GetChangesDetail(lstChanges_Temp).Replace("_", " "))
                If lstChanges_Temp.Count > 0 Then blnValid = True


                If objEmployee.PositionType_Code <> GeneralManager.GetPositionTemporaryStaff And _
                   objEmployee.PositionType_Code <> GeneralManager.GetPositionNormalStaffNoAccess Then 
                  If lstChanges.Contains("Bank_Account_Name") And objEmployee.Status <> GeneralManager.GetStatusInactive Then UpdateRCSAccount(objEmployee, strConnString, False)
                  If lstChanges.Contains("Status_Desc") And objEmployee.Status = GeneralManager.GetStatusActive Then
                    UpdateTravelAccount(objEmployee, strConnString)
                    UpdateRCSAccount(objEmployee, strConnString, True)
                  End If
                End If
                If lstChanges.Contains("Joined_Date") And CDate(objEmployee.Joined_Date) >= Now Then SystemAccessManager.UpdateEffectiveDate(objEmployee, strConnString)

                If lstChanges.Contains("PositionType_Desc") And objEmployee.Status = GeneralManager.GetStatusActive Then
                  Dim lstStdGroup As List(Of StandardUser) = New List(Of StandardUser)
                  Dim blnExistingReq As Boolean = False
                  Dim blnExistingApp As Boolean = False

                  lstStdGroup = GetUAMGroup(objEmployee, strConnString)
                  If lstStdGroup IsNot Nothing Then
                    For Each objGroup In lstStdGroup
                      If objGroup.Group_Code = GeneralManager.GetGroupRequester Then
                        blnExistingReq = True
                      End If
                      If objGroup.Group_Code = GeneralManager.GetGroupApprover Then
                        blnExistingApp = True
                      End If
                    Next
                  End If

                  If objEmployee.PositionType_Code = GeneralManager.GetPositionRequester Or _
                    objEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Then
                    If Not blnExistingReq Then UpdateUAMAccount(objEmployee, strConnString, objSystemAccess.System_Description)
                  ElseIf objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Then
                    If Not (blnExistingApp And blnExistingReq) Then UpdateUAMAccount(objEmployee, strConnString, objSystemAccess.System_Description)
                  End If
                  strTemp = ""
                  strTemp = GetUAMGroupString(objEmployee, strConnString)
                  If strTemp <> "" Then
                    strTemp = strTemp.Substring(2, strTemp.Length - 2)
                    strAddMsg = strAddMsg & GetMessageStyle(Resources.Caption.UserRole & " : " & strTemp, strHighlightColor)
                  End If


                  strTemp = ""
                  Dim strTemp2 As String = ""
                  If objExistingEmployee.PositionType_Code = GeneralManager.GetPositionHOD And _
                    objExistingEmployee.PositionType_Code <> objEmployee.PositionType_Code Then
                    strTemp2 = String.Format(Resources.Message.EmployeeImport_AffectedEmployee, Resources.Caption.HOD)
                    strTemp = GetEmployeeList(objEmployee.Employee_ID, GeneralManager.GetPositionHOD, strConnString)
                    If strTemp <> "" Then
                      'strTemp = strTemp.Substring(2, strTemp.Length - 2)
                      'strTemp = strTemp.Replace(", ", "<BR/>")
                      strAddMsg = strAddMsg & GetMessageStyle(strTemp2 & " " & strTemp, strHighlightColor)
                    End If

                  ElseIf objExistingEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor And _
                        objExistingEmployee.PositionType_Code <> objEmployee.PositionType_Code And _
                        objEmployee.PositionType_Code <> GeneralManager.GetPositionHOD Then
                    strTemp2 = String.Format(Resources.Message.EmployeeImport_AffectedEmployee, Resources.Caption.Supervisor)
                    strTemp = ""
                    strTemp = GetEmployeeList(objEmployee.Employee_ID, GeneralManager.GetPositionSupervisor, strConnString)

                    If strTemp <> "" Then
                      'strTemp = strTemp.Substring(2, strTemp.Length - 2)
                      'strTemp = strTemp.Replace(", ", "<BR/>")
                      strAddMsg = strAddMsg & GetMessageStyle(strTemp2 & " " & strTemp, strHighlightColor)
                    End If
                  End If
                End If

                If objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status <> GeneralManager.GetStatusActive Then
                  EmployeeManager.SendEmailToSupervisorNotification(objEmployee, objExistingEmployee, strConnString, objSystemAccess.Navigate_Url, objSystemAccess.System_Description)
                End If
              Else
                blnValid = True
                If lstChanges.Contains("Status_Desc") And _
                   objEmployee.Status = GeneralManager.GetStatusActive And _
                    objEmployee.PositionType_Code <> GeneralManager.GetPositionTemporaryStaff And _
                    objEmployee.PositionType_Code <> GeneralManager.GetPositionNormalStaffNoAccess Then
                  UpdateTravelAccount(objEmployee, strConnString)
                  UpdateRCSAccount(objEmployee, strConnString, True)
                  If objEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Or objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Then
                    UpdateUAMAccount(objEmployee, strConnString, objSystemAccess.System_Description)
                  End If
                End If

                If objEmployee.Status = GeneralManager.GetStatusActive Then
                  EmployeeManager.SendEmailToSupervisorNotification(objEmployee, objExistingEmployee, strConnString, objSystemAccess.Navigate_Url, objSystemAccess.System_Description)
                End If
              End If

              If blnValid Then
                strTemp = ""
                strTemp = ValidatePositionType(objEmployee, objSystemAccess.System_Code, strConnString)
                If strTemp <> "" Then
                  strAddMsg = strAddMsg & GetMessageStyle(strTemp, strHighlightColor)
                  If lstEmployeeWarning.Count > 0 Then lstEmployeeWarning.Remove(objEmployee)
                End If

                strFullMsg = GetMessageDetail(objEmployee.Employee_ID & " " & objEmployee.Employee_Name, strAction, objSystemAccess.System_Description, _
                                        strMsg & strAddMsg, _
                                        objSystemAccess.Navigate_Url & "/EmployeeEntry.aspx?id=" & objEmployee.Employee_ID, _
                                        strBackColor)
                strMsg = ""
                strAddMsg = ""
              End If
            End If

            If strAction = Resources.Caption.Creation And objEmployee.Status <> GeneralManager.GetStatusActive Then rLstNew.Add(strFullMsg)
          End If
          If strFullMsg <> "" Then rlstError.Add(strFullMsg)
          strFullMsg = ""
        Next


      Next
    Catch ex As Exception
      rObjMessage.MsgBody = "ImportEmployeeData<br>" & ex.Message.ToString

      Throw


    End Try
  End Sub

#End Region

#Region "Load Data"
  Private Sub LoadEmployeeExcelFile(ByVal rStrFilename As String, ByVal rStrPath As String, _
                                          ByVal rbBlnAllowChecking As String, ByRef rObjMessage As MessageObject)
    Dim objWb As IWorkbook = Nothing
    Dim objSheet As ISheet = Nothing
    Dim strValue As String = Nothing
    Dim blnMandatory As Boolean = False
    Dim strCaseTypeCategoryCode As String = ""
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)()
    Dim lstError As List(Of String) = New List(Of String)()

    Dim intColIdx As Integer = 0
    Dim intRowIdx As Integer = 0
    Dim strSheet As String = Nothing
    Dim lstLog As List(Of String) = New List(Of String)()
    Dim dtMaster As DataTable = New DataTable()
    Dim objRow As IRow = Nothing

    Dim arrHeader() As String = GeneralManager.GetEmployeeExcelHeader.ToUpper().Split("|")

    Dim objEmployee As Employee = Nothing
    Dim strConnString As String = ""
    Dim blnAllowUpdate As Boolean = False
    Dim strUAMInstance As String = ""
    Dim strError As String = ""
    Dim strMsg As String = ""

    'Dim objOrgStruct As OrgStruct
    Dim objEmployeeExcel As Employee = New Employee()
    Dim objExistingEmployee As Employee = New Employee()

    lstEmployee.Clear()
    Dim strFile As String = ""
    strFile = rStrPath
    Dim StrWer As StreamReader = Nothing


    Try
      StrWer = File.OpenText(rStrPath)

      'load excel file
      Using objFile As FileStream = New FileStream(strFile, FileMode.Open, FileAccess.Read)
        If strFile.ToLower().EndsWith(".xls") Then
          objWb = New HSSFWorkbook(objFile)
        Else
          objWb = New XSSFWorkbook(objFile)
        End If

      End Using

      'loop for each excel sheet
      Dim intSheet As Integer = objWb.NumberOfSheets()

      For intSheetIdx As Integer = 0 To intSheet - 1
        objSheet = objWb.GetSheetAt(intSheetIdx)
        strSheet = objSheet.SheetName

        Dim blnHeaderFound As Boolean = False


        'loop for each excel row
        For i As Integer = 0 To objSheet.LastRowNum
          lstError.Clear()
          intRowIdx = i
          objRow = objSheet.GetRow(intRowIdx)
          If objRow Is Nothing OrElse objRow.Cells.Count <= 0 Then Continue For

          If Not blnHeaderFound Then
            mapHeader = New Dictionary(Of String, Integer)()

            blnHeaderFound = True
            'prepare column header
            While objRow.GetCell(intColIdx) IsNot Nothing
              Dim objCell As ICell = objRow.GetCell(intColIdx)
              strValue = GetCellValue(objCell)
              If strValue.ToUpper() = GeneralManager.GetEmployeeExcelHeaderMap_Bank1BeneficiaryName Then strValue = GeneralManager.GetEmployeeExcelHeaderMap_BankAccountName
              If strValue.ToUpper() = GeneralManager.GetEmployeeExcelHeaderMap_PositionType Then strValue = GeneralManager.GetEmployeeExcelHeaderMap_UAMAccess
              mapHeader.Add(strValue.ToUpper(), intColIdx)
              intColIdx += 1
            End While

            'check if row is correct header  
            For j As Integer = 0 To arrHeader.Length - 1
              If arrHeader(j) = "" Then Continue For
              If Not mapHeader.ContainsKey(arrHeader(j)) Then
                lstError.Add(strError)
                lstAllMsg.AddRange(lstError)
                Exit For
              End If
            Next

          Else
            'check if row contains data
            Dim blnExist As Boolean = False
            For j As Integer = 0 To arrHeader.Length - 1
              If String.IsNullOrEmpty(arrHeader(j)) Then Continue For

              intColIdx = mapHeader(arrHeader(j))
              Dim objCell As ICell = objRow.GetCell(intColIdx)
              If Not String.IsNullOrEmpty(GetCellValue(objCell)) Then
                blnExist = True
                Exit For
              End If
            Next
            If Not blnExist Then Continue For

            lstError.Clear()

            'read data
            objEmployeeExcel = New Employee()

            objEmployeeExcel.OrgStruct_Short_Name = rStrFilename.ToLower().Replace(".xlsx", "").Replace(".xls", "")
            objEmployeeExcel.Company_Code = GeneralManager.GetCurrentCompanyCode
            objEmployeeExcel.Employee_ID = GetCellValue(objRow.GetCell(GetMapHeader("EmployeeID")))
            objEmployeeExcel.Employee_Name = GetCellValue(objRow.GetCell(GetMapHeader("EmployeeName")))
            objEmployeeExcel.Bank_Account_Name = GetCellValue(objRow.GetCell(GetMapHeader("BankAccountName")))
            objEmployeeExcel.Joined_Date = GetCellValue(objRow.GetCell(GetMapHeader("HireDate")), True)
            objEmployeeExcel.Department_Desc = GetCellValue(objRow.GetCell(GetMapHeader("DeptDesc")))
            objEmployeeExcel.PositionType_Desc = GetCellValue(objRow.GetCell(GetMapHeader("UAMAccess")))
            objEmployeeExcel.Designation = GetCellValue(objRow.GetCell(GetMapHeader("PositionDesc")))
            objEmployeeExcel.ReportingTo_ID = GetCellValue(objRow.GetCell(GetMapHeader("Supervisor")))
            objEmployeeExcel.HOD_ID = GetCellValue(objRow.GetCell(GetMapHeader("HOD")))
            objEmployeeExcel.OfficialLast_Date = GetCellValue(objRow.GetCell(GetMapHeader("LastDate")), True)

            If objEmployeeExcel.Bank_Account_Name = "" Then objEmployeeExcel.Bank_Account_Name = objEmployeeExcel.Employee_Name
            If objEmployeeExcel.OfficialLast_Date = "" Then objEmployeeExcel.OfficialLast_Date = GeneralManager.GetOfficialLastDate_Default


            GstrEmpID = objEmployeeExcel.Employee_ID
            strUAMInstance = ""
            strUAMInstance = GetCellValue(objRow.GetCell(GetMapHeader("UAMInstance"))).ToUpper
            objEmployeeExcel.UAM_Instance = strUAMInstance

            ''Skip record if employee has left the company
            If HasEmployeeLeaveCompany(objEmployeeExcel) Then

            Else
              GlstEmployeeExcel.Add(objEmployeeExcel)
            End If

            If lstError.Count > 0 Then
              lstAllMsg.AddRange(lstError)
            End If

          End If
        Next
      Next
      StrWer.Dispose()
    Catch ex As Exception
      rObjMessage.MsgBody = rStrFilename & "<br>" & ex.Message.ToString
      If StrWer IsNot Nothing Then StrWer.Dispose()
      Throw
    End Try

  End Sub

  Private Function ProcessData(ByVal rLstEmployee As List(Of Employee), ByVal rbBlnAllowChecking As String, ByRef rObjMessage As MessageObject) As List(Of Employee)
    Dim strValue As String = Nothing
    Dim strCaseTypeCategoryCode As String = ""
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)()
    Dim lstError As List(Of String) = New List(Of String)()
    Dim objEmployee As Employee = Nothing
    Dim objEmployeeReportingTo As Employee = Nothing
    Dim objEmployeeHOD As Employee = Nothing
    Dim strConnString As String = ""
    Dim blnAllowUpdate As Boolean = False
    'Dim strUAMInstance As String = ""
    Dim strError As String = ""
    Dim strMsg As String = ""

    Dim objOrgStruct As OrgStruct
    Dim objEmployeeExcel As Employee = New Employee()
    Dim objExistingEmployee As Employee = New Employee()

    For Each objEmployeeExcel In rLstEmployee

      'If Not rbBlnAllowChecking Then
      '  lstEmployee.Add(objEmployeeExcel)
      '  Continue For
      'End If 

      strError = ValidateExcelData(objEmployeeExcel, objEmployeeExcel.UAM_Instance, 2)
      If strError = GeneralManager.GetUAMInstanceUAM_NA Then

      ElseIf strError <> "" Then
        strMsg = GetMessageDetail(objEmployeeExcel.Employee_ID & " " & objEmployeeExcel.Employee_Name, Resources.Caption._Error, "", strError, "", Color_Red)
        lstError.Add(strMsg)
      Else
        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim ObjMessage As MessageObject = New MessageObject

        lstSystemAccess = MasterManager.GetSYS_UAMInstance(objEmployeeExcel.UAM_Instance, ObjMessage)
        If lstSystemAccess.Count = 0 Then lstSystemAccess = MasterManager.GetSYS_UAMInstance("", ObjMessage)

        For Each objSystemAccess As SystemAccess In lstSystemAccess

          strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
          objEmployee = New Employee()

          objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
          objEmployee.Employee_ID = objEmployeeExcel.Employee_ID
          objEmployee.Employee_Name = objEmployeeExcel.Employee_Name
          objEmployee.Bank_Account_Name = objEmployeeExcel.Bank_Account_Name
          objEmployee.Joined_Date = objEmployeeExcel.Joined_Date
          objEmployee.Department_Desc = objEmployeeExcel.Department_Desc
          objEmployee.PositionType_Desc = objEmployeeExcel.PositionType_Desc
          objEmployee.Designation = objEmployeeExcel.Designation
          objEmployee.ReportingTo_ID = objEmployeeExcel.ReportingTo_ID
          objEmployee.HOD_ID = objEmployeeExcel.HOD_ID
          objEmployee.OfficialLast_Date = objEmployeeExcel.OfficialLast_Date
          objEmployee.OrgStruct_Short_Name = objEmployeeExcel.OrgStruct_Short_Name

          objOrgStruct = Nothing
          objOrgStruct = OrgStructManager.GetOrgStructByName(objEmployee.OrgStruct_Short_Name, strConnString, New MessageObject())
          If objOrgStruct IsNot Nothing Then
            objEmployee.OrgStruct_Code = objOrgStruct.OrgStruct_Code
          End If

          objEmployee.Department_Code = GetDepartmentCode(objEmployee.OrgStruct_Code, strConnString, objEmployee.Department_Desc)
          objEmployee.UAM_Instance = objSystemAccess.System_Code
          objEmployee.PositionType_Code = GetPositionTypeCode(objEmployee.PositionType_Desc, strConnString)

          objEmployee.ReportingTo_Name = GetEmployeeNameFromDB(objEmployee.ReportingTo_ID, strConnString)
          objEmployee.HOD_Name = GetEmployeeNameFromDB(objEmployee.HOD_ID, strConnString)
          objEmployee.ReportingToName_Excel = GetEmployeeNameFromExcel(objEmployee.ReportingTo_ID, objSystemAccess.System_Code, strConnString)
          objEmployee.HODName_Excel = GetEmployeeNameFromExcel(objEmployee.HOD_ID, objSystemAccess.System_Code, strConnString)

          strError = ValidateExcelData(objEmployee, objEmployeeExcel.UAM_Instance)

          If strError = GeneralManager.GetUAMInstanceUAM_NA Then

          ElseIf strError <> "" Then
            strMsg = GetMessageDetail(objEmployee.Employee_ID & " " & objEmployee.Employee_Name, Resources.Caption._Error, objSystemAccess.System_Description, strError, _
                                              "", Color_Red)
            lstError.Add(strMsg)
          Else
            lstEmployee.Add(objEmployee)
          End If

          If ValidatePositionType(objEmployee, objSystemAccess.System_Code, strConnString) <> "" Then
            If Not lstEmployeeWarning.Contains(objEmployee) Then lstEmployeeWarning.Add(objEmployee)
          End If



        Next


      End If

    Next

    If lstError.Count > 0 Then
      lstAllMsg.AddRange(lstError)
    End If
    Return lstEmployee
  End Function

  Private Function GetPositionTypeCode(ByVal rStrValue As String, ByVal rstrConnString As String) As String

    Dim lst As DataSet = Nothing
    Dim objOrgStruct As OrgStruct = New OrgStruct()
    Dim objMessage As MessageObject = New MessageObject()
    Try
      lst = MasterManager.GetMasterListByParameter("SYSPOSITIONTYPE", "description", rStrValue, rstrConnString)

      If lst.Tables(0).Rows.Count > 0 Then
        Return lst.Tables(0).Rows(0)("Code").ToString()
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""

  End Function


  Private Function GetPositionTypeDesc(ByVal rStrValue As String, ByVal rstrConnString As String) As String

    Dim lst As DataSet = Nothing
    Dim objOrgStruct As OrgStruct = New OrgStruct()
    Dim objMessage As MessageObject = New MessageObject()
    Try
      lst = MasterManager.GetMasterListByParameter("SYSPOSITIONTYPE", "Code", rStrValue, rstrConnString)

      If lst.Tables(0).Rows.Count > 0 Then
        Return lst.Tables(0).Rows(0)("description").ToString()
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""

  End Function
   

  Private Function GetEmployeeName(ByVal rStrValue As String, ByVal rStrUAMInstance As String, ByVal rstrConnString As String) As String
    Dim strEmpName As String = ""
    strEmpName = GetEmployeeNameFromExcel(rStrValue, rStrUAMInstance, rstrConnString)
    If strEmpName = "" Or strEmpName = "-" Then strEmpName = GetEmployeeNameFromDB(rStrValue, rstrConnString)
    Return strEmpName
  End Function


  Private Function GetEmployeeNameFromDB(ByVal rStrValue As String, ByVal rstrConnString As String) As String

    Dim lst As DataSet = Nothing
    Dim objEmployee As Employee = Nothing
    Dim objMessage As MessageObject = New MessageObject()
    Try
      objEmployee = EmployeeManager.GetEmployee(rStrValue, rstrConnString, objMessage)
      If objEmployee IsNot Nothing Then
        If objEmployee.Status <> GeneralManager.GetStatusInactive Then Return objEmployee.Employee_Name
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""
  End Function

  Private Function GetEmployeeNameFromExcel(ByVal rStrValue As String, ByVal rStrUAMInstance As String, ByVal rstrConnString As String) As String

    Dim lst As DataSet = Nothing
    Dim objEmployeeTemp As Employee = Nothing
    Dim objMessage As MessageObject = New MessageObject()
    Try
      objEmployeeTemp = GetEmployeeRecordFromExcel(rStrValue, rStrUAMInstance)
      If objEmployeeTemp IsNot Nothing Then
        If Not HasEmployeeLeaveCompany(objEmployeeTemp) Then Return objEmployeeTemp.Employee_Name
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""
  End Function
  Private Function GetEmployeeList(ByVal rStrEmpID As String, ByVal rStrPositionTypeCode As String, ByVal rstrConnString As String) As String

    Dim lst As DataSet = Nothing
    Dim lstEmployee As List(Of Employee) = Nothing
    Dim objEmployee As Employee = Nothing
    Dim strResult As String = ""
    Dim objMessage As MessageObject = New MessageObject()
    Try
      If rStrPositionTypeCode = GeneralManager.GetPositionSupervisor Then
        lstEmployee = EmployeeManager.GetEmployees("", "", "", "", GeneralManager.GetStatusActive, rStrEmpID, "", "", "", rstrConnString, objMessage, "")

      ElseIf rStrPositionTypeCode = GeneralManager.GetPositionHOD Then
        lstEmployee = EmployeeManager.GetEmployees("", "", "", "", GeneralManager.GetStatusActive, "", rStrEmpID, "", "", rstrConnString, objMessage, "")

      Else
        lstEmployee = EmployeeManager.GetEmployees("", "", "", "", GeneralManager.GetStatusActive, "", "", "", "", rstrConnString, objMessage, "")

      End If

      For Each objEmployee In lstEmployee
        If objEmployee.Employee_ID <> rStrEmpID Then strResult = strResult & "<BR/>" & objEmployee.Employee_ID & " " & objEmployee.Employee_Name
      Next

    Catch ex As Exception
      Throw ex
    End Try
    Return strResult
  End Function

  Private Function GetDepartmentCode(ByVal rStrCompanyCode As String, ByVal rstrConnString As String, ByVal rStrValue As String) As String

    Dim lstDept As List(Of OrgStruct)
    Dim objOrgStruct As OrgStruct = New OrgStruct()
    Dim objMessage As MessageObject = New MessageObject()
    Dim lstDefaultSystem As List(Of String) = New List(Of String)

    Try
      lstDept = OrgStructManager.GetOrgStructDepts(rStrCompanyCode, "", rStrValue, "", "", rstrConnString, objMessage, "")

      If objMessage.MsgCode = "" Then
        If lstDept.Count > 0 Then
          objOrgStruct = lstDept(0)

          If objOrgStruct.Status = GeneralManager.GetStatusActive Then Return objOrgStruct.Department_Code

          objOrgStruct.Status = GeneralManager.GetStatusActive
          objOrgStruct.LastUpdated_By = GeneralManager.GetSystemDesc
          OrgStructManager.InsertUpdateOrgStructDept(objOrgStruct, rstrConnString)
        Else
          Dim GuidCode As Guid = Guid.NewGuid()
          objOrgStruct.Company_Code = GeneralManager.GetCurrentCompanyCode
          objOrgStruct.OrgStruct_Code = rStrCompanyCode
          objOrgStruct.Department_Code = UCase(Left(GuidCode.ToString(), 6))
          objOrgStruct.Department_Desc = rStrValue
          objOrgStruct.Status = GeneralManager.GetStatusActive
          objOrgStruct.Created_By = GeneralManager.GetSystemDesc
          objOrgStruct.LastUpdated_By = GeneralManager.GetSystemDesc
          objOrgStruct.Action = "INSERT"
          OrgStructManager.InsertUpdateOrgStructDept(objOrgStruct, rstrConnString)
        End If
        lstDefaultSystem = SystemAccessManager.GetDefaultSystemByType(objOrgStruct.OrgStruct_Code, "", rstrConnString, objMessage)

        Dim objSystemAccess As SystemAccess = New SystemAccess
        For Each strSystemCode In lstDefaultSystem
          objSystemAccess = Nothing
          objSystemAccess = SystemAccessManager.GetSystemDept(strSystemCode, objOrgStruct.OrgStruct_Code, objOrgStruct.Department_Code, rstrConnString, objMessage)
          If objSystemAccess Is Nothing Then
            objSystemAccess = New SystemAccess()
            objSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
            objSystemAccess.System_Code = strSystemCode
            objSystemAccess.OrgStruct_Code = objOrgStruct.OrgStruct_Code
            objSystemAccess.Department_Code = objOrgStruct.Department_Code
            objSystemAccess.Status = GeneralManager.GetStatusActive
            objSystemAccess.Created_By = GeneralManager.GetSystemDesc
            objSystemAccess.LastUpdated_By = GeneralManager.GetSystemDesc
            SystemAccessManager.InsertSystemDept(objSystemAccess, rstrConnString)
          End If
        Next


      End If

      Return objOrgStruct.Department_Code

    Catch ex As Exception
      Throw ex
    End Try
  End Function

  Private Function GetDate(ByVal rStrField As String, ByVal rStrValue As String, ByVal blnMandatory As Boolean) As String

    Try
      If IsDate(rStrValue) Then Return ""
      If Not String.IsNullOrEmpty(rStrValue) Or blnMandatory Then
        If blnMandatory Then Return String.Format(Resources.Message.EmployeeImport_FieldIsRequiredInExcel, rStrField)
        Return String.Format(Resources.Message.EmployeeImport_FieldIsInvalid, rStrField, rStrValue)
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""
  End Function

  Private Function GetString(ByVal rStrField As String, ByVal rStrValue As String, ByVal blnMandatory As Boolean, Optional ByVal rIntMaxLength As Integer = 0) As String
    Try
      If blnMandatory AndAlso String.IsNullOrEmpty(Trim(rStrValue)) Then
        Return String.Format(Resources.Message.EmployeeImport_FieldIsRequiredInExcel, rStrField)
      ElseIf rIntMaxLength > 0 AndAlso rStrValue.Length > rIntMaxLength Then
        Return String.Format(Resources.Message.EmployeeImport_FieldExceeds, rStrField, rIntMaxLength, rStrValue)

      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""
  End Function

  Private Function GetNumber(ByVal rStrField As String, ByVal rStrValue As String, ByVal blnMandatory As Boolean) As String
    Try
      If IsNumeric(rStrValue) Then Return ""

      If Not String.IsNullOrEmpty(rStrValue) Or blnMandatory Then
        If blnMandatory Then Return String.Format(Resources.Message.EmployeeImport_FieldIsRequiredInExcel, rStrField)
        Return String.Format(Resources.Message.EmployeeImport_FieldIsInvalid, rStrField, rStrValue)
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""
  End Function

  Public Shared Function GetCellValue(ByVal objCell As ICell, Optional ByVal rBlnDate As Boolean = False) As String
    Try
      If objCell Is Nothing Then Return ""
      If rBlnDate Then
        If objCell.CellType = CellType.Numeric Then
          Return objCell.DateCellValue.ToString(GeneralManager.GetDateTimeFullFormatConfig)
        Else
          If objCell.StringCellValue <> "" Then Return DateTime.Parse(objCell.StringCellValue, New CultureInfo("en-CA")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
      ElseIf objCell.CellType = CellType.Numeric Then
        Return objCell.NumericCellValue.ToString()
      End If
      Return objCell.StringCellValue.ToString().Trim()
    Catch ex As Exception
      Throw ex
    End Try
  End Function



#End Region

#Region "Validation"

  Private Function ValidateExcelFileName(ByVal rStrFilename As String) As String

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim ObjMessage As MessageObject = New MessageObject
    Dim objOrgStruct As OrgStruct = Nothing
    Dim objEmployee As Employee = Nothing
    Dim strConnString As String
    Dim strFilename As String = rStrFilename.ToLower().Replace(".xlsx", "").Replace(".xls", "")

    lstSystemAccess = MasterManager.GetSYS_UAMInstance("", ObjMessage)
    objOrgStruct = Nothing

    For Each objSystemAccess As SystemAccess In lstSystemAccess
      strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
      objOrgStruct = OrgStructManager.GetOrgStructByName(strFilename, strConnString, ObjMessage) ' by shortname
      objEmployee = New Employee()

      If objOrgStruct IsNot Nothing Then Return ""
    Next
    Return String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.ShortName, strFilename)


  End Function

  Private Function ValidateExcelData(ByVal rObjEmployee As Employee, ByVal rStrUamInstance As String, Optional ByVal rIntPriority As Integer = 0) As String
    Dim lstError As List(Of String) = New List(Of String)()
    Dim strError As String
    Dim strErrors As String
    'Dim strTemp As String

    Try


      strError = ""
      strErrors = ""

      If rIntPriority = 1 Then 'excel filename
        strError = IIf(rObjEmployee.OrgStruct_Code = "", String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.Company, rObjEmployee.OrgStruct_Short_Name), "")
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      ElseIf rIntPriority = 2 Then 'excel data
        strError = GetString(Resources.Caption.EmployeeID, rObjEmployee.Employee_ID, True, 12)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetString(Resources.Caption.EmployeeName, rObjEmployee.Employee_Name, True, 100)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetString(Resources.Caption.UAMInstance, rObjEmployee.UAM_Instance, True, 100)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetString(Resources.Caption.BeneficiaryName, rObjEmployee.Bank_Account_Name, True, 100)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetDate(Resources.Caption.HireDate, rObjEmployee.Joined_Date, True)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetString(Resources.Caption.PositionDesc, rObjEmployee.Designation, False, 100)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetDate(Resources.Caption.LastDate, rObjEmployee.OfficialLast_Date, True)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetString(Resources.Caption.DepartmentDesc, rObjEmployee.Department_Desc, True, 50)
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"

        strError = GetString(Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID, True, 12)
        If strError <> "" Then
          strErrors = strErrors & strError & "<br/>"
        End If

        strError = GetString(Resources.Caption.HOD, rObjEmployee.HOD_ID, True, 12)
        If strError <> "" Then
          strErrors = strErrors & strError & "<br/>"
        End If

        strErrors = strErrors & ValidateUAMINstance(rObjEmployee, rStrUamInstance)

      Else 'UAM data
        strError = GetString(Resources.Caption.PositionType, rObjEmployee.PositionType_Desc, True, 50)
        If strError <> "" Then
          strErrors = strErrors & strError & "<br/>"
        Else
          strError = IIf(rObjEmployee.PositionType_Code = "", String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.PositionType, rObjEmployee.PositionType_Code), "")
          If strError <> "" Then strErrors = strErrors & strError & "<br/>"
        End If

        strError = GetString(Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID, True, 12)
        If strError <> "" Then
          strErrors = strErrors & strError & "<br/>"
        Else
          If rObjEmployee.ReportingTo_Name = "" And rObjEmployee.ReportingToName_Excel = "" Then
            strError = String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID & " " & rObjEmployee.ReportingTo_Name)
            'ElseIf rObjEmployee.ReportingTo_Name = "-" Then
            '  strError = String.Format(Resources.Message.EmployeeImport_notCorrectPositionType, Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID)
          Else
            strError = ""
          End If
          If strError <> "" Then strErrors = strErrors & strError & "<br/>"
        End If

        strError = GetString(Resources.Caption.HOD, rObjEmployee.HOD_ID, True, 12)
        If strError <> "" Then
          strErrors = strErrors & strError & "<br/>"
        Else
          If rObjEmployee.HOD_Name = "" And rObjEmployee.HODName_Excel = "" Then
            strError = String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.HOD, rObjEmployee.HOD_ID & " " & rObjEmployee.HOD_Name)
            'ElseIf rObjEmployee.HOD_Name = "-" Then
            '  strError = String.Format(Resources.Message.EmployeeImport_notCorrectPositionType, Resources.Caption.HOD, rObjEmployee.HOD_ID)
          Else
            strError = ""
          End If

          If strError <> "" Then strErrors = strErrors & strError & "<br/>"
        End If


      End If


      lstError.Add(strErrors)
      Return strErrors
    Catch ex As Exception
      Throw ex
    End Try
  End Function

  Private Function ValidateUAMINstance(ByVal rObjEmployee As Employee, ByVal rStrUamInstance As String) As String

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim ObjMessage As MessageObject = New MessageObject
    Dim objExistingEmployee As Employee
    Dim lstExistingEmployee As List(Of Employee) = New List(Of Employee)
    Dim strConnString As String = ""
    Dim strErrors As String = ""
    Dim objOrgStruct As OrgStruct = New OrgStruct()
    Dim blnOthers As Boolean = False

    Try
      lstSystemAccess = MasterManager.GetSYS_UAMInstance("", ObjMessage)

      For Each objSystemAccess As SystemAccess In lstSystemAccess
        strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)

        objExistingEmployee = Nothing
        objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, strConnString, ObjMessage)

        If objExistingEmployee IsNot Nothing Then
          objExistingEmployee.UAM_Instance = objSystemAccess.System_Code
          If objExistingEmployee.Status <> GeneralManager.GetStatusInactive Then lstExistingEmployee.Add(objExistingEmployee)
          'lstExistingEmployee.Add(objExistingEmployee)
        End If
      Next

      If rStrUamInstance <> GeneralManager.GetUAMInstanceUAM_Both And _
          rStrUamInstance <> GeneralManager.GetUAMInstanceUAM_NA And _
          rStrUamInstance <> GeneralManager.GetUAMInstanceUAM_MMH And _
          rStrUamInstance <> GeneralManager.GetUAMInstanceUAM_Others Then
        strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_FieldIsInvalid, Resources.Caption.UAMInstance) & "<br/>"
      ElseIf lstExistingEmployee.Count > 0 Then
        If lstExistingEmployee.Count = 2 Then
          'BOTH to UAM MMH, UAM OTHERS, NA
          If rStrUamInstance.ToUpper <> GeneralManager.GetUAMInstanceUAM_Both And _
            lstExistingEmployee(0).Status <> GeneralManager.GetStatusInactive And _
            lstExistingEmployee(1).Status <> GeneralManager.GetStatusInactive Then

            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMInstance, GeneralManager.GetUAMInstanceUAM_Both, rStrUamInstance.ToUpper) & "<br/>"

            'BOTH to UAM MMH
            If rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_MMH Then
              strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInUAMOthers) & "<br/>"

              'BOTH to UAM OTHERS 
            ElseIf rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_Others Then
              strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & " "

              'BOTH to NA
            Else
              strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInBoth) & "<br/>"
            End If
          End If

          'all to NA   
        ElseIf rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_NA Then
          strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMInstance, lstExistingEmployee(0).UAM_Instance, rStrUamInstance.ToUpper) & "<br/>"
          'strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & " "
          If lstExistingEmployee(0).UAM_Instance.ToUpper = GeneralManager.GetUAMInstanceUAM_MMH Then
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInUAM) & "<br/>"
          ElseIf lstExistingEmployee(0).UAM_Instance.ToUpper = GeneralManager.GetUAMInstanceUAM_Others Then
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & " "
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInUAMOthers) & "<br/>"
          Else
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInBoth) & "<br/>"
          End If

        ElseIf lstExistingEmployee.Count = 1 Then
          'Others to Both
          If lstExistingEmployee(0).UAM_Instance.ToUpper = GeneralManager.GetUAMInstanceUAM_Others And rStrUamInstance.ToUpper.ToUpper = GeneralManager.GetUAMInstanceUAM_Both Then
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMInstance, lstExistingEmployee(0).UAM_Instance, rStrUamInstance.ToUpper) & "<br/>"
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & "<br/>"
            'MMH to Others, Others to MMH 
          ElseIf rStrUamInstance.ToUpper <> GeneralManager.GetUAMInstanceUAM_Both And lstExistingEmployee(0).UAM_Instance.ToUpper <> rStrUamInstance.ToUpper Then
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMInstance, lstExistingEmployee(0).UAM_Instance, rStrUamInstance.ToUpper) & "<br/>"
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & "<br/>"
            'UAM to Both
          ElseIf lstExistingEmployee(0).UAM_Instance = GeneralManager.GetUAMInstanceUAM_MMH And rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_Both Then
            rObjEmployee.Status = lstExistingEmployee(0).Status
          End If
        End If
      ElseIf rStrUamInstance = GeneralManager.GetUAMInstanceUAM_NA Then
        strErrors = rStrUamInstance
 

      End If

      Return strErrors

    Catch ex As Exception
      Throw ex
    End Try
  End Function

  Private Function ValidatePositionType(ByVal rObjEmployee As Employee, ByVal rStrUAMInstance As String, ByVal rstrConnString As String) As String
    Dim strError As String = ""
    Dim strErrors As String = ""
    Dim objEmployee As Employee = rObjEmployee

    strError = ""
    If ValidateEmployeePositionTypeExcel(rObjEmployee.ReportingTo_ID, GeneralManager.GetPositionSupervisor, rStrUAMInstance, rstrConnString) Then
      strError = String.Format(Resources.Message.EmployeeImport_notCorrectPositionTypeInExcel, Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID & " " & rObjEmployee.ReportingTo_Name)
    End If
    If strError <> "" Then
      strErrors = strErrors & strError & "<br/>"

      strError = ""
      If ValidateEmployeePositionTypeDB(rObjEmployee.ReportingTo_ID, GeneralManager.GetPositionSupervisor, rstrConnString) Then
        strError = String.Format(Resources.Message.EmployeeImport_notCorrectPositionTypeInTheSystem, Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID & " " & rObjEmployee.ReportingTo_Name)
      End If
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"
    End If


    strError = ""
    If ValidateEmployeePositionTypeExcel(rObjEmployee.HOD_ID, GeneralManager.GetPositionHOD, rStrUAMInstance, rstrConnString) Then
      strError = String.Format(Resources.Message.EmployeeImport_notCorrectPositionTypeInExcel, Resources.Caption.HOD, rObjEmployee.HOD_ID & " " & rObjEmployee.HOD_Name)
    End If
    If strError <> "" Then
      strErrors = strErrors & strError & "<br/>"

      strError = ""
      If ValidateEmployeePositionTypeDB(rObjEmployee.HOD_ID, GeneralManager.GetPositionHOD, rstrConnString) Then
        strError = String.Format(Resources.Message.EmployeeImport_notCorrectPositionTypeInTheSystem, Resources.Caption.HOD, rObjEmployee.HOD_ID & " " & rObjEmployee.HOD_Name)
      End If
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"
    End If



    Return strErrors
  End Function



  Private Function ValidateEmployeePositionTypeDB(ByVal rStrValue As String, ByVal rStrPositionTypeCode As String, ByVal rstrConnString As String) As Boolean
    Dim blnResult As Boolean = True
    Dim objEmployee As Employee = Nothing
    Dim objMessage As MessageObject = New MessageObject()
    Try
      objEmployee = EmployeeManager.GetEmployee(rStrValue, rstrConnString, objMessage)
      If objEmployee Is Nothing Then Return True

      If objEmployee.Status = GeneralManager.GetStatusInactive Then Return True

      If objEmployee.PositionType_Code = rStrPositionTypeCode Then
        Return False
      ElseIf objEmployee.PositionType_Code = GeneralManager.GetPositionHOD And rStrPositionTypeCode = GeneralManager.GetPositionSupervisor Then
        Return False
      End If
    Catch ex As Exception
      Throw ex
    End Try
    Return True
  End Function

  Private Function ValidateEmployeePositionTypeExcel(ByVal rStrValue As String, ByVal rStrPositionTypeCode As String, ByVal rStrUAMInstance As String, ByVal rstrConnString As String) As Boolean
    Dim blnResult As Boolean = True
    Dim objEmployeeTemp As Employee = Nothing
    Dim objMessage As MessageObject = New MessageObject()
    Try
      objEmployeeTemp = GetEmployeeRecordFromExcel(rStrValue, rStrUAMInstance)
      If objEmployeeTemp Is Nothing Then Return False
      If HasEmployeeLeaveCompany(objEmployeeTemp) Then Return False

      If rStrPositionTypeCode = GeneralManager.GetPositionSupervisor Then
        If Left(objEmployeeTemp.PositionType_Desc, 3).ToUpper = GeneralManager.GetPositionSupervisor.ToUpper Or _
            Left(objEmployeeTemp.PositionType_Desc, 3).ToUpper = GeneralManager.GetPositionHOD.ToUpper Then
          Return False
        End If
      ElseIf rStrPositionTypeCode = GeneralManager.GetPositionHOD Then
        If Left(objEmployeeTemp.PositionType_Desc, 3).ToUpper = GeneralManager.GetPositionHOD.ToUpper Then
          Return False
        End If
      End If


    Catch ex As Exception
      Throw ex
    End Try
    Return True
  End Function



  Private Function HasEmployeeLeaveCompany(ByVal rObjEmployee As Employee) As Boolean 

    If DateDiff(DateInterval.Day, Date.Now, Convert.ToDateTime(rObjEmployee.OfficialLast_Date)) <= 0 And _
                rObjEmployee.OfficialLast_Date <> GeneralManager.GetOfficialLastDate_Default Then Return True

    Return False
  End Function


  Private Sub AdditionalWarningMessage(ByRef rObjMessage As MessageObject)
    Dim strTemp As String = ""
    Dim strFullMsg As String = ""
    Dim strConnString As String = ""
    Dim strHighlightColor As String = Color_LightYellow
    Dim lstError As List(Of String) = New List(Of String)()

    If lstEmployeeWarning.Count = 0 Then Exit Sub

    For Each objEmployee In lstEmployeeWarning
      Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
      lstSystemAccess = MasterManager.GetSYS_UAMInstance(objEmployee.UAM_Instance, rObjMessage) 
      For Each objSystemAccess As SystemAccess In lstSystemAccess 
        strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)

        strTemp = ""
        strFullMsg = ""
        strTemp = ValidatePositionType(objEmployee, objSystemAccess.System_Code, strConnString)
        If strTemp <> "" Then
          strFullMsg = GetMessageDetail(objEmployee.Employee_ID & " " & objEmployee.Employee_Name, Resources.Caption.Warning, objSystemAccess.System_Description, _
                                  GetMessageStyle(strTemp, strHighlightColor), _
                                  "", _
                                  strHighlightColor)
          lstError.Add(strFullMsg)
        End If
      Next

    Next
    If lstError.Count > 0 Then
      lstAllMsg.AddRange(lstError)
    End If
    lstEmployeeWarning = New List(Of Employee)
  End Sub


#End Region

#Region "Notification"

  Public Function SendEmailImportNotification(ByVal rStrfilePath As String, ByVal rStrDestinationPath As String, _
                                              ByVal rStrError As String, ByVal rStrNow As String, _
                                              Optional ByVal blnShowHeader As Boolean = True _
                                              ) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailDetail As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strFileName As String = Path.GetFileName(rStrfilePath)

    Dim strHeader As String = ""

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_EmailNotificationSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_EmailNotificationMessage")

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    End If

    strEmailCC = ""

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<ImportDate>", rStrNow)
    strEmailSubject = strEmailSubject.Replace("<FileName>", strFileName)

    If blnShowHeader Then
      strHeader = "<tr style ='background-color:#f4d028;'><th>" & Resources.Caption.Employee & _
                    "</th><th>" & Resources.Caption.Action & _
                    "</th><th>" & Resources.Caption.UAMInstance & _
                    "</th><th>" & Resources.Caption.Remark & "</th></tr>"
    End If

    If String.IsNullOrEmpty(rStrError) Then rStrError = "<tr><td colspan='4' align='center'>N.A</td></tr>"
    strEmailDetail = "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>" & strHeader & rStrError & "</table>"

    strEmailMessage = strEmailMessage.Replace("<ImportDate>", rStrNow)
    strEmailMessage = strEmailMessage.Replace("<FileName>", strFileName)
    strEmailMessage = strEmailMessage.Replace("<Detail>", strEmailDetail)


    If strEmailRecepient <> "" Then
      GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, strFileName & " " & rStrNow)
      File.WriteAllText(rStrDestinationPath & "\" & Path.GetFileName(rStrfilePath).ToLower().Replace(".xlsx", ".htm").Replace(".xls", ".htm"), strEmailMessage)
    End If


    Return objMessage
  End Function

  Public Function SendEmailCreationNewEmployee(ByVal rStrFilename As String, ByVal rStrMsg As String, ByVal rStrNow As String) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailDetail As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim strHeader As String = ""

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_EmailCreationNewEmployeeSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_EmailCreationNewEmployeeMessage")

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupADMIN, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupADMIN, objMessage)
    End If

    strEmailCC = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<ImportDate>", rStrNow)
    strEmailSubject = strEmailSubject.Replace("<FileName>", rStrFilename)

    strHeader = "<tr style ='background-color:#f4d028;'><th>" & Resources.Caption.Employee & _
                  "</th><th>" & Resources.Caption.Action & _
                  "</th><th>" & Resources.Caption.UAMInstance & _
                  "</th><th>" & Resources.Caption.Remark & "</th></tr>"

    If String.IsNullOrEmpty(rStrMsg) Then rStrMsg = "<tr><td colspan='4' align='center'>N.A</td></tr>"
    strEmailDetail = "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>" & strHeader & rStrMsg & "</table>"

    strEmailMessage = strEmailMessage.Replace("<Detail>", strEmailDetail)


    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rStrFilename & " " & rStrNow)

    Return objMessage
  End Function

  Public Function SendEmailErrorMessage(ByVal rStrMessage As String) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailDetail As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim strHeader As String = ""

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress


    strEmailRecepient = GeneralManager.GetTechnicalSupportEmail
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_ErrorNotification")
    strEmailMessage = rStrMessage

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, "ImportEmp" & Now().ToString(GeneralManager.GetDateTimeFullFormatConfig))

    Return objMessage
  End Function

  Public Function SendEmailErrorNotification(ByVal rStrMessage As String) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailDetail As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim strHeader As String = ""

    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    If strEmailRecepient = "" Then
      strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    Else
      strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, objMessage)
    End If

    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_ErrorNotificationSubject")
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_ErrorNotificationMessage")
    If rStrMessage = "" Then
      strEmailMessage = strEmailMessage.Replace("<Detail>", "")
    Else
      strEmailMessage = strEmailMessage.Replace("<Detail>", rStrMessage)
    End If

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, "ImportEmp" & Now().ToString(GeneralManager.GetDateTimeFullFormatConfig))

    Return objMessage
  End Function

#End Region

#Region "Format Message"

  Private Function GetMessageDetail(ByVal rStrEmployee As String, ByVal rStrAction As String, _
                                    ByVal rStrUAMInstance As String, ByVal rStrRemark As String, _
                                    ByVal rStrDomainUrl As String, _
                                    Optional ByVal rStrColor As String = Color_White) As String
    Dim strResult As String = ""
    strResult = "<tr style ='background-color:" & rStrColor & ";'><td>" & _
                    IIf(rStrDomainUrl <> "", "<a href=" & rStrDomainUrl & ">", "") _
                    & rStrEmployee & _
                    IIf(rStrDomainUrl <> "", "</a>", "") & _
                    "</td><td>" & rStrAction & _
                    "</td><td>" & rStrUAMInstance & _
                    "</td><td>" & rStrRemark & "</td></tr>"

    Return strResult
  End Function

  Private Function GetMessageStyle(ByVal rStrMsg As String, Optional ByVal rStrColor As String = Color_White) As String

    Return "<div style ='width:100%;background-color:" & rStrColor & ";'>" & rStrMsg & "</div>"

  End Function

  Private Function GetChangesDetail(ByVal rLst As List(Of String)) As String
    Dim arrDetail As String()
    Dim strTemp As String = ""
    Dim strHeader As String = ""

    strHeader = "<tr style ='background-color:#f4d028;'><th>" & Resources.Caption.Field & _
                 "</th><th>" & Resources.Caption.Before & _
                 "</th><th>" & Resources.Caption.After & "</th></tr>"

    strTemp = strTemp & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>" & strHeader

    For Each Str As String In rLst
      arrDetail = Str.Split(";")
      If arrDetail.Length > 2 Then
        strTemp = strTemp & GetEmployeeChangesDetail(arrDetail(0), arrDetail(1), arrDetail(2))
      End If
    Next

    strTemp = strTemp & "</table>"

    Return strTemp

  End Function

  Private Function GetEmployeeChangesDetail(ByVal rStrField As String, ByVal rStr1 As String, _
                                ByVal rStr2 As String, Optional ByVal rStrColor As String = Color_White) As String

    Return "<tr style ='background-color:" & rStrColor & ";'><td>" & rStrField & _
                    "</td><td>" & rStr1 & _
                    "</td><td>" & rStr2 & "</td></tr>"

  End Function

#End Region

#Region "Others"
  Protected Sub UpdateTravelAccount(ByVal rObjEmployee As Employee, ByVal rstrConnString As String)
    Dim objMessage As MessageObject = New MessageObject
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strTravelSystemCode As String = ""
    'Dim objEmployeeCompany As OrgStruct = New OrgStruct

    Dim lstDepartmentMaster As List(Of HDP) = New List(Of HDP)
    Dim lstLocationMaster As List(Of HDP) = New List(Of HDP)

    Dim lstTravelSystemCode As List(Of String) = New List(Of String)

    Dim strEmail As String = ""
    Dim intDepartment As Integer = 1
    Dim intLocation As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
    lstTravelSystemCode = SystemAccessManager.GetDefaultSystemByType(rObjEmployee.OrgStruct_Code, "HDPUserBrowse.aspx", rstrConnString, objMessage)

    lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.Employee_ID, rstrConnString, objMessage, "")
    'objEmployeeCompany = OrgStructManager.GetOrgStructByName(rObjEmployee.OrgStruct_Code, rstrConnString, objMessage)
    If lstTravelSystemCode.Count > 0 Then
      For j = 0 To lstTravelSystemCode.Count - 1
        strTravelSystemCode = lstTravelSystemCode.Item(j)
        Dim objServer As SystemAccess = SystemAccessManager.GetServer(strTravelSystemCode, rstrConnString, objMessage)

        Dim strSearchDepartmentName As String = rObjEmployee.Department_Desc.Trim
        If strSearchDepartmentName = "Admin" Then strSearchDepartmentName = "HR & Admin"

        'If objEmployeeCompany IsNot Nothing Then
        strSearchDepartmentName = rObjEmployee.OrgStruct_Short_Name & " - " & strSearchDepartmentName
        'End If
        If rObjEmployee.PositionType_Code = "HOD" Then
          strSearchDepartmentName = strSearchDepartmentName & " Mgmt"
        End If
        lstDepartmentMaster = HDPManager.GetDepartments(strTravelSystemCode, strSearchDepartmentName, rstrConnString, objMessage, "")

        If lstEmail.Count > 0 Then
          strEmail = lstEmail(0).Email
        End If
        If lstDepartmentMaster.Count > 0 Then
          intDepartment = lstDepartmentMaster(0).Department_ID
        End If
        intLocation = 2

        Dim objHDP As HDP = New HDP

        Dim intTravelUserID As Integer = 0
        intTravelUserID = HDPManager.GetUserIDByEmployeeID(strTravelSystemCode, rObjEmployee.Employee_ID, objMessage, rstrConnString)
        If intTravelUserID <> 0 Then
          Dim objHDPCheckUser As HDP = HDPManager.GetUser(strTravelSystemCode, "", intTravelUserID, objMessage, rstrConnString)
          If objHDPCheckUser.User_Name <> "" Then
            If objHDPCheckUser.Status_User = True Then
              Continue For
            Else
              objHDP.Action = "UPDATE"
              objHDP.User_ID = intTravelUserID
            End If
          Else
            objHDP.Action = "INSERT"
          End If
        Else
          objHDP.Action = "INSERT"
        End If

        objHDP.System_Code = strTravelSystemCode
        objHDP.User_Login_ID = rObjEmployee.AD_Account
        'If objServer.UserID_Format = "2" Then
        '  objHDP.User_Login_ID = rObjEmployee.Email
        'End If
        objHDP.User_Name = rObjEmployee.Employee_Name

        objHDP.Contact_No = ""
        objHDP.Department_ID = intDepartment
        objHDP.Job_Title = IIf(rObjEmployee.Designation.Length > 50, Left(rObjEmployee.Designation, 50), rObjEmployee.Designation)
        objHDP.Mobile_No = ""
        objHDP.Status_User = True
        objHDP.Location_ID = intLocation
        objHDP.IP_Address = ""
        objHDP.Employee_ID = rObjEmployee.Employee_ID
        objHDP.Email = strEmail
        objHDP.Requester_Desc = rObjEmployee.Ext_Number

        Dim dtEffectiveDate As Date = CDate(rObjEmployee.Joined_Date)

        objHDP.Effective_Date = Format(dtEffectiveDate, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(dtEffectiveDate, GeneralManager.GetTimeEntryFormatConfig)

        HDPManager.InsertUpdateUserWithoutApproval(objHDP, rstrConnString)

      Next
    End If


  End Sub

  Protected Sub UpdateRCSAccount(ByVal rObjEmployee As Employee, ByVal rstrConnString As String, ByVal blnCreateRequest As Boolean)
    Dim objMessage As MessageObject = New MessageObject
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strRCSSystemCode As String = ""
    Dim strAction As String = ""

    Dim lstRoleMaster As List(Of RCS) = New List(Of RCS)
    Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
    Dim lstCompanyMaster As List(Of RCS) = New List(Of RCS)

    Dim lstRCSSystemCode As List(Of String) = New List(Of String)
    Dim intRole As Integer = 0
    Dim strEmail As String = ""
    Dim intDepartment As Integer = 0
    Dim intCompany As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0

    lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(rObjEmployee.OrgStruct_Code, "RCSUserBrowse.aspx", rstrConnString, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployee.Employee_ID, rstrConnString, objMessage, "")
    If lstRCSSystemCode.Count > 0 Then
      For j = 0 To lstRCSSystemCode.Count - 1
        strRCSSystemCode = lstRCSSystemCode.Item(j)
        lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, rObjEmployee.Department_Desc, rstrConnString, objMessage, "")
        lstRoleMaster = RCSManager.GetRoles(strRCSSystemCode, "User", "", rstrConnString, objMessage, "")
        For i = 0 To lstRoleMaster.Count - 1
          If lstRoleMaster(i).Role_Desc = "User" Then
            intRole = lstRoleMaster(i).Role_ID
          End If
        Next
        If lstEmail.Count > 0 Then
          strEmail = lstEmail(0).Email
        End If
        If lstDepartmentMaster.Count > 0 Then
          intDepartment = lstDepartmentMaster(0).Department_ID
        Else
          Dim objDepartment As RCS = New RCS
          objDepartment.Department_Desc = rObjEmployee.Department_Desc
          objDepartment.System_Code = strRCSSystemCode
          objDepartment.Action = "INSERT"
          objDepartment.Status_User = True
          RCSManager.InsertUpdateDepartment(objDepartment, rstrConnString)
          lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, rObjEmployee.Department_Desc, rstrConnString, objMessage, "")
          If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
        End If

        Dim objRCS As RCS = New RCS
        Dim intRCSUserID As Integer = 0
        intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, rObjEmployee.Employee_ID, objMessage, rstrConnString)
        If intRCSUserID <> 0 Then
          strAction = "UPDATE"
        Else
          strAction = "INSERT"
        End If

        objRCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage, rstrConnString)

        If objRCS.User_ID = 0 Then
          objRCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage, rstrConnString)
          objRCS.Source_Table_Type = ""
        Else
          objRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If

        objRCS.Action = strAction
        If objRCS.Action = "UPDATE" Then objRCS.User_ID = intRCSUserID


        If blnCreateRequest Then
          intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, rObjEmployee.Employee_ID, objMessage, rstrConnString)

          objRCS.System_Code = strRCSSystemCode
          objRCS.User_Login_ID = rObjEmployee.AD_Account
          objRCS.Account_Name = rObjEmployee.AD_Account
          objRCS.User_Name = rObjEmployee.Employee_Name
          objRCS.Full_Name = rObjEmployee.Bank_Account_Name
          objRCS.Bank_Account_No = rObjEmployee.Bank_Account_No
          objRCS.Role_ID = intRole
          objRCS.Confirmation = False
          objRCS.Joined_Date = rObjEmployee.Joined_Date
          objRCS.Confirmation_Date = ""
          objRCS.Resignation_Date = ""
          objRCS.Status_User = True
          objRCS.Allow_Login = True
          objRCS.Company_ID = intCompany
          objRCS.Attempt = 0
          objRCS.Employee_ID = rObjEmployee.Employee_ID
          objRCS.Email = strEmail
          objRCS.Mobile_No = ""
          objRCS.Phone_No = rObjEmployee.Ext_Number
          objRCS.Job_Title = "" ' objEmployee.Designation
          objRCS.Description = ""
          objRCS.Department_ID = intDepartment
          objRCS.Department_Head_ID = 0
          Dim dtEffectiveDate As Date = CDate(objRCS.Joined_Date)

          objRCS.Effective_Date = Format(dtEffectiveDate, GeneralManager.GetDateTimeEntryFormatConfig) ' & " " & Format(dtEffectiveDate, GeneralManager.GetTimeEntryFormatConfig)

          RCSManager.InsertUpdateUserWithoutApproval(objRCS, rstrConnString)

        ElseIf objRCS.Action = "UPDATE" Then
          If objRCS IsNot Nothing Then
            If objRCS.User_ID <> 0 Then
              objRCS.Full_Name = rObjEmployee.Bank_Account_Name
              objRCS.Bank_Account_No = rObjEmployee.Bank_Account_No
              objRCS.Department_ID = intDepartment
              objRCS.System_Code = strRCSSystemCode
              RCSManager.InsertUpdateUserOnly(objRCS, rstrConnString)
            End If
          End If
        End If


      Next
    End If
  End Sub

  Protected Function UpdateUAMAccount(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, ByVal rStrPrefixEmail As String) As String
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim strUAMSystemCode As String = ""
    Dim objEmployeeCompany As OrgStruct = New OrgStruct

    Dim lstUAMSystemCode As List(Of String) = New List(Of String)
    Dim blnRequestCreated As Boolean = False

    Dim strEmail As String = ""
    Dim intDepartment As Integer = 1
    Dim intLocation As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
    Dim strRoles As String = ""

    Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
    Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
    Dim objGroup As StandardUser = Nothing
    Dim objGroupInsert As StandardUser = Nothing

    Dim objStandardUserGroup As StandardUser = Nothing
    Dim objStandardUser As StandardUser = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing


    Dim blnExistingRequester As Boolean = False
    Dim blnExistingApprover As Boolean = False
    Dim blnPendingRequest As Boolean = False

    Dim strMsg As String = ""

    Dim lstSystem As List(Of SystemAccess) = SystemAccessManager.GetServers("UAM", "", "", GeneralManager.GetStatusActive, rStrConnString, objMessage, "", "")
    objEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, rStrConnString, objMessage)

    For Each objSystem In lstSystem
      strUAMSystemCode = objSystem.System_Code
      objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", rObjEmployee.Employee_ID, objMessage, rStrConnString)
      objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, rObjEmployee.Employee_ID, objMessage, rStrConnString)

      Dim objRequestChck As SystemAccess = New SystemAccess
      objRequestChck = SystemAccessManager.GetLastRequest(objSystem.System_Code, objSystem.Employee_ID, "", "", rStrConnString, objMessage)
      If objRequestChck IsNot Nothing Then
        If objRequestChck.Request_Status <> GeneralManager.GetRequestStatusCompleted Or objRequestChck.Request_Status <> GeneralManager.GetRequestStatusCancelled Then
          blnPendingRequest = True
        End If
      End If

      If objStandardUser Is Nothing And objStandardUserTemp Is Nothing Then blnPendingRequest = True

      'If objStandardUser IsNot Nothing Or objStandardUserTemp IsNot Nothing Then

      'If objStandardUser Is Nothing Then objStandardUser = New StandardUser

      'objStandardUser.Action = "UPDATE"
      'objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      'objStandardUser.System_Code = strUAMSystemCode
      'objStandardUser.User_ID = rObjEmployee.Employee_ID
      'objStandardUser.User_Name = rObjEmployee.Employee_ID
      'objStandardUser.Employee_ID = rObjEmployee.Employee_ID
      'objStandardUser.Email = strEmail
      'objStandardUser.Status = GeneralManager.GetStatusActive
      'objStandardUser.Effective_Date = rObjEmployee.Joined_Date
      'If objStandardUserTemp Is Nothing Then
      '  objStandardUser.Source_Table_Type = ""
      'Else
      '  objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      'End If

      If objStandardUserTemp IsNot Nothing Then
        If objStandardUser Is Nothing Then objStandardUser = New StandardUser
        objStandardUser.Action = "UPDATE"
        objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
        objStandardUser.System_Code = strUAMSystemCode
        objStandardUser.User_ID = rObjEmployee.Employee_ID
        objStandardUser.User_Name = rObjEmployee.Employee_ID
        objStandardUser.Employee_ID = rObjEmployee.Employee_ID
        objStandardUser.Email = strEmail
        objStandardUser.Status = GeneralManager.GetStatusActive
        objStandardUser.Effective_Date = rObjEmployee.Joined_Date
        objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable

      Else
        objStandardUser = New StandardUser
        objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
        objStandardUser.System_Code = strUAMSystemCode
        objStandardUser.User_ID = rObjEmployee.Employee_ID
        objStandardUser.User_Name = rObjEmployee.Employee_ID
        objStandardUser.Employee_ID = rObjEmployee.Employee_ID
        objStandardUser.Email = strEmail
        objStandardUser.Status = GeneralManager.GetStatusActive
        objStandardUser.Action = "INSERT"
        objStandardUser.Effective_Date = rObjEmployee.Joined_Date
        objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable

      End If

      'If blnPendingRequest Then objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser, rStrConnString)

      If objMessage.MsgCode = "" Then

        If objStandardUser Is Nothing And objStandardUserTemp Is Nothing Then Return strMsg


        ''copy usergroup
        lstGroup = New List(Of StandardUser)
        lstNewGroup = New List(Of StandardUser)
        objGroup = Nothing
        objGroupInsert = Nothing
        lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, rStrConnString, objMessage, "")
        For Each objGroup In lstGroup
          objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserGroup(objGroup, rStrConnString)
        Next
        lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, "", objStandardUser.User_ID, rStrConnString, objMessage, "")
        For Each objGroup In lstGroup
          objGroupInsert = StandardUserManager.GetUserGroup(objStandardUser.System_Code, "", objStandardUser.User_ID, objGroup.Group_Code, rStrConnString, objMessage)
          objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objGroupInsert.Action = "INSERT"
          objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert, rStrConnString)
        Next
        ''


        'If blnPendingRequest Then
        '  If objStandardUserTemp IsNot Nothing Then
        '    objStandardUser = objStandardUserTemp
        '    objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  End If
        'Else
        '  objStandardUser.Source_Table_Type = ""
        'End If
        'objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable

        lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, objStandardUser.Source_Table_Type, objStandardUser.User_ID, rStrConnString, objMessage, "")

        For Each objGroup In lstGroup
          If objGroup.Group_Code <> GeneralManager.GetGroupRequester And objGroup.Group_Code <> GeneralManager.GetGroupApprover Then
            lstNewGroup.Add(objGroup)
          ElseIf objGroup.Group_Code = GeneralManager.GetGroupRequester Then
            blnExistingRequester = True
          ElseIf objGroup.Group_Code = GeneralManager.GetGroupApprover Then
            blnExistingApprover = True
          End If
          objGroup.Source_Table_Type = objStandardUser.Source_Table_Type
          StandardUserDB.DeleteUserGroup(objGroup, objMessage, rStrConnString)
        Next

        strRoles = ""
        If rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or _
           rObjEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Or _
           rObjEmployee.PositionType_Code = GeneralManager.GetPositionRequester Or _
           blnExistingRequester Then
          objStandardUserGroup = New StandardUser
          objStandardUserGroup.Company_Code = GeneralManager.GetCurrentCompanyCode
          objStandardUserGroup.System_Code = strUAMSystemCode
          objStandardUserGroup.User_ID = rObjEmployee.Employee_ID
          objStandardUserGroup.Group_Code = GeneralManager.GetGroupRequester
          strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUserGroup.Group_Code
          lstNewGroup.Add(objStandardUserGroup)
        End If

        If rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or _
           blnExistingApprover Or _
           SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, rStrConnString, objMessage, "", rObjEmployee.Employee_ID).Count > 0 Then
          objStandardUserGroup = New StandardUser
          objStandardUserGroup.Company_Code = GeneralManager.GetCurrentCompanyCode
          objStandardUserGroup.System_Code = strUAMSystemCode
          objStandardUserGroup.User_ID = rObjEmployee.Employee_ID
          objStandardUserGroup.Group_Code = GeneralManager.GetGroupApprover
          strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUserGroup.Group_Code
          lstNewGroup.Add(objStandardUserGroup)
        End If

        Dim blnDeleteExisting As Boolean = True

        For Each objGroup In lstNewGroup
          objGroup.Action = "INSERT"
          objGroup.Source_Table_Type = objStandardUser.Source_Table_Type
          StandardUserDB.InsertUpdateUserGroup(objGroup, objMessage, rStrConnString)

          If objGroup.Source_Table_Type = "" Then
            Dim ObjExternal As External = New External()
            ObjExternal.Company_Code = objStandardUser.Company_Code
            ObjExternal.System_Code = objStandardUser.System_Code
            ObjExternal.User_ID = objStandardUser.User_ID
            ObjExternal.UserRole_Code = objGroup.Group_Code
            ObjExternal.Created_By = GeneralManager.GetSystemDesc
            ObjExternal.LastUpdated_By = GeneralManager.GetSystemDesc
            If blnDeleteExisting Then
              ExternalDB.DeleteExternalUserRoles(ObjExternal.Company_Code, ObjExternal.System_Code, ObjExternal.User_ID, rStrConnString, objMessage)
              blnDeleteExisting = False
            End If
            ExternalDB.InsertUserRole(ObjExternal, rStrConnString, objMessage)
          End If
        Next


        objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser, rStrConnString, rStrPrefixEmail)


        objSystem.Employee_ID = rObjEmployee.Employee_ID
        objSystem.Status = GeneralManager.GetStatusActive
        objSystem.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate

        If blnPendingRequest Then
          Dim objRequest As SystemAccess = New SystemAccess
          objRequest = SystemAccessManager.GetLastRequest(objSystem.System_Code, objSystem.Employee_ID, "", "", rStrConnString, objMessage)

          If objRequest IsNot Nothing Then
            objSystem.Request_ID = objRequest.Request_ID
            SystemAccessManager.UpdateRequestStatus(objSystem, "", rStrConnString, rStrPrefixEmail)
          End If

        End If
      End If


    Next

    Return ""
  End Function

  Protected Function GetUAMGroupString(ByVal rObjEmployee As Employee, ByVal rStrConnString As String) As String
    Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
    Dim strResult As String = ""

    lstGroup = GetUAMGroup(rObjEmployee, rStrConnString)
    strResult = ""

    If lstGroup Is Nothing Then Return strResult

    For Each objGroup In lstGroup
      If objGroup.Group_Code = GeneralManager.GetGroupRequester Then
        strResult = strResult & ", " & objGroup.Group_Desc
      End If
      If objGroup.Group_Code = GeneralManager.GetGroupApprover Then
        strResult = strResult & ", " & objGroup.Group_Desc
      End If
    Next

    Return strResult
  End Function

  Protected Function GetUAMGroup(ByVal rObjEmployee As Employee, ByVal rStrConnString As String) As List(Of StandardUser)
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim strUAMSystemCode As String = ""
    Dim objEmployeeCompany As OrgStruct = New OrgStruct

    Dim lstUAMSystemCode As List(Of String) = New List(Of String)
    Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
    Dim objStandardUser As StandardUser = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing
    Dim strMsg As String = ""

    Dim lstSystem As List(Of SystemAccess) = SystemAccessManager.GetServers("UAM", "", "", GeneralManager.GetStatusActive, rStrConnString, objMessage, "", "")
    objEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, rStrConnString, objMessage)

    For Each objSystem In lstSystem
      strUAMSystemCode = objSystem.System_Code
      objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", rObjEmployee.Employee_ID, objMessage, rStrConnString)
      objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, rObjEmployee.Employee_ID, objMessage, rStrConnString)

      If objStandardUser Is Nothing And objStandardUserTemp Is Nothing Then Return Nothing
      If objStandardUserTemp IsNot Nothing Then objStandardUser = objStandardUserTemp

      lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, objStandardUser.Source_Table_Type, objStandardUser.User_ID, rStrConnString, objMessage, "")

      'return 1st one only
      Return lstGroup
    Next
    Return Nothing
  End Function


#End Region

End Class
