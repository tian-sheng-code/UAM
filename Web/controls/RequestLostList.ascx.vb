Imports System.Collections.Generic

Partial Class RequestLostList
  Inherits System.Web.UI.UserControl


#Region "Control Parameters"

  Dim _emp_id As String = ""
  Dim _lstRequestLost As List(Of RequestLost)

  Public Property Emp_ID() As String
    Get
      Return _emp_id
    End Get
    Set(ByVal value As String)
      _emp_id = value
      txtEmployeeID.Value = _emp_id 
      gvwData.DataBind()
    End Set

  End Property

  Public ReadOnly Property Count() As String
    Get
      Return gvwData.Rows.Count
    End Get 
  End Property

  Public ReadOnly Property getRequestLostList() As List(Of RequestLost)
    Get
      If _lstRequestLost Is Nothing Then
        Dim objMessage As MessageObject = New MessageObject()
        _lstRequestLost = RequestLostManager.GetRequestLostList(txtEmployeeID.Value, "", "", "", "", "", "", "", "", GeneralManager.GetRequestLostStatusPending, objMessage, "")
      End If
      Return _lstRequestLost
    End Get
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
      gvwData.Columns(0).HeaderText = Resources.Caption.Item
      gvwData.Columns(1).HeaderText = Resources.Caption.Details
      gvwData.Columns(2).HeaderText = Resources.Caption.Status
      gvwData.Columns(3).HeaderText = Resources.Caption.ReplacementRequired
      gvwData.Columns(4).HeaderText = Resources.Caption.StatusDate
      gvwData.Columns(5).HeaderText = Resources.Caption.Remarks
      gvwData.EmptyDataText = Resources.Message.GridNoRecord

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

    'Call CheckRestriction_BrowseMode_Screen() 
    'Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
 
    End If

  End Sub

#End Region

#Region "Button Action"


  

#End Region

