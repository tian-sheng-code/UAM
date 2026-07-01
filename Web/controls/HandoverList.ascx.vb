
Partial Class controls_HandoverList
    Inherits System.Web.UI.UserControl

  Protected Sub gvwHandover_RowDataBound(sender As Object, e As GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(0).Text = Resources.Caption._Date
      e.Row.Cells(1).Text = Resources.Caption.Status
      e.Row.Cells(2).Text = Resources.Caption.EmployeeID
      e.Row.Cells(3).Text = Resources.Caption.EmployeeName
    End If
  End Sub
End Class
