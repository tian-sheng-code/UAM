Imports System.IO
Imports System.Collections.Generic
Imports System.Data


Partial Class controls_ItemRequestBankToken
    Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _request_sysno As String = ""
  Dim _emp_id As String = ""
  Dim _emp_name As String = ""
  Dim _lstBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)
  'Dim _lock_mode As Boolean = False
  'Dim _hide_button As Boolean = False

  Public Property Request_SysNo() As String
    Get
      Return _request_sysno
    End Get
    Set(ByVal value As String)
      _request_sysno = value
      txtRequestSysNo.Value = Request_SysNo
    End Set
  End Property

  Public Property Emp_ID() As String
    Get
      Return _emp_id
    End Get
    Set(ByVal value As String)
      _emp_id = value
      txtEmpID.Value = Emp_ID
    End Set
  End Property

  Public Property Emp_Name() As String
    Get
      Return _emp_name
    End Get
    Set(ByVal value As String)
      _emp_name = value
      txtEmpName.Value = _emp_name
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return CType(ViewState("_lock_mode"), Boolean)
    End Get
    Set(ByVal value As Boolean)
      ViewState("_lock_mode") = value
      'btnAddNewBankToken.Enabled = Lock_Mode
      'btnAddNewBankToken.CssClass = IIf(Lock_Mode, "cssButton", "cssButtonDisabled")
      'CheckRestriction_BrowseMode_AddNewBankTokenButton()
      'gvwBankToken.Enabled = Lock_Mode
      'Dim objMessage As MessageObject = Nothing
      'BindEmailGridview(lstEmail)
    End Set
  End Property

  Public Property Hide_Button() As Boolean
    Get
      Return CType(ViewState("_hide_button"), Boolean)
    End Get
    Set(ByVal value As Boolean)
      ViewState("_hide_button") = value
      'Dim i As Integer
      'For i = 0 To gvwBankToken.Rows.Count - 1
      '  Dim btnEditBankToken As ImageButton = CType(gvwBankToken.Rows(i).FindControl("btnEditBankToken"), ImageButton)
      '  btnEditBankToken.Visible = Not _hide_button
      'Next
    End Set
  End Property

  Public Property LstBankTokenRequestItem() As List(Of RequestItem)
    Get
      Return ViewState("SelectedBankToken")
    End Get
    Set(ByVal value As List(Of RequestItem))
      _lstBankTokenRequestItem = value
      ViewState("SelectedBankToken") = _lstBankTokenRequestItem
      gvwBankToken.DataSource = _lstBankTokenRequestItem
      gvwBankToken.DataBind()
    End Set
  End Property


