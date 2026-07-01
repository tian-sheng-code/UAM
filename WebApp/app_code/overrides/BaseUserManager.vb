Imports Microsoft.VisualBasic
Imports System.Reflection
Imports System.ComponentModel
Imports System.Collections.Generic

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
    ElseIf type.ToString().EndsWith("RCSManager") Or type.ToString().EndsWith("StandardUserManager") Then 'will call from employee import
      method = type.GetMethod("GetUser")
      ret = method.Invoke(Me, New Object() {System_Code, rStrSourceTableType, rStrUserID, rObjMessage, strConnString})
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
    ElseIf rObjSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
      objMgr = New Standard2Manager()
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
    objAppUser.User_ID = rObjUser.User_Login_ID
    If String.IsNullOrEmpty(objAppUser.User_ID) Then objAppUser.User_ID = rObjUser.Employee_ID
    If String.IsNullOrEmpty(objAppUser.User_ID) Then objAppUser.User_ID = rObjUser.User_ID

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

    If TypeOf rObjUser Is ACMS Then
      Dim objACMS As ACMS = CType(rObjUser, ACMS)
      AddRole(objAppUser, objACMS.User_Group_ID, objACMS.User_Group_Name)

    ElseIf TypeOf rObjUser Is CFS Then
      Dim objCFS As CFS = CType(rObjUser, CFS)
      'get roles from temp table
      Dim lstCFSRole As List(Of CFS) = CFSManager.GetUserRoles(strSystemCode, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objCFS.User_ID, objMessage)
      For Each objCFSRole As CFS In lstCFSRole
        AddRole(objAppUser, objCFSRole.User_Role_Id, objCFSRole.User_Role_Name)
      Next

    ElseIf TypeOf rObjUser Is CMS Then
      Dim objCMS As CMS = CType(rObjUser, CMS)
      AddRole(objAppUser, objCMS.User_Group_ID, objCMS.User_Group_Name)

    ElseIf TypeOf rObjUser Is FPS Then
      Dim objFPS As FPS = CType(rObjUser, FPS)
      Dim lstFields() As String = "Vessel,Shipment_Import_Export,Provisional_Invoice,Final_Invoice,TR_Details,TR_Redemption,Export_Settlement,Broker_Settlement,Reverse_TR,Bank_Master,Gold_Hill,User_Account,Shipment_Schedule,Shipment_Schedule_3_Columns,Outstanding_Receivable_Report,Outstanding_Payable_Report,ICOF_Position_Report,Loan_Position_Report,Monthly_Shipment_PL,Daily_Transaction_Report,Purchases_Report,Monthly_Export_Report,LC_Nego_Bank_Report,External,Claim_Bill_Edit,Claim_Bill_Verify,Budgeted_Freight_Report,Insurance_Report,Short_Weight_Claim_Report,Import_Supplier,SIKOF_Receipt,Master_Data".Split(",")
      Dim objType As Type = objFPS.GetType()

      For Each strField As String In lstFields
        Dim intValue As Integer = CType(objType.GetProperty(strField).GetValue(objFPS, Nothing), Integer)
        If intValue = 3 Then Continue For 'noaccess
        Dim strRole As String = IIf(intValue = 1, "Modify ", "View ") & strField
        AddRole(objAppUser, strRole, strRole.Replace("_", " "))
      Next

    ElseIf TypeOf rObjUser Is External Then
      Dim lstRole As List(Of External) = ExternalManager.GetUserRoles(strSystemCode, rObjUser.User_ID, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objMessage, "")
      For Each objRole As External In lstRole
        AddRole(objAppUser, objRole.UserRole_Code, objRole.UserRole_Desc)
      Next

    ElseIf TypeOf rObjUser Is HDP Then
      Dim objHDP As HDP = CType(rObjUser, HDP)
      If objHDP.Is_Technician Then
        'AddRole(objAppUser, "Technician", "Technician")
        Dim lstHDPRole As List(Of HDP) = HDPManager.GetTechnicianRoles(strSystemCode, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objHDP.User_ID, objMessage, "")
        For Each objHDPRole As HDP In lstHDPRole
          AddRole(objAppUser, objHDPRole.Role_ID, objHDPRole.Role_Desc)
        Next
      Else
        AddRole(objAppUser, "User", "User")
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

    ElseIf TypeOf rObjUser Is StandardUser Then 'including ICTS
      Dim objStandard As StandardUser = CType(rObjUser, StandardUser)
      Dim lstStandardRole As List(Of StandardUser) = StandardUserManager.GetUserGroups(strSystemCode, IIf(rObjUser.Data = "1", "", GeneralManager.GetTemporaryTable), objStandard.User_ID, objMessage, "")
      For Each objStandardRole In lstStandardRole
        AddRole(objAppUser, objStandardRole.Group_Code, objStandardRole.Group_Desc, objStandardRole.Active_From, objStandardRole.Active_Until)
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
      'only save when not temp
      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then Return objMessage

      Dim objAppUser As External = GetApplicationUser(rObjUser)
      If String.IsNullOrEmpty(objAppUser.Action) Then objAppUser.Action = "INSERT"
      BaseUserDB.InsertUpdateApplicationUser(objAppUser, objMessage)
    Catch ex As Exception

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

End Class
