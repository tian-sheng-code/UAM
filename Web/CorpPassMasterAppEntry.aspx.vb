Imports System.IO
Imports System.Data
Imports System.Collections.Generic
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel

Public Class CorpPassMasterAppEntry
    Inherits BasePage

    Public Enum ExcelDocumentFormat
        Xls
        Xlsx
    End Enum

#Region "Page Standard"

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
      If (Request.QueryString("t") IsNot Nothing) Then
        If Request.QueryString("id") IsNot Nothing And Request.QueryString("t") IsNot Nothing Then
          If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id") And HttpUtility.UrlEncode(Request.QueryString("t")) = Request.QueryString("t")) Then
            frmMaster.DefaultMode = FormViewMode.Edit
            frmMaster.DataBind()
          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          frmMaster.DefaultMode = FormViewMode.Insert
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmMaster.DefaultMode = FormViewMode.Edit) And (frmMaster.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmMaster_DataBound() Handles frmMaster.DataBound

    Dim strSourceTable As String = "CORPPASSMASTERAPP"

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetObjectProperty(strSourceTable)
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmMaster.FindControl("lblCode"), Label)
      Dim lblAgency As Label = CType(frmMaster.FindControl("lblAgency"), Label)
      Dim lblDescription As Label = CType(frmMaster.FindControl("lblDescription"), Label)
      Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)
      Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)
      Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)
      Dim btnCloseMaster As Button = CType(frmMaster.FindControl("btnCloseMaster"), Button)
      Dim rfvDescription As RequiredFieldValidator = CType(frmMaster.FindControl("rfvDescription"), RequiredFieldValidator)
      Dim rfvAgency As RequiredFieldValidator = CType(frmMaster.FindControl("rfvAgency"), RequiredFieldValidator)
      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblAgency.Text = Resources.CorpPassCaption.Agency

      lblStatus.Text = Resources.Caption.Status
      btnSaveMaster.Text = Resources.Caption.ButtonSave
      btnSaveNewMaster.Text = Resources.Caption.ButtonSaveNew
      btnCloseMaster.Text = Resources.Caption.ButtonClose
      rfvDescription.ErrorMessage = Resources.Message.DescriptionRequired
      rfvAgency.ErrorMessage = Resources.CorpPassMessage.AgencyRequired

      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.CorpPassCaption.ScreenMasterAgencyBrowse & " > " & objSystemAccess.System_Description & " " & Resources.CorpPassCaption.ScreenMasterAppEntry
      Page.Title = objSystemAccess.System_Description & " " & Resources.CorpPassCaption.ScreenMasterAppEntry

      If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteMasterConfirmation As Literal = CType(frmMaster.FindControl("litDeleteMasterConfirmation"), Literal)
        Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)
        Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)
        Dim btnDeleteMasterOK As Button = CType(frmMaster.FindControl("btnDeleteMasterOK"), Button)
        Dim btnDeleteMasterCancel As Button = CType(frmMaster.FindControl("btnDeleteMasterCancel"), Button)
        Dim lblDeleteMasterTitle As Label = CType(frmMaster.FindControl("lblDeleteMasterTitle"), Label)

        '--- Set Language
        litDeleteMasterConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteMaster.Text = Resources.Caption.ButtonDelete
        btnAddNewMaster.Text = Resources.Caption.ButtonAddNew
        btnDeleteMasterOK.Text = Resources.Caption.ButtonDelete
        btnDeleteMasterCancel.Text = Resources.Caption.ButtonCancel
        lblDeleteMasterTitle.Text = Resources.Caption.Confirmation


      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

        '--- Set Language
        rfvCode.ErrorMessage = Resources.Message.CodeRequired
        revCode.ErrorMessage = Resources.Message.RegularExpressionValidatorURL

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
    '---     Sub btnLockModeMaster_Click                                                   ---
    '-----------------------------------------------------------------------------------------

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeMasterButton()
      Call CheckRestriction_EditMode_AddNewMasterButton()
      Call CheckRestriction_EditMode_DeleteMasterButton()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If
      Dim txtMasterSystemGroup As HiddenField = CType(frmMaster.FindControl("txtMasterSystemGroup"), HiddenField)
      Dim lstMasterSystemGroup As DropDownList = CType(frmMaster.FindControl("lstMasterSystemGroup"), DropDownList)
      If Not lstMasterSystemGroup.Items.FindByValue(txtMasterSystemGroup.Value) Is Nothing Then
        lstMasterSystemGroup.SelectedValue = txtMasterSystemGroup.Value
      End If
      Dim txtAgency As HiddenField = CType(frmMaster.FindControl("txtAgency"), HiddenField)
      Dim lstAgency As DropDownList = CType(frmMaster.FindControl("lstAgency"), DropDownList)

      If lstAgency.Items.FindByValue(txtAgency.Value) IsNot Nothing Then lstAgency.SelectedValue = txtAgency.Value
      lstAgency_SelectedIndexChanged(Me, Nothing)

      Dim txtStatus As HiddenField = CType(frmMaster.FindControl("txtStatus"), HiddenField)
      Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
      If lstStatus.Items.FindByValue(txtStatus.Value) IsNot Nothing Then lstStatus.SelectedValue = txtStatus.Value


    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstAgency As DropDownList = CType(frmMaster.FindControl("lstAgency"), DropDownList)
    Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Agency_ID") = lstAgency.SelectedValue
    e.Values("Status") = lstStatus.SelectedValue
  End Sub

  Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim txtSystemCode As HiddenField = CType(frmMaster.FindControl("txtSystemCode"), HiddenField)
    Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim lstMasterSystemGroup As DropDownList = CType(frmMaster.FindControl("lstMasterSystemGroup"), DropDownList)
    Dim lstAgency As DropDownList = CType(frmMaster.FindControl("lstAgency"), DropDownList)
    Dim objMessage As MessageObject = New MessageObject
    If lstStatus.SelectedValue = GeneralManager.GetStatusInactive Then
      If ExternalManager.IsUserRoleUsed(txtSystemCode.Value, txtCode.Text, objMessage) Then
        ShowPopupMessage(Resources.Message.UserRoleAssignment, "W")
        e.Cancel = True
        Return
      End If
    End If

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("System_Code") = txtSystemCode.Value
    e.NewValues("System_GroupCode") = lstMasterSystemGroup.SelectedValue
    e.NewValues("Agency_ID") = lstAgency.SelectedValue
    e.NewValues("Status") = lstStatus.SelectedValue
  End Sub

  Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting

    Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)
    Dim txtSystemCode As HiddenField = CType(frmMaster.FindControl("txtSystemCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = txtSystemCode.Value
    e.Keys("Section_ID") = txtSectionID.Value
    e.Keys("Agency_ID") = txtCode.Text

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmMaster_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmMaster.ItemInserted

    GeneralManager.PreservedInsertedData(frmMaster, e)

  End Sub

  Protected Sub frmMaster_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmMaster.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmMaster, e)

  End Sub

  Protected Sub dtsMasterUserRole_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterApp.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMaster_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsMasterUserRole_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterApp.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMaster_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterUserRole_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterApp.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error 
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterUserRole_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterApp.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseMaster_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

    Protected Sub btnAddNewMaster_Click()
        Response.Redirect("CorpPassMasterAppEntry.aspx?t=" & Request.QueryString("t"))
    End Sub


    Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objMessage As MessageObject = New MessageObject
        Dim strcode = HttpUtility.ParseQueryString(HttpContext.Current.Request.Url.PathAndQuery).Get("id")
        'Dim dsResult As DataSet = ExportDataManager.GetUserSystemAccessReport(lstCompany.SelectedValue, lstDepartment.SelectedValue, lstApplication.SelectedValue, lstUser.SelectedValue, objMessage)
        Dim dsResult As DataSet = CorpPassManager.GetDSEmployeeList(Request.QueryString("id"))

        ' create workbook
        Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
        ExcelOutputManager.CreateWorksheetFromDataTable(wb, "UserList", dsResult.Tables(0))
        Dim strFileName As String

        ' output to http
        strFileName = "EmployeeList_DigitalService_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

        RegisterOpenDownloadExcelScript(wb, strFileName)

    End Sub

    Protected Sub btnLockModeMaster_Click()

    Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)

    If (btnLockModeMaster.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewMasterButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()
      Call CheckRestriction_EditMode_DeleteMasterButton()
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub SetObjectProperty(ByVal rStrSourceTable As String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtDescription As TextBox = CType(frmMaster.FindControl("txtDescription"), TextBox)

    Dim objMaster = MasterManager.GetMasterObjectProperty(rStrSourceTable)

    txtCode.MaxLength = objMaster.Code_MaxLength
    txtDescription.MaxLength = objMaster.Description_MaxLength

  End Sub

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("CorpPassMasterAppBrowse.aspx?t=" & Request.QueryString("t"))

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)
    Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)
    Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)
    Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)
    Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)
    Dim btnCloseMaster As Button = CType(frmMaster.FindControl("btnCloseMaster"), Button)

    btnSaveMaster.Enabled = rBlnValue
    btnSaveNewMaster.Enabled = rBlnValue
    btnDeleteMaster.Enabled = rBlnValue
    btnAddNewMaster.Enabled = Not rBlnValue
    btnCloseMaster.Enabled = Not rBlnValue

    btnSaveMaster.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewMaster.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteMaster.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewMaster.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseMaster.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeMaster.CommandArgument = "View"
      btnLockModeMaster.Text = Resources.Caption.ViewMode
    Else
      btnLockModeMaster.CommandArgument = "Edit"
      btnLockModeMaster.Text = Resources.Caption.EditMode
    End If

    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub



  Protected Sub lstAgency_DataBound(sender As Object, e As EventArgs)
    lstAgency_SelectedIndexChanged(Me, Nothing)
  End Sub


  Protected Sub lstAgency_SelectedIndexChanged(sender As Object, e As EventArgs)
    'Dim lstAgency As DropDownList = CType(frmMaster.FindControl("lstAgency"), DropDownList)

    'dtsMasterAppList.SelectParameters("rStrAgencyCode").DefaultValue = lstAgency.SelectedValue
    'dtsMasterAppList.DataBind()
  End Sub

