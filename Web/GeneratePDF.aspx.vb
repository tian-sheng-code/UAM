
Partial Class GeneratePDF
    Inherits System.Web.UI.Page

  Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

    Session("gSessionLogin") = UserManager.GetUser("ADMIN", Nothing)
    Session("gSessionLogin").Login = "Y"
    Session("gSessionLogin").Culture_Code = "en-US"
    'For i As Integer = 1218 To 1227
    '  If i.ToString.Length = 3 Then
    '    ReportManager.SaveItemApprovalForm("REQ-000" & i.ToString)
    '  Else
    '    ReportManager.SaveItemApprovalForm("REQ-00" & i.ToString)
    '  End If
    'Next
    'btnPrint_Click()
    Dim objMessage As MessageObject = New MessageObject
        'ApprovalManager.TransferEffectiveUser(True, objMessage)

        'Dim result As Boolean = AuthenticationManager.EmailValidation("indri.halim@icofgroup.com", objMessage)
        'Response.Write(result)
        'ReportManager.SaveItemApprovalForm("REQ-002634")

        'ApprovalManager.SendEmailItemApprovalMessageToHOD("REQ-002354", "MMH-198", "Yap Ai Cueh (Janice)")
        'ReportManager.SaveSystemApprovalForm("MS0151", "STANDARD3_APPROVALFORM", "MMH-254", "MMH-254")
        ' ReportManager.SaveSystemApprovalForm("MS0149", "UM_APPROVALFORM", "MMH-213", "MMH-213")
        'ReportManager.SaveSystemApprovalForm("MS0001", "STANDARD_APPROVALFORM", "DGR-055", "MSCH-026")
        'ReportManager.SaveSystemApprovalForm("MS0060", "HDPT_APPROVALFORM", "MMH-98", "9060450")
        'ReportManager.SaveSystemApprovalForm("MS0122", "CORPPASS_APPROVALFORM", "MMH-131", "MMH-131")
        'ReportManager.SaveSystemApprovalForm("MS0085", "EXTERNAL_APPROVALFORM", "MXM-029", "MXM-029")
        'ReportManager.SaveSystemApprovalForm("MS0008", "STANDARD2_APPROVALFORM", "IMBI-005", "IMBI-005")
        'ReportManager.SaveSystemApprovalForm("MS0008", "EXTERNAL_APPROVALFORM", "MM187", "josie.chua@icofgroup.com")
        'SendEmail()
        'ApprovalManager.SendEmailItemApprovalMessageToHOD("REQ-002392", "MMH-201", "Lim Ek Kian")


        'AutoCreateOASAccount("MMH-253")
        'AutoCreateTravelAccount()
        'AutoCreateRCSAccount("ICOF-455")

        'AutoCreateTravelAccount("META-031")

        'AutoCreateTravelAccount("HA-24")
        'AutoCreateRCSAccount("MCAP-003", "MS0023")

        'SystemDeactivateManager.DeactivateEmployeeSystemAccount("ICOF-361")
        'AutoCreateRequest(objMessage)

        'Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=REQUESTFULFILLMENT_FORM" & "&ParaRequestSysNo=" & "REQ-000738" & "&ParaItemCode=" & "BTOKEN" & "&ParaItemSysNo=" & "BN000124" & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        'ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

        'Dim lstSystem As List(Of String) = New List(Of String)
        'lstSystem.Add("MS0011")


        'For Each strSystemCode As String In lstSystem
        '  Dim objServer As SystemAccess = SystemAccessManager.GetServer(strSystemCode, objMessage)
        '  Dim objSystemRequest As SystemAccess
        '  objSystemRequest = SystemAccessManager.GetLastRequest(strSystemCode, "MIB-132", "N", "", GeneralManager.GetConnectionString, objMessage)
        '  objSystemRequest.System_Description = objServer.System_Description

        '  Dim objApproval As Approval = New Approval
        '  objApproval.System_Description = objServer.System_Description
        '  objApproval.Request_ID = objSystemRequest.Request_ID
        '  objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
        '  objApproval.Action_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
        '  'If UCase(objApproval.Action_By) = "ADMIN" Then objApproval.Action_By = GeneralManager.GetSystemDesc
        '  'objApproval.Action_By = "ICOF-271"


        '  objApproval.Emp_ID = "MIB-132"
        '  objApproval.Approver1_ID = objServer.Approver1_By
        '  objApproval.Approver2_ID = objServer.Approver2_By
        '  objApproval.User_ID = "MIB-132"
        '  objApproval.User_Name = "NEBOT COLOM, MARIA"
        '  objApproval.Emp_Name = "NEBOT COLOM, MARIA"
        '  'SystemAccessManager.SendEmailToHOD(objSystemRequest, objApproval, "", objMessage)
        '  'SystemAccessManager.SendEmailToSecondApprover(objSystemRequest, objApproval, "", objMessage)
        '  'SystemAccessManager.SendEmailToApplicationOwner(objSystemRequest, objApproval, "", objMessage)

        'Next

        'Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem("HO-002201", objMessage)
        'objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails("HO-002201", "", objMessage, "")
        'Dim strActionCode As String = ""
        'For Each objItem As HandoverItem In objHandoverItem.HandoverItem_Detail
        '  'check 
        '  Dim strCurrentItemStatus As String = objItem.ItemDetail_Status
        '  objItem.Proc_RequiredApproval = True
        '  objItem.Send_Email = True
        '  objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval
        '  strActionCode = GeneralManager.GetApprovalActionITReviewerApproved

        'Next

        'PRManager.SendEmailToITHOD(objHandoverItem, "MMH-149")

        'Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem("HO-002292", objMessage)
        'objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails("HO-002292", "", objMessage, "")
        'PRManager.InsertNewPR(objHandoverItem, objMessage)


        'SendPurchasingRequestToLPS("HO-004237")
        'SendPurchasingRequestToLPS("HO-002766")    
        'SendPurchasingRequestToLPS("HO-002768")
        'SendPurchasingRequestToLPS("HO-002772")

        'SendPurchasingRequestToLPS("HO-000888")
        'SendPurchasingRequestToLPS("HO-000889")
        'AutoCreateRequest2(objMessage)



    End Sub

  Protected Sub AutoCreateOASAccount(ByVal rStrEmpID As String)
    'AUTO CREATE RCS ACCOUNT
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strOASSystemCode As String = ""

    Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)

    Dim lstOASSystemCode As List(Of String) = New List(Of String)
    Dim intRole As Integer = 0
    Dim strEmail As String = ""
    Dim intRCSDepartment As Integer = 0
    Dim intCompany As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
    objEmployee = EmployeeManager.GetEmployee(rStrEmpID, objMessage)
    lstOASSystemCode = SystemAccessManager.GetDefaultSystemByType(objEmployee.OrgStruct_Code, "Standard3UserBrowse.aspx", objMessage)

    lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.Employee_ID, objMessage, "")
    If lstOASSystemCode.Count > 0 Then
      For j = 0 To lstOASSystemCode.Count - 1
        strOASSystemCode = lstOASSystemCode.Item(j)
        'Dim objOASSystemOption As Standard3 = Standard3Manager.GetOptionalFieldStatus(strOASSystemCode, objMessage)
        'If objOASSystemOption.User_Site_Exists = True Then
        '  lstUserSite = Standard3Manager.GetMappingSites(strOASSystemCode, objEmployee.Employee_ID, objMessage)
        'End If

        If lstEmail.Count > 0 Then
          strEmail = lstEmail(0).Email
        End If




        Dim objUser As Standard3 = New Standard3


        Dim intStandard3UserID As Integer = 0
        Dim objUserCheck As Standard3 = New Standard3
        Dim objUserCheck_temp As Standard3 = New Standard3
        objUserCheck = Standard3Manager.GetUserByLoginID(strOASSystemCode, "", objEmployee.Employee_ID, objMessage)
        objUserCheck_temp = Standard3Manager.GetUserByLoginID(strOASSystemCode, GeneralManager.GetTemporaryTable, objEmployee.Employee_ID, objMessage)
        If Not objUserCheck Is Nothing Then
          Dim objRCSCheckUser As RCS = RCSManager.GetUser(strOASSystemCode, "", objUserCheck.User_ID, objMessage)
          Dim objRCSCheckUser_temp As RCS = RCSManager.GetUser(strOASSystemCode, GeneralManager.GetTemporaryTable, objUserCheck_temp.User_ID, objMessage)
          If objRCSCheckUser.User_Name <> "" Or objRCSCheckUser_temp.User_Name <> "" Then
            objUser.Action = "UPDATE"
            objUser.User_ID = objUserCheck.User_ID

            If objRCSCheckUser_temp.User_Name <> "" Then
              objUser.User_ID = objRCSCheckUser_temp.User_ID
            End If
          Else
            objUser.Action = "INSERT"
          End If
        Else
          objUser.Action = "INSERT"
        End If


        objUser.System_Code = strOASSystemCode
        'objUser.User_ID = txtUserID.Value
        objUser.User_Login_ID = objEmployee.Employee_ID
        objUser.User_Name = objEmployee.Employee_Name
        objUser.Email = strEmail
        objUser.Email_Authentication = strEmail
        objUser.Employee_ID = objEmployee.Employee_ID
        objUser.Phone_No = objEmployee.Ext_Number
        objUser.Mobile_No = objEmployee.Phone_Number
        objUser.Job_Title = objEmployee.Designation
        objUser.Culture_Code = "en-US"

        objUser.Status = GeneralManager.GetStatusActive
        objUser.Is_Active = GeneralManager.GetTrueBoolean
        objUser.Company_Code = Standard3DB.GetCurrentCompanyCode(strOASSystemCode, objMessage) 'GeneralManager.GetCurrentCompanyCode
        objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objUser.Source_Table_Type = GeneralManager.GetTemporaryTable

        Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
        If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
          objUser.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        Else
          objUser.Effective_Date = objEmployee.Joined_Date
        End If

        objUser.Dept_Approver_Emp_ID = objEmployee.ReportingTo_ID
        objUser.UserGroupList = Standard3Manager.GetUserRoles(strOASSystemCode, "NORMAL USER", "", objMessage, "")
        ' If objUser.User_Site_Exists = True Then objUser.UserSiteList = Standard3Manager.GetMappingSites(strOASSystemCode, objEmp.Employee_ID, objMessage)

        Standard3Manager.InsertUpdateUserWithoutApproval(objUser)

      Next
      ApprovalManager.TransferEffectiveUser(True, objMessage)
    End If


  End Sub


  Protected Sub AutoCreateTravelAccount(ByVal strEmpID As String)

    'AUTO CREATE RCS ACCOUNT
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strTravelSystemCode As String = ""
    Dim objEmployeeCompany As OrgStruct = New OrgStruct

    Dim lstDepartmentMaster As List(Of HDP) = New List(Of HDP)
    Dim lstLocationMaster As List(Of HDP) = New List(Of HDP)

    Dim lstTravelSystemCode As List(Of String) = New List(Of String)

    Dim strEmail As String = ""
    Dim intDepartment As Integer = 1
    Dim intLocation As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
        'lstTravelSystemCode = SystemAccessManager.GetDefaultSystemByType("OS0001", "HDPUserBrowse.aspx", objMessage)
        lstTravelSystemCode.Add("MS0010")
        objEmployee = EmployeeManager.GetEmployee(strEmpID, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(strEmpID, objMessage, "")
    objEmployeeCompany = OrgStructManager.GetOrgStruct(objEmployee.OrgStruct_Code, objMessage)
    If lstTravelSystemCode.Count > 0 Then
      For j = 0 To lstTravelSystemCode.Count - 1
        strTravelSystemCode = lstTravelSystemCode.Item(j)

        If Not HDPManager.CheckEmpGroupColumnExists(strTravelSystemCode, objMessage) Then Continue For

        Dim strSearchDepartmentName As String = objEmployee.Department_Desc '"Global Business, Oleochemicals"
        If strSearchDepartmentName = "Admin" Then strSearchDepartmentName = "HR & Admin"

        If objEmployeeCompany IsNot Nothing Then
          strSearchDepartmentName = objEmployeeCompany.Short_Name & " - " & strSearchDepartmentName
        End If
        If objEmployee.PositionType_Code = "HOD" Then
          strSearchDepartmentName = strSearchDepartmentName & " Mgmt"
        End If
        lstDepartmentMaster = HDPManager.GetDepartments(strTravelSystemCode, strSearchDepartmentName, objMessage, "")
        'lstLocationMaster = HDPManager.GetLocations(strTravelSystemCode, lstOrgStruct.Text, objMessage, "")

        If lstEmail.Count > 0 Then
          strEmail = lstEmail(0).Email
        End If
        If lstDepartmentMaster.Count > 0 Then
          intDepartment = lstDepartmentMaster(0).Department_ID
        End If
        intLocation = 2

        Dim objHDP As HDP = New HDP

        Dim intTravelUserID As Integer = 0
        intTravelUserID = HDPManager.GetUserIDByEmployeeID(strTravelSystemCode, objEmployee.Employee_ID, objMessage)
        If intTravelUserID <> 0 Then
          Dim objHDPCheckUser As HDP = HDPManager.GetUser(strTravelSystemCode, "", intTravelUserID, objMessage)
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
        objHDP.User_Login_ID = objEmployee.Employee_Name ' "Tan Yeow Peng"
        objHDP.User_Name = objEmployee.Employee_Name ' "Tan Yeow Peng"

        objHDP.Contact_No = ""
        objHDP.Department_ID = intDepartment
        objHDP.Job_Title = IIf(objEmployee.Designation.Length > 50, Left(objEmployee.Designation, 50), objEmployee.Designation)
        objHDP.Mobile_No = ""
        objHDP.Status_User = True
        objHDP.Location_ID = intLocation
        objHDP.IP_Address = ""
        objHDP.Employee_ID = objEmployee.Employee_ID
        objHDP.Email = strEmail
        objHDP.Requester_Desc = objEmployee.Ext_Number
        Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
        If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
          objHDP.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        Else
          objHDP.Effective_Date = objEmployee.Joined_Date
        End If
        'objHDP.Employee_Group = lstEmpGroup.SelectedValue

        HDPManager.InsertUpdateUserWithoutApproval(objHDP)

      Next
      ApprovalManager.TransferEffectiveUser(True, objMessage)
    End If


  End Sub

  Protected Sub AutoCreateRCSAccount(ByVal strEmpID As String)
    'AUTO CREATE RCS ACCOUNT
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strRCSSystemCode As String = ""

    Dim lstRoleMaster As List(Of RCS) = New List(Of RCS)
    Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
    Dim lstCompanyMaster As List(Of RCS) = New List(Of RCS)

    Dim lstRCSSystemCode As List(Of String) = New List(Of String)
    Dim intRole As Integer = 0
    Dim strEmail As String = ""
    Dim intRCSDepartment As Integer = 0
    Dim intCompany As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0

        lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType("OS0003", "RCSUserBrowse.aspx", objMessage)
        lstRCSSystemCode.Add("OS0003")
        objEmployee = EmployeeManager.GetEmployee(strEmpID, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(strEmpID, objMessage, "")
    If lstRCSSystemCode.Count > 0 Then
      For j = 0 To lstRCSSystemCode.Count - 1
        strRCSSystemCode = lstRCSSystemCode.Item(j)

        lstCompanyMaster = RCSManager.GetCompanys(strRCSSystemCode, "INTER-CONTINENTAL OILS & FATS PTE. LTD.", objMessage, "")
        If lstCompanyMaster.Count > 0 Then
          intCompany = lstCompanyMaster(0).Company_ID
        End If

        lstRoleMaster = RCSManager.GetRoles(strRCSSystemCode, "User", "", objMessage, "")
        For i = 0 To lstRoleMaster.Count - 1
                    If lstRoleMaster(i).Role_Name.Trim().ToLower() = "user" Then
                        intRole = lstRoleMaster(i).Role_ID
                    End If
                Next

        If lstEmail.Count > 0 Then
          strEmail = lstEmail(0).Email
        End If

                intRCSDepartment = RCSManager.UpdateRCSDepartment(strRCSSystemCode, objEmployee.Department_Desc)

                'lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
                'If lstDepartmentMaster.Count > 0 Then
                '  intDepartment = lstDepartmentMaster(0).Department_ID
                'Else
                '  Dim objDepartment As RCS = New RCS
                '  objDepartment.Department_Desc = lstDepartment.SelectedItem.Text
                '  objDepartment.System_Code = strRCSSystemCode
                '  objDepartment.Action = "INSERT"
                '  objDepartment.Status_User = True
                '  RCSManager.InsertUpdateDepartment(objDepartment, GeneralManager.GetConnectionString)
                '  lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
                '  If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
                'End If


                Dim objRCS As RCS = New RCS

                Dim intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, strEmpID, objMessage)
                'intRCSUserID = RCSManager.GetUserIDByADAccount(strRCSSystemCode, objEmployee.AD_Account, objMessage)
                If intRCSUserID <> 0 Then
                    Dim objRCSCheckUser As RCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage)
                    Dim objRCSCheckUser_temp As RCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage)
                    If objRCSCheckUser.User_Name <> "" Or objRCSCheckUser_temp.User_Name <> "" Then
                        'If objRCSCheckUser.Status_User = True Then
                        '  Continue For
                        'Else
                        objRCS.Action = "UPDATE"
                        objRCS.User_ID = intRCSUserID
                        'End If
                    Else
                        objRCS.Action = "INSERT"
                    End If
                Else
                    objRCS.Action = "INSERT"
                End If



                objRCS.System_Code = strRCSSystemCode
        objRCS.User_Login_ID = objEmployee.Employee_ID
        objRCS.Account_Name = objEmployee.AD_Account
        objRCS.User_Name = objEmployee.Employee_Name

        objRCS.Full_Name = objEmployee.Bank_Account_Name
        objRCS.Bank_Account_No = objEmployee.Bank_Account_No
        objRCS.Role_ID = intRole
        objRCS.Confirmation = False

        objRCS.Joined_Date = objEmployee.Joined_Date
        objRCS.Confirmation_Date = ""
        objRCS.Resignation_Date = ""
        objRCS.Status_User = True
        objRCS.Allow_Login = True
        objRCS.Company_ID = intCompany
        objRCS.Attempt = 0

        objRCS.Employee_ID = objEmployee.Employee_ID
        objRCS.Email = strEmail
        objRCS.Mobile_No = ""
        objRCS.Phone_No = objEmployee.Ext_Number
        objRCS.Job_Title = "" ' objEmployee.Designation
        objRCS.Description = ""
        objRCS.Department_ID = intRCSDepartment
        objRCS.Department_Head_ID = 0
        Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
        If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
          objRCS.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        Else
          objRCS.Effective_Date = objEmployee.Joined_Date
        End If
        objRCS.Employee_Group = objEmployee.Employee_Group

        RCSManager.InsertUpdateUserWithoutApproval(objRCS)

      Next
      ApprovalManager.TransferEffectiveUser(True, objMessage)
    End If


  End Sub


  Protected Sub AutoCreateRCSAccount(ByVal strEmpID As String, byval rStrSystemCode As string)
    'AUTO CREATE RCS ACCOUNT
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strRCSSystemCode As String = ""

    Dim lstRoleMaster As List(Of RCS) = New List(Of RCS)
    Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
    Dim lstCompanyMaster As List(Of RCS) = New List(Of RCS)

    Dim lstRCSSystemCode As List(Of String) = New List(Of String)
    Dim intRole As Integer = 0
    Dim strEmail As String = ""
    Dim intRCSDepartment As Integer = 0
    Dim intCompany As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0

    'lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType("OS0003", "RCSUserBrowse.aspx", objMessage)
    lstRCSSystemCode.Add(rStrSystemCode)
    objEmployee = EmployeeManager.GetEmployee(strEmpID, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(strEmpID, objMessage, "")
    If lstRCSSystemCode.Count > 0 Then
      For j = 0 To lstRCSSystemCode.Count - 1
        strRCSSystemCode = lstRCSSystemCode.Item(j)

                lstCompanyMaster = RCSManager.GetCompanys(strRCSSystemCode, "", objMessage, "")
                If lstCompanyMaster.Count > 0 Then
                    intCompany = lstCompanyMaster(0).Company_ID
                End If

                lstRoleMaster = RCSManager.GetRoles(strRCSSystemCode, "", "", objMessage, "")
                For i = 0 To lstRoleMaster.Count - 1
                    If lstRoleMaster(i).Role_Name.Trim().ToLower() = "user" Then
                        intRole = lstRoleMaster(i).Role_ID
                    End If
                Next

                If lstEmail.Count > 0 Then
          strEmail = lstEmail(0).Email
        End If

        intRCSDepartment = RCSManager.UpdateRCSDepartment(strRCSSystemCode, objEmployee.Department_Desc)
        'lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
        'If lstDepartmentMaster.Count > 0 Then
        '  intDepartment = lstDepartmentMaster(0).Department_ID
        'Else
        '  Dim objDepartment As RCS = New RCS
        '  objDepartment.Department_Desc = lstDepartment.SelectedItem.Text
        '  objDepartment.System_Code = strRCSSystemCode
        '  objDepartment.Action = "INSERT"
        '  objDepartment.Status_User = True
        '  RCSManager.InsertUpdateDepartment(objDepartment, GeneralManager.GetConnectionString)
        '  lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
        '  If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
        'End If


        Dim objRCS As RCS = New RCS


                Dim intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, strEmpID, objMessage)
                'intRCSUserID = RCSManager.GetUserIDByADAccount(strRCSSystemCode, objEmployee.AD_Account, objMessage)
                If intRCSUserID <> 0 Then
                    Dim objRCSCheckUser As RCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage)
                    Dim objRCSCheckUser_temp As RCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage)
                    If objRCSCheckUser.User_Name <> "" Or objRCSCheckUser_temp.User_Name <> "" Then
                        'If objRCSCheckUser.Status_User = True Then
                        '  Continue For
                        'Else
                        objRCS.Action = "UPDATE"
                        objRCS.User_ID = intRCSUserID
                        'End If
                    Else
                        objRCS.Action = "INSERT"
                    End If
                Else
                    objRCS.Action = "INSERT"
                End If


                objRCS.System_Code = strRCSSystemCode
        objRCS.User_Login_ID = objEmployee.Employee_ID
        objRCS.Account_Name = objEmployee.AD_Account
        objRCS.User_Name = objEmployee.Employee_Name

        objRCS.Full_Name = objEmployee.Bank_Account_Name
        objRCS.Bank_Account_No = objEmployee.Bank_Account_No
        objRCS.Role_ID = intRole
        objRCS.Confirmation = False

        objRCS.Joined_Date = objEmployee.Joined_Date
        objRCS.Confirmation_Date = ""
        objRCS.Resignation_Date = ""
        objRCS.Status_User = True
        objRCS.Allow_Login = True
        objRCS.Company_ID = intCompany
        objRCS.Attempt = 0

        objRCS.Employee_ID = objEmployee.Employee_ID
        objRCS.Email = strEmail
        objRCS.Mobile_No = ""
        objRCS.Phone_No = objEmployee.Ext_Number
        objRCS.Job_Title = "" ' objEmployee.Designation
        objRCS.Description = ""
        objRCS.Department_ID = intRCSDepartment
        objRCS.Department_Head_ID = 0
        Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
        If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
          objRCS.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        Else
          objRCS.Effective_Date = objEmployee.Joined_Date
        End If
        objRCS.Employee_Group = objEmployee.Employee_Group

        RCSManager.InsertUpdateUserWithoutApproval(objRCS)

      Next
      ApprovalManager.TransferEffectiveUser(True, objMessage)
    End If


  End Sub


  Protected Sub SendEmail()
    Dim objMessage As MessageObject = New MessageObject
    Dim rStrRemark As String = ""
    Dim blnRequesterTopMgmt As Boolean = False
    Dim rObjRequest As SystemAccess = SystemAccessManager.GetRequest("R22/000001", objMessage)
    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", rObjRequest.Request_ID, objMessage)

    Dim rStrRequestStatus As String = rObjRequest.Request_Status
    If rStrRequestStatus = GeneralManager.GetRequestStatusPendingHODApproval Then
      SystemAccessManager.SendEmailToHOD(rObjRequest, objApproval, rStrRemark, objMessage)
      'SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
    ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingAccountApproval Then
      SystemAccessManager.SendEmailToSecondApprover(rObjRequest, objApproval, rStrRemark, objMessage)
      SystemAccessManager.SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
    ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
      SystemAccessManager.SendEmailToApplicationOwner(rObjRequest, objApproval, rStrRemark, objMessage)
      SystemAccessManager.SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
   

    End If
  End Sub


    Public Sub AutoCreateRequest2(ByVal rObjMessage As MessageObject)

        Dim rObjRequestLost = RequestLostManager.GetRequestLost("RL-000171", rObjMessage)

        'auto create request item
        Dim objOldRequestItem As RequestItem = New RequestItem()
        Dim objRequestItem As RequestItem = New RequestItem()
        Dim objRequestItemBK As RequestItem = New RequestItem()

        Dim strRequestSysNo As String = ""
        Dim strRequestRefNo As String = ""

        Dim objItemBankToken As ItemBankToken = New ItemBankToken()
        Dim lstBankTokenDetail As List(Of ItemBankTokenDetail) = New List(Of ItemBankTokenDetail)

        objRequestItem.Employee_ID = rObjRequestLost.Emp_ID
        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
        objRequestItem.Item_Code = rObjRequestLost.Item_Code

        objOldRequestItem = RequestItemManager.GetRequestItem(rObjRequestLost.Request_SysNo, rObjMessage)
        If objOldRequestItem IsNot Nothing Then
            strRequestRefNo = objOldRequestItem.Request_RefNo
            objRequestItem.Request_Type = objOldRequestItem.Request_Type
            objRequestItem.Request_Category = objOldRequestItem.Request_Category
        End If

        objRequestItem.Remark = Resources.Message.AutoCreateRequestRemarkLostDamage & strRequestRefNo

        strRequestRefNo = ""
        rObjMessage = RequestItemManager.CreateRequestItem(objRequestItem)
        strRequestSysNo = rObjMessage.ReturnKey
        objRequestItem = RequestItemManager.GetRequestItem(strRequestSysNo, rObjMessage)
        If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo


        If rObjRequestLost.Item_Code = GeneralManager.GetItemBankTokenPhysical Then
            lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(rObjRequestLost.Item_SysNo, "", rObjMessage, "")
            If lstBankTokenDetail.Count > 0 Then
                For Each objBankTokenDetail In lstBankTokenDetail
                    objRequestItemBK = New RequestItem(objBankTokenDetail)
                    If objBankTokenDetail.AccessRight_Code = "" Then Continue For
                    objRequestItemBK.Request_SysNo = strRequestSysNo

                    Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(rObjRequestLost.Request_SysNo, rObjMessage)
                    objRequestItemBK.BankToken_Request_Type = BankTokenRequestType

                    objItemBankToken = ItemBankTokenManager.GetItemBankToken(rObjRequestLost.Item_SysNo, rObjMessage)
                    If objItemBankToken IsNot Nothing Then
                        objRequestItemBK.BankToken_CompanyGroup_Code = objItemBankToken.EntityGroup_Code
                        objRequestItemBK.BankToken_Request_Type = objItemBankToken.Banktoken_type
                    End If
                    objRequestItemBK.Action = "INSERT"
                    objRequestItemBK.BankToken_Status_Code = GeneralManager.GetRequestItemDetailStatusActive
                    objRequestItemBK.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
                    RequestItemManager.InsertUpdateRequestItemBankToken(objRequestItemBK)
                Next
                ReportManager.SaveItemApprovalForm(strRequestSysNo)
            End If
        End If

    End Sub

    Public Sub AutoCreateRequest(ByVal rObjMessage As MessageObject)

    Dim rObjRequestLost As RequestLost
    Dim objEmployee As Employee = New Employee()

    rObjRequestLost = New RequestLost()
    rObjRequestLost.Action = "UPDATE"
    rObjRequestLost.Company_Code = GeneralManager.GetCurrentCompanyCode
    rObjRequestLost.Lost_SysNo = "RL-000007"
    rObjRequestLost.Item_Desc = "Mobile Phone/Tablet"
    rObjRequestLost.Item_SysNo = "HP0018"
    rObjRequestLost.Item_Detail = "Code: HP0018 <br /> Brand: Samsung <br /> Model: S5 <br /> Company: ICOF <br /> Provider: Maxis <br /> IMEI#: 353687062932709 <br /> Serial No:  <br /> PIN#: "
    rObjRequestLost.Status = "A"
    rObjRequestLost.Item_Code = "DEPTMPHONE"
    rObjRequestLost.ItemStatus_Code = "D"
    rObjRequestLost.ItemStatus_Desc = "Damaged"
    rObjRequestLost.ItemStatus_Date = "15-Dec-2017"
    rObjRequestLost.Created_By = "ICOF042"
    rObjRequestLost.ItemStatus_Remarks = "Please get replacement"
    rObjRequestLost.Sequence = "1"
    rObjRequestLost.Emp_ID = "ICOF019"
    rObjRequestLost.Handover_SysNo = "HO-000431"
    rObjRequestLost.Request_SysNo = "REQ-000434"
    objEmployee = EmployeeManager.GetEmployee(rObjRequestLost.Emp_ID, rObjMessage)
    rObjRequestLost.Emp_Name = objEmployee.Employee_Name

    'auto create request item
    Dim objOldRequestItem As RequestItem = New RequestItem()
    Dim objRequestItem As RequestItem = New RequestItem()
    Dim objRequestItemBK As RequestItem = New RequestItem()

    Dim strRequestSysNo As String = ""
    Dim strRequestRefNo As String = ""

    Dim objItemBankToken As ItemBankToken = New ItemBankToken()
    Dim lstBankTokenDetail As List(Of ItemBankTokenDetail) = New List(Of ItemBankTokenDetail)

    objRequestItem.Employee_ID = rObjRequestLost.Emp_ID
    objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
    objRequestItem.Item_Code = rObjRequestLost.Item_Code

    objOldRequestItem = RequestItemManager.GetRequestItem(rObjRequestLost.Request_SysNo, rObjMessage)
    If objOldRequestItem IsNot Nothing Then
      strRequestRefNo = objOldRequestItem.Request_RefNo
      objRequestItem.Request_Type = objOldRequestItem.Request_Type
      objRequestItem.Request_Category = objOldRequestItem.Request_Category
    End If

    objRequestItem.Remark = Resources.Message.AutoCreateRequestRemarkLostDamage & strRequestRefNo

    strRequestRefNo = ""
    rObjMessage = RequestItemManager.CreateRequestItem(objRequestItem)
    strRequestSysNo = rObjMessage.ReturnKey
    objRequestItem = RequestItemManager.GetRequestItem(strRequestSysNo, rObjMessage)
    If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo


    If rObjRequestLost.Item_Code = GeneralManager.GetItemBankTokenPhysical Then
      lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(rObjRequestLost.Item_SysNo, "", rObjMessage, "")
      If lstBankTokenDetail.Count > 0 Then
        For Each objBankTokenDetail In lstBankTokenDetail
          objRequestItemBK = New RequestItem(objBankTokenDetail)
          If objBankTokenDetail.AccessRight_Code = "" Then Continue For
          objRequestItemBK.Request_SysNo = strRequestSysNo
          objItemBankToken = ItemBankTokenManager.GetItemBankToken(rObjRequestLost.Item_SysNo, rObjMessage)
          If objItemBankToken IsNot Nothing Then objRequestItemBK.BankToken_CompanyGroup_Code = objItemBankToken.EntityGroup_Code
          objRequestItemBK.Action = "INSERT"
          objRequestItemBK.BankToken_Status_Code = GeneralManager.GetRequestItemDetailStatusActive
          objRequestItemBK.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
          RequestItemManager.InsertUpdateRequestItemBankToken(objRequestItemBK)
        Next
        ReportManager.SaveItemApprovalForm(strRequestSysNo)
      End If
    End If

    If strRequestRefNo <> "" Then
      'txtCompleteAcknowledgementRequestSysNo.Value = strRequestSysNo
      'litCompleteAcknowledgement.Text = Resources.Message.AutoCreateRequestItem & " " & strRequestRefNo
      'mpeCompleteAcknowledgement.Show()
    End If
  End Sub

  Protected Sub btnPrintFulfillment_Click()
    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=REQUESTFULFILLMENT_FORM" & "&ParaRequestSysNo=" & txtRequestSysNo.Text & "&ParaItemCode=" & "BTOKEN" & "&ParaItemSysNo=" & txtTokenSysNo.Text & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub


  Public Sub SendPurchasingRequestToLPS(ByVal strHandoverSysNo As String)

    Dim objMessage As MessageObject = New MessageObject
    Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem(strHandoverSysNo, objMessage)
    objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(strHandoverSysNo, "", objMessage, "")
    For Each objItem As HandoverItem In objHandoverItem.HandoverItem_Detail
      'check 
      Dim strCurrentItemStatus As String = objItem.ItemDetail_Status
      objItem.Proc_NewPR = True
      objItem.Proc_RequiredApproval = False
    Next
    PRManager.InsertNewPR(objHandoverItem, objMessage)
    Call HandoverItemDB.InsertUpdateHandoverItem(objHandoverItem, objMessage)
  End Sub

End Class
