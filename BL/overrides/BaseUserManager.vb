Imports Microsoft.VisualBasic
Imports System.Reflection
Imports System.ComponentModel
Imports System.Collections.Generic
Imports Newtonsoft.Json

Public Class BaseUserManager

    Private _system_code As String

    Public Property System_Code As String
        Get
            Return _system_code
        End Get
        Set(rStrValue As String)
            _system_code = rStrValue
        End Set
    End Property

    Public Function GetSystemUser(ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As BaseUser
        Dim type As Type = Me.GetType()
        Dim method As MethodInfo
        Dim ret As Object
        Dim strConnString As String = IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString)

        If rStrUserID.StartsWith("T") AndAlso type.ToString().EndsWith("HDPManager") Then
            method = type.GetMethod("GetTechnician")
            ret = method.Invoke(Me, New Object() {System_Code, rStrSourceTableType, rStrUserID.Substring(1), rObjMessage})
        ElseIf type.ToString().EndsWith("RCSManager") Or type.ToString().EndsWith("StandardUserManager") Or type.ToString().EndsWith("HDPManager") Then 'will call from employee import
            method = type.GetMethod("GetUser")
            ret = method.Invoke(Me, New Object() {System_Code, rStrSourceTableType, rStrUserID, rObjMessage, strConnString})
        ElseIf type.ToString().EndsWith("EMSManager") Then 'will call from employee import
            method = type.GetMethod("GetUser")
            ret = method.Invoke(Me, New Object() {"", System_Code, rStrSourceTableType, rStrUserID, rObjMessage})
        ElseIf type.ToString().EndsWith("eIRManager") Then 'will call from employee import
            method = type.GetMethod("GetUser")
            ret = method.Invoke(Me, New Object() {System_Code, rStrUserID, rStrSourceTableType, rObjMessage})
        Else
            method = type.GetMethod("GetUser")
            ret = method.Invoke(Me, New Object() {System_Code, rStrSourceTableType, rStrUserID, rObjMessage})
        End If

        Return CType(ret, BaseUser)
    End Function


    Public Sub UpdateSystemEffectiveDate(ByVal rObjBaseUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)
        Dim type As Type = Me.GetType()
        Dim method As MethodInfo
        Dim ret As Object
        rObjBaseUser.System_Code = System_Code

        If type.ToString().EndsWith("HDPManager") Then
            method = type.GetMethod("UpdateTechnicianEffectiveDate")
            ret = method.Invoke(Me, New Object() {rObjBaseUser, rStrConnString})
        End If

        method = type.GetMethod("UpdateEffectiveDate")
        ret = method.Invoke(Me, New Object() {rObjBaseUser, rStrConnString})


    End Sub

    Public Shared Function GetInstance(ByVal rObjSystemAccess As SystemAccess) As BaseUserManager
        Dim objMgr As BaseUserManager = Nothing

        If rObjSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
            objMgr = New IFUNDManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
            objMgr = New ACMSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
            objMgr = New CFSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
            objMgr = New CLSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
            objMgr = New CMSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("CorpPassUserBrowse.aspx") Then
            objMgr = New CorpPassManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then
            objMgr = New SharePointManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
            objMgr = New ExternalManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
            objMgr = New FPSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
            objMgr = New ICPManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
            objMgr = New RMIManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
            objMgr = New StandardUserManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
            objMgr = New ICTSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
            objMgr = New RCSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            objMgr = New HDPManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then
            objMgr = New EPSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
            objMgr = New NCTSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
            objMgr = New Standard2Manager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
            objMgr = New Standard3Manager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
            objMgr = New UMManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
            objMgr = New EMSManager()
        ElseIf rObjSystemAccess.Navigate_Url.Contains("eIRUserBrowse.aspx") Then
            objMgr = New eIRManager()

        End If

        objMgr.System_Code = rObjSystemAccess.System_Code
        Return objMgr
    End Function


