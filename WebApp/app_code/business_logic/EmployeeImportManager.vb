Imports System.IO
Imports NPOI.HSSF.UserModel
Imports NPOI.SS.UserModel
Imports NPOI.XSSF.UserModel
Imports System.Data.SqlClient
Imports System.Data
Imports System.Collections.Generic
Imports System.Globalization

Public Class EmployeeImportManager
  Dim lstAllMsg As List(Of String) = New List(Of String)()
  Dim lstErrorDB As List(Of String) = New List(Of String)()
  Dim lstNewEmployee As List(Of String) = New List(Of String)
  Dim mapHeader As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)()

#Region "Private"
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

#End Region

#Region "Import Data"

  Public Sub ImportData(ByRef rlstAllMsg As List(Of String))
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)()
    Dim ObjMessage As MessageObject = New MessageObject()

    Dim strNow As String = Now().ToString(GeneralManager.GetDateTimeFullFormatConfig)
    Dim strDestination As String = GeneralManager.GetUAMExcelPath() & "PROCESSED\" & strNow.Replace(":", "-")
    Dim strProcessFolderPath As String = GeneralManager.GetUAMExcelPath() & "PROCESSING\"

    Dim strError As String = ""
    Dim strNewEmp As String = ""

    Try

      'creating processing folder
      If Not Directory.Exists(strProcessFolderPath) Then
        Directory.CreateDirectory(strProcessFolderPath)
      End If

      Dim filePaths_Process() As String = Directory.GetFiles(strProcessFolderPath)
      Dim filePaths() As String = Directory.GetFiles(GeneralManager.GetUAMExcelPath())

      'delete all files in processing folder
      For Each filePath As String In filePaths_Process
        File.Delete(filePath)
      Next
      'copy file to processing folder
      For Each filePath As String In filePaths
        File.Copy(filePath, strProcessFolderPath & "\" & Path.GetFileName(filePath), True)
      Next
      filePaths_Process = Directory.GetFiles(strProcessFolderPath)

      'read file from processing folder
      For Each filePath As String In filePaths_Process
        lstAllMsg.Clear()
        lstNewEmployee.Clear()
        strError = ""
        strNewEmp = ""

        If filePath.ToLower().EndsWith(".xls") Or filePath.ToLower().EndsWith(".xlsx") Then
          lstEmployee = LoadEmployeeExcelFile(Path.GetFileName(filePath), filePath, ObjMessage)

          If lstEmployee.Count > 0 Then
            ImportEmployeeData(lstEmployee, lstErrorDB, lstNewEmployee, ObjMessage)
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

          If lstErrorDB.Count > 0 Or lstAllMsg.Count > 0 Then
            ObjMessage = SendEmailImportNotification(filePath, strDestination, strError, strNow)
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

      ApprovalManager.TransferEffectiveUser(True, ObjMessage)

      'delete all files in processing folder
      For Each filePath As String In filePaths
        File.Delete(filePath)
      Next

    Catch ex As Exception
      SendEmailErrorNotification("Time: " & strNow & _
                                 "<br/><br/>Error: " & ex.Message.ToString & _
                                 "<br/><br/>ObjMessage MsgCode: " & ObjMessage.MsgCode & _
                                 "<br><br/>ObjMessage MsgBody: " & ObjMessage.MsgBody & _
                                 "<br/><br/>StackTrace: " & ex.StackTrace.ToString)
      Throw ex
    End Try
  End Sub

  Private Sub ImportEmployeeData(ByVal rLstEmployee As List(Of Employee), ByVal rlstError As List(Of String), ByVal rLstNew As List(Of String), ByRef rObjMessage As MessageObject)
    Dim ObjMessage As MessageObject = New MessageObject()
    Dim objExistingEmployee As Employee
    Dim lstExistingEmployee As List(Of Employee) = New List(Of Employee)
    Dim lstEmailEmployee As List(Of Employee) = New List(Of Employee)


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
    Dim strBackColor As String = "WHITE"
    Dim strHighlightColor As String = "#fde783" 'light yellow 

    Dim objExistingEmployeeTransfer As EmployeeTransferHistory = Nothing
    Dim objEmployeeTransfer As EmployeeTransferHistory = New EmployeeTransferHistory()

    Dim blnCancelTransfer As Boolean

    Try
      rlstError.Clear()
      rLstNew.Clear()
      For Each objEmployee In rLstEmployee
        'blnValid = False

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


            ElseIf lstChanges.Count > 0 Then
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
                If objExistingEmployee.Status = GeneralManager.GetStatusInactive And objEmployee.OfficialLast_Date <> "" Then
                  objEmployee.Status = GeneralManager.GetStatusActive
                End If
              End If

            ElseIf objExistingEmployee.Status = GeneralManager.GetStatusInactive And objEmployee.OfficialLast_Date <> "" Then

              objEmployee.Action = "UPDATE"
              If objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_MMH Then
                lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_Others, ObjMessage)

              ElseIf objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_Others Then
                lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_MMH, ObjMessage)
              End If

              'always 1 loop only
              For Each objSystemAccess2 As SystemAccess In lstSystemAccess
                strConnString2 = GeneralManager.GetServerConnectionString(objSystemAccess2.Conn_ServerName, objSystemAccess2.Conn_DatabaseName, objSystemAccess2.Conn_UserId, objSystemAccess2.Conn_Password)
                objExistingEmployee = Nothing
                objExistingEmployee = EmployeeManager.GetEmployee(objEmployee.Employee_ID, strConnString2, ObjMessage)
                If objExistingEmployee IsNot Nothing Then
                  objEmployee.Alias_Name = objExistingEmployee.Alias_Name
                  objEmployee.Ext_Number = objExistingEmployee.Ext_Number
                  objEmployee.DID_Number = objExistingEmployee.DID_Number
                  objEmployee.Location = objExistingEmployee.Location
                  objEmployee.AD_Account = objExistingEmployee.AD_Account
                  objEmployee.Remarks = objExistingEmployee.Remarks
                  objEmployee.Status = objExistingEmployee.Status
                  lstEmailEmployee = EmployeeManager.GetEmployeeEmails(objExistingEmployee.Employee_ID, strConnString2, ObjMessage, "")
                End If
              Next

            End If

            'new employee without official last date will insert to UAM 
          ElseIf objEmployee.OfficialLast_Date = "" Then
            objEmployee.Action = "INSERT"

            lstSystemAccess = New List(Of SystemAccess)

            If objEmployee.Status = "" Then
              objEmployee.Status = GeneralManager.GetStatusPending
            Else
              If objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_MMH Then
                lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_Others, ObjMessage)

              ElseIf objEmployee.UAM_Instance = GeneralManager.GetUAMInstanceUAM_Others Then
                lstSystemAccess = MasterManager.GetSYS_UAMInstance(GeneralManager.GetUAMInstanceUAM_MMH, ObjMessage)
              End If

              'always 1 loop only
              For Each objSystemAccess2 As SystemAccess In lstSystemAccess
                strConnString2 = GeneralManager.GetServerConnectionString(objSystemAccess2.Conn_ServerName, objSystemAccess2.Conn_DatabaseName, objSystemAccess2.Conn_UserId, objSystemAccess2.Conn_Password)
                objExistingEmployee = Nothing
                objExistingEmployee = EmployeeManager.GetEmployee(objEmployee.Employee_ID, strConnString2, ObjMessage)
                If objExistingEmployee IsNot Nothing Then
                  objEmployee.Alias_Name = objExistingEmployee.Alias_Name
                  objEmployee.Ext_Number = objExistingEmployee.Ext_Number
                  objEmployee.DID_Number = objExistingEmployee.DID_Number
                  objEmployee.Location = objExistingEmployee.Location
                  objEmployee.AD_Account = objExistingEmployee.AD_Account
                  objEmployee.Remarks = objExistingEmployee.Remarks

                  lstEmailEmployee = EmployeeManager.GetEmployeeEmails(objExistingEmployee.Employee_ID, strConnString2, ObjMessage, "")
                End If
              Next

            End If
          End If


          strAddMsg = "<br/>"
          strMsg = ""
          strBackColor = "WHITE"


          If objEmployee.Action <> "" Or objEmployeeTransfer.Action <> "" Or blnCancelTransfer Then

            If objEmployee.Action <> "" Then 'insert/ update Employee_Head
              ObjMessage = EmployeeManager.InsertUpdateEmployee(objEmployee, strConnString)
              If lstEmailEmployee.Count > 0 Then
                EmployeeManager.DeleteEmployeeEmails(objEmployee.Employee_ID, strConnString)
                ObjMessage = EmployeeManager.InsertEmployeeEmails(lstEmailEmployee, "INSERT", strConnString)
              End If
            End If

            If ObjMessage.MsgCode <> "" Then
              strFullMsg = GetMessageDetail(objEmployee.Employee_ID & "-" & objEmployee.Employee_Name, Resources.Caption._Error, objSystemAccess.System_Description, ObjMessage.MsgCode, "RED")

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
                  strHighlightColor = "#fde783" 'light yellow 
                  If objExistingEmployee.OfficialLast_Date <> "" And objEmployee.OfficialLast_Date = "" Then
                    strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_CancellationOfResignation, strHighlightColor)
                    'If objExistingEmployee.PhysicalLast_Date <> "" Then
                    ObjMessage = ExitClearanceManager.DeleteExitClearance(objEmployee, strConnString)
                    'strAddMsg = strAddMsg & "<br/>" & GetMessageStyle(Resources.Message.EmployeeImport_CancellationOfResignation, strHighlightColor)
                    'End If
                  ElseIf objExistingEmployee.OfficialLast_Date = "" And objEmployee.OfficialLast_Date <> "" Then
                    strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_LastDayIsUpdated, strHighlightColor)
                  End If
                End If
              ElseIf blnCancelTransfer Then
                strAddMsg = ""
                strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_TransferDepartmentIsCancelled, strHighlightColor)
              End If

              lstChanges_Temp = New List(Of String)

              If objEmployeeTransfer.Action = "UPDATE" Then
                strMsg = Resources.Message.EmployeeImport_EmployeeTransferChangesMessage
                lstChanges_Temp = GeneralManager.CompareObjectWithValue(objExistingEmployeeTransfer, objEmployeeTransfer, lstChanges_Transfer.ToArray)
                strMsg = strMsg.Replace("<Fields>", GetChangesDetail(lstChanges_Temp).Replace("_", " "))
                If objExistingEmployeeTransfer.Commencement_Date = "" Then strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_UpdateTransferDate, strHighlightColor)
              ElseIf objEmployeeTransfer.Action = "INSERT" Then
                strMsg = Resources.Message.EmployeeImport_EmployeeTransferNewMessage
                lstChanges_Temp = GeneralManager.CompareObjectWithValue(objExistingEmployeeTransfer, objEmployeeTransfer, lstChanges_Transfer.ToArray)
                strMsg = strMsg.Replace("<Fields>", GetChangesDetail(lstChanges_Temp).Replace("_", " "))
                strAddMsg = strAddMsg & GetMessageStyle(Resources.Message.EmployeeImport_UpdateTransferDate, strHighlightColor)
              ElseIf objEmployee.Action = "UPDATE" Then
                strMsg = Resources.Message.EmployeeImport_EmployeeChangesMessage
                lstChanges_Temp = GeneralManager.CompareObjectWithValue(objExistingEmployee, objEmployee, lstChanges.ToArray)
                strMsg = strMsg.Replace("<Fields>", GetChangesDetail(lstChanges_Temp).Replace("_", " "))

                If lstChanges.Contains("Bank_Account_Name") And objEmployee.Status <> GeneralManager.GetStatusInactive Then UpdateRCSAccount(objEmployee, strConnString)
                If lstChanges.Contains("PositionType_Desc") And objEmployee.Status = GeneralManager.GetStatusActive Then UpdateUAMAccount(objEmployee, strConnString)
                If lstChanges.Contains("Joined_Date") And CDate(objEmployee.Joined_Date) >= Now Then UpdateEffectiveDate(objEmployee, strConnString)

              End If

              strFullMsg = GetMessageDetail(objEmployee.Employee_ID & "-" & objEmployee.Employee_Name, strAction, objSystemAccess.System_Description, _
                                        strMsg & strAddMsg, strBackColor)

            End If
            rlstError.Add(strFullMsg)
            If strAction = Resources.Caption.Creation And objEmployee.Status <> GeneralManager.GetStatusActive Then rLstNew.Add(strFullMsg)



          End If

        Next


      Next
    Catch ex As Exception
      rObjMessage.MsgBody = "ImportEmployeeData<br>" & ex.Message.ToString

      Throw


    End Try
  End Sub

