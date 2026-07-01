Imports System.IO
Imports System.Collections.Generic
Partial Class EmployeeEntry

    Inherits BasePage

#Region "Page Standard"

    Dim strPreviousStatus As String = String.Empty
    Dim strNewStatus As String = String.Empty

    Public ReadOnly Property Visible_ReportingTo_Secondary As Boolean
        Get
            If (GeneralManager.ReportingTo_Secondary = "Y") Then
                Return True
            Else
                Return False
            End If
        End Get
    End Property


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        '-----------------------------------------------------------------------------------------
        '---  1. Called when the page is being loaded.                                         ---
        '-----------------------------------------------------------------------------------------
        Call CheckSecurity()
        Call CheckParameter()
        Call SetHandler()

        Try
            If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT
                Dim pnlSilentUpdate As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlSilentUpdate"), Panel)
                Dim objHRGroup As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, Nothing)

                If objHRGroup Is Nothing Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "HidePanel", "$('#" & pnlSilentUpdate.ClientID & "').hide();", True)
                End If
            End If

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "[" + GeneralManager.GetUAMSiteName + "] Err: hide pnlSilentUpdate", ex.ToString)
        End Try



    End Sub

    Private Sub CheckSecurity()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures security is taken care.                                   ---
        '---  2. Object authorization will be handled by SetAuthorization sub.                 ---
        '-----------------------------------------------------------------------------------------

        Call UserManager.CheckSecurity()

    End Sub

    Private Sub CheckParameter()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures parameters are correctly passed.                          ---
        '-----------------------------------------------------------------------------------------

        If Not Page.IsPostBack Then
            If Request.QueryString("id") IsNot Nothing Then
                If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
                    frmEmployee.DefaultMode = FormViewMode.Edit
                    frmEmployee.ChangeMode(FormViewMode.Edit)
                    frmEmployee.DataBind()
                Else
                    GeneralManager.RedirectToErrorPage()
                End If
            Else
                frmEmployee.DefaultMode = FormViewMode.Insert
                LockingManager.SetEnableDisableMenu(Me.Master, False)
            End If
            If (frmEmployee.DefaultMode = FormViewMode.Edit) And (frmEmployee.DataItemCount = 0) Then
                GeneralManager.RedirectToErrorPage()
            End If




        Else

        End If

    End Sub

    Private Sub SetHandler()
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            If Not Page.IsPostBack Then
                AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
                AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
            End If
        End If
    End Sub

    Protected Sub frmUser_DataBound() Handles frmEmployee.DataBound

        Call SetUserInterfaceLanguage()
        Call SetBrowserCompatibility()
        Call SetAuthorization()
        Call ExecutePageLoad()
        Call SetUserControlSettingAndData()

    End Sub

    Private Sub SetUserInterfaceLanguage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all texts are properly set in proper language.            ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

            Dim ucBuildingCard As Card = Nothing
            Dim ucEmpCard As Card = Nothing

            If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT

                '--- Control Declarations
                Dim btnDeleteEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployee"), Button)
                Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
                Dim btnDeleteEmployeeOK As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployeeOK"), Button)
                Dim btnDeleteEmployeeCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployeeCancel"), Button)
                Dim btnDeleteRejectedEmployeeOK As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteRejectedEmployeeOK"), Button)
                Dim btnDeleteRejectedEmployeeCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteRejectedEmployeeCancel"), Button)
                Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
                Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
                Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)

                Dim btnApproveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnApproveEmployee"), Button)
                Dim btnRejectEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnRejectEmployee"), Button)
                Dim btnDeleteRejectedEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteRejectedEmployee"), Button)


                '--popup
                Dim lblDeleteEmployeeTitle As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDeleteEmployeeTitle"), Label)
                Dim litDeleteEmployeeConfirmation As Literal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("litDeleteEmployeeConfirmation"), Literal)
                Dim lblDeleteRejectedEmployeeTitle As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDeleteRejectedEmployeeTitle"), Label)
                Dim litDeleteRejectedEmployeeConfirmation As Literal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("litDeleteRejectedEmployeeConfirmation"), Literal)

                Dim LitResignationEmail As Literal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("LitResignationEmail"), Literal)
                Dim lblOfficialLastDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblOfficialLastDate"), Label)
                Dim lblPhysicalLastDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblPhysicalLastDate"), Label)
                Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)

                Dim lblResignationEmail As Label = CType(frmEmployee.FindControl("lblResignationEmail"), Label)
                Dim lblSendEmailTitle As Label = CType(frmEmployee.FindControl("lblSendEmailTitle"), Label)
                Dim lblConfirmationUamAccess As Label = CType(frmEmployee.FindControl("lblConfirmationUamAccess"), Label)
                Dim lblConfirmTransfer As Label = CType(frmEmployee.FindControl("lblConfirmTransfer"), Label)

                Dim litSendEmail As Literal = CType(frmEmployee.FindControl("litSendEmail"), Literal)
                Dim litConfirmationUamAccess As Literal = CType(frmEmployee.FindControl("litConfirmationUamAccess"), Literal)
                Dim litWarningMessage As Literal = CType(frmEmployee.FindControl("litWarningMessage"), Literal)

                Dim btnResignationEmailCancel As Button = CType(frmEmployee.FindControl("btnResignationEmailCancel"), Button)
                Dim btnConfirmationUamAccessCancel As Button = CType(frmEmployee.FindControl("btnConfirmationUamAccessCancel"), Button)
                Dim btnTransferWarningCancel As Button = CType(frmEmployee.FindControl("btnTransferWarningCancel"), Button)

                '--- Control Declarations
                Dim lblPageTitle As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblPageTitle"), Label)
                Dim lblEmployeeID As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblEmployeeID"), Label)
                Dim lblPseudoID As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblPseudoID"), Label)
                Dim lblEmployeeName As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblEmployeeName"), Label)
                Dim lblAlias_Name As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblAlias_Name"), Label)
                Dim lblBank_Account_Name As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblBank_Account_Name"), Label)
                Dim lblJoinedDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblJoinedDate"), Label)
                Dim lblOrgStruct As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblOrgStruct"), Label)
                Dim lblDepartment As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDepartment"), Label)
                Dim lblPositionType As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblPositionType"), Label)
                Dim lblDesignation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDesignation"), Label)
                Dim lblReportingTo As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblReportingTo"), Label)
                Dim lblHOD As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblHOD"), Label)
                Dim lblEmpGroup As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblEmpGroup"), Label)
                Dim chkFilteredByDept As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkFilteredByDept"), CheckBox)
                Dim lblExtNumber As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblExtNumber"), Label)
                Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
                Dim lblDID As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDID"), Label)
                Dim lblMobilePhone As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblMobilePhone"), Label)
                Dim lblLocation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblLocation"), Label)
                Dim lblADAccount As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblADAccount"), Label)
                Dim lblAccessCard As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblAccessCard"), Label)
                Dim lblHandoverDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblHandoverDate"), Label)
                Dim cvBuildingCard As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvBuildingCard"), CustomValidator)
                Dim lblRemarks As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblRemarks"), Label)
                Dim lblStatus As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblStatus"), Label)
                Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
                Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
                Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
                Dim chkEPortal As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkEPortal"), CheckBox)
                Dim chkOAS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkOAS"), CheckBox)
                Dim chkRequiredEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRequiredEmail"), CheckBox)

                Dim lblTransferDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDate"), Label)
                Dim lblTransferDepartment As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDepartment"), Label)
                Dim lblTransferPositionType As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferPositionType"), Label)
                Dim lblTransferDesignation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDesignation"), Label)
                Dim lblTransferReportingTo As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferReportingTo"), Label)
                Dim lblTransferHOD As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferHOD"), Label)
                Dim chkTransferFilteredByDept As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTransferFilteredByDept"), CheckBox)

                Dim lblTransferExtNumber As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferExtNumber"), Label)
                Dim lblTransferDIDNumber As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDIDNumber"), Label)
                'Dim lblTransferLocation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferLocation"), Label)

                Dim lblAccess As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("lblAccess"), Label)

                Dim btnSaveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnSaveEmployee"), Button)
                Dim btnSaveNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnSaveNewEmployee"), Button)
                Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
                Dim rfvEmployeeName As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvEmployeeName"), RequiredFieldValidator)
                Dim rfvBankAccountName As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvBank_Account_Name"), RequiredFieldValidator)
                Dim rfvOrgStruct As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvOrgStruct"), RequiredFieldValidator)
                Dim revPseudoID As RegularExpressionValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("revPseudoID"), RegularExpressionValidator)
                Dim cvJoinedDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvJoinedDate"), CustomValidator)
                Dim rfvJoinedDate As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvJoinedDate"), RequiredFieldValidator)
                Dim rfvDepartment As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvDepartment"), RequiredFieldValidator)
                Dim rfvPositionType As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvPositionType"), RequiredFieldValidator)
                Dim rfvDesignation As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvDesignation"), RequiredFieldValidator)
                Dim rfvReportingTo As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvReportingTo"), RequiredFieldValidator)
                Dim rfvHOD As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvHOD"), RequiredFieldValidator)
                Dim rfvEmpGroup As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvEmpGroup"), RequiredFieldValidator)
                Dim rfvLocation As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvLocation"), RequiredFieldValidator)

                Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("btnLockModeEmployee"), Button)
                Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("btnTransferLockMode"), Button)
                Dim btnTransferCancel As Button = CType(frmEmployee.FindControl("btnTransferCancel"), Button)
                Dim btnTransferSave As Button = CType(frmEmployee.FindControl("btnTransferSave"), Button)
                Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("btnTransferDelete"), Button)
                Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("btnTransferDepartment"), Button)
                Dim btnNewItemRequest As Button = CType(frmEmployee.FindControl("btnNewItemRequest"), Button)
                Dim btnNewSystemRequest As Button = CType(frmEmployee.FindControl("btnNewSystemRequest"), Button)
                Dim btnPrintSystemList As Button = CType(frmEmployee.FindControl("btnPrintSystemList"), Button)
                Dim btnPrintItemList As Button = CType(frmEmployee.FindControl("btnPrintItemList"), Button)

                Dim tpEmployeeDetail As AjaxControlToolkit.TabPanel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail"), AjaxControlToolkit.TabPanel)
                Dim tpApplication As AjaxControlToolkit.TabPanel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication"), AjaxControlToolkit.TabPanel)
                Dim tpItem As AjaxControlToolkit.TabPanel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem"), AjaxControlToolkit.TabPanel)
                Dim GvwApplication As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("GvwApplication"), GridView)
                Dim lblOutstanding As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("lblOutstanding"), Label)
                Dim lblItemIT As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("lblItemIT"), Label)
                Dim lblItemHRADM As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("lblItemHRADM"), Label)
                Dim lblItemCORSEC As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("lblItemCORSEC"), Label)

                ucBuildingCard = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucBuildingCard"), Card)
                ucEmpCard = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucEmpCard"), Card)

                '--- Set Language
                lblPageTitle.Text = Resources.Caption.ScreenEmployeeEntry 'Resources.Caption.ScreenEmployeeBrowse & " > " & Resources.Caption.ScreenEmployeeEntry
                Page.Title = Resources.Caption.ScreenEmployeeEntry
                tpEmployeeDetail.HeaderText = Resources.Caption.EmployeeDetails
                tpApplication.HeaderText = Resources.Caption.SystemAccess
                tpItem.HeaderText = Resources.Caption.Item

                lblEmployeeID.Text = Resources.Caption.EmployeeID
                lblEmployeeName.Text = Resources.Caption.EmployeeName
                lblAlias_Name.Text = Resources.Caption.AliasName
                lblBank_Account_Name.Text = Resources.Caption.BankAccountName
                lblPseudoID.Text = Resources.Caption.PseudoID
                lblJoinedDate.Text = Resources.Caption.JoinedDate
                lblOrgStruct.Text = Resources.Caption.CompanyName
                lblDepartment.Text = Resources.Caption.Department
                lblPositionType.Text = Resources.Caption.PositionType
                lblDesignation.Text = Resources.Caption.Position
                lblExtNumber.Text = Resources.Caption.Ext
                lblDID.Text = Resources.Caption.DID
                lblMobilePhone.Text = Resources.Caption.MobilePhoneNumber
                lblReportingTo.Text = Resources.Caption.ReportingTo
                lblHOD.Text = Resources.Caption.HOD
                lblEmpGroup.Text = Resources.Caption.EmployeeGroup
                lblADAccount.Text = Resources.Caption.ADAccount
                lblLocation.Text = Resources.Caption.Floor
                lblRemarks.Text = Resources.Caption.Remarks
                If lblAccessCard IsNot Nothing Then lblAccessCard.Text = GeneralManager.GetBuildingAccessCardLabel() & GeneralManager.GetGlobalResourceObject("Caption", GeneralManager.GetAccessCardCaption.Replace(" ", ""), GeneralManager.GetUserCulture)
                If lblHandoverDate IsNot Nothing Then lblHandoverDate.Text = Resources.Caption.HandoverDate
                If cvBuildingCard IsNot Nothing Then cvBuildingCard.ErrorMessage = Resources.Message.HandoverDateFormat
                lblStatus.Text = Resources.Caption.Status
                chkRCS.Text = Resources.Caption.CreateRCSAccount
                chkTravel.Text = Resources.Caption.CreateTravelAccount
                chkUAM.Text = Resources.Caption.CreateUAMAccount
                chkEPortal.Text = Resources.Caption.CreatePortalAccount
                chkOAS.Text = Resources.Caption.CreateOASAccount


                chkRequiredEmail.Text = Resources.Caption.RequiredEmailCheckbox


                lblTransferDate.Text = Resources.Caption.TransferDate
                lblTransferDepartment.Text = Resources.Caption.Department
                lblTransferPositionType.Text = Resources.Caption.PositionType
                lblTransferDesignation.Text = Resources.Caption.Position
                lblTransferReportingTo.Text = Resources.Caption.ReportingTo
                lblTransferHOD.Text = Resources.Caption.HOD
                chkTransferFilteredByDept.Text = Resources.Caption.FilterbyDepartment
                lblTransferExtNumber.Text = Resources.Caption.Ext
                lblTransferDIDNumber.Text = Resources.Caption.DID
                'lblTransferLocation.Text = Resources.Caption.Location
                chkFilteredByDept.Text = Resources.Caption.FilterbyDepartment

                btnSaveEmployee.Text = Resources.Caption.ButtonSave
                btnSaveNewEmployee.Text = Resources.Caption.ButtonSaveNew
                btnCloseEmployee.Text = Resources.Caption.ButtonClose

                rfvEmployeeName.ErrorMessage = Resources.Message.FullNameRequired
                rfvBankAccountName.ErrorMessage = Resources.Message.BankAccountNameRequired
                rfvOrgStruct.ErrorMessage = Resources.Message.CompanyRequired
                revPseudoID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
                cvJoinedDate.ErrorMessage = Resources.Message.JoinedDateFormat
                rfvJoinedDate.ErrorMessage = Resources.Message.JoinedDateRequired
                rfvDepartment.ErrorMessage = Resources.Message.DepartmentRequired
                rfvPositionType.ErrorMessage = Resources.Message.PositionTypeRequired
                rfvDesignation.ErrorMessage = Resources.Message.PositionRequired
                rfvReportingTo.ErrorMessage = Resources.Message.ReportingToRequired
                rfvHOD.ErrorMessage = Resources.Message.HODRequired
                rfvEmpGroup.ErrorMessage = Resources.Message.EmployeeGroupRequired
                rfvLocation.ErrorMessage = Resources.Message.LocationRequired
                lblAccess.Text = Resources.Caption.ExistingAccessGranted
                lblOutstanding.Text = Resources.Caption.OutstandingAccessRequested
                lblItemIT.Text = Resources.Caption.ITItem
                lblItemHRADM.Text = Resources.Caption.AdminItem
                lblItemCORSEC.Text = Resources.Caption.CorporateSecretaryItem

                '----prevent multiple click
                If btnSaveEmployee IsNot Nothing Then btnSaveEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveEmployee, Nothing) + ";")
                If btnSaveNewEmployee IsNot Nothing Then btnSaveNewEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveNewEmployee, Nothing) + ";")
                If btnUAMAccess IsNot Nothing Then btnUAMAccess.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnUAMAccess, Nothing) + "; ")
                If btnApproveEmployee IsNot Nothing Then btnApproveEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnApproveEmployee, Nothing) + ";")
                If btnRejectEmployee IsNot Nothing Then btnRejectEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnRejectEmployee, Nothing) + ";")

                '----End prevent multiple click
                '--- Set Language
                btnDeleteEmployee.Text = Resources.Caption.ButtonDelete
                btnAddNewEmployee.Text = Resources.Caption.ButtonAddNew
                btnDeleteEmployeeOK.Text = Resources.Caption.ButtonDelete
                btnDeleteEmployeeCancel.Text = Resources.Caption.ButtonCancel
                btnAuditEmployee.Text = Resources.Caption.ButtonAudit
                btnPrintEmployee.Text = Resources.Caption.ButtonPrintPreview

                '---popup
                lblDeleteRejectedEmployeeTitle.Text = Resources.Caption.Confirmation
                lblDeleteEmployeeTitle.Text = Resources.Caption.Confirmation
                lblResignationEmail.Text = Resources.Caption.Information
                lblSendEmailTitle.Text = Resources.Caption.Information
                lblConfirmationUamAccess.Text = Resources.Caption.Confirmation
                lblConfirmTransfer.Text = Resources.Caption.Confirmation
                litDeleteEmployeeConfirmation.Text = Resources.Message.DeleteConfirmation
                LitResignationEmail.Text = Resources.Message.ResignationEmailOnWarning
                litSendEmail.Text = Resources.Message.NotSendEmailToITInfo
                litConfirmationUamAccess.Text = Resources.Message.UAMAccessConfirmation
                litWarningMessage.Text = "All existing system accesses (except default access) will be deactivated upon department transfer.<br /><br /> The employee will need to re-apply for access under the new department.<br /><br /> Do you want to proceed with the department transfer?"

                lblOfficialLastDate.Text = Resources.Caption.OfficialLastDate
                lblPhysicalLastDate.Text = Resources.Caption.PhysicalLastDate
                chkResignationEmail.Text = Resources.Caption.EnableResignationEmail
                Dim lblCommencementDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblCommencementDate"), Label)
                lblCommencementDate.Text = Resources.Caption.CommencementDate

                'Existing Access Granted
                GvwApplication.Columns(0).HeaderText = Resources.Caption.SystemName
                GvwApplication.Columns(1).HeaderText = Resources.Caption.Role

                btnLockModeEmployee.Text = Resources.Caption.EditMode
                btnTransferLockMode.Text = Resources.Caption.ButtonEditTransferDepartment
                btnTransferCancel.Text = Resources.Caption.ButtonCancelTransferDepartment
                btnTransferSave.Text = Resources.Caption.ButtonSaveTransferDepartment
                btnTransferDelete.Text = Resources.Caption.ButtonDeleteTransferDepartment
                btnTransferDepartment.Text = Resources.Caption.ButtonTransferDepartment
                btnNewItemRequest.Text = Resources.Caption.ButtonItemRequest
                btnNewSystemRequest.Text = Resources.Caption.ButtonSystemRequest
                btnPrintItemList.Text = Resources.Caption.ButtonPrintItemList
                btnPrintSystemList.Text = Resources.Caption.ButtonPrintSystemList
                btnResignationEmailCancel.Text = Resources.Caption.ButtonCancel
                btnConfirmationUamAccessCancel.Text = Resources.Caption.ButtonCancel
                btnTransferWarningCancel.Text = Resources.Caption.ButtonCancel
                btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess

                btnApproveEmployee.Text = Resources.Caption.ButtonApprove
                btnRejectEmployee.Text = Resources.Caption.ButtonReject
                btnDeleteRejectedEmployee.Text = Resources.Caption.ButtonDelete

            Else '--- NEW

                '--- Control Declarations 

                Dim rfvEmployeeID As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvEmployeeID"), RequiredFieldValidator)
                Dim revEmployeeID As RegularExpressionValidator = CType(frmEmployee.FindControl("revEmployeeID"), RegularExpressionValidator)
                'Dim lblAuto As Label = CType(frmEmployee.FindControl("lblAuto"), Label)
                'Dim lblFullName As Label = CType(frmEmployee.FindControl("lblFullName"), Label)
                Dim rfvFullName As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvFullName"), RequiredFieldValidator)
                Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("chkRCS"), CheckBox)
                Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("chkTravel"), CheckBox)
                Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("chkUAM"), CheckBox)
                Dim chkEPortal As CheckBox = CType(frmEmployee.FindControl("chkEPortal"), CheckBox)
                Dim chkOAS As CheckBox = CType(frmEmployee.FindControl("chkOAS"), CheckBox)


                Dim chkRequiredEmail As CheckBox = CType(frmEmployee.FindControl("chkRequiredEmail"), CheckBox)

                '--- Control Declarations
                Dim lblPageTitle As Label = CType(frmEmployee.FindControl("lblPageTitle"), Label)
                Dim lblEmployeeID As Label = CType(frmEmployee.FindControl("lblEmployeeID"), Label)
                Dim lblPseudoID As Label = CType(frmEmployee.FindControl("lblPseudoID"), Label)
                Dim lblEmployeeName As Label = CType(frmEmployee.FindControl("lblEmployeeName"), Label)
                Dim lblAlias_Name As Label = CType(frmEmployee.FindControl("lblAlias_Name"), Label)
                Dim lblBank_Account_Name As Label = CType(frmEmployee.FindControl("lblBank_Account_Name"), Label)
                Dim lblJoinedDate As Label = CType(frmEmployee.FindControl("lblJoinedDate"), Label)
                Dim lblOrgStruct As Label = CType(frmEmployee.FindControl("lblOrgStruct"), Label)
                Dim lblDepartment As Label = CType(frmEmployee.FindControl("lblDepartment"), Label)
                Dim lblPositionType As Label = CType(frmEmployee.FindControl("lblPositionType"), Label)
                Dim lblDesignation As Label = CType(frmEmployee.FindControl("lblDesignation"), Label)
                Dim lblReportingTo As Label = CType(frmEmployee.FindControl("lblReportingTo"), Label)
                Dim lblHOD As Label = CType(frmEmployee.FindControl("lblHOD"), Label)
                Dim lblEmpGroup As Label = CType(frmEmployee.FindControl("lblEmpGroup"), Label)
                Dim chkFilteredByDept As CheckBox = CType(frmEmployee.FindControl("chkFilteredByDept"), CheckBox)
                Dim lblExtNumber As Label = CType(frmEmployee.FindControl("lblExtNumber"), Label)
                Dim lblDID As Label = CType(frmEmployee.FindControl("lblDID"), Label)
                Dim lblMobilePhone As Label = CType(frmEmployee.FindControl("lblMobilePhone"), Label)
                Dim lblLocation As Label = CType(frmEmployee.FindControl("lblLocation"), Label)
                Dim lblADAccount As Label = CType(frmEmployee.FindControl("lblADAccount"), Label)
                Dim lblAccessCard As Label = CType(frmEmployee.FindControl("lblAccessCard"), Label)
                Dim lblHandoverDate As Label = CType(frmEmployee.FindControl("lblHandoverDate"), Label)
                Dim cvBuildingCard As CustomValidator = CType(frmEmployee.FindControl("cvBuildingCard"), CustomValidator)
                Dim lblRemarks As Label = CType(frmEmployee.FindControl("lblRemarks"), Label)
                Dim lblStatus As Label = CType(frmEmployee.FindControl("lblStatus"), Label)
                Dim btnSaveEmployee As Button = CType(frmEmployee.FindControl("btnSaveEmployee"), Button)
                Dim btnSaveNewEmployee As Button = CType(frmEmployee.FindControl("btnSaveNewEmployee"), Button)
                Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("btnCloseEmployee"), Button)
                Dim rfvEmployeeName As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvEmployeeName"), RequiredFieldValidator)
                Dim rfvBankAccountName As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvBank_Account_Name"), RequiredFieldValidator)
                Dim rfvOrgStruct As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvOrgStruct"), RequiredFieldValidator)
                Dim revPseudoID As RegularExpressionValidator = CType(frmEmployee.FindControl("revPseudoID"), RegularExpressionValidator)
                Dim cvJoinedDate As CustomValidator = CType(frmEmployee.FindControl("cvJoinedDate"), CustomValidator)
                Dim rfvJoinedDate As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvJoinedDate"), RequiredFieldValidator)
                Dim rfvDepartment As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvDepartment"), RequiredFieldValidator)
                Dim rfvPositionType As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvPositionType"), RequiredFieldValidator)
                Dim rfvDesignation As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvDesignation"), RequiredFieldValidator)
                Dim rfvReportingTo As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvReportingTo"), RequiredFieldValidator)
                Dim rfvHOD As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvHOD"), RequiredFieldValidator)
                Dim rfvEmpGroup As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvEmpGroup"), RequiredFieldValidator)
                Dim rfvLocation As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvLocation"), RequiredFieldValidator)
                ucBuildingCard = CType(frmEmployee.FindControl("ucBuildingCard"), Card)
                ucEmpCard = CType(frmEmployee.FindControl("ucEmpCard"), Card)

                '--- Set Language
                lblPageTitle.Text = Resources.Caption.ScreenEmployeeEntry 'Resources.Caption.ScreenEmployeeBrowse & " > " & Resources.Caption.ScreenEmployeeEntry
                Page.Title = Resources.Caption.ScreenEmployeeEntry
                lblEmployeeID.Text = Resources.Caption.EmployeeID
                lblPseudoID.Text = Resources.Caption.PseudoID
                lblEmployeeName.Text = Resources.Caption.EmployeeName
                lblAlias_Name.Text = Resources.Caption.AliasName
                lblBank_Account_Name.Text = Resources.Caption.BankAccountName
                lblJoinedDate.Text = Resources.Caption.JoinedDate
                lblOrgStruct.Text = Resources.Caption.CompanyName
                lblDepartment.Text = Resources.Caption.Department
                lblPositionType.Text = Resources.Caption.PositionType
                lblDesignation.Text = Resources.Caption.Position
                lblExtNumber.Text = Resources.Caption.Ext
                lblDID.Text = Resources.Caption.DID
                lblMobilePhone.Text = Resources.Caption.MobilePhoneNumber
                lblReportingTo.Text = Resources.Caption.ReportingTo
                lblHOD.Text = Resources.Caption.HOD
                lblEmpGroup.Text = Resources.Caption.EmployeeGroup
                chkFilteredByDept.Text = Resources.Caption.FilterbyDepartment
                lblADAccount.Text = Resources.Caption.ADAccount
                lblLocation.Text = Resources.Caption.Floor
                If lblAccessCard IsNot Nothing Then lblAccessCard.Text = Resources.Caption.AccessCard
                If lblHandoverDate IsNot Nothing Then lblHandoverDate.Text = Resources.Caption.HandoverDate
                If cvBuildingCard IsNot Nothing Then cvBuildingCard.ErrorMessage = Resources.Message.HandoverDateFormat
                lblRemarks.Text = Resources.Caption.Remarks
                lblStatus.Text = Resources.Caption.Status
                btnSaveEmployee.Text = Resources.Caption.ButtonSave
                btnSaveNewEmployee.Text = Resources.Caption.ButtonSaveNew
                btnCloseEmployee.Text = Resources.Caption.ButtonClose

                rfvEmployeeID.ErrorMessage = Resources.Message.UserIDRequired
                revEmployeeID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
                rfvEmployeeName.ErrorMessage = Resources.Message.FullNameRequired
                rfvBankAccountName.ErrorMessage = Resources.Message.BankAccountNameRequired
                rfvOrgStruct.ErrorMessage = Resources.Message.CompanyRequired
                revPseudoID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
                cvJoinedDate.ErrorMessage = Resources.Message.JoinedDateFormat
                rfvJoinedDate.ErrorMessage = Resources.Message.JoinedDateRequired
                rfvDepartment.ErrorMessage = Resources.Message.DepartmentRequired
                rfvPositionType.ErrorMessage = Resources.Message.PositionTypeRequired
                rfvDesignation.ErrorMessage = Resources.Message.PositionRequired
                rfvReportingTo.ErrorMessage = Resources.Message.ReportingToRequired
                rfvHOD.ErrorMessage = Resources.Message.HODRequired
                rfvEmpGroup.ErrorMessage = Resources.Message.EmployeeGroupRequired
                rfvLocation.ErrorMessage = Resources.Message.LocationRequired

                '----prevent multiple click
                If btnSaveEmployee IsNot Nothing Then btnSaveEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveEmployee, Nothing) + ";")
                If btnSaveNewEmployee IsNot Nothing Then btnSaveNewEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveNewEmployee, Nothing) + ";")
                '----End prevent multiple click

                '--- Set Language
                'lblAuto.Text = Resources.Caption.AutoNum
                'lblFullName.Text = Resources.Caption.FullName
                chkRCS.Text = Resources.Caption.CreateRCSAccount
                chkTravel.Text = Resources.Caption.CreateTravelAccount
                chkUAM.Text = Resources.Caption.CreateUAMAccount
                chkEPortal.Text = Resources.Caption.CreatePortalAccount
                chkOAS.Text = Resources.Caption.CreateOASAccount



                chkRequiredEmail.Text = Resources.Caption.RequiredEmailCheckbox
                ucBuildingCard.Show = False
                ucEmpCard.Show = False
            End If

            ucBuildingCard.Card_Label = Resources.Caption.BuildingAccessCard
            ucBuildingCard.Card_ErrorLabel = Resources.Message.BuildingCardRequired
            ucBuildingCard.Date_Label = Resources.Caption.HandoverDate
            ucBuildingCard.Date_ErrorLabel = Resources.Message.HandoverDateFormat

            ucEmpCard.Card_Label = Resources.Caption.EmployeeCard
            ucEmpCard.Card_ErrorLabel = Resources.Message.EmployeeCardRequired
            ucEmpCard.Date_Label = Resources.Caption.HandoverDate
            ucEmpCard.Date_ErrorLabel = Resources.Message.HandoverDateFormat
        End If

    End Sub

    Private Sub SetBrowserCompatibility()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all objects are properly set nicely on browsers.          ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.CheckBrowser(Request.Browser) = "IE") Then
            '--- Put special treatment for IE here
        Else
            '--- Put special treatment for Non-IE here
        End If

    End Sub

    Private Sub SetAuthorization()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures enablement of objects are set properly.                   ---
        '---  2. Please note that the rest of the Check Restriction are controlled in          ---
        '---     Sub btnLockModeUser_Click                                                     ---
        '-----------------------------------------------------------------------------------------

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT
            Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)

            Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

            Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction

            Call CheckRestriction_EditMode_Screen()
            Call CheckRestriction_EditMode_LockModeUserButton()
            Call CheckRestriction_EditMode_AddNewUserButton()
            Call CheckRestriction_EditMode_AuditUserButton()
            Call CheckRestriction_EditMode_PrintUserButton()
            Call CheckRestriction_EditMode_AddNewRequestButton()
            Call CheckRestriction_EditMode_ExistingRequestButton()
            Call CheckRestriction_EditMode_NewItemRequestButton()
            Call CheckRestriction_EditMode_PrintSystemListButton()
            Call CheckRestriction_EditMode_PrintItemListButton()

            Call CheckRestriction_EditMode_TransferDepartmentButton()
            Call CheckRestriction_EditMode_TransferLockModeButton()
            Call CheckRestriction_EditMode_TransferSaveButton()
            Call CheckRestriction_EditMode_TransferDeleteButton()

            Call CheckRestriction_EditMode_ApproveEmployeeButton()
            Call CheckRestriction_EditMode_RejectEmployeeButton()

            Call CheckRestriction_EditMode_UAMAccessButon()
            Call CheckRestriction_AccessCard("Building")
            Call CheckRestriction_AccessCard("Employee")
            'Call CheckRestriction_ADAndEmail()

            Call CheckRestriction_EditMode_RejectEmployeeButton()
            Call CheckRestriction_EditMode_ApproveEmployeeButton()
            Call CheckRestriction_EditMode_DeleteRejectedEmployeeButton()

            If (blnEditMode) Then
                Call CheckLockedRecord()
                ctrEmployeeEmailBrowse.Lock_Mode = blnEditMode
            End If

        Else '--- NEW
            Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)

            Call CheckRestriction_InsertMode_Screen()
            Call CheckRestriction_AccessCard("Building")
            Call CheckRestriction_AccessCard("Employee")
            Call CheckRestriction_ADAndEmail()

            ctrEmployeeEmailBrowse.Lock_Mode = True
        End If

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objBase As Control = Nothing
        Dim objMessage As MessageObject = New MessageObject



        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
            Dim lstReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo"), DropDownList)
            Dim lstHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHOD"), DropDownList)
            Dim lstPositionType = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
            Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)

            Dim cexJoinedDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexJoinedDate"), AjaxControlToolkit.CalendarExtender)
            Dim cexBuildingCard As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexBuildingCard"), AjaxControlToolkit.CalendarExtender)
            Dim cexEmpCard As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexEmpCard"), AjaxControlToolkit.CalendarExtender)
            cexJoinedDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
            If cexBuildingCard IsNot Nothing Then cexBuildingCard.Format = GeneralManager.GetDateTimeEntryFormatConfig
            If cexEmpCard IsNot Nothing Then cexEmpCard.Format = GeneralManager.GetDateTimeEntryFormatConfig

            Dim revPseudoID As RegularExpressionValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("revPseudoID"), RegularExpressionValidator)
            revPseudoID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
            Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
            Dim ctrEmployeeLockerBrowse As EmployeeLockerBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeLockerBrowse"), EmployeeLockerBrowse)

            Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
            Dim pnlAutoCreateAccount As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlAutoCreateAccount"), Panel)
            Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
            Dim GvwApplication As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("GvwApplication"), GridView)
            Dim gvwItemITHD As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("gvwItemITHD"), GridView)
            Dim gvwItemHRADM As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("gvwItemHRADM"), GridView)
            Dim gvwItemCORSEC As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("gvwItemCORSEC"), GridView)
            Dim lblItemIT As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("lblItemIT"), Label)
            Dim lblItemHRADM As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("lblItemHRADM"), Label)
            Dim lblItemCORSEC As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpItem").FindControl("lblItemCORSEC"), Label)
            objBase = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail"), Control)

            Dim gvwOutstanding As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("gvwOutstanding"), GridView)
            Dim lblOutstanding As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("lblOutstanding"), Label)
            Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)

            GvwApplication.DataBind()
            GvwApplication.Enabled = True
            gvwItemITHD.Enabled = True
            gvwItemHRADM.Enabled = True
            gvwItemCORSEC.Enabled = True
            gvwOutstanding.Enabled = True

            ctrEmployeeEmailBrowse.Employee_ID = txtEmployeeID.Text
            ctrEmployeeEmailBrowse.SetEmployeeID()
            ctrEmployeeLockerBrowse.Employee_ID = txtEmployeeID.Text
            ctrEmployeeLockerBrowse.SetEmployeeID()
            txtOrgStruct_OnValueChanged()
            Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
            If txtOrgStruct.Value <> "" Then
                lstOrgStruct_SelectedIndexChanged(Me, Nothing)
                txtDepartment_OnValueChanged()
            End If
            txtHOD_OnValueChanged()
            txtEmpGroup_OnValueChanged()
            txtExtNumber_OnValueChanged()
            txtLocationMaster_OnValueChanged()
            txtPositionType_OnValueChanged()
            lstPositionType_SelectedIndexChanged(lstPositionType, Nothing)
            txtReportingTo_OnValueChanged()
            txtReportingToSec_OnValueChanged()
            txtResignationEmail_OnValueChanged()
            txtRequiredEmail_OnValueChanged()

            Dim cexPhysicalLastDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexPhysicalLastDate"), AjaxControlToolkit.CalendarExtender)
            cexPhysicalLastDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
            Dim cexOfficialLastDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexOfficialLastDate"), AjaxControlToolkit.CalendarExtender)
            cexOfficialLastDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

            pnlAutoCreateAccount.Visible = False


            Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
            Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
            Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)
            If txtTransferSequence.Value = "" Then
                pnlTransfer.Visible = False
                SetTransferButton(False)
                btnTransferDepartment.Visible = True
                btnTransferDepartment.CssClass = "cssButton"
                Call CheckRestriction_EditMode_TransferDepartmentButton()
            Else
                Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
                Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferSave"), Button)
                Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)
                Dim btnTransferCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferCancel"), Button)
                pnlTransfer.Visible = True
                SetTransferButton(True)
                btnTransferCancel.Visible = False
                btnTransferSave.Visible = False
                btnTransferDelete.Visible = False
                btnTransferDepartment.Visible = False
                btnTransferDepartment.CssClass = "cssButton"
                txtTransferExtNumber_OnValueChanged()
            End If

            Dim txtCommencementDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCommencementDate"), TextBox)
            Dim lblCommencementDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblCommencementDate"), Label)
            If txtCommencementDate.Text = "" Then
                txtCommencementDate.Visible = False
                lblCommencementDate.Visible = False
            Else
                txtCommencementDate.Visible = True
                lblCommencementDate.Visible = True
            End If
            '--- Disable transfer for inactive, pending status, resigned employee
            Dim lstStatus As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
            'If lstStatus.SelectedValue = GeneralManager.GetStatusInactive Or lstStatus.SelectedValue = GeneralManager.GetStatusPending Then
            If lstStatus.SelectedValue <> GeneralManager.GetStatusActive Or txtOfficialLastDate.Text <> "" Then
                btnTransferDepartment.Visible = False
                btnTransferDepartment.CssClass = "cssButton"
                btnUAMAccess.Visible = False
            End If


            If lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusRejected Then
                Dim lblReviewRemarksValue As Label = CType(frmEmployee.FindControl("lblReviewRemarksValue"), Label)
                Dim txtReviewRemarks As TextBox = CType(frmEmployee.FindControl("txtReviewRemarks"), TextBox)
                Dim objEmployee As Employee = EmployeeManager.GetLastEmployeeAction(txtEmployeeID.Text, GeneralManager.GetEmployeeActionRejected, objMessage)
                If objEmployee IsNot Nothing Then
                    lblReviewRemarksValue.Text = objEmployee.Action_Remarks
                    txtReviewRemarks.Text = objEmployee.Action_Remarks
                    CheckRestriction_EditMode_AllButton()
                End If
            End If

            Dim lstUAMSystemCode As List(Of String) = New List(Of String)
            Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
            lstUAMSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "StandardUserBrowse.aspx", objMessage)
            For j = 0 To lstUAMSystemCode.Count - 1
                Dim strUAMSystemCode As String = ""
                strUAMSystemCode = lstUAMSystemCode.Item(j)
                Dim objStandardUser As StandardUser = Nothing
                Dim objStandardUserTemp As StandardUser = Nothing
                Dim objUser As StandardUser = Nothing
                objStandardUser = StandardUserManager.GetUserGroup(strUAMSystemCode, "", txtEmployeeID.Text, GeneralManager.GetGroupRequester, objMessage)
                objStandardUserTemp = StandardUserManager.GetUserGroup(strUAMSystemCode, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, GeneralManager.GetGroupRequester, objMessage)
                If objStandardUser IsNot Nothing Or objStandardUserTemp IsNot Nothing Then
                    btnUAMAccess.CommandArgument = "Revoke"
                    btnUAMAccess.Text = Resources.Caption.RevokeUAMAccess
                    If objStandardUser IsNot Nothing Then
                        objUser = StandardUserManager.GetUser(strUAMSystemCode, "", txtEmployeeID.Text, objMessage)
                        If objUser IsNot Nothing Then
                            If objUser.Status = GeneralManager.GetStatusInactive Then
                                btnUAMAccess.CommandArgument = "Grant"
                                btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess
                            End If
                        End If
                    End If
                    If objStandardUserTemp IsNot Nothing Then
                        objUser = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)
                        If objUser IsNot Nothing Then
                            If objUser.Status = GeneralManager.GetStatusInactive Then
                                btnUAMAccess.CommandArgument = "Grant"
                                btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess
                            End If
                        End If
                    End If
                Else
                    btnUAMAccess.CommandArgument = "Grant"
                    btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess
                    'chkUAM.Checked = True
                    Exit For
                End If
            Next
            ConfirmationUamAccessMessage()
            chkResignationEmail_Changed()
            chkRequiredEmail_CheckedChanged()
            Dim pnlLockerBrowse As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLockerBrowse"), Panel)
            If Not pnlLockerBrowse Is Nothing Then
                If GeneralManager.GetLockerModuleVisibility Then
                    pnlLockerBrowse.Visible = True
                Else
                    pnlLockerBrowse.Visible = False
                End If
            End If

            If GeneralManager.GetEmployeeLocationMaster Then
                Dim lstLocationMaster As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMaster"), DropDownList)
                Dim lblLocationValue As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblLocationValue"), Label)
                lblLocationValue.Text = lstLocationMaster.SelectedItem.Text
            End If
            Dim lstBankAccountBankCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstBank_Account_Bank_Code"), DropDownList)
            Dim lstBankAccountBranchCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstBank_Account_Branch_Code"), DropDownList)
            Dim txtBank_Account_BranchCodeValue As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_BranchCodeValue"), HiddenField)
            Dim txtBank_Account_ACHBranchCodeValue As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_ACHBranchCodeValue"), HiddenField)
            If txtBank_Account_BranchCodeValue.Value <> "" And lstBankAccountBankCode.Items.FindByValue(txtBank_Account_BranchCodeValue.Value) IsNot Nothing Then
                lstBankAccountBankCode.SelectedValue = txtBank_Account_BranchCodeValue.Value
                lstBankAccountBankCode_SelectedIndexChanged(lstBankAccountBankCode, Nothing)
                If txtBank_Account_ACHBranchCodeValue.Value <> "" And lstBankAccountBranchCode.Items.FindByValue(txtBank_Account_ACHBranchCodeValue.Value) IsNot Nothing Then
                    lstBankAccountBranchCode.SelectedValue = txtBank_Account_ACHBranchCodeValue.Value
                    lstBankAccountBranchCode_SelectedIndexChanged()
                End If
            End If

            lstTransferDepartment.DataBind()

            GeneralManager.SetViewMode(Me)

        Else '--- NEW

            '--- Control Declarations
            Dim revEmployeeID As RegularExpressionValidator = CType(frmEmployee.FindControl("revEmployeeID"), RegularExpressionValidator)
            Dim rfvEmployeeID As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvEmployeeID"), RequiredFieldValidator)
            'Dim lblAuto As Label = CType(frmEmployee.FindControl("lblAuto"), Label)
            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("txtEmployeeID"), TextBox)
            Dim cexJoinedDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("cexJoinedDate"), AjaxControlToolkit.CalendarExtender)
            Dim cexBuildingCard As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("cexBuildingCard"), AjaxControlToolkit.CalendarExtender)
            Dim cexEmpCard As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("cexEmpCard"), AjaxControlToolkit.CalendarExtender)
            Dim revPseudoID As RegularExpressionValidator = CType(frmEmployee.FindControl("revPseudoID"), RegularExpressionValidator)
            revPseudoID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
            Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
            Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("lstStatusCode"), DropDownList)
            Dim pnlAutoCreateAccount As Panel = CType(frmEmployee.FindControl("pnlAutoCreateAccount"), Panel)
            Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("btnUAMAccess"), Button)

            objBase = frmEmployee

            '--- Set expression
            cexJoinedDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
            If cexBuildingCard IsNot Nothing Then cexBuildingCard.Format = GeneralManager.GetDateTimeEntryFormatConfig
            If cexEmpCard IsNot Nothing Then cexEmpCard.Format = GeneralManager.GetDateTimeEntryFormatConfig

            revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
            ctrEmployeeEmailBrowse.Employee_ID = txtEmployeeID.Text
            ctrEmployeeEmailBrowse.SetEmployeeID()
            If (GeneralManager.GetIsAutoNumberUserHeadConfig) Then
                txtEmployeeID.CssClass = "form-control input cssTextBoxReadOnly"
                txtEmployeeID.ReadOnly = True
                rfvEmployeeID.Visible = False
                'lblAuto.Visible = True
            End If

            If GeneralManager.GetEmployeeReview = GeneralManager.GetYesCode Then

                If (UserManager.GetIsRestrictedAccess("EMHD030", True)) Then
                    lstStatusCode.SelectedValue = GeneralManager.GetEmployeeStatusPendingReview
                Else
                    lstStatusCode.SelectedValue = GeneralManager.GetStatusPending
                End If

            Else
                lstStatusCode.SelectedValue = GeneralManager.GetStatusPending
            End If

            pnlAutoCreateAccount.Visible = False
            'pnlAutoCreateUAM.Visible = False 

        End If 'end of CurrentMode

        'hide or show employee group
        Dim trEmpGroup As HtmlControl = CType(objBase.FindControl("trEmpGroup"), HtmlControl)
        Dim rfvEmpGroup As RequiredFieldValidator = CType(objBase.FindControl("rfvEmpGroup"), RequiredFieldValidator)

        If String.IsNullOrEmpty(GeneralManager.Items("EMPLOYEE_GROUP")) Then
            trEmpGroup.Visible = False
            rfvEmpGroup.Enabled = False
        End If

        ' hide or show Bank Account No
        Dim trBankAccountNo As HtmlControl = CType(objBase.FindControl("trBankAccountNo"), HtmlControl)
        Dim rfvBankAccountNo As RequiredFieldValidator = CType(objBase.FindControl("rfvBank_Account_No"), RequiredFieldValidator)
        Dim objHRGroup As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)

        If String.IsNullOrEmpty(GeneralManager.Items("EMPLOYEE_BANK_ACCOUNT_NO")) Or objHRGroup Is Nothing Then
            trBankAccountNo.Visible = False
            rfvBankAccountNo.Enabled = False
        Else
            If GeneralManager.Items("EMPLOYEE_BANK_ACCOUNT_NO") <> GeneralManager.GetYesCode Then
                trBankAccountNo.Visible = False
                rfvBankAccountNo.Enabled = False
            End If
        End If
        rfvBankAccountNo.Enabled = False


        ' hide or show Bank Account Bank Code
        Dim trBankAccountBankCode As HtmlControl = CType(objBase.FindControl("trBankAccountBankCode"), HtmlControl)
        Dim trBankAccountStatus As HtmlControl = CType(objBase.FindControl("trBankAccountStatus"), HtmlControl)
        Dim rfvBank_Account_BankCode As RequiredFieldValidator = CType(objBase.FindControl("rfvBank_Account_BankCode"), RequiredFieldValidator)
        Dim pnlBankAccountDetails As Panel = CType(objBase.FindControl("pnlBankAccountDetails"), Panel)


        If GeneralManager.GetEmployeeBankAccountBankCode <> GeneralManager.GetYesCode Or objHRGroup Is Nothing Then
            trBankAccountBankCode.Visible = False
            rfvBank_Account_BankCode.Enabled = False
            pnlBankAccountDetails.Visible = False
        End If
        rfvBank_Account_BankCode.Enabled = False

        If Not (GeneralManager.GetUAMSiteName().ToUpper = "UAM SG") And HttpContext.Current.Request.ServerVariables("SERVER_NAME") <> "localhost" Then
            'only singapore instances or SIT
            trBankAccountStatus.Visible = False
        End If

        ' hide or show Bank Account Branch Code
        Dim trBankAccountBranchCode As HtmlControl = CType(objBase.FindControl("trBankAccountBranchCode"), HtmlControl)
        Dim rfvBank_Account_BranchCode As RequiredFieldValidator = CType(objBase.FindControl("rfvBank_Account_BranchCode"), RequiredFieldValidator)
        Dim pnlBankBranchAccountDetails As Panel = CType(objBase.FindControl("pnlBankBranchAccountDetails"), Panel)

        If GeneralManager.GetEmployeeBankAccountBranchCode <> GeneralManager.GetYesCode Or objHRGroup Is Nothing Then
            trBankAccountBranchCode.Visible = False
            rfvBank_Account_BranchCode.Enabled = False
            pnlBankBranchAccountDetails.Visible = False
        End If
        rfvBank_Account_BranchCode.Enabled = False

        'hide or show employee (dropdown/textbox)
        Dim pnlLocation As Panel = CType(objBase.FindControl("pnlLocation"), Panel)
        Dim pnlLocationWithMaster As Panel = CType(objBase.FindControl("pnlLocationWithMaster"), Panel)
        Dim rfvLocation As RequiredFieldValidator = CType(pnlLocation.FindControl("rfvLocation"), RequiredFieldValidator)
        Dim rfvLocationMaster As RequiredFieldValidator = CType(pnlLocationWithMaster.FindControl("rfvLocationMaster"), RequiredFieldValidator)

        If GeneralManager.GetEmployeeLocationMaster Then
            pnlLocation.Visible = False
            pnlLocationWithMaster.Visible = True
            rfvLocation.Enabled = False
            rfvLocationMaster.Enabled = True
        Else
            pnlLocation.Visible = True
            pnlLocationWithMaster.Visible = False
            rfvLocation.Enabled = True
            rfvLocationMaster.Enabled = False
        End If




    End Sub

    Private Sub SetUserControlSettingAndData()
        Dim ucBuildingCard As Card = Nothing
        Dim ucEmpCard As Card = Nothing

        If frmEmployee.CurrentMode = FormViewMode.Edit Then
            ucBuildingCard = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucBuildingCard"), Card)
            ucEmpCard = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucEmpCard"), Card)
        Else
            ucBuildingCard = CType(frmEmployee.FindControl("ucBuildingCard"), Card)
            ucEmpCard = CType(frmEmployee.FindControl("ucEmpCard"), Card)
        End If

        If frmEmployee.CurrentMode = FormViewMode.Edit Then
            Dim objEmp As Employee = frmEmployee.DataItem
            ucBuildingCard.Card_Value = objEmp.Building_Card
            ucBuildingCard.Date_Value = objEmp.BuildingCard_HandoverDate
            ucBuildingCard.Item_ID = objEmp.BuildingCard_AssetID

            ucEmpCard.Card_Value = objEmp.Employee_Card
            ucEmpCard.Date_Value = objEmp.EmployeeCard_HandoverDate
            ucEmpCard.Item_ID = objEmp.EmployeeCard_AssetID
        End If

        If GeneralManager.HasLinkWithAMS Then
            Dim dt As DataTable = GetAssets()
            ucBuildingCard.Data_Source = dt
            ucBuildingCard.VCE_PopupPosition = AjaxControlToolkit.ValidatorCalloutPosition.TopRight
            ucBuildingCard.Card_Type = GeneralManager.GetBuildingAccessCardCode

            ucEmpCard.Data_Source = dt
            ucEmpCard.VCE_PopupPosition = AjaxControlToolkit.ValidatorCalloutPosition.TopRight
            ucEmpCard.Card_Type = GeneralManager.GetEmployeeCardCode
        End If

    End Sub
