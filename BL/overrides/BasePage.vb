Imports System.Threading
Imports System.Globalization
Imports System.Collections.Specialized

Public Class BasePage
  Inherits System.Web.UI.Page

#Region "ViewState Variables"

  Protected Property OldData As NameValueCollection
    Get
      Return IIf(ViewState("FormOldData") Is Nothing, New NameValueCollection, ViewState("FormOldData"))
    End Get
    Set(value As NameValueCollection)
      ViewState("FormOldData") = value
    End Set
  End Property

#End Region

  Protected Overrides Sub InitializeCulture()
    GeneralManager.SetCulture()
  End Sub

  Protected Sub BasePage_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

  End Sub

End Class