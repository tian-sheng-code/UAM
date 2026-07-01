Imports Microsoft.VisualBasic
Imports System.Web.UI.WebControls

Namespace CustomControl

  Public Class CustomFormView
    Inherits FormView

    'Determines whether FormView performs data binding (default true)
    Public Overloads Property RequiresDataBinding() As Boolean
      Get
        Return (MyBase.RequiresDataBinding)
      End Get
      Set(ByVal value As Boolean)
        MyBase.RequiresDataBinding = value
      End Set
    End Property

    'Protected Overrides Sub OnDataSourceViewChanged(ByVal sender As Object, ByVal e As EventArgs)
    '  If (MyBase.CurrentMode = FormViewMode.Insert) Then
    '    MyBase.RequiresDataBinding = False
    '  ElseIf MyBase.CurrentMode = FormViewMode.Edit Then
    '  Else
    '    MyBase.OnDataSourceViewChanged(sender, e)
    '  End If
    'End Sub
  End Class

End Namespace