#Region "Public Methods (Application Users)"

    ''' <summary>
    ''' this to retrieve converted user object to external user
    ''' </summary>
    ''' <param name="rObjUser"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetApplicationUser(ByVal rObjUser As BaseUser) As External
        Dim objAppUser As External = New External()
        Dim strSystemCode As String = rObjUser.System_Code
        Dim objMessage As MessageObject = New MessageObject()

        objAppUser.Company_Code = GeneralManager.GetCurrentCompanyCode()
        objAppUser.System_Code = strSystemCode
        'objAppUser.User_ID = rObjUser.User_Login_ID
        'If String.IsNullOrEmpty(objAppUser.User_ID) Then objAppUser.User_ID = rObjUser.Employee_ID
        'If String.IsNullOrEmpty(objAppUser.User_ID) Then objAppUser.User_ID = rObjUser.User_ID

        objAppUser.User_ID = rObjUser.User_ID
        objAppUser.User_Login_ID = rObjUser.User_Login_ID
        If String.IsNullOrEmpty(objAppUser.User_Login_ID) Then objAppUser.User_Login_ID = rObjUser.Employee_ID
        If String.IsNullOrEmpty(objAppUser.User_Login_ID) Then objAppUser.User_Login_ID = rObjUser.User_ID

        objAppUser.Employee_ID = rObjUser.Employee_ID
        objAppUser.User_Name = rObjUser.User_Name
        objAppUser.Status = rObjUser.Status
        objAppUser.Email = rObjUser.Email
        objAppUser.Action = rObjUser.Action
        objAppUser.Active_From = rObjUser.Active_From
        objAppUser.Active_Until = rObjUser.Active_Until
        objAppUser.Attributes = GeneralManager.XMLSerialize(rObjUser)
        objAppUser.LastUpdated_By = GeneralManager.GetCurrentUserID()
        objAppUser.Created_By = GeneralManager.GetCurrentUserID()
        objAppUser.Request_ID = rObjUser.Request_ID
        objAppUser.Roles = New List(Of External.Role)()

        Try
            objAppUser.LastUpdated_Date = IIf(String.IsNullOrEmpty(rObjUser.LastUpdated_Date), Nothing, rObjUser.LastUpdated_Date)
        Catch ex As Exception

        End Try

        If TypeOf rObjUser Is ACMS Then
            Dim objACMS As ACMS = CType(rObjUser, ACMS)
            AddRole(objAppUser, objACMS.User_Group_ID, objACMS.User_Group_Name)

        ElseIf TypeOf rObjUser Is CFS Then
            Dim objCFS As CFS = CType(rObjUser, CFS)
            'get roles from temp table

            If Not (String.IsNullOrEmpty(strSystemCode)) Then
                Dim lstCFSRole As List(Of CFS) = CFSManager.GetUserRoles(strSystemCode, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objCFS.User_ID, objMessage)
                For Each objCFSRole As CFS In lstCFSRole
                    AddRole(objAppUser, objCFSRole.User_Role_Id, objCFSRole.User_Role_Name)
                Next
            End If


        ElseIf TypeOf rObjUser Is CMS Then
            Dim objCMS As CMS = CType(rObjUser, CMS)
            AddRole(objAppUser, objCMS.User_Group_ID, objCMS.User_Group_Name)

        ElseIf TypeOf rObjUser Is FPS Then
            Dim objFPS As FPS = CType(rObjUser, FPS)
            'Dim lstFields() As String = "Vessel,Shipment_Import_Export,Provisional_Invoice,Final_Invoice,TR_Details,TR_Redemption,Export_Settlement,Broker_Settlement,Reverse_TR,Bank_Master,Gold_Hill,User_Account,Shipment_Schedule,Shipment_Schedule_3_Columns,Outstanding_Receivable_Report,Outstanding_Payable_Report,ICOF_Position_Report,Loan_Position_Report,Monthly_Shipment_PL,Daily_Transaction_Report,Purchases_Report,Monthly_Export_Report,LC_Nego_Bank_Report,External,Claim_Bill_Edit,Claim_Bill_Verify,Budgeted_Freight_Report,Insurance_Report,Short_Weight_Claim_Report,Import_Supplier,SIKOF_Receipt,Master_Data".Split(",")
            Dim lstFields() As String = "Vessel,Shipment_Import_Export,Provisional_Invoice,Final_Invoice,TR_Details,TR_Redemption,Export_Settlement,Broker_Settlement,Reverse_TR,Bank_Master,User_Account,Shipment_Schedule,Shipment_Schedule_3_Columns,Outstanding_Receivable_Report,Outstanding_Payable_Report,ICOF_Position_Report,Loan_Position_Report,Monthly_Shipment_PL,Daily_Transaction_Report,Purchases_Report,Monthly_Export_Report,LC_Nego_Bank_Report,External,Claim_Bill_Edit,Claim_Bill_Verify,Budgeted_Freight_Report,Insurance_Report,Short_Weight_Claim_Report,Master_Data".Split(",")
            Dim objType As Type = objFPS.GetType()

            For Each strField As String In lstFields
                Dim intValue As Integer = CType(objType.GetProperty(strField).GetValue(objFPS, Nothing), Integer)
                If intValue = 3 Then Continue For 'noaccess
                Dim strRole As String = IIf(intValue = 1, "Modify ", "View ") & strField
                AddRole(objAppUser, strRole, strRole.Replace("_", " "))
            Next

        ElseIf TypeOf rObjUser Is External Then

            If Not (String.IsNullOrEmpty(strSystemCode)) Then
                Dim lstRole As List(Of External) = ExternalManager.GetUserRoles(strSystemCode, rObjUser.User_ID, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objMessage, "")
                'objAppUser.Roles = lstRole
                For Each objRole As External In lstRole
                    AddRole(objAppUser, objRole.UserRole_Code, objRole.UserRole_Desc)
                Next
            End If


        ElseIf TypeOf rObjUser Is HDP Then

            Dim objHDP As HDP = CType(rObjUser, HDP)
            If Not (String.IsNullOrEmpty(strSystemCode)) Then
                If objHDP.Is_Technician Then
                    'AddRole(objAppUser, "Technician", "Technician")
                    Dim lstHDPRole As List(Of HDP) = HDPManager.GetTechnicianRoles(strSystemCode, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), IIf(objHDP.Old_UserID = 0, objHDP.User_ID, objHDP.Old_UserID), objMessage, "")
                    For Each objHDPRole As HDP In lstHDPRole
                        AddRole(objAppUser, objHDPRole.Role_ID, objHDPRole.Role_Desc)
                    Next
                Else
                    AddRole(objAppUser, "User", "User")
                End If
            End If


        ElseIf TypeOf rObjUser Is IFUND Then
            Dim objIFund As IFUND = CType(rObjUser, IFUND)
            Dim strRoleDesc As String = objIFund.User_Role.ToString()
            If objIFund.User_Role >= 1 And objIFund.User_Role <= 5 Then strRoleDesc = Choose(objIFund.User_Role, "Normal User", "Verification Supervisor", "Approval Officer", "Invoice Approval Officer", "Super User")
            AddRole(objAppUser, objIFund.User_Role, strRoleDesc)
            If objIFund.Admin_Check Then AddRole(objAppUser, "Admin_Check", "Admin Role")
            If objIFund.Limited_Admin Then AddRole(objAppUser, "Limited_Admin", "Limited Admin")
            If objIFund.FD_Check Then AddRole(objAppUser, "FD_Check", "Involve in FD/Loan")
            If objIFund.Contract_Check Then AddRole(objAppUser, "Contract_Check", "Involve in Contract")
            If objIFund.ContractAdmin_Check Then AddRole(objAppUser, "ContractAdmin_Check", "Contract Admin")

        ElseIf TypeOf rObjUser Is ICP Then
            Dim objICP As ICP = CType(rObjUser, ICP)
            If objICP.Limited Then AddRole(objAppUser, "Limited", "Limited Admin")
            If objICP.Import_Update Then AddRole(objAppUser, "Import_Update", "Import and Update")
            If objICP.Report Then AddRole(objAppUser, "Report", "Report")
            If objICP.Claim_Survey_By Then AddRole(objAppUser, "Claim_Survey_By", "Claim Survey By")
            If objICP.Sellers Then AddRole(objAppUser, "Sellers", "Sellers")
            If objICP.Reverse_Printing Then AddRole(objAppUser, "Reverse_Printing", "Reverse Printing")
            If objICP.System_Setup Then AddRole(objAppUser, "System_Setup", "System Setup")
            If objICP.Batch_Printing Then AddRole(objAppUser, "Batch_Printing", "Batch Printing")
            If objICP.Brokers Then AddRole(objAppUser, "Brokers", "Brokers")
            If objICP.Insurance_Clauses Then AddRole(objAppUser, "Insurance_Clauses", "Insurance Clauses")

        ElseIf TypeOf rObjUser Is RCS Then
            Dim objRCS As RCS = CType(rObjUser, RCS)
            AddRole(objAppUser, objRCS.Role_ID, objRCS.Role_Desc)

        ElseIf TypeOf rObjUser Is RMI Then
            Dim objRMI As RMI = CType(rObjUser, RMI) '
            Dim lstFields() As String = "Claim_Bill_Edit,Claim_Bill_Verify,User_Account".Split(",")
            Dim objType As Type = objRMI.GetType()

            For Each strField As String In lstFields
                Dim intValue As Integer = CType(objType.GetProperty(strField).GetValue(objRMI, Nothing), Integer)
                If intValue = 3 Then Continue For 'noaccess
                Dim strRole As String = IIf(intValue = 1, "Modify ", "View ") & strField
                AddRole(objAppUser, strRole, strRole.Replace("_", " "))
            Next
        ElseIf TypeOf rObjUser Is NCTS Then
            Dim objStandard2 As NCTS = CType(rObjUser, NCTS)
            For Each objStandardRole In objStandard2.UserGroupList
                AddRole(objAppUser, objStandardRole.Code, objStandardRole.Description, objStandardRole.Active_From, objStandardRole.Active_Until)
            Next
        ElseIf TypeOf rObjUser Is Standard2 Then
            Dim objStandard2 As Standard2 = CType(rObjUser, Standard2)
            For Each objStandardRole In objStandard2.UserGroupList
                AddRole(objAppUser, objStandardRole.Code, objStandardRole.Description, objStandardRole.Active_From, objStandardRole.Active_Until)
            Next
        ElseIf TypeOf rObjUser Is Standard3 Then
            Dim objStandard3 As Standard3 = CType(rObjUser, Standard3)
            For Each objStandardRole In objStandard3.UserGroupList
                AddRole(objAppUser, objStandardRole.Code, objStandardRole.Description, objStandardRole.Active_From, objStandardRole.Active_Until)
            Next
        ElseIf TypeOf rObjUser Is StandardUser Then 'including ICTS

            If Not (String.IsNullOrEmpty(strSystemCode)) Then
                Dim objStandard As StandardUser = CType(rObjUser, StandardUser)
                Dim lstStandardRole As List(Of StandardUser) = StandardUserManager.GetUserGroups(strSystemCode, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objStandard.User_ID, objMessage, "")
                For Each objStandardRole In lstStandardRole
                    AddRole(objAppUser, objStandardRole.Group_Code, objStandardRole.Group_Desc, objStandardRole.Active_From, objStandardRole.Active_Until)
                Next
            End If



        ElseIf TypeOf rObjUser Is UM Then
            Dim objUM As UM = CType(rObjUser, UM)
            For Each itm In objUM.UserAccessList
                AddRole(objAppUser, itm.SubDivCode & "/" & itm.AccessCode, itm.SubDivDesc & "/" & itm.AccessDesc)
            Next
        ElseIf TypeOf rObjUser Is CorpPass Then
            Dim objUM As CorpPass = CType(rObjUser, CorpPass)
            For Each itm In objUM.UserDetailList
                AddRole(objAppUser, itm.OrgStruct_ID & "/" & itm.Role_ID, itm.OrgStruct_Desc & "/" & itm.Agency_Desc & "/" & itm.App_Desc & "/" & itm.Role_Desc)
            Next

        ElseIf TypeOf rObjUser Is SharePoint Then
            Dim objUM As SharePoint = CType(rObjUser, SharePoint)
            For Each itm In objUM.UserDetailList
                AddRole(objAppUser, itm.Group_ID & "/" & itm.AccessRight_ID, itm.Group_Desc & "/" & itm.AccessRight_Desc)
            Next

        ElseIf TypeOf rObjUser Is EMS Then
            Dim objUM As EMS = CType(rObjUser, EMS)

            If (String.IsNullOrEmpty(rObjUser.Status)) Then
                Try
                    If (objUM.EmployeeProjectAccessInfoDTO.WFS_StatusCode = EMS.WFS_StatusCode_Active) Then
                        objAppUser.Status_User = "A"
                        rObjUser.Status = "A"
                    Else
                        objAppUser.Status_User = "I"
                        rObjUser.Status = "I"
                    End If
                Catch ex As Exception
                    objAppUser.Status_User = "A"
                    rObjUser.Status = "A"
                End Try

            Else
                objAppUser.Status_User = rObjUser.Status
            End If

            'get role from either these 2 object
            If Not (objUM.EmployeeAccess Is Nothing) Then

                objAppUser.Attributes = JsonConvert.SerializeObject(objUM.EmployeeAccess)

                If Not (objUM.EmployeeAccess.AccessValue Is Nothing) Then
                    For Each itm In objUM.EmployeeAccess.AccessValue
                        AddRole(objAppUser, itm.RoleCode, itm.RoleCode)
                    Next
                End If

            ElseIf Not (objUM.EmployeeProjectAccessInfoDTO Is Nothing) Then

                objAppUser.Attributes = JsonConvert.SerializeObject(objUM.EmployeeProjectAccessInfoDTO)

                If Not (objUM.EmployeeProjectAccessInfoDTO.AccessValue Is Nothing) Then
                    For Each itm In objUM.EmployeeProjectAccessInfoDTO.ListAccessValue
                        AddRole(objAppUser, itm.RoleCode, itm.RoleCode)
                    Next

                End If

            End If




        ElseIf TypeOf rObjUser Is eIR Then
            Dim objUM As eIR = CType(rObjUser, eIR)

            If Not (objUM.EmployeeAccess Is Nothing) Then
                If (objUM.EmployeeAccess.bitStatus) Then
                    rObjUser.Status = "A"
                Else
                    rObjUser.Status = "I"
                End If

                If Not (objUM.EmployeeAccess.AssignedRoles Is Nothing) Then
                    For Each itm In objUM.EmployeeAccess.AssignedRoles
                        AddRole(objAppUser, itm.Name, itm.Name)
                    Next
                End If
            End If

        ElseIf TypeOf rObjUser Is EPS Then
            Dim objUM As EPS = CType(rObjUser, EPS)
            For Each itm In objUM.UserGroupList
                AddRole(objAppUser, itm.Code, itm.Description)
            Next

        End If





        Return objAppUser
    End Function

    Private Shared Sub AddRole(ByVal rObjAppUser As External, ByVal rStrRoleCode As String, ByVal rStrRoleDesc As String, Optional ByVal rStrActiveFrom As String = "", Optional ByVal rStrActiveUntil As String = "")
        Dim objRole As External.Role = New External.Role()
        objRole.Role_Code = rStrRoleCode
        objRole.Role_Desc = rStrRoleDesc
        objRole.Active_From = rStrActiveFrom
        objRole.Active_Until = rStrActiveUntil
        'objRole.AccessRight_Code 
        rObjAppUser.Roles.Add(objRole)
    End Sub

    ''' <summary>
    ''' this is to store application user info into UAM
    ''' </summary>
    ''' <param name="rObjUser"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function InsertUpdateApplicationUser(ByVal rObjUser As BaseUser) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()

        Try


            Dim objAppUser As External = GetApplicationUser(rObjUser)

            'IF INSERT
            'Dim blnResultCompare As Boolean = True
            ''IF UPDATE - Compare old and new group
            'If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
            '  blnResultCompare = CompareChangesBaseUser(rObjUser, objAppUser)
            'End If
            'If blnResultCompare = False Then Throw New Exception()

            'only save when not temp
            If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then Return objMessage
            If String.IsNullOrEmpty(objAppUser.Action) Then
                objAppUser.Action = "INSERT"
            End If

            If (objAppUser.Action = "INSERT") Then
                SystemAccessDB.Check2FAExist(rObjUser)
            End If

            '--Assign 'T' to User_ID for technician to differentiate in ExternalApp_User
            If TypeOf rObjUser Is HDP Then
                Dim objHDP As HDP = CType(rObjUser, HDP)
                If objHDP.Is_Technician And objAppUser.Source_Table_Type = "" Then
                    objAppUser.User_ID = "T" & objAppUser.User_ID
                End If
            End If

            BaseUserDB.InsertUpdateApplicationUser(objAppUser, objMessage)

        Catch ex As Exception
            Throw
        End Try

        Return objMessage
    End Function

    Public Shared Function InsertUpdateRequestUser(ByVal rObjUser As BaseUser) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()

        Try
            Dim objAppUser As External = GetApplicationUser(rObjUser)

            BaseUserDB.InsertUpdateRequestUser(objAppUser, objMessage)

        Catch ex As Exception

        End Try

        Return objMessage

    End Function

    Public Shared Function ClearApplicationUser(ByVal rStrSystemCode As String) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()
        BaseUserDB.ClearApplicationUser(rStrSystemCode, objMessage)
        Return objMessage
    End Function

    'Public Shared Function CompareChangesBaseUser(ByVal rObjUser As BaseUser, rObjAppUser As External) As Boolean
    '  'False if all the fields is same
    '  'True if there's any fields is changes
    '  Dim blnChange As Boolean = True
    '  CompareChangesBaseUser = True
    '  ' check the attributes
    '  Dim objMessage As MessageObject = New MessageObject
    '  Dim i As Integer
    '  If TypeOf rObjUser Is ACMS Then
    '    Dim objRequestedUser As ACMS = rObjUser
    '    'Effective Date from temp table
    '    blnChange = rObjUser.Changed_EffectiveDate
    '    'Actual Table
    '    If Not blnChange Then
    '      Dim objExistingUser As ACMS = ACMSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '      If objExistingUser.User_ID <> "" Then
    '        If objExistingUser.Deleted <> objRequestedUser.Deleted Or _
    '           objExistingUser.User_Name <> objRequestedUser.User_Name Or _
    '           objExistingUser.Email <> objRequestedUser.Email Or _
    '           objExistingUser.Department <> objRequestedUser.Department Or _
    '           objExistingUser.User_Group_ID <> rObjAppUser.Roles(0).Role_Code Or _
    '           String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '          blnChange = blnChange And True
    '        End If
    '      End If
    '    End If
    '  ElseIf TypeOf rObjUser Is CFS Then
    '    Dim objRequestedUser As CFS = rObjUser
    '    'Actual Table
    '    Dim objExistingUser As CFS = CFSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If objExistingUser.Status_User <> objRequestedUser.Status_User Or _
    '         objExistingUser.User_Name <> objRequestedUser.User_Name Or _
    '         objExistingUser.Email <> objRequestedUser.Email Then
    '        blnChange = True
    '      End If
    '      Dim objExistingUserGroup As List(Of CFS) = CFSManager.GetUserRoles(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '      If objExistingUserGroup.Count <> rObjAppUser.Roles.Count Then
    '        blnChange = True
    '      Else
    '        For i = 0 To rObjAppUser.Roles.Count - 1
    '          Dim found = (From obj In objExistingUserGroup Where obj.User_Role_Id = rObjAppUser.Roles(i).Role_Code Select obj.User_Role_Id).Any
    '          If Not found Then
    '            blnChange = True
    '            Exit For
    '          End If
    '        Next
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is CMS Then
    '    Dim objRequestedUser As CMS = rObjUser
    '    'Actual Table
    '    Dim objExistingUser As CMS = CMSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      CompareChangesBaseUser = False
    '      If objExistingUser.Deleted <> objRequestedUser.Deleted Or _
    '          objExistingUser.User_Name <> objRequestedUser.User_Name Or _
    '          objExistingUser.Email <> objRequestedUser.Email Or _
    '          objExistingUser.Department <> objRequestedUser.Department Or _
    '          objExistingUser.User_Group_ID <> rObjAppUser.Roles(0).Role_Code Then
    '        blnChange = True
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is EPS Then
    '    Dim objRequestedUser As EPS = rObjUser
    '    'Actual table
    '    Dim objExistingUser As EPS = EPSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If objExistingUser.Status <> objRequestedUser.Status Or _
    '          objExistingUser.User_Name <> objRequestedUser.User_Name Or _
    '          objExistingUser.Email <> objRequestedUser.Email Then
    '        blnChange = True
    '      End If
    '      'Roles
    '      Dim objExistingUserGroup As List(Of EPS.UserGroup) = objExistingUser.UserGroupList
    '      If objExistingUserGroup.Count <> rObjAppUser.Roles.Count Then
    '        blnChange = True
    '      Else
    '        For i = 0 To rObjAppUser.Roles.Count - 1
    '          Dim found = (From obj In objExistingUserGroup Where obj.Code = rObjAppUser.Roles(i).Role_Code Select obj.Code).Any
    '          If Not found Then
    '            blnChange = True
    '            Exit For
    '          End If
    '        Next
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is External Then
    '    Dim objRequestedUser As External = rObjUser
    '    Dim objExistingUser As External = ExternalManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If String.Compare(objExistingUser.Status_User, objRequestedUser.Status, True) <> 0 Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      'Roles
    '      Dim lstExistingUserGroup As List(Of External) = ExternalManager.GetUserRoles(rObjUser.System_Code, rObjUser.User_ID, "", objMessage, "")
    '      If lstExistingUserGroup.Count <> rObjAppUser.Roles.Count Then
    '        blnChange = True
    '      Else
    '        For i = 0 To rObjAppUser.Roles.Count - 1
    '          Dim found = (From obj In lstExistingUserGroup Where obj.UserRole_Code = rObjAppUser.Roles(i).Role_Code Select obj.UserRole_Code).Any
    '          If Not found Then
    '            blnChange = True
    '            Exit For
    '          End If
    '        Next
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is FPS Then
    '    Dim objRequestedUser As FPS = rObjUser
    '    Dim objExistingUser As FPS = FPSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      'fields
    '      If String.Compare(objExistingUser.Status_User, objRequestedUser.Status, True) <> 0 Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      'Roles
    '      If objExistingUser.Vessel <> objRequestedUser.Vessel Or objExistingUser.Shipment_Supplier <> objRequestedUser.Shipment_Supplier Or _
    '        objExistingUser.Shipment_Import_Export <> objRequestedUser.Shipment_Import_Export Or objExistingUser.Provisional_Invoice <> objRequestedUser.Provisional_Invoice Or _
    '        objExistingUser.Final_Invoice <> objRequestedUser.Final_Invoice Or objExistingUser.TR_Details <> objRequestedUser.TR_Details Or _
    '        objExistingUser.TR_Redemption <> objRequestedUser.TR_Redemption Or objExistingUser.Export_Settlement <> objRequestedUser.Export_Settlement Or _
    '        objExistingUser.Broker_Settlement <> objRequestedUser.Broker_Settlement Or objExistingUser.Reverse_TR <> objRequestedUser.Reverse_TR Or _
    '        objExistingUser.User_Account <> objRequestedUser.User_Account Or objExistingUser.Shipment_Schedule <> objRequestedUser.Shipment_Schedule Or _
    '        objExistingUser.Shipment_Schedule_3_Columns <> objRequestedUser.Shipment_Schedule_3_Columns Or objExistingUser.Outstanding_Receivable_Report <> objRequestedUser.Outstanding_Receivable_Report Or _
    '        objExistingUser.Outstanding_Payable_Report <> objRequestedUser.Outstanding_Payable_Report Or objExistingUser.ICOF_Position_Report <> objRequestedUser.ICOF_Position_Report Or _
    '        objExistingUser.Loan_Position_Report <> objRequestedUser.Loan_Position_Report Or objExistingUser.Monthly_Shipment_PL <> objRequestedUser.Monthly_Shipment_PL Or _
    '        objExistingUser.Daily_Transaction_Report <> objRequestedUser.Daily_Transaction_Report Or objExistingUser.Purchases_Report <> objRequestedUser.Purchases_Report Or _
    '        objExistingUser.Monthly_Export_Report <> objRequestedUser.Monthly_Export_Report Or objExistingUser.LC_Nego_Bank_Report <> objRequestedUser.LC_Nego_Bank_Report Or _
    '        objExistingUser.External <> objRequestedUser.External Or objExistingUser.Claim_Bill_Edit <> objRequestedUser.Claim_Bill_Edit Or _
    '        objExistingUser.Claim_Bill_Verify <> objRequestedUser.Claim_Bill_Verify Or objExistingUser.Budgeted_Freight_Report <> objRequestedUser.Budgeted_Freight_Report Or _
    '        objExistingUser.Insurance_Report <> objRequestedUser.Insurance_Report Or objExistingUser.Short_Weight_Claim_Report <> objRequestedUser.Short_Weight_Claim_Report Then
    '        blnChange = True
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is HDP Then
    '    Dim objRequestedUser As HDP = rObjUser
    '    If Not objRequestedUser.Is_Technician Then
    '      'User
    '      Dim objExistingUser As HDP = HDPManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '      If objExistingUser IsNot Nothing Then
    '        blnChange = False
    '        If objExistingUser.Status_User <> objRequestedUser.Status_User Or _
    '           String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '           String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '           String.Compare(objExistingUser.Requester_Desc, objRequestedUser.Requester_Desc, True) <> 0 Or _
    '           String.Compare(objExistingUser.Contact_No, objRequestedUser.Contact_No, True) <> 0 Or _
    '           String.Compare(objExistingUser.Mobile_No, objRequestedUser.Mobile_No, True) <> 0 Or _
    '           objExistingUser.Department_ID <> objRequestedUser.Department_ID Or _
    '           String.Compare(objExistingUser.Job_Title, objRequestedUser.Job_Title, True) <> 0 Or _
    '           objExistingUser.Location_ID <> objRequestedUser.Location_ID Or _
    '           String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '          blnChange = True
    '        End If
    '        'No Roles
    '        'Effective Date
    '        If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '      End If
    '    Else
    '      'Admin
    '      Dim objExistingUser As HDP = HDPManager.GetTechnician(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '      If objExistingUser IsNot Nothing Then
    '        blnChange = False
    '        If objExistingUser.Status_User <> objRequestedUser.Status_User Or _
    '           String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '           String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '           String.Compare(objExistingUser.Contact_No, objRequestedUser.Contact_No, True) <> 0 Or _
    '           String.Compare(objExistingUser.Mobile_No, objRequestedUser.Mobile_No, True) <> 0 Or _
    '           objExistingUser.Department_ID <> objRequestedUser.Department_ID Or _
    '           String.Compare(objExistingUser.Job_Title, objRequestedUser.Job_Title, True) <> 0 Or _
    '           objExistingUser.Location_ID <> objRequestedUser.Location_ID Or _
    '           String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '          blnChange = True
    '        End If
    '        'Roles
    '        Dim lstExistingUserGroup As List(Of HDP) = HDPManager.GetTechnicianRoles(rObjUser.System_Code, "", rObjUser.User_ID, objMessage, "")
    '        If lstExistingUserGroup.Count <> rObjAppUser.Roles.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To rObjAppUser.Roles.Count - 1
    '            Dim found = (From obj In lstExistingUserGroup Where obj.Role_ID = rObjAppUser.Roles(i).Role_Code Select obj.Role_ID).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '        'Effective Date
    '        If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '      End If
    '    End If

    '  ElseIf TypeOf rObjUser Is ICP Then
    '    Dim objRequestedUser As ICP = rObjUser
    '    Dim objExistingUser As ICP = ICPManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If objExistingUser.Inactive <> objRequestedUser.Inactive Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Or _
    '        objExistingUser.Limited <> objRequestedUser.Limited Or _
    '        objExistingUser.Import_Update <> objRequestedUser.Import_Update Or _
    '        objExistingUser.Report <> objRequestedUser.Report Or _
    '        objExistingUser.Claim_Survey_By <> objRequestedUser.Claim_Survey_By Or _
    '        objExistingUser.Sellers <> objRequestedUser.Sellers Or _
    '        objExistingUser.Reverse_Printing <> objRequestedUser.Reverse_Printing Or _
    '        objExistingUser.System_Setup <> objRequestedUser.System_Setup Or _
    '        objExistingUser.Batch_Printing <> objRequestedUser.Batch_Printing Or _
    '        objExistingUser.Brokers <> objRequestedUser.Brokers Or _
    '        objExistingUser.Insurance_Clauses <> objRequestedUser.Insurance_Clauses Then
    '        blnChange = True
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is ICTS Then
    '    Dim objRequestedUser As ICTS = rObjUser
    '    Dim objExistingUser As ICTS = ICTSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If String.Compare(objExistingUser.Status, objRequestedUser.Status) <> 0 Or _
    '        String.Compare(objExistingUser.UserType_Code, objRequestedUser.UserType_Code) <> 0 Or _
    '        String.Compare(objExistingUser.Description, objRequestedUser.Description) <> 0 Or _
    '        String.Compare(objExistingUser.Phone_No, objRequestedUser.Phone_No) <> 0 Or _
    '        String.Compare(objExistingUser.Mobile, objRequestedUser.Mobile) <> 0 Or _
    '        String.Compare(objExistingUser.UserType_Code, objRequestedUser.UserType_Code) <> 0 Then
    '        blnChange = True
    '      End If
    '      If Not blnChange Then
    '        'User Group
    '        If objExistingUser.UserGroupList.Count <> objRequestedUser.UserGroupList.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To objRequestedUser.UserGroupList.Count - 1
    '            Dim found = (From obj In objExistingUser.UserGroupList Where obj.Code = objRequestedUser.UserGroupList(i).Code Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      If Not blnChange Then
    '        'User Department
    '        If objExistingUser.DepartmentList.Count <> objRequestedUser.DepartmentList.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To objRequestedUser.DepartmentList.Count - 1
    '            Dim found = (From obj In objExistingUser.DepartmentList Where obj.Department_Code = objRequestedUser.DepartmentList(i).Department_Code Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      If Not blnChange Then
    '        'User Department Group
    '        If objExistingUser.DepartmentGroupList.Count <> objRequestedUser.DepartmentGroupList.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To objRequestedUser.DepartmentGroupList.Count - 1
    '            Dim found = (From obj In objExistingUser.DepartmentGroupList Where obj.Code = objRequestedUser.DepartmentGroupList(i).Code Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      If Not blnChange Then
    '        If objRequestedUser.UserType_Code = "REP" Or objRequestedUser.UserType_Code = "SPV" Then
    '          'check insured entity if reporter,supervisor
    '          If objExistingUser.InsuredEntityList.Count <> objRequestedUser.InsuredEntityList.Count Then
    '            blnChange = True
    '          Else
    '            For i = 0 To objRequestedUser.InsuredEntityList.Count - 1
    '              Dim found = (From obj In objExistingUser.InsuredEntityList Where obj.Code = objRequestedUser.InsuredEntityList(i).Code Select obj.Code).Any
    '              If Not found Then
    '                blnChange = True
    '                Exit For
    '              End If
    '            Next
    '          End If
    '        Else
    '          'check class of insurance if handler,claim manager, hod, claim head
    '          If objExistingUser.ClassOfInsuranceList.Count <> objRequestedUser.ClassOfInsuranceList.Count Then
    '            blnChange = True
    '          Else
    '            For i = 0 To objRequestedUser.ClassOfInsuranceList.Count - 1
    '              Dim found = (From obj In objExistingUser.ClassOfInsuranceList Where obj.Code = objRequestedUser.ClassOfInsuranceList(i).Code Select obj.Code).Any
    '              If Not found Then
    '                blnChange = True
    '                Exit For
    '              End If
    '            Next
    '          End If
    '        End If
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is IFUND Then
    '    Dim objRequestedUser As IFUND = rObjUser
    '    Dim objExistingUser As IFUND = IFUNDManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If String.Compare(objExistingUser.Status_User, objRequestedUser.Status_User, True) <> 0 Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        objExistingUser.User_Role <> objRequestedUser.User_Role Or _
    '        objExistingUser.Admin_Check <> objRequestedUser.Admin_Check Or _
    '        objExistingUser.Limited_Admin <> objRequestedUser.Limited_Admin Or _
    '        objExistingUser.FD_Check <> objRequestedUser.FD_Check Or _
    '        objExistingUser.Contract_Check <> objRequestedUser.Contract_Check Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      If Not blnChange Then
    '        'Company Setting
    '        Dim lstExistingCompany As List(Of IFUND) = IFUNDManager.GetGroupLinkCompUsers(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '        If lstExistingCompany.Count <> objRequestedUser.IFundCompanyList.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To objRequestedUser.IFundCompanyList.Count - 1
    '            Dim found = (From obj In lstExistingCompany Where obj.Group_ID = objRequestedUser.IFundCompanyList(i) Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is RCS Then
    '    Dim objRequestedUser As RCS = rObjUser
    '    Dim objExistingUser As RCS = RCSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If objExistingUser.Status_User <> objRequestedUser.Status_User Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Full_Name, objRequestedUser.Full_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Employee_ID, objRequestedUser.Employee_ID, True) <> 0 Or _
    '        objExistingUser.Role_ID <> objRequestedUser.Role_ID Or _
    '        objExistingUser.Department_ID <> objRequestedUser.Department_ID Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is RMI Then
    '    Dim objRequestedUser As RMI = rObjUser
    '    Dim objExistingUser As RMI = RMIManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If String.Compare(objExistingUser.Status_User, objRequestedUser.Status_User, True) <> 0 Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Department, objRequestedUser.Department, True) <> 0 Or _
    '        objExistingUser.Claim_Bill_Edit <> objRequestedUser.Claim_Bill_Edit Or _
    '        objExistingUser.Claim_Bill_Verify <> objRequestedUser.Claim_Bill_Verify Or _
    '        objExistingUser.User_Account <> objRequestedUser.User_Account Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is Standard2 Then
    '    Dim objRequestedUser As Standard2 = rObjUser
    '    Dim objExistingUser As Standard2 = Standard2Manager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If String.Compare(objExistingUser.Status, objRequestedUser.Status, True) <> 0 Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email_Authentication, objRequestedUser.Email_Authentication, True) <> 0 Or _
    '        String.Compare(objExistingUser.Phone_No, objRequestedUser.Phone_No, True) <> 0 Or _
    '        String.Compare(objExistingUser.Mobile_No, objRequestedUser.Mobile_No, True) <> 0 Or _
    '        String.Compare(objExistingUser.Department_Code, objRequestedUser.Department_Code, True) <> 0 Or _
    '        String.Compare(objExistingUser.Job_Title, objRequestedUser.Job_Title, True) <> 0 Or _
    '        String.Compare(objExistingUser.Culture_Code, objRequestedUser.Culture_Code, True) <> 0 Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      If Not blnChange Then
    '        'Roles
    '        If objExistingUser.UserGroupList.Count <> rObjAppUser.Roles.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To rObjAppUser.Roles.Count - 1
    '            Dim found = (From obj In objExistingUser.UserGroupList Where obj.Code = rObjAppUser.Roles(i).Role_Code Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is StandardUser Then
    '    Dim objRequestedUser As StandardUser = rObjUser
    '    Dim objExistingUser As StandardUser = StandardUserManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If String.Compare(objExistingUser.Status, objRequestedUser.Status, True) <> 0 Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      If Not blnChange Then
    '        'Roles
    '        Dim lstExistingUserGroup As List(Of StandardUser) = StandardUserManager.GetUserGroups(rObjUser.System_Code, "", rObjUser.User_ID, objMessage, "")
    '        If lstExistingUserGroup.Count <> rObjAppUser.Roles.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To rObjAppUser.Roles.Count - 1
    '            Dim found = (From obj In lstExistingUserGroup Where obj.UserGroup_ID = rObjAppUser.Roles(i).Role_Code Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If

    '  ElseIf TypeOf rObjUser Is UM Then
    '    Dim objRequestedUser As UM = rObjUser
    '    Dim objExistingUser As UM = UMManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
    '    If objExistingUser IsNot Nothing Then
    '      blnChange = False
    '      If objExistingUser.Status <> objRequestedUser.Status Or _
    '        String.Compare(objExistingUser.User_Name, objRequestedUser.User_Name, True) <> 0 Or _
    '        String.Compare(objExistingUser.Email, objRequestedUser.Email, True) <> 0 Or _
    '        String.Compare(objExistingUser.Remark, objRequestedUser.Remark, True) <> 0 Then
    '        blnChange = True
    '      End If
    '      If Not blnChange Then
    '        'Roles
    '        If objExistingUser.UserAccessList.Count <> rObjAppUser.Roles.Count Then
    '          blnChange = True
    '        Else
    '          For i = 0 To rObjAppUser.Roles.Count - 1
    '            Dim found = (From obj In objExistingUser.UserAccessList Where obj.SubDivCode = rObjAppUser.Roles(i).Role_Code Select obj).Any
    '            If Not found Then
    '              blnChange = True
    '              Exit For
    '            End If
    '          Next
    '        End If
    '      End If
    '      'Effective Date
    '      If Not blnChange Then blnChange = CheckChangeEffectiveDate(objRequestedUser)
    '    End If
    '  End If

    '  Return blnChange

    'End Function

    Public Shared Function DeleteApplicationUser(ByVal rObjUser As BaseUser) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()
        Try
            If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable() Then Return objMessage

            Dim obAppUser As External = New External()
            obAppUser.Company_Code = GeneralManager.GetCurrentCompanyCode()
            obAppUser.System_Code = rObjUser.System_Code
            obAppUser.User_ID = rObjUser.User_Login_ID

            BaseUserDB.DeleteApplicationUser(obAppUser, objMessage)
        Catch ex As Exception

        End Try

        Return objMessage
    End Function