#End Region

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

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

      '--- Set Language
      btnAddNewBankToken.Text = Resources.Caption.ButtonAddNew
      lblBankTokenTitle.Text = Resources.Caption.BankToken
      gvwBankToken.Columns(0).HeaderText = ""
      gvwBankToken.Columns(1).HeaderText = Resources.Caption.Bank
      gvwBankToken.Columns(2).HeaderText = Resources.Caption.Location
      gvwBankToken.Columns(3).HeaderText = Resources.Caption.CompanyGroup
      gvwBankToken.Columns(4).HeaderText = Resources.Caption.Company
      gvwBankToken.Columns(5).HeaderText = Resources.Caption.PreviousAccess
      gvwBankToken.Columns(6).HeaderText = Resources.Caption.NewAccess
      gvwBankToken.Columns(7).HeaderText = Resources.Caption.Remarks
      gvwBankToken.Columns(8).HeaderText = Resources.Caption.RequestAction
      gvwBankToken.EmptyDataText = Resources.Message.GridNoRecord

      gvwBankTokenCompanyList.Columns(0).HeaderText = Resources.Caption.Company
      gvwBankTokenCompanyList.Columns(1).HeaderText = Resources.Caption.Access
      gvwBankTokenCompanyList.Columns(2).HeaderText = Resources.Caption.Remarks
      gvwBankTokenCompanyList.Columns(3).HeaderText = Resources.Caption.Assign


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
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewBankTokenButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen() 

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      txtRequestSysNo.Value = Request_SysNo

    End If

  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnCancelBankToken_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewBankToken(False, CType(sender.parent, Panel))
  End Sub

  Protected Sub btnAddNewBankToken_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    txtBankTokenNewToken.Value = GeneralManager.GetYesCode
    txtBankTokenSysNo.Value = ""
    EnabledAddNewBankToken(True, CType(sender.parent.findControl("pnlEditBankToken"), Panel))
  End Sub

  Protected Sub btnAddBankToken_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim blnAdd As Boolean = False
    Dim blnUpdate As Boolean = False
    Dim blnRevoke As Boolean = False
    Dim strResultDetails As String = ""
    Dim objMessage As MessageObject = New MessageObject
    Dim objMaster As RequestItem
    Dim objMasterStatusAdd As Master
    Dim objMasterStatusNoChange As Master
    Dim objMasterStatusRevoke As Master
    Dim objMasterStatusUpdate As Master
    objMasterStatusAdd = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusAdd, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMasterStatusNoChange = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusNoChange, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMasterStatusRevoke = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusRevoke, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMasterStatusUpdate = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusUpdate, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)

    objMaster = RequestItemManager.GetBankTokenBank(lstBank.SelectedValue, objMessage)
    litConfirmSetBankToken.Text = ""
    For Each row As GridViewRow In gvwBankTokenCompanyList.Rows
      blnAdd = False
      blnUpdate = False
      blnRevoke = False
      Dim chkAssigned As CheckBox = CType(row.FindControl("chkAssigned"), CheckBox)
      Dim chkAssignedOriginal As CheckBox = CType(row.FindControl("chkAssignedOriginal"), CheckBox)
      Dim txtBankTokenCompanyCode As HiddenField = CType(row.FindControl("txtBankTokenCompanyCode"), HiddenField)
      Dim lblBankTokenCompanyDesc As Label = CType(row.FindControl("lblBankTokenCompanyDesc"), Label)
      Dim lstBankAccess As DropDownList = CType(row.FindControl("lstBankAccess"), DropDownList)
      Dim txtBankAccessOriginal As HiddenField = CType(row.FindControl("txtBankAccessOriginal"), HiddenField)
      Dim txtBankTokenRemark As TextBox = CType(row.FindControl("txtBankTokenRemark"), TextBox)
      Dim txtBankTokenRemarkOriginal As HiddenField = CType(row.FindControl("txtBankTokenRemarkOriginal"), HiddenField)
      Dim txtBankTokenStatusCode As HiddenField = CType(row.FindControl("txtBankTokenStatusCode"), HiddenField)
      Dim txtBankTokenSysNo As HiddenField = CType(row.FindControl("txtBankTokenSysNo"), HiddenField)
      If chkAssigned.Checked = True Then

        If txtBankTokenStatusCode.Value = GeneralManager.GetRequestItemBankTokenStatusAdd Then
          blnAdd = True
        ElseIf lstBankAccess.SelectedValue <> txtBankAccessOriginal.Value Or txtBankTokenRemark.Text <> txtBankTokenRemarkOriginal.Value Then
          blnUpdate = True
        Else

        End If

      ElseIf chkAssignedOriginal.Checked = True Then
        blnRevoke = True
      End If
      If blnAdd = True Then
        strResultDetails = strResultDetails & "<br/>- "
        strResultDetails = strResultDetails & objMasterStatusAdd.Description & " " & lstBank.SelectedItem.Text & " - " & lstCompanyGroup.SelectedItem.Text & " - " & lblBankTokenCompanyDesc.Text & " - " & lstBankAccess.SelectedItem.Text

      ElseIf blnUpdate = True Then
        strResultDetails = strResultDetails & "<br/>- "
        strResultDetails = strResultDetails & objMasterStatusUpdate.Description & " " & lstBank.SelectedItem.Text & " - " & lstCompanyGroup.SelectedItem.Text & " - " & lblBankTokenCompanyDesc.Text & " - " & lstBankAccess.SelectedItem.Text

      ElseIf blnRevoke = True Then
        strResultDetails = strResultDetails & "<br/>- "
        strResultDetails = strResultDetails & objMasterStatusRevoke.Description & " " & lstBank.SelectedItem.Text & " - " & lstCompanyGroup.SelectedItem.Text & " - " & lblBankTokenCompanyDesc.Text

      End If
    Next

    If strResultDetails = "" Then
      strResultDetails = "No changes applied in the bank token setup. Do you want to proceed?"
    End If
    litConfirmSetBankToken.Text = strResultDetails
    mpeConfirmSetBankToken.Show()
  End Sub

  Protected Sub btnEditBankToken_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewBankToken(True, pnlEditBankToken)
    SetEditBankToken(sender)
  End Sub

  Protected Sub btnConfirmSetBankTokenOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    SetBankTokenDetails()
  End Sub


#End Region

