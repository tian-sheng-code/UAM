Imports System.Net
Imports System.Web.Http
Imports System.Net.Http
Imports WebApiOauth2.Filters
Imports Newtonsoft.Json
Imports System.Net.Mail
Imports System.Reflection
Imports Newtonsoft.Json.Linq
Imports System.IO
Imports System.Globalization

<BasicAuthentication>
Public Class EmployeeController
    Inherits ApiController

    Private response As Response = New Response

    Public Class Response_SyncE1User
        Public Property Success As Boolean
        Public Property Code As String
        Public Property Message As String
        Public Property DTO As List(Of EmployeeProjectAccessInfoDTO)

    End Class

    <HttpPost>
    <ActionName("HROneEmployeeAPI")>
    Public Function HROneEmployeeAPI(e As HROneRetrievalModel) As HttpResponseMessage
        Dim response As HttpResponseMessage = genHttpResponse(True, "0", "Success")
        Dim objMessage As New MessageObject()

        If Not GeneralManager.CheckSQLTableExists("Employee_Interface_Log", objMessage) Then
            objMessage.MsgCode = $"Exception: table Employee_Interface_Log not being created"
        Else
            Try
                Select Case True
                    Case Not String.IsNullOrEmpty(e.Employee_ID)
                        objMessage = HROne_API(e.Employee_ID)

                    Case Not String.IsNullOrEmpty(e.dt_ExtractFrom) AndAlso Not String.IsNullOrEmpty(e.dt_ExtractTo)
                        objMessage = HROne_API("", e.dt_ExtractFrom, e.dt_ExtractTo)

                    Case e.reProcess
                        objMessage = EmployeeInterface_Process() ' Fetch all P-status records from fetch log

                    Case e.byLastRun
                        objMessage = HROne_API("")
                End Select

            Catch ex As Exception
                objMessage.MsgCode = $"Exception: {ex.Message}"
            End Try
        End If


        If Not String.IsNullOrEmpty(objMessage.MsgCode) Then
            response = genHttpResponse(False, "-1", objMessage.MsgCode)
            GeneralManager.Log($"HROneEmployeeAPI Failed. Err: {response}")
        Else
            GeneralManager.Log($"HROneEmployeeAPI Done.")
        End If

        Return response
    End Function



    <HttpPost>
    <ActionName("Onboarding")>
    Public Function Onboarding(e As OnboardingEmployeeModel) As HttpResponseMessage

        Dim rtn As HttpResponseMessage = Nothing
        Dim objMessage As MessageObject = New MessageObject

        Try
            If ModelState.IsValid Then

                InsertUpdateEmployee_API(e, objMessage)

                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                    rtn = genHttpResponse(False, "2", objMessage.MsgCode)
                End If

            Else
                rtn = genHttpResponse(False, "1", get_modelStateEntry_Err())
            End If

        Catch ex As Exception
            rtn = genHttpResponse(False, "-1", ex.ToString())
        End Try

        If (rtn Is Nothing) Then
            rtn = genHttpResponse(True, "0", "Success")
        End If

        Try
            EmployeeDB.InsertEmployeeImport_Log(e.Employee_ID, Newtonsoft.Json.JsonConvert.SerializeObject(e), response.Message, IIf(response.Success, "S", "F"), DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), GeneralManager.GetConnectionString, Nothing)
        Catch ex As Exception

        End Try

        Return rtn


    End Function

    <HttpPost>
    <ActionName("Update")>
    Public Function Update(e As OnboardingEmployeeModel) As HttpResponseMessage

        Dim rtn As HttpResponseMessage = Nothing
        Dim objMessage As MessageObject = New MessageObject

        Try
            If ModelState.IsValid Then

                InsertUpdateEmployee_API(e, objMessage)

                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                    rtn = genHttpResponse(False, "2", objMessage.MsgCode)
                End If

            Else
                rtn = genHttpResponse(False, "1", get_modelStateEntry_Err())
            End If

        Catch ex As Exception
            rtn = genHttpResponse(False, "-1", ex.ToString())
        End Try

        If (rtn Is Nothing) Then
            rtn = genHttpResponse(True, "0", "Success")
        End If

        Try
            EmployeeDB.InsertEmployeeImport_Log(e.Employee_ID, Newtonsoft.Json.JsonConvert.SerializeObject(e), response.Message, IIf(response.Success, "S", "F"), DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), GeneralManager.GetConnectionString, Nothing)
        Catch ex As Exception

        End Try

        Return rtn

    End Function

    <HttpPost>
    <ActionName("ExitClearance")>
    Public Function ExitClearance(e As ExitClearanceEmployeeModel) As HttpResponseMessage

        Dim rtn As HttpResponseMessage = Nothing
        Dim objMessage As MessageObject = New MessageObject

        Try
            If ModelState.IsValid Then

                ExitClearance_API(e, objMessage)

                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                    rtn = genHttpResponse(False, "2", objMessage.MsgCode)
                End If

            Else
                rtn = genHttpResponse(False, "1", get_modelStateEntry_Err())
            End If

        Catch ex As Exception
            rtn = genHttpResponse(False, "-1", ex.ToString())
        End Try

        If (rtn Is Nothing) Then
            rtn = genHttpResponse(True, "0", "Success")
        End If

        Try
            EmployeeDB.InsertEmployeeImport_Log(e.Employee_ID, Newtonsoft.Json.JsonConvert.SerializeObject(e), response.Message, IIf(response.Success, "S", "F"), DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), GeneralManager.GetConnectionString, Nothing)
        Catch ex As Exception

        End Try

        Return rtn

    End Function

    <HttpPost>
    <ActionName("ImportEmployee")>
    Public Function ImportEmployee(imp_e As Employee_Import) As HttpResponseMessage

        Dim rtn As HttpResponseMessage = Nothing

        Dim err As String = ""
        Dim objMessage As MessageObject = New MessageObject
        If (imp_e.Emp_Id Is Nothing) Then
            rtn = genHttpResponse(False, "1", "Emp ID empty")
            Return rtn
        End If
        Dim e = EmployeeManager.GetEmployee(imp_e.Emp_Id, imp_e.Conn, objMessage)
        e.TransferHistory = Nothing
        e.EmployeeBankList = Nothing

        Try
            Dim objExistingEmployee = EmployeeManager.GetEmployee(e.Employee_ID, objMessage)

            If (objExistingEmployee Is Nothing) Then
                e.Action = "INSERT"
            Else
                e.Action = "UPDATE"
            End If


            If (GeneralManager.GetUAMSiteName = "UAM IT") Then
                Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup("HODIT", objMessage, "", GeneralManager.GetStatusActive)
                For i = 0 To lstUser.Count - 1
                    e.HOD_ID = lstUser(i).User_ID
                    Exit For
                Next

                lstUser = UserManager.GetUsersByUserGroup("MGRIT", objMessage, "", GeneralManager.GetStatusActive)
                For i = 0 To lstUser.Count - 1
                    e.ReportingTo_ID = lstUser(i).User_ID
                    Exit For
                Next

            End If

            Dim lsobjOrgStruct As List(Of OrgStruct) = OrgStructDB.GetOrgStructs(GeneralManager.GetCurrentCompanyCode, Nothing, Nothing, GeneralManager.GetStatusActive, objMessage, Nothing)
            Dim objOrgStruct As OrgStruct = lsobjOrgStruct.Where(Function(a) a.Short_Name.ToUpper().Trim() = e.OrgStruct_Short_Name.ToUpper().Trim() Or a.OrgStruct_Desc.ToUpper().Trim() = e.OrgStruct_Description.ToUpper().Trim()).FirstOrDefault()

            If objOrgStruct IsNot Nothing Then
                e.OrgStruct_Code = objOrgStruct.OrgStruct_Code

                Dim dept = OrgStructManager.GetDeptList(e.OrgStruct_Code)

                If Not dept Is Nothing Then
                    Dim Rows() As Data.DataRow
                    Rows = dept.Tables(0).Select("Code  = '" + e.Department_Code + "'")

                    If (Rows.Count > 0) Then
                        e.Department_Code = Rows(0).Item("Code")
                    Else

                        GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller - ImportEmployee] Dept not found by deptCode - " & e.Department_Code, Newtonsoft.Json.JsonConvert.SerializeObject(e))

                        e.OrgStruct_Code = "OS0003" 'default
                        e.Department_Code = "IT" 'default


                    End If

                Else
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller - ImportEmployee] Dept not found by OrgStruct_Code - " & e.OrgStruct_Code, Newtonsoft.Json.JsonConvert.SerializeObject(e))


                    e.OrgStruct_Code = "OS0003" 'default
                    e.Department_Code = "IT" 'default


                End If

            Else

                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller - ImportEmployee] OrgStruct not found", Newtonsoft.Json.JsonConvert.SerializeObject(e))

                e.OrgStruct_Code = "OS0003" 'default
                e.Department_Code = "IT" 'default

            End If


            Dim ls_o As New List(Of Employee)
            For i As Integer = 0 To e.EmployeeEmailList.Count - 1

                Dim objEmail As New Employee

                objEmail.Company_Code = e.Company_Code
                objEmail.Employee_ID = e.Employee_ID
                objEmail.Primary = IIf(e.EmployeeEmailList(i).Primary, "Y", "N")
                objEmail.Email = e.EmployeeEmailList(i).Email

                ls_o.Add(objEmail)

            Next i

            objMessage = EmployeeDB.InsertUpdateEmployeeEmail(ls_o, e.Employee_ID, objMessage)

            If (String.IsNullOrEmpty(objMessage.MsgCode)) Then

                Call EmployeeDB.InsertUpdateEmployee(e, GeneralManager.GetConnectionString, objMessage)

                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                    rtn = genHttpResponse(False, "2", objMessage.MsgCode)
                End If

            Else
                rtn = genHttpResponse(False, "2", objMessage.MsgCode)
            End If

        Catch ex As Exception
            rtn = genHttpResponse(False, "1", ex.ToString())
        End Try

        If (rtn Is Nothing) Then
            rtn = genHttpResponse(True, "0", "Success")
        End If

        Try
            EmployeeDB.InsertEmployeeImport_Log(e.Employee_ID, Newtonsoft.Json.JsonConvert.SerializeObject(e), response.Message, IIf(response.Success, "S", "F"), DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), GeneralManager.GetConnectionString, Nothing)
        Catch ex As Exception

        End Try

        Return rtn

    End Function

    <HttpPost>
    <ActionName("DeactivateEmployee")>
    Public Function DeactivateEmployee(ByVal rObjEmployee As Employee_Import) As HttpResponseMessage

        Dim err As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim rtn As HttpResponseMessage = Nothing

        Try

            Dim objExistingEmployee = EmployeeManager.GetEmployee(rObjEmployee.Emp_Id, objMessage)

            If (objExistingEmployee IsNot Nothing) Then
                objExistingEmployee.Action = "UPDATE"
                objExistingEmployee.Status = GeneralManager.GetStatusInactive

                Call EmployeeDB.InsertUpdateEmployee(objExistingEmployee, GeneralManager.GetConnectionString, objMessage, "Deactivation of Employee")

                If (String.IsNullOrEmpty(objMessage.MsgCode)) Then

                    SystemAccessManager.DeactivateAccess(objExistingEmployee.Employee_ID, objMessage)

                Else
                    rtn = genHttpResponse(False, "2", objMessage.MsgCode)
                End If

            End If

        Catch ex As Exception
            rtn = genHttpResponse(False, "1", ex.ToString())
        End Try

        If (rtn Is Nothing) Then
            rtn = genHttpResponse(True, "0", "Success")
        End If


        Return rtn

    End Function

    <HttpPost>
    <ActionName("SendEmail")>
    Public Function SendEmail(ByVal email As EmailApi) As HttpResponseMessage

        Dim objMessage As MessageObject = New MessageObject
        Dim objMailMessage As New MailMessage()

        Try
            objMailMessage.From = New MailAddress(email.email_from)

            objMailMessage.DeliveryNotificationOptions = System.Net.Mail.DeliveryNotificationOptions.OnFailure
            objMailMessage.Headers.Add("Disposition-Notification-To", email.email_from)

            Dim lstCheckEmail As List(Of String) = New List(Of String)()

            Dim strRecepient As String = email.email_recipient
            Dim lstEmail As String() = strRecepient.Split(";")
            Dim i As Integer = 0
            For i = 0 To lstEmail.Length - 1
                If lstEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstEmail(i)) Then
                    objMailMessage.To.Add(New MailAddress(lstEmail(i)))
                    lstCheckEmail.Add(lstEmail(i))
                End If
            Next

            If Not String.IsNullOrEmpty(email.email_cc) Then
                Dim strCC As String = email.email_cc
                Dim lstCCEmail As String() = strCC.Split(";")
                For i = 0 To lstCCEmail.Length - 1
                    If lstCCEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstCCEmail(i)) Then
                        objMailMessage.CC.Add(New MailAddress(lstCCEmail(i)))
                        lstCheckEmail.Add(lstCCEmail(i))
                    End If
                Next
            End If

            If Not String.IsNullOrEmpty(email.email_bcc) Then
                Dim strBCC As String = email.email_bcc
                Dim lstBCCEmail As String() = strBCC.Split(";")
                For i = 0 To lstBCCEmail.Length - 1
                    If lstBCCEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstBCCEmail(i)) Then
                        objMailMessage.Bcc.Add(New MailAddress(lstBCCEmail(i)))
                        lstCheckEmail.Add(lstBCCEmail(i))
                    End If
                Next
            End If


            objMailMessage.Subject = email.email_subject
            objMailMessage.Body = email.email_message
            objMailMessage.IsBodyHtml = True
            objMailMessage.Priority = MailPriority.Normal
            If email.email_attachment <> "" Then
                objMailMessage.Attachments.Add(New Attachment(New System.IO.MemoryStream(CType(Convert.FromBase64String(email.email_attachment), Byte())), email.email_filename, email.email_filetype))
            End If

            Dim objSmtpClient As New SmtpClient()
            objSmtpClient.Timeout = 500000 '--default is 100 seconds

            objSmtpClient.Send(objMailMessage)

        Catch ex As TimeoutException

            response.Success = False
            response.Code = "2"
            response.Message = "Sending the email timed out"
            Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response, email})

        Catch ex As Exception
            response.Success = False
            response.Code = "2"
            response.Message = ex.Message
            Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response, email})
        End Try

        response.Success = True
        response.Code = "0"
        response.Message = "Success"
        Return Request.CreateResponse(HttpStatusCode.OK, New Object() {response})

    End Function


    <HttpPost>
    <ActionName("SyncE1User")>
    Public Function SyncE1User(ByVal postdata As List(Of AccessInfoDTO)) As HttpResponseMessage

        Dim response As Response_SyncE1User = New Response_SyncE1User
        Dim str_postdata = JsonConvert.SerializeObject(postdata)
        Dim lsDTO = JsonConvert.DeserializeObject(Of List(Of EmployeeProjectAccessInfoDTO))(str_postdata)


        Dim lsrtn As New List(Of EmployeeProjectAccessInfoDTO)
        Try

            Dim objMessage As MessageObject = New MessageObject
            Dim objSystemAccess As SystemAccess = Nothing

            Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", Nothing, "")
            Dim lstEmpID As List(Of String) = (From x In lstEmployee Select x.Employee_ID).ToList()

            For Each dto As EmployeeProjectAccessInfoDTO In lsDTO

                ''clone
                'Dim lstEPA = JsonConvert.DeserializeObject(Of EmployeeProjectAccessInfoDTO)(JsonConvert.SerializeObject(dto))

                Dim objExternal As New EMS

                If (objSystemAccess Is Nothing) Then
                    objSystemAccess = SystemAccessManager.GetServer("", GeneralManager.GetConnectionString, objMessage, dto.ProjectCode)
                    If (objSystemAccess Is Nothing) Then

                        Continue For

                    End If
                End If

                If (lstEmpID.Contains(dto.StaffId)) Then
                    If Not GeneralManager.IsEmployeeMatchUAMInstance(dto.StaffId) Then

                        dto.Remark = "Employee ID not matched to UAM instance"
                        lsrtn.Add(dto)
                        Continue For
                    End If
                Else

                    dto.Remark = "Employee ID not found"
                    lsrtn.Add(dto)
                    Continue For
                End If



                objExternal.System_Code = objSystemAccess.System_Code
                objExternal.System_Description = objSystemAccess.System_Description
                objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                objExternal.User_ID = dto.StaffId
                objExternal.User_Name = dto.EmployeeName
                'objExternal.Employee_ID = lstEPA.EmployeeId
                objExternal.Employee_ID = dto.StaffId 'use UAM ID format
                objExternal.Email = dto.Email
                objExternal.Source_Table_Type = ""

                If (dto.WFS_StatusCode = EMS.WFS_StatusCode_Active) Then
                    objExternal.Status_User = "A"
                    objExternal.User_Login_ID = dto.StaffId
                Else
                    objExternal.Status_User = "I"
                End If

                If Not (dto.AccessValue Is Nothing) Then
                    If Not String.IsNullOrEmpty(dto.AccessValue.ToString()) Then
                        Dim strAccessValue = JsonConvert.DeserializeObject(Of List(Of AccessValueDTO))(dto.AccessValue.ToString())
                        dto.ListAccessValue = strAccessValue
                    End If
                End If

                objExternal.EmployeeProjectAccessInfoDTO = dto
                objExternal.Created_By = "SyncE1User"
                objExternal.LastUpdated_By = "SyncE1User"

                objMessage = BaseUserManager.InsertUpdateApplicationUser(objExternal)
                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then

                    dto.Remark = objMessage.MsgCode
                    lsrtn.Add(dto)
                End If

            Next

        Catch ex As Exception

            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] SyncE1User Fail", JsonConvert.SerializeObject(lsDTO) + "<BR><BR>" + ex.ToString)

            response.Success = False
            response.Code = "2"
            response.Message = ex.Message
            Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response})
        End Try

        If (lsrtn.Count > 0) Then
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] SyncE1User Partial Fail", JsonConvert.SerializeObject(lsrtn))

            response.Success = False
            response.Code = "2"
            response.Message = "Incomplete request"
            response.DTO = lsrtn
            Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response})
        End If


        response.Success = True
        response.Code = "0"
        response.Message = "Success"
        Return Request.CreateResponse(HttpStatusCode.OK, New Object() {response})


    End Function

    <HttpPost>
    <ActionName("DeactivateUser_NoneUAM")>
    Public Function DeactivateUser_NoneUAM(ByVal ls_rObjUser As List(Of UserDeactivate)) As HttpResponseMessage

        Dim err As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim blnHasError As Boolean = False

        Try

            If (ls_rObjUser Is Nothing) Then

                response.Success = False
                response.Code = "1"
                response.Message = "Submission Info Incomplete"
                Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response})

            Else
                For Each rObjUser As UserDeactivate In ls_rObjUser
                    If (String.IsNullOrEmpty(rObjUser.Emp_ID)) Then

                        response.Success = False
                        response.Code = "1"
                        response.Message = $"Submission Info Incomplete"
                        Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response})
                    End If
                Next

                SystemDeactivateDB.InsertUpdateExternalApp_ExternalUserDeactivation(ls_rObjUser, objMessage)

            End If

            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                response.Success = False
                response.Code = "2"
                response.Message = objMessage.MsgCode
                Return Request.CreateResponse(HttpStatusCode.InternalServerError, New Object() {response})
            End If


        Catch ex As Exception
            response.Success = False
            response.Code = "2"
            response.Message = ex.ToString
            Return Request.CreateResponse(HttpStatusCode.InternalServerError, New Object() {response})
        End Try

        response.Success = True
        response.Code = "0"
        response.Message = "Records created to be processed."
        Return Request.CreateResponse(HttpStatusCode.OK, New Object() {response})

    End Function


    <HttpGet>
    <ActionName("EmployeeCorpCardStatus")>
    Public Function EmployeeCorpCardStatus(ByVal rStrEmpID As String) As HttpResponseMessage

        Dim response As New HttpResponseMessage()
        Dim err As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim blnHasError As Boolean = False
        Dim EmpCorpCardStatus As Boolean = False

        Try

            Dim lstHandover As List(Of HandoverItem) = New List(Of HandoverItem)
            lstHandover = HandoverItemManager.GetHandoverItemDetailsByEmployeeID(rStrEmpID, objMessage, "")
            For Each objHandoverItem In lstHandover
                If objHandoverItem.Item_Code = GeneralManager.GetItemCorporateCard Then
                    If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Then
                        EmpCorpCardStatus = True
                        Exit For
                    End If
                End If
            Next

        Catch ex As Exception
            response = Request.CreateResponse(HttpStatusCode.InternalServerError, New With {.Success = False, .Code = EmpCorpCardStatus, .Message = ex.ToString()})
            Return response
        End Try

        response = Request.CreateResponse(HttpStatusCode.OK, New With {.Success = True, .Code = EmpCorpCardStatus, .Message = ""})
        Return response
    End Function

    <HttpGet>
    <ActionName("GetUAMInstance_ByEmpID")>
    Public Function GetUAMInstance_ByEmpID(ByVal rStrEmpID As String) As HttpResponseMessage

        Dim response As New HttpResponseMessage()
        Dim err As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim blnHasError As Boolean = False
        Dim EmpCorpCardStatus As Boolean = False
        Dim emp_Prefix = ""
        Try

            Dim Regex As New Regex($"^[a-zA-Z]+")
            Dim match = Regex.Match(rStrEmpID)

            If (match.Success) Then

                emp_Prefix = match.Value

                Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances
                Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")
                If lstUAMWebServicesInstances.Count > 0 Then
                    Dim i As Integer = 0

                    Dim dt As New DataTable()

                    dt.Columns.Add("Prefix", GetType(String))
                    dt.Columns.Add("Instance", GetType(String))
                    dt.Columns.Add("ConnStr", GetType(String))
                    dt.Columns.Add("Count", GetType(Integer))

                    For Each strInstance In lstUAMWebServicesInstances
                        Dim strConn = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))
                        If Not String.IsNullOrEmpty(strConn) Then
                            Dim ds = EmployeeDB.GetEmployeePrefixCount(strConn, objMessage)
                            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
                                For Each dsRow As DataRow In ds.Tables(0).Rows
                                    Dim r As DataRow = dt.NewRow()

                                    If ds.Tables(0).Columns.Contains("Prefix") Then
                                        If dsRow("Prefix") IsNot DBNull.Value Then
                                            r("Prefix") = dsRow("Prefix").ToString()
                                        Else
                                            Continue For
                                        End If
                                    Else
                                        Continue For
                                    End If

                                    r("Instance") = strInstance
                                    r("ConnStr") = strConn
                                    Dim totalCount As Integer
                                    If Integer.TryParse(dsRow("Total_Count").ToString(), totalCount) Then
                                        r("Count") = totalCount
                                    Else
                                        r("Count") = 0
                                    End If

                                    dt.Rows.Add(r)
                                Next
                            End If

                        End If
                    Next

                    Dim query = From row In dt.AsEnumerable()
                                Where row.Field(Of String)("Prefix").ToUpper() = emp_Prefix.ToUpper()
                                Select row

                    Dim maxCountRow = query.OrderByDescending(Function(row) row.Field(Of Integer)("Count")).FirstOrDefault()

                    If maxCountRow IsNot Nothing Then
                        response = Request.CreateResponse(HttpStatusCode.OK, New With {.Success = True, .Prefix = maxCountRow("Prefix"), .Instance = maxCountRow("Instance"), .ConnStr = maxCountRow("ConnStr"), .Message = ""})
                        Return response
                    End If
                End If
            End If

        Catch ex As Exception
            response = Request.CreateResponse(HttpStatusCode.InternalServerError, New With {.Success = False, .Prefix = emp_Prefix, .ConnStr = "", .Instance = "", .Message = ex.ToString()})
            Return response
        End Try

        response = Request.CreateResponse(HttpStatusCode.InternalServerError, New With {.Success = False, .Prefix = emp_Prefix, .ConnStr = "", .Instance = "", .Message = "Not Found"})
        Return response
    End Function

    Public Shared Sub InsertUpdateTelephoneNumber(e As OnboardingEmployeeModel, ByRef objMessage As MessageObject)

        Dim objTelephoneNumber As New TelephoneNumber
        objTelephoneNumber.Status = "A"
        objTelephoneNumber.Ext_No = e.Ext_Number
        objTelephoneNumber.DID_No = e.DID_Number
        objTelephoneNumber.LastUpdated_By = "API"
        objTelephoneNumber.Created_By = "API"
        objTelephoneNumber.Company_Code = GeneralManager.GetCurrentCompanyCode

        Dim obj = TelephoneNumberManager.GetTelephoneNumber(e.Ext_Number, objMessage)

        If String.IsNullOrEmpty(obj.Ext_No) Then
            objTelephoneNumber.Action = "INSERT"
        Else
            objTelephoneNumber.Action = "UPDATE"
        End If

        TelephoneNumberDB.InsertUpdateTelephoneNumber(objTelephoneNumber, objMessage)

    End Sub

    Public Shared Function InsertDept(OrgStructCode As String, Description As String, ByRef objMessage As MessageObject) As String

        Dim Dept_Code = OrgStructDB.GetOrgStructDeptCodeNew_Numeric(objMessage)

        Dim objOrgStructDept = New OrgStruct
        objOrgStructDept.Action = "INSERT"
        objOrgStructDept.Company_Code = GeneralManager.GetCurrentCompanyCode
        objOrgStructDept.OrgStruct_Code = OrgStructCode
        objOrgStructDept.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
        objOrgStructDept.Department_Code = Dept_Code
        objOrgStructDept.Department_Desc = Description
        objOrgStructDept.Status = GeneralManager.GetStatusActive

        objMessage = OrgStructManager.InsertUpdateOrgStructDept(objOrgStructDept)
        If (objMessage.MsgCode = "") Then
            Return Dept_Code
        End If

        Return ""

    End Function

    Public Shared Function chkExistOrganization(e As OnboardingEmployeeModel, ByRef objMessage As MessageObject) As OrgStruct

        Dim rObjOrgStruct As OrgStruct = Nothing

        rObjOrgStruct = OrgStructManager.GetOrgStructByDesc(e.Company, GeneralManager.GetConnectionString, objMessage)

        Return rObjOrgStruct
    End Function

    Public Shared Function chkExistOrganizationDept(e As OnboardingEmployeeModel, OrgStructCode As String, ByRef objMessage As MessageObject) As String

        Dim obj = OrgStructManager.GetDeptList(OrgStructCode)
        If Not obj Is Nothing Then
            Dim Rows() As Data.DataRow
            Rows = obj.Tables(0).Select("Description  = '" + e.Department + "'")

            If (Rows.Count > 0) Then
                Return Rows(0).Item("Code")
            Else
                Return InsertDept(OrgStructCode, e.Department, objMessage)
            End If

        Else
            Return InsertDept(OrgStructCode, e.Department, objMessage)
        End If

    End Function

    Public Shared Function getLocationID(e As OnboardingEmployeeModel, defaultLocation As String, ByRef objMessage As MessageObject) As String

        Try

            Dim loc = ""
            If (GeneralManager.GetUAMSiteName = "UAM INDIA") Then
                If (e.Location.Trim().ToUpper().Contains("DELHI")) Then
                    loc = "DELHI"
                ElseIf (e.Location.Trim().ToUpper().Contains("THIRU")) Then
                    loc = "THIRU"
                ElseIf (e.Location.Trim().ToUpper().Contains("NELLO")) Then
                    loc = "NELLO"
                ElseIf (e.Location.Trim().ToUpper().Contains("HYDER")) Then
                    loc = "HYDER"
                Else
                    If Not (String.IsNullOrEmpty(defaultLocation)) Then
                        Return defaultLocation
                    End If
                    loc = "NOTAVAIL"
                End If
            Else
                loc = e.Location
            End If

            Dim obj = EmployeeLocationManager.GetEmployeeLocationList
            For Each l As EmployeeLocation In obj
                If (l.Description.Trim().ToUpper().Contains(loc.Trim().ToUpper())) Then
                    Return l.Location_ID
                End If
            Next

            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] getLocationID", Newtonsoft.Json.JsonConvert.SerializeObject(e) & "|" & "location not found for " + e.Location)
            Return Nothing

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] getLocationID", Newtonsoft.Json.JsonConvert.SerializeObject(e) & "|" & ex.ToString)
            Return Nothing
        End Try

    End Function


    Public Shared Sub InsertUpdateEmployee_API(e As OnboardingEmployeeModel, ByRef objMessage As MessageObject)

        Dim err As String = ""
        Dim orinJson = Newtonsoft.Json.JsonConvert.SerializeObject(e)

        Try

            If (GeneralManager.GetUAMSiteName = "UAM INDIA") Then
                If Not (e.Employee_ID.ToUpper.Contains("TVR")) And Not (e.Employee_ID.ToUpper.Contains("SIKOF")) Then
                    objMessage.MsgCode = "Insert/Update for none India employee is not permitted"
                    Return
                End If
            End If

            Dim rObjEmployee As Employee = New Employee()

            Dim objExistingEmployee = EmployeeManager.GetEmployee(e.Employee_ID, objMessage)
            If objExistingEmployee Is Nothing Then
                objExistingEmployee = New Employee()
                rObjEmployee.Action = "INSERT"
            Else
                rObjEmployee.Action = "UPDATE"

                If (objExistingEmployee.Status = "I") Then
                    'objMessage.MsgCode = "Employee " + objExistingEmployee.Employee_ID + " is Inactive"
                    Return
                End If

                If String.IsNullOrEmpty(objExistingEmployee.OfficialLast_Date) And Not String.IsNullOrEmpty(e.Official_Last_Dt) Then
                    Dim ec As ExitClearanceEmployeeModel = New ExitClearanceEmployeeModel()
                    ec.Employee_ID = e.Employee_ID
                    ec.Official_Last_Dt = e.Official_Last_Dt
                    ec.Physical_Last_Dt = e.Physical_Last_Dt

                    ExitClearance_API(ec, objMessage)
                    Return
                End If

            End If

            If Not (String.IsNullOrEmpty(e.Ext_Number)) Then
                InsertUpdateTelephoneNumber(e, objMessage)

                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] InsertUpdateTelephoneNumber", orinJson & "|" & objMessage.MsgCode)
                    objMessage.MsgCode = "InsertUpdateTelephoneNumber|" & objMessage.MsgCode
                    Return
                End If
            End If

            Dim objOrgStruct As OrgStruct = Nothing

            objOrgStruct = chkExistOrganization(e, objMessage)
            If (objOrgStruct Is Nothing) Then
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] getOrganization", orinJson & "|" & "Company not found in UAM for " + e.Company)
                objMessage.MsgCode = "chkExistOrganization|" & objMessage.MsgCode
                Return

            End If

            Dim OrgStructCode = objOrgStruct.OrgStruct_Code

            Dim OrgStructDeptCode = chkExistOrganizationDept(e, OrgStructCode, objMessage)


            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] InsertUpdateOrganizationDept", orinJson & "|" & objMessage.MsgCode)
                objMessage.MsgCode = "chkExistOrganizationDept|" & objMessage.MsgCode
                Return
            End If

            'Dim lsEmployee_bydept As New List(Of Employee)
            'lsEmployee_bydept = EmployeeManager.GetEmployeesByDepartment(OrgStructCode, OrgStructDeptCode, objMessage, "")

            Dim locationcode = getLocationID(e, objOrgStruct.defaultLocationID, objMessage)

            If (locationcode Is Nothing) Then
                locationcode = objOrgStruct.defaultLocationID
            End If

            If (e.HOD_ID <> e.Employee_ID) Then
                Dim objEmployeeHOD = EmployeeManager.GetEmployee(e.HOD_ID, objMessage)
                If (objEmployeeHOD Is Nothing) Then

                    objMessage.MsgCode = "HOD " + e.HOD_ID + " not found in UAM"
                    'GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] " + objMessage.MsgCode, orinJson)
                    Return

                End If
            End If

            If (e.Supervisor_ID <> e.Employee_ID) Then
                Dim objEmployeeSUP = EmployeeManager.GetEmployee(e.Supervisor_ID, objMessage)
                If (objEmployeeSUP Is Nothing) Then

                    objMessage.MsgCode = "Supervisor " + e.Supervisor_ID + " not found in UAM"
                    'GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] " + objMessage.MsgCode, orinJson)
                    Return

                End If
            End If


            'If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
            '    objMessage.MsgCode = "InsertUpdateLocation|" & objMessage.MsgCode
            '    Return
            'End If

            Dim dt = Date.ParseExact(e.Joined_Dt, GeneralManager.GetAPI_Incoming_Dt_Format, System.Globalization.DateTimeFormatInfo.InvariantInfo)

            rObjEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjEmployee.Employee_ID = e.Employee_ID
            rObjEmployee.Employee_Name = e.Employee_Name
            rObjEmployee.OrgStruct_Code = OrgStructCode
            rObjEmployee.Designation = e.Designation
            rObjEmployee.Ext_Number = If(String.IsNullOrEmpty(e.Ext_Number), "", e.Ext_Number)
            rObjEmployee.DID_Number = If(String.IsNullOrEmpty(e.DID_Number), "", e.DID_Number)
            rObjEmployee.Phone_Number = If(String.IsNullOrEmpty(e.Mobile), "", e.Mobile)
            rObjEmployee.Department_Code = OrgStructDeptCode
            rObjEmployee.HOD_ID = e.HOD_ID
            rObjEmployee.Employee_Group = ""

            If Not (String.IsNullOrEmpty(e.Physical_Last_Dt)) Then
                Dim dt_Physical = Date.ParseExact(e.Physical_Last_Dt, GeneralManager.GetAPI_Incoming_Dt_Format, System.Globalization.DateTimeFormatInfo.InvariantInfo)
                rObjEmployee.PhysicalLast_Date = dt_Physical.ToString("yyyy-MM-dd")
            End If

            If Not (String.IsNullOrEmpty(e.Official_Last_Dt)) Then
                Dim dt_Official = Date.ParseExact(e.Official_Last_Dt, GeneralManager.GetAPI_Incoming_Dt_Format, System.Globalization.DateTimeFormatInfo.InvariantInfo)
                rObjEmployee.OfficialLast_Date = dt_Official.ToString("yyyy-MM-dd")
            End If

            Select Case e.UAM_Access.ToLower().Trim()
                Case "temporary staff"
                    rObjEmployee.PositionType_Code = GeneralManager.GetPositionTemporaryStaff
                Case "normal staff"
                    rObjEmployee.PositionType_Code = "NS"
                Case "supervisor"
                    rObjEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor
                Case "hod"
                    rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD
                Case Else
                    rObjEmployee.PositionType_Code = "NS"
            End Select

            rObjEmployee.AD_Account = e.AD_Account
            rObjEmployee.ReportingTo_ID = e.Supervisor_ID
            rObjEmployee.Location = e.Location
            rObjEmployee.Location_Code = locationcode
            rObjEmployee.Status = "A"
            rObjEmployee.Joined_Date = dt.ToString("yyyy-MM-dd")
            If (e.Email.ToLower() = "it@sioils.com" Or String.IsNullOrEmpty(e.Email)) Then
                rObjEmployee.Required_Email = "N"
            Else
                rObjEmployee.Required_Email = "Y"
            End If

            rObjEmployee.Created_By = "API"
            rObjEmployee.LastUpdated_By = "API"

            rObjEmployee.Email = e.Email
            rObjEmployee.Primary = "Y"



            If Not (e.Email.ToLower() = "it@sioils.com" And String.IsNullOrEmpty(e.Email)) Then
                If GeneralManager.GetCheckValidADSetting = 1 Then
                    If ADServerManager.ValidateADUser(rObjEmployee.AD_Account, objMessage) = False Then
                        If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                            err = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode)
                        Else
                            err = Resources.HDPMessage.InvalidUserID
                        End If

                        objMessage.MsgCode = "ValidateADUser|" & objMessage.MsgCode
                        Return
                    End If
                End If
            End If


            Dim ls_o As New List(Of Employee)
            Dim arrEmail As String() = e.Email.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)
            Dim setPrimary = False
            For i As Integer = 0 To arrEmail.Count - 1

                Dim objEmail As New Employee

                objEmail.Company_Code = rObjEmployee.Company_Code
                objEmail.Employee_ID = rObjEmployee.Employee_ID

                If (setPrimary = False) Then
                    objEmail.Primary = "Y"
                    setPrimary = True

                    If GeneralManager.GetCheckValidEmailSetting = 1 Then
                        If (AuthenticationManager.EmailValidation(arrEmail(i), objMessage)) Then

                            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                                objMessage.MsgCode = "EmailValidation|" & objMessage.MsgCode
                                Return
                            End If

                        Else
                            objMessage.MsgCode = "EmailValidation|" & "Invalid Primary Email"
                            Return
                        End If
                    End If


                Else
                    objEmail.Primary = ""
                End If

                objEmail.Email = arrEmail(i)
                ls_o.Add(objEmail)

            Next i

            objMessage = EmployeeDB.InsertUpdateEmployeeEmail(ls_o, rObjEmployee.Employee_ID, objMessage)

            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] InsertUpdateEmployeeEmail", orinJson & "|" & objMessage.MsgCode)
                objMessage.MsgCode = "InsertUpdateEmployeeEmail|" & objMessage.MsgCode
                Return
            End If

            objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(rObjEmployee, objExistingEmployee, True)

            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] InsertUpdateEmployeeWrapper", orinJson & "|" & objMessage.MsgCode)
                objMessage.MsgCode = "InsertUpdateEmployeeWrapper|" & objMessage.MsgCode
                Return
            End If

            Try
                If rObjEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or
                rObjEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Or
                rObjEmployee.PositionType_Code = GeneralManager.GetPositionRequester Then

                    If (rObjEmployee.Action = "UPDATE") Then
                        If rObjEmployee.PositionType_Code <> objExistingEmployee.PositionType_Code Then
                            SystemAccessManager.AutoCreateUAMAccount(True, Nothing, rObjEmployee)
                        End If
                    Else
                        SystemAccessManager.AutoCreateUAMAccount(True, Nothing, rObjEmployee)
                    End If

                End If
            Catch ex As Exception
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] CreateUAMUser", Newtonsoft.Json.JsonConvert.SerializeObject(e) & "|" & ex.Message)
                objMessage.MsgCode = "CreateUAMUser|" & ex.Message
                Return
            End Try


        Catch ex As Exception

            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] General", Newtonsoft.Json.JsonConvert.SerializeObject(e) & "|" & ex.Message)
            objMessage.MsgCode = "General|" & ex.Message
            Return
        End Try

    End Sub

    'Public Shared Sub AutoCreateUAMAccount(r As Employee)

    '    ''AUTO CREATE RCS ACCOUNT
    '    'Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
    '    ''Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
    '    'Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
    '    'Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
    '    'Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
    '    'Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
    '    'Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
    '    'Dim lstPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)

    '    Dim objMessage As MessageObject = New MessageObject
    '    Dim objEmployee As Employee
    '    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    '    Dim strUAMSystemCode As String = ""
    '    Dim objEmployeeCompany As OrgStruct = New OrgStruct

    '    Dim lstDepartmentMaster As List(Of HDP) = New List(Of HDP)
    '    Dim lstLocationMaster As List(Of HDP) = New List(Of HDP)

    '    Dim lstUAMSystemCode As List(Of String) = New List(Of String)
    '    Dim blnRequestCreated As Boolean = False

    '    Dim strEmail As String = ""
    '    Dim intDepartment As Integer = 1
    '    Dim intLocation As Integer = 0
    '    Dim i As Integer = 0
    '    Dim j As Integer = 0
    '    Dim strRoles As String = ""

    '    Dim blnExistingRequester As Boolean = False
    '    Dim blnExistingApprover As Boolean = False


    '    Dim lstSystem As List(Of SystemAccess) = SystemAccessManager.GetServers("UAM", "", "", GeneralManager.GetStatusActive, objMessage, "", "")
    '    objEmployee = EmployeeManager.GetEmployee(r.Employee_ID, objMessage)
    '    lstEmail = EmployeeManager.GetEmployeeEmails(r.Employee_ID, objMessage, "")
    '    objEmployeeCompany = OrgStructManager.GetOrgStruct(objEmployee.OrgStruct_Code, objMessage)


    '    For Each objSystem In lstSystem
    '        strUAMSystemCode = objSystem.System_Code
    '        Dim objStandardUser As StandardUser = Nothing
    '        Dim objStandardUserTemp As StandardUser = Nothing
    '        objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", r.Employee_ID, objMessage)

    '        objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, r.Employee_ID, objMessage)

    '        If objStandardUser Is Nothing And objStandardUserTemp Is Nothing Then
    '            'CREATE UAM USER
    '            objStandardUser = New StandardUser
    '            objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    '            objStandardUser.System_Code = strUAMSystemCode
    '            objStandardUser.User_ID = r.Employee_ID
    '            objStandardUser.User_Name = r.Employee_Name
    '            objStandardUser.Employee_ID = r.Employee_ID
    '            If lstEmail.Count > 0 Then
    '                strEmail = lstEmail(0).Email
    '            End If
    '            objStandardUser.Email = strEmail
    '            objStandardUser.Status = GeneralManager.GetStatusActive
    '            objStandardUser.Action = "INSERT"
    '            Dim dtJoinedDate As Date = Date.ParseExact(r.Joined_Date, "yyyy-MM-dd", System.Globalization.DateTimeFormatInfo.InvariantInfo)
    '            If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
    '                objStandardUser.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    '            Else
    '                objStandardUser.Effective_Date = dtJoinedDate.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    '            End If

    '            objStandardUserTemp = objStandardUser
    '            If objMessage.MsgCode = "" Then
    '                strRoles = ""

    '                objStandardUser.Action = "INSERT"
    '                objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
    '                objStandardUser.Group_Code = GeneralManager.GetGroupRequester
    '                objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
    '                strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code

    '                If r.PositionType_Code = GeneralManager.GetPositionHOD Then
    '                    objStandardUser.Group_Code = GeneralManager.GetGroupApprover
    '                    objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
    '                    strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
    '                End If

    '                ''create request
    '                objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUserTemp)

    '                blnRequestCreated = True
    '            End If
    '        Else
    '            'USER ALREADY EXIST

    '            objStandardUser = New StandardUser
    '            objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    '            objStandardUser.System_Code = strUAMSystemCode
    '            objStandardUser.User_ID = r.Employee_ID
    '            objStandardUser.User_Name = r.Employee_Name
    '            objStandardUser.Employee_ID = r.Employee_ID
    '            If lstEmail.Count > 0 Then
    '                strEmail = lstEmail(0).Email
    '            End If
    '            objStandardUser.Email = strEmail
    '            objStandardUser.Status = GeneralManager.GetStatusActive
    '            objStandardUser.Action = "UPDATE"
    '            If objStandardUserTemp Is Nothing Then
    '                objStandardUser.Source_Table_Type = ""
    '            Else
    '                objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
    '            End If

    '            objStandardUserTemp = objStandardUser



    '            ''copy usergroup
    '            Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
    '            Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
    '            Dim objGroup As StandardUser = Nothing
    '            Dim objGroupInsert As StandardUser = Nothing
    '            lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")
    '            For Each objGroup In lstGroup
    '                objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
    '                objMessage = StandardUserManager.DeleteUserGroup(objGroup)
    '            Next
    '            lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, "", objStandardUser.User_ID, objMessage, "")
    '            For Each objGroup In lstGroup
    '                objGroupInsert = StandardUserManager.GetUserGroup(objStandardUser.System_Code, "", objStandardUser.User_ID, objGroup.Group_Code, objMessage)
    '                objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
    '                objGroupInsert.Action = "INSERT"
    '                objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert)
    '            Next

    '            ''User Group
    '            lstGroup = New List(Of StandardUser)
    '            lstNewGroup = New List(Of StandardUser)
    '            objGroup = Nothing
    '            objGroupInsert = Nothing
    '            lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")

    '            For Each objGroup In lstGroup
    '                If objGroup.Group_Code <> GeneralManager.GetGroupRequester And objGroup.Group_Code <> GeneralManager.GetGroupApprover Then
    '                    lstNewGroup.Add(objGroup)
    '                ElseIf objGroup.Group_Code = GeneralManager.GetGroupRequester Then
    '                    blnExistingRequester = True
    '                ElseIf objGroup.Group_Code = GeneralManager.GetGroupApprover Then
    '                    blnExistingApprover = True
    '                End If

    '                objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
    '                objMessage = StandardUserManager.DeleteUserGroup(objGroup)
    '            Next

    '            strRoles = ""
    '            If r.PositionType_Code = GeneralManager.GetPositionHOD Or
    '                   r.PositionType_Code = GeneralManager.GetPositionSupervisor Or
    '                  r.PositionType_Code = GeneralManager.GetPositionRequester Then

    '                objStandardUser = New StandardUser
    '                objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    '                objStandardUser.System_Code = strUAMSystemCode
    '                objStandardUser.User_ID = r.Employee_ID
    '                objStandardUser.Group_Code = GeneralManager.GetGroupRequester
    '                strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
    '                lstNewGroup.Add(objStandardUser)
    '            End If

    '            If r.PositionType_Code = GeneralManager.GetPositionHOD Or
    '                   blnExistingApprover Or
    '                  SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, Nothing, "", r.Employee_ID).Count > 0 Then
    '                objStandardUser = New StandardUser
    '                objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    '                objStandardUser.System_Code = strUAMSystemCode
    '                objStandardUser.User_ID = r.Employee_ID
    '                objStandardUser.Group_Code = GeneralManager.GetGroupApprover
    '                strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
    '                lstNewGroup.Add(objStandardUser)
    '            End If

    '            For Each objGroup In lstNewGroup
    '                objGroup.Action = "INSERT"
    '                objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
    '                objMessage = StandardUserManager.InsertUpdateUserGroup(objGroup)
    '            Next
    '            ''end user group 

    '            objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUserTemp)

    '            If objMessage.MsgCode = "" Then
    '                blnRequestCreated = True
    '            End If
    '        End If

    '    Next

    '    ApprovalManager.TransferEffectiveUser(True, objMessage)

    'End Sub

    Public Function genHttpResponse(ByVal isSuccess As Boolean, ByVal Code As String, ByVal strMsg As String) As HttpResponseMessage

        If (isSuccess) Then
            response.Success = True
            response.Code = Code
            response.Message = strMsg

            Return Request.CreateResponse(HttpStatusCode.OK, New Object() {response})
        Else

            response.Success = False
            response.Code = Code
            response.Message = strMsg
            Return Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response})

        End If

    End Function

    Public Function get_modelStateEntry_Err() As String
        Dim err_model As String = ""

        For Each key In ModelState.Keys
            Dim modelStateEntry = ModelState(key)

            If modelStateEntry.Errors.Any() Then

                For Each er In modelStateEntry.Errors
                    If Not (String.IsNullOrEmpty(er.ErrorMessage)) Then
                        err_model += er.ErrorMessage + ";"
                    ElseIf Not (er.Exception.Message Is Nothing) Then
                        err_model += er.Exception.Message + ";"
                    End If

                Next
            End If
        Next

        Return err_model
    End Function
    Public Shared Sub ExitClearance_API(e As ExitClearanceEmployeeModel, ByRef objMessage As MessageObject)

        Dim err As String = ""
        Dim dt_Physical As Date
        Dim dt_Official As Date

        Try


            Dim objExistingEmployee = EmployeeManager.GetEmployee(e.Employee_ID, objMessage)

            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                objMessage.MsgCode = "GetEmployee|" & objMessage.MsgCode
                Return
            End If

            If objExistingEmployee Is Nothing Then
                objMessage.MsgCode = "GetEmployee|" & "Employee not found"
                Return
            End If

            Dim rObjEmployee = EmployeeManager.GetEmployee(e.Employee_ID, objMessage)

            If Not (String.IsNullOrEmpty(e.Physical_Last_Dt)) Then
                dt_Physical = Date.ParseExact(e.Physical_Last_Dt, GeneralManager.GetAPI_Incoming_Dt_Format, System.Globalization.DateTimeFormatInfo.InvariantInfo)
                rObjEmployee.PhysicalLast_Date = dt_Physical.ToString("yyyy-MM-dd")
            Else
                rObjEmployee.PhysicalLast_Date = ""
            End If

            If Not (String.IsNullOrEmpty(e.Official_Last_Dt)) Then
                dt_Official = Date.ParseExact(e.Official_Last_Dt, GeneralManager.GetAPI_Incoming_Dt_Format, System.Globalization.DateTimeFormatInfo.InvariantInfo)
                rObjEmployee.OfficialLast_Date = dt_Official.ToString("yyyy-MM-dd")
            Else
                rObjEmployee.PhysicalLast_Date = ""
            End If

            rObjEmployee.Action = "UPDATE"

            objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(rObjEmployee, objExistingEmployee, True)

            If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[UAM Controller] InsertUpdateEmployeeWrapper", Newtonsoft.Json.JsonConvert.SerializeObject(e) & "|" & objMessage.MsgCode)
                objMessage.MsgCode = "ExitClearance_InsertUpdateEmployeeWrapper|" & objMessage.MsgCode
                Return
            End If

            'objMessage = EmployeeManager.InsertUpdateEmployee(rObjEmployee, GeneralManager.GetConnectionString)

            'If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
            '    objMessage.MsgCode = "InsertUpdateEmployee|" & objMessage.MsgCode
            '    Return
            'End If

            'Dim lstExitClearance = ExitClearanceManager.GetExitClearanceByEmployee(rObjEmployee.Employee_ID, GeneralManager.GetStatusInactive, objMessage)

            'If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
            '    objMessage.MsgCode = "GetExitClearanceByEmployee|" & objMessage.MsgCode
            '    Return
            'End If

            'If lstExitClearance.Count > 0 Then
            '    For Each l As ExitClearance In lstExitClearance

            '        Dim lsExitClearanceRemark = ExitClearanceRemarkManager.GetExitClearanceRemarks(l.ExitClearance_SysNo, objMessage)

            '        If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
            '            objMessage.MsgCode = "GetExitClearanceRemarks|" & objMessage.MsgCode
            '            Return
            '        End If

            '        If (lsExitClearanceRemark.Count < 1) Then
            '            objMessage.MsgCode = "GetExitClearanceRemarks|" & "ExitClearanceRemarks not found"
            '            Return
            '        End If

            '        For Each r As ExitClearanceRemark In lsExitClearanceRemark
            '            Dim lstExitClearanceDetail As New List(Of ExitClearanceDetail)
            '            If (r.ExitClearanceHandler_Code <> GeneralManager.GetExitClearanceHandlerHR) Then
            '                objMessage = ExitClearanceManager.UpdateExitClearance(l.ExitClearance_SysNo, rObjEmployee.Employee_ID, r, lstExitClearanceDetail)

            '                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
            '                    objMessage.MsgCode = "UpdateExitClearance|" & r.ExitClearanceHandler_Code & "|" & objMessage.MsgCode
            '                    Return
            '                End If

            '            End If
            '        Next

            '        For Each r As ExitClearanceRemark In lsExitClearanceRemark
            '            Dim lstExitClearanceDetail As New List(Of ExitClearanceDetail)
            '            If (r.ExitClearanceHandler_Code = GeneralManager.GetExitClearanceHandlerHR) Then
            '                objMessage = ExitClearanceManager.UpdateExitClearance(l.ExitClearance_SysNo, rObjEmployee.Employee_ID, r, lstExitClearanceDetail)

            '                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
            '                    objMessage.MsgCode = "UpdateExitClearance|" & r.ExitClearanceHandler_Code & "|" & objMessage.MsgCode
            '                    Return
            '                End If

            '            End If
            '        Next

            '    Next

            'Else
            '    objMessage.MsgCode = "Exit Clearance list not found"
            '    Return
            'End If


        Catch ex As Exception
            objMessage.MsgCode = "General|" & ex.Message
            Return
        End Try

    End Sub


    Public Shared Function EmployeeInterface_Process() As MessageObject

        Dim rObjMessage As New MessageObject

        Dim ls_Emp = EmployeeDB.GetEmployeeInterface_Process("HR-ONE")

        For Each empId As String In ls_Emp
            HROne_API(empId)
        Next

        Return rObjMessage

    End Function

    'Public Shared Function HROne_API(ByVal EmpId As String, Optional ByVal fromCreatedDate As String = "", Optional ByVal toCreatedDate As String = "") As MessageObject
    '    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls13
    '    Dim result As New MessageObject()


    '    Try
    '        ' Load API configuration
    '        Dim config As JObject = JObject.Parse(GeneralManager.getHROneAPIConfig)
    '        Dim url As String = config("HROneEndPoint").ToString()
    '        Dim domainCode As String = config("HROneDomainCode").ToString()
    '        Dim apiKey As String = config("HROneAPIKey").ToString()
    '        Dim ocpApimTrace As String = config("HROneOcpApimTrace").ToString()
    '        Dim ocpApimSubscriptionKey As String = config("HROneOcpApimSubscriptionKey").ToString()

    '        If String.IsNullOrEmpty(ocpApimSubscriptionKey) Then
    '            result.MsgCode = "Missing required header: Ocp-Apim-Subscription-Key"
    '            Return result
    '        End If

    '        Dim payloadObj As JObject
    '        Dim payload As String = ""

    '        If String.IsNullOrEmpty(EmpId) Then

    '            If String.IsNullOrEmpty(fromCreatedDate) OrElse String.IsNullOrEmpty(toCreatedDate) Then
    '                Dim lastExecuted As DateTime

    '                Dim lastRunRaw As String = GeneralManager.getHROne_API_LAST_EXECUTED

    '                If Not DateTime.TryParseExact(lastRunRaw, "dd-MMM-yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, lastExecuted) Then
    '                    ' Fallback: use yesterday's date if parsing fails
    '                    lastExecuted = DateTime.Now.AddDays(-1)
    '                End If

    '                fromCreatedDate = lastExecuted.ToString("yyyy-MM-dd")
    '                toCreatedDate = DateTime.Now.ToString("yyyy-MM-dd")
    '            End If

    '            payloadObj = New JObject From {
    '                {"fromCreatedDate", fromCreatedDate},
    '                {"toCreatedDate", toCreatedDate},
    '                {"pagination", New JObject From {
    '                    {"pageNumber", 1},
    '                    {"pageSize", 100}
    '                }}
    '            }
    '        Else
    '            payloadObj = New JObject From {
    '                {"employeeCode", EmpId},
    '                {"pagination", New JObject From {
    '                    {"pageNumber", 1},
    '                    {"pageSize", 100}
    '                }}
    '            }
    '        End If

    '        payload = payloadObj.ToString(Newtonsoft.Json.Formatting.None)

    '        ' Convert payload to byte array
    '        Dim payloadBytes As Byte() = Encoding.UTF8.GetBytes(payload)

    '        ' Create request
    '        Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
    '        request.Method = "POST"
    '        request.ContentType = "application/json"
    '        request.Accept = "application/json"
    '        request.Headers.Add(HttpRequestHeader.AcceptCharset, "utf-8")
    '        request.Timeout = 100000
    '        request.Proxy = Nothing
    '        request.ContentLength = payloadBytes.Length

    '        request.Headers.Add("domainCode", domainCode)
    '        request.Headers.Add("apiKey", apiKey)
    '        request.Headers.Add("Ocp-Apim-Trace", ocpApimTrace)
    '        request.Headers.Add("Ocp-Apim-Subscription-Key", ocpApimSubscriptionKey)


    '        ' Write payload
    '        Using stream = request.GetRequestStream()
    '            stream.Write(payloadBytes, 0, payloadBytes.Length)
    '        End Using

    '        ' Read and process response
    '        Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
    '            Using reader As New StreamReader(response.GetResponseStream())
    '                Dim rawResponse As String = reader.ReadToEnd()

    '                GeneralManager.Log($"HR-One rawResponse: {rawResponse}")

    '                Dim employees As List(Of OnboardingEmployeeModel) = ParseEmployeeData(rawResponse, result)

    '                If Not String.IsNullOrEmpty(result.MsgCode) Then
    '                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "HROne_Job Error", result.MsgCode)
    '                    Return result
    '                End If

    '                ' Process each employee
    '                For Each emp As OnboardingEmployeeModel In employees
    '                    result = New MessageObject()
    '                    InsertUpdateEmployee_API(emp, result)

    '                    If Not String.IsNullOrEmpty(result.MsgCode) Then
    '                        result.MsgCode = $"Employee Processing Error: {result.MsgCode}"
    '                    End If

    '                    EmployeeDB.UpsertEmployeeInterfaceLog(emp.Employee_ID, If(String.IsNullOrEmpty(result.MsgCode), "S", "F"), result.MsgCode, "HR-ONE", "API", url)
    '                Next
    '            End Using
    '        End Using

    '    Catch webEx As WebException
    '        Try
    '            Using reader As New StreamReader(webEx.Response.GetResponseStream())
    '                Dim errorResponse As String = reader.ReadToEnd()
    '                result.MsgCode = $"WebException (response): {errorResponse}"
    '            End Using
    '        Catch innerEx As Exception
    '            result.MsgCode = $"WebException (no response): {webEx.Message}"
    '        End Try

    '    Catch ex As Exception
    '        result.MsgCode = $"General Exception: {ex.Message}"
    '    End Try


    '    GeneralManager.SetConfig("HROne_API_LAST_EXECUTED", Date.Now.ToString("dd-MMM-yyyy HH:mm:ss"))

    '    Return result
    'End Function

    Public Shared Function HROne_API(ByVal EmpId As String,
                                 Optional ByVal fromCreatedDate As String = "",
                                 Optional ByVal toCreatedDate As String = "") As MessageObject

        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls13
        Dim result As New MessageObject()
        Dim failList As New List(Of String)
        Try
            Dim config As JObject = JObject.Parse(GeneralManager.getHROneAPIConfig)


            Dim url As String = config("HROneEndPoint").ToString()
            Dim domainCode As String = config("HROneDomainCode").ToString()
            Dim apiKey As String = config("HROneAPIKey").ToString()


            If String.IsNullOrEmpty(EmpId) Then
                If String.IsNullOrEmpty(fromCreatedDate) OrElse String.IsNullOrEmpty(toCreatedDate) Then
                    Dim lastExecuted As DateTime
                    Dim lastRunRaw As String = GeneralManager.getHROne_API_LAST_EXECUTED

                    If Not DateTime.TryParseExact(lastRunRaw, "dd-MMM-yyyy HH:mm:ss",
                                              CultureInfo.InvariantCulture,
                                              DateTimeStyles.None,
                                              lastExecuted) Then
                        lastExecuted = DateTime.Now.AddDays(-1)
                    End If

                    fromCreatedDate = lastExecuted.ToString("yyyy-MM-dd")
                    toCreatedDate = DateTime.Now.ToString("yyyy-MM-dd")
                End If
            End If


            Dim allEmployees As New List(Of OnboardingEmployeeModel)

            If String.IsNullOrEmpty(EmpId) Then

                Dim payloadCreated As JObject = New JObject From {
                    {"fromCreatedDate", fromCreatedDate},
                    {"toCreatedDate", toCreatedDate},
                    {"pagination", New JObject From {
                        {"pageNumber", 1},
                        {"pageSize", 100}
                    }}
                }

                Dim createdList = ExecuteHROnePost(url, domainCode, apiKey, payloadCreated, result)
                If createdList IsNot Nothing Then
                    allEmployees.AddRange(createdList)
                End If


                If Not String.IsNullOrEmpty(result.MsgCode) Then Return result


                Dim payloadUpdated As JObject = New JObject From {
                    {"fromUpdatedDate", fromCreatedDate},
                    {"toUpdatedDate", toCreatedDate},
                    {"pagination", New JObject From {
                        {"pageNumber", 1},
                        {"pageSize", 100}
                    }}
                }

                Dim updatedList = ExecuteHROnePost(url, domainCode, apiKey, payloadUpdated, result)
                If updatedList IsNot Nothing Then
                    allEmployees.AddRange(updatedList)
                End If

                If Not String.IsNullOrEmpty(result.MsgCode) Then Return result

            Else

                Dim payloadEmp As JObject = New JObject From {
                    {"employeeCode", EmpId},
                    {"pagination", New JObject From {
                        {"pageNumber", 1},
                        {"pageSize", 100}
                    }}
                }

                Dim empList = ExecuteHROnePost(url, domainCode, apiKey, payloadEmp, result)
                If empList IsNot Nothing Then
                    allEmployees.AddRange(empList)
                End If
            End If


            ' DEDUPLICATE EMPLOYEE LIST 

            allEmployees = allEmployees.
            GroupBy(Function(x) x.Employee_ID).
            Select(Function(g) g.First()).
            ToList()


            For Each emp As OnboardingEmployeeModel In allEmployees
                result = New MessageObject()

                InsertUpdateEmployee_API(emp, result)

                Dim status As String = If(String.IsNullOrEmpty(result.MsgCode), "S", "F")
                Dim err As String = result.MsgCode

                If Not String.IsNullOrEmpty(err) Then
                    err = $"Employee Processing Error: {err}"
                End If

                EmployeeDB.UpsertEmployeeInterfaceLog(
                        emp.Employee_ID,
                        status,
                        err,
                        "HR-ONE",
                        "API",
                        url
                    )

                If Not String.IsNullOrEmpty(err) Then
                    'do not process the rest
                    result.MsgCode = err
                    Return result
                End If


            Next


        Catch ex As Exception
            result.MsgCode = $"General Exception: {ex.Message}"
            Return result
        End Try

        GeneralManager.SetConfig("HROne_API_LAST_EXECUTED", Date.Now.ToString("dd-MMM-yyyy HH:mm:ss"))

        Return result
    End Function

    Private Shared Function ExecuteHROnePost(url As String,
                                         domainCode As String,
                                         apiKey As String,
                                         payloadObj As JObject,
                                         result As MessageObject) _
                                         As List(Of OnboardingEmployeeModel)

        Try
            Dim payload As String = payloadObj.ToString(Newtonsoft.Json.Formatting.None)
            Dim payloadBytes As Byte() = Encoding.UTF8.GetBytes(payload)

            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.ContentType = "application/json"
            request.Accept = "application/json"
            request.Headers.Add(HttpRequestHeader.AcceptCharset, "utf-8")
            request.Timeout = 100000
            request.Proxy = Nothing
            request.ContentLength = payloadBytes.Length

            request.Headers.Add("domainCode", domainCode)
            request.Headers.Add("API-Key", apiKey)

            Using stream = request.GetRequestStream()
                stream.Write(payloadBytes, 0, payloadBytes.Length)
            End Using

            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim raw = reader.ReadToEnd()
                    GeneralManager.Log($"HR-One rawResponse: {raw}")

                    Dim list = ParseEmployeeData(raw, result)

                    ' If ParseEmployeeData wrote an error
                    If Not String.IsNullOrEmpty(result.MsgCode) Then Return Nothing

                    Return list
                End Using
            End Using

        Catch webEx As WebException
            Try
                Using reader As New StreamReader(webEx.Response.GetResponseStream())
                    result.MsgCode = "WebException: " & reader.ReadToEnd()
                End Using
            Catch
                result.MsgCode = "WebException (no response): " & webEx.Message
            End Try

        Catch ex As Exception
            result.MsgCode = "General Exception: " & ex.Message

        End Try

        Return Nothing
    End Function

    Private Shared Function ParseEmployeeData(jsonResponse As String, ByRef rObjMessage As MessageObject) As List(Of OnboardingEmployeeModel)
        Try
            ' Deserialize JSON
            Dim jsonObject As JObject = JObject.Parse(jsonResponse)
            Dim employeeArray As JArray = jsonObject("employeeInfo")

            If employeeArray Is Nothing OrElse employeeArray.Type <> JTokenType.Array Then
                rObjMessage.MsgCode = "No employeeInfo found in the response."
                Return New List(Of OnboardingEmployeeModel)
            End If

            ' Prepare the employee list
            Dim employees As New List(Of OnboardingEmployeeModel)

            For Each item As JObject In employeeArray
                Dim employee As New OnboardingEmployeeModel()

                ' Basic Details
                employee.Employee_ID = item("employee Code")?.ToString().Trim()

                Dim firstName = item("first name")?.ToString().Trim()
                Dim middleName = item("middle name")?.ToString().Trim()
                Dim lastName = item("last name")?.ToString().Trim()
                employee.Employee_Name = String.Join(" ", {firstName, middleName, lastName}.Where(Function(n) Not String.IsNullOrWhiteSpace(n)))

                employee.Email = item("work email")?.ToString().Trim()
                employee.Mobile = item("mobile number")?.ToString().Trim()
                employee.AD_Account = item("ad Account No")?.ToString().Trim()
                employee.Company = item("company")?.ToString().Trim()
                employee.Department = item("department")?.ToString().Trim()
                employee.Designation = item("designation")?.ToString().Trim()
                employee.Location = item("branch")?.ToString().Trim()
                employee.Supervisor_ID = item("supervisor ID")?.ToString().Trim()
                employee.HOD_ID = item("hod ID")?.ToString().Trim()


                Dim dojStr = item("date of joining")?.ToString()?.Trim()

                If Not String.IsNullOrEmpty(dojStr) Then
                    Dim dateValue As DateTime

                    If DateTime.TryParseExact(dojStr, "M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, dateValue) Then
                        employee.Joined_Dt = dateValue.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    End If
                End If


                Dim leaveStr = item("date of Leaving")?.ToString()?.Trim()

                If Not String.IsNullOrEmpty(leaveStr) Then
                    Dim dateValue As DateTime

                    If DateTime.TryParseExact(leaveStr, "M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, dateValue) Then
                        employee.Physical_Last_Dt = dateValue.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    End If
                End If


                Dim resignStr = item("date of Resignation")?.ToString()?.Trim()

                If Not String.IsNullOrEmpty(resignStr) Then
                    Dim dateValue As DateTime

                    If DateTime.TryParseExact(resignStr, "M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, dateValue) Then
                        employee.Official_Last_Dt = dateValue.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    End If
                End If


                employee.UAM_Access = If(item("uam Access")?.ToString().Trim(), "NS")

                ' Add to the list
                employees.Add(employee)
            Next

            Return employees

        Catch ex As Exception
            rObjMessage.MsgCode = $"Error Parsing Employee Data: {ex.Message}"
            Return New List(Of OnboardingEmployeeModel)
        End Try
    End Function


End Class