#End Region

#Region "Private Functions"

    Private Shared Function CheckChangeEffectiveDate(ByVal objRequested As BaseUser) As Boolean
        Dim dtRequestedEffectiveDate As Date = DateTime.Parse(objRequested.Effective_Date & " " & objRequested.Effective_Time)
        Dim dtExistingEffectiveDate As Date
        Dim objMessage As MessageObject = Nothing

        If TypeOf objRequested Is ACMS Then
            Dim objTempUser As ACMS = ACMSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser.User_ID <> "" Then
                'existing user with effective date
                dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
            Else
                'new user
                Return True
            End If
        ElseIf TypeOf objRequested Is CFS Then
            Dim objTempUser As CFS = CFSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is CMS Then
            Dim objTempUser As CMS = CMSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is EPS Then
            Dim objTempUser As EPS = EPSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is External Then
            Dim objTempUser As External = ExternalManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is FPS Then
            Dim objTempUser As FPS = FPSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is HDP Then
            Dim objHDP As HDP = objRequested
            If objHDP IsNot Nothing Then
                If objHDP.Is_Technician Then
                    Dim objTempUser As HDP = HDPManager.GetTechnician(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
                    dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
                Else
                    Dim objTempUser As HDP = HDPManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
                    dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
                End If
            End If
        ElseIf TypeOf objRequested Is ICP Then
            Dim objTempUser As ICP = ICPManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is ICTS Then
            Dim objTempUser As ICTS = ICTSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is IFUND Then
            Dim objTempUser As IFUND = IFUNDManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is RCS Then
            Dim objTempUser As RCS = RCSManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is RMI Then
            Dim objTempUser As RMI = RMIManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is Standard2 Then
            Dim objTempUser As Standard2 = Standard2Manager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is StandardUser Then
            Dim objTempUser As StandardUser = StandardUserManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        ElseIf TypeOf objRequested Is UM Then
            Dim objTempUser As UM = UMManager.GetUser(objRequested.System_Code, GeneralManager.GetTemporaryTable, objRequested.User_ID, objMessage)
            If objTempUser IsNot Nothing Then dtExistingEffectiveDate = DateTime.Parse(objTempUser.Effective_Date & " " & objTempUser.Effective_Time)
        End If

        If DateTime.Compare(dtExistingEffectiveDate, dtRequestedEffectiveDate) <> 0 Then
            Return True
        Else
            Return False
        End If

    End Function

#End Region
End Class
