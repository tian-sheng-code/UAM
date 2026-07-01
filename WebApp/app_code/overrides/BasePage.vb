Imports System.Threading
Imports System.Globalization

Public Class BasePage

  Inherits System.Web.UI.Page

  Protected Overrides Sub InitializeCulture()
    GeneralManager.SetCulture()
  End Sub

  Protected Sub BasePage_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

  End Sub

End Class