#Region "Sub / Function"

  Public Function GetDetail() As List(Of RequestLost)
    Dim objDetail As RequestLost
    Dim lstDetails As List(Of RequestLost) = New List(Of RequestLost)
    Dim objMessage As MessageObject = Nothing
    Dim intMax As Integer = 200

    For intRow As Integer = 0 To gvwData.Rows.Count - 1
      Dim txtItemCode As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtItemCode"), HiddenField)
      Dim lblItemDesc As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblItemDesc"), Label)
      'Dim lblDetails As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblDetails"), Label)
      Dim hdnDetails As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("hdnDetails"), HiddenField)
      Dim txtStatusDate As TextBox = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtStatusDate"), TextBox)
      Dim lstItemStatus As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstItemStatus"), DropDownList)
      Dim lstRepalcementRequired As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstRepalcementRequired"), DropDownList)
      Dim txtRemarks As TextBox = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtRemarks"), TextBox)
      Dim txtRequest_SysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtRequest_SysNo"), HiddenField)
      Dim txtHandover_SysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtHandover_SysNo"), HiddenField)
      Dim txtSequence As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtSequence"), HiddenField)
      Dim objEmployee As Employee = New Employee()

      If lstItemStatus.SelectedValue <> "" Then
        objDetail = New RequestLost()
        objDetail.Action = "INSERT"
        objDetail.Company_Code = GeneralManager.GetCurrentCompanyCode
        objDetail.Request_SysNo = txtRequest_SysNo.Value
        objDetail.Handover_SysNo = txtHandover_SysNo.Value
        objDetail.Sequence = txtSequence.Value
        objDetail.Item_Code = txtItemCode.Value
        objDetail.Item_Desc = lblItemDesc.Text
        'objDetail.Item_Detail = lblDetails.Text
        objDetail.Item_Detail = hdnDetails.Value
        objDetail.ItemStatus_Code = lstItemStatus.SelectedValue
        objDetail.ItemStatus_Desc = lstItemStatus.Items(lstItemStatus.SelectedIndex).Text
        objDetail.Replacement_Required = lstRepalcementRequired.SelectedValue
        objDetail.Replacement_Required_Desc = lstRepalcementRequired.Items(lstRepalcementRequired.SelectedIndex).Text
        objDetail.ItemStatus_Date = txtStatusDate.Text
        objDetail.ItemStatus_Remarks = txtRemarks.Text
        If Len(objDetail.ItemStatus_Remarks) > intMax Then objDetail.ItemStatus_Remarks = objDetail.ItemStatus_Remarks.Substring(0, intMax)


        objDetail.Status = "P"
        objDetail.Emp_ID = txtEmployeeID.Value
        objEmployee = EmployeeManager.GetEmployee(objDetail.Emp_ID, objMessage)
        objDetail.Emp_Name = objEmployee.Employee_Name

        lstDetails.Add(objDetail)
      End If
    Next
    Return lstDetails
  End Function

  Public Sub SaveDetail() 
    Dim objDetail As RequestLost
    Dim objMessage As MessageObject = Nothing
    Dim intMax As Integer = 200

    For intRow As Integer = 0 To gvwData.Rows.Count - 1
      Dim txtItemCode As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtItemCode"), HiddenField)
      Dim lblItemDesc As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblItemDesc"), Label)
      'Dim lblDetails As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblDetails"), Label)
      Dim hdnDetails As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("hdnDetails"), HiddenField)
      Dim txtStatusDate As TextBox = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtStatusDate"), TextBox)
      Dim lstItemStatus As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstItemStatus"), DropDownList)
      Dim lstRepalcementRequired As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstRepalcementRequired"), DropDownList)
      Dim txtRemarks As TextBox = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtRemarks"), TextBox)
      Dim txtRequest_SysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtRequest_SysNo"), HiddenField)
      Dim txtHandover_SysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtHandover_SysNo"), HiddenField)
      Dim txtSequence As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtSequence"), HiddenField)
      Dim txtItemSysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtItemSysNo"), HiddenField)
      Dim objEmployee As Employee = New Employee()

      If lstItemStatus.SelectedValue <> "" Then
        objDetail = New RequestLost()
        objDetail.Action = "INSERT"
        objDetail.Company_Code = GeneralManager.GetCurrentCompanyCode
        objDetail.Request_SysNo = txtRequest_SysNo.Value
        objDetail.Handover_SysNo = txtHandover_SysNo.Value
        objDetail.Sequence = txtSequence.Value
        objDetail.Item_Code = txtItemCode.Value
        objDetail.Item_Desc = lblItemDesc.Text
        objDetail.Item_SysNo = txtItemSysNo.Value
        'objDetail.Item_Detail = lblDetails.Text
        objDetail.Item_Detail = hdnDetails.Value
        objDetail.ItemStatus_Code = lstItemStatus.SelectedValue
        objDetail.ItemStatus_Desc = lstItemStatus.Items(lstItemStatus.SelectedIndex).Text
        objDetail.Replacement_Required = lstRepalcementRequired.SelectedValue
        objDetail.Replacement_Required_Desc = lstRepalcementRequired.Items(lstRepalcementRequired.SelectedIndex).Text
        objDetail.ItemStatus_Date = txtStatusDate.Text
        objDetail.Status = GeneralManager.GetRequestLostStatusPending
        objDetail.Emp_ID = txtEmployeeID.Value
        objEmployee = EmployeeManager.GetEmployee(objDetail.Emp_ID, objMessage)
        objDetail.Emp_Name = objEmployee.Employee_Name
        objDetail.ItemStatus_Remarks = txtRemarks.Text
        If Len(objDetail.ItemStatus_Remarks) > intMax Then objDetail.ItemStatus_Remarks = objDetail.ItemStatus_Remarks.Substring(0, intMax)

        objMessage = RequestLostManager.InsertUpdateRequestLost(objDetail)

        If (objMessage.MsgCode = "") Then '--- Check For Error 
          objMessage = RequestLostManager.SendEmailSubmitRequestLost(objDetail)
        End If
      End If
    Next
 
  End Sub

  Public Function ValidateDetail() As String
    For intRow As Integer = 0 To gvwData.Rows.Count - 1
      Dim txtItemCode As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtItemCode"), HiddenField)
      Dim lblItemDesc As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblItemDesc"), Label)
      Dim lblDetails As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblDetails"), Label)
      Dim txtStatusDate As TextBox = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtStatusDate"), TextBox)
      Dim lstItemStatus As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstItemStatus"), DropDownList)
      Dim lstRepalcementRequired As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstRepalcementRequired"), DropDownList)
      Dim txtRemarks As TextBox = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtRemarks"), TextBox)
      Dim txtRequest_SysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtRequest_SysNo"), HiddenField)
      Dim txtHandover_SysNo As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtHandover_SysNo"), HiddenField)
      Dim txtSequence As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtSequence"), HiddenField)
      Dim rfvStatusDate2 As RequiredFieldValidator = CType(gvwData.Rows(intRow).Cells(0).FindControl("rfvStatusDate2"), RequiredFieldValidator)


      If lstItemStatus.SelectedIndex <> 0 Then
        If lstRepalcementRequired.SelectedValue = "" Then
          Return Resources.Message.MessageSelectReplacementRequired
        ElseIf txtStatusDate.Text = "" Then
          Return Resources.Message.MessageSelectItemDate
        ElseIf txtRemarks.Text = "" Then
          Return Resources.Message.MessageEnterRemark
        End If
      End If
    Next

    Return ""
  End Function
#End Region

#Region "Other Events"

  Protected Sub gvwData_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwData.RowDataBound 
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim txtHandover_SysNo As HiddenField = CType(e.Row.Cells(0).FindControl("txtHandover_SysNo"), HiddenField)
      Dim txtSequence As HiddenField = CType(e.Row.Cells(0).FindControl("txtSequence"), HiddenField)
      Dim lblDetails As Label = CType(e.Row.Cells(0).FindControl("lblDetails"), Label)
      Dim hdnDetails As HiddenField = CType(e.Row.Cells(0).FindControl("hdnDetails"), HiddenField)
      For Each objRequestLost As RequestLost In getRequestLostList
        If objRequestLost.Handover_SysNo = txtHandover_SysNo.Value And objRequestLost.Sequence = txtSequence.Value Then
          e.Row.Visible = False
          Exit For
        End If
      Next 
      lblDetails.Text = GeneralManager.GetLocalizedItemInfo(lblDetails.Text, GeneralManager.GetUserCulture)
      lblDetails.Text = HttpUtility.HtmlDecode(lblDetails.Text)
    End If
     
  End Sub
   

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lst, "")
  End Sub



#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("EXUR001", False)

  End Sub

 

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("EXUR003", True)) Then
      'gvwData.Visible = False
    End If

  End Sub

#End Region


End Class
