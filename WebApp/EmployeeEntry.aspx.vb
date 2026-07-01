Imports System.IO
Imports System.Collections.Generic
Partial Class EmployeeEntry

  Inherits BasePage

#Region "Page Standard"

  Dim strPreviousStatus As String = String.Empty
  Dim strNewStatus As String = String.Empty

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------
    Call CheckSecurity()
    Call CheckParameter()
    Call SetHandler()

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
    End If

  End Sub

  Private Sub SetHandler()
    If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmUser_DataBound() Handles frmEmployee.DataBound

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then


      If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim btnDeleteEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployee"), Button)
        Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
        Dim btnDeleteEmployeeOK As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployeeOK"), Button)
        Dim btnDeleteEmployeeCancel As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnDeleteEmployeeCancel"), Button)
        Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
        Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
        Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)
        '--popup
        Dim lblDeleteEmployeeTitle As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDeleteEmployeeTitle"), Label)
        Dim litDeleteEmployeeConfirmation As Literal = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("litDeleteEmployeeConfirmation"), Literal)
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
        Dim chkFilteredByDept As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkFilteredByDept"), CheckBox)
        Dim lblExtNumber As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblExtNumber"), Label)
        Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
        Dim lblDID As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblDID"), Label)
        Dim lblLocation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblLocation"), Label)
        Dim lblADAccount As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblADAccount"), Label)
        Dim lblRemarks As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblRemarks"), Label)
        Dim lblStatus As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblStatus"), Label)
        Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
        Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
        Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
        Dim lblTransferDate As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDate"), Label)
        Dim lblTransferDepartment As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDepartment"), Label)
        Dim lblTransferPositionType As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferPositionType"), Label)
        Dim lblTransferDesignation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDesignation"), Label)
        Dim lblTransferReportingTo As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferReportingTo"), Label)
        Dim lblTransferHOD As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferHOD"), Label)
        Dim chkTransferFilteredByDept As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTransferFilteredByDept"), CheckBox)

        Dim lblTransferExtNumber As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferExtNumber"), Label)
        Dim lblTransferDIDNumber As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferDIDNumber"), Label)
        Dim lblTransferLocation As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lblTransferLocation"), Label)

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
        lblPositionType.Text = Resources.Caption.UAMAccess
        lblDesignation.Text = Resources.Caption.Position
        lblExtNumber.Text = Resources.Caption.Ext
        lblDID.Text = Resources.Caption.DID
        lblReportingTo.Text = Resources.Caption.ReportingTo
        lblHOD.Text = Resources.Caption.HOD
        lblADAccount.Text = Resources.Caption.ADAccount
        lblLocation.Text = Resources.Caption.Floor
        lblRemarks.Text = Resources.Caption.Remarks
        lblStatus.Text = Resources.Caption.Status
        chkRCS.Text = Resources.Caption.CreateRCSAccount
        chkTravel.Text = Resources.Caption.CreateTravelAccount
        chkUAM.Text = Resources.Caption.CreateUAMAccount
        lblTransferDate.Text = Resources.Caption.TransferDate
        lblTransferDepartment.Text = Resources.Caption.Department
        lblTransferPositionType.Text = Resources.Caption.UAMAccess
        lblTransferDesignation.Text = Resources.Caption.Position
        lblTransferReportingTo.Text = Resources.Caption.ReportingTo
        lblTransferHOD.Text = Resources.Caption.HOD
        chkTransferFilteredByDept.Text = Resources.Caption.FilterbyDepartment
        lblTransferExtNumber.Text = Resources.Caption.Ext
        lblTransferDIDNumber.Text = Resources.Caption.DID
        lblTransferLocation.Text = Resources.Caption.Location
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
        rfvLocation.ErrorMessage = Resources.Message.LocationRequired
        lblAccess.Text = Resources.Caption.ExistingAccessGranted
        lblOutstanding.Text = Resources.Caption.OutstandingAccessRequested
        lblItemIT.Text = Resources.Caption.ITItem
        lblItemHRADM.Text = Resources.Caption.AdminItem
        lblItemCORSEC.Text = Resources.Caption.CorporateSecretaryItem

        '----prevent multiple click
        If btnSaveEmployee IsNot Nothing Then btnSaveEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveEmployee, Nothing) + ";")
        If btnSaveNewEmployee IsNot Nothing Then btnSaveNewEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonMidDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveNewEmployee, Nothing) + ";")
        If btnUAMAccess IsNot Nothing Then btnUAMAccess.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonSemilongDisabled'; " + ClientScript.GetPostBackEventReference(btnUAMAccess, Nothing) + "; ")

        '----End prevent multiple click
        '--- Set Language
        btnDeleteEmployee.Text = Resources.Caption.ButtonDelete
        btnAddNewEmployee.Text = Resources.Caption.ButtonAddNew
        btnDeleteEmployeeOK.Text = Resources.Caption.ButtonDelete
        btnDeleteEmployeeCancel.Text = Resources.Caption.ButtonCancel
        btnAuditEmployee.Text = Resources.Caption.ButtonAudit
        btnPrintEmployee.Text = Resources.Caption.ButtonPrintPreview

        '---popup
        lblDeleteEmployeeTitle.Text = Resources.Caption.Confirmation
        lblResignationEmail.Text = Resources.Caption.Information
        lblSendEmailTitle.Text = Resources.Caption.Information
        lblConfirmationUamAccess.Text = Resources.Caption.Confirmation
        lblConfirmTransfer.Text = Resources.Caption.Confirmation
        litDeleteEmployeeConfirmation.Text = Resources.Message.DeleteConfirmation
        LitResignationEmail.Text = Resources.Message.ResignationEmailOnWarning
        litSendEmail.Text = Resources.Message.NotSendEmailToITInfo
        litConfirmationUamAccess.Text = Resources.Message.UAMAccessConfirmation
        litWarningMessage.Text = Resources.Message.ContinueConfirmation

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
        Dim chkFilteredByDept As CheckBox = CType(frmEmployee.FindControl("chkFilteredByDept"), CheckBox)
        Dim lblExtNumber As Label = CType(frmEmployee.FindControl("lblExtNumber"), Label)
        Dim lblDID As Label = CType(frmEmployee.FindControl("lblDID"), Label)
        Dim lblLocation As Label = CType(frmEmployee.FindControl("lblLocation"), Label)
        Dim lblADAccount As Label = CType(frmEmployee.FindControl("lblADAccount"), Label)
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
        Dim rfvLocation As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvLocation"), RequiredFieldValidator)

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
        lblPositionType.Text = Resources.Caption.UAMAccess
        lblDesignation.Text = Resources.Caption.Position
        lblExtNumber.Text = Resources.Caption.Ext
        lblDID.Text = Resources.Caption.DID
        lblReportingTo.Text = Resources.Caption.ReportingTo
        lblHOD.Text = Resources.Caption.HOD
        chkFilteredByDept.Text = Resources.Caption.FilterByDepartment
        lblADAccount.Text = Resources.Caption.ADAccount
        lblLocation.Text = Resources.Caption.Floor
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
        rfvLocation.ErrorMessage = Resources.Message.LocationRequired

        '----prevent multiple click
        If btnSaveEmployee IsNot Nothing Then btnSaveEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveEmployee, Nothing) + ";")
        If btnSaveNewEmployee IsNot Nothing Then btnSaveNewEmployee.Attributes.Add("onclick", " this.disabled = true;this.className='cssButtonMidDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveNewEmployee, Nothing) + ";")
        '----End prevent multiple click

        '--- Set Language
        'lblAuto.Text = Resources.Caption.AutoNum
        'lblFullName.Text = Resources.Caption.FullName
        chkRCS.Text = Resources.Caption.CreateRCSAccount
        chkTravel.Text = Resources.Caption.CreateTravelAccount
        chkUAM.Text = Resources.Caption.CreateUAMAccount
      End If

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

      Call CheckRestriction_EditMode_UAMAccessButon()

      If (blnEditMode) Then
        Call CheckLockedRecord()
        ctrEmployeeEmailBrowse.Lock_Mode = blnEditMode
      End If

    Else '--- NEW
      Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)

      Call CheckRestriction_InsertMode_Screen()
      ctrEmployeeEmailBrowse.Lock_Mode = True
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------


    If (frmEmployee.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
      Dim lstReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo"), DropDownList)
      Dim lstHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHOD"), DropDownList)
      Dim lstPositionType = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)

      Dim cexJoinedDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexJoinedDate"), AjaxControlToolkit.CalendarExtender)
      cexJoinedDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
      Dim revPseudoID As RegularExpressionValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("revPseudoID"), RegularExpressionValidator)
      revPseudoID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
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

      Dim gvwOutstanding As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("gvwOutstanding"), GridView)
      Dim lblOutstanding As Label = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("lblOutstanding"), Label)

      GvwApplication.DataBind()
      GvwApplication.Enabled = True
      gvwItemITHD.Enabled = True
      gvwItemHRADM.Enabled = True
      gvwItemCORSEC.Enabled = True
      gvwOutstanding.Enabled = True

      ctrEmployeeEmailBrowse.Employee_ID = txtEmployeeID.Text
      ctrEmployeeEmailBrowse.SetEmployeeID()
      txtOrgStruct_OnValueChanged()
      Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)
      If txtOrgStruct.Value <> "" Then
        lstOrgStruct_SelectedIndexChanged(Me, Nothing)
        txtDepartment_OnValueChanged()
      End If
      txtHOD_OnValueChanged()
      txtExtNumber_OnValueChanged()
      txtPositionType_OnValueChanged()
      lstPositionType_SelectedIndexChanged(lstPositionType, Nothing)
      txtReportingTo_OnValueChanged()
      txtResignationEmail_OnValueChanged()


      Dim cexPhysicalLastDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexPhysicalLastDate"), AjaxControlToolkit.CalendarExtender)
      cexPhysicalLastDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
      Dim cexOfficialLastDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexOfficialLastDate"), AjaxControlToolkit.CalendarExtender)
      cexOfficialLastDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

      pnlAutoCreateAccount.Visible = False

      Dim cexTransferDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cexTransferDate"), AjaxControlToolkit.CalendarExtender)
      cexTransferDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
      Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
      Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
      Dim btnTransferDepartment As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferDepartment"), Button)
      If txtTransferSequence.Value = "" Then
        pnlTransfer.Visible = False
        SetTransferButton(False)
        btnTransferDepartment.Visible = True
        btnTransferDepartment.CssClass = "cssButtonSemiLong"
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
        btnTransferDepartment.CssClass = "cssButtonLongDisabled"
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
      '--- Disable transfer for inactive, pending status
      Dim lstStatus As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
      If lstStatus.SelectedValue = GeneralManager.GetStatusInactive Or lstStatus.SelectedValue = GeneralManager.GetStatusPending Then
        btnTransferDepartment.Visible = False
        btnTransferDepartment.CssClass = "cssButtonLongDisabled"
        btnUAMAccess.Visible = False
      End If

      Dim objMessage As MessageObject = New MessageObject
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
      GeneralManager.SetViewMode(Me)
    Else '--- NEW

      '--- Control Declarations
      Dim revEmployeeID As RegularExpressionValidator = CType(frmEmployee.FindControl("revEmployeeID"), RegularExpressionValidator)
      Dim rfvEmployeeID As RequiredFieldValidator = CType(frmEmployee.FindControl("rfvEmployeeID"), RequiredFieldValidator)
      'Dim lblAuto As Label = CType(frmEmployee.FindControl("lblAuto"), Label)
      Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("txtEmployeeID"), TextBox)
      Dim cexJoinedDate As AjaxControlToolkit.CalendarExtender = CType(frmEmployee.FindControl("cexJoinedDate"), AjaxControlToolkit.CalendarExtender)
      cexJoinedDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
      Dim revPseudoID As RegularExpressionValidator = CType(frmEmployee.FindControl("revPseudoID"), RegularExpressionValidator)
      revPseudoID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
      Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("lstStatusCode"), DropDownList)
      Dim pnlAutoCreateAccount As Panel = CType(frmEmployee.FindControl("pnlAutoCreateAccount"), Panel)
      Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("btnUAMAccess"), Button)

      '--- Set expression
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      ctrEmployeeEmailBrowse.Employee_ID = txtEmployeeID.Text
      ctrEmployeeEmailBrowse.SetEmployeeID()
      If (GeneralManager.GetIsAutoNumberUserHeadConfig) Then
        txtEmployeeID.CssClass = "cssTextBoxReadOnly"
        txtEmployeeID.ReadOnly = True
        rfvEmployeeID.Visible = False
        'lblAuto.Visible = True
      End If

      lstStatusCode.SelectedValue = GeneralManager.GetStatusPending

      pnlAutoCreateAccount.Visible = False
      'pnlAutoCreateUAM.Visible = False 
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
    Dim lstHOD As DropDownList = CType(frmEmployee.FindControl("lstHOD"), DropDownList)
    Dim txtPseudoID As TextBox = CType(frmEmployee.FindControl("txtPseudoID"), TextBox)
    Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("txtADAccount"), TextBox)
    Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
    Dim lstCompanyMaster As List(Of RCS) = New List(Of RCS)
    Dim objMessage As MessageObject = New MessageObject()
    Dim objEmployeeCompany As OrgStruct = Nothing
    Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("lstExtNumber"), DropDownList)
    Dim txtDIDNumber As TextBox = CType(frmEmployee.FindControl("txtDIDNumber"), TextBox)
    Dim objMaster As Master = New Master()
    Dim objEmployee As Employee = New Employee()
    Dim objExistingEmployee As Employee = New Employee()

    Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("txtEmployeeName"), TextBox)
    Dim txtAlias_Name As TextBox = CType(frmEmployee.FindControl("txtAlias_Name"), TextBox)
    Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("txtBank_Account_Name"), TextBox)
    Dim txtDesignation As TextBox = CType(frmEmployee.FindControl("txtDesignation"), TextBox)
    Dim txtLocation As TextBox = CType(frmEmployee.FindControl("txtLocation"), TextBox)
    Dim txtRemarks As TextBox = CType(frmEmployee.FindControl("txtRemarks"), TextBox)
    Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("txtJoinedDate"), TextBox)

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
      If UserManager.ValidateActiveDirectoryUser(txtADAccount.Text, objMessage) = False Then
        If objMessage.MsgCode <> "" Then
          Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
          Call ShowPopupMessage(Resources.HDPMessage.InvalidUserID, "E")
        End If
        Exit Sub
      End If
    End If

    txtSaveNew.Value = e.CommandArgument

    objExistingEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

    ctrEmployeeEmailBrowse.SaveEmails()
    objEmployee.Action = "INSERT"
    objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
    objEmployee.Employee_ID = txtEmployeeID.text
    objEmployee.Employee_Name = txtEmployeeName.text
    objEmployee.Alias_Name = txtAlias_Name.text
    objEmployee.Bank_Account_Name = txtBank_Account_Name.text
    objEmployee.OrgStruct_Code = lstOrgStruct.SelectedValue
    objEmployee.OrgStruct_Short_Name = lstOrgStruct.SelectedItem.Text
    objEmployee.Designation = txtDesignation.Text
    objEmployee.Ext_Number = lstExtNumber.SelectedValue
    objEmployee.DID_Number = txtDIDNumber.text
    objEmployee.Department_Code = lstDepartment.SelectedValue
    objEmployee.Department_Desc = lstDepartment.SelectedItem.Text
    objEmployee.PositionType_Code = lstPositionType.SelectedValue
    objEmployee.PositionType_Desc = lstPositionType.SelectedItem.Text
    objEmployee.AD_Account = txtADAccount.Text
    objEmployee.ReportingTo_ID = lstReportingTo.SelectedValue
    objEmployee.ReportingTo_Name = lstReportingTo.SelectedItem.Text
    objEmployee.HOD_ID = lstHOD.SelectedValue
    objEmployee.HOD_Name = lstHOD.SelectedItem.Text
    objEmployee.Location = txtLocation.text
    objEmployee.Remarks = txtRemarks.text
    objEmployee.Status = lstStatusCode.SelectedValue
    objMaster = MasterManager.GetMaster(e.Values("Status"), "SYSEMPLOYEEHEADSTATUS", objMessage)
    objEmployee.Status_Desc = objMaster.Description
    objEmployee.Joined_Date = txtJoinedDate.Text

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
    Dim txtSaveNew As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)
    Dim lstPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
    Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
    Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
    Dim lstReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstReportingTo"), DropDownList)
    Dim lstHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstHOD"), DropDownList)
    Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
    Dim lstExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstExtNumber"), DropDownList)
    Dim txtDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDIDNumber"), TextBox)
    Dim objMaster As Master = New Master()
    Dim objEmployee As Employee = New Employee()
    Dim objExistingEmployee As Employee = New Employee()

    Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
    Dim txtAlias_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtAlias_Name"), TextBox)
    Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name"), TextBox)
    Dim txtDesignation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtDesignation"), TextBox)
    Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
    Dim txtRemarks As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtRemarks"), TextBox)
    Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
    Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
    Dim txtOfficialLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOfficialLastDate"), TextBox)
    ' Dim lstResignationEmail As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstResignationEmail"), DropDownList)
    Dim chkResignationEmail As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkResignationEmail"), CheckBox)

    Dim objMessage As MessageObject = New MessageObject
    Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
    Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
    Dim txtPseudoID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPseudoID"), TextBox)

    Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
    Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
    Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)

    ''''store value
    objExistingEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    If objExistingEmployee Is Nothing Then objExistingEmployee = New Employee

    objEmployee.Action = "UPDATE"
    objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
    objEmployee.Employee_ID = txtEmployeeID.Text
    objEmployee.Employee_Name = txtEmployeeName.Text
    objEmployee.Alias_Name = txtAlias_Name.Text
    objEmployee.Bank_Account_Name = txtBank_Account_Name.Text
    objEmployee.OrgStruct_Code = lstOrgStruct.SelectedValue
    objEmployee.OrgStruct_Short_Name = lstOrgStruct.SelectedItem.Text
    objEmployee.Designation = txtDesignation.Text
    objEmployee.Ext_Number = lstExtNumber.SelectedValue
    objEmployee.DID_Number = txtDIDNumber.Text
    objEmployee.Department_Code = lstDepartment.SelectedValue
    objEmployee.Department_Desc = lstDepartment.SelectedItem.Text
    objEmployee.PositionType_Code = lstPositionType.SelectedValue
    objEmployee.PositionType_Desc = lstPositionType.SelectedItem.Text
    objEmployee.AD_Account = txtADAccount.Text
    objEmployee.ReportingTo_ID = lstReportingTo.SelectedValue
    objEmployee.ReportingTo_Name = lstReportingTo.SelectedItem.Text
    objEmployee.HOD_ID = lstHOD.SelectedValue
    objEmployee.HOD_Name = lstHOD.SelectedItem.Text
    objEmployee.Location = txtLocation.Text
    objEmployee.Remarks = txtRemarks.Text
    objEmployee.Status = lstStatusCode.SelectedValue
    objEmployee.Status_Desc = lstStatusCode.Text
    objEmployee.Joined_Date = txtJoinedDate.Text
    objEmployee.PhysicalLast_Date = txtPhysicalLastDate.Text
    objEmployee.OfficialLast_Date = txtOfficialLastDate.Text

    If lstStatusCode.SelectedValue = GeneralManager.GetStatusPending And _
       (GeneralManager.GetAdminMandatory = "0" Or lstExtNumber.SelectedValue <> "") And _
       (GeneralManager.GetITMandatory = "0" Or (ctrEmployeeEmailBrowse.EmailCount > 0 And txtADAccount.Text <> "")) Then
      objEmployee.Status = GeneralManager.GetStatusActive
      objEmployee.Status_Desc = "Active"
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


    If objEmployee.AD_Account <> "" And objExistingEmployee.AD_Account = "" And _
      objExistingEmployee.Status = GeneralManager.GetStatusPending And objEmployee.Status = GeneralManager.GetStatusActive And _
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

    If objEmployee.Status = GeneralManager.GetStatusActive Then
      Dim objTelpNo As TelephoneNumber = New TelephoneNumber
      objTelpNo = TelephoneNumberManager.GetTelephoneNumber(objEmployee.Ext_Number, objMessage)
      If objTelpNo.Status = GeneralManager.GetTelephoneExtensionStatusIssued And (objExistingEmployee.Ext_Number <> objEmployee.Ext_Number Or objExistingEmployee.Ext_Number = GeneralManager.GetStatusInactive) Then
        Call ShowPopupMessage(Resources.Message.ExtNoInUsed, "W")
        e.Cancel = True
        Exit Sub
      End If
    End If

    If txtADAccount.Text <> "" And GeneralManager.GetADMandatory = 1 Then
      If UserManager.ValidateActiveDirectoryUser(txtADAccount.Text, objMessage) = False Then
        If objMessage.MsgCode <> "" Then
          Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
          Call ShowPopupMessage(Resources.HDPMessage.InvalidUserID, "E")
        End If
        e.Cancel = True
        Exit Sub
      End If
    End If

    If objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusPending Then
      lstPositionType_SelectedIndexChanged(Nothing, Nothing)
      If chkRCS.Checked = True Or chkTravel.Checked = True Or chkUAM.Checked = True Then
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






    ''''''''''''''''''''''Update to DB
    ctrEmployeeEmailBrowse.SaveEmails()

    objMessage = New MessageObject()
    objMessage = EmployeeManager.InsertUpdateEmployeeWrapper(objEmployee, objExistingEmployee)
    ''''''''''''''''''''''
    If (objMessage.MsgCode = "") Then '--- Check For Error  

      'send email to it infra to enable lync
      If objEmployee.AD_Account <> objExistingEmployee.AD_Account Then
        objMessage = EmployeeManager.SendEmailToITLyncNotification(objEmployee, objExistingEmployee, "")
      End If

      If objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusPending Then
        If chkRCS.Checked = True Then AutoCreateRCSAccount()
        If chkTravel.Checked = True Then AutoCreateTravelAccount()
        If chkUAM.Checked = True Then AutoCreateUAMAccount()
      ElseIf objEmployee.Status = GeneralManager.GetStatusActive And objExistingEmployee.Status = GeneralManager.GetStatusActive Then
        If objEmployee.Bank_Account_Name <> objExistingEmployee.Bank_Account_Name Then
          UpdateRcsEmployeeDetails()
        ElseIf objEmployee.Status <> GeneralManager.GetStatusInactive And objEmployee.PositionType_Code <> objExistingEmployee.PositionType_Code Then
          AutoCreateUAMAccount()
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
    Response.Redirect("EmployeeEntry.aspx")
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
      ctrEmployeeEmailBrowse.Lock_Mode = False
      GeneralManager.SetViewMode(Me)
      frmEmployee.DataBind()
    Else
      frmEmployee.DataBind()
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveUserButton()
      Call CheckRestriction_EditMode_SaveNewUserButton()
      Call CheckRestriction_EditMode_DeleteUserButton()
      ctrEmployeeEmailBrowse.Lock_Mode = True
      GeneralManager.SetEditMode(Me)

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

    Dim tcTab As AjaxControlToolkit.TabContainer = CType(frmEmployee.FindControl("tcEmployee"), AjaxControlToolkit.TabContainer)
    tcTab.Controls.Item(0).Visible = True
    tcTab.ActiveTabIndex = 0

    btnLockModeEmployee.Visible = False
    btnLockModeEmployee.CssClass = "cssButtonMidDisabled"
    btnCloseEmployee.Visible = False
    btnCloseEmployee.CssClass = "cssButtonDisabled"
    btnTransferDepartment.Visible = False
    btnTransferDepartment.CssClass = "cssButtonLongDisabled"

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
    Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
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
    txtTransferLocation.Text = txtLocation.Text
    txtTransferDepartment.Value = txtDepartment.Value
    txtTransferStatus.Value = GeneralManager.GetStatusPending



    Call SetEnableTransferValue(True)
  End Sub

  Protected Sub btnTransferCancel_Click()
    Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
    pnlTransfer.Visible = False
    SetTransferButton(False)

    Dim txtTransferSequence As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferSequence"), HiddenField)
    Dim txtTransferAction As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferAction"), HiddenField)
    Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
    Dim txtTransferDIDNumber As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDIDNumber"), TextBox)
    Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
    Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
    Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)
    txtTransferSequence.Value = ""
    txtTransferAction.Value = ""
    txtTransferDIDNumber.Text = ""
    txtTransferLocation.Text = ""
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
    btnUAMAccess.CssClass = "cssButtonSemiLong"

    btnTransferDepartment.Visible = True
    btnTransferDepartment.CssClass = "cssButtonSemiLong"
    GeneralManager.SetViewMode(Me)
    Call UnlockTransferRecord()
    Call SetEnableTransferValue(False)
  End Sub

  Protected Sub btnTransferLockMode_Click()
    Dim pnlTransfer As Panel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), Panel)
    Dim btnLockModeEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnLockModeEmployee"), Button)
    Dim btnCloseEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnCloseEmployee"), Button)
    Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAddNewEmployee"), Button)
    Dim btnAuditEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnAuditEmployee"), Button)
    Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
    Dim ctrEmployeeEmailBrowse As EmployeeEmailBrowse = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("ctrEmployeeEmailBrowse"), EmployeeEmailBrowse)
    Dim btnPrintEmployee As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnPrintEmployee"), Button)
    Dim btnTransferLockMode As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
    Dim btnTransferDelete As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
    Dim btnTransferSave As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnTransferLockMode"), Button)
    Dim objMessage As MessageObject = New MessageObject
    If (btnTransferLockMode.CommandArgument = "View") Then
      Call UnlockTransferRecord()
      ctrEmployeeEmailBrowse.Lock_Mode = False
      btnLockModeEmployee.Visible = True
      btnLockModeEmployee.CssClass = "cssButton"
      btnCloseEmployee.Visible = True
      btnCloseEmployee.CssClass = "cssButton"
      btnAddNewEmployee.Visible = True
      btnAddNewEmployee.CssClass = "cssButton"
      btnPrintEmployee.Visible = True
      btnAuditEmployee.Visible = True
      btnAuditEmployee.CssClass = "cssButton"
      btnUAMAccess.Visible = True
      btnUAMAccess.CssClass = "cssButtonSemiLong"
      Call SetEnableTransferValue(False)
      GeneralManager.SetViewMode(pnlTransfer)
      LockingManager.SetEnableDisableObjectOnForm(Me.frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), False)
    Else
      Call CheckTransferLockedRecord()
      btnLockModeEmployee.Visible = False
      btnLockModeEmployee.CssClass = "cssButtonMidDisabled"
      btnCloseEmployee.Visible = False
      btnCloseEmployee.CssClass = "cssButtonDisabled"
      btnAddNewEmployee.Visible = False
      btnPrintEmployee.Visible = False
      btnAuditEmployee.Visible = False
      btnUAMAccess.Visible = False
      Call SetEnableTransferValue(True)
      GeneralManager.SetEditMode(pnlTransfer)
    End If

  End Sub

  Protected Sub btnTransferSave_Click()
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
    Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
    Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)

    Dim cvTransferDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvTransferDate"), CustomValidator)
    Dim rfvTransferDepartment As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferDepartment"), RequiredFieldValidator)
    Dim rfvTransferPositionType As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferPositionType"), RequiredFieldValidator)
    Dim rfvTransferDesignation As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferDesignation"), RequiredFieldValidator)
    Dim rfvTransferReportingTo As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferReportingTo"), RequiredFieldValidator)
    Dim rfvTransferHOD As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferHOD"), RequiredFieldValidator)
    Dim rfvTransferLocation As RequiredFieldValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("rfvTransferLocation"), RequiredFieldValidator)

    If cvTransferDate.IsValid = True And _
        rfvTransferDepartment.IsValid = True And _
        rfvTransferPositionType.IsValid = True And _
        rfvTransferDesignation.IsValid = True And _
        rfvTransferReportingTo.IsValid = True And _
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
      objTransferHistory.Location = txtTransferLocation.Text
      objTransferHistory.Status = txtTransferStatus.Value
      objTransferHistory.Section_ID = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty().Section_ID
      objTransferHistory.OrgStruct_Code = txtOrgStruct.Value

      Dim objMessage As MessageObject = Nothing
      objMessage = EmployeeTransferHistoryManager.InsertUpdateEmployeeTransferHistory(objTransferHistory)
      If objMessage.MsgCode = "" Then
        Dim objEmployee As Employee
        objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        objMessage = EmployeeTransferHistoryManager.SendEmailTransferDepartmentNotification(objTransferHistory, objEmployee)

        Response.Redirect("EmployeeEntry.aspx?id=" & txtEmployeeID.Text)
      Else
        If objMessage.MsgType = "W" Then
          Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
          Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If
      End If
      GeneralManager.SetViewMode(pnlTransfer)
    ElseIf cvTransferDate.IsValid = False Then
      Call ShowPopupMessage(cvTransferDate.ErrorMessage, "E")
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
    ElseIf rfvTransferLocation.IsValid = False Then
      Call ShowPopupMessage(rfvTransferLocation.ErrorMessage, "E")
    End If

  End Sub

  Protected Sub btnTransferDelete_Click()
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
    Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
    Dim txtTransferStatus As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferStatus"), HiddenField)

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
    objTransferHistory.Location = txtTransferLocation.Text
    objTransferHistory.Status = txtTransferStatus.Value
    objTransferHistory.Section_ID = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryObjectProperty().Section_ID

    Dim objMessage As MessageObject = Nothing
    objMessage = EmployeeTransferHistoryManager.DeleteEmployeeTransferHistory(objTransferHistory)
    If objMessage.MsgCode = "" Then
      Dim objEmployee As Employee
      objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
      objMessage = EmployeeTransferHistoryManager.SendEmailTransferDepartmentNotification(objTransferHistory, objEmployee)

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

  Protected Sub btnTransferWarningOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    TransferDepartment()
  End Sub

  Protected Sub btnUAMAccess_Click()
    Dim GvwApplication As GridView = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpApplication").FindControl("GvwApplication"), GridView)
    Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
    btnUAMAccess.Enabled = False
    btnUAMAccess.CssClass = "cssButtonSemiLongDisabled"

    AutoCreateUAMAccount(True)
    GvwApplication.DataBind()

    btnUAMAccess.Enabled = True
    btnUAMAccess.CssClass = "cssButtonSemiLong"
  End Sub
#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("EmployeeBrowse.aspx")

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
    Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
    Dim txtLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtLocation"), TextBox)
    Dim txtPhysicalLastDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtPhysicalLastDate"), TextBox)
    Dim txtRemarks As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtRemarks"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstStatusCode"), DropDownList)

    Dim objUser As User
    Dim objUserHR As User
    Dim objMessage As MessageObject = New MessageObject()
    btnSaveEmployee.Visible = rBlnValue
    btnSaveNewEmployee.Visible = rBlnValue
    btnDeleteEmployee.Visible = rBlnValue
    btnAddNewEmployee.Visible = Not rBlnValue
    btnAuditEmployee.Visible = Not rBlnValue
    btnPrintEmployee.Visible = Not rBlnValue
    btnCloseEmployee.Visible = Not rBlnValue
    btnUAMAccess.Visible = Not rBlnValue

    If rBlnValue Then
      If btnPrintItemList.Visible Then btnPrintItemList.Visible = False
      If btnPrintSystemList.Visible Then btnPrintSystemList.Visible = False
    End If

    btnSaveEmployee.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewEmployee.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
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
    btnTransferDepartment.CssClass = "cssButtonLongDisabled"
    btnTransferSave.Visible = False
    btnTransferDelete.Visible = False
    btnTransferLockMode.Visible = Not rBlnValue
    btnTransferLockMode.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonLong")
    btnTransferSave.CssClass = "cssButtonLongDisabled"
    btnTransferDelete.CssClass = "cssButtonLongDisabled"
    If btnTransferSave IsNot Nothing Then btnTransferSave.Attributes.Add("onclick", " this.disabled = true; this.className = 'cssButtonLongDisabled';" + ClientScript.GetPostBackEventReference(btnTransferSave, Nothing) + ";")
    If btnTransferDelete IsNot Nothing Then btnTransferDelete.Attributes.Add("onclick", " this.disabled = true;  this.className = 'cssButtonLongDisabled';" + ClientScript.GetPostBackEventReference(btnTransferDelete, Nothing) + ";")

    If (rBlnValue) Then
      btnLockModeEmployee.CommandArgument = "View"
      btnLockModeEmployee.Text = Resources.Caption.ViewMode
      btnLockModeEmployee.CssClass = "cssButtonMid"

      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
      objUserHR = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)

      If objUser IsNot Nothing Then 'open to all modules
        LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
        ctrEmployeeEmailBrowse.Lock_Mode = True

        'ElseIf GeneralManager.GetEmployeeImportSetting = "0" Then 'importing employee is not allowed, open to HR GROUP

      ElseIf objUserHR IsNot Nothing Then 'open to HR GROUP
        LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
        ctrEmployeeEmailBrowse.Lock_Mode = True

      ElseIf (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False Then '"EMHD016" - Admin Group (to update ext) 
        lstExtNumber.CssClass = "cssDropdownMandatory"
        lstExtNumber.BackColor = System.Drawing.Color.FromName("#FFFFCA")
        lstExtNumber.Enabled = "true"
        txtUsergroup.Value = GeneralManager.GetGroupADMIN
      ElseIf (UserManager.GetIsRestrictedAccess("EMHD017", True)) = False Then '"EMHD017"  - IT Group (to update email)
        txtADAccount.ReadOnly = False
        txtADAccount.CssClass = "cssTextBoxMandatory"
        txtADAccount.BackColor = System.Drawing.Color.FromName("#FFFFCA")
        If txtUsergroup.Value <> GeneralManager.GetGroupADMIN Then
          txtUsergroup.Value = GeneralManager.GetGroupIT
        Else
          txtUsergroup.Value = ""
        End If
        If GeneralManager.GetADMandatory = 1 Then rfvADAccount.Visible = True
        LockingManager.SetEnableDisableObjectOnForm(ctrEmployeeEmailBrowse, True)
        ctrEmployeeEmailBrowse.Lock_Mode = True
      Else
        lstExtNumber.Enabled = True
        lstExtNumber.CssClass = "cssDropdown"
        lstExtNumber.BackColor = Drawing.Color.White

        txtADAccount.ReadOnly = False
        txtADAccount.CssClass = "cssTextBox"
        txtADAccount.BackColor = Drawing.Color.White

        LockingManager.SetEnableDisableObjectOnForm(ctrEmployeeEmailBrowse, True)
        ctrEmployeeEmailBrowse.Lock_Mode = True

        txtLocation.ReadOnly = False
        txtLocation.CssClass = "cssTextBox"
        txtLocation.BackColor = Drawing.Color.White

        lstStatusCode.Enabled = True
        lstStatusCode.CssClass = "cssDropdownMandatory"
        lstStatusCode.BackColor = System.Drawing.Color.FromName("#FFFFCA")

        txtPhysicalLastDate.ReadOnly = False
        txtPhysicalLastDate.CssClass = "cssTextBox"
        txtPhysicalLastDate.BackColor = Drawing.Color.White

        txtRemarks.ReadOnly = False
        txtRemarks.CssClass = "cssTextBox"
        txtRemarks.BackColor = Drawing.Color.White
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
    lstHOD.DataBind()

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
    lstTransferHOD.DataBind()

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
        'txtResignationEmail_OnValueChanged()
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
    If lstExtNumber.Items.Count > 1 Then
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

  Protected Sub lstPositionType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstPositionType As DropDownList
    Dim chkRCS As CheckBox
    Dim chkTravel As CheckBox
    Dim chkUAM As CheckBox

    If (frmEmployee.CurrentMode = FormViewMode.Edit) Then
      lstPositionType = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)
      chkRCS = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
      chkTravel = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
      chkUAM = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
      ConfirmationUamAccessMessage()
    Else
      lstPositionType = CType(frmEmployee.FindControl("lstPositionType"), DropDownList)
      chkRCS = CType(frmEmployee.FindControl("chkRCS"), CheckBox)
      chkTravel = CType(frmEmployee.FindControl("chkTravel"), CheckBox)
      chkUAM = CType(frmEmployee.FindControl("chkUAM"), CheckBox)
    End If

    If lstPositionType.SelectedValue = "TS" Then
      chkRCS.Checked = False
      chkTravel.Checked = False
      chkUAM.Checked = False
      chkUAM.Enabled = True
    ElseIf lstPositionType.SelectedValue = GeneralManager.GetPositionHOD Or lstPositionType.SelectedValue = GeneralManager.GetPositionSupervisor Then
      chkRCS.Checked = True
      chkTravel.Checked = True
      chkUAM.Checked = True
      chkUAM.Enabled = False
    Else
      chkRCS.Checked = True
      chkTravel.Checked = True
      chkUAM.Checked = False
      chkUAM.Enabled = True
    End If

  End Sub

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
    'AUTO CREATE RCS ACCOUNT
    Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
    Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
    Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
    Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
    Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
    Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
    Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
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
    Dim intDepartment As Integer = 0
    Dim intCompany As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
    lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "RCSUserBrowse.aspx", objMessage)
    objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
    If lstRCSSystemCode.Count > 0 And chkRCS.Checked = True Then
      For j = 0 To lstRCSSystemCode.Count - 1
        strRCSSystemCode = lstRCSSystemCode.Item(j)
        lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.Text, objMessage, "")
        lstCompanyMaster = RCSManager.GetCompanys(strRCSSystemCode, lstOrgStruct.Text, objMessage, "")
        lstRoleMaster = RCSManager.GetRoles(strRCSSystemCode, "User", "", objMessage, "")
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
        End If
        If lstCompanyMaster.Count > 0 Then
          intCompany = lstCompanyMaster(0).Company_ID
        End If

        Dim objRCS As RCS = New RCS

        Dim intRCSUserID As Integer = 0
        intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, txtEmployeeID.Text, objMessage)
        'intRCSUserID = RCSManager.GetUserIDByADAccount(strRCSSystemCode, objEmployee.AD_Account, objMessage)
        If intRCSUserID <> 0 Then
          objRCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage)

          If objRCS.User_ID = 0 Then
            objRCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage, GeneralManager.GetConnectionString)
            objRCS.Source_Table_Type = ""
          Else
            objRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If

          If objRCS.User_ID = 0 Then
            ShowPopupMessage(Resources.ErrorMsg.NoRCSAccount, "E")
            Return
          Else
            objRCS.Full_Name = txtBank_Account_Name.Text
            RCSManager.InsertUpdateUserOnly(objRCS, GeneralManager.GetConnectionString)
          End If
        Else
          ShowPopupMessage(Resources.ErrorMsg.NoRCSAccount, "E")
          Return
        End If
      Next

    End If


  End Sub


  Protected Sub AutoCreateRCSAccount()
    'AUTO CREATE RCS ACCOUNT
    Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
    Dim chkRCS As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkRCS"), CheckBox)
    Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
    Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
    Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
    Dim txtBank_Account_Name As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtBank_Account_Name"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
    Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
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
    Dim intDepartment As Integer = 0
    Dim intCompany As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
    lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "RCSUserBrowse.aspx", objMessage)
    objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
    If lstRCSSystemCode.Count > 0 And chkRCS.Checked = True Then
      For j = 0 To lstRCSSystemCode.Count - 1
        strRCSSystemCode = lstRCSSystemCode.Item(j)
        lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
        lstCompanyMaster = RCSManager.GetCompanys(strRCSSystemCode, lstOrgStruct.Text, objMessage, "")
        lstRoleMaster = RCSManager.GetRoles(strRCSSystemCode, "User", "", objMessage, "")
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
          objDepartment.Department_Desc = lstDepartment.SelectedItem.Text
          objDepartment.System_Code = strRCSSystemCode
          objDepartment.Action = "INSERT"
          objDepartment.Status_User = True
          RCSManager.InsertUpdateDepartment(objDepartment, GeneralManager.GetConnectionString)
          lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.Text, objMessage, "")
          If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
        End If
        If lstCompanyMaster.Count > 0 Then
          intCompany = lstCompanyMaster(0).Company_ID
        End If

        Dim objRCS As RCS = New RCS

        Dim intRCSUserID As Integer = 0
        intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, txtEmployeeID.Text, objMessage)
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
        objRCS.Account_Name = txtADAccount.Text
        objRCS.User_Name = txtEmployeeName.Text

        objRCS.Full_Name = txtBank_Account_Name.Text
        objRCS.Role_ID = intRole
        objRCS.Confirmation = False

        objRCS.Joined_Date = txtJoinedDate.Text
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
        objRCS.Department_ID = intDepartment
        objRCS.Department_Head_ID = 0
        Dim dtEffectiveDate As Date = CDate(txtJoinedDate.Text)

        objRCS.Effective_Date = Format(dtEffectiveDate, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(dtEffectiveDate, GeneralManager.GetTimeEntryFormatConfig)

        RCSManager.InsertUpdateUserWithoutApproval(objRCS)

      Next
      ApprovalManager.TransferEffectiveUser(True, objMessage)
    End If


  End Sub

  Protected Sub AutoCreateTravelAccount()

    'AUTO CREATE RCS ACCOUNT
    Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
    Dim chkTravel As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkTravel"), CheckBox)
    Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
    Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
    Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
    Dim txtADAccount As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtADAccount"), TextBox)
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
    lstTravelSystemCode = SystemAccessManager.GetDefaultSystemByType(lstOrgStruct.SelectedValue, "HDPUserBrowse.aspx", objMessage)
    objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
    objEmployeeCompany = OrgStructManager.GetOrgStruct(objEmployee.OrgStruct_Code, objMessage)
    If lstTravelSystemCode.Count > 0 And chkTravel.Checked = True Then
      For j = 0 To lstTravelSystemCode.Count - 1
        strTravelSystemCode = lstTravelSystemCode.Item(j)
        Dim strSearchDepartmentName As String = lstDepartment.SelectedItem.Text.Trim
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
        objHDP.User_Login_ID = txtADAccount.Text
        objHDP.User_Name = txtEmployeeName.Text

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

        Dim dtEffectiveDate As Date = CDate(txtJoinedDate.Text)

        objHDP.Effective_Date = Format(dtEffectiveDate, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(dtEffectiveDate, GeneralManager.GetTimeEntryFormatConfig)

        HDPManager.InsertUpdateUserWithoutApproval(objHDP)

      Next
      ApprovalManager.TransferEffectiveUser(True, objMessage)
    End If


  End Sub

  Protected Sub AutoCreateUAMAccount(Optional ByVal isFromButton As Boolean = False)

    'AUTO CREATE RCS ACCOUNT
    Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeID"), TextBox)
    'Dim chkUAM As CheckBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("chkUAM"), CheckBox)
    Dim lstDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstDepartment"), DropDownList)
    Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
    Dim txtJoinedDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtJoinedDate"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtEmployeeName"), TextBox)
    Dim btnUAMAccess As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnUAMAccess"), Button)
    Dim lstPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstPositionType"), DropDownList)

    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    Dim lstEmail As List(Of Employee) = New List(Of Employee)
    Dim strUAMSystemCode As String = ""
    Dim objEmployeeCompany As OrgStruct = New OrgStruct

    Dim lstDepartmentMaster As List(Of HDP) = New List(Of HDP)
    Dim lstLocationMaster As List(Of HDP) = New List(Of HDP)

    Dim lstUAMSystemCode As List(Of String) = New List(Of String)
    Dim blnRequestCreated As Boolean = False

    Dim strEmail As String = ""
    Dim intDepartment As Integer = 1
    Dim intLocation As Integer = 0
    Dim i As Integer = 0
    Dim j As Integer = 0
    Dim strRoles As String = ""

    Dim lstSystem As List(Of SystemAccess) = SystemAccessManager.GetServers("UAM", "", "", GeneralManager.GetStatusActive, objMessage, "", "")
    objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    lstEmail = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
    objEmployeeCompany = OrgStructManager.GetOrgStruct(objEmployee.OrgStruct_Code, objMessage)


    If (btnUAMAccess.CommandArgument = "Revoke" And isFromButton = True) Then
      For Each objSystem In lstSystem
        strUAMSystemCode = objSystem.System_Code
        Dim objStandardUser As StandardUser = Nothing
        Dim objStandardUserTemp As StandardUser = Nothing
        objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", txtEmployeeID.Text, objMessage)

        objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)

        If objStandardUser IsNot Nothing Or objStandardUserTemp IsNot Nothing Then
          objStandardUser = New StandardUser
          objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
          objStandardUser.System_Code = strUAMSystemCode
          objStandardUser.User_ID = txtEmployeeID.Text
          objStandardUser.User_Name = txtEmployeeName.Text
          objStandardUser.Employee_ID = txtEmployeeID.Text
          If lstEmail.Count > 0 Then
            strEmail = lstEmail(0).Email
          End If
          objStandardUser.Email = strEmail
          objStandardUser.Status = GeneralManager.GetStatusActive
          objStandardUser.Action = "UPDATE"
          If objStandardUserTemp Is Nothing Then
            objStandardUser.Source_Table_Type = ""
          Else
            objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
          objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser)
          objStandardUserTemp = objStandardUser
          If objMessage.MsgCode = "" Then
            Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
            Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
            Dim objGroup As StandardUser = Nothing
            Dim objGroupInsert As StandardUser = Nothing
            lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")
            strRoles = ""
            For Each objGroup In lstGroup
              If objGroup.Group_Code = GeneralManager.GetGroupRequester Then
                objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                strRoles = IIf(strRoles = "", "", strRoles & ", ") & objGroup.Group_Code
              ElseIf objGroup.Group_Code = GeneralManager.GetGroupApprover Then
                If SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, Nothing, "", txtEmployeeID.Text).Count < 1 Then
                  objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                  objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                  strRoles = IIf(strRoles = "", "", strRoles & ", ") & objGroup.Group_Code
                End If
              End If
            Next

            blnRequestCreated = True
            If (isFromButton) And strRoles <> "" Then
              objStandardUser.Action = btnUAMAccess.CommandArgument
              EmployeeManager.SendEmailAcknowledgementAccessUpdate(objStandardUser, strRoles)
            End If

          End If
          btnUAMAccess.CommandArgument = "Grant"
          btnUAMAccess.Text = Resources.Caption.ButtonGrantUAMAccess
        End If
      Next


    ElseIf (btnUAMAccess.CommandArgument = "Grant" Or isFromButton = False) Then
      For Each objSystem In lstSystem
        strUAMSystemCode = objSystem.System_Code
        Dim objStandardUser As StandardUser = Nothing
        Dim objStandardUserTemp As StandardUser = Nothing
        objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", txtEmployeeID.Text, objMessage)

        objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)

        If objStandardUser Is Nothing And objStandardUserTemp Is Nothing Then
          'CREATE UAM USER
          objStandardUser = New StandardUser
          objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
          objStandardUser.System_Code = strUAMSystemCode
          objStandardUser.User_ID = txtEmployeeID.Text
          objStandardUser.User_Name = txtEmployeeName.Text
          objStandardUser.Employee_ID = txtEmployeeID.Text
          If lstEmail.Count > 0 Then
            strEmail = lstEmail(0).Email
          End If
          objStandardUser.Email = strEmail
          objStandardUser.Status = GeneralManager.GetStatusActive
          objStandardUser.Action = "INSERT"
          objStandardUser.Effective_Date = txtJoinedDate.Text
          objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser)
          objStandardUserTemp = objStandardUser
          If objMessage.MsgCode = "" Then
            strRoles = ""

            objStandardUser.Action = "INSERT"
            objStandardUser.Group_Code = GeneralManager.GetGroupRequester
            objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
            strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code

            If lstPositionType.SelectedValue = GeneralManager.GetPositionHOD Then
              objStandardUser.Group_Code = GeneralManager.GetGroupApprover
              objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
              strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
            End If

            blnRequestCreated = True
          End If
        Else
          'USER ALREADY EXIST

          objStandardUser = New StandardUser
          objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
          objStandardUser.System_Code = strUAMSystemCode
          objStandardUser.User_ID = txtEmployeeID.Text
          objStandardUser.User_Name = txtEmployeeName.Text
          objStandardUser.Employee_ID = txtEmployeeID.Text
          If lstEmail.Count > 0 Then
            strEmail = lstEmail(0).Email
          End If
          objStandardUser.Email = strEmail
          objStandardUser.Status = GeneralManager.GetStatusActive
          objStandardUser.Action = "UPDATE"
          If objStandardUserTemp Is Nothing Then
            objStandardUser.Source_Table_Type = ""
          Else
            objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
          objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser)
          objStandardUserTemp = objStandardUser
          If objMessage.MsgCode = "" Then
            Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
            Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
            Dim objGroup As StandardUser = Nothing
            Dim objGroupInsert As StandardUser = Nothing
            lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")

            For Each objGroup In lstGroup
              If objGroup.Group_Code <> GeneralManager.GetGroupRequester And objGroup.Group_Code <> GeneralManager.GetGroupApprover Then
                lstNewGroup.Add(objGroup)
              End If
              objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
              objMessage = StandardUserManager.DeleteUserGroup(objGroup)
            Next

            strRoles = ""
            If lstPositionType.SelectedValue = GeneralManager.GetPositionHOD Or _
               lstPositionType.SelectedValue = GeneralManager.GetPositionSupervisor Or _
               isFromButton Then
              objStandardUser = New StandardUser
              objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
              objStandardUser.System_Code = strUAMSystemCode
              objStandardUser.User_ID = txtEmployeeID.Text
              objStandardUser.Group_Code = GeneralManager.GetGroupRequester
              strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
              lstNewGroup.Add(objStandardUser)
            End If

            If lstPositionType.SelectedValue = GeneralManager.GetPositionHOD Or _
              SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, Nothing, "", txtEmployeeID.Text).Count > 0 Then
              objStandardUser = New StandardUser
              objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
              objStandardUser.System_Code = strUAMSystemCode
              objStandardUser.User_ID = txtEmployeeID.Text
              objStandardUser.Group_Code = GeneralManager.GetGroupApprover
              strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
              lstNewGroup.Add(objStandardUser)
            End If

            For Each objGroup In lstNewGroup
              objGroup.Action = "INSERT"
              objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
              objMessage = StandardUserManager.InsertUpdateUserGroup(objGroup)
            Next


            blnRequestCreated = True
          End If
        End If

        If blnRequestCreated Then
          If (isFromButton) And strRoles <> "" Then
            objStandardUserTemp.Action = btnUAMAccess.CommandArgument
            EmployeeManager.SendEmailAcknowledgementAccessUpdate(objStandardUserTemp, strRoles)
          End If
        End If

        btnUAMAccess.CommandArgument = "Revoke"
        btnUAMAccess.Text = Resources.Caption.RevokeUAMAccess
      Next
    End If

    ApprovalManager.TransferEffectiveUser(True, objMessage)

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
  Protected Sub cvTransferDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
    If IsDate(txtTransferDate.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub txtTransferDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim txtTransferDate As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDate"), TextBox)
    Dim cvTransferDate As CustomValidator = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("cvTransferDate"), CustomValidator)

    If IsDate(txtTransferDate.Text) Then
      txtTransferDate.Text = Format(Convert.ToDateTime(txtTransferDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvTransferDate.ErrorMessage = Resources.Message.TransferDateFormat
    End If
  End Sub

  Protected Sub txtTransferDepartment_OnValueChanged()
    Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
    Dim txtTransferDepartment As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferDepartment"), HiddenField)
    If Not lstTransferDepartment.Items.FindByValue(txtTransferDepartment.Value) Is Nothing Then
      lstTransferDepartment.SelectedValue = txtTransferDepartment.Value
    End If

  End Sub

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

    If lstTransferDepartment.Items.Count > 1 Then
      If lstTransferDepartment.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDown(lstTransferDepartment, "")
      End If
    Else
      'Dim lstOrgStruct As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstOrgStruct"), DropDownList)
      Dim txtOrgStruct As HiddenField = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtOrgStruct"), HiddenField)

      If txtOrgStruct.Value = "" Then
        lstTransferDepartment.Items.Clear()
        dtsDepartmentList.SelectParameters("rStrOrgStructCode").DefaultValue = "_______"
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
    End If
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

    If blnAccess = True Then
      Dim lstTransferDepartment As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferDepartment"), DropDownList)
      Dim lstTransferPositionType As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferPositionType"), DropDownList)
      Dim lstTransferHOD As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferHOD"), DropDownList)
      Dim lstTransferReportingTo As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferReportingTo"), DropDownList)
      Dim lstTransferExtNumber As DropDownList = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("lstTransferExtNumber"), DropDownList)
      Dim txtTransferLocation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)
      Dim txtTransferDesignation As TextBox = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("txtTransferLocation"), TextBox)

      If (UserManager.GetIsRestrictedAccess("EMHD016", True)) = False And UserManager.GetIsRestrictedAccess("EMHD004", True) = True Then
        lstTransferExtNumber.Enabled = rBlnValue
        lstTransferExtNumber.CssClass = If(rBlnValue, "cssDropdown", "cssDropdownDisabled")
        lstTransferExtNumber.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        btnTransferDelete.Visible = False
      Else
        LockingManager.SetEnableDisableObjectOnForm(Me.frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("pnlTransfer"), rBlnValue)
        txtTransferDesignation.ReadOnly = Not rBlnValue
        txtTransferDate.ReadOnly = Not rBlnValue
        lstTransferExtNumber.Enabled = rBlnValue
        txtTransferLocation.ReadOnly = Not rBlnValue
        txtTransferDate.CssClass = If(rBlnValue, "cssTextBoxMandatory", "cssTextBoxReadOnly")
        txtTransferDesignation.CssClass = If(rBlnValue, "cssTextBoxMandatory", "cssTextBoxReadOnly")
        lstTransferExtNumber.CssClass = If(rBlnValue, "cssDropdown", "cssDropdownDisabled")
        txtTransferLocation.CssClass = If(rBlnValue, "cssTextBox", "cssTextBoxReadOnly")
        lstTransferDepartment.Enabled = rBlnValue
        lstTransferPositionType.Enabled = rBlnValue
        lstTransferHOD.Visible = rBlnValue
        lstTransferReportingTo.Enabled = rBlnValue
        lstTransferDepartment.CssClass = If(rBlnValue, "cssDropdownMandatory", "cssDropdownDisabled")
        lstTransferPositionType.CssClass = If(rBlnValue, "cssDropdownMandatory", "cssDropdownDisabled")
        lstTransferHOD.CssClass = If(rBlnValue, "cssDropdownMandatory", "cssDropdownDisabled")
        lstTransferReportingTo.CssClass = If(rBlnValue, "cssDropdownMandatory", "cssDropdownDisabled")

        txtTransferDate.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        txtTransferDesignation.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        lstTransferExtNumber.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        txtTransferLocation.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        lstTransferDepartment.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        lstTransferPositionType.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        lstTransferHOD.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))
        lstTransferReportingTo.BackColor = If(rBlnValue, System.Drawing.Color.FromName("#FFFFCA"), System.Drawing.Color.FromName("#F3F1F1"))

        btnTransferDelete.Visible = rBlnValue
        btnTransferDelete.CssClass = IIf(rBlnValue, "cssButtonLong", "cssButtonLongDisabled")
      End If

      btnTransferSave.Visible = rBlnValue
      btnTransferSave.CssClass = IIf(rBlnValue, "cssButtonLong", "cssButtonLongDisabled")
    End If
    If (rBlnValue) Then
      btnTransferLockMode.CommandArgument = "View"
      btnTransferLockMode.Text = Resources.Caption.ViewMode & IIf(GeneralManager.GetUserCulture.ToLower() = GeneralManager.GetENLanguage.ToLower(), " ", String.Empty) & Resources.Caption.TransferDept
      btnTransferLockMode.Width = New Unit(178, UnitType.Pixel)
    Else
      btnTransferLockMode.CommandArgument = "Edit"
      btnTransferLockMode.Text = Resources.Caption.EditMode & IIf(GeneralManager.GetUserCulture.ToLower() = GeneralManager.GetENLanguage.ToLower(), " ", String.Empty) & Resources.Caption.TransferDept
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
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

      Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)
      Dim btnModify As LinkButton = CType(e.Row.Cells(0).FindControl("btnModify"), LinkButton)
      Dim strRequestSysNo As String = objRequest.Request_SysNo
      Dim strRequestStatus As String = objRequest.Status
      Dim strScript As String = ""

      btnView.Text = Resources.Caption.View
      btnModify.Text = Resources.Caption.Modify
      btnModify.PostBackUrl = "RequestItemEntry.aspx" & "?id=" & strRequestSysNo & "&eid=" & Request.QueryString("id")

      If strRequestStatus <> GeneralManager.GetRequestStatusNew And strRequestStatus <> GeneralManager.GetRequestStatusRejected Then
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
#End Region

#Region "Locking & Timers"

  Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session expiration timer is up.                 ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExpiration.Visible = False
    popShowSessionExtensionPopup.Hide()
    popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExtension.Visible = False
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


    If lstStatus.SelectedValue = GeneralManager.GetStatusInactive Or lstStatus.SelectedValue = GeneralManager.GetStatusPending Then
      btnExistingSystemRequest.Visible = False
      btnExistingSystemRequest.CssClass = "cssButtonLongDisabled"
      btnNewSystemRequest.Visible = False
      btnNewSystemRequest.CssClass = "cssButtonLongDisabled"
      btnNewItemRequest.Visible = False
      btnNewItemRequest.CssClass = "cssButtonLongDisabled"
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
          btnExistingSystemRequest.CssClass = "cssButtonLongDisabled"
          btnNewSystemRequest.Visible = False
          btnNewSystemRequest.CssClass = "cssButtonLongDisabled"
          btnNewItemRequest.Visible = False
          btnNewItemRequest.CssClass = "cssButtonLongDisabled"
        End If

      End If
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
      btnLockModeEmployee.CssClass = "cssButtonMidDisabled"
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
      btnSaveNewEmployee.CssClass = "cssButtonMidDisabled"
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
      btnNewSystemRequest.CssClass = "cssButtonLongDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ExistingRequestButton()

    Dim btnExistingSystemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnExistingSystemRequest"), Button)

    If (UserManager.GetIsRestrictedAccess("EMHD014", True)) Then
      btnExistingSystemRequest.Visible = False
      btnExistingSystemRequest.CssClass = "cssButtonLongDisabled"

    End If

  End Sub

  Private Sub CheckRestriction_EditMode_NewItemRequestButton()

    Dim btnNewItemRequest As Button = CType(frmEmployee.FindControl("tcEmployee").FindControl("tpEmployeeDetail").FindControl("btnNewItemRequest"), Button)

    If (UserManager.GetIsRestrictedAccess("EMHD015", True)) Then
      btnNewItemRequest.Visible = False
      btnNewItemRequest.CssClass = "cssButtonLongDisabled"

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
      btnTransferDepartment.CssClass = "cssButtonLongDisabled"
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

#End Region

End Class