#End Region

#Region "Other Events"

    Protected Sub lstMasterSystemGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Call GeneralManager.AddBlankDropDownAll(CType(sender, DropDownList), "")
    End Sub

    Protected Sub RegisterOpenDownloadExcelScript(ByVal rWb As IWorkbook, ByVal rStrAttachmentFilename As String)
        Dim sessionID As String = "ExcelFile"
        Using ms As New System.IO.MemoryStream()
            rWb.Write(ms)
            Session(sessionID) = ms.GetBuffer()
        End Using


        Dim strScript As String = GetOpenDownloadExcelScript(sessionID, rStrAttachmentFilename)
        ClientScript.RegisterStartupScript(Me.GetType, "DownloadExcel", strScript, True)
    End Sub

    Protected Function GetOpenDownloadExcelScript(ByVal rStrSessionID As String, ByVal rStrAttachmentFilename As String) As String
        Dim strUrl As String = ResolveClientUrl(String.Format("~/DownloadExcel.aspx?sessionID={0}&f={1}", rStrSessionID, rStrAttachmentFilename))
        Dim strScript As String = String.Format("window.open('{0}','{1}', 'menubar=0, toolbar=0, location=0, status=0, resizable=1, width=500, height=500');", strUrl, "ExcelFile")


        Return strScript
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

    Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)
    Dim txtSystemCode As HiddenField = CType(frmMaster.FindControl("txtSystemCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim strRecordID As String = txtSystemCode.Value & "_" & txtCode.Text
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(GeneralManager.GetCurrentCompanyCode, txtSectionID.Value, strRecordID, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

  End Sub

  Private Sub CheckLockedRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section checks whether or not record is being locked.                       ---
    '---  2. If not locked, then lock the record now.                                         ---
    '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
    '---  4. If locked by other people then check the expiration, if expire then release.     ---
    '---  5. If locked by other people and not expire, then pop-up a message.                 ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim objLocking As Locking = Nothing
      Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)
      Dim txtSystemCode As HiddenField = CType(frmMaster.FindControl("txtSystemCode"), HiddenField)
      Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
      Dim strRecordID As String = txtSystemCode.Value & "_" & txtCode.Text
      Dim strLockedMessage As String = ""

      objLocking = LockingManager.GetLocking(txtSectionID.Value, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(GeneralManager.GetCurrentCompanyCode, txtSectionID.Value, strRecordID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          Call SetEnableLockUnlockButton(True)
          Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)
      Dim txtSystemCode As HiddenField = CType(frmMaster.FindControl("txtSystemCode"), HiddenField)
      Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
      Dim strRecordID As String = txtSystemCode.Value & "_" & txtCode.Text

      Call LockingManager.UnlockRecord(GeneralManager.GetCurrentCompanyCode, txtSectionID.Value, strRecordID, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("CPMP002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("CPMP003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeMasterButton()

    Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("CPMP007", True)) Then
      btnLockModeMaster.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveMasterButton()

    Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("CPMP005", True)) Then
      btnSaveMaster.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewMasterButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("CPMP004", True)) Or (UserManager.GetIsRestrictedAccess("CPMP005", True)) Then
      btnSaveNewMaster.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteMasterButton()

    Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("CPMP006", True)) Then
      btnDeleteMaster.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewMasterButton()

    Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("CPMP004", True)) Then
      btnAddNewMaster.Visible = False
    End If

  End Sub

#End Region


End Class