#End Region

#Region "Item Inserting, Updating, Deleting"

    Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmEmployee.ItemInserting



        Dim txtSaveNew As HiddenField = CType(frmEmployee.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("lstStatusCode"), DropDownList)
        Dim lstPositionType As DropDownList = CType(frmEmployee.FindControl("lstPositionType"), DropDownList)
        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("lstOrgStruct"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("lstDepartment"), DropDownList)
        Dim lstReportingTo As DropDownList = CType(frmEmployee.FindControl("lstReportingTo"), DropDownList)
        Dim lstReportingTo_Sec As DropDownList = CType(frmEmployee.FindControl("lstReportingTo_Sec"), DropDownList)
        Dim lstHOD As DropDownList = CType(frmEmployee.FindControl("lstHOD"), DropDownList)
        Dim lstEmpGroup As DropDownList = CType(frmEmployee.FindControl("lstEmpGroup"), DropDownList)
        Dim txtPseudoID As TextBox = CType(frmEmployee.FindControl("txtPseudoID"), TextBox)
        Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("txtADAccount"), TextBox)
        Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
        Dim lstCompanyMaster As List(Of RCS) = New List(Of RCS)
        Dim objMessage As MessageObject = New MessageObject()
        Dim objEmployeeCompany As OrgStruct = Nothing
        Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("lstExtNumber"), DropDownList)
        Dim txtDIDNumber As TextBox = CType(frmEmployee.FindControl("txtDIDNumber"), TextBox)
        Dim txtMobilePhone As TextBox = CType(frmEmployee.FindControl("txtMobilePhone"), TextBox)
        Dim objMaster As Master = New Master()
        Dim objEmployee As Employee = New Employee()
        Dim objExistingEmployee As Employee = New Employee()

        Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("txtEmployeeName"), TextBox)
        Dim txtAlias_Name As TextBox = CType(frmEmployee.FindControl("txtAlias_Name"), TextBox)
        Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("txtBank_Account_Name"), TextBox)
        Dim txtBank_Account_No As TextBox = CType(frmEmployee.FindControl("txtBank_Account_No"), TextBox)
        Dim txtBank_Account_BankCode As HiddenField = CType(frmEmployee.FindControl("txtBank_Account_Bank_Code"), HiddenField)
        Dim txtBank_Account_BranchCode As HiddenField = CType(frmEmployee.FindControl("txtBank_Account_Branch_Code"), HiddenField)
        Dim txtBank_Account_ACHBranch_Code As Label = CType(frmEmployee.FindControl("txtBank_Account_ACHBranch_Code"), Label)

        Dim txtDesignation As TextBox = CType(frmEmployee.FindControl("txtDesignation"), TextBox)
        Dim txtLocation As TextBox = CType(frmEmployee.FindControl("txtLocation"), TextBox)
        Dim lstLocationMaster As DropDownList = CType(frmEmployee.FindControl("lstLocationMaster"), DropDownList)
        Dim txtRemarks As TextBox = CType(frmEmployee.FindControl("txtRemarks"), TextBox)
        Dim ucBuildingCard As Card = CType(frmEmployee.FindControl("ucBuildingCard"), Card)
        'Dim txtBuildingCardHandoverDate As TextBox = CType(frmEmployee.FindControl("txtBuildingCardHandoverDate"), TextBox)
        'Dim txtBuildingCardAssetID As HiddenField = CType(frmEmployee.FindControl("txtBuildingCardAssetID"), HiddenField)
        Dim ucEmpCard As Card = CType(frmEmployee.FindControl("ucEmpCard"), Card)
        'Dim txtEmpCardHandoverDate As TextBox = CType(frmEmployee.FindControl("txtEmpCardHandoverDate"), TextBox)
        'Dim txtEmpCardAssetID As HiddenField = CType(frmEmployee.FindControl("txtEmpCardAssetID"), HiddenField)
        Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("txtJoinedDate"), TextBox)
        Dim chkRequiredEmail As CheckBox = CType(frmEmployee.FindControl("chkRequiredEmail"), CheckBox)

        Dim chkSilentUpdate As CheckBox = CType(frmEmployee.FindControl("chkSilentUpdate"), CheckBox)

        If (chkSilentUpdate.Checked) Then
            objEmployee.Email_Notify = "N"
        End If

        objEmployeeCompany = OrgStructManager.GetOrgStruct(lstOrgStruct.SelectedValue, objMessage)
        If objEmployeeCompany Is Nothing Then
            objEmployeeCompany = New OrgStruct
            objEmployeeCompany.Email_Notification = "Y"
        End If
        If txtPseudoID.Text <> "" Then
            Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployeesByPseudoID(txtPseudoID.Text, objMessage)
            If lstEmployee.Count > 0 Then
                Call ShowPopupMessage(Resources.Message.DuplicationRecordPseudoID, "W")
                e.Cancel = True
                Exit Sub
            End If
        End If

        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("txtEmployeeID"), TextBox)
        Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        ctrEmployeeEmailBrowse.Employee_ID = txtEmployeeID.Text

        If txtADAccount.Text <> "" Then
            If ADServerManager.ValidateADUser(txtADAccount.Text, objMessage) = False Then
                If objMessage.MsgCode <> "" Then
                    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
                Else
                    Call ShowPopupMessage(Resources.HDPMessage.InvalidUserID, "E")
                End If
                Exit Sub
            End If
        End If

        If GeneralManager.GetCheckValidEmailSetting = 1 Then
            Dim isEmailValid As Boolean = ctrEmployeeEmailBrowse.IsValidEmailInServer()
            If isEmailValid = False Then
                Call ShowPopupMessage(Resources.Message.RegularExpressionValidatorEmail, "E")
                e.Cancel = True
                Exit Sub
            End If
        End If

        'If (txtBank_Account_Name.Text <> "" Or txtBank_Account_No.Text <> "" Or txtBank_Account_BranchCode.Value <> "" Or txtBank_Account_BankCode.Value <> "") Then
        '    If (txtBank_Account_Name.Text = "" Or txtBank_Account_No.Text = "" Or txtBank_Account_BranchCode.Value = "" Or txtBank_Account_BankCode.Value = "") Then
        '        Call ShowPopupMessage("Incomplete Bank Account Info", "W")
        '        e.Cancel = True
        '        Exit Sub
        '    End If
        'End If

        txtSaveNew.Value = e.CommandArgument

        objExistingEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

        Dim ls_email As List(Of Employee) = ctrEmployeeEmailBrowse.SaveEmails()

        For Each email As Employee In ls_email
            Dim em As New EmployeeEmails
            em.Email = email.Email
            em.Primary = IIf(email.Primary = "Y", True, False)
            objEmployee.EmployeeEmailList.Add(em)
        Next


        objEmployee.Action = "INSERT"
        objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
        objEmployee.Employee_ID = txtEmployeeID.Text
        objEmployee.Employee_Name = txtEmployeeName.Text
        objEmployee.Alias_Name = txtAlias_Name.Text
        objEmployee.Bank_Account_Name = txtBank_Account_Name.Text
        objEmployee.Bank_Account_No = txtBank_Account_No.Text
        objEmployee.Bank_Account_BranchCode = txtBank_Account_BranchCode.Value
        objEmployee.Bank_Account_BankCode = txtBank_Account_BankCode.Value
        objEmployee.Bank_Account_ACHBranchCode = txtBank_Account_ACHBranch_Code.Text
        objEmployee.OrgStruct_Code = lstOrgStruct.SelectedValue
        objEmployee.OrgStruct_Short_Name = lstOrgStruct.SelectedItem.Text
        objEmployee.Designation = txtDesignation.Text
        objEmployee.Ext_Number = lstExtNumber.SelectedValue
        objEmployee.DID_Number = txtDIDNumber.Text
        objEmployee.Phone_Number = txtMobilePhone.Text
        objEmployee.Department_Code = lstDepartment.SelectedValue
        objEmployee.Department_Desc = lstDepartment.SelectedItem.Text
        objEmployee.PositionType_Code = lstPositionType.SelectedValue
        objEmployee.PositionType_Desc = lstPositionType.SelectedItem.Text
        objEmployee.AD_Account = txtADAccount.Text
        objEmployee.ReportingTo_ID = lstReportingTo.SelectedValue
        objEmployee.ReportingTo_Name = lstReportingTo.SelectedItem.Text

        If lstReportingTo_Sec IsNot Nothing Then
            objEmployee.ReportingToSec_ID = lstReportingTo_Sec.SelectedValue
            objEmployee.ReportingToSec_Name = lstReportingTo_Sec.SelectedItem.Text
        Else
            objEmployee.ReportingToSec_ID = String.Empty
            objEmployee.ReportingToSec_Name = String.Empty
        End If

        objEmployee.HOD_ID = lstHOD.SelectedValue
        objEmployee.HOD_Name = lstHOD.SelectedItem.Text
        objEmployee.Employee_Group = lstEmpGroup.SelectedValue
        If GeneralManager.GetEmployeeLocationMaster Then
            objEmployee.Location = lstLocationMaster.SelectedItem.Text
        Else
            objEmployee.Location = txtLocation.Text
        End If
        objEmployee.Location_Code = lstLocationMaster.SelectedValue
        objEmployee.Remarks = txtRemarks.Text
        If ucBuildingCard IsNot Nothing Then
            objEmployee.Building_Card = ucBuildingCard.Card_Value
            objEmployee.BuildingCard_HandoverDate = ucBuildingCard.Date_Value
            objEmployee.BuildingCard_AssetID = ucBuildingCard.Item_ID
        End If
        'If txtBuildingCardHandoverDate IsNot Nothing Then objEmployee.BuildingCard_HandoverDate = txtBuildingCardHandoverDate.Text
        'If txtBuildingCardAssetID IsNot Nothing Then objEmployee.BuildingCard_AssetID = txtBuildingCardAssetID.Value
        If ucEmpCard IsNot Nothing Then
            objEmployee.Employee_Card = ucEmpCard.Card_Value
            objEmployee.EmployeeCard_HandoverDate = ucEmpCard.Date_Value
            objEmployee.EmployeeCard_AssetID = ucEmpCard.Item_ID
        End If
        'If txtEmpCardHandoverDate IsNot Nothing Then objEmployee.EmployeeCard_HandoverDate = txtEmpCardHandoverDate.Text
        'If txtEmpCardAssetID IsNot Nothing Then objEmployee.EmployeeCard_AssetID = txtEmpCardAssetID.Value


        If Not chkRequiredEmail.Checked Then
            objEmployee.Required_Email = GeneralManager.GetNoCode
        Else
            objEmployee.Required_Email = GeneralManager.GetYesCode
        End If

        objEmployee.Status = lstStatusCode.SelectedValue

        If lstStatusCode.SelectedValue = GeneralManager.GetStatusPending And
           (GeneralManager.GetAdminMandatory = "0" Or lstExtNumber.SelectedValue <> "") And
           (GeneralManager.GetITMandatory = "0" Or (ctrEmployeeEmailBrowse.EmailCount > 0 And txtADAccount.Text <> "")) Then
            objEmployee.Status = GeneralManager.GetStatusActive
            objEmployee.Status_Desc = "Active"
        End If


        objMaster = MasterManager.GetMaster(e.Values("Status"), "SYSEMPLOYEEHEADSTATUS", objMessage)
        objEmployee.Status_Desc = objMaster.Description
        objEmployee.Joined_Date = txtJoinedDate.Text

        objEmployee.BankAccount_Status = ""

        If (GeneralManager.GetUAMSiteName().ToUpper = "UAM SG") Then
            'only singapore instances or SIT
            If (objEmployee.Bank_Account_Name <> "" And objEmployee.Bank_Account_No <> "" And objEmployee.Bank_Account_BankCode <> "" And objEmployee.Bank_Account_BranchCode <> "") Then
                objEmployee.BankAccount_Status = "P"
            End If
        End If


        ''''''''''''''''''''''Insert to DB
        objMessage = New MessageObject()
        objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(objEmployee, objExistingEmployee)
        ''''''''''''''''''''''

        If (objMessage.MsgCode = "") Then
            If (txtSaveNew.Value = "SaveNew") Then
                Call btnAddNewEmployee_Click()
            Else
                Response.Redirect("EmployeeEntry.aspx?id=" & objMessage.ReturnKey)
            End If

        Else
            If (objMessage.MsgType = "W") Then '--- Duplication of Record
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            Else '--- Other Errors
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            End If
        End If



    End Sub

    Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmEmployee.ItemUpdating



        AssignDefaultSys_CheckBox()

        Dim txtSaveNew As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
        Dim lstPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
        Dim lstReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo"), DropDownList)
        Dim lstReportingTo_Sec As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo_Sec"), DropDownList)

        Dim lstHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHOD"), DropDownList)
        Dim lstEmpGroup As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstEmpGroup"), DropDownList)
        Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
        Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
        Dim txtDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDIDNumber"), TextBox)
        Dim txtMobilePhone As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtMobilePhone"), TextBox)
        Dim objMaster As Master = New Master()
        Dim objEmployee As Employee = New Employee()
        Dim objExistingEmployee As Employee = New Employee()


        Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
        Dim txtAlias_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtAlias_Name"), TextBox)

        Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name"), TextBox)
        Dim txtBank_Account_Name_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name_Default"), HiddenField)

        Dim txtBank_Account_No As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_No"), TextBox)
        Dim txtBank_Account_No_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_No_Default"), HiddenField)

        Dim txtBank_Account_BankCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Bank_Code"), HiddenField)
        Dim txtBank_Account_BranchCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Branch_Code"), HiddenField)

        Dim txtBank_Account_BankCode_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Bank_Code_Default"), HiddenField)
        Dim txtBank_Account_BranchCode_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Branch_Code_Default"), HiddenField)


        Dim txtBank_Account_ACHBranch_Code As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_ACHBranch_Code"), Label)

        Dim txtDesignation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDesignation"), TextBox)
        Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
        Dim lstLocationMaster As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMaster"), DropDownList)
        Dim txtRemarks As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtRemarks"), TextBox)
        Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)
        ' Dim lstResignationEmail As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstResignationEmail"), DropDownList)
        Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)
        Dim ucBuildingCard As Card = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucBuildingCard"), Card)
        'Dim txtBuildingCardHandoverDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBuildingCardHandoverDate"), TextBox)
        'Dim txtBuildingCardAssetID As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBuildingCardAssetID"), HiddenField)
        Dim ucEmpCard As Card = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucEmpCard"), Card)
        'Dim txtEmpCardHandoverDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmpCardHandoverDate"), TextBox)
        'Dim txtEmpCardAssetID As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmpCardAssetID"), HiddenField)
        Dim chkRequiredEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRequiredEmail"), CheckBox)


        Dim objMessage As MessageObject = New MessageObject
        Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtPseudoID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPseudoID"), TextBox)

        Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
        Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
        Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
        Dim chkEPortal As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkEPortal"), CheckBox)
        Dim chkOAS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkOAS"), CheckBox)

        Dim chkSilentUpdate As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkSilentUpdate"), CheckBox)


        'If (txtBank_Account_Name.Text <> "" Or txtBank_Account_No.Text <> "" Or txtBank_Account_BranchCode.Value <> "" Or txtBank_Account_BankCode.Value <> "") Then
        '    If (txtBank_Account_Name.Text = "" Or txtBank_Account_No.Text = "" Or txtBank_Account_BranchCode.Value = "" Or txtBank_Account_BankCode.Value = "") Then
        '        Call ShowPopupMessage("Incomplete Bank Account Info", "W")
        '        e.Cancel = True
        '        Exit Sub
        '    End If
        'End If

        ''''store value
        objExistingEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

        If (chkSilentUpdate.Checked) Then
            objEmployee.Email_Notify = "N"
        End If

        If objExistingEmployee Is Nothing Then objExistingEmployee = New Employee

        objEmployee.Action = "UPDATE"
        objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
        objEmployee.Employee_ID = txtEmployeeID.Text
        objEmployee.Employee_Name = txtEmployeeName.Text
        objEmployee.Alias_Name = txtAlias_Name.Text
        objEmployee.Bank_Account_Name = txtBank_Account_Name.Text
        objEmployee.Bank_Account_No = txtBank_Account_No.Text
        objEmployee.Bank_Account_BankCode = txtBank_Account_BankCode.Value
        objEmployee.Bank_Account_BranchCode = txtBank_Account_BranchCode.Value
        objEmployee.Bank_Account_ACHBranchCode = txtBank_Account_ACHBranch_Code.Text
        objEmployee.OrgStruct_Code = lstOrgStruct.SelectedValue
        objEmployee.OrgStruct_Short_Name = lstOrgStruct.SelectedItem.Text
        objEmployee.Designation = txtDesignation.Text
        objEmployee.Ext_Number = lstExtNumber.SelectedValue
        objEmployee.DID_Number = txtDIDNumber.Text
        objEmployee.Phone_Number = txtMobilePhone.Text
        objEmployee.Department_Code = lstDepartment.SelectedValue
        objEmployee.Department_Desc = lstDepartment.SelectedItem.Text
        objEmployee.PositionType_Code = lstPositionType.SelectedValue
        objEmployee.PositionType_Desc = lstPositionType.SelectedItem.Text
        objEmployee.AD_Account = txtADAccount.Text
        objEmployee.ReportingTo_ID = lstReportingTo.SelectedValue
        objEmployee.ReportingTo_Name = lstReportingTo.SelectedItem.Text

        If lstReportingTo_Sec IsNot Nothing Then
            objEmployee.ReportingToSec_ID = lstReportingTo_Sec.SelectedValue
            objEmployee.ReportingToSec_Name = lstReportingTo_Sec.SelectedItem.Text
        Else
            objEmployee.ReportingToSec_ID = objExistingEmployee.ReportingToSec_ID
            objEmployee.ReportingToSec_Name = objExistingEmployee.ReportingToSec_Name
        End If

        objEmployee.HOD_ID = lstHOD.SelectedValue
        objEmployee.HOD_Name = lstHOD.SelectedItem.Text
        objEmployee.Employee_Group = lstEmpGroup.SelectedValue
        If GeneralManager.GetEmployeeLocationMaster Then
            objEmployee.Location = lstLocationMaster.SelectedItem.Text
        Else
            objEmployee.Location = txtLocation.Text
        End If

        objEmployee.Location_Code = lstLocationMaster.SelectedValue
        objEmployee.Remarks = txtRemarks.Text
        If ucBuildingCard IsNot Nothing Then
            objEmployee.Building_Card = ucBuildingCard.Card_Value
            objEmployee.BuildingCard_HandoverDate = ucBuildingCard.Date_Value
            objEmployee.BuildingCard_AssetID = ucBuildingCard.Item_ID
        End If
        'If txtBuildingCardHandoverDate IsNot Nothing Then objEmployee.BuildingCard_HandoverDate = txtBuildingCardHandoverDate.Text
        'If txtBuildingCardAssetID IsNot Nothing Then objEmployee.BuildingCard_AssetID = txtBuildingCardAssetID.Value
        If ucEmpCard IsNot Nothing Then
            objEmployee.Employee_Card = ucEmpCard.Card_Value
            objEmployee.EmployeeCard_HandoverDate = ucEmpCard.Date_Value
            objEmployee.EmployeeCard_AssetID = ucEmpCard.Item_ID
        End If
        'If txtEmpCardHandoverDate IsNot Nothing Then objEmployee.EmployeeCard_HandoverDate = txtEmpCardHandoverDate.Text
        'If txtEmpCardAssetID IsNot Nothing Then objEmployee.EmployeeCard_AssetID = txtEmpCardAssetID.Value
        objEmployee.Status = lstStatusCode.SelectedValue
        objEmployee.Status_Desc = lstStatusCode.Text
        objEmployee.Joined_Date = txtJoinedDate.Text
        objEmployee.PhysicalLast_Date = txtPhysicalLastDate.Text
        objEmployee.OfficialLast_Date = txtOfficialLastDate.Text

        If lstStatusCode.SelectedValue = GeneralManager.GetStatusPending And
           (GeneralManager.GetAdminMandatory = "0" Or lstExtNumber.SelectedValue <> "") And
           (GeneralManager.GetITMandatory = "0" Or (ctrEmployeeEmailBrowse.EmailCount > 0 And txtADAccount.Text <> "")) Then
            objEmployee.Status = GeneralManager.GetStatusActive
            objEmployee.Status_Desc = "Active"
        ElseIf lstStatusCode.SelectedValue = GeneralManager.GetEmployeeStatusRejected Then
            objEmployee.Status = GeneralManager.GetEmployeeStatusPendingReview
            objEmployee.Status_Desc = ""
        End If


        If objEmployee.PhysicalLast_Date = "" Then
            objEmployee.Enable_Resignation_Email = ""
        ElseIf chkResignationEmail.Checked Then
            objEmployee.Enable_Resignation_Email = GeneralManager.GetYesCode
        ElseIf Not chkResignationEmail.Checked Then
            objEmployee.Enable_Resignation_Email = GeneralManager.GetNoCode
        Else
            objEmployee.Enable_Resignation_Email = ""
        End If
        ''''end store value

        If Not chkRequiredEmail.Checked Then
            objEmployee.Required_Email = GeneralManager.GetNoCode
        Else
            objEmployee.Required_Email = GeneralManager.GetYesCode
        End If

        If txtPseudoID.Text <> "" Then
            Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployeesByPseudoID(txtPseudoID.Text, objMessage)
            If lstEmployee.Count > 0 Then
                For i As Integer = 0 To lstEmployee.Count - 1
                    If lstEmployee(i).Employee_ID <> txtEmployeeID.Text Then
                        e.Cancel = True
                        Call ShowPopupMessage(Resources.Message.DuplicationRecordPseudoID, "W")
                        Exit Sub
                    End If
                Next
            End If
        End If
        txtSaveNew.Value = e.CommandArgument


        If objEmployee.AD_Account <> "" And objExistingEmployee.AD_Account = "" And
          objExistingEmployee.Status = GeneralManager.GetStatusPending And objEmployee.Status = GeneralManager.GetStatusActive And
          GeneralManager.GetADCheckDuplicateSetting = "1" Then

            Dim lstRCSSystemCode As List(Of String) = New List(Of String)
            Dim strRCSSystemCode As String = ""
            Dim intRCSUserID As Integer = 0
            lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "RCSUserBrowse.aspx", objMessage)
            If lstRCSSystemCode.Count > 0 Then
                For i = 0 To lstRCSSystemCode.Count - 1
                    strRCSSystemCode = lstRCSSystemCode.Item(i)
                    intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, txtEmployeeID.Text, objMessage)
                    If intRCSUserID <> 0 Then
                        Dim objRCS As RCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage)
                        If objRCS.User_Name <> "" Then
                            If objRCS.Status_User = True Then
                                e.Cancel = True
                                Call ShowPopupMessage(Resources.RCSMessage.DuplicationRecordADAccount, "W")
                                Exit Sub
                            End If
                        Else
                            e.Cancel = True
                            Call ShowPopupMessage(Resources.RCSMessage.DuplicationRecordADAccount, "W")
                            Exit Sub
                        End If
                    End If
                Next
            End If

        End If

        'If objEmployee.Status = GeneralManager.GetStatusActive Then
        '  Dim objTelpNo As TelephoneNumber = New TelephoneNumber
        '  objTelpNo = TelephoneNumberManager.GetTelephoneNumber(objEmployee.Ext_Number, objMessage)
        '  If objTelpNo.Status = GeneralManager.GetTelephoneExtensionStatusIssued And (objExistingEmployee.Ext_Number <> objEmployee.Ext_Number Or objExistingEmployee.Ext_Number = GeneralManager.GetStatusInactive) Then
        '    Call ShowPopupMessage(Resources.Message.ExtNoInUsed, "W")
        '    e.Cancel = True
        '    Exit Sub
        '  End If
        'End If

        If txtADAccount.Text <> "" And GeneralManager.GetADMandatory = 1 And Not objEmployee.Status = GeneralManager.GetStatusInactive And txtPhysicalLastDate.Text = "" Then
            If Not (GeneralManager.GetConnectionString.Contains("_UAT")) Then
                If ADServerManager.ValidateADUser(txtADAccount.Text, objMessage) = False Then
                    If objMessage.MsgCode <> "" Then
                        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
                    Else
                        Call ShowPopupMessage(Resources.HDPMessage.InvalidUserID, "E")
                    End If
                    e.Cancel = True
                    Exit Sub
                End If
            End If

        End If


        If objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusPending Then
            'lstPositionType_SelectedIndexChanged(Nothing, Nothing)
            If chkRCS.Checked = True Or chkTravel.Checked = True Or chkUAM.Checked = True Or chkEPortal.Checked = True Or chkOAS.Checked = True Then
                If ctrEmployeeEmailBrowse.EmailCount = 0 Then
                    Call ShowPopupMessage(Resources.Message.EmailRequired, "E")
                    e.Cancel = True
                    Exit Sub
                ElseIf txtADAccount.Text = "" And GeneralManager.GetADMandatory = 1 Then
                    Call ShowPopupMessage(Resources.Message.ADAccountRequired, "E")
                    e.Cancel = True
                    Exit Sub
                End If
            End If
        End If


        If objEmployee.Status = GeneralManager.GetStatusInactive And objExistingEmployee.Status = GeneralManager.GetStatusActive Then


            Dim obj_ReportingTo = EmployeeManager.GetEmployees(Nothing, Nothing, Nothing, Nothing, Nothing, GeneralManager.GetStatusActive, objEmployee.Employee_ID, Nothing, Nothing, Nothing, objMessage, Nothing)
            Dim obj_HOD = EmployeeManager.GetEmployees(Nothing, Nothing, Nothing, Nothing, Nothing, GeneralManager.GetStatusActive, Nothing, objEmployee.Employee_ID, Nothing, Nothing, objMessage, Nothing)

            If obj_ReportingTo.Any(Function(emp) emp.Employee_ID <> objEmployee.Employee_ID) Then
                Call ShowPopupMessage("Employee is currently a manager with direct reports. Status cannot be set to inactive.", "W")
                e.Cancel = True
                Exit Sub
            End If


            If obj_HOD.Any(Function(emp) emp.Employee_ID <> objEmployee.Employee_ID) Then
                Call ShowPopupMessage("Employee is currently HOD with direct reports. Status cannot be set to inactive.", "W")
                e.Cancel = True
                Exit Sub
            End If

            If obj_HOD.Any(Function(emp) emp.Employee_ID <> objEmployee.Employee_ID) Then
                Call ShowPopupMessage("Employee is currently HOD with direct reports. Status cannot be set to inactive.", "W")
                e.Cancel = True
                Exit Sub
            End If

            Dim lstActiveSystemAccess As List(Of SystemAccess) = SystemAccessManager.GetActiveSystemAccessS(objEmployee.Employee_ID, objMessage, "")
            lstActiveSystemAccess = lstActiveSystemAccess.Where(Function(sa) sa.ExternalUserStatus = GeneralManager.GetStatusActive).ToList()

            If (lstActiveSystemAccess.Count > 0) Then
                Call ShowPopupMessage("Employee is currently granted for system(s) access. Status cannot be set to inactive.", "W")
                e.Cancel = True
                Exit Sub
            End If

            Dim lsHandoverItem = HandoverItemDB.GetHandoverItems(GeneralManager.GetCurrentCompanyCode, objEmployee.Employee_ID, "", "", "", "", "", "", "", "", "", "", "", "", objMessage)

            If lsHandoverItem IsNot Nothing AndAlso lsHandoverItem.Any() Then

                Dim lsfilter = New HashSet(Of String) From {
                    GeneralManager.GetHandoverItemDetailStatusCancel,
                    GeneralManager.GetHandoverItemDetailStatusReturned,
                    GeneralManager.GetHandoverItemDetailStatusLost,
                    GeneralManager.GetHandoverItemDetailStatusDamaged
                }

                If lsHandoverItem.Any(Function(x) Not lsfilter.Contains(x.ItemDetail_Status)) Then
                    ShowPopupMessage("Employee is currently issued with item(s). Status cannot be set to inactive.", "W")
                    e.Cancel = True
                    Exit Sub
                End If

            End If


        End If


        If (objEmployee.Department_Code <> objExistingEmployee.Department_Code) And (objEmployee.Status = GeneralManager.GetStatusActive Or objEmployee.Status = GeneralManager.GetEmployeeStatusLongTermLeave) Then
            Call ShowPopupMessage("Active employees are not allowed to update their department. Please use the Transfer Department option instead.", "W")
            e.Cancel = True
            Exit Sub
        End If

        If (objEmployee.OrgStruct_Code <> objExistingEmployee.OrgStruct_Code) And (objEmployee.Status = GeneralManager.GetStatusActive Or objEmployee.Status = GeneralManager.GetEmployeeStatusLongTermLeave) Then
            Call ShowPopupMessage("Active employees are not allowed to update their Company. Please proceed with the exit clearance process and re-onboard with new employee ID given.", "W")
            e.Cancel = True
            Exit Sub
        End If


        If GeneralManager.GetCheckValidEmailSetting = 1 Then
            Dim isEmailValid As Boolean = ctrEmployeeEmailBrowse.IsValidEmailInServer()
            If isEmailValid = False Then
                Call ShowPopupMessage(Resources.Message.RegularExpressionValidatorEmail, "E")
                e.Cancel = True
                Exit Sub
            End If
        End If

        Dim updateBankAcct As Boolean = False
        objEmployee.BankAccount_Status = ""
        'only singapore instances or SIT
        If (GeneralManager.GetUAMSiteName().ToUpper = "UAM SG") Then

            If (objEmployee.Bank_Account_Name <> objExistingEmployee.Bank_Account_Name Or
                objEmployee.Bank_Account_No <> objExistingEmployee.Bank_Account_No Or
                objEmployee.Bank_Account_BankCode <> objExistingEmployee.Bank_Account_BankCode Or
                objEmployee.Bank_Account_ACHBranchCode <> objExistingEmployee.Bank_Account_ACHBranchCode Or
                objEmployee.Bank_Account_ACHBankCode <> objExistingEmployee.Bank_Account_ACHBankCode Or
                objEmployee.Bank_Account_BranchCode <> objExistingEmployee.Bank_Account_BranchCode) Then

                objEmployee.BankAccount_Status = "P"
                updateBankAcct = True

                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] Bank Account Update - " + GeneralManager.GetEPSApplicationID + "-" + objEmployee.Employee_ID, "")

            End If

        End If

        ''''''''''''''''''''''Update to DB
        Dim ls_email As List(Of Employee) = ctrEmployeeEmailBrowse.SaveEmails()

        For Each email As Employee In ls_email
            Dim em As New EmployeeEmails
            em.Email = email.Email
            em.Primary = IIf(email.Primary = "Y", True, False)
            objEmployee.EmployeeEmailList.Add(em)
        Next

        objMessage = New MessageObject()
        objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(objEmployee, objExistingEmployee)
        ''''''''''''''''''''''
        If (objMessage.MsgCode = "") Then '--- Check For Error  
            objEmployee = EmployeeManager.GetEmployee(objExistingEmployee.Employee_ID, objMessage)

            If (updateBankAcct) Then
                ReminderDB.DeleteReminderLog_BankAccount(objExistingEmployee.Employee_ID, "BANKACCOUNT", objMessage)

                Dim strEPSsysNo = "BAC-0"
                ApprovalManager.SendEmailBankAccountRequestConfirmation(objExistingEmployee.Employee_ID, strEPSsysNo, objMessage, "")

                If objMessage.MsgCode = "" Then
                    Dim ReminderManager As New ReminderManager
                    ReminderManager.InsertUpdateReminderLog(objExistingEmployee.Employee_ID, "BANKACCOUNT", strEPSsysNo, objMessage)
                End If
            End If


            If objEmployee.Joined_Date <> objExistingEmployee.Joined_Date And CDate(objEmployee.Joined_Date) >= Now Then
                SystemAccessManager.UpdateEffectiveDate(objEmployee, GeneralManager.GetConnectionString)
            End If

            ''''

            If objEmployee.Bank_Account_Name <> objExistingEmployee.Bank_Account_Name Or
                  objEmployee.Bank_Account_No <> objExistingEmployee.Bank_Account_No Or
                  objEmployee.Bank_Account_BankCode <> objExistingEmployee.Bank_Account_BankCode Or
                     objEmployee.Bank_Account_BranchCode <> objExistingEmployee.Bank_Account_BranchCode Or
                 objEmployee.Employee_Group <> objExistingEmployee.Employee_Group Or
                 objEmployee.Department_Code <> objExistingEmployee.Department_Code Then
                UpdateRcsEmployeeDetails()
            End If

            If (objEmployee.Email <> objExistingEmployee.Email) And objEmployee.Email <> "" Then

                Dim lstApproval As List(Of Approval) = New List(Of Approval)
                lstApproval = ApprovalManager.GetOutstandingRequests("P", "System", String.Empty, String.Empty, String.Empty, String.Empty, objEmployee.Employee_ID,
                                                     String.Empty, String.Empty, String.Empty, objMessage, String.Empty)

                For Each o In lstApproval
                    ApprovalManager.UpdateEmail_PendingApproval(o.System_Code, o.Emp_ID, objEmployee.Email, GeneralManager.GetTemporaryTable, objMessage)
                Next

                Dim lstActiveSystemAccess As List(Of SystemAccess) = SystemAccessManager.GetActiveSystemAccessS(objEmployee.Employee_ID, objMessage, "")
                lstActiveSystemAccess = lstActiveSystemAccess.Where(Function(sa) sa.ExternalUserStatus = GeneralManager.GetStatusActive).ToList()

                For Each o In lstActiveSystemAccess
                    ApprovalManager.UpdateEmail_PendingApproval(o.System_Code, objEmployee.Employee_ID, objEmployee.Email, "", objMessage)
                Next

            End If

            If objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusPending Then

                SystemAccessManager.grantDefaultSys(True, objEmployee)

            ElseIf objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusActive Then
                If objEmployee.Employee_Group <> objExistingEmployee.Employee_Group Then
                    UpdateTravelEmployeeDetails()
                End If
                If objEmployee.PositionType_Code <> objExistingEmployee.PositionType_Code Then

                    If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or (objEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor And objExistingEmployee.PositionType_Code <> GeneralManager.GetPositionHOD) Then

                        Dim ls_DefaultSys = SystemAccessManager.GetDefaultSystemsByOrgStruct(objEmployee.OrgStruct_Code, Nothing, objMessage, Nothing)

                        If Not (ls_DefaultSys Is Nothing) Then
                            Dim ls_DefaultSys_RCS = ls_DefaultSys.Where(Function(sys) sys.System_Description.ToUpper().Contains("RCS")).ToList()
                            If (ls_DefaultSys_RCS.Count > 0) Then
                                SystemAccessManager.grantDefaultSys(True, objEmployee, ls_DefaultSys_RCS(0))
                            End If

                            Dim ls_DefaultSys_UAM = ls_DefaultSys.Where(Function(sys) sys.System_Description.ToUpper().Contains("UAM")).ToList()
                            If (ls_DefaultSys_UAM.Count > 0) Then
                                SystemAccessManager.grantDefaultSys(True, objEmployee, ls_DefaultSys_UAM(0))
                            End If
                        End If

                    End If



                End If
            End If

            If (txtSaveNew.Value = "SaveNew") Then
                Call btnAddNewEmployee_Click()
            ElseIf objMessage.ReturnKey <> "" Then
                Response.Redirect("EmployeeEntry.aspx?id=" & objMessage.ReturnKey)
            Else : Call BackToBrowsePage()
            End If
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If



    End Sub

    Protected Sub frmUser_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmEmployee.ItemDeleting

        Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCompanyCode"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtSectionID As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtSectionID"), HiddenField)

        e.Keys("Action") = "DELETE"
        e.Keys("Company_Code") = txtCompanyCode.Value
        e.Keys("Employee_ID") = txtEmployeeID.Text
        e.Keys("Section_ID") = txtSectionID.Value

    End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

    Protected Sub frmUser_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmEmployee.ItemInserted

        GeneralManager.PreservedInsertedData(frmEmployee, e)

    End Sub

    Protected Sub frmUser_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmEmployee.ItemUpdated

        GeneralManager.PreservedUpdatedData(frmEmployee, e)

    End Sub

    Protected Sub dtsUser_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployee.Deleted

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
            Call BackToBrowsePage()
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
        End If

    End Sub

    Protected Sub dtsUser_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployee.Selected

        If (e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved") Then
            GeneralManager.RedirectToErrorPage()
        ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        Else
            'Dim txtResignationEmail As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtResignationEmail"), HiddenField)
            'Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)
            'If txtResignationEmail IsNot Nothing Then
            '  If txtResignationEmail.Value = GeneralManager.GetYesCode Then
            '    chkResignationEmail.Checked = True
            '  ElseIf txtResignationEmail.Value = GeneralManager.GetNoCode Then
            '    chkResignationEmail.Checked = False
            '  Else
            '    chkResignationEmail.Checked = True
            '  End If
            'End If
        End If

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnCloseEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call BackToBrowsePage()
    End Sub

    Protected Sub btnAddNewEmployee_Click()
        'UpdateTravelEmployeeDetails()
        'UpdateRcsEmployeeDetails()
        Response.Redirect("EmployeeEntry.aspx")
        'AutoCreateE1SysAccount()

    End Sub

    Protected Sub btnLockModeEmployee_Click()

        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        Dim objMessage As MessageObject = New MessageObject
        If (btnLockModeEmployee.CommandArgument = "View") Then
            Call SetEnableLockUnlockButton(False)
            Call UnlockRecord()
            Call CheckRestriction_EditMode_AddNewUserButton()
            Call CheckRestriction_EditMode_AuditUserButton()
            Call CheckRestriction_EditMode_PrintUserButton()
            Call CheckRestriction_EditMode_PrintSystemListButton()
            Call CheckRestriction_EditMode_PrintItemListButton()

            Call CheckRestriction_EditMode_RejectEmployeeButton()
            Call CheckRestriction_EditMode_ApproveEmployeeButton()
            Call CheckRestriction_EditMode_DeleteRejectedEmployeeButton()
            ctrEmployeeEmailBrowse.Lock_Mode = False
            GeneralManager.SetViewMode(Me)
            frmEmployee.DataBind()
        Else
            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
            Dim objExistingEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

            If objExistingEmployee.TransferHistory IsNot Nothing Then
                ShowPopupMessage("Employee is currently in the process of transferring departments. Profile changes are not allowed due to this ongoing transfer process.", "I")
                Return
            End If

            frmEmployee.DataBind()
            Call CheckLockedRecord()
            Call CheckRestriction_EditMode_SaveUserButton()
            Call CheckRestriction_EditMode_SaveNewUserButton()
            Call CheckRestriction_EditMode_DeleteUserButton()

            Call CheckRestriction_EditMode_RejectEmployeeButton()
            Call CheckRestriction_EditMode_ApproveEmployeeButton()
            Call CheckRestriction_EditMode_DeleteRejectedEmployeeButton()
            ctrEmployeeEmailBrowse.Lock_Mode = True
            GeneralManager.SetEditMode(Me)

            Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
            GeneralManager.SetViewMode(pnlTransfer)

        End If

    End Sub

    Protected Sub btnAuditEmployee_Click()

        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)

        Response.Redirect("EmployeeAudit.aspx?id=" & txtEmployeeID.Text)

    End Sub

    Protected Sub btnPrintEmployee_Click()
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim strPop As String = ""
        strPop = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=EMPLOYEEINFO_REPORT" & "&para1=" & txtEmployeeID.Text & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf

        ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
    End Sub

    Protected Sub btnNewItemRequest_Click()

        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)

        Dim objMessage As MessageObject = New MessageObject
        Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
        If lstEmail.Count = 0 Then
            ShowPopupMessage(Resources.Message.EmployeeInformationRequired, "I")
        Else

            Response.Redirect("RequestItemEntry.aspx?eid=" & txtEmployeeID.Text & "&type=eid")
        End If

    End Sub

    Protected Sub btnExistingSystemRequest_Click()
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
        Dim txtReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtReportingTo"), HiddenField)
        Dim txtHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtHOD"), HiddenField)
        Dim txtTransferReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferReportingTo"), HiddenField)
        Dim txtTransferHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferHOD"), HiddenField)
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject
        Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
        If lstEmail.Count = 0 Then
            ShowPopupMessage(Resources.Message.EmployeeInformationRequired, "I")
        Else
            If txtTransferHOD.Value = GeneralManager.GetCurrentUserID Or txtTransferReportingTo.Value = GeneralManager.GetCurrentUserID Then
                Response.Redirect("SystemUserBrowse.aspx?type=E&eid=" & txtEmployeeID.Text & "&d=" & lstOrgStruct.SelectedValue & lstTransferDepartment.SelectedValue)
            Else
                Response.Redirect("SystemUserBrowse.aspx?type=E&eid=" & txtEmployeeID.Text & "&d=" & lstOrgStruct.SelectedValue & lstDepartment.SelectedValue)
            End If
        End If
    End Sub

    Protected Sub btnNewSystemRequest_Click()

        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtReportingTo"), HiddenField)
        Dim txtHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtHOD"), HiddenField)
        Dim txtTransferReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferReportingTo"), HiddenField)
        Dim txtTransferHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferHOD"), HiddenField)
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject
        Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
        If lstEmail.Count = 0 Then
            ShowPopupMessage(Resources.Message.EmployeeInformationRequired, "I")
        Else
            Response.Redirect("RequestSystemEntry.aspx?eid=" & txtEmployeeID.Text)

        End If



    End Sub

    Protected Sub btnPrintSystemList_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
        Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=USERSYSTEMACCESS_REPORT" & "&Para_application=&Para_department=&Para_emp_id=" & txtEmployeeID.Text & "&Para_OrgStruct=&Para_Group=2','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)
    End Sub

    Protected Sub btnPrintItemList_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
        Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=EMPLOYEEITEMLIST_REPORT" & "&para1=" & txtEmployeeID.Text & "&para2=" & txtEmployeeName.Text & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no,resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
    End Sub

    Protected Sub btnTransferDepartment_Click()
        Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)

        If txtOfficialLastDate.Text <> "" Or txtPhysicalLastDate.Text <> "" Then
            Dim mpeTransferWarning As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("mpeTransferWarning"), AjaxControlToolkit.ModalPopupExtender)
            mpeTransferWarning.Show()
        Else
            TransferDepartment()
        End If
    End Sub

    Protected Sub TransferDepartment()
        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
        Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)

        Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
        Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)

        'Dim pnlLocationTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationTransfer"), Panel)
        'Dim pnlLocationWithMasterTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationWithMasterTransfer"), Panel)

        Dim tcTab As AjaxControlToolkit.TabContainer = CType(frmEmployee.FindControl("tcEmployee"), AjaxControlToolkit.TabContainer)
        tcTab.Controls.Item(0).Visible = True
        tcTab.ActiveTabIndex = 0

        btnLockModeEmployee.Visible = False
        btnLockModeEmployee.CssClass = "cssButtonDisabled"
        btnCloseEmployee.Visible = False
        btnCloseEmployee.CssClass = "cssButtonDisabled"
        btnTransferDepartment.Visible = False
        btnTransferDepartment.CssClass = "cssButtonDisabled"

        btnPrintEmployee.Visible = False
        btnAddNewEmployee.Visible = False
        btnAuditEmployee.Visible = False
        btnUAMAccess.Visible = False

        Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
        pnlTransfer.Visible = True
        SetTransferButton(True)
        GeneralManager.SetEditMode(pnlTransfer)
        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        Dim btnTransferCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferCancel"), Button)
        Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)
        btnTransferLockMode.Visible = False
        btnTransferCancel.Visible = True
        btnTransferDelete.Visible = False

        Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)
        Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
        Dim txtTransferAction As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferAction"), HiddenField)
        Dim txtTransferDepartment As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDepartment"), HiddenField)
        Dim txtDepartment As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDepartment"), HiddenField)
        Dim txtTransferExtNumber As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferExtNumber"), HiddenField)
        Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
        Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)
        'Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
        Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
        Dim txtDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDIDNumber"), TextBox)
        Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
        txtTransferSequence.Value = 0
        txtTransferAction.Value = "INSERT"
        If lstExtNumber.SelectedItem IsNot Nothing Then
            If lstExtNumber.SelectedItem.Value <> "" Then
                txtTransferExtNumber.Value = lstExtNumber.SelectedItem.Text
                lstTransferExtNumber.Text = lstExtNumber.SelectedItem.Text
                txtTransferDIDNumber.Text = txtDIDNumber.Text
            End If
        End If
        'txtTransferLocation.Text = txtLocation.Text
        txtTransferDepartment.Value = txtDepartment.Value
        txtTransferStatus.Value = GeneralManager.GetStatusPending

        'If GeneralManager.GetEmployeeLocationMaster Then
        '    pnlLocationTransfer.Visible = False
        '    pnlLocationWithMasterTransfer.Visible = True

        'Else
        '    pnlLocationTransfer.Visible = True
        '    pnlLocationWithMasterTransfer.Visible = False
        'End If

        Call SetEnableTransferValue(True)
    End Sub

    Protected Sub EditTransferDepartment()
        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
        Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)

        Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
        Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)

        'Dim pnlLocationTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationTransfer"), Panel)
        'Dim pnlLocationWithMasterTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationWithMasterTransfer"), Panel)

        btnLockModeEmployee.Visible = False
        btnLockModeEmployee.CssClass = "cssButtonDisabled"
        btnCloseEmployee.Visible = False
        btnCloseEmployee.CssClass = "cssButtonDisabled"
        btnTransferDepartment.Visible = False
        btnTransferDepartment.CssClass = "cssButtonDisabled"

        btnPrintEmployee.Visible = False
        btnAddNewEmployee.Visible = False
        btnAuditEmployee.Visible = False
        btnUAMAccess.Visible = False

        Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
        pnlTransfer.Visible = True
        SetTransferButton(True)
        GeneralManager.SetEditMode(pnlTransfer)
        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        Dim btnTransferCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferCancel"), Button)
        Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)
        btnTransferLockMode.Visible = True
        btnTransferCancel.Visible = False
        btnTransferDelete.Visible = True

        'If GeneralManager.GetEmployeeLocationMaster Then
        '    pnlLocationTransfer.Visible = False
        '    pnlLocationWithMasterTransfer.Visible = True
        '    hdLocationMasterTransfer_OnValueChanged()

        'Else
        '    pnlLocationTransfer.Visible = True
        '    pnlLocationWithMasterTransfer.Visible = False
        'End If

        Call SetEnableTransferValue(True)
    End Sub

    Protected Sub CancelTransferDepartment()


        Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)


        Call UnlockTransferRecord()


        GeneralManager.SetViewMode(pnlTransfer)

        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        btnLockModeEmployee.CommandArgument = "View"

        btnLockModeEmployee_Click()


    End Sub

    Protected Sub btnTransferCancel_Click()
        Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
        pnlTransfer.Visible = False
        SetTransferButton(False)

        Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
        Dim txtTransferAction As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferAction"), HiddenField)
        Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
        Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)
        'Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
        Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
        Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)
        txtTransferSequence.Value = ""
        txtTransferAction.Value = ""
        txtTransferDIDNumber.Text = ""
        'txtTransferLocation.Text = ""
        txtTransferStatus.Value = ""
        If lstTransferExtNumber.Items.Count > 0 Then lstTransferExtNumber.SelectedIndex = 0

        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
        Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)
        Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
        Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)

        btnLockModeEmployee.Visible = True
        btnLockModeEmployee.CssClass = "cssButton"
        btnCloseEmployee.Visible = True
        btnCloseEmployee.CssClass = "cssButton"

        btnPrintEmployee.Visible = True
        btnAddNewEmployee.Visible = True
        btnAddNewEmployee.CssClass = "cssButton"
        btnAuditEmployee.Visible = True
        btnAuditEmployee.CssClass = "cssButton"
        btnUAMAccess.Visible = True
        btnUAMAccess.CssClass = "cssButton"

        btnTransferDepartment.Visible = True
        btnTransferDepartment.CssClass = "cssButton"
        GeneralManager.SetViewMode(Me)
        Call UnlockTransferRecord()
        Call SetEnableTransferValue(False)
    End Sub

    Protected Sub btnTransferLockMode_Click()
        'Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
        'Dim pnlLocationTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationTransfer"), Panel)
        'Dim pnlLocationWithMasterTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationWithMasterTransfer"), Panel)

        'Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        'Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
        'Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
        'Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
        'Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        'Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        'Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)
        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        'Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        'Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        'Dim objMessage As MessageObject = New MessageObject
        If (btnTransferLockMode.CommandArgument = "View") Then
            CancelTransferDepartment()

            'Call UnlockTransferRecord()
            'ctrEmployeeEmailBrowse.Lock_Mode = False
            'btnLockModeEmployee.Visible = True
            'btnLockModeEmployee.CssClass = "cssButton"
            'btnCloseEmployee.Visible = True
            'btnCloseEmployee.CssClass = "cssButton"
            'btnAddNewEmployee.Visible = True
            'btnAddNewEmployee.CssClass = "cssButton"
            'btnPrintEmployee.Visible = True
            'btnAuditEmployee.Visible = True
            'btnAuditEmployee.CssClass = "cssButton"
            'btnUAMAccess.Visible = True
            'btnUAMAccess.CssClass = "cssButton"
            'Call SetEnableTransferValue(False)
            'GeneralManager.SetViewMode(pnlTransfer)
            'LockingManager.SetEnableDisableObjectOnForm(Me.frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), False)
        Else

            'Call CheckTransferLockedRecord()

            'btnLockModeEmployee.Visible = False
            'btnLockModeEmployee.CssClass = "cssButtonDisabled"
            'btnCloseEmployee.Visible = False
            'btnCloseEmployee.CssClass = "cssButtonDisabled"
            'btnAddNewEmployee.Visible = False
            'btnPrintEmployee.Visible = False
            'btnAuditEmployee.Visible = False
            'btnUAMAccess.Visible = False


            'If GeneralManager.GetEmployeeLocationMaster Then
            '    pnlLocationTransfer.Visible = False
            '    pnlLocationWithMasterTransfer.Visible = True
            '    hdLocationMasterTransfer_OnValueChanged()

            'Else
            '    pnlLocationTransfer.Visible = True
            '    pnlLocationWithMasterTransfer.Visible = False
            'End If

            'GeneralManager.SetEditMode(pnlTransfer)
            'Call SetEnableTransferValue(True)

            EditTransferDepartment()

        End If

    End Sub

    Protected Sub btnTransferSave_Click(ByVal sendEmail As Boolean)
        Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
        Dim objTransferHistory As EmployeeTransferHistory = New EmployeeTransferHistory
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
        Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
        Dim txtTransferAction As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferAction"), HiddenField)
        Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
        Dim lstTransferPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferPositionType"), DropDownList)
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim lstTransferReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferReportingTo"), DropDownList)
        Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
        Dim txtTransferDesignation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDesignation"), TextBox)
        Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
        Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)
        'Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
        Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)
        'Dim lstLocationMasterTransfer As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMasterTransfer"), DropDownList)

        Dim rfvTransferDepartment As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferDepartment"), RequiredFieldValidator)
        Dim rfvTransferPositionType As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferPositionType"), RequiredFieldValidator)
        Dim rfvTransferDesignation As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferDesignation"), RequiredFieldValidator)
        Dim rfvTransferReportingTo As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferReportingTo"), RequiredFieldValidator)
        Dim rfvTransferHOD As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferHOD"), RequiredFieldValidator)
        Dim rfvTransferDate As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferDate"), RequiredFieldValidator)
        'Dim rfvTransferLocation As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferLocation"), RequiredFieldValidator)


        Dim obj_emp = EmployeeManager.GetEmployee(txtEmployeeID.Text, Nothing)

        Dim lstApproval As List(Of Approval) = New List(Of Approval)
        lstApproval = ApprovalManager.GetOutstandingRequests("P", String.Empty, String.Empty, String.Empty, String.Empty, String.Empty, obj_emp.Employee_ID,
                                                     String.Empty, String.Empty, String.Empty, Nothing, String.Empty)

        If (lstApproval.Count > 0) Then
            ShowPopupMessage("Initiation of Transfer Department is prohibited when an employee has pending approval requests.", "I")
            Return
        End If


        If (obj_emp.Department_Code = lstTransferDepartment.SelectedValue) Then
            Call ShowPopupMessage("No department changes has been made", "W")
            Return
        End If

        If Not (obj_emp Is Nothing) Then
            If rfvTransferDepartment.IsValid = True And
            rfvTransferPositionType.IsValid = True And
            rfvTransferDesignation.IsValid = True And
            rfvTransferReportingTo.IsValid = True And
            rfvTransferHOD.IsValid = True Then

                objTransferHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
                objTransferHistory.Employee_ID = txtEmployeeID.Text
                objTransferHistory.Sequence = txtTransferSequence.Value
                objTransferHistory.Action = txtTransferAction.Value
                objTransferHistory.Commencement_Date = txtTransferDate.Text
                objTransferHistory.Department_Code = lstTransferDepartment.SelectedValue
                objTransferHistory.Department_Desc = lstTransferDepartment.SelectedItem.Text
                objTransferHistory.ReportingTo_ID = lstTransferReportingTo.SelectedValue
                objTransferHistory.ReportingTo_Name = lstTransferReportingTo.SelectedItem.Text
                objTransferHistory.HOD_ID = lstTransferHOD.SelectedValue
                objTransferHistory.HOD_Name = lstTransferHOD.SelectedItem.Text
                objTransferHistory.PositionType_Code = lstTransferPositionType.SelectedValue
                objTransferHistory.PositionType_Desc = lstTransferPositionType.SelectedItem.Text
                objTransferHistory.Designation = txtTransferDesignation.Text
                If lstTransferExtNumber.SelectedItem IsNot Nothing Then objTransferHistory.Ext_Number = lstTransferExtNumber.SelectedItem.Text
                objTransferHistory.DID_Number = txtTransferDIDNumber.Text

                objTransferHistory.Location = obj_emp.Location
                objTransferHistory.Location_Code = obj_emp.Location_Code

                'If GeneralManager.GetEmployeeLocationMaster Then
                '    objTransferHistory.Location = IIf(String.IsNullOrEmpty(lstLocationMasterTransfer.SelectedValue), obj_emp.Location_Code, lstLocationMasterTransfer.SelectedValue)
                'Else
                '    objTransferHistory.Location = IIf(String.IsNullOrEmpty(txtTransferLocation.Text), obj_emp.Location, txtTransferLocation.Text)
                'End If

                objTransferHistory.Status = txtTransferStatus.Value
                objTransferHistory.Section_ID = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty().Section_ID
                objTransferHistory.OrgStruct_Code = txtOrgStruct.Value

                Dim objMessage As MessageObject = Nothing
                objMessage = EmployeeTransferHistoryManager.InsertUpdateEmployeeTransferHistory(objTransferHistory)
                If objMessage.MsgCode = "" Then

                    If (sendEmail) Then
                        Dim objEmployee As Employee
                        objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
                        objMessage = EmployeeTransferHistoryManager.SendEmailTransferDepartmentNotification(objTransferHistory, objEmployee)
                    End If

                    Response.Redirect("EmployeeEntry.aspx?id=" & txtEmployeeID.Text)
                Else
                    If objMessage.MsgType = "W" Then
                        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
                    Else
                        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
                    End If
                End If
                GeneralManager.SetViewMode(pnlTransfer)
            ElseIf rfvTransferDate.IsValid = False Then
                Call ShowPopupMessage(rfvTransferDate.ErrorMessage, "E")
            ElseIf rfvTransferDepartment.IsValid = False Then
                Call ShowPopupMessage(rfvTransferDepartment.ErrorMessage, "E")
            ElseIf rfvTransferPositionType.IsValid = False Then
                Call ShowPopupMessage(rfvTransferPositionType.ErrorMessage, "E")
            ElseIf rfvTransferDesignation.IsValid = False Then
                Call ShowPopupMessage(rfvTransferDesignation.ErrorMessage, "E")
            ElseIf rfvTransferReportingTo.IsValid = False Then
                Call ShowPopupMessage(rfvTransferReportingTo.ErrorMessage, "E")
            ElseIf rfvTransferHOD.IsValid = False Then
                Call ShowPopupMessage(rfvTransferHOD.ErrorMessage, "E")
                'ElseIf rfvTransferLocation.IsValid = False Then
                '    Call ShowPopupMessage(rfvTransferLocation.ErrorMessage, "E")
            End If
        End If



    End Sub

    Protected Sub btnConfirmBankACStatus_Click()

        Dim mpeConfirmBankACStatus As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("mpeConfirmBankACStatus"), AjaxControlToolkit.ModalPopupExtender)
        mpeConfirmBankACStatus.Show()
    End Sub

    Protected Sub btnReminderReset_Click()

        Dim mpeReminderReset As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("mpeReminderReset"), AjaxControlToolkit.ModalPopupExtender)
        mpeReminderReset.Show()
    End Sub

    Protected Sub btnConfirmBankACStatusOK_Click()

        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim mpeModalPopUp As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("mpeModalPopUp"), AjaxControlToolkit.ModalPopupExtender)
        Dim ltlModalPopUp As Literal = CType(frmEmployee.FindControl("pnlModalPopUp").FindControl("ltlModalPopUp"), Literal)
        Dim objMessage As New MessageObject

        EmployeeDB.UpdateBankAccountStatus(txtEmployeeID.Text, "C", objMessage)

        If objMessage.MsgCode = "" Then

            EmployeeManager.SendEmailEmployeeNotification_ConfirmBankAccount(txtEmployeeID.Text)
            ltlModalPopUp.Text = "Employee's Bank Account information has been set as Confirmed"
            mpeModalPopUp.Show()
        Else
            If objMessage.MsgType = "W" Then
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            Else
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            End If
            Exit Sub
        End If

    End Sub

    Protected Sub btnReminderResetOK_Click()

        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim mpeModalPopUp As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("mpeModalPopUp"), AjaxControlToolkit.ModalPopupExtender)
        Dim ltlModalPopUp As Literal = CType(frmEmployee.FindControl("pnlModalPopUp").FindControl("ltlModalPopUp"), Literal)
        Dim objMessage As New MessageObject
        Dim ReminderManager As New ReminderManager

        Dim strEPSsysNo = "BAC-0"
        ApprovalManager.SendEmailBankAccountRequestConfirmation(txtEmployeeID.Text, strEPSsysNo, objMessage, "")

        If objMessage.MsgCode = "" Then
            ReminderManager.InsertUpdateReminderLog(txtEmployeeID.Text, "BANKACCOUNT", strEPSsysNo, objMessage)

            If objMessage.MsgCode = "" Then
                ltlModalPopUp.Text = "Bank Account Confirmation reminder has been reset"
                mpeModalPopUp.Show()
            Else
                If objMessage.MsgType = "W" Then
                    Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
                Else
                    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
                End If
                Exit Sub
            End If
        Else
            If objMessage.MsgType = "W" Then
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            Else
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            End If
            Exit Sub

        End If

    End Sub
    Protected Sub btnTransferDeleteOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim objTransferHistory As EmployeeTransferHistory = New EmployeeTransferHistory
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
        Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
        Dim txtTransferAction As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferAction"), HiddenField)
        Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
        Dim lstTransferPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferPositionType"), DropDownList)
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim lstTransferReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferReportingTo"), DropDownList)
        Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
        Dim txtTransferDesignation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDesignation"), TextBox)
        Dim txtTransferExtNumber As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferExtNumber"), HiddenField)
        Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)
        'Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
        Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)

        Dim chkSilentTransferDelete As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkSilentTransferDelete"), CheckBox)


        Dim objExistingEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, Nothing)

        If objExistingEmployee.TransferHistory Is Nothing Then
            ShowPopupMessage("There is no ongoing transfer process found to be deleted.", "I")
            Return
        End If

        objTransferHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objTransferHistory.Employee_ID = txtEmployeeID.Text
        objTransferHistory.Sequence = txtTransferSequence.Value
        objTransferHistory.Action = "DELETE"
        objTransferHistory.Commencement_Date = txtTransferDate.Text
        objTransferHistory.Department_Code = lstTransferDepartment.SelectedValue
        objTransferHistory.Department_Desc = lstTransferDepartment.SelectedItem.Text
        objTransferHistory.ReportingTo_ID = lstTransferReportingTo.SelectedValue
        objTransferHistory.ReportingTo_Name = lstTransferReportingTo.SelectedItem.Text
        objTransferHistory.HOD_ID = lstTransferHOD.SelectedValue
        objTransferHistory.HOD_Name = lstTransferHOD.SelectedItem.Text
        objTransferHistory.PositionType_Code = lstTransferPositionType.SelectedValue
        objTransferHistory.PositionType_Desc = lstTransferPositionType.SelectedItem.Text
        objTransferHistory.Designation = txtTransferDesignation.Text
        objTransferHistory.Ext_Number = txtTransferExtNumber.Value
        objTransferHistory.DID_Number = txtTransferDIDNumber.Text
        objTransferHistory.Location = objExistingEmployee.Location
        objTransferHistory.Location_Code = objExistingEmployee.Location_Code
        objTransferHistory.Status = txtTransferStatus.Value
        objTransferHistory.Section_ID = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty().Section_ID

        Dim objMessage As MessageObject = Nothing
        objMessage = EmployeeTransferHistoryManager.DeleteEmployeeTransferHistory(objTransferHistory)
        If objMessage.MsgCode = "" Then


            If Not chkSilentTransferDelete.Checked Then
                Dim objEmployee As Employee
                objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
                objMessage = EmployeeTransferHistoryManager.SendEmailTransferDepartmentNotification(objTransferHistory, objEmployee)
            End If


            Response.Redirect("EmployeeEntry.aspx?id=" & txtEmployeeID.Text)
        Else
            If objMessage.MsgType = "W" Then
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            Else
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            End If
            Exit Sub
        End If
    End Sub

    Protected Sub btnTransferDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim mpeTransferDelete As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("mpeTransferDelete"), AjaxControlToolkit.ModalPopupExtender)
        mpeTransferDelete.Show()
    End Sub

    Protected Sub btnTransferWarningOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'TransferDepartment()
        Dim chkSilentTransfer As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkSilentTransfer"), CheckBox)
        If (chkSilentTransfer.Checked) Then
            Dim mpeTransferSurpressNotificationWarning As AjaxControlToolkit.ModalPopupExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("mpeTransferSurpressNotificationWarning"), AjaxControlToolkit.ModalPopupExtender)
            mpeTransferSurpressNotificationWarning.Show()
        Else
            btnTransferSave_Click(True)
        End If

    End Sub

    Protected Sub btnTransferSurpressNotificationWarningOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        btnTransferSave_Click(False)
    End Sub

    Protected Sub btnUAMAccess_Click()

        Dim GvwApplication As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("GvwApplication"), GridView)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)

        Dim objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, Nothing)

        btnUAMAccess.Enabled = False
        btnUAMAccess.CssClass = "cssButtonDisabled"

        Dim rtn = SystemAccessManager.AutoCreateUAMAccount(True, Nothing, objEmployee, btnUAMAccess.CommandArgument)

        If (rtn = "S") Then
            If (btnUAMAccess.CommandArgument = "Revoke") Then
                btnUAMAccess.CommandArgument = "Grant"
                btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess
            Else
                btnUAMAccess.CommandArgument = "Revoke"
                btnUAMAccess.Text = Resources.Caption.RevokeUAMAccess
            End If
        End If

        GvwApplication.DataBind()

        btnUAMAccess.Enabled = True
        btnUAMAccess.CssClass = "cssButton"
    End Sub

    Protected Sub btnApproveEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As MessageObject = New MessageObject
        Dim txtReviewRemarks As TextBox = CType(frmEmployee.FindControl("txtReviewRemarks"), TextBox)
        Dim objExistingEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
        objEmployee.Action_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
        objEmployee.Action_By = GeneralManager.GetCurrentUserID
        objEmployee.Action_Code = GeneralManager.GetEmployeeActionApproved
        objEmployee.Status = GeneralManager.GetStatusPending
        objEmployee.Action_Remarks = txtReviewRemarks.Text
        objEmployee.Action = "UPDATE"
        objMessage = EmployeeManager.InsertEmployeeAction(objEmployee)
        If objMessage.MsgCode = "" Then
            objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(objEmployee, objExistingEmployee)
        End If
        Call BackToBrowsePage()
    End Sub


    Protected Sub btnRejectEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As MessageObject = New MessageObject
        Dim txtReviewRemarks As TextBox = CType(frmEmployee.FindControl("txtReviewRemarks"), TextBox)

        If txtReviewRemarks.Text <> "" Then
            Dim objExistingEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
            objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
            objEmployee.Action_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
            objEmployee.Action_By = GeneralManager.GetCurrentUserID
            objEmployee.Action_Code = GeneralManager.GetEmployeeActionRejected
            objEmployee.Status = GeneralManager.GetEmployeeStatusRejected
            objEmployee.Action_Remarks = txtReviewRemarks.Text
            objEmployee.Action = "UPDATE"
            objMessage = EmployeeManager.InsertEmployeeAction(objEmployee)
            If objMessage.MsgCode = "" Then
                objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(objEmployee, objExistingEmployee)
            End If
            Call BackToBrowsePage()
        Else
            ShowPopupMessage(Resources.Message.RemarksRequired, "E")
        End If
    End Sub


    Protected Sub btnDeleteRejectedEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As MessageObject = New MessageObject
        Dim txtReviewRemarks As TextBox = CType(frmEmployee.FindControl("txtReviewRemarks"), TextBox)
        Dim objExistingEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
        objEmployee.Action_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
        objEmployee.Action_By = GeneralManager.GetCurrentUserID
        objEmployee.Action_Code = GeneralManager.GetEmployeeActionDeleteRejected
        objEmployee.Status = GeneralManager.GetEmployeeStatusRejected
        objEmployee.Action_Remarks = txtReviewRemarks.Text
        objEmployee.Action = "UPDATE"
        objMessage = EmployeeManager.InsertEmployeeAction(objEmployee)
        If objMessage.MsgCode = "" Then
            objMessage = EmployeeManager.DeleteEmployee(objEmployee)
        End If
        Call BackToBrowsePage()
    End Sub
#End Region

#Region "Sub / Function"

    Private Sub BackToBrowsePage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns to Browser Page.                                          ---
        '-----------------------------------------------------------------------------------------

        If Request.QueryString("navigate") IsNot Nothing Then
            Response.Redirect(Request.QueryString("navigate") + ".aspx")
        End If

        If Request.QueryString("review") IsNot Nothing Then
            If Request.QueryString("review") = 1 Then
                BackToReviewBrowsePage()
            End If
        End If

        Response.Redirect("EmployeeBrowse.aspx")

    End Sub

    Private Sub BackToReviewBrowsePage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns to Browser Page.                                          ---
        '-----------------------------------------------------------------------------------------

        Response.Redirect("EmployeeBrowse.aspx?review=1")

    End Sub
    Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section controls Lock Unlock Button Enablement.                           ---
        '-----------------------------------------------------------------------------------------
        Dim txtUsergroup As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtUsergroup"), HiddenField)
        Dim rfvExtNumber As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvExtNumber"), RequiredFieldValidator)
        Dim rfvDID As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvDID"), RequiredFieldValidator)
        Dim rfvADAccount As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvADAccount"), RequiredFieldValidator)
        Dim btnSaveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnSaveEmployee"), Button)
        Dim btnSaveNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnSaveNewEmployee"), Button)
        Dim btnDeleteEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployee"), Button)
        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)

        Dim btnConfirmBankACStatus As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnConfirmBankACStatus"), Button)
        Dim btnReminderReset As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnReminderReset"), Button)

        Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
        Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)
        Dim btnPrintItemList As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintItemList"), Button)
        Dim btnPrintSystemList As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintSystemList"), Button)
        Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
        Dim rfvOrgStruct As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvOrgStruct"), RequiredFieldValidator)
        Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
        Dim chkExtNumberAll As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkExtNumberAll"), CheckBox)
        Dim txtMobilePhone As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtMobilePhone"), TextBox)
        Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
        Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim txtRemarks As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtRemarks"), TextBox)
        Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
        Dim ucBuildingCard As Card = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucBuildingCard"), Card)
        'Dim txtBuildingCardHandoverDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBuildingCardHandoverDate"), TextBox)
        'Dim cexBuildingCard As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexBuildingCard"), AjaxControlToolkit.CalendarExtender)
        Dim ucEmpCard As Card = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ucEmpCard"), Card)
        'Dim txtEmpCardHandoverDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmpCardHandoverDate"), TextBox)
        'Dim cexEmpCard As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexEmpCard"), AjaxControlToolkit.CalendarExtender)

        Dim btnApproveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnApproveEmployee"), Button)
        Dim btnRejectEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnRejectEmployee"), Button)
        Dim pnlReviewRemarks As Panel = CType(frmEmployee.FindControl("pnlReviewRemarks"), Panel)
        Dim btnDeleteRejectedEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteRejectedEmployee"), Button)

        'hide or show employee (dropdown/textbox)
        Dim lstLocationMaster As DropDownList
        Dim txtLocationMaster As HiddenField
        Dim lblLocationValue As Label
        Dim pnlLocation As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocation"), Panel)
        Dim pnlLocationWithMaster As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationWithMaster"), Panel)
        Dim rfvLocation As RequiredFieldValidator = CType(pnlLocation.FindControl("rfvLocation"), RequiredFieldValidator)
        Dim rfvLocationMaster As RequiredFieldValidator = CType(pnlLocationWithMaster.FindControl("rfvLocationMaster"), RequiredFieldValidator)



        Dim txtBank_Account_Name_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name_Default"), HiddenField)
        Dim txtBank_Account_No_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_No_Default"), HiddenField)
        Dim txtBank_Account_BankCode_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Bank_Code_Default"), HiddenField)
        Dim txtBank_Account_BranchCode_Default As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Branch_Code_Default"), HiddenField)
        Dim lbBankAccountStatus As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lbBankAccountStatus"), Label)

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstLocationMaster = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMaster"), DropDownList)
            txtLocationMaster = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocationMaster"), HiddenField)
            lblLocationValue = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblLocationValue"), Label)
            pnlLocation = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocation"), Panel)
            pnlLocationWithMaster = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlLocationWithMaster"), Panel)

            rfvLocation = CType(pnlLocation.FindControl("rfvLocation"), RequiredFieldValidator)
            rfvLocationMaster = CType(pnlLocationWithMaster.FindControl("rfvLocationMaster"), RequiredFieldValidator)

        Else
            lstLocationMaster = CType(frmEmployee.FindControl("lstLocationMaster"), DropDownList)
            txtLocationMaster = CType(frmEmployee.FindControl("txtLocationMaster"), HiddenField)
            lblLocationValue = CType(frmEmployee.FindControl("lblLocationValue"), Label)
            pnlLocationWithMaster = CType(frmEmployee.FindControl("pnlLocationWithMaster"), Panel)
            rfvLocation = CType(pnlLocation.FindControl("rfvLocation"), RequiredFieldValidator)
            rfvLocationMaster = CType(pnlLocationWithMaster.FindControl("rfvLocationMaster"), RequiredFieldValidator)

        End If

        Dim objUser As User
        Dim objUserHR As User
        Dim objUserHRManager As User
        Dim objMessage As MessageObject = New MessageObject()
        btnSaveEmployee.Visible = rBlnValue
        btnSaveNewEmployee.Visible = rBlnValue
        btnDeleteEmployee.Visible = rBlnValue
        btnAddNewEmployee.Visible = Not rBlnValue

        btnAuditEmployee.Visible = Not rBlnValue
        btnPrintEmployee.Visible = Not rBlnValue
        btnCloseEmployee.Visible = Not rBlnValue
        btnUAMAccess.Visible = Not rBlnValue

        btnApproveEmployee.Visible = rBlnValue
        btnRejectEmployee.Visible = rBlnValue
        btnDeleteRejectedEmployee.Visible = rBlnValue

        If rBlnValue Then
            If btnPrintItemList.Visible Then btnPrintItemList.Visible = False
            If btnPrintSystemList.Visible Then btnPrintSystemList.Visible = False
        End If

        btnSaveEmployee.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnSaveNewEmployee.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnDeleteEmployee.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnAddNewEmployee.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnAuditEmployee.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnCloseEmployee.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        'rfvOrgStruct.Visible = False
        rfvExtNumber.Visible = False
        rfvDID.Visible = False
        rfvADAccount.Visible = False

        'caroline:23Jan2014 - Transfer Department
        Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)
        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferSave"), Button)
        Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)
        Dim btnTransferCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferCancel"), Button)
        btnTransferCancel.Visible = False
        btnTransferDepartment.Visible = False
        btnTransferDepartment.CssClass = "cssButtonDisabled"
        btnTransferSave.Visible = False
        btnTransferDelete.Visible = False
        btnTransferLockMode.Visible = Not rBlnValue
        btnTransferLockMode.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnTransferSave.CssClass = "cssButtonDisabled"
        btnTransferDelete.CssClass = "cssButtonDisabled"
        If btnTransferSave IsNot Nothing Then btnTransferSave.Attributes.Add("onclick", " this.disabled = true; this.className = 'cssButtonLongDisabled';" + ClientScript.GetPostBackEventReference(btnTransferSave, Nothing) + ";")
        If btnTransferDelete IsNot Nothing Then btnTransferDelete.Attributes.Add("onclick", " this.disabled = true;  this.className = 'cssButtonLongDisabled';" + ClientScript.GetPostBackEventReference(btnTransferDelete, Nothing) + ";")

        btnConfirmBankACStatus.Visible = False
        btnReminderReset.Visible = False

        objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
        objUserHR = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)
        objUserHRManager = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHRManager, objMessage)



        If (rBlnValue) Then
            btnLockModeEmployee.CommandArgument = "View"
            btnLockModeEmployee.Text = Resources.Caption.ViewMode
            btnLockModeEmployee.CssClass = "cssButton"



            If objUser IsNot Nothing Then 'open to all modules
                LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
                ctrEmployeeEmailBrowse.Lock_Mode = True

                'ElseIf GeneralManager.GetEmployeeImportSetting = "0" Then 'importing employee is not allowed, open to HR GROUP

                'ElseIf objUserHRManager IsNot Nothing Then

            ElseIf objUserHR IsNot Nothing Or objUserHRManager IsNot Nothing Then 'open to HR GROUP/ HR Manager
                LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
                'ctrEmployeeEmailBrowse.Lock_Mode = True

                'txtMobilePhone.Enabled = True
                'txtMobilePhone.CssClass = "form-control input cssTextBox"


                lstExtNumber.Enabled = True
                lstExtNumber.CssClass = "form-control input cssDropdownReadOnly"
                'lstExtNumber.BackColor = Drawing.Color.White
                chkExtNumberAll.Enabled = True

                txtADAccount.ReadOnly = True
                txtADAccount.CssClass = "form-control input cssTextBoxReadOnly"
                'txtADAccount.BackColor = Drawing.Color.White
                ctrEmployeeEmailBrowse.Lock_Mode = False
                'LockingManager.SetEnableDisableObjectOnForm(ctrEmployeeEmailBrowse, True)
                'ctrEmployeeEmailBrowse.Lock_Mode = True

                txtLocation.ReadOnly = False
                txtLocation.CssClass = "form-control input cssTextBox"
                txtLocation.BackColor = Drawing.Color.White

                lstStatusCode.Enabled = True
                lstStatusCode.CssClass = "form-control input cssDropdownMandatory"
                'lstStatusCode.BackColor = System.Drawing.Color.FromName("#FFFFCA")

                txtPhysicalLastDate.ReadOnly = False
                txtPhysicalLastDate.CssClass = "form-control input date cssTextBox"
                txtPhysicalLastDate.BackColor = Drawing.Color.White

                txtRemarks.ReadOnly = False
                txtRemarks.CssClass = "form-control input cssTextBox"
                txtRemarks.BackColor = Drawing.Color.White

                ctrEmployeeEmailBrowse.IsReadOnly = True
            Else



                lstExtNumber.Enabled = False
                lstExtNumber.CssClass = "form-control input cssDropdown"
                'lstExtNumber.BackColor = Drawing.Color.White

                txtMobilePhone.ReadOnly = True
                txtMobilePhone.CssClass = "form-control input cssTextBoxReadOnly"


                txtADAccount.ReadOnly = True
                txtADAccount.CssClass = "form-control input cssTextBoxReadOnly"
                'txtADAccount.BackColor = Drawing.Color.White

                'LockingManager.SetEnableDisableObjectOnForm(ctrEmployeeEmailBrowse, True)
                ctrEmployeeEmailBrowse.Lock_Mode = False

                'txtLocation.ReadOnly = False
                'txtLocation.CssClass = "form-control input cssTextBox"
                'txtLocation.BackColor = Drawing.Color.White

                'lstStatusCode.Enabled = True
                'lstStatusCode.CssClass = "form-control input cssDropdownMandatory"
                'lstStatusCode.BackColor = System.Drawing.Color.FromName("#FFFFCA")

                'txtPhysicalLastDate.ReadOnly = False
                'txtPhysicalLastDate.CssClass = "form-control input cssTextBox"
                'txtPhysicalLastDate.BackColor = Drawing.Color.White

                'txtRemarks.ReadOnly = False
                'txtRemarks.CssClass = "form-control input cssTextBox"
                'txtRemarks.BackColor = Drawing.Color.White

                ctrEmployeeEmailBrowse.IsReadOnly = True

                rfvLocation.Enabled = False
                rfvLocationMaster.Enabled = False

            End If

            If (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False Then '"EMHD016" - Admin Group (to update ext) 
                lstExtNumber.CssClass = "form-control input cssDropdownMandatory"
                'lstExtNumber.BackColor = System.Drawing.Color.FromName("#FFFFCA")
                lstExtNumber.Enabled = "true"
                chkExtNumberAll.Enabled = True
                txtUsergroup.Value = GeneralManager.GetGroupADMIN

                'txtBuildingCard.ReadOnly = False
                'txtBuildingCard.Enabled = True
                'txtBuildingCard.BackColor = Drawing.Color.White
                'txtBuildingCardHandoverDate.ReadOnly = False
                'txtBuildingCardHandoverDate.Enabled = True
                'txtBuildingCardHandoverDate.BackColor = Drawing.Color.White
                'cexBuildingCard.Enabled = True
                ucBuildingCard.Read_Only = False
                ucBuildingCard.Enabled = True
                ucBuildingCard.Back_Color = Drawing.Color.White

                'txtEmpCard.ReadOnly = False
                'txtEmpCard.Enabled = True
                'txtEmpCard.BackColor = Drawing.Color.White
                'txtEmpCardHandoverDate.ReadOnly = False
                'txtEmpCardHandoverDate.Enabled = True
                'txtEmpCardHandoverDate.BackColor = Drawing.Color.White
                'cexEmpCard.Enabled = True

                ucEmpCard.Read_Only = False
                ucEmpCard.Enabled = True
                ucEmpCard.Back_Color = Drawing.Color.White

                If GeneralManager.GetEmployeeLocationMaster Then
                    pnlLocation.Visible = False
                    pnlLocationWithMaster.Visible = True
                    rfvLocation.Enabled = False
                    rfvLocationMaster.Enabled = True
                    lstLocationMaster.Enabled = True
                    lstLocationMaster.CssClass = "form-control input cssDropdownMandatory"
                    'lstLocationMaster.BackColor = System.Drawing.Color.FromName("#FFFFCA")




                Else
                    pnlLocation.Visible = True
                    pnlLocationWithMaster.Visible = False

                    rfvLocation.Enabled = True
                    rfvLocationMaster.Enabled = False
                    txtLocation.ReadOnly = False
                    txtLocation.CssClass = "form-control input cssTextBox"
                    txtLocation.BackColor = Drawing.Color.White
                End If


            End If

            If (UserManager.GetIsRestrictedAccess("EMHD017", True)) = False Then '"EMHD017"  - IT Group (to update email)
                txtADAccount.ReadOnly = False
                txtADAccount.CssClass = "form-control input cssTextBoxMandatory"
                'txtADAccount.BackColor = System.Drawing.Color.FromName("#FFFFCA")
                If txtUsergroup.Value <> GeneralManager.GetGroupADMIN Then
                    txtUsergroup.Value = GeneralManager.GetGroupIT
                Else
                    txtUsergroup.Value = ""
                End If
                If GeneralManager.GetADMandatory = 1 Then rfvADAccount.Visible = True
                ctrEmployeeEmailBrowse.IsReadOnly = False
                ctrEmployeeEmailBrowse.Lock_Mode = True

                LockingManager.SetEnableDisableObjectOnForm(ctrEmployeeEmailBrowse, True)


                txtMobilePhone.ReadOnly = False
                txtMobilePhone.CssClass = "form-control input cssTextBox"
                txtMobilePhone.BackColor = System.Drawing.Color.White
            End If


            If lstStatusCode.SelectedValue = GeneralManager.GetEmployeeStatusPendingReview Then
                pnlReviewRemarks.Visible = True
            End If

            LockingManager.SetEnableDisableObjectOnForm(Me.frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), False)

            Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)
            Dim txtResignationEmail As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtResignationEmail"), HiddenField)
            If txtResignationEmail IsNot Nothing Then
                If txtResignationEmail.Value = GeneralManager.GetYesCode And chkResignationEmail.Checked Then
                    chkResignationEmail.Enabled = False
                Else : chkResignationEmail.Enabled = True
                End If
            End If
        Else
            btnLockModeEmployee.CommandArgument = "Edit"
            btnLockModeEmployee.Text = Resources.Caption.EditMode
            btnLockModeEmployee.CssClass = "cssButton"
            LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
            LockingManager.SetEnableDisableObjectOnForm(ctrEmployeeEmailBrowse, True)

            If objUser IsNot Nothing Or objUserHRManager IsNot Nothing Then 'open to all modules
                If (txtBank_Account_BankCode_Default.Value <> "" And txtBank_Account_BranchCode_Default.Value <> "" And txtBank_Account_Name_Default.Value <> "" And txtBank_Account_No_Default.Value <> "" And lbBankAccountStatus.Text.ToLower().Contains("pending")) Then
                    btnConfirmBankACStatus.Visible = True
                End If
            End If

            If objUser IsNot Nothing Or objUserHRManager IsNot Nothing Or objUserHR IsNot Nothing Then 'open to all modules
                If (txtBank_Account_BankCode_Default.Value <> "" And txtBank_Account_BranchCode_Default.Value <> "" And txtBank_Account_Name_Default.Value <> "" And txtBank_Account_No_Default.Value <> "" And lbBankAccountStatus.Text.ToLower().Contains("pending")) Then
                    btnReminderReset.Visible = True
                End If
            End If
        End If

        LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
        Call CheckRestriction_EditMode_AllButton()
    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub chkFilteredByDept_CheckedChanged()
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("lstDepartment"), DropDownList)
        Dim lstHod As DropDownList = CType(frmEmployee.FindControl("lstHod"), DropDownList)
        Dim chkFilteredByDept As CheckBox = CType(frmEmployee.FindControl("chkFilteredByDept"), CheckBox)

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstDepartment = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
            lstHod = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHod"), DropDownList)
            chkFilteredByDept = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkFilteredByDept"), CheckBox)

        Else
            lstDepartment = CType(frmEmployee.FindControl("lstDepartment"), DropDownList)
            lstHod = CType(frmEmployee.FindControl("lstHod"), DropDownList)
            chkFilteredByDept = CType(frmEmployee.FindControl("chkFilteredByDept"), CheckBox)
        End If


        If lstDepartment.SelectedValue = "" Or chkFilteredByDept.Checked = False Then
            dtsHODList.SelectParameters("rStrDepartmentCode").DefaultValue = ""
        Else
            dtsHODList.SelectParameters("rStrDepartmentCode").DefaultValue = lstDepartment.SelectedValue
        End If
        dtsHODList.DataBind()
        lstHod.DataBind()

    End Sub

    Protected Sub chkTransferFilteredByDept_CheckedChanged()
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("lstTransferDepartment"), DropDownList)
        Dim lstTransferHod As DropDownList = CType(frmEmployee.FindControl("lstTransferHod"), DropDownList)
        Dim chkTransferFilteredByDept As CheckBox = CType(frmEmployee.FindControl("chkTransferFilteredByDept"), CheckBox)

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstTransferDepartment = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
            lstTransferHod = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHod"), DropDownList)
            chkTransferFilteredByDept = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTransferFilteredByDept"), CheckBox)
        End If

        If lstTransferDepartment.SelectedValue = "" Or chkTransferFilteredByDept.Checked = False Then
            dtsTransferHODList.SelectParameters("rStrDepartmentCode").DefaultValue = ""
        Else
            dtsTransferHODList.SelectParameters("rStrDepartmentCode").DefaultValue = lstTransferDepartment.SelectedValue
        End If
        dtsTransferHODList.DataBind()
        lstTransferHod.DataBind()

    End Sub

    Protected Sub cvJoinedDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim txtJoinedDate As TextBox
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            txtJoinedDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
        Else
            txtJoinedDate = CType(frmEmployee.FindControl("txtJoinedDate"), TextBox)
        End If
        If IsDate(txtJoinedDate.Text) Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If

    End Sub

    Protected Sub cvHandoverDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim cv As CustomValidator = CType(source, CustomValidator)
        Dim strName As String = ""
        If cv.ID = "cvBuildingCard" Then
            strName = "txtBuildingCardHandoverDate"
        Else
            strName = "txtEmpCardHandoverDate"
        End If
        Dim txtHandoverDate As TextBox
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            txtHandoverDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl(strName), TextBox)
        Else
            txtHandoverDate = CType(frmEmployee.FindControl(strName), TextBox)
        End If
        If IsDate(txtHandoverDate.Text) Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If

    End Sub
    Protected Sub txtJoinedDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim txtJoinedDate As TextBox
        Dim cvJoinedDate As CustomValidator

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            txtJoinedDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
            cvJoinedDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvJoinedDate"), CustomValidator)
        Else
            txtJoinedDate = CType(frmEmployee.FindControl("txtJoinedDate"), TextBox)
            cvJoinedDate = CType(frmEmployee.FindControl("cvJoinedDate"), CustomValidator)
        End If

        If IsDate(txtJoinedDate.Text) Then
            txtJoinedDate.Text = Format(Convert.ToDateTime(txtJoinedDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
        Else
            cvJoinedDate.ErrorMessage = Resources.Message.JoinedDateFormat
        End If
    End Sub

    Protected Sub txtHandoverDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim txtHandoverDate As TextBox
        Dim cvHandoverDate As CustomValidator

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            txtHandoverDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBuildingCardHandoverDate"), TextBox)
            cvHandoverDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvBuildingCard"), CustomValidator)
        Else
            txtHandoverDate = CType(frmEmployee.FindControl("txtBuildingCardHandoverDate"), TextBox)
            cvHandoverDate = CType(frmEmployee.FindControl("cvBuildingCard"), CustomValidator)
        End If

        If IsDate(txtHandoverDate.Text) Then
            txtHandoverDate.Text = Format(Convert.ToDateTime(txtHandoverDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
        Else
            cvHandoverDate.ErrorMessage = Resources.Message.JoinedDateFormat
        End If
    End Sub

    Protected Sub cvOfficialLastDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim cvOfficialLastDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvOfficialLastDate"), CustomValidator)
        If (Trim(txtOfficialLastDate.Text) = "") And (Trim(txtPhysicalLastDate.Text) <> "") Then
            args.IsValid = False
            cvOfficialLastDate.ErrorMessage = Resources.Message.OfficialLastDateRequired
            Exit Sub
        ElseIf (Trim(txtOfficialLastDate.Text) <> "") Then
            If IsDate(txtOfficialLastDate.Text) Then
                args.IsValid = True

                If (Trim(txtOfficialLastDate.Text) <> "") And (Trim(txtPhysicalLastDate.Text) <> "") Then
                    Dim dtOfficialLastDate As Date = GeneralManager.GetFormattedDate(txtOfficialLastDate.Text)
                    Dim dtPhysicalLastDate As Date = GeneralManager.GetFormattedDate(txtPhysicalLastDate.Text)
                    If (dtPhysicalLastDate > dtOfficialLastDate) Then
                        args.IsValid = False
                        cvOfficialLastDate.ErrorMessage = Resources.Message.PhysicalOfficialLastDate
                    End If
                End If

            Else
                args.IsValid = False
            End If
        End If
    End Sub

    Protected Sub txtOfficialLastDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim cvOfficialLastDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvOfficialLastDate"), CustomValidator)

        If IsDate(txtOfficialLastDate.Text) Then
            txtOfficialLastDate.Text = Format(Convert.ToDateTime(txtOfficialLastDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
            If Trim(txtPhysicalLastDate.Text) = "" Then
                txtPhysicalLastDate.Text = txtOfficialLastDate.Text
                txtResignationEmail_OnValueChanged()
            End If
        Else
            cvOfficialLastDate.ErrorMessage = Resources.Message.OfficialLastDateFormat
        End If
    End Sub

    Protected Sub cvPhysicalLastDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim cvPhysicalLastDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvPhysicalLastDate"), CustomValidator)
        If IsDate(txtPhysicalLastDate.Text) Then
            args.IsValid = True

            If (Trim(txtOfficialLastDate.Text) <> "") And (Trim(txtPhysicalLastDate.Text) <> "") Then
                Dim dtOfficialLastDate As Date = GeneralManager.GetFormattedDate(txtOfficialLastDate.Text)
                Dim dtPhysicalLastDate As Date = GeneralManager.GetFormattedDate(txtPhysicalLastDate.Text)
                If (dtPhysicalLastDate > dtOfficialLastDate) Then
                    args.IsValid = False
                    cvPhysicalLastDate.ErrorMessage = Resources.Message.PhysicalOfficialLastDate
                End If
            End If

        Else
            args.IsValid = False
        End If

    End Sub

    Protected Sub txtPhysicalLastDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim cvPhysicalLastDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvPhysicalLastDate"), CustomValidator)

        If IsDate(txtPhysicalLastDate.Text) Then
            txtPhysicalLastDate.Text = Format(Convert.ToDateTime(txtPhysicalLastDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
            txtResignationEmail_OnValueChanged()
        Else
            cvPhysicalLastDate.ErrorMessage = Resources.Message.PhysicalLastDateFormat
        End If
    End Sub

    Protected Sub txtOrgStruct_OnValueChanged()
        Dim lstOrgStruct As DropDownList
        Dim txtOrgStruct As HiddenField
        Dim btnNewSystemRequest As Button

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstOrgStruct = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
            txtOrgStruct = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
            btnNewSystemRequest = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnNewSystemRequest"), Button)
        Else
            lstOrgStruct = CType(frmEmployee.FindControl("lstOrgStruct"), DropDownList)
            txtOrgStruct = CType(frmEmployee.FindControl("txtOrgStruct"), HiddenField)
            btnNewSystemRequest = CType(frmEmployee.FindControl("btnNewSystemRequest"), Button)
        End If
        If Not lstOrgStruct.Items.FindByValue(txtOrgStruct.Value) Is Nothing Then
            lstOrgStruct.SelectedValue = txtOrgStruct.Value
        End If

    End Sub

    Protected Sub txtDepartment_OnValueChanged()
        Dim lstDepartment As DropDownList
        Dim txtDepartment As HiddenField
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstDepartment = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
            txtDepartment = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDepartment"), HiddenField)
        Else
            lstDepartment = CType(frmEmployee.FindControl("lstDepartment"), DropDownList)
            txtDepartment = CType(frmEmployee.FindControl("txtDepartment"), HiddenField)
        End If
        If Not lstDepartment.Items.FindByValue(txtDepartment.Value) Is Nothing Then
            lstDepartment.SelectedValue = txtDepartment.Value
        End If

    End Sub

    Protected Sub txtPositionType_OnValueChanged()
        Dim lstPositionType As DropDownList
        Dim txtPositionType As HiddenField
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstPositionType = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
            txtPositionType = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPositionType"), HiddenField)
        Else
            lstPositionType = CType(frmEmployee.FindControl("lstPositionType"), DropDownList)
            txtPositionType = CType(frmEmployee.FindControl("txtPositionType"), HiddenField)
        End If

        If Not lstPositionType.Items.FindByValue(txtPositionType.Value) Is Nothing Then
            lstPositionType.SelectedValue = txtPositionType.Value
        Else
            If txtPositionType.Value <> "" Then
                Dim objMaster As Master
                Dim objMessage As MessageObject = New MessageObject()
                objMaster = MasterManager.GetMaster(txtPositionType.Value, "SYSPOSITIONTYPE", objMessage)
                If Not objMaster Is Nothing Then
                    lstPositionType.Items.Add(New ListItem(objMaster.Description, objMaster.Code))
                    lstPositionType.SelectedValue = txtPositionType.Value
                Else
                    If lstPositionType.Items.Count > 1 Then
                        If lstPositionType.Items(0).Value <> "" Then
                            GeneralManager.AddBlankDropDown(lstPositionType, "")
                        End If
                    End If
                End If
            End If

        End If

    End Sub

    Protected Sub txtReportingTo_OnValueChanged()
        Dim lstReportingTo As DropDownList
        Dim txtReportingTo As HiddenField
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstReportingTo = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo"), DropDownList)
            txtReportingTo = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtReportingTo"), HiddenField)
        Else
            lstReportingTo = CType(frmEmployee.FindControl("lstReportingTo"), DropDownList)
            txtReportingTo = CType(frmEmployee.FindControl("txtReportingTo"), HiddenField)
        End If
        If Not lstReportingTo.Items.FindByValue(txtReportingTo.Value) Is Nothing Then
            lstReportingTo.SelectedValue = txtReportingTo.Value
        Else
            Dim objMessage As MessageObject = New MessageObject
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtReportingTo.Value, objMessage)
            Dim strReportingToName As String = txtReportingTo.Value
            If objEmployee IsNot Nothing Then
                strReportingToName = objEmployee.Employee_Name & " (" & txtReportingTo.Value & ")"
            End If
            lstReportingTo.Items.Add(New ListItem(strReportingToName, txtReportingTo.Value))
            lstReportingTo.SelectedValue = txtReportingTo.Value
        End If

    End Sub

    Protected Sub txtReportingToSec_OnValueChanged()
        Dim lstReportingTo_Sec As DropDownList
        Dim txtReportingTo_Sec As HiddenField
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstReportingTo_Sec = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo_Sec"), DropDownList)
            txtReportingTo_Sec = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtReportingTo_Sec"), HiddenField)
        Else
            lstReportingTo_Sec = CType(frmEmployee.FindControl("lstReportingTo_Sec"), DropDownList)
            txtReportingTo_Sec = CType(frmEmployee.FindControl("txtReportingTo"), HiddenField)
        End If
        If Not lstReportingTo_Sec.Items.FindByValue(txtReportingTo_Sec.Value) Is Nothing Then
            lstReportingTo_Sec.SelectedValue = txtReportingTo_Sec.Value
        Else
            Dim objMessage As MessageObject = New MessageObject
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtReportingTo_Sec.Value, objMessage)
            Dim strReportingToName As String = txtReportingTo_Sec.Value
            If objEmployee IsNot Nothing Then
                strReportingToName = objEmployee.Employee_Name & " (" & txtReportingTo_Sec.Value & ")"
            End If
            lstReportingTo_Sec.Items.Add(New ListItem(strReportingToName, txtReportingTo_Sec.Value))
            lstReportingTo_Sec.SelectedValue = txtReportingTo_Sec.Value
        End If

    End Sub

    Protected Sub txtHOD_OnValueChanged()
        Dim lstHOD As DropDownList
        Dim txtHOD As HiddenField

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstHOD = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHOD"), DropDownList)
            txtHOD = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtHOD"), HiddenField)
        Else
            lstHOD = CType(frmEmployee.FindControl("lstHOD"), DropDownList)
            txtHOD = CType(frmEmployee.FindControl("txtHOD"), HiddenField)
        End If
        If Not lstHOD.Items.FindByValue(txtHOD.Value) Is Nothing Then
            lstHOD.SelectedValue = txtHOD.Value
        Else
            Dim objMessage As MessageObject = New MessageObject
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtHOD.Value, objMessage)
            Dim strHODName As String = txtHOD.Value
            If objEmployee IsNot Nothing Then
                strHODName = objEmployee.Employee_Name & " (" & txtHOD.Value & ")"
            End If
            lstHOD.Items.Add(New ListItem(strHODName, txtHOD.Value))
            lstHOD.SelectedValue = txtHOD.Value
        End If

    End Sub

    Protected Sub txtEmpGroup_OnValueChanged()
        Dim lstEmpGroup As DropDownList
        Dim txtEmpGroup As HiddenField

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstEmpGroup = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstEmpGroup"), DropDownList)
            txtEmpGroup = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmpGroup"), HiddenField)
        Else
            lstEmpGroup = CType(frmEmployee.FindControl("lstEmpGroup"), DropDownList)
            txtEmpGroup = CType(frmEmployee.FindControl("txtEmpGroup"), HiddenField)
        End If
        If Not lstEmpGroup.Items.FindByValue(txtEmpGroup.Value) Is Nothing Then
            lstEmpGroup.SelectedValue = txtEmpGroup.Value
        Else
            lstEmpGroup.Items.Add(New ListItem(txtEmpGroup.Value, txtEmpGroup.Value))
        End If

    End Sub


    Protected Sub txtLocationMaster_OnValueChanged()
        Dim lstLocationMaster As DropDownList
        Dim txtLocationMaster As HiddenField
        Dim lblLocationValue As Label

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstLocationMaster = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMaster"), DropDownList)
            txtLocationMaster = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocationMaster"), HiddenField)
            lblLocationValue = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblLocationValue"), Label)
        Else
            lstLocationMaster = CType(frmEmployee.FindControl("lstLocationMaster"), DropDownList)
            txtLocationMaster = CType(frmEmployee.FindControl("txtLocationMaster"), HiddenField)
            lblLocationValue = CType(frmEmployee.FindControl("lblLocationValue"), Label)
        End If

        If GeneralManager.GetEmployeeLocationMaster = False Then
            If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
                Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
                lblLocationValue.Text = txtLocation.Text
            End If
        Else
            'If Not lstLocationMaster.Items.FindByValue(txtLocationMaster.Value) Is Nothing Then
            '    lstLocationMaster.SelectedValue = txtLocationMaster.Value
            '    lblLocationValue.Text = lstLocationMaster.SelectedItem.Text
            'Else
            '    lstLocationMaster.Items.Add(New ListItem(txtLocationMaster.Value, txtLocationMaster.Value))
            '    lblLocationValue.Text = txtLocationMaster.Value
            'End If

            If lstLocationMaster.Items.FindByValue(txtLocationMaster.Value) Is Nothing Then
                Dim selectedLocation = EmployeeLocationManager.GetEmployeeLocation(txtLocationMaster.Value, Nothing)
                If (selectedLocation Is Nothing) Then
                    lstLocationMaster.Items.Add(New ListItem(txtLocationMaster.Value, txtLocationMaster.Value))
                    lblLocationValue.Text = txtLocationMaster.Value
                    lstLocationMaster.SelectedValue = txtLocationMaster.Value
                Else
                    lstLocationMaster.Items.Add(New ListItem(selectedLocation.Description, selectedLocation.Location_ID))
                    If Not (lblLocationValue Is Nothing) Then
                        lblLocationValue.Text = selectedLocation.Location_ID
                    End If
                    lstLocationMaster.SelectedValue = selectedLocation.Location_ID
                End If
            Else
                lstLocationMaster.SelectedValue = txtLocationMaster.Value
            End If
            
        End If

    End Sub

    Protected Sub txtExtNumber_OnValueChanged()
        Dim lstExtNumber As DropDownList
        Dim txtExtNumber As HiddenField

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstExtNumber = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
            txtExtNumber = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtExtNumber"), HiddenField)
        Else
            lstExtNumber = CType(frmEmployee.FindControl("lstExtNumber"), DropDownList)
            txtExtNumber = CType(frmEmployee.FindControl("txtExtNumber"), HiddenField)
        End If
        If Not lstExtNumber.Items.FindByValue(txtExtNumber.Value) Is Nothing Then
            lstExtNumber.SelectedValue = txtExtNumber.Value
        End If

    End Sub

    Protected Sub txtResignationEmail_OnValueChanged()
        Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)
        Dim txtResignationEmail As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtResignationEmail"), HiddenField)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        If chkResignationEmail Is Nothing Then Exit Sub
        If txtPhysicalLastDate Is Nothing Then Exit Sub
        If txtResignationEmail.Value = GeneralManager.GetNoCode Then
            chkResignationEmail.Checked = False
        Else : chkResignationEmail.Checked = True
        End If

    End Sub
    Protected Sub chkResignationEmail_Changed()
        Dim LitResignationEmail As Literal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("LitResignationEmail"), Literal)
        Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)

        If chkResignationEmail.Checked Then
            LitResignationEmail.Text = Resources.Message.ResignationEmailOnWarning
        Else
            LitResignationEmail.Text = Resources.Message.ResignationEmailOffWarning
        End If

    End Sub

    Protected Sub ConfirmationUamAccessMessage()
        Dim litConfirmationUamAccess As Literal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("litConfirmationUamAccess"), Literal)
        Dim txtPositionType As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPositionType"), HiddenField)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)

        If btnUAMAccess IsNot Nothing Then
            If btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess Then
                If txtPositionType.Value = GeneralManager.GetPositionHOD Then
                    litConfirmationUamAccess.Text = Resources.Message.GrantUAMApproverAccessConfirmation
                Else
                    litConfirmationUamAccess.Text = Resources.Message.GrantUAMRequesterAccessConfirmation
                End If
            Else
                litConfirmationUamAccess.Text = Resources.Message.RevokeUAMAccessConfirmation
            End If
        End If

    End Sub


    Protected Sub txtTransferExtNumber_OnValueChanged()
        Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
        Dim txtTransferExtNumber As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferExtNumber"), HiddenField)
        If Not lstTransferExtNumber.Items.FindByValue(txtTransferExtNumber.Value) Is Nothing Then
            lstTransferExtNumber.SelectedValue = txtTransferExtNumber.Value
        End If

    End Sub


    Protected Sub lstOrgStruct_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstOrgStruct As DropDownList = CType(sender, DropDownList)
        If lstOrgStruct.Items.Count > 1 Then
            If lstOrgStruct.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstOrgStruct, "")
            End If
        End If
    End Sub

    Protected Sub lstEmpGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstEmpGroup As DropDownList = CType(sender, DropDownList)
        If lstEmpGroup.Items.Count > 1 Then
            If lstEmpGroup.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstEmpGroup, "")
            End If
        End If
    End Sub


    Protected Sub lstLocationMaster_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstLocationMaster As DropDownList = CType(sender, DropDownList)
        If lstLocationMaster.Items.Count > 1 Then
            If lstLocationMaster.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstLocationMaster, "")
            End If
        End If
    End Sub

    Protected Sub lstDepartment_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstDepartment As DropDownList = CType(sender, DropDownList)
        If lstDepartment.Items.Count > 1 Then
            If lstDepartment.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstDepartment, "")
            End If

            If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
                '--- Filter departments by company name for edit mode only
                Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
                Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
                dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = txtOrgStruct.Value
                dtsDepartmentList.DataBind()
                'lstTransferDepartment.DataBind()
            End If
        End If
    End Sub

    Protected Sub lstReportingTo_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstReportingTo As DropDownList = CType(sender, DropDownList)
        If lstReportingTo.Items.Count > 1 Then
            If lstReportingTo.Items(0).Value <> "" Then

                Call GeneralManager.AddBlankDropDown(lstReportingTo, "")
            ElseIf lstReportingTo.Items(0).Value = "" And lstReportingTo.Items(0).Text = "" Then
                lstReportingTo.Items.RemoveAt(0)
                Call GeneralManager.AddBlankDropDown(lstReportingTo, "")
            End If
        End If
    End Sub

    Protected Sub lstHOD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstHOD As DropDownList = CType(sender, DropDownList)
        If lstHOD.Items.Count > 1 Then
            If lstHOD.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstHOD, "")
            End If
        End If
    End Sub

    Protected Sub lstExtNumber_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstExtNumber As DropDownList = CType(sender, DropDownList)
        If lstExtNumber.Items.Count >= 1 Then
            If lstExtNumber.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstExtNumber, "")
            End If
        End If
    End Sub


    Protected Sub lstTransferExtNumber_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
        If lstTransferExtNumber.Items.Count > 1 Then
            If lstTransferExtNumber.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstTransferExtNumber, "")
            End If
        End If
    End Sub

    Protected Sub lstPositionType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstPositionType As DropDownList = CType(sender, DropDownList)
        If lstPositionType.Items.Count > 1 Then
            If lstPositionType.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstPositionType, "")
            End If
        End If
    End Sub


    Protected Sub lstBankAccountBankCode_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstBank_Account_Bank_Code As DropDownList = CType(sender, DropDownList)
        Dim dvBankList As DataView = CType(dtsBankList.Select(), DataView)
        'If dvBankList IsNot Nothing Then
        '  Dim dtBankList As DataTable = dvBankList.ToTable()
        '  ViewState("MasterEmployeeBankList") = dtsBankList
        'End If
        If lstBank_Account_Bank_Code.Items.Count > 1 Then
            If lstBank_Account_Bank_Code.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstBank_Account_Bank_Code, "")
            End If
        End If
    End Sub

    Protected Sub lstBankAccountBranchCode_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstBank_Account_Branch_Code As DropDownList = CType(sender, DropDownList)
        Dim dvBankList As DataView = CType(dtsBankBranchList.Select(), DataView)
        'If dvBankList IsNot Nothing Then
        '  Dim dtBankList As DataTable = dvBankList.ToTable()
        '  ViewState("MasterEmployeeBankBranchList") = dtsBankList
        'End If
        If lstBank_Account_Branch_Code.Items.Count > 1 Then
            If lstBank_Account_Branch_Code.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstBank_Account_Branch_Code, "")
            End If
        ElseIf lstBank_Account_Branch_Code.Items.Count = 1 Then
            lstBankAccountBranchCode_SelectedIndexChanged()
        End If
    End Sub


    Protected Sub lstPositionType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            ConfirmationUamAccessMessage()
        End If

    End Sub

    'Protected Sub lstPositionType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    '    Dim lstPositionType As DropDownList
    '    Dim chkRCS As CheckBox
    '    Dim chkTravel As CheckBox
    '    Dim chkUAM As CheckBox
    '    Dim chkEPortal As CheckBox
    '    Dim chkOAS As CheckBox

    '    If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
    '        lstPositionType = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
    '        chkRCS = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
    '        chkTravel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
    '        chkUAM = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
    '        chkEPortal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkEPortal"), CheckBox)
    '        chkOAS = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkOAS"), CheckBox)

    '        ConfirmationUamAccessMessage()
    '    Else
    '        lstPositionType = CType(frmEmployee.FindControl("lstPositionType"), DropDownList)
    '        chkRCS = CType(frmEmployee.FindControl("chkRCS"), CheckBox)
    '        chkTravel = CType(frmEmployee.FindControl("chkTravel"), CheckBox)
    '        chkUAM = CType(frmEmployee.FindControl("chkUAM"), CheckBox)
    '        chkEPortal = CType(frmEmployee.FindControl("chkEPortal"), CheckBox)
    '        chkOAS = CType(frmEmployee.FindControl("chkOAS"), CheckBox)
    '    End If



    '    If lstPositionType.SelectedValue = GeneralManager.GetPositionTemporaryStaff Then
    '        chkRCS.Checked = False
    '        chkTravel.Checked = False
    '        chkUAM.Checked = False
    '        chkUAM.Enabled = True
    '        chkEPortal.Checked = True
    '    ElseIf lstPositionType.SelectedValue = GeneralManager.GetPositionNormalStaffNoAccess Then
    '        chkRCS.Checked = False
    '        chkTravel.Checked = False
    '        chkUAM.Checked = False
    '        chkUAM.Enabled = True
    '        chkEPortal.Checked = False
    '    ElseIf lstPositionType.SelectedValue = GeneralManager.GetPositionHOD Or
    '      lstPositionType.SelectedValue = GeneralManager.GetPositionSupervisor Or
    '      lstPositionType.SelectedValue = GeneralManager.GetPositionRequester Then
    '        chkRCS.Checked = True
    '        chkTravel.Checked = True
    '        chkUAM.Checked = True
    '        chkUAM.Enabled = False
    '        chkEPortal.Checked = True
    '    Else
    '        chkRCS.Checked = True
    '        chkTravel.Checked = True
    '        chkUAM.Checked = False
    '        chkUAM.Enabled = True
    '        chkEPortal.Checked = True
    '    End If
    '    chkOAS.Checked = True
    'End Sub

    Protected Sub lstDepartment_SelectedIndexChanged()
        Dim lstDepartment As DropDownList
        Dim lstHod As DropDownList
        Dim chkFilteredByDept As CheckBox

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstDepartment = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
            lstHod = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHod"), DropDownList)
            chkFilteredByDept = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkFilteredByDept"), CheckBox)
        Else
            lstDepartment = CType(frmEmployee.FindControl("lstDepartment"), DropDownList)
            lstHod = CType(frmEmployee.FindControl("lstHod"), DropDownList)
            chkFilteredByDept = CType(frmEmployee.FindControl("chkFilteredByDept"), CheckBox)
        End If

        If lstDepartment.SelectedValue = "" Or chkFilteredByDept.Checked = "False" Then
            dtsHODList.SelectParameters("rStrDepartmentCode").DefaultValue = ""
        Else
            dtsHODList.SelectParameters("rStrDepartmentCode").DefaultValue = lstDepartment.SelectedValue
        End If
        dtsHODList.DataBind()
        lstHod.DataBind()
    End Sub


    Protected Sub lstTransferDepartment_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
        Dim txtTransferHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferHOD"), HiddenField)
        Dim chkTransferFilteredByDept As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTransferFilteredByDept"), CheckBox)

        If lstTransferDepartment.SelectedValue = "" Or chkTransferFilteredByDept.Checked = "False" Then
            dtsTransferHODList.SelectParameters("rStrDepartmentCode").DefaultValue = ""
        Else
            dtsTransferHODList.SelectParameters("rStrDepartmentCode").DefaultValue = lstTransferDepartment.SelectedValue
        End If
        txtTransferHOD.Value = ""
        dtsTransferHODList.DataBind()
        lstTransferHOD.DataBind()

    End Sub

    Protected Sub lstStatusCode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
        Dim pnlAutoCreateAccount As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlAutoCreateAccount"), Panel)
        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT
            lstPositionType_SelectedIndexChanged(Nothing, Nothing)
            If lstStatusCode.SelectedValue = GeneralManager.GetStatusActive And lstStatusCode.Visible = True And btnLockModeEmployee.CommandArgument = "View" Then
                pnlAutoCreateAccount.Visible = True
            Else
                pnlAutoCreateAccount.Visible = False
            End If
        Else
            pnlAutoCreateAccount.Visible = False
        End If
    End Sub

    Protected Sub lstOrgStruct_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)



        Dim objMessage As MessageObject = New MessageObject

        Dim lstOrgStruct As DropDownList
        Dim lstDepartment As DropDownList
        Dim txtOrgStruct As HiddenField
        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstOrgStruct = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
            lstDepartment = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
            txtOrgStruct = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
        Else
            lstOrgStruct = CType(frmEmployee.FindControl("lstOrgStruct"), DropDownList)
            lstDepartment = CType(frmEmployee.FindControl("lstDepartment"), DropDownList)
            txtOrgStruct = CType(frmEmployee.FindControl("txtOrgStruct"), HiddenField)
        End If


        dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = lstOrgStruct.SelectedValue
        If txtOrgStruct IsNot Nothing Then
            txtOrgStruct.Value = lstOrgStruct.SelectedValue
        End If

        If lstOrgStruct.SelectedValue = "" Then
            lstDepartment.Items.Clear()
            dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = "_______"
        Else
            dtsDepartmentList.DataBind()
            lstDepartment.DataBind()
        End If


        If GeneralManager.GetEmployeeLocationMaster Then

            Dim lstLocationMaster As DropDownList
            Dim lblLocationValue As Label
            Dim txtLocation As TextBox

            If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
                lstLocationMaster = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMaster"), DropDownList)
                lblLocationValue = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblLocationValue"), Label)
                txtLocation = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
            Else
                lstLocationMaster = CType(frmEmployee.FindControl("lstLocationMaster"), DropDownList)
                lblLocationValue = CType(frmEmployee.FindControl("lblLocationValue"), Label)
                txtLocation = CType(frmEmployee.FindControl("txtLocation"), TextBox)
            End If




            Dim objOrgStruct As OrgStruct = Nothing
            objOrgStruct = OrgStructManager.GetOrgStruct(lstOrgStruct.SelectedValue, objMessage)
            If Not (objOrgStruct Is Nothing) Then
                dtsLocationList.SelectParameters("rStrSiteID").DefaultValue = objOrgStruct.Parent_OrgStruct_Code
            Else
                dtsLocationList.SelectParameters("rStrSiteID").DefaultValue = "0"
            End If

            dtsLocationList.DataBind()
            lstLocationMaster.DataBind()

            If Not (lblLocationValue Is Nothing) Then
                If Not (lstLocationMaster.SelectedItem Is Nothing) Then
                    lblLocationValue.Text = lstLocationMaster.SelectedItem.Text
                End If
            End If




        End If

    End Sub

    Protected Sub lstExtNumber_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstExtNumber As DropDownList
        Dim txtDIDNumber As TextBox

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstExtNumber = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
            txtDIDNumber = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDIDNumber"), TextBox)
        Else
            lstExtNumber = CType(frmEmployee.FindControl("lstExtNumber"), DropDownList)
            txtDIDNumber = CType(frmEmployee.FindControl("txtDIDNumber"), TextBox)

        End If
        Dim objTelpExt As TelephoneNumber = New TelephoneNumber
        Dim objMessage As MessageObject = New MessageObject

        objTelpExt.DID_No = ""
        objTelpExt = TelephoneNumberManager.GetTelephoneNumber(lstExtNumber.SelectedValue, objMessage)

        txtDIDNumber.Text = objTelpExt.DID_No
    End Sub


    Protected Sub lstBankAccountBankCode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstBankAccountBankCode As DropDownList
        Dim lstBankAccountBranchCode As DropDownList
        Dim txtBankAccountBankCode As HiddenField
        Dim txtBankAccountBranchCode As HiddenField
        Dim txtBankAccountACHBankCode As Label
        Dim txtBankAccountBankName As Label
        Dim txtBank_Account_BranchCodeValue As HiddenField = Nothing


        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            txtBank_Account_BranchCodeValue = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_BranchCodeValue"), HiddenField)
            lstBankAccountBankCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstBank_Account_Bank_Code"), DropDownList)
            lstBankAccountBranchCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstBank_Account_Branch_Code"), DropDownList)
            txtBankAccountBankCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Bank_Code"), HiddenField)
            txtBankAccountBranchCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Branch_Code"), HiddenField)
            txtBankAccountACHBankCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_ACHBank_Code"), Label)
            txtBankAccountBankName = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Bank_Name"), Label)
        Else
            lstBankAccountBankCode = CType(frmEmployee.FindControl("lstBank_Account_Bank_Code"), DropDownList)
            lstBankAccountBranchCode = CType(frmEmployee.FindControl("lstBank_Account_Branch_Code"), DropDownList)
            txtBankAccountBankCode = CType(frmEmployee.FindControl("txtBank_Account_Bank_Code"), HiddenField)
            txtBankAccountBranchCode = CType(frmEmployee.FindControl("txtBank_Account_Branch_Code"), HiddenField)
            txtBankAccountACHBankCode = CType(frmEmployee.FindControl("txtBank_Account_ACHBank_Code"), Label)
            txtBankAccountBankName = CType(frmEmployee.FindControl("txtBank_Account_Bank_Name"), Label)

        End If
        If txtBank_Account_BranchCodeValue IsNot Nothing And lstBankAccountBankCode.SelectedValue = "" Then
            dtsBankBranchList.SelectParameters("rStrBranchCode").DefaultValue = txtBank_Account_BranchCodeValue.Value
        Else
            dtsBankBranchList.SelectParameters("rStrBranchCode").DefaultValue = lstBankAccountBankCode.SelectedValue
        End If
        Dim objMessage As MessageObject = New MessageObject
        Dim objMasterEmployeeBank As Employee = EmployeeManager.GetMasterEmployeeBankByBranchCode(lstBankAccountBankCode.SelectedValue, objMessage)

        If objMasterEmployeeBank IsNot Nothing Then
            ViewState("MasterEmployeeBankBranchList") = objMasterEmployeeBank.EmployeeBankList
        End If
        If txtBankAccountBranchCode IsNot Nothing Then
            txtBankAccountBranchCode.Value = lstBankAccountBankCode.SelectedValue
        End If
        If txtBankAccountBankCode IsNot Nothing And objMasterEmployeeBank IsNot Nothing Then
            txtBankAccountBankCode.Value = objMasterEmployeeBank.Bank_Account_BankCode
        End If
        If txtBankAccountACHBankCode IsNot Nothing And objMasterEmployeeBank IsNot Nothing Then
            txtBankAccountACHBankCode.Text = objMasterEmployeeBank.Bank_Account_ACHBankCode
        End If
        If txtBankAccountBankName IsNot Nothing And objMasterEmployeeBank IsNot Nothing Then
            txtBankAccountBankName.Text = objMasterEmployeeBank.Bank_Account_BankName
        End If
        If lstBankAccountBankCode.SelectedValue = "" Then
            lstBankAccountBranchCode.Items.Clear()
            dtsBankBranchList.SelectParameters("rStrBranchCode").DefaultValue = "_______"

        Else
            dtsBankBranchList.DataBind()
            lstBankAccountBranchCode.DataBind()
        End If
        lstBankAccountBranchCode_SelectedIndexChanged()
    End Sub


    Protected Sub lstBankAccountBranchCode_SelectedIndexChanged()

        Dim lstBankAccountBranchCode As DropDownList
        Dim txtBankAccountACHBranchCode As Label
        Dim txtBankAccountBranchName As Label
        Dim txtBankAccountSwiftCode As Label
        Dim lstBranchList As List(Of Employee.Employee_Bank) = ViewState("MasterEmployeeBankBranchList")

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            lstBankAccountBranchCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstBank_Account_Branch_Code"), DropDownList)
            txtBankAccountACHBranchCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_ACHBranch_Code"), Label)
            txtBankAccountBranchName = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Branch_Name"), Label)
            txtBankAccountSwiftCode = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Swift_Code"), Label)
        Else
            lstBankAccountBranchCode = CType(frmEmployee.FindControl("lstBank_Account_Branch_Code"), DropDownList)
            txtBankAccountACHBranchCode = CType(frmEmployee.FindControl("txtBank_Account_ACHBranch_Code"), Label)
            txtBankAccountBranchName = CType(frmEmployee.FindControl("txtBank_Account_Branch_Name"), Label)
            txtBankAccountSwiftCode = CType(frmEmployee.FindControl("txtBank_Account_Swift_Code"), Label)
        End If
        txtBankAccountBranchName.Text = ""
        txtBankAccountSwiftCode.Text = ""
        If txtBankAccountACHBranchCode IsNot Nothing Then txtBankAccountACHBranchCode.Text = lstBankAccountBranchCode.SelectedValue
        If lstBranchList IsNot Nothing Then
            For Each objBranch In lstBranchList
                If objBranch.ACHBranch_Code = txtBankAccountACHBranchCode.Text Then
                    If txtBankAccountBranchName IsNot Nothing Then txtBankAccountBranchName.Text = objBranch.Branch_Name
                    If txtBankAccountSwiftCode IsNot Nothing Then txtBankAccountSwiftCode.Text = objBranch.Swift_Code
                    Exit For
                End If
            Next
        End If



    End Sub



    Protected Sub txtRequiredEmail_OnValueChanged()
        Dim chkRequiredEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRequiredEmail"), CheckBox)
        Dim txtRequiredEmail As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtRequiredEmail"), HiddenField)
        If chkRequiredEmail Is Nothing Then Exit Sub
        If txtRequiredEmail.Value = GeneralManager.GetNoCode Then
            chkRequiredEmail.Checked = False
        Else : chkRequiredEmail.Checked = True
        End If

    End Sub


    Protected Sub chkRequiredEmail_CheckedChanged()

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            Dim chkRequiredEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRequiredEmail"), CheckBox)
        Else

        End If
    End Sub


    Protected Sub chkExtNumberAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
            Dim lstExtNumber As DropDownList
            Dim chkExtNumberAll As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkExtNumberAll"), CheckBox)
            lstExtNumber = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)

            If chkExtNumberAll.Checked = True Then
                dtsTelpNo.SelectParameters("rStrStatusCode").DefaultValue = ""
                dtsTelpNo.DataBind()
                lstExtNumber.DataBind()
            Else
                dtsTelpNo.SelectParameters("rStrStatusCode").DefaultValue = GeneralManager.GetStatusActive
                dtsTelpNo.DataBind()
                lstExtNumber.DataBind()
            End If
        End If
    End Sub


    Protected Sub lstTransferExtNumber_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
        Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)
        Dim objTelpExt As TelephoneNumber = New TelephoneNumber
        Dim objMessage As MessageObject = New MessageObject

        objTelpExt.DID_No = ""
        objTelpExt = TelephoneNumberManager.GetTelephoneNumber(lstTransferExtNumber.SelectedValue, objMessage)

        txtTransferDIDNumber.Text = objTelpExt.DID_No
    End Sub

    Protected Sub UpdateRcsEmployeeDetails()
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)

        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name"), TextBox)
        Dim txtBank_Account_No As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_No"), TextBox)
        Dim txtBank_Account_BankCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Bank_Code"), HiddenField)
        Dim txtBank_Account_BranchCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Branch_Code"), HiddenField)
        Dim txtBank_Account_ACHBranch_Code As Label = CType(frmEmployee.FindControl("txtBank_Account_ACHBranch_Code"), Label)
        Dim lstEmpGroup As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstEmpGroup"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject
        Dim strRCSSystemCode As String = ""

        Dim lstRCSSystemCode As List(Of String) = New List(Of String)
        Dim j As Integer = 0
        Dim intRCSDepartment As Integer = 0

        lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "RCSUserBrowse.aspx", objMessage)
        If lstRCSSystemCode.Count > 0 Then
            For j = 0 To lstRCSSystemCode.Count - 1
                strRCSSystemCode = lstRCSSystemCode.Item(j)

                'get RCS DepartmentID
                intRCSDepartment = RCSManager.UpdateRCSDepartment(strRCSSystemCode, lstDepartment.SelectedItem.Text)

                Dim objRCS As RCS = New RCS

                Dim intRCSUserID As Integer = 0
                intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, txtEmployeeID.Text, objMessage)
                'intRCSUserID = RCSManager.GetUserIDByADAccount(strRCSSystemCode, objEmployee.AD_Account, objMessage)
                If intRCSUserID <> 0 Then
                    'update temp table
                    objRCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage)
                    If objRCS.User_ID <> "0" Then
                        objRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objRCS.User_Name = txtEmployeeName.Text
                        objRCS.Full_Name = txtBank_Account_Name.Text
                        objRCS.Bank_Account_No = txtBank_Account_No.Text
                        objRCS.Bank_Code = txtBank_Account_BankCode.Value
                        objRCS.Branch_Code = txtBank_Account_BranchCode.Value
                        objRCS.Employee_Group = lstEmpGroup.SelectedValue
                        objRCS.Department_ID = intRCSDepartment
                        RCSManager.InsertUpdateUserOnly(objRCS, GeneralManager.GetConnectionString)
                    End If

                    'update live table
                    objRCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage, GeneralManager.GetConnectionString)
                    If objRCS.User_ID <> "0" Then
                        objRCS.Source_Table_Type = ""
                        objRCS.Full_Name = txtBank_Account_Name.Text
                        objRCS.Bank_Account_No = txtBank_Account_No.Text
                        objRCS.Bank_Code = txtBank_Account_BankCode.Value
                        objRCS.Branch_Code = txtBank_Account_BranchCode.Value
                        objRCS.Employee_Group = lstEmpGroup.SelectedValue
                        objRCS.Department_ID = intRCSDepartment
                        RCSManager.InsertUpdateUserOnly(objRCS, GeneralManager.GetConnectionString)
                    End If

                Else
                    ShowPopupMessage(Resources.ErrorMsg.NoRCSAccount, "E")
                    Return
                End If
            Next
        End If
    End Sub

    Protected Sub UpdateTravelEmployeeDetails()
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim lstEmpGroup As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstEmpGroup"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject
        Dim strTravelSystemCode As String = ""

        Dim lstTravelSystemCode As List(Of String) = New List(Of String)
        Dim j As Integer = 0
        lstTravelSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "HDPUserBrowse.aspx", objMessage)

        For j = 0 To lstTravelSystemCode.Count - 1
            strTravelSystemCode = lstTravelSystemCode.Item(j)

            If Not HDPManager.CheckEmpGroupColumnExists(strTravelSystemCode, objMessage) Then Continue For

            Dim objTravel As HDP = New HDP

            Dim intTravelUserID As Integer = HDPManager.GetUserIDByEmployeeID(strTravelSystemCode, txtEmployeeID.Text, objMessage)

            If intTravelUserID <> 0 Then
                'update temp table
                objTravel = HDPManager.GetUser(strTravelSystemCode, GeneralManager.GetTemporaryTable, intTravelUserID, objMessage)
                If objTravel.User_ID <> "0" Then
                    objTravel.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objTravel.Employee_Group = lstEmpGroup.SelectedValue
                    HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
                End If

                'update live table
                objTravel = HDPManager.GetUser(strTravelSystemCode, "", intTravelUserID, objMessage, GeneralManager.GetConnectionString)
                If objTravel.User_ID <> "0" Then
                    objTravel.Source_Table_Type = ""
                    objTravel.Employee_Group = lstEmpGroup.SelectedValue
                    HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
                End If
            Else
                ShowPopupMessage(Resources.ErrorMsg.NoTravelAccount, "E")
                Return
            End If
        Next
    End Sub



    Protected Sub SetTransferButton(ByVal rBool As Boolean)
        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferSave"), Button)
        Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)
        Dim btnTransferCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferCancel"), Button)

        btnTransferLockMode.Visible = rBool
        btnTransferSave.Visible = rBool
        btnTransferDelete.Visible = rBool
        btnTransferCancel.Visible = rBool
    End Sub

    'cs:22 jan 2014 - Transfer Department
    'Protected Sub cvTransferDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    '    Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
    '    If IsDate(txtTransferDate.Text) Then
    '        args.IsValid = True
    '    Else
    '        args.IsValid = False
    '    End If

    'End Sub

    'Protected Sub txtTransferDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
    '    Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
    '    Dim cvTransferDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvTransferDate"), CustomValidator)

    '    If IsDate(txtTransferDate.Text) Then
    '        txtTransferDate.Text = Format(Convert.ToDateTime(txtTransferDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    '    Else
    '        cvTransferDate.ErrorMessage = Resources.Message.TransferDateFormat
    '    End If
    'End Sub

    Protected Sub txtTransferDepartment_OnValueChanged()
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim txtTransferDepartment As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDepartment"), HiddenField)
        If Not lstTransferDepartment.Items.FindByValue(txtTransferDepartment.Value) Is Nothing Then
            lstTransferDepartment.SelectedValue = txtTransferDepartment.Value
        End If

    End Sub

    'Protected Sub hdLocationMasterTransfer_OnValueChanged()
    '    Dim lstLocationMasterTransfer As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMasterTransfer"), DropDownList)
    '    Dim hdLocationMasterTransfer As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("hdLocationMasterTransfer"), HiddenField)
    '    If Not lstLocationMasterTransfer.Items.FindByValue(hdLocationMasterTransfer.Value) Is Nothing Then
    '        lstLocationMasterTransfer.SelectedValue = hdLocationMasterTransfer.Value
    '    End If

    'End Sub




    Protected Sub txtTransferPositionType_OnValueChanged()
        Dim lstTransferPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferPositionType"), DropDownList)
        Dim txtTransferPositionType As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferPositionType"), HiddenField)
        If Not lstTransferPositionType.Items.FindByValue(txtTransferPositionType.Value) Is Nothing Then
            lstTransferPositionType.SelectedValue = txtTransferPositionType.Value
        Else
            If txtTransferPositionType.Value <> "" Then
                Dim objMaster As Master
                Dim objMessage As MessageObject = New MessageObject()
                objMaster = MasterManager.GetMaster(txtTransferPositionType.Value, "SYSPOSITIONTYPE", objMessage)
                If Not objMaster Is Nothing Then
                    lstTransferPositionType.Items.Add(New ListItem(objMaster.Description, objMaster.Code))
                    lstTransferPositionType.SelectedValue = txtTransferPositionType.Value
                Else
                    If lstTransferPositionType.Items.Count > 1 Then
                        If lstTransferPositionType.Items(0).Value <> "" Then
                            GeneralManager.AddBlankDropDown(lstTransferPositionType, "")
                        End If
                    End If
                End If
            End If

        End If

    End Sub

    Protected Sub txtTransferReportingTo_OnValueChanged()
        Dim lstTransferReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferReportingTo"), DropDownList)
        Dim txtTransferReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferReportingTo"), HiddenField)
        If Not lstTransferReportingTo.Items.FindByValue(txtTransferReportingTo.Value) Is Nothing Then
            lstTransferReportingTo.SelectedValue = txtTransferReportingTo.Value
        End If

    End Sub

    Protected Sub txtTransferHOD_OnValueChanged()
        Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
        Dim txtTransferHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferHOD"), HiddenField)
        If Not lstTransferHOD.Items.FindByValue(txtTransferHOD.Value) Is Nothing Then
            lstTransferHOD.SelectedValue = txtTransferHOD.Value
        End If

    End Sub

    Protected Sub lstTransferDepartment_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
        Dim txtTransferDepartment As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDepartment"), HiddenField)
        Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)

        If txtOrgStruct.Value = "" Then
            lstTransferDepartment.Items.Clear()
            Call GeneralManager.AddBlankDropDown(lstTransferDepartment, "")
        Else
            dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = txtOrgStruct.Value
            dtsDepartmentList.DataBind()
            'lstTransferDepartment.DataBind() '--- it occurres recursive call
            If lstTransferDepartment.Items.Count > 0 Then
                If lstTransferDepartment.Items(0).Value <> "" Then
                    Call GeneralManager.AddBlankDropDown(lstTransferDepartment, "")
                End If
            End If
        End If

        'If lstTransferDepartment.Items.Count > 1 Then
        '    If lstTransferDepartment.Items(0).Value <> "" Then
        '        Call GeneralManager.AddBlankDropDown(lstTransferDepartment, "")
        '    End If
        'Else
        '    'Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)


        '    If txtOrgStruct.Value = "" Then
        '        lstTransferDepartment.Items.Clear()
        '        dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = "_______"
        '    Else
        '        dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = txtOrgStruct.Value
        '        dtsDepartmentList.DataBind()
        '        'lstTransferDepartment.DataBind() '--- it occurres recursive call
        '        If lstTransferDepartment.Items.Count > 0 Then
        '            If lstTransferDepartment.Items(0).Value <> "" Then
        '                Call GeneralManager.AddBlankDropDown(lstTransferDepartment, "")
        '            End If
        '        End If
        '    End If
        'End If
        lstTransferDepartment.SelectedIndex = lstTransferDepartment.Items.IndexOf(lstTransferDepartment.Items.FindByValue(txtTransferDepartment.Value))
    End Sub

    Protected Sub lstTransferReportingTo_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferReportingTo"), DropDownList)
        Dim txtTransferReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferReportingTo"), HiddenField)
        If lstTransferReportingTo.Items.Count > 1 Then
            If lstTransferReportingTo.Items(0).Value <> "" Then

                Call GeneralManager.AddBlankDropDown(lstTransferReportingTo, "")
            ElseIf lstTransferReportingTo.Items(0).Value = "" And lstTransferReportingTo.Items(0).Text = "" Then
                lstTransferReportingTo.Items.RemoveAt(0)
                Call GeneralManager.AddBlankDropDown(lstTransferReportingTo, "")
            End If
            lstTransferReportingTo.SelectedValue = txtTransferReportingTo.Value
        End If
    End Sub

    Protected Sub lstTransferHOD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
        Dim txtTransferHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferHOD"), HiddenField)
        Dim rfvTransferHOD As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferHOD"), RequiredFieldValidator)
        If lstTransferHOD.Items.Count > 1 Then
            If lstTransferHOD.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstTransferHOD, "")
            End If
            lstTransferHOD.SelectedValue = txtTransferHOD.Value
        End If
    End Sub

    Protected Sub lstTransferPositionType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstTransferPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferPositionType"), DropDownList)
        Dim txtTransferPositionType As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferPositionType"), HiddenField)
        If lstTransferPositionType.Items.Count > 1 Then
            If lstTransferPositionType.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstTransferPositionType, "")
            End If
            lstTransferPositionType.SelectedValue = txtTransferPositionType.Value
        End If
    End Sub

    Private Sub SetEnableTransferValue(ByVal rBlnValue As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section controls Transfer Lock Mode Button Enablement.                           ---
        '-----------------------------------------------------------------------------------------
        Dim objUser As User = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim blnAccess As Boolean = False
        objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)
        If objUser IsNot Nothing Then
            blnAccess = True
        End If
        If blnAccess = False Then
            objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
            If objUser IsNot Nothing Then
                blnAccess = True
            End If
        End If
        If blnAccess = False Then
            If (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False Then
                blnAccess = True
            End If
        End If

        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
        Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferSave"), Button)
        Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)
        Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
        Dim chkSilentTransfer As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkSilentTransfer"), CheckBox)

        If blnAccess = True Then
            Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
            Dim lstTransferPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferPositionType"), DropDownList)
            Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
            Dim lstTransferReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferReportingTo"), DropDownList)
            Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
            'Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
            Dim txtTransferDesignation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDesignation"), TextBox)

            'Dim lstLocationMasterTransfer As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstLocationMasterTransfer"), DropDownList)
            Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)


            If (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False And UserManager.GetIsRestrictedAccess("EMHD004", True) = True Then
                lstTransferExtNumber.Enabled = rBlnValue
                lstTransferExtNumber.CssClass = If(rBlnValue, "form-control input cssDropdown", "form-control input cssDropdownDisabled")
                'lstTransferExtNumber.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                btnTransferDelete.Visible = False
            Else
                LockingManager.SetEnableDisableObjectOnForm(Me.frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), rBlnValue)
                txtTransferDesignation.Enabled = rBlnValue
                txtTransferDesignation.CssClass = If(rBlnValue, "form-control input cssTextBoxMandatory", "form-control input cssTextBoxReadOnly")
                txtTransferDesignation.ReadOnly = Not rBlnValue

                'txtTransferDate.ReadOnly = Not rBlnValue
                lstTransferExtNumber.Enabled = rBlnValue
                'txtTransferLocation.ReadOnly = rBlnValue
                'txtTransferDate.CssClass = If(rBlnValue, "form-control input date cssTextBoxMandatory", "form-control input cssTextBoxReadOnly")

                lstTransferExtNumber.CssClass = If(rBlnValue, "form-control input cssDropdown", "form-control input cssDropdownDisabled")
                'txtTransferLocation.CssClass = If(rBlnValue, "form-control input cssTextBox", "form-control input cssTextBoxReadOnly")
                lstTransferDepartment.Enabled = rBlnValue
                lstTransferPositionType.Enabled = rBlnValue
                lstTransferHOD.Visible = rBlnValue
                lstTransferReportingTo.Enabled = rBlnValue
                'lstLocationMasterTransfer.Enabled = rBlnValue
                'lstLocationMasterTransfer.CssClass = If(rBlnValue, "form-control input cssDropdownMandatory", "form-control input cssDropdownDisabled")
                lstTransferDepartment.CssClass = If(rBlnValue, "form-control input cssDropdownMandatory", "form-control input cssDropdownDisabled")
                lstTransferPositionType.CssClass = If(rBlnValue, "form-control input cssDropdownMandatory", "form-control input cssDropdownDisabled")
                lstTransferHOD.CssClass = If(rBlnValue, "form-control input cssDropdownMandatory", "form-control input cssDropdownDisabled")
                lstTransferReportingTo.CssClass = If(rBlnValue, "form-control input cssDropdownMandatory", "form-control input cssDropdownDisabled")

                'txtTransferDate.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'txtTransferDesignation.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'lstTransferExtNumber.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'txtTransferLocation.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'lstTransferDepartment.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'lstTransferPositionType.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'lstTransferHOD.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
                'lstTransferReportingTo.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))

                btnTransferDelete.Visible = rBlnValue
                btnTransferDelete.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")


            End If

            btnTransferSave.Visible = rBlnValue
            btnTransferSave.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        End If
        If (rBlnValue) Then
            btnTransferLockMode.CommandArgument = "View"
            btnTransferLockMode.Text = Resources.Caption.ViewMode & IIf(GeneralManager.GetUserCulture.ToLower() = GeneralManager.GetENLanguage.ToLower(), " ", String.Empty) & Resources.Caption.TransferDept
            btnTransferLockMode.Width = New Unit(178, UnitType.Pixel)
        Else
            btnTransferLockMode.CommandArgument = "Edit"
            btnTransferLockMode.Text = Resources.Caption.EditMode & IIf(GeneralManager.GetUserCulture.ToLower() = GeneralManager.GetENLanguage.ToLower(), " ", String.Empty) & Resources.Caption.TransferDept
        End If

        chkSilentTransfer.Enabled = True
        LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    End Sub

    Protected Sub GvwApplication_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        'If e.Row.RowType = DataControlRowType.DataRow Then
        '  e.Row.DataItem.row("Role") = e.Row.DataItem.row("Role").replace(",", "<br>")
        'End If
    End Sub
    Protected Sub gvwOutstanding_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwOutstanding.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim objRequest As Approval = CType(e.Row.DataItem, Approval)

            Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)
            Dim btnModify As LinkButton = CType(e.Row.Cells(0).FindControl("btnModify"), LinkButton)
            Dim strSystemCode As String = objRequest.System_Code
            Dim strUserID As String = objRequest.User_ID
            Dim strRequestSysNo As String = objRequest.Request_Sys_No
            Dim strNavigateUrl As String = objRequest.Navigate_Url
            Dim strStatus As String = objRequest.Status
            Dim strEmployeeID As String = Request.QueryString("id")

            Dim txtRequestStatus As HiddenField = CType(e.Row.Cells(1).FindControl("txtRequestStatus"), HiddenField)
            Dim objMessage As MessageObject = New MessageObject
            Dim objSystemAccess As New SystemAccess
            Dim strTemporaryTable As String = ""
            Dim strResult As String = ""
            Dim strScript As String = ""

            btnView.Text = Resources.Caption.View
            btnModify.Text = Resources.Caption.Modify
            btnModify.PostBackUrl = strNavigateUrl.Replace("Browse", "Entry") & "?t=" & strSystemCode & "&id=" & strUserID & "&type=O&sourceTable=" & GeneralManager.GetTemporaryTable & "&reqid=" & strRequestSysNo

            If strStatus <> GeneralManager.GetRequestStatusNew And strStatus <> GeneralManager.GetRequestStatusRejected Then
                strScript = ""
                strScript = strScript & "window.open("
                strScript = strScript & "'popup_pages/ViewRequestForm.aspx?"
                strScript = strScript & "reqid=" & strRequestSysNo & "&"
                strScript = strScript & "cat=" & "System" & "&"
                strScript = strScript & "eid=" & strUserID & "&"
                strScript = strScript & "sb=" & 1 & "',"
                strScript = strScript & "'width=800px,"
                strScript = strScript & "height=600px',"
                strScript = strScript & "'scrollbars=no, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no'); "
                btnView.Attributes.Add("OnClick", strScript)
                btnView.Visible = True
                btnModify.Visible = False
            Else
                btnView.Visible = False
                btnModify.Visible = True
            End If
        ElseIf e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(0).Text = Resources.Caption.System
            e.Row.Cells(1).Text = Resources.Caption.RequestType
            e.Row.Cells(2).Text = Resources.Caption.Status
            e.Row.Cells(3).Text = Resources.Caption.RequestDate
            e.Row.Cells(4).Text = Resources.Caption.NavigateUrl
            e.Row.Cells(5).Text = Resources.Caption.SystemCode
            e.Row.Cells(6).Text = Resources.Caption.UserID
            e.Row.Cells(7).Text = Resources.Caption.RequestSysNo
            e.Row.Cells(8).Text = Resources.Caption.View
        End If
    End Sub

    Protected Sub gvwItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwItemITHD.RowDataBound, gvwItemHRADM.RowDataBound, gvwItemCORSEC.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim objRequest As RequestItem = CType(e.Row.DataItem, RequestItem)
            Dim btnViewDetail As LinkButton = CType(e.Row.Cells(0).FindControl("btnViewDetail"), LinkButton)

            Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)
            Dim btnModify As LinkButton = CType(e.Row.Cells(0).FindControl("btnModify"), LinkButton)
            Dim strRequestSysNo As String = objRequest.Request_SysNo
            Dim strRequestStatus As String = objRequest.Status
            Dim strScript As String = ""

            btnView.Text = Resources.Caption.View
            btnModify.Text = Resources.Caption.Modify
            btnModify.PostBackUrl = "RequestItemEntry.aspx" & "?id=" & strRequestSysNo & "&eid=" & Request.QueryString("id")

            If (objRequest.ItemCategory_Code = "SUBSC") Then
                btnView.Visible = False
                btnModify.Visible = False
            ElseIf strRequestStatus <> GeneralManager.GetRequestStatusNew And strRequestStatus <> GeneralManager.GetRequestStatusRejected Then
                strScript = ""
                strScript = strScript & "window.open("
                strScript = strScript & "'popup_pages/ViewRequestForm.aspx?"
                strScript = strScript & "reqid=" & strRequestSysNo & "&"
                strScript = strScript & "cat=" & "Item" & "&"
                strScript = strScript & "eid=" & Request.QueryString("id") & "&"
                strScript = strScript & "sb=" & 1 & "',"
                strScript = strScript & "'Details',"
                strScript = strScript & "'width=800px,"
                strScript = strScript & "height=600px',"
                strScript = strScript & "'scrollbars=no, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no'); "
                btnView.Attributes.Add("OnClick", strScript)
                btnView.Visible = True
                btnModify.Visible = False
            Else
                btnView.Visible = False
                btnModify.Visible = True
            End If
            If btnViewDetail IsNot Nothing Then

                If objRequest.Item_Code = GeneralManager.GetItemBankTokenPhysical Then

                    strScript = ""
                    strScript = strScript & "window.open("
                    strScript = strScript & "'popup_pages/BankTokenDetailPopup.aspx?"
                    strScript = strScript & "id=" & objRequest.BankToken_SysNo & "&"
                    strScript = strScript & "eid=" & Request.QueryString("id") & "&"
                    strScript = strScript & "groupid=" & objRequest.BankToken_CompanyGroup_Code & "',"
                    strScript = strScript & "'Details',"
                    strScript = strScript & "'width=800px,"
                    strScript = strScript & "height=600px',"
                    strScript = strScript & "'scrollbars=1, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no'); "
                    btnViewDetail.Attributes.Add("OnClick", strScript)
                    btnViewDetail.Visible = True
                    btnView.Visible = False
                    btnModify.Visible = False
                Else
                    btnViewDetail.Visible = False
                End If


            End If

        ElseIf e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(0).Text = Resources.Caption.RequestRefNo
            e.Row.Cells(1).Text = Resources.Caption.Item
            e.Row.Cells(2).Text = Resources.Caption.ItemCategory
            e.Row.Cells(3).Text = Resources.Caption.ItemInfo
            e.Row.Cells(4).Text = Resources.Caption.Status
            e.Row.Cells(5).Text = Resources.Caption.IssuedDate
            e.Row.Cells(6).Text = Resources.Caption.ReturnDate
            e.Row.Cells(7).Text = Resources.Caption.ItemProvider
            e.Row.Cells(8).Text = Resources.Caption.UpdateDate
            e.Row.Cells(9).Text = Resources.Caption.View
        End If
    End Sub

    Public Function GetAssets() As DataTable

        Dim dt2 As New DataTable

        Dim objMsg As New MessageObject

        Try
            Dim dt = AMSWebServiceManager.GetAssetList("", GeneralManager.GetAMSCategoryAccessCard, objMsg)
            dt2 = (From dr In dt.AsEnumerable() Where dr.Field(Of String)("Asset_Serial") <> "").CopyToDataTable()
            dt2.Columns(0).ColumnName = "value"
            dt2.Columns(2).ColumnName = "label"
            dt2.Columns.RemoveAt(1)

        Catch ex As Exception

        End Try


        'Dim json = GeneralManager.ConvertObjectToJSON(dt2)
        Return dt2
    End Function
#End Region

#Region "Locking & Timers"

    Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '-----------------------------------------------------------------------------------------
        '---  1. This section is triggered when session expiration timer is up.                 ---
        '-----------------------------------------------------------------------------------------

        tmrSessionExpiration.Enabled = False
        popShowSessionExtensionPopup.Hide()
        popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
        Call UnlockRecord()

    End Sub

    Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '-----------------------------------------------------------------------------------------
        '---  1. This section is triggered when session extension / warning popup timer is up.  ---
        '-----------------------------------------------------------------------------------------

        tmrSessionExtension.Enabled = False
        popShowSessionExtensionPopup.Show(Resources.Message.SessionExtension, "C")

    End Sub

    Protected Sub SessionExpirationOK(ByVal sender As Object, ByVal e As System.EventArgs)

        '---------------------------------------------------------------------------------------------
        '---  1. This section will be triggered when user clicks on OK button (expiration prompt).  ---
        '---------------------------------------------------------------------------------------------

        Call BackToBrowsePage()

    End Sub

    Protected Sub SessionExtensionOK(ByVal sender As Object, ByVal e As System.EventArgs)

        '--------------------------------------------------------------------------------------------
        '---  1. This section will be triggered when user clicks on OK button (extension prompt).  ---
        '--------------------------------------------------------------------------------------------

        Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCompanyCode"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As MessageObject = Nothing

        Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, txtEmployeeID.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

    End Sub

    Private Sub CheckLockedRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section checks whether or not record is being locked.                        ---
        '---  2. If not locked, then lock the record now.                                         ---
        '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
        '---  4. If locked by other people then check the expiration, if expire then release.     ---
        '---  5. If locked by other people and not expire, then pop-up a message.                 ---
        '---  6. Open a form which is the part of the previous for will be considered as          ---
        '---     continuing the previous lock                                                     ---
        '--------------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = Nothing

        Try

            Dim objLocking As Locking = Nothing
            Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCompanyCode"), HiddenField)
            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
            Dim strLockedMessage As String = ""


            Dim strSessionID As String = EmployeeManager.GetEmployeeObjectProperty().Section_ID
            Dim strRecordID As String = txtEmployeeID.Text

            objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

            If (objLocking Is Nothing) Then '--- Lock the record
                Call SetEnableLockUnlockButton(True)
                Call LockingManager.LockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, txtEmployeeID.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

            Else '--- Reactivate previous locked-record
                If (objLocking.Using_Previous_Session = "Y") Then
                    Call SetEnableLockUnlockButton(True)
                    If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
                        '--- Reactivate previous session
                        Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    Else
                        '--- Continue previous session
                        Call LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    End If
                Else '--- Show locked-record message
                    strLockedMessage = strLockedMessage & Resources.Message.LockLine01 & " " & objLocking.User_Name & " " & Resources.Message.LockLine02 & " " & Format(Convert.ToDateTime(objLocking.Locked_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                    Call ShowPopupMessage(strLockedMessage, "I")
                End If
            End If

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

    Private Sub UnlockRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section unlocks locked-record.                                               ---
        '--------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCompanyCode"), HiddenField)
            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)

            Call LockingManager.UnlockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, txtEmployeeID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

    Private Sub CheckTransferLockedRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section checks whether or not record is being locked.                        ---
        '---  2. If not locked, then lock the record now.                                         ---
        '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
        '---  4. If locked by other people then check the expiration, if expire then release.     ---
        '---  5. If locked by other people and not expire, then pop-up a message.                 ---
        '---  6. Open a form which is the part of the previous for will be considered as          ---
        '---     continuing the previous lock                                                     ---
        '--------------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = Nothing

        Try

            Dim objLocking As Locking = Nothing
            Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCompanyCode"), HiddenField)
            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
            Dim strLockedMessage As String = ""


            Dim strSessionID As String = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty.Section_ID
            Dim strRecordID As String = txtEmployeeID.Text

            objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

            If (objLocking Is Nothing) Then '--- Lock the record
                Call SetEnableTransferValue(True)
                Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, txtEmployeeID.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

            Else '--- Reactivate previous locked-record
                If (objLocking.Using_Previous_Session = "Y") Then
                    Call SetEnableTransferValue(True)
                    If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
                        '--- Reactivate previous session
                        Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    Else
                        '--- Continue previous session
                        Call LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    End If
                Else '--- Show locked-record message
                    strLockedMessage = strLockedMessage & Resources.Message.LockLine01 & " " & objLocking.User_Name & " " & Resources.Message.LockLine02 & " " & Format(Convert.ToDateTime(objLocking.Locked_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                    Call ShowPopupMessage(strLockedMessage, "I")
                End If
            End If

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

    Private Sub UnlockTransferRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section unlocks locked-record.                                               ---
        '--------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtCompanyCode"), HiddenField)
            Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)

            Call LockingManager.UnlockRecord(txtCompanyCode.Value, EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty.Section_ID, txtEmployeeID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub
#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_EditMode_AllButton()

        Dim objMessage As MessageObject = New MessageObject
        Dim objUser As User
        Dim i As Integer
        Dim blnDelegation As Boolean = False
        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)

        Dim btnApproveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnApproveEmployee"), Button)
        Dim btnRejectEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnRejectEmployee"), Button)
        Dim btnDeleteRejectedEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteRejectedEmployee"), Button)
        Dim btnExistingSystemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnExistingSystemRequest"), Button)
        Dim btnNewSystemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnNewSystemRequest"), Button)
        Dim btnNewItemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnNewItemRequest"), Button)
        Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
        Dim txtReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtReportingTo"), HiddenField)
        Dim lstReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo"), DropDownList)
        Dim txtHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtHOD"), HiddenField)
        Dim txtTransferReportingTo As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferReportingTo"), HiddenField)
        Dim txtTransferHOD As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferHOD"), HiddenField)
        Dim lstStatus As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
        Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
        Dim pnlReviewRemarks As Panel = CType(frmEmployee.FindControl("pnlReviewRemarks"), Panel)
        Dim lblReviewRemarksValue As Label = CType(frmEmployee.FindControl("lblReviewRemarksValue"), Label)
        Dim txtReviewRemarks As TextBox = CType(frmEmployee.FindControl("txtReviewRemarks"), TextBox)


        If lstStatus.SelectedValue = GeneralManager.GetStatusInactive Or lstStatus.SelectedValue = GeneralManager.GetStatusPending Or lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusPendingReview Or lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusRejected Or lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusLongTermLeave Then
            btnExistingSystemRequest.Visible = False
            btnExistingSystemRequest.CssClass = "cssButtonDisabled"
            btnNewSystemRequest.Visible = False
            btnNewSystemRequest.CssClass = "cssButtonDisabled"
            btnNewItemRequest.Visible = False
            btnNewItemRequest.CssClass = "cssButtonDisabled"
            If lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusPendingReview Then
                If (UserManager.GetIsRestrictedAccess("EMHD030", True)) Then
                    btnLockModeEmployee.Visible = False
                End If
            End If
            If lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusPendingReview Or lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusRejected Then
                lstStatus.Enabled = False
                lstStatus.CssClass = "form-control input cssDropdownReadOnly"
            End If
            If lstStatus.SelectedValue = GeneralManager.GetEmployeeStatusRejected Then
                txtReviewRemarks.ReadOnly = True
                txtReviewRemarks.CssClass = "form-control input cssTextBoxReadOnly"
            End If
        End If

        If lstStatus.SelectedValue <> GeneralManager.GetEmployeeStatusPendingReview Then
            btnApproveEmployee.Visible = False
            btnRejectEmployee.Visible = False
        End If
        If lstStatus.SelectedValue <> GeneralManager.GetEmployeeStatusRejected Then
            btnDeleteRejectedEmployee.Visible = False
        End If
        If lblReviewRemarksValue.Text <> "" Then
            pnlReviewRemarks.Visible = True
        End If

        objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)

        If txtReportingTo IsNot Nothing Then
            If (txtReportingTo.Value <> GeneralManager.GetCurrentUserID And txtEmployeeID.Text <> GeneralManager.GetCurrentUserID And txtHOD.Value <> GeneralManager.GetCurrentUserID And txtTransferReportingTo.Value <> GeneralManager.GetCurrentUserID And txtTransferHOD.Value <> GeneralManager.GetCurrentUserID) And objUser Is Nothing Then
                Dim lstEmployee As List(Of Employee)
                lstEmployee = EmployeeManager.GetActiveRequesterDelegation(txtReportingTo.Value, objMessage)
                For i = 0 To lstEmployee.Count - 1
                    If lstEmployee.Item(i).Delegatee_ID = GeneralManager.GetCurrentUserID Then
                        blnDelegation = True
                        Exit For
                    End If
                Next

                If blnDelegation = False Then
                    btnExistingSystemRequest.Visible = False
                    btnExistingSystemRequest.CssClass = "cssButtonDisabled"
                    btnNewSystemRequest.Visible = False
                    btnNewSystemRequest.CssClass = "cssButtonDisabled"
                    btnNewItemRequest.Visible = False
                    btnNewItemRequest.CssClass = "cssButtonDisabled"
                End If

            End If
        End If

        If txtPhysicalLastDate.Text <> "" Then
            btnExistingSystemRequest.Visible = False
            btnExistingSystemRequest.CssClass = "cssButtonDisabled"
            btnNewSystemRequest.Visible = False
            btnNewSystemRequest.CssClass = "cssButtonDisabled"
            btnNewItemRequest.Visible = False
            btnNewItemRequest.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_InsertMode_Screen()

        Call UserManager.GetIsRestrictedAccess("EMHD002", False)

    End Sub

    Private Sub CheckRestriction_EditMode_Screen()

        Call UserManager.GetIsRestrictedAccess("EMHD003", False)

    End Sub

    Private Sub CheckRestriction_EditMode_LockModeUserButton()

        Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD007", True)) Then
            btnLockModeEmployee.Visible = False
            btnLockModeEmployee.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveUserButton()

        Dim btnSaveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnSaveEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD005", True)) Then
            btnSaveEmployee.Visible = False
            btnSaveEmployee.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveNewUserButton()

        '-----------------------------------------------------------------------------------------
        '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
        '-----------------------------------------------------------------------------------------

        Dim btnSaveNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnSaveNewEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD004", True)) Or (UserManager.GetIsRestrictedAccess("EMHD005", True)) Then
            btnSaveNewEmployee.Visible = False
            btnSaveNewEmployee.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteUserButton()

        Dim btnDeleteEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD006", True)) Then
            btnDeleteEmployee.Visible = False
            btnDeleteEmployee.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewUserButton()

        Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD004", True)) Then
            btnAddNewEmployee.Visible = False
            btnAddNewEmployee.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AuditUserButton()

        Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD008", True)) Then
            btnAuditEmployee.Visible = False
            btnAuditEmployee.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintUserButton()

        Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD009", True)) Then
            btnPrintEmployee.Visible = False
        End If

    End Sub


    Private Sub CheckRestriction_EditMode_AddNewRequestButton()

        Dim btnNewSystemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnNewSystemRequest"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD013", True)) Then
            btnNewSystemRequest.Visible = False
            btnNewSystemRequest.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_ExistingRequestButton()

        Dim btnExistingSystemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnExistingSystemRequest"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD014", True)) Then
            btnExistingSystemRequest.Visible = False
            btnExistingSystemRequest.CssClass = "cssButtonDisabled"

        End If

    End Sub

    Private Sub CheckRestriction_EditMode_NewItemRequestButton()

        Dim btnNewItemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnNewItemRequest"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD015", True)) Then
            btnNewItemRequest.Visible = False
            btnNewItemRequest.CssClass = "cssButtonDisabled"

        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintSystemListButton()

        Dim btnPrintSystemList As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintSystemList"), Button)
        Dim tcTab As AjaxControlToolkit.TabContainer = CType(frmEmployee.FindControl("tcEmployee"), AjaxControlToolkit.TabContainer)

        If (UserManager.GetIsRestrictedAccess("EMHD018", True)) Then
            btnPrintSystemList.Visible = False
            tcTab.Controls.Item(1).Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintItemListButton()

        Dim btnPrintItemList As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintItemList"), Button)
        Dim tcTab As AjaxControlToolkit.TabContainer = CType(frmEmployee.FindControl("tcEmployee"), AjaxControlToolkit.TabContainer)
        If (UserManager.GetIsRestrictedAccess("EMHD019", True)) Then
            btnPrintItemList.Visible = False
            tcTab.Controls.Item(2).Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_TransferDepartmentButton()

        Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)
        If (UserManager.GetIsRestrictedAccess("EMHD020", True)) Then
            btnTransferDepartment.Visible = False
            btnTransferDepartment.CssClass = "cssButtonDisabled"
        End If
    End Sub

    Private Sub CheckRestriction_EditMode_TransferLockModeButton()

        Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD021", True)) Then
            btnTransferLockMode.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_TransferSaveButton()

        Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferSave"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD022", True)) Then
            btnTransferSave.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_TransferDeleteButton()

        Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDelete"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD023", True)) Then
            'btnTransferDelete.Visible = False
        End If

    End Sub


    Private Sub CheckRestriction_EditMode_UAMAccessButon()

        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD025", True)) Then
            btnUAMAccess.Visible = False
            'btnUAMAccess.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_AccessCard(ByVal rStrCardType As String)

        Dim trAccessCard As HtmlControl = Nothing
        Dim trAccessCardHandoverDate As HtmlControl = Nothing
        Dim blnEditMode As Boolean = frmEmployee.CurrentMode = FormViewMode.Edit
        Dim blnVisible As Boolean = False
        Dim trCard As String = ""
        Dim trHandoverDate As String = ""

        If rStrCardType = "Building" Then
            trCard = "trBuildingCard"
            'trHandoverDate = "trBuildingCardHandoverDate"
        ElseIf rStrCardType = "Employee" Then
            trCard = "trEmpCard"
            'trHandoverDate = "trEmpCardHandoverDate"
        Else

        End If
        If blnEditMode Then
            trAccessCard = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl(trCard), HtmlControl)
            'trAccessCardHandoverDate = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl(trHandoverDate), HtmlTableRow)
        Else
            trAccessCard = CType(frmEmployee.FindControl(trCard), HtmlControl)
            'trAccessCardHandoverDate = CType(frmEmployee.FindControl(trHandoverDate), HtmlTableRow)
        End If

        If rStrCardType = "Building" Then
            If trAccessCard IsNot Nothing Then trAccessCard.Visible = GeneralManager.GetBuildingAccessCardVisibility()
            'If trAccessCardHandoverDate IsNot Nothing Then trAccessCardHandoverDate.Visible = GeneralManager.GetBuildingAccessCardVisibility()
        Else
            If trAccessCard IsNot Nothing Then trAccessCard.Visible = GeneralManager.GetEmployeeCardVisibility()
            'If trAccessCardHandoverDate IsNot Nothing Then trAccessCardHandoverDate.Visible = GeneralManager.GetEmployeeCardVisibility()
        End If

    End Sub


    Private Sub CheckRestriction_EditMode_ApproveEmployeeButton()

        Dim btnApproveEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnApproveEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD030", True)) Then
            btnApproveEmployee.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_RejectEmployeeButton()

        Dim btnRejectEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnRejectEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD031", True)) Then
            btnRejectEmployee.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteRejectedEmployeeButton()

        Dim btnDeleteRejectedEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteRejectedEmployee"), Button)

        If (UserManager.GetIsRestrictedAccess("EMHD032", True)) Then
            btnDeleteRejectedEmployee.Visible = False
        End If

    End Sub

    Private Sub AssignDefaultSys_CheckBox()

        Dim objMessage As MessageObject = New MessageObject

        Dim lstPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
        Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
        Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
        Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
        Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
        Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
        Dim chkEPortal As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkEPortal"), CheckBox)
        Dim chkOAS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkOAS"), CheckBox)

        Dim ls_DefaultSys = SystemAccessManager.GetDefaultSystemsByOrgStruct(lstOrgStruct.SelectedValue, Nothing, objMessage, Nothing)

        chkOAS.Checked = True

        For Each s In ls_DefaultSys
            If (EmployeeManager.validateDefaultSystem_byPosition(s, lstPositionType.SelectedValue, objMessage)) Then

                If (s.Navigate_Url.Contains("RCSUserBrowse")) Then
                    chkRCS.Checked = True
                ElseIf (s.Navigate_Url.Contains("HDPUserBrowse")) Then
                    chkTravel.Checked = True
                ElseIf (s.Navigate_Url.Contains("SharePointUserBrowse")) Then
                    chkEPortal.Checked = True
                ElseIf (s.System_Description.ToUpper().Contains("UAM")) Then
                    chkUAM.Checked = True
                End If

            End If
        Next
    End Sub


    Private Sub CheckRestriction_ADAndEmail()
        Dim objUser As User
        Dim objUserHR As User
        Dim objUserHRManager As User

        Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = Nothing
        Dim txtADAccount As TextBox = Nothing
        Dim blnEditMode As Boolean = frmEmployee.CurrentMode = FormViewMode.Edit
        Dim objMessage As New MessageObject

        objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
        objUserHR = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)
        objUserHRManager = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHRManager, objMessage)

        If blnEditMode Then
            ctrEmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
            txtADAccount = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
        Else
            ctrEmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
            txtADAccount = CType(frmEmployee.FindControl("txtADAccount"), TextBox)
        End If

        If objUser IsNot Nothing Then 'open to all modules
            If ctrEmployeeEmailBrowse IsNot Nothing Then ctrEmployeeEmailBrowse.IsReadOnly = False
            If txtADAccount IsNot Nothing Then
                txtADAccount.ReadOnly = False
                txtADAccount.CssClass = "form-control input cssTextBox"
            End If
        ElseIf objUserHR IsNot Nothing Or objUserHRManager IsNot Nothing Then


            If ctrEmployeeEmailBrowse IsNot Nothing Then ctrEmployeeEmailBrowse.IsReadOnly = True
            If txtADAccount IsNot Nothing Then
                txtADAccount.ReadOnly = True
                txtADAccount.CssClass = "form-control input cssTextBoxReadOnly"
            End If

        End If




        Return

        'Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = Nothing
        'Dim txtADAccount As TextBox = Nothing
        'Dim blnEditMode As Boolean = frmEmployee.CurrentMode = FormViewMode.Edit
        'Dim objMessage As New MessageObject

        'Dim objHRGroup As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)

        'If blnEditMode Then
        '  ctrEmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        '  txtADAccount = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
        'Else
        '  ctrEmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
        '  txtADAccount = CType(frmEmployee.FindControl("txtADAccount"), TextBox)
        'End If

        'If objHRGroup IsNot Nothing Then
        '  If ctrEmployeeEmailBrowse IsNot Nothing Then ctrEmployeeEmailBrowse.IsReadOnly = True
        '  If txtADAccount IsNot Nothing Then
        '    txtADAccount.ReadOnly = True
        '    txtADAccount.CssClass = "form-control input cssTextBoxReadOnly"
        '  End If
        'Else
        '  If ctrEmployeeEmailBrowse IsNot Nothing Then ctrEmployeeEmailBrowse.IsReadOnly = False
        '  If txtADAccount IsNot Nothing Then
        '    txtADAccount.ReadOnly = False
        '    txtADAccount.CssClass = "form-control input cssTextBox"
        '  End If
        'End If
    End Sub
#End Region

End Class

