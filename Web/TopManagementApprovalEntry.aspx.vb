Public Class TopManagementApprovalEntry
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            ExecutePageLoad()
        End If

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim objDetailList As New List(Of MgmtApproval)
        objDetailList = ApprovalDB.GetMgmtApproval(GeneralManager.GetConnectionString)
        objDetailList.Add(New MgmtApproval) 'insert empty row

        ViewState("detail") = objDetailList
        Call RefreshDetail()

    End Sub



#Region "Detail Grid"
    Protected Sub RefreshDetail(Optional ByVal rEditIndex As Integer = -1)

        If rEditIndex = -2 Then rEditIndex = ViewState("detail").Count - 1
        gvwDetail.EditIndex = rEditIndex
        gvwDetail.DataSource = ViewState("detail")
        gvwDetail.DataBind()


    End Sub

    Protected Sub btnDetailAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail(-2)
    End Sub

    Protected Sub btnDetailEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail(Val(CType(sender, Button).CommandArgument))
    End Sub

    Protected Sub btnDetailDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim intRowIndex = Val(CType(sender, Button).CommandArgument)
        Dim rObjRow As GridViewRow = gvwDetail.Rows(intRowIndex)
        Dim lblItemApprovalMgt_Code As TextBox = CType(rObjRow.FindControl("lblItemApprovalMgt_Code"), TextBox)
        Dim lblItemApprovalMgt_Type As TextBox = CType(rObjRow.FindControl("lblItemApprovalMgt_Type"), TextBox)

        Dim ds As DataSet = ApprovalDB.GetItem_byMgmtCode(lblItemApprovalMgt_Code.Text, lblItemApprovalMgt_Type.Text)
        If (ds.Tables(0).Rows.Count = 1) Then
            ShowPopupMessage("Selected Management Approval Code has been assigned for item and cannot be removed", "W")
        Else
            Dim objList As List(Of MgmtApproval) = ViewState("detail")
            objList.RemoveAt(intRowIndex)
        End If



        Call RefreshDetail()
    End Sub

    Protected Sub SaveDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)

        Dim txtDescription As TextBox = CType(rObjRow.FindControl("txtDescription"), TextBox)
        Dim txtItemApprovalMgt_Code As TextBox = CType(rObjRow.FindControl("txtItemApprovalMgt_Code"), TextBox)
        Dim txtUser_ID As TextBox = CType(rObjRow.FindControl("txtUser_ID"), TextBox)
        Dim ddType As DropDownList = CType(rObjRow.FindControl("ddType"), DropDownList)

        Dim record As New MgmtApproval

        record.Description = txtDescription.Text
        record.ItemApprovalMgt_Code = txtItemApprovalMgt_Code.Text
        record.User_ID = txtUser_ID.Text
        record.Type = ddType.Text

        Dim validate = SaveDetail_Validate(record)
        If (String.IsNullOrEmpty(validate)) Then
            Dim objList As List(Of MgmtApproval) = ViewState("detail")
            Dim objDetail As MgmtApproval = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

            objDetail.Description = record.Description
            objDetail.ItemApprovalMgt_Code = record.ItemApprovalMgt_Code
            objDetail.User_ID = record.User_ID
            objDetail.Type = record.Type

            If rBlnAddNew Then
                objList.Add(New MgmtApproval())
            End If

            Call RefreshDetail()
        Else
            ShowPopupMessage(validate, "W")
        End If



    End Sub

    Private Function SaveDetail_Validate(ByVal objDetail As MgmtApproval) As String
        Dim rtn = ""

        If String.IsNullOrEmpty(objDetail.ItemApprovalMgt_Code) Then
            rtn = "Please insert Management Approval Code"
        ElseIf String.IsNullOrEmpty(objDetail.Description) Then
            rtn = "Please insert Management Approval Code Description"
        ElseIf String.IsNullOrEmpty(objDetail.User_ID) Then
            rtn = "Please insert Employee ID"
        Else
            Dim emp = EmployeeManager.GetEmployee(objDetail.User_ID, Nothing)
            If emp Is Nothing Then
                rtn = "Employee not exist"
            End If
        End If

        Return rtn
    End Function
    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Call SaveDetail(gvwDetail.Rows(gvwDetail.EditIndex), True)
    End Sub

    Protected Sub btnDetailUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Call SaveDetail(gvwDetail.Rows(gvwDetail.EditIndex), False)
    End Sub

    Protected Sub btnDetailCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail()
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim objList As List(Of MgmtApproval) = ViewState("detail")

        ApprovalDB.InsertMgmtApproval(objList, Nothing)

        ShowPopupMessage("Record updated", "I")
    End Sub


    Protected Sub gvwDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim intLastRowIndex = gvw.DataSource.Count - 1
        Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
        Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
        Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)

        e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

        If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
            e.Row.FindControl("btnAdd").Visible = blnEditLastRow
            e.Row.FindControl("btnUpdate").Visible = Not blnEditLastRow
        Else 'static row
            Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
            Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
            btnEdit.CommandArgument = e.Row.RowIndex.ToString()
            btnEdit.Visible = Not blnOnlyOneRecord
            btnDelete.CommandArgument = e.Row.RowIndex.ToString()
            btnDelete.Visible = Not blnOnlyOneRecord
        End If

    End Sub


#End Region

End Class