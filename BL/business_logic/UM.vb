Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class UM
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "UM"
  End Sub

#End Region


#Region "Public Properties (User Head)"

  Public Property ExtNumber As String = String.Empty
  Public Property UserPosition As String = String.Empty
  Public Property HeadID As String = String.Empty
  Public Property LegacyID As String = String.Empty
  Public Property PasswordNeverExpired As String = GeneralManager.GetNoCode()
  Public Property RequireChangeOnFirstLogin As String = GeneralManager.GetYesCode()

#End Region

#Region "Internal Classes"

  <Serializable> Class UserAccess
    Public Property Sub_Div_ID As String = String.Empty
    Public Property Com_Loc_Div_Id As String = String.Empty
    Public Property AccessCode As String = String.Empty
    Public Property AccessDesc As String = String.Empty
    Public Property SubDivDesc As String = String.Empty
    Public Property SubDivCode As String
      Get
        If String.IsNullOrEmpty(Sub_Div_ID) Then Return ""
        Return Sub_Div_ID & "/" & Com_Loc_Div_Id
      End Get
      Set(value As String)
        Dim arr() As String = {"", ""}
        If Not String.IsNullOrEmpty(value) AndAlso value.Contains("/") Then
          arr = value.Split("/")
        End If
        Sub_Div_ID = arr(0)
        Com_Loc_Div_Id = arr(1)
      End Set
    End Property
  End Class

#End Region

#Region "Public Properties (Linked tables)"

  Public Property UserAccessList As New List(Of UserAccess)

#End Region

End Class