#Region "Sub / Function"

  Public Sub SetBankTokenDetails()
    Dim i As Integer
    Dim lstBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSelectedBankToken As RequestItem = New RequestItem
    Dim objMessage As MessageObject = New MessageObject
    Dim strIsNewToken As String = GeneralManager.GetNoCode
    Dim blnSelected As Boolean = True
    If ViewState("SelectedBankToken") Is Nothing Then
      lstBankTokenRequestItem = RequestItemManager.GetBankTokenRequestList("")
      ViewState("SelectedBankToken") = lstBankTokenRequestItem
    End If
    lstBankTokenRequestItem = CType(ViewState("SelectedBankToken"), List(Of RequestItem))
    strIsNewToken = txtBankTokenNewToken.Value
    For Each row As GridViewRow In gvwBankTokenCompanyList.Rows
      Dim chkAssigned As CheckBox = CType(row.FindControl("chkAssigned"), CheckBox)
      Dim chkAssignedOriginal As CheckBox = CType(row.FindControl("chkAssignedOriginal"), CheckBox)
      Dim txtBankTokenCompanyCode As HiddenField = CType(row.FindControl("txtBankTokenCompanyCode"), HiddenField)
      Dim lblBankTokenCompanyDesc As Label = CType(row.FindControl("lblBankTokenCompanyDesc"), Label)
      Dim lstBankAccess As DropDownList = CType(row.FindControl("lstBankAccess"), DropDownList)
      Dim txtBankAccessOriginal As HiddenField = CType(row.FindControl("txtBankAccessOriginal"), HiddenField)
      Dim txtBankTokenRemark As TextBox = CType(row.FindControl("txtBankTokenRemark"), TextBox)
      Dim txtBankTokenRemarkOriginal As HiddenField = CType(row.FindControl("txtBankTokenRemarkOriginal"), HiddenField)
      Dim txtBankTokenStatusCode As HiddenField = CType(row.FindControl("txtBankTokenStatusCode"), HiddenField)
      If chkAssigned.Checked = True Then
        If txtBankTokenStatusCode.Value = GeneralManager.GetRequestItemBankTokenStatusAdd Then
          If strIsNewToken <> GeneralManager.GetRequestItemBankTokenStatusUpdate Then
            If txtBankTokenSysNo.Value = "" Then
              strIsNewToken = GeneralManager.GetYesCode
            Else
              strIsNewToken = GeneralManager.GetRequestItemBankTokenStatusUpdate
            End If
          End If

        ElseIf lstBankAccess.SelectedValue <> txtBankAccessOriginal.Value Or txtBankTokenRemark.Text <> txtBankTokenRemarkOriginal.Value Then
          strIsNewToken = GeneralManager.GetRequestItemBankTokenStatusUpdate
        Else

        End If
        If lstBankAccess.SelectedIndex = 0 Then
          blnSelected = False
        End If
      ElseIf chkAssignedOriginal.Checked = True Then
        strIsNewToken = GeneralManager.GetRequestItemBankTokenStatusUpdate
      End If
    Next

    If blnSelected = False Then
      mpeErrorSelectAccessRight.Show()

      Exit Sub
    End If

    For i = lstBankTokenRequestItem.Count - 1 To 0 Step -1
      objSelectedBankToken = lstBankTokenRequestItem(i)
      If objSelectedBankToken.BankToken_Bank_Code = lstBank.SelectedValue And objSelectedBankToken.BankToken_CompanyGroup_Code = lstCompanyGroup.SelectedValue Then
        lstBankTokenRequestItem.RemoveAt(i)
      End If
    Next
    Dim objMaster As RequestItem
    Dim objMasterStatusAdd As Master
    Dim objMasterStatusNoChange As Master
    Dim objMasterStatusRevoke As Master
    Dim objMasterStatusUpdate As Master
    objMasterStatusAdd = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusAdd, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMasterStatusNoChange = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusNoChange, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMasterStatusRevoke = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusRevoke, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMasterStatusUpdate = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusUpdate, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage)
    objMaster = RequestItemManager.GetBankTokenBank(lstBank.SelectedValue, objMessage)

    For Each row As GridViewRow In gvwBankTokenCompanyList.Rows
      Dim chkAssigned As CheckBox = CType(row.FindControl("chkAssigned"), CheckBox)
      Dim chkAssignedOriginal As CheckBox = CType(row.FindControl("chkAssignedOriginal"), CheckBox)
      Dim txtBankTokenCompanyCode As HiddenField = CType(row.FindControl("txtBankTokenCompanyCode"), HiddenField)
      Dim lblBankTokenCompanyDesc As Label = CType(row.FindControl("lblBankTokenCompanyDesc"), Label)
      Dim lstBankAccess As DropDownList = CType(row.FindControl("lstBankAccess"), DropDownList)
      Dim txtBankAccessOriginal As HiddenField = CType(row.FindControl("txtBankAccessOriginal"), HiddenField)
      Dim txtBankTokenRemark As TextBox = CType(row.FindControl("txtBankTokenRemark"), TextBox)
      Dim txtBankTokenRemarkOriginal As HiddenField = CType(row.FindControl("txtBankTokenRemarkOriginal"), HiddenField)
      Dim txtBankTokenStatusCode As HiddenField = CType(row.FindControl("txtBankTokenStatusCode"), HiddenField)
      Dim txtBankAccessOriginalDesc As HiddenField = CType(row.FindControl("txtBankAccessOriginalDesc"), HiddenField)
      'Dim txtBankTokenSysNo As HiddenField = CType(row.FindControl("txtBankTokenSysNo"), HiddenField)
      If chkAssigned.Checked = True Then
        objSelectedBankToken = New RequestItem

        objSelectedBankToken.BankToken_CompanyGroup_Code = lstCompanyGroup.SelectedValue
        objSelectedBankToken.BankToken_CompanyGroup_Desc = lstCompanyGroup.SelectedItem.Text
        objSelectedBankToken.BankToken_Bank_Code = lstBank.SelectedValue
        objSelectedBankToken.BankToken_Bank_Desc = objMaster.BankToken_Bank_Desc
        objSelectedBankToken.BankToken_BankLocation_Code = objMaster.BankToken_BankLocation_Code
        objSelectedBankToken.BankToken_Company_Code = txtBankTokenCompanyCode.Value
        objSelectedBankToken.BankToken_Company_Desc = lblBankTokenCompanyDesc.Text
        objSelectedBankToken.BankToken_AccessRight_Code = lstBankAccess.SelectedValue
        objSelectedBankToken.BankToken_AccessRight_Desc = lstBankAccess.SelectedItem.Text
        If txtBankTokenStatusCode.Value = GeneralManager.GetRequestItemBankTokenStatusAdd Then
          objSelectedBankToken.BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
          objSelectedBankToken.BankToken_Status_Desc = objMasterStatusAdd.Description
        ElseIf lstBankAccess.SelectedValue <> txtBankAccessOriginal.Value Or txtBankTokenRemark.Text <> txtBankTokenRemarkOriginal.Value Then
          objSelectedBankToken.BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusUpdate
          objSelectedBankToken.BankToken_Status_Desc = objMasterStatusUpdate.Description
        Else
          objSelectedBankToken.BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusNoChange
          objSelectedBankToken.BankToken_Status_Desc = objMasterStatusNoChange.Description
        End If
        objSelectedBankToken.BankToken_AccessRight_Code_Original = txtBankAccessOriginal.Value
        objSelectedBankToken.BankToken_AccessRight_Desc_Original = txtBankAccessOriginalDesc.Value
        objSelectedBankToken.BankToken_Remark_Original = txtBankTokenRemarkOriginal.Value
        objSelectedBankToken.BankToken_Remark = txtBankTokenRemark.Text
        objSelectedBankToken.BankToken_NewToken = strIsNewToken
        objSelectedBankToken.BankToken_SysNo = txtBankTokenSysNo.Value
        objSelectedBankToken.Action = "INSERT"
        lstBankTokenRequestItem.Add(objSelectedBankToken)
      ElseIf chkAssignedOriginal.Checked = True Then
        objSelectedBankToken = New RequestItem

        objSelectedBankToken.BankToken_CompanyGroup_Code = lstCompanyGroup.SelectedValue
        objSelectedBankToken.BankToken_CompanyGroup_Desc = lstCompanyGroup.SelectedItem.Text
        objSelectedBankToken.BankToken_Bank_Code = lstBank.SelectedValue
        objSelectedBankToken.BankToken_Bank_Desc = objMaster.BankToken_Bank_Desc
        objSelectedBankToken.BankToken_BankLocation_Code = objMaster.BankToken_BankLocation_Code
        objSelectedBankToken.BankToken_Company_Code = txtBankTokenCompanyCode.Value
        objSelectedBankToken.BankToken_Company_Desc = lblBankTokenCompanyDesc.Text
        objSelectedBankToken.BankToken_AccessRight_Code = lstBankAccess.SelectedValue
        'objSelectedBankToken.BankToken_AccessRight_Desc = lstBankAccess.SelectedItem.Text
        objSelectedBankToken.BankToken_AccessRight_Desc = ""
        objSelectedBankToken.BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke
        objSelectedBankToken.BankToken_Status_Desc = objMasterStatusRevoke.Description
        objSelectedBankToken.BankToken_AccessRight_Code_Original = txtBankAccessOriginal.Value
        objSelectedBankToken.BankToken_AccessRight_Desc_Original = txtBankAccessOriginalDesc.Value
        objSelectedBankToken.BankToken_Remark = txtBankTokenRemark.Text
        objSelectedBankToken.BankToken_NewToken = strIsNewToken
        objSelectedBankToken.BankToken_SysNo = txtBankTokenSysNo.Value
        objSelectedBankToken.Action = "INSERT"
        lstBankTokenRequestItem.Add(objSelectedBankToken)
      End If
    Next
    EnabledAddNewBankToken(False, pnlEditBankToken)
    ViewState("SelectedBankToken") = lstBankTokenRequestItem

    gvwBankToken.DataSource = lstBankTokenRequestItem

    gvwBankToken.DataBind()

  End Sub


  Public Sub SetEditBankToken(ByVal sender As Object)
    Dim gvrSelected As GridViewRow = CType(sender.parent.parent, GridViewRow)
    Dim txtSelectedBankTokenBank As HiddenField = CType(gvrSelected.FindControl("txtSelectedBankTokenBank"), HiddenField)
    Dim txtSelectedBankTokenGroup As HiddenField = CType(gvrSelected.FindControl("txtSelectedBankTokenGroup"), HiddenField)

    Dim lblSelectedBankTokenBank As Label = CType(gvrSelected.FindControl("lblSelectedBankTokenBank"), Label)
    Dim lblSelectedBankTokenLocation As Label = CType(gvrSelected.FindControl("lblSelectedBankTokenLocation"), Label)
    Dim lblSelectedBankTokenCompanyGroup As Label = CType(gvrSelected.FindControl("lblSelectedBankTokenCompanyGroup"), Label)
    Dim txtSelectedBankTokenSysNo As HiddenField = CType(gvrSelected.FindControl("txtSelectedBankTokenSysNo"), HiddenField)
    Dim txtSelectedBankTokenNewToken As HiddenField = CType(gvrSelected.FindControl("txtSelectedBankTokenNewToken"), HiddenField)
    Dim lblSelectedBankTokenAccessOriginal As Label = CType(gvrSelected.FindControl("lblSelectedBankTokenAccessOriginal"), Label)

    Dim lstBankTokenRequestItem As List(Of RequestItem) = ViewState("SelectedBankToken")
    Dim lstBankTokenRequestItemEdit As List(Of RequestItem) = New List(Of RequestItem)
    txtBankTokenNewToken.Value = txtSelectedBankTokenNewToken.Value
    txtBankTokenSysNo.Value = ""
    Dim i As Integer
    For i = 0 To lstBankTokenRequestItem.Count - 1
      If lstBankTokenRequestItem(i).BankToken_Bank_Code = txtSelectedBankTokenBank.Value And lstBankTokenRequestItem(i).BankToken_CompanyGroup_Code = txtSelectedBankTokenGroup.Value Then
        lstBankTokenRequestItemEdit.Add(lstBankTokenRequestItem(i))
      End If
    Next

    If lstBank.Items.FindByValue(lstBankTokenRequestItemEdit(0).BankToken_Bank_Code) IsNot Nothing Then
      lstCompanyGroup.SelectedIndex = -1
      lstBank.SelectedValue = lstBankTokenRequestItemEdit(0).BankToken_Bank_Code
      lstBank_SelectedIndexChanged(lstBank, Nothing)
      If lstCompanyGroup.Items.FindByValue(lstBankTokenRequestItemEdit(0).BankToken_CompanyGroup_Code) IsNot Nothing Then

        lstCompanyGroup.SelectedValue = lstBankTokenRequestItemEdit(0).BankToken_CompanyGroup_Code
        lstCompanyGroup_SelectedIndexChanged(lstCompanyGroup, Nothing)
        For Each rows As GridViewRow In gvwBankTokenCompanyList.Rows
          Dim chkAssigned As CheckBox = CType(rows.FindControl("chkAssigned"), CheckBox)
          Dim chkAssignedOriginal As CheckBox = CType(rows.FindControl("chkAssignedOriginal"), CheckBox)
          Dim txtBankTokenCompanyCode As HiddenField = CType(rows.FindControl("txtBankTokenCompanyCode"), HiddenField)
          Dim lblBankTokenCompanyDesc As Label = CType(rows.FindControl("lblBankTokenCompanyDesc"), Label)
          Dim lstBankAccess As DropDownList = CType(rows.FindControl("lstBankAccess"), DropDownList)
          Dim txtBankAccessOriginal As HiddenField = CType(rows.FindControl("txtBankAccessOriginal"), HiddenField)
          Dim txtBankAccessOriginalDesc As HiddenField = CType(rows.FindControl("txtBankAccessOriginalDesc"), HiddenField)
          Dim txtBankTokenRemark As TextBox = CType(rows.FindControl("txtBankTokenRemark"), TextBox)
          Dim txtBankTokenRemarkOriginal As HiddenField = CType(rows.FindControl("txtBankTokenRemarkOriginal"), HiddenField)
          Dim txtBankTokenStatusCode As HiddenField = CType(rows.FindControl("txtBankTokenStatusCode"), HiddenField)
          'Dim txtBankTokenSysNo As HiddenField = CType(rows.FindControl("txtBankTokenSysNo"), HiddenField)
          For i = 0 To lstBankTokenRequestItemEdit.Count - 1
            If lstBankTokenRequestItemEdit(i).BankToken_Company_Code = txtBankTokenCompanyCode.Value Then
              If lstBankAccess.Items.FindByValue(lstBankTokenRequestItemEdit(i).BankToken_AccessRight_Code) IsNot Nothing Then
                lstBankAccess.SelectedValue = lstBankTokenRequestItemEdit(i).BankToken_AccessRight_Code
              End If
              txtBankAccessOriginal.Value = lstBankTokenRequestItemEdit(i).BankToken_AccessRight_Code_Original
              If lstBankTokenRequestItemEdit(i).BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke Then
                chkAssigned.Checked = False
                chkAssignedOriginal.Checked = True
              Else
                chkAssigned.Checked = True
                If lstBankTokenRequestItemEdit(i).BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusUpdate Then
                  chkAssignedOriginal.Checked = True
                ElseIf lstBankTokenRequestItemEdit(i).BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusNoChange Then
                  chkAssignedOriginal.Checked = chkAssigned.Checked
                End If
              End If
              txtBankTokenStatusCode.Value = lstBankTokenRequestItemEdit(i).BankToken_Status_Code
              txtBankTokenRemark.Text = lstBankTokenRequestItemEdit(i).BankToken_Remark
              txtBankTokenRemarkOriginal.Value = lstBankTokenRequestItemEdit(i).BankToken_Remark_Original
              txtBankAccessOriginalDesc.Value = lstBankTokenRequestItemEdit(i).BankToken_AccessRight_Desc_Original
              If txtSelectedBankTokenSysNo.Value <> "" Then txtBankTokenSysNo.Value = txtSelectedBankTokenSysNo.Value
              Exit For
            End If
          Next
        Next
      End If

    End If
  End Sub

  Public Sub SetEditable(ByVal rBlnEditMode As Boolean)
    gvwBankToken.Enabled = True
    CheckRestriction_BrowseMode_EditMode_Screen()
  End Sub


  Protected Sub EnabledAddNewBankToken(rBlnEnabled As Boolean, rPnlEditBankToken As Panel)
    Dim lstBank As DropDownList = CType(rPnlEditBankToken.FindControl("lstBank"), DropDownList)
    Dim lstCompanyGroup As DropDownList = CType(rPnlEditBankToken.FindControl("lstCompanyGroup"), DropDownList)
    pnlEditBankToken.Visible = rBlnEnabled
    lstBank.SelectedIndex = 0

    lstBank_SelectedIndexChanged(lstBank, Nothing)
    lstCompanyGroup_SelectedIndexChanged(lstCompanyGroup, Nothing)

  End Sub

  Public Sub SaveBankToken(ByVal rStrRequestSysNo As String, ByRef rStrApprovalStatus As String)
    Dim objMessage As MessageObject = New MessageObject
    Dim intCountPhysical As Integer = 0
    Dim intCountNonPhysical As Integer = 0
    Dim i As Integer = 0
    Dim objRequestItemDetail As RequestItem
    Dim strItemCode As String = ""
    Dim lstBankTokenRequestItem As List(Of RequestItem) = ViewState("SelectedBankToken")
    If lstBankTokenRequestItem.Count = 0 Then Exit Sub


    If lstBankTokenRequestItem(0).BankToken_NewToken = GeneralManager.GetYesCode Then
      intCountPhysical = 1
      strItemCode = GeneralManager.GetItemBankTokenPhysical
    ElseIf lstBankTokenRequestItem(0).BankToken_NewToken = GeneralManager.GetRequestItemBankTokenStatusUpdate Then
      intCountNonPhysical = 1
      strItemCode = GeneralManager.GetItemBankTokenNonPhysical
    End If
    lstBankTokenRequestItem(0).Item_Code = strItemCode
    For i = 1 To lstBankTokenRequestItem.Count - 1

      If lstBankTokenRequestItem(i).BankToken_Bank_Code <> lstBankTokenRequestItem(i - 1).BankToken_Bank_Code Or lstBankTokenRequestItem(i).BankToken_CompanyGroup_Code <> lstBankTokenRequestItem(i - 1).BankToken_CompanyGroup_Code Then
        strItemCode = ""
        If lstBankTokenRequestItem(i).BankToken_NewToken = GeneralManager.GetYesCode Then
          intCountPhysical = intCountPhysical + 1
          strItemCode = GeneralManager.GetItemBankTokenPhysical
        ElseIf lstBankTokenRequestItem(i).BankToken_NewToken = GeneralManager.GetRequestItemBankTokenStatusUpdate Then
          intCountNonPhysical = intCountNonPhysical + 1
          strItemCode = GeneralManager.GetItemBankTokenNonPhysical
        End If
      End If
      lstBankTokenRequestItem(i).Item_Code = strItemCode
    Next

    For Each objRequestItemBankToken As RequestItem In lstBankTokenRequestItem
      objRequestItemBankToken.Request_SysNo = rStrRequestSysNo
      objRequestItemBankToken.Action = "INSERT"
      objMessage = RequestItemManager.InsertUpdateRequestItemBankToken(objRequestItemBankToken)
    Next

    If intCountPhysical > 0 Then
      objRequestItemDetail = New RequestItem
      objRequestItemDetail.Action = "INSERT"
      objRequestItemDetail.Request_SysNo = rStrRequestSysNo
      objRequestItemDetail.Item_Code = GeneralManager.GetItemBankTokenPhysical

      objRequestItemDetail.Quantity = intCountPhysical

      objRequestItemDetail.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
      objRequestItemDetail.RequestItemDetail_Status = GeneralManager.GetRequestItemStatusActive
      objRequestItemDetail.Remark = ""

      RequestItemManager.InsertUpdateRequestItemDetail(objRequestItemDetail)
      If rStrApprovalStatus = "" Then
        rStrApprovalStatus = CheckApprovalRequired(GeneralManager.GetItemBankTokenPhysical)
      End If
      CreateApprovalRequest(objRequestItemDetail.Item_Code, rStrRequestSysNo)
    End If
    If intCountNonPhysical > 0 Then
      objRequestItemDetail = New RequestItem
      objRequestItemDetail.Action = "INSERT"
      objRequestItemDetail.Request_SysNo = rStrRequestSysNo
      objRequestItemDetail.Item_Code = GeneralManager.GetItemBankTokenNonPhysical

      objRequestItemDetail.Quantity = intCountNonPhysical

      objRequestItemDetail.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
      objRequestItemDetail.RequestItemDetail_Status = GeneralManager.GetRequestItemStatusActive
      objRequestItemDetail.Remark = ""

      RequestItemManager.InsertUpdateRequestItemDetail(objRequestItemDetail)
      If rStrApprovalStatus = "" Then
        rStrApprovalStatus = CheckApprovalRequired(GeneralManager.GetItemBankTokenNonPhysical)
      End If
      CreateApprovalRequest(objRequestItemDetail.Item_Code, rStrRequestSysNo)
    End If
  End Sub

  Protected Sub lstBank_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstBank As DropDownList = CType(sender, DropDownList)
    If lstBank.Items.Count > 0 Then
      If (lstBank.Items(0).Value <> "") Then
        lstBank.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, "xxx"))
      Else
        lstBank.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    Else
      lstBank.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, "xxx"))
    End If


  End Sub

  Protected Sub lstBank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstBank As DropDownList = CType(sender, DropDownList)
    Dim lstCompanyGroup As DropDownList = CType(sender.parent.FindControl("lstCompanyGroup"), DropDownList)
    'Dim lstRequestSelectName As DropDownList = CType(sender.parent.FindControl("lstRequestSelectName"), DropDownList)
    Dim objMessage As MessageObject = New MessageObject
    Dim lstGroupResult As List(Of RequestItem) = New List(Of RequestItem)


    Dim dtsItemCustomDropDown As DataSet = MasterManager.GetMasterListByParameter("MASTERBANKTOKENENTITYGROUP", "BANK_CODE", lstBank.SelectedValue)

    lstCompanyGroup.DataSource = dtsItemCustomDropDown
    lstCompanyGroup.DataTextField = "Description"
    lstCompanyGroup.DataValueField = "Code"
    lstCompanyGroup.DataBind()
    lstCompanyGroup.SelectedIndex = 0





    gvwBankTokenCompanyList.DataSource = Nothing
    gvwBankTokenCompanyList.DataBind()
  End Sub

  Protected Sub lstCompanyGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstCompanyGroup As DropDownList = CType(sender, DropDownList)
    If lstCompanyGroup.Items.Count > 0 Then
      If (lstCompanyGroup.Items(0).Value <> "") Then
        lstCompanyGroup.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
      Else
        lstCompanyGroup.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    Else
      lstCompanyGroup.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    End If

  End Sub

  Protected Sub lstCompanyGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstCompanyGroup As DropDownList = CType(sender, DropDownList)
    Dim lstBank As DropDownList = CType(sender.parent.FindControl("lstBank"), DropDownList)
    Dim gvwBankTokenCompanyList As GridView = CType(sender.parent.FindControl("gvwBankTokenCompanyList"), GridView)
    ' Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)

    Dim dtsBankTokenCompanyList As DataSet = RequestItemManager.GetBankTokenCompanyList(txtRequestSysNo.Value, lstBank.SelectedValue, lstCompanyGroup.SelectedValue)
    gvwBankTokenCompanyList.DataSource = dtsBankTokenCompanyList
    gvwBankTokenCompanyList.DataBind()

    For i = 0 To gvwBankTokenCompanyList.Rows.Count - 1
      Dim lstBankAccess As DropDownList = CType(gvwBankTokenCompanyList.Rows(i).FindControl("lstBankAccess"), DropDownList)
      Dim txtBankAccessOriginal As HiddenField = CType(gvwBankTokenCompanyList.Rows(i).FindControl("txtBankAccessOriginal"), HiddenField)
      If lstBankAccess.Items.FindByValue(txtBankAccessOriginal.Value) IsNot Nothing Then
        lstBankAccess.SelectedValue = txtBankAccessOriginal.Value
      End If
    Next
    If e IsNot Nothing Then
      For i = 0 To gvwBankToken.Rows.Count - 1
        Dim txtSelectedBankTokenBank As HiddenField = CType(gvwBankToken.Rows(i).FindControl("txtSelectedBankTokenBank"), HiddenField)
        Dim txtSelectedBankTokenGroup As HiddenField = CType(gvwBankToken.Rows(i).FindControl("txtSelectedBankTokenGroup"), HiddenField)
        Dim btnEditBankToken As ImageButton = CType(gvwBankToken.Rows(i).FindControl("btnEditBankToken"), ImageButton)


        If txtSelectedBankTokenBank.Value = lstBank.SelectedValue And txtSelectedBankTokenGroup.Value = lstCompanyGroup.SelectedValue Then
          SetEditBankToken(btnEditBankToken)
          mpeErrorExistingToken.Show()
        End If
      Next
    End If


  End Sub

  Protected Sub lstBankTokenAccessRight_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstBankTokenAccessRight As DropDownList = CType(sender, DropDownList)
    If lstBankTokenAccessRight.Items.Count > 0 Then
      If (lstBankTokenAccessRight.Items(0).Value <> "") Then
        lstBankTokenAccessRight.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
      Else
        lstBankTokenAccessRight.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    Else
      lstBankTokenAccessRight.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    End If

  End Sub

  Protected Sub lstBankTokenAccessRight_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkAssigned As CheckBox = CType(sender.parent.FindControl("chkAssigned"), CheckBox)
    Dim lstBankTokenAccessRight As DropDownList = CType(sender, DropDownList)
    If lstBankTokenAccessRight.SelectedValue IsNot Nothing Then
      If lstBankTokenAccessRight.SelectedValue <> "" Then
        chkAssigned.Checked = True
      Else
        chkAssigned.Checked = False
      End If
    End If

  End Sub

  Protected Sub gvwBankToken_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwBankToken.DataBound
    Dim i As Integer
    Dim txtSelectedBankTokenStatus As HiddenField
    Dim lblSelectedBankTokenBank As Label
    Dim lblSelectedBankTokenLocation As Label
    Dim lblSelectedBankTokenCompanyGroup As Label
    If gvwBankToken.Rows.Count > 0 Then
      txtSelectedBankTokenStatus = CType(gvwBankToken.Rows(0).FindControl("txtSelectedBankTokenStatus"), HiddenField)
      lblSelectedBankTokenBank = CType(gvwBankToken.Rows(0).FindControl("lblSelectedBankTokenBank"), Label)
      lblSelectedBankTokenLocation = CType(gvwBankToken.Rows(0).FindControl("lblSelectedBankTokenLocation"), Label)
      lblSelectedBankTokenCompanyGroup = CType(gvwBankToken.Rows(0).FindControl("lblSelectedBankTokenCompanyGroup"), Label)
      If txtSelectedBankTokenStatus.Value = "1" Then

        lblSelectedBankTokenBank.CssClass = "cssLabelError"
        lblSelectedBankTokenLocation.CssClass = "cssLabelError"
        lblSelectedBankTokenCompanyGroup.CssClass = "cssLabelError"

      End If

    End If


    For i = 1 To gvwBankToken.Rows.Count - 1
      Dim txtSelectedBankTokenBank As HiddenField = CType(gvwBankToken.Rows(i).FindControl("txtSelectedBankTokenBank"), HiddenField)
      Dim txtSelectedBankTokenGroup As HiddenField = CType(gvwBankToken.Rows(i).FindControl("txtSelectedBankTokenGroup"), HiddenField)
      lblSelectedBankTokenBank = CType(gvwBankToken.Rows(i).FindControl("lblSelectedBankTokenBank"), Label)
      lblSelectedBankTokenLocation = CType(gvwBankToken.Rows(i).FindControl("lblSelectedBankTokenLocation"), Label)
      lblSelectedBankTokenCompanyGroup = CType(gvwBankToken.Rows(i).FindControl("lblSelectedBankTokenCompanyGroup"), Label)

      Dim txtSelectedBankTokenBankAbove As HiddenField = CType(gvwBankToken.Rows(i - 1).FindControl("txtSelectedBankTokenBank"), HiddenField)
      Dim txtSelectedBankTokenGroupAbove As HiddenField = CType(gvwBankToken.Rows(i - 1).FindControl("txtSelectedBankTokenGroup"), HiddenField)
      Dim btnEditBankToken As ImageButton = CType(gvwBankToken.Rows(i).FindControl("btnEditBankToken"), ImageButton)
      txtSelectedBankTokenStatus = CType(gvwBankToken.Rows(0).FindControl("txtSelectedBankTokenStatus"), HiddenField)
      If txtSelectedBankTokenBank.Value = txtSelectedBankTokenBankAbove.Value And txtSelectedBankTokenGroup.Value = txtSelectedBankTokenGroupAbove.Value Then
        lblSelectedBankTokenBank.Visible = False
        lblSelectedBankTokenCompanyGroup.Visible = False
        lblSelectedBankTokenLocation.Visible = False
        btnEditBankToken.Visible = False
      End If
      If txtSelectedBankTokenStatus.Value = "1" Then
        lblSelectedBankTokenBank.CssClass = "cssLabelError"
        lblSelectedBankTokenLocation.CssClass = "cssLabelError"
        lblSelectedBankTokenCompanyGroup.CssClass = "cssLabelError"
      End If
    Next
  End Sub

  Protected Sub gvwBankToken_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
    gvwBankToken.PageIndex = e.NewPageIndex
    gvwBankToken.DataSource = LstBankTokenRequestItem()
    gvwBankToken.DataBind()
  End Sub

  Protected Overrides Sub OnPreRender(e As EventArgs)
    MyBase.OnPreRender(e)

    gvwBankToken.Enabled = True
    For Each objRow As GridViewRow In gvwBankToken.Rows
      Dim btnEditBankToken As ImageButton = CType(objRow.FindControl("btnEditBankToken"), ImageButton)
      btnEditBankToken.Visible = Not Hide_Button
      btnEditBankToken.Enabled = Lock_Mode
    Next

    btnAddNewBankToken.Visible = Not Hide_Button
    btnAddNewBankToken.Enabled = Lock_Mode
    btnAddNewBankToken.CssClass = IIf(Lock_Mode, "cssButton", "cssButtonDisabled")
  End Sub

  Public Function CheckApprovalRequired(ByVal rStrItemCode As String) As String
    CheckApprovalRequired = ""
    Dim objItem As Item = New Item
    Dim objMessage As MessageObject = New MessageObject
    objItem = ItemManager.GetItem(rStrItemCode, objMessage)
    If objItem IsNot Nothing Then
      CheckApprovalRequired = objItem.ItemApprovalMgt_Code
    End If
  End Function

  Public Sub CreateApprovalRequest(ByVal rStrItemCode As String, ByVal rStrRequestSysNo As String)
    ', ByVal rStrApprovalStatus As String, 

    Dim objItem As Item = New Item
    Dim objApproval As Approval = New Approval
    Dim objMessage As MessageObject = New MessageObject


    objItem = New Item
    objItem = ItemManager.GetItem(rStrItemCode, objMessage)

    objApproval = New Approval
    objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
    objApproval.User_ID = txtEmpID.Value
    objApproval.User_Name = txtEmpName.Value
    objApproval.System_Code = objItem.Code
    objApproval.Request_Type = GeneralManager.GetRequestNew

    objApproval.Request_ID = rStrRequestSysNo

    ' If objItem.ItemApprovalMgt_Code <> "" Then
    objApproval.Status = GeneralManager.GetApprovalStatusReview
    'Else
    'objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate
    'End If

    'objMessage = ApprovalManager.InsertApproval(objApproval)
    objMessage = ApprovalManager.InsertApprovalItem(objApproval)

  End Sub