#End Region

#Region "Load Data"
  Private Function LoadEmployeeExcelFile(ByVal rStrFilename As String, ByVal rStrPath As String, ByRef rObjMessage As MessageObject) As List(Of Employee)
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

    Dim objOrgStruct As OrgStruct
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
            blnHeaderFound = True
            'prepare column header
            While objRow.GetCell(intColIdx) IsNot Nothing
              Dim objCell As ICell = objRow.GetCell(intColIdx)
              strValue = GetCellValue(objCell)
              If strValue.ToUpper() = GeneralManager.GetEmployeeExcelHeaderMap_Bank1BeneficiaryName Then strValue = GeneralManager.GetEmployeeExcelHeaderMap_BankAccountName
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

            'read data
            lstError.Clear()

            strUAMInstance = ""
            strUAMInstance = GetCellValue(objRow.GetCell(GetMapHeader("UAMInstance"))).ToUpper
            If strUAMInstance = "" Then
              strError = GetString(Resources.Caption.UAMInstance, strUAMInstance, True, 100)
              If strError <> "" Then strError = strError & "<br/>"

              If strError <> "" Then
                strMsg = GetMessageDetail(GetCellValue(objRow.GetCell(GetMapHeader("EmployeeID"))), Resources.Caption._Error, strUAMInstance, strError, "RED")

                lstError.Add(strMsg)
                lstAllMsg.AddRange(lstError)
              End If
            Else
              Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
              Dim ObjMessage As MessageObject = New MessageObject

              lstSystemAccess = MasterManager.GetSYS_UAMInstance(strUAMInstance, ObjMessage)
              If lstSystemAccess.Count = 0 Then lstSystemAccess = MasterManager.GetSYS_UAMInstance("", ObjMessage)

              For Each objSystemAccess As SystemAccess In lstSystemAccess

                strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)


                objEmployee = New Employee()
                'DepartmentDesc|EmployeeID|EmployeeName|HireDate|Supervisor|HOD|UAMAccess|UAMInst|LastDate|BeneficiaryName|PositionDesc

                objEmployee.OrgStruct_Short_Name = rStrFilename.Replace(".xlsx", "").Replace(".xls", "")
                objOrgStruct = Nothing
                objOrgStruct = OrgStructManager.GetOrgStructByName(objEmployee.OrgStruct_Short_Name, strConnString, New MessageObject())
                If objOrgStruct IsNot Nothing Then
                  objEmployee.OrgStruct_Code = objOrgStruct.OrgStruct_Code
                End If
                objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
                objEmployee.Employee_ID = GetCellValue(objRow.GetCell(GetMapHeader("EmployeeID")))
                objEmployee.Employee_Name = GetCellValue(objRow.GetCell(GetMapHeader("EmployeeName")))
                objEmployee.Bank_Account_Name = GetCellValue(objRow.GetCell(GetMapHeader("BankAccountName")))
                objEmployee.Joined_Date = GetCellValue(objRow.GetCell(GetMapHeader("HireDate")), True)
                objEmployee.Department_Desc = GetCellValue(objRow.GetCell(GetMapHeader("DeptDesc")))
                objEmployee.Department_Code = GetDepartment(objEmployee.OrgStruct_Code, strConnString, objEmployee.Department_Desc)
                objEmployee.PositionType_Desc = GetCellValue(objRow.GetCell(GetMapHeader("UAMAccess")))
                objEmployee.UAM_Instance = objSystemAccess.System_Code
                objEmployee.PositionType_Code = GetPositionType(objEmployee.PositionType_Desc, strConnString)
                objEmployee.Designation = GetCellValue(objRow.GetCell(GetMapHeader("PositionDesc")))
                objEmployee.ReportingTo_ID = GetCellValue(objRow.GetCell(GetMapHeader("Supervisor")))
                objEmployee.ReportingTo_Name = GetEmployeeName(objEmployee.ReportingTo_ID, strConnString)
                objEmployee.HOD_ID = GetCellValue(objRow.GetCell(GetMapHeader("HOD")))
                objEmployee.HOD_Name = GetEmployeeName(objEmployee.HOD_ID, strConnString)
                objEmployee.OfficialLast_Date = GetCellValue(objRow.GetCell(GetMapHeader("LastDate")), True)
                If objEmployee.OfficialLast_Date = "" Then objEmployee.OfficialLast_Date = GeneralManager.GetOfficialLastDate_Default
                strError = ValidateExcelData(intRowIdx, objEmployee, strUAMInstance)
                If strError <> "" Then
                  strMsg = GetMessageDetail(objEmployee.Employee_ID & "-" & objEmployee.Employee_Name, Resources.Caption._Error, objSystemAccess.System_Description, strError, "RED")
                  lstError.Add(strMsg)
                Else
                  lstEmployee.Add(objEmployee)
                End If
              Next
            End If

            If lstError.Count > 0 Then
              lstAllMsg.AddRange(lstError)
            End If

          End If
        Next
      Next


      StrWer.Dispose()
      Return lstEmployee
    Catch ex As Exception
      rObjMessage.MsgBody = rStrFilename & "<br>" & ex.Message.ToString
      If StrWer IsNot Nothing Then StrWer.Dispose()
      Throw
    End Try

  End Function

  Private Function ValidateExcelData(ByVal rIntRowIdx As Integer, ByVal rObjEmployee As Employee, ByVal rStrUamInstance As String) As String
    Dim lstError As List(Of String) = New List(Of String)()
    Dim strError As String
    Dim strErrors As String
    Dim strPrefix As String

    Try


      strPrefix = "Row " & rIntRowIdx & ": "
      strError = ""
      strErrors = ""
      strError = GetString(Resources.Caption.EmployeeID, rObjEmployee.Employee_ID, True, 12)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetString(Resources.Caption.EmployeeName, rObjEmployee.Employee_Name, True, 100)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetString(Resources.Caption.BeneficiaryName, rObjEmployee.Bank_Account_Name, True, 100)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetDate(Resources.Caption.HireDate, rObjEmployee.Joined_Date, True)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetString(Resources.Caption.PositionDesc, rObjEmployee.Designation, False, 100)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetDate(Resources.Caption.LastDate, rObjEmployee.OfficialLast_Date, True)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = IIf(rObjEmployee.OrgStruct_Code = "", String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.Company, rObjEmployee.OrgStruct_Short_Name), "")
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetString(Resources.Caption.DepartmentDesc, rObjEmployee.Department_Desc, True, 50)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetString(Resources.Caption.DepartmentDesc, rObjEmployee.Department_Desc, True, 50)
      If strError <> "" Then strErrors = strErrors & strError & "<br/>"

      strError = GetString(Resources.Caption.UAMAccess, rObjEmployee.PositionType_Desc, True, 50)
      If strError <> "" Then
        strErrors = strErrors & strError & "<br/>"
      Else
        strError = IIf(rObjEmployee.PositionType_Code = "", String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.UAMAccess, rObjEmployee.PositionType_Code), "")
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"
      End If

      strError = GetString(Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID, True, 12)
      If strError <> "" Then
        strErrors = strErrors & strError & "<br/>"
      Else
        strError = IIf(rObjEmployee.ReportingTo_Name = "", String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.Supervisor, rObjEmployee.ReportingTo_ID), "")
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"
      End If

      strError = GetString(Resources.Caption.HOD, rObjEmployee.HOD_ID, True, 12)
      If strError <> "" Then
        strErrors = strErrors & strError & "<br/>"
      Else
        strError = IIf(rObjEmployee.HOD_Name = "", String.Format(Resources.Message.EmployeeImport_notFoundInTheSystem, Resources.Caption.HOD, rObjEmployee.HOD_ID), "")
        If strError <> "" Then strErrors = strErrors & strError & "<br/>"
      End If

      strErrors = strErrors & ValidateUAMINstance(rObjEmployee, rStrUamInstance)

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


    Try
      lstSystemAccess = MasterManager.GetSYS_UAMInstance("", ObjMessage)

      For Each objSystemAccess As SystemAccess In lstSystemAccess
        strConnString = GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)

        objExistingEmployee = Nothing
        objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, strConnString, ObjMessage)

        If objExistingEmployee IsNot Nothing Then
          objExistingEmployee.UAM_Instance = objSystemAccess.System_Code
          'If objExistingEmployee.Status <> GeneralManager.GetStatusInactive Then lstExistingEmployee.Add(objExistingEmployee)
          lstExistingEmployee.Add(objExistingEmployee)
        End If

      Next

      If lstExistingEmployee.Count > 0 Then
        If lstExistingEmployee.Count = 2 Then
          'BOTH to UAM MMH, UAM OTHERS, NA
          If rStrUamInstance.ToUpper <> GeneralManager.GetUAMInstanceUAM_Both And _
            lstExistingEmployee(0).Status <> GeneralManager.GetStatusInactive And _
            lstExistingEmployee(1).Status <> GeneralManager.GetStatusInactive Then

            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMAccess, GeneralManager.GetUAMInstanceUAM_Both, rStrUamInstance.ToUpper) & "<br/>"
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & " "
            If rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_MMH Then
              strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInUAMOthers) & "<br/>"
            ElseIf rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_MMH Then
              strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInUAM) & "<br/>"
            Else
              strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInBoth) & "<br/>"
            End If

            '  'UAM to BOTH (have inactive record in UAM Others)
            'Else
            '  If lstExistingEmployee(0).Status <> lstExistingEmployee(1).Status Then
            '    If lstExistingEmployee(0).Status = GeneralManager.GetStatusInactive And lstExistingEmployee(1).Status <> GeneralManager.GetStatusInactive Then
            '      lstExistingEmployee(0) = lstExistingEmployee(1)
            '    ElseIf lstExistingEmployee(1).Status = GeneralManager.GetStatusInactive And lstExistingEmployee(0).Status <> GeneralManager.GetStatusInactive Then
            '      lstExistingEmployee(1) = lstExistingEmployee(0)
            '    End If
            '  End If
          End If

          'all to NA   
        ElseIf rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_NA Then
          strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMAccess, lstExistingEmployee(0).UAM_Instance, rStrUamInstance.ToUpper) & "<br/>"
          strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & " "
          strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_DeactiveEmployeeInBoth) & "<br/>"

        ElseIf lstExistingEmployee.Count = 1 Then
          'Others to Both
          If lstExistingEmployee(0).UAM_Instance = GeneralManager.GetUAMInstanceUAM_Others And rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_Both Then
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMAccess, lstExistingEmployee(0).UAM_Instance, rStrUamInstance.ToUpper) & "<br/>"
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & "<br/>"
            'MMH to Others, Others to MMH 
          ElseIf rStrUamInstance.ToUpper <> GeneralManager.GetUAMInstanceUAM_Both And lstExistingEmployee(0).UAM_Instance <> rStrUamInstance.ToUpper Then
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_IsUpdatedFromTo, Resources.Caption.UAMAccess, lstExistingEmployee(0).UAM_Instance, rStrUamInstance.ToUpper) & "<br/>"
            strErrors = strErrors & String.Format(Resources.Message.EmployeeImport_InvalidUpdate) & "<br/>"
            'UAM to Both
          ElseIf lstExistingEmployee(0).UAM_Instance = GeneralManager.GetUAMInstanceUAM_MMH And rStrUamInstance.ToUpper = GeneralManager.GetUAMInstanceUAM_Both Then
            rObjEmployee.Status = lstExistingEmployee(0).Status
          End If
        End If
      End If

      Return strErrors

    Catch ex As Exception
      Throw ex
    End Try
  End Function

  Private Function GetPositionType(ByVal rStrValue As String, ByVal rstrConnString As String) As String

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

  Private Function GetEmployeeName(ByVal rStrValue As String, ByVal rstrConnString As String) As String

    Dim lst As DataSet = Nothing
    Dim objEmployee As Employee = Nothing
    Dim objMessage As MessageObject = New MessageObject()
    Try
      objEmployee = EmployeeManager.GetEmployee(rStrValue, rstrConnString, objMessage)

      If objEmployee IsNot Nothing Then
        Return objEmployee.Employee_Name
      End If

    Catch ex As Exception
      Throw ex
    End Try
    Return ""
  End Function

  Private Function GetDepartment(ByVal rStrCompanyCode As String, ByVal rstrConnString As String, ByVal rStrValue As String) As String

    Dim lstDept As List(Of OrgStruct)
    Dim objOrgStruct As OrgStruct = New OrgStruct()
    Dim objMessage As MessageObject = New MessageObject()
    Try
      lstDept = OrgStructManager.GetOrgStructDepts(rStrCompanyCode, "", rStrValue, "", "", rstrConnString, objMessage, "")

      If objMessage.MsgCode = "" Then
        If lstDept.Count > 0 Then
          objOrgStruct = lstDept(0)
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

