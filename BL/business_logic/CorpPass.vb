Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class CorpPass
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "CorpPass"
  End Sub

#End Region


#Region "Public Properties (User Head)"

  Public Property OrgStruct_Desc As String = String.Empty
  Public Property OrgStruct_ID As String = String.Empty
  Public Property Agency_Desc As String = String.Empty
  Public Property Agency_ID As String = String.Empty
  Public Property App_Desc As String = String.Empty
  Public Property App_ID As String = String.Empty
  Public Property Role_Desc As String = String.Empty
  Public Property Role_ID As String = String.Empty

  Public Property App_Remarks As String = String.Empty

  Public Property Role_Remarks As String = String.Empty

  Public Property System_Type As String = String.Empty
  Public Property System_Address As String = String.Empty
  Public Property System_GroupCode As String = String.Empty
  Public Property System_Icon As String = String.Empty

#End Region

#Region "Internal Classes"

  <Serializable> Class UserDetail
    Public Property OrgStruct_Desc As String = String.Empty
    Public Property OrgStruct_ID As String = String.Empty
    Public Property Agency_Desc As String = String.Empty
    Public Property Agency_ID As String = String.Empty
    Public Property App_Desc As String = String.Empty
    Public Property App_ID As String = String.Empty
    Public Property Role_Desc As String = String.Empty
    Public Property Role_ID As String = String.Empty

    Public Property App_Remarks As String = String.Empty

    Public Property Role_Remarks As String = String.Empty

  End Class

#End Region

#Region "Public Properties (Linked tables)"

  Public Property UserDetailList As New List(Of UserDetail)

#End Region

End Class


