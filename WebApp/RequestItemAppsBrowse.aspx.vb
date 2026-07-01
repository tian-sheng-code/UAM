Imports System.IO
Imports System.Collections.Generic
Imports System.Data

Partial Class RequestItemAppsBrowse
  Inherits BasePage

  Dim blnQuantityChecking As Boolean
  Dim blnSelectedItem As Boolean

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
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) And Request.QueryString("id") <> "" Then
          frmRequestItem.DefaultMode = FormViewMode.Edit
          frmRequestItem.DataBind()
        Else
          frmRequestItem.DefaultMode = FormViewMode.Insert
          LockingManager.SetEnableDisableMenu(Me.Master, False)
          ExecutePageLoad()
        End If
      Else
        frmRequestItem.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
        ExecutePageLoad()
      End If
    
      If (frmRequestItem.DefaultMode = FormViewMode.Edit) And (frmRequestItem.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()
    If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmRequestItem_DataBound() Handles frmRequestItem.DataBound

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

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmRequestItem.FindControl("lblPageTitle"), Label)
      Dim lblRequestRefNo As Label = CType(frmRequestItem.FindControl("lblRequestRefNo"), Label)
      Dim lblEmployeeName As Label = CType(frmRequestItem.FindControl("lblEmployeeName"), Label)
      Dim lblEmployeeID As Label = CType(frmRequestItem.FindControl("lblEmployeeID"), Label)
      Dim lblCompany As Label = CType(frmRequestItem.FindControl("lblCompany"), Label)
      Dim lblDepartment As Label = CType(frmRequestItem.FindControl("lblDepartment"), Label)
      Dim lblReportingTo As Label = CType(frmRequestItem.FindControl("lblReportingTo"), Label)
      Dim lblHOD As Label = CType(frmRequestItem.FindControl("lblHOD"), Label)
      Dim lblEmailAccount As Label = CType(frmRequestItem.FindControl("lblEmailAccount"), Label)
      Dim lblApply As Label = CType(frmRequestItem.FindControl("lblApply"), Label)
      Dim lblBusinessApplications As Label = CType(frmRequestItem.FindControl("lblBusinessApplications"), Label)
  

      ''--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenRequestItemBrowse & " > " & Resources.Caption.ScreenRequestItemEntry
      Page.Title = Resources.Caption.ScreenRequestItemEntry
      lblRequestRefNo.Text = Resources.Caption.RequestID

      lblEmployeeName.Text = Resources.Caption.EmployeeName
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblCompany.Text = Resources.Caption.Company
      lblDepartment.Text = Resources.Caption.Department
     
      lblReportingTo.Text = Resources.Caption.ReportingTo
      lblHOD.Text = Resources.Caption.HOD
      lblEmailAccount.Text = Resources.Caption.Email
      lblApply.Text = Resources.Caption.ItemRequestAppsApply
      lblBusinessApplications.Text = Resources.Caption.BusinessApplications
      
      If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)

        '--- Set Language
        btnPrintRequestItem.Text = Resources.Caption.ButtonPrint

      Else '--- NEW

        '--- Control Declarations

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

    If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      'Call CheckRestriction_EditMode_LockModeRequestButton()
      'Call CheckRestriction_EditMode_AuditRequestButton()
      Call CheckRestriction_EditMode_PrintRequestButton()
      ' Call CheckRestriction_EditMode_AddNewRequestButton()

      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If

    Else '--- NEW

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
    Dim txtCompanyName As TextBox = CType(frmRequestItem.FindControl("txtCompanyName"), TextBox)
    Dim txtDepartmentName As TextBox = CType(frmRequestItem.FindControl("txtDepartmentName"), TextBox)
    Dim txtReportingToName As TextBox = CType(frmRequestItem.FindControl("txtReportingToName"), TextBox)
    Dim txtHODName As TextBox = CType(frmRequestItem.FindControl("txtHODName"), TextBox)
    Dim txtEmailAccount As TextBox = CType(frmRequestItem.FindControl("txtEmailAccount"), TextBox)
    Dim objMessage As MessageObject = New MessageObject
    txtEmployeeID.Text = Request.QueryString("eid")
    If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

     

    Else '--- NEW

     
    End If


    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")

    If objMessage.MsgType = "W" Then
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), "W")
    ElseIf objMessage.MsgType = "E" Then
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), "E")
    ElseIf objEmployee IsNot Nothing Then
      txtEmployeeName.Text = objEmployee.Employee_Name
      txtCompanyName.Text = objEmployee.OrgStruct_Short_Name
      txtDepartmentName.Text = objEmployee.Department_Desc
      txtReportingToName.Text = objEmployee.ReportingTo_Name
      txtHODName.Text = objEmployee.HOD_Name
      If lstEmployeeEmail.Count > 0 Then
        txtEmailAccount.Text = lstEmployeeEmail.Item(0).Email
      End If
    End If

  
  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmRequestItem_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmRequestItem.ItemInserting

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Status") = GeneralManager.GetRequestItemStatusActive
    e.Values("Effective_Date") = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

  End Sub

  Protected Sub frmRequestItem_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmRequestItem.ItemUpdating

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.NewValues("Status") = GeneralManager.GetRequestItemStatusActive
    e.NewValues("Effective_Date") = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

  End Sub

  Protected Sub frmRequestItem_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmRequestItem.ItemDeleting

    'Dim txtCompanyCode As HiddenField = CType(frmEmployee.FindControl("txtCompanyCode"), HiddenField)
    'Dim txtEmployeeID As TextBox = CType(frmEmployee.FindControl("txtEmployeeID"), TextBox)
    'Dim txtSectionID As HiddenField = CType(frmEmployee.FindControl("txtSectionID"), HiddenField)

    'e.Keys("Action") = "DELETE"
    'e.Keys("Company_Code") = txtCompanyCode.Value
    'e.Keys("Employee_ID") = txtEmployeeID.Text
    'e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmRequestItem_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmRequestItem.ItemInserted

    GeneralManager.PreservedInsertedData(frmRequestItem, e)

  End Sub

  Protected Sub frmRequestItem_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmRequestItem.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmRequestItem, e)

  End Sub

  Protected Sub dtsRequestItem_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
    

    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsRequestItem_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      

    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If
  End Sub

  Protected Sub dtsRequestItem_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsRequestItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseRequestItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnLockModeRequestItem_Click()

    Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)

    If (btnLockModeRequestItem.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_PrintRequestButton()
      frmRequestItem.DataBind()

    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveRequestButton()
      frmRequestItem.DataBind()
    End If

  End Sub

  Protected Sub btnPrintOnBoardingForm_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=REQUESTITEM_FORM" & "&para1=" & txtRequestSysNo.Value & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    If Request.QueryString("type") IsNot Nothing Then
      If Request.QueryString("type") = "eid" Then
        Response.Redirect("RequestItemBrowse.aspx?eid=" & Request.QueryString("eid"))
      Else
        Response.Redirect("RequestItemBrowse.aspx")
      End If
    Else
      Response.Redirect("RequestItemBrowse.aspx")
    End If


  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)
   
    btnPrintRequestItem.Enabled = Not rBlnValue

    btnPrintRequestItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

   
    'LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    'LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
    'Call CheckRestriction_EditMode_AllButton()
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub CheckDuplicateAccount(ByVal rStrSystemCode As String, ByRef rLnkAddNew As HyperLink)
    Dim blnExists As Boolean = False
    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rStrSystemCode, objMessage)
    Dim strResult As String = ""
 
    strResult = SystemAccessManager.GetUserLoginExists(Request.QueryString("eid"), "T", objSystemAccess)

    If strResult = Resources.Caption.OK Then
      blnExists = True
    ElseIf strResult = Resources.Caption.Failed Then
      objSystemAccess.Access_TableName = objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
    
      strResult = SystemAccessManager.GetUserLoginExists(Request.QueryString("eid"), "T", objSystemAccess)

      If strResult = Resources.Caption.OK Then blnExists = True
    End If

    If blnExists = True Then rLnkAddNew.Visible = False
  End Sub

  

