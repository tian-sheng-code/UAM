Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class SharePoint
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "SharePoint"
  End Sub

#End Region


#Region "Public Properties (User Head)"

  Public Property Group_Desc As String = String.Empty
  Public Property Group_ID As String = String.Empty
  Public Property AccessRight_Desc As String = String.Empty
  Public Property AccessRight_ID As String = String.Empty

#End Region

#Region "Internal Classes"

  <Serializable> Class UserDetail
    Public Property Group_Desc As String = String.Empty
    Public Property Group_ID As String = String.Empty
    Public Property AccessRight_Desc As String = String.Empty
    Public Property AccessRight_ID As String = String.Empty

  End Class

#End Region

#Region "Public Properties (Linked tables)"

  Public Property UserDetailList As New List(Of UserDetail)

#End Region

End Class


