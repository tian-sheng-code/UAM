Imports System.IO
Imports System.Collections.Generic
Imports AjaxControlToolkit

Public Class LockerMasterEntry
  Inherits BasePage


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
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          frmMaster.DefaultMode = FormViewMode.Edit
          frmMaster.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmMaster.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)

        'default status is available
        'Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        'lstStatus.SelectedValue = "A"
        'lstStatus.Enabled = False
        'lstStatus.CssClass = "cssDropdownReadOnly"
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

      Dim txtStartSessionExpiration As HiddenField = CType(frmMaster.FindControl("txtStartSessionExpiration"), HiddenField)
      Dim tmrSessionExpiration As Timer = CType(frmMaster.FindControl("tmrSessionExpiration"), Timer)
      Dim tmrSessionExtension As Timer = CType(frmMaster.FindControl("tmrSessionExtension"), Timer)
      Dim popShowSessionExtensionPopup As ShowPopup = CType(frmMaster.FindControl("popShowSessionExtensionPopup"), ShowPopup)
      Dim popShowSessionExpirationPopup As ShowPopup = CType(frmMaster.FindControl("popShowSessionExpirationPopup"), ShowPopup)

      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmMaster_DataBound() Handles frmMaster.DataBound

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
      Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
      Dim lblFloor As Label = CType(frmMaster.FindControl("lblFloor"), Label)
      Dim lblLocation As Label = CType(frmMaster.FindControl("lblLocation"), Label)
      Dim lblDetails As Label = CType(frmMaster.FindControl("lblDetails"), Label)
    

      Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
      Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
      Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)

      Dim rfvFloor As RequiredFieldValidator = CType(frmMaster.FindControl("rfvFloor"), RequiredFieldValidator)
      Dim rfvLocation As RequiredFieldValidator = CType(frmMaster.FindControl("rfvLocation"), RequiredFieldValidator)
      Dim cfvFloor As CustomValidator = CType(frmMaster.FindControl("cfvFloor"), CustomValidator)
      Dim cfvLocation As CustomValidator = CType(frmMaster.FindControl("cfvLocation"), CustomValidator)
 
      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenMasterLockerEntry
      lblFloor.Text = Resources.Caption.FloorLocker
      lblLocation.Text = Resources.Caption.Location
      lblDetails.Text = Resources.Caption.Details

      btnSave.Text = Resources.Caption.ButtonSave
      btnSaveNew.Text = Resources.Caption.ButtonSaveNew
      btnClose.Text = Resources.Caption.ButtonClose

      rfvFloor.ErrorMessage = Resources.Message.FloorRequired
      rfvLocation.ErrorMessage = Resources.Message.LocationRequired
      

      If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteConfirmation As Literal = CType(frmMaster.FindControl("litDeleteConfirmation"), Literal)
        Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
        Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
        Dim btnDeleteOK As Button = CType(frmMaster.FindControl("btnDeleteOK"), Button)
        Dim btnDeleteCancel As Button = CType(frmMaster.FindControl("btnDeleteCancel"), Button)
        Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
        Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
        Dim lblDeleteTitle As Label = CType(frmMaster.FindControl("lblDeleteTitle"), Label)

        '--- Set Language
        litDeleteConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDelete.Text = Resources.Caption.ButtonDelete
        btnAddNew.Text = Resources.Caption.ButtonAddNew
        btnDeleteOK.Text = Resources.Caption.ButtonDelete
        btnDeleteCancel.Text = Resources.Caption.ButtonCancel
        btnAudit.Text = Resources.Caption.ButtonAudit
        btnPrint.Text = Resources.Caption.ButtonPrint
        lblDeleteTitle.Text = Resources.Caption.Confirmation

      Else '--- NEW

      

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
      Call CheckRestriction_EditMode_LockModeButton()
      Call CheckRestriction_EditMode_AddNewButton()
      Call CheckRestriction_EditMode_AuditButton()
      Call CheckRestriction_EditMode_PrintButton()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
      Call CheckRestriction_EditMode_DeleteButton()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim objDetailList As List(Of Locker.LockerDetail) = Nothing

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      '--- edit item car park detail
      objDetailList = CType(frmMaster.DataItem(), Locker).LockerList

    Else '--- NEW

      '--- Control Declarations
    
      '--- new item carp park detail
      objDetailList = New List(Of Locker.LockerDetail)

    End If

    '--- child tables
    objDetailList.Add(New Locker.LockerDetail) 'insert empty row
    ViewState("LockerDataSource") = objDetailList
    Call BindGridview(objDetailList)

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode

    Dim objList As List(Of Locker.LockerDetail) = ViewState("LockerDataSource")
    e.Values("LockerList") = objList.GetRange(0, objList.Count - 1)

  End Sub

  Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)


    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    Dim objList As List(Of Locker.LockerDetail) = ViewState("LockerDataSource")
    e.NewValues("LockerList") = objList.GetRange(0, objList.Count - 1)

  
  End Sub

  Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting

    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSysNo As HiddenField = CType(frmMaster.FindControl("txtSysNo"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)

    Dim objMessage As MessageObject = New MessageObject
    If HandoverItemManager.CheckItemUsedInHandover(txtSysNo.Value, objMessage) = True Then
      Call ShowPopupMessage(Resources.ErrorMsg.ItemIsInUsed, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value

    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmMaster_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmMaster.ItemInserted

    GeneralManager.PreservedInsertedData(frmMaster, e)

  End Sub

  Protected Sub frmMaster_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmMaster.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmMaster, e)

  End Sub

  Protected Sub dtsMaster_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNew_Click()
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

  Protected Sub dtsMaster_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNew_Click()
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

  Protected Sub dtsMaster_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      UnlockRecord()
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMaster_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Selected

    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Other Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNew_Click()
    Response.Redirect("LockerMasterEntry.aspx")
  End Sub

  Protected Sub btnLockMode_Click()

    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

    If (btnLockMode.CommandArgument = "View") Then

      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewButton()
      Call CheckRestriction_EditMode_AuditButton()
      Call CheckRestriction_EditMode_PrintButton()
      frmMaster.DataBind()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
      Call CheckRestriction_EditMode_DeleteButton()
    End If

  End Sub

  Protected Sub btnAudit_Click()

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

    Response.Redirect("LockerMasterAudit.aspx?id=" & txtCode.Text)

  End Sub

  Protected Sub btnPrint_Click()

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

  End Sub


  Protected Sub btnSave_Click()
    SaveLockers(True)
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("LockerMasterBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
    Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
    Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)
    Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
    Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
    Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
    Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)
    Dim btnAddNewLocker As Button = CType(frmMaster.FindControl("btnAddNewLocker"), Button)

    btnSave.Visible = rBlnValue
    btnSaveNew.Visible = rBlnValue
    btnDelete.Visible = rBlnValue
    btnAddNew.Visible = Not rBlnValue
    btnAudit.Visible = Not rBlnValue
    btnPrint.Visible = Not rBlnValue
    btnClose.Visible = Not rBlnValue
    btnAddNewLocker.Visible = rBlnValue

    btnSave.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNew.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDelete.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNew.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAudit.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrint.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnClose.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAddNewLocker.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")

    If (rBlnValue) Then
      btnLockMode.CommandArgument = "View"
      btnLockMode.Text = Resources.Caption.ViewMode
      btnLockMode.CssClass = "cssButtonMid"
    Else
      btnLockMode.CommandArgument = "Edit"
      btnLockMode.Text = Resources.Caption.EditMode
      btnLockMode.CssClass = "cssButton"
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

    'disable head if status is issued
    'Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
    'If rBlnValue And (lstStatus.SelectedValue = "P" Or lstStatus.SelectedValue = "C" Or lstStatus.SelectedValue = "I") Then _
    '   LockingManager.LockInput(Me.Master)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Detail Grid"
  
  Protected Sub btnAddNewLocker_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'SaveLockers(False)
    GetLockerFromControl(-1)
  End Sub

  Protected Sub txtLockerCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstLockerDataSource As List(Of Locker.LockerDetail) = CType(Session("LockerDataSource"), List(Of Locker.LockerDetail))
    Dim txtLockerCode As TextBox = CType(sender.Parent.FindControl("txtLockerCode"), TextBox)
    Dim intRowIndex As Integer = CType(sender.parent.parent, GridViewRow).RowIndex

    lstLockerDataSource(intRowIndex).Locker_Code = txtLockerCode.Text

    Session("LockerDataSource") = lstLockerDataSource
  End Sub

  Protected Sub btnDeleteLocker_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstLockerDataSource As List(Of Locker.LockerDetail) = CType(Session("LockerDataSource"), List(Of Locker.LockerDetail))
    Dim lblLockerCode As HiddenField = CType(sender.Parent.FindControl("lblLockerCode"), HiddenField)

    If lblLockerCode Is Nothing Then
      Dim intRowIndex As Integer = CType(sender.parent.parent, GridViewRow).RowIndex
      If intRowIndex <= lstLockerDataSource.Count Then lstLockerDataSource.RemoveAt(intRowIndex)
    Else
      For intIndex As Integer = 0 To lstLockerDataSource.Count - 1
        If lstLockerDataSource(intIndex).Locker_SysNo = lblLockerCode.Value Then
          Dim objLocker As Locker = New Locker
          objLocker.Company_Code = GeneralManager.GetCurrentCompanyCode
          objLocker.Locker_SysNo = lblLockerCode.Value
          LockerManager.DeleteLocker(objLocker)
          lstLockerDataSource.RemoveAt(intIndex)
          Exit For
        End If
      Next
    End If
   

    BindGridview(lstLockerDataSource)

  End Sub

  Private Sub GetLockerFromControl(ByRef i As Integer)
    Dim Lock_Mode As Boolean = True
    ' If (frmMaster.CurrentMode = FormViewMode.Edit) Then Lock_Mode = True
    Dim btnAddNewLocker As Button = CType(frmMaster.FindControl("btnAddNewLocker"), Button)
    btnAddNewLocker.Visible = Lock_Mode
    Dim lstLockerDataSource As List(Of Locker.LockerDetail) = Session("LockerDataSource")
    If lstLockerDataSource Is Nothing Then lstLockerDataSource = New List(Of Locker.LockerDetail)
    If i < 0 Then
      AddNewRow(i, lstLockerDataSource)
    Else : AddNewRow(lstLockerDataSource.Count, lstLockerDataSource)
    End If

  End Sub

  Public Sub BindGridview(ByVal lstLockerDataSource As List(Of Locker.LockerDetail))
    Dim gvwDetail As GridView = CType(frmMaster.FindControl("gvwDetail"), GridView)
    Session("LockerDataSource") = lstLockerDataSource
    gvwDetail.DataSource = lstLockerDataSource
    gvwDetail.DataBind()
    Dim udpDetail As UpdatePanel = CType(frmMaster.FindControl("udpDetail"), UpdatePanel)
    If Not udpDetail Is Nothing Then udpDetail.Update()
  End Sub

  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstLockerDataSource As List(Of Locker.LockerDetail))
    If intListCount = -1 Then
      lstLockerDataSource.Add(New Locker.LockerDetail())
    End If

    BindGridview(lstLockerDataSource)
  End Sub

  Public Sub BindGridViewDB()

    Dim objMessage As MessageObject = Nothing
    Dim lstLockerDataSource As List(Of Locker.LockerDetail) = LockerManager.GetLocker(Request.QueryString("id"), objMessage).LockerList
    BindGridview(lstLockerDataSource)

  End Sub

  Public Sub SaveLockers(Optional ByVal saveDB As Boolean = True)
    Dim lstLockerAdded As List(Of Locker.LockerDetail) = New List(Of Locker.LockerDetail)
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean

    Dim objLocker As Locker = New Locker
    Dim objMessage As MessageObject = New MessageObject
    Dim Lock_Mode As Boolean = False
    If (frmMaster.CurrentMode = FormViewMode.Edit) Then Lock_Mode = True

    'objLocker = LockerManager.GetLocker(Request.QueryString("id"), objMessage)

    'objMessage = LockerManager.DeleteLockers(objLocker)
    'If objMessage.MsgCode = "" Then
    Dim lstLockerDataSource As List(Of Locker.LockerDetail) = Session("LockerDataSource")

    Dim gvwDetail As GridView = CType(frmMaster.FindControl("gvwDetail"), GridView)
    Dim txtFloor As TextBox = CType(frmMaster.FindControl("txtFloor"), TextBox)
    Dim txtLocation As TextBox = CType(frmMaster.FindControl("txtLocation"), TextBox)

    For intRow As Integer = 0 To gvwDetail.Rows.Count - 1
      Dim txtLockerCode As TextBox = CType(gvwDetail.Rows(intRow).Cells(0).FindControl("txtLockerCode"), TextBox)
      Dim lblLockerCode As HiddenField = CType(gvwDetail.Rows(intRow).Cells(0).FindControl("lblLockerCode"), HiddenField)
      Dim txtRemark As TextBox = CType(gvwDetail.Rows(intRow).Cells(1).FindControl("txtRemark"), TextBox)

      isValid = True
      If txtLockerCode.Text.Trim = "" Then isValid = False
      If isValid And lstLockerAdded IsNot Nothing Then
        For Each ObjRole In lstLockerAdded
          If ObjRole.Locker_Code = txtLockerCode.Text.Trim Then
            isValid = False
            Exit For
          End If
        Next
      End If
      If Not isValid Then Continue For

      objLocker = New Locker
      objLocker.Action = "INSERT"
      If lblLockerCode IsNot Nothing Then
        If lblLockerCode.Value <> "" Then
          objLocker = LockerManager.GetLocker(lblLockerCode.Value, objMessage)
          objLocker.Action = "UPDATE"
          objLocker.Status = lstLockerDataSource(intRow).Status
        Else
          objLocker.Status = GeneralManager.GetLockerStatusAvailable
        End If
      Else
        objLocker.Status = GeneralManager.GetLockerStatusAvailable
      End If
      objLocker.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocker.Locker_Code = txtLockerCode.Text.Trim
      objLocker.Floor = txtFloor.Text.Trim
      objLocker.Location = txtLocation.Text.Trim
      objLocker.Remark = txtRemark.Text.Trim

      If saveDB Then
        objMessage = LockerManager.InsertUpdateLocker(objLocker)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
          intSuccess = intSuccess + 1
        Else
          intFail = intFail + 1
        End If
      End If
      Dim objLockerDetail As Locker.LockerDetail = New Locker.LockerDetail
      objLockerDetail.Locker_Code = objLocker.Locker_Code
      objLockerDetail.Locker_SysNo = objLocker.Locker_SysNo
      objLockerDetail.Floor = objLocker.Floor
      objLockerDetail.Location = objLocker.Location
      lstLockerAdded.Add(objLockerDetail)

    Next

    BindGridview(lstLockerAdded)
    'End If

    If saveDB Then
      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
        Call BackToBrowsePage()
        'BindGridViewDB()
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Protected Sub gvwDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    'If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
    '  'e.Row.FindControl("btnAdd").Visible = blnEditLastRow
    '  'e.Row.FindControl("btnUpdate").Visible = Not blnEditLastRow
    'Else 'static row
    '  'Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
    '  Dim btnDelete As Button = CType(e.Row.FindControl("btnDeleteLocker"), Button)
    '  'btnEdit.CommandArgument = e.Row.RowIndex.ToString()
    '  'btnEdit.Visible = Not blnOnlyOneRecord
    '  btnDelete.CommandArgument = e.Row.RowIndex.ToString()
    '  btnDelete.Visible = Not blnOnlyOneRecord
    'End If

  End Sub