#Region "Notification"

  Public Function SendEmailImportNotification(ByVal rStrfilePath As String, ByVal rStrDestinationPath As String, ByVal rStrError As String, ByVal rStrNow As String) As MessageObject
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

    strHeader = "<tr style ='background-color:#f4d028;'><th>" & Resources.Caption.Employee & _
                  "</th><th>" & Resources.Caption.Action & _
                  "</th><th>" & Resources.Caption.UAMInstance & _
                  "</th><th>" & Resources.Caption.Information & "</th></tr>"

    If String.IsNullOrEmpty(rStrError) Then rStrError = "<tr><td colspan='4' align='center'>N.A</td></tr>"
    strEmailDetail = "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>" & strHeader & rStrError & "</table>"

    strEmailMessage = strEmailMessage.Replace("<ImportDate>", rStrNow)
    strEmailMessage = strEmailMessage.Replace("<FileName>", strFileName)
    strEmailMessage = strEmailMessage.Replace("<Detail>", strEmailDetail)


    If strEmailRecepient <> "" Then
      GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, strFileName & " " & rStrNow)
      File.WriteAllText(rStrDestinationPath & "\" & Path.GetFileName(rStrfilePath).Replace(".xlsx", ".htm").Replace(".xls", ".htm"), strEmailMessage)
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
                  "</th><th>" & Resources.Caption.Information & "</th></tr>"

    If String.IsNullOrEmpty(rStrMsg) Then rStrMsg = "<tr><td colspan='4' align='center'>N.A</td></tr>"
    strEmailDetail = "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>" & strHeader & rStrMsg & "</table>"

    strEmailMessage = strEmailMessage.Replace("<Detail>", strEmailDetail)


    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rStrFilename & " " & rStrNow)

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


    strEmailRecepient = GeneralManager.GetTechnicalSupportEmail
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmployeeImport_ErrorNotification")
    strEmailMessage = rStrMessage

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, "ImportEmp" & Now().ToString(GeneralManager.GetDateTimeFullFormatConfig))

    Return objMessage
  End Function