#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    ' Call UserManager.GetIsRestrictedAccess("EEMA001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewBankTokenButton()

    'If (UserManager.GetIsRestrictedAccess("EEMA004", True)) Then
    'btnAddNewBankToken.Enabled = False
    'btnAddNewBankToken.CssClass = "cssButtonDisabled"
    'End If

    'Dim lstRequestItems As List(Of RequestItem)
    'Dim ObjRequestItem As RequestItem = New RequestItem 
    'Dim ObjRequestItemDetail As RequestItem = New RequestItem
    'Dim ObjMessage As MessageObject = Nothing
    'Dim blnIsEnabled As Boolean = True

    'lstRequestItems = RequestItemManager.GetRequestItems(txtEmpID.Value, "", "", "", "", "", "", "", "", "", "", "", False, "", ObjMessage)
    'If lstRequestItems.Count = 0 Then Exit Sub
    'For Each ObjRequestItem In lstRequestItems
    '  If ObjRequestItem.CorpSec_Status_Code <> GeneralManager.GetRequestItemStatusFulfilled And ObjRequestItem.Status <> GeneralManager.GetStatusInactive Then
    '    ObjRequestItemDetail = RequestItemManager.GetRequestItemDetail(ObjRequestItem.Request_SysNo, GeneralManager.GetItemBankTokenPhysical, ObjMessage)
    '    If ObjRequestItemDetail IsNot Nothing Then
    '      If ObjRequestItemDetail.RequestItemDetail_Status <> GeneralManager.GetRequestItemDetailStatusFulfilled Then
    '        blnIsEnabled = False
    '        Exit For
    '      End If
    '    End If
    '  End If
    'Next

    'If Not blnIsEnabled Then
    '  btnAddNewBankToken.Enabled = False
    '  btnAddNewBankToken.CssClass = "cssButtonDisabled"
    'End If
  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("EEMA003", True)) Then
    'gvwBankToken.Enabled = False

    'End If

  End Sub

#End Region


End Class