#End Region

#Region "Other Events"


  Protected Sub gvwRequestItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwRequestItem.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim lnkAddNew As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAddNew"), HyperLink)
      Dim lnkAddNewTechnician As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAddNewTechnician"), HyperLink)
      Dim txtSystemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtSystemCode"), HiddenField)
      Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(1).FindControl("txtNavigateUrl"), HiddenField)
      Dim lblSystemDesc As Label = CType(e.Row.Cells(0).FindControl("lblSystemDesc"), Label)

      '  Dim lnkSystemDesc As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemDesc"), HyperLink)
      '  Dim lnkSystemCompany As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemCompany"), HyperLink)
      '  Dim lnkRemark As HyperLink = CType(e.Row.Cells(0).FindControl("lnkRemark"), HyperLink)
      '  Dim lnkAddNew As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAddNew"), HyperLink)
      '  Dim lnkAddNewTechnician As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAddNewTechnician"), HyperLink)
      '  Dim lnkModify As HyperLink = CType(e.Row.Cells(0).FindControl("lnkModify"), HyperLink)
      '  Dim lnkModifyTechnician As HyperLink = CType(e.Row.Cells(0).FindControl("lnkModifyTechnician"), HyperLink)
      '  Dim txtUserIDValue As HiddenField = CType(e.Row.Cells(0).FindControl("txtUserIDValue"), HiddenField)
      '  Dim txtApprover1By As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover1By"), HiddenField)
      '  Dim txtApprover2By As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover2By"), HiddenField)
      Dim objMessage As MessageObject = New MessageObject
      If txtNavigateUrl.Value <> "" Then
        lnkAddNew.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&eid=" & Request.QueryString("eid")
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          lnkAddNewTechnician.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & txtSystemCode.Value & "&eid=" & Request.QueryString("eid")
        End If
      Else
        lnkAddNew.NavigateUrl = ""
      End If
      'If Request.QueryString("type") IsNot Nothing Then
      'lnkAddNew.NavigateUrl = lnkAddNew.NavigateUrl & "&type=" & Request.QueryString("type")
      'If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
      '  lnkAddNewTechnician.NavigateUrl = lnkAddNewTechnician.NavigateUrl & "&type=" & Request.QueryString("type")
      'End If
      'If Request.QueryString("type") = "N" Then
      lnkAddNew.Visible = True
      If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then lnkAddNewTechnician.Visible = True

      'If user is already exist, hide the link
      If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") = True And lblSystemDesc.Text.Contains("Travel") = True Then
        Dim intUserID As Integer = HDPManager.GetTechnicianIDByEmployeeID(txtSystemCode.Value, Request.QueryString("eid"), objMessage)
        If intUserID = 0 Then
          lnkAddNewTechnician.Visible = True
        Else
          lnkAddNewTechnician.Visible = False
        End If
        intUserID = HDPManager.GetUserIDByEmployeeID(txtSystemCode.Value, Request.QueryString("eid"), objMessage)
        If intUserID = 0 Then
          lnkAddNew.Visible = True
        Else
          lnkAddNew.Visible = False
        End If
      Else
        CheckDuplicateAccount(txtSystemCode.Value, lnkAddNew)
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          CheckDuplicateAccount(txtSystemCode.Value, lnkAddNewTechnician)
        End If

      End If

      'End If

      'Else
      '  lnkAddNew.Visible = True
      '  If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then lnkAddNewTechnician.Visible = True
      'End If
      If lnkAddNew.NavigateUrl.Contains("type") Then
      Else
        lnkAddNew.NavigateUrl = lnkAddNew.NavigateUrl & "&type=E"
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          lnkAddNewTechnician.NavigateUrl = lnkAddNewTechnician.NavigateUrl & "&type=E"
        End If
      End If
    End If
  End Sub

 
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

    Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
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
      Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
      Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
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

      Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
      Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, txtEmployeeID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_AllButton()
    Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
    If btnLockModeRequestItem IsNot Nothing Then
      'if rejected, LockMode button is enable

      'else, LockMode button is disable

    End If
  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IRHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IRHD003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeRequestButton()

    Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)

    If (UserManager.GetIsRestrictedAccess("IRHD007", True)) Then
      btnLockModeRequestItem.Enabled = False
      btnLockModeRequestItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveRequestButton()

    Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)

    If (UserManager.GetIsRestrictedAccess("IRHD005", True)) Then
      btnSaveRequestItem.Enabled = False
      btnSaveRequestItem.CssClass = "cssButtonDisabled"
    End If

  End Sub



  Private Sub CheckRestriction_EditMode_PrintRequestButton()

    Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)

    If (UserManager.GetIsRestrictedAccess("IRHD009", True)) Then
      btnPrintRequestItem.Enabled = False
      btnPrintRequestItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class