#End Region

#Region "Other Events"

  Protected Overrides Sub OnPreRender(ByVal e As System.EventArgs)
    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)
    If Not btnLockMode Is Nothing Then
      Dim lstGrid As String() = {"gvwDetail"}
      Dim btnAddNewLocker As Button = CType(frmMaster.FindControl("btnAddNewLocker"), Button)

      Dim blnValue As Boolean = btnLockMode.CommandArgument = "View"
      For Each strGrid As String In lstGrid
        Dim gvw As GridView = CType(frmMaster.FindControl(strGrid), GridView)

        For Each objRow As GridViewRow In gvw.Rows
          If objRow.RowType = DataControlRowType.DataRow Then
            Dim txtLockerCode As TextBox = CType(objRow.FindControl("txtLockerCode"), TextBox)
            Dim btnDeleteDetail As ImageButton = CType(objRow.FindControl("btnDeleteLocker"), ImageButton)
            Dim txtLockerStatus As HiddenField = CType(objRow.FindControl("txtLockerStatus"), HiddenField)
            If Not btnDeleteDetail Is Nothing Then
              txtLockerCode.Enabled = blnValue
              btnDeleteDetail.Visible = blnValue 'And blnAllowDeleteDetail
              If txtLockerStatus.Value = GeneralManager.GetLockerStatusIssued Then
                btnDeleteDetail.Visible = False
              End If
              'btnDeleteDetail.CssClass = IIf(btnDeleteDetail.Enabled, "cssButton", "cssButtonDisabled")
            End If
          End If
        Next
      Next
    End If

    MyBase.OnPreRender(e)
  End Sub