#End Region

#Region "Format Message"

  Private Function GetMessageDetail(ByVal rStrEmployee As String, ByVal rStrAction As String, _
                                    ByVal rStrUAMInstance As String, ByVal rStrRemark As String, _
                                    Optional ByVal rStrColor As String = "WHITE") As String

    Return "<tr style ='background-color:" & rStrColor & ";'><td>" & rStrEmployee & _
                    "</td><td>" & rStrAction & _
                    "</td><td>" & rStrUAMInstance & _
                    "</td><td>" & rStrRemark & "</td></tr>"

  End Function

  Private Function GetMessageStyle(ByVal rStrMsg As String, Optional ByVal rStrColor As String = "WHITE") As String

    Return "<div style ='background-color:" & rStrColor & ";'>" & rStrMsg & "</div>"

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
                                ByVal rStr2 As String, Optional ByVal rStrColor As String = "WHITE") As String

    Return "<tr style ='background-color:" & rStrColor & ";'><td>" & rStrField & _
                    "</td><td>" & rStr1 & _
                    "</td><td>" & rStr2 & "</td></tr>"

  End Function

#End Region

#Region "Others"

  Protected Sub UpdateRCSAccount(ByVal rObjEmployee As Employee, ByVal rstrConnString As String)
    Dim objMessage As MessageObject = New MessageObject
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strRCSSystemCode As String = ""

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
          objRCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage, rstrConnString)

          If objRCS.User_ID = 0 Then
            objRCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage, rstrConnString)
            objRCS.Source_Table_Type = ""
          Else
            objRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If

          If objRCS IsNot Nothing Then
            If objRCS.User_ID <> 0 Then
              objRCS.Full_Name = rObjEmployee.Bank_Account_Name
              objRCS.Department_ID = intDepartment
              objRCS.System_Code = strRCSSystemCode
              RCSManager.InsertUpdateUserOnly(objRCS, rstrConnString)
            End If
          End If

        End If
      Next
    End If
  End Sub

  Protected Sub UpdateUAMAccount(ByVal rObjEmployee As Employee, ByVal rStrConnString As String)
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

    Dim lstSystem As List(Of SystemAccess) = SystemAccessManager.GetServers("UAM", "", "", GeneralManager.GetStatusActive, rStrConnString, objMessage, "", "")
    objEmployee = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, rStrConnString, objMessage)


    For Each objSystem In lstSystem
      strUAMSystemCode = objSystem.System_Code
      Dim objStandardUser As StandardUser = Nothing
      Dim objStandardUserTemp As StandardUser = Nothing
      objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", rObjEmployee.Employee_ID, objMessage, rStrConnString)

      objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, rObjEmployee.Employee_ID, objMessage, rStrConnString)

      If objStandardUser IsNot Nothing Or objStandardUserTemp IsNot Nothing Then
        'USER ALREADY EXIST 
        objStandardUser = New StandardUser
        objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
        objStandardUser.System_Code = strUAMSystemCode
        objStandardUser.User_ID = rObjEmployee.Employee_ID
        objStandardUser.User_Name = rObjEmployee.Employee_ID
        objStandardUser.Employee_ID = rObjEmployee.Employee_ID
        objStandardUser.Email = strEmail
        objStandardUser.Status = GeneralManager.GetStatusActive
        objStandardUser.Action = "UPDATE"
        If objStandardUserTemp Is Nothing Then
          objStandardUser.Source_Table_Type = ""
        Else
          objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If
        'objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser, rStrConnString)
        objStandardUserTemp = objStandardUser
        If objMessage.MsgCode = "" Then
          Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
          Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
          Dim objGroup As StandardUser = Nothing
          Dim objGroupInsert As StandardUser = Nothing
          lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, rStrConnString, objMessage, "")

          For Each objGroup In lstGroup
            If objGroup.Group_Code <> GeneralManager.GetGroupRequester And objGroup.Group_Code <> GeneralManager.GetGroupApprover Then
              lstNewGroup.Add(objGroup)
            End If
            objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
            StandardUserDB.DeleteUserGroup(objGroup, objMessage, rStrConnString)
          Next

          strRoles = ""
          If rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or _
             rObjEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Then
            objStandardUser = New StandardUser
            objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
            objStandardUser.System_Code = strUAMSystemCode
            objStandardUser.User_ID = rObjEmployee.Employee_ID
            objStandardUser.Group_Code = GeneralManager.GetGroupRequester
            strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
            lstNewGroup.Add(objStandardUser)
          End If

          If rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or _
            SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, rStrConnString, objMessage, "", rObjEmployee.Employee_ID).Count > 0 Then
            objStandardUser = New StandardUser
            objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
            objStandardUser.System_Code = strUAMSystemCode
            objStandardUser.User_ID = rObjEmployee.Employee_ID
            objStandardUser.Group_Code = GeneralManager.GetGroupApprover
            strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
            lstNewGroup.Add(objStandardUser)
          End If

          For Each objGroup In lstNewGroup
            objGroup.Action = "INSERT"
            objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
            StandardUserDB.InsertUpdateUserGroup(objGroup, objMessage, rStrConnString)
          Next

          blnRequestCreated = True
        End If
      End If


    Next


  End Sub

  Protected Sub UpdateEffectiveDate(ByVal rObjEmployee As Employee, ByVal rStrConnString As String)
    Dim objMessage As MessageObject = New MessageObject()
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objSystemUserManager As BaseUserManager
    Dim objSystemUser As BaseUser = New BaseUser()

    lstSystemAccess = SystemAccessDB.GetRequests(GeneralManager.GetCurrentCompanyCode, "", rObjEmployee.Employee_ID, "", rStrConnString, objMessage)
    For Each objSystemAccess As SystemAccess In lstSystemAccess
      objSystemUser = New BaseUser()
      objSystemUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      objSystemUser.Employee_ID = rObjEmployee.Employee_ID
      objSystemUser.Effective_Date = rObjEmployee.Joined_Date
      objSystemUser.LastUpdated_ByName = GeneralManager.GetSystemDesc
      objSystemUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      objSystemAccess = SystemAccessDB.GetRequest(GeneralManager.GetCurrentCompanyCode, objSystemAccess.Request_ID, rStrConnString, objMessage)
      objSystemUserManager = BaseUserManager.GetInstance(objSystemAccess)
      objSystemUserManager.UpdateSystemEffectiveDate(objSystemUser, rStrConnString, objMessage)
    Next

  End Sub
#End Region

End Class