#End Region

#Region "Locking & Timers"

  Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session expiration timer is up.                 ---
    '-----------------------------------------------------------------------------------------
    Dim txtStartSessionExpiration As HiddenField = CType(frmMaster.FindControl("txtStartSessionExpiration"), HiddenField)
    Dim tmrSessionExpiration As Timer = CType(frmMaster.FindControl("tmrSessionExpiration"), Timer)
    Dim tmrSessionExtension As Timer = CType(frmMaster.FindControl("tmrSessionExtension"), Timer)
    Dim popShowSessionExtensionPopup As ShowPopup = CType(frmMaster.FindControl("popShowSessionExtensionPopup"), ShowPopup)
    Dim popShowSessionExpirationPopup As ShowPopup = CType(frmMaster.FindControl("popShowSessionExpirationPopup"), ShowPopup)

    tmrSessionExpiration.Enabled = False
    popShowSessionExtensionPopup.Hide()
    popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '-----------------------------------------------------------------------------------------
    Dim tmrSessionExtension As Timer = CType(frmMaster.FindControl("tmrSessionExtension"), Timer)
    Dim popShowSessionExtensionPopup As ShowPopup = CType(frmMaster.FindControl("popShowSessionExtensionPopup"), ShowPopup)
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

    Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtStartSessionExpiration As HiddenField = CType(frmMaster.FindControl("txtStartSessionExpiration"), HiddenField)
    Dim tmrSessionExpiration As Timer = CType(frmMaster.FindControl("tmrSessionExpiration"), Timer)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, ItemCarParkManager.GetItemCarParkObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = ItemCarParkManager.GetItemCarParkObjectProperty().Section_ID
      Dim strRecordID As String = Request.QueryString("id")
      Dim txtStartSessionExpiration As HiddenField = CType(frmMaster.FindControl("txtStartSessionExpiration"), HiddenField)
      Dim tmrSessionExpiration As Timer = CType(frmMaster.FindControl("tmrSessionExpiration"), Timer)
      Dim tmrSessionExtension As Timer = CType(frmMaster.FindControl("tmrSessionExtension"), Timer)


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, strRecordID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)

      Dim strRecordID As String = Request.QueryString("id")
      Dim tmrSessionExpiration As Timer = CType(frmMaster.FindControl("tmrSessionExpiration"), Timer)
      Dim tmrSessionExtension As Timer = CType(frmMaster.FindControl("tmrSessionExtension"), Timer)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, LockerManager.GetLockerObjectProperty().Section_ID, strRecordID, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("LKHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("LKHD003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeButton()

    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD007", True)) Then
      btnLockMode.Visible = False
      btnLockMode.CssClass = "cssButtonDisabledMid"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveButton()

    Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD005", True)) Then
      btnSave.Visible = False
      btnSave.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD004", True)) Or (UserManager.GetIsRestrictedAccess("LKHD005", True)) Then
      btnSaveNew.Visible = False
      btnSaveNew.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteButton()

    Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD006", True)) Then
      btnDelete.Visible = False
      btnDelete.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewButton()

    Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD004", True)) Then
      btnAddNew.Visible = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditButton()

    Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD008", True)) Then
      btnAudit.Visible = False
      btnAudit.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintButton()

    Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)

    If (UserManager.GetIsRestrictedAccess("LKHD009", True)) Then
      btnPrint.Visible = False
      btnPrint.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DetailScreen()

    frmMaster.FindControl("gvwDetail").Visible = Not (UserManager.GetIsRestrictedAccess("CPDT001", True))

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewDetailButton()

    'frmMaster.FindControl("btnAddNewLocker").Visible = Not (UserManager.GetIsRestrictedAccess("CPDT001", True)) And Not (UserManager.GetIsRestrictedAccess("CPDT002", True))

  End Sub

#End Region


End Class