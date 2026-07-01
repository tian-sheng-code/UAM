Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class Locker


#Region "Constructors"

  Public Sub New()

  End Sub

#End Region


#Region "Public Properties (Locker Head)"

  Public Property Company_Code As String = String.Empty

  Public Property Emp_ID As String = String.Empty
  Public Property Emp_Name As String = String.Empty

  Public Property Locker_SysNo As String = String.Empty
  Public Property Floor As String = String.Empty
  Public Property Location As String = String.Empty
  Public Property Locker_Code As String = String.Empty


  Public Property Remark As String = String.Empty

  Public Property Status As String = String.Empty
  Public Property Status_Desc As String = String.Empty

  Public Property Created_By As String = String.Empty
  Public Property Created_By_Name As String = String.Empty
  Public Property Creation_date As String = String.Empty
  Public Property LastUpdated_By As String = String.Empty
  Public Property LastUpdated_By_Name As String = String.Empty
  Public Property LastUpdated_Date As String = String.Empty


#End Region


#Region "Public Properties (Locker Assignment)"

  Public Property Locker_Assignment_SysNo As String = String.Empty
  Public Property Locker_Assignment_Action As String = String.Empty
#End Region


#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty


#End Region

#Region "Internal Classes"

  <Serializable> Class LockerDetail
    Public Property Locker_SysNo As String = String.Empty
    Public Property Floor As String = String.Empty
    Public Property Location As String = String.Empty
    Public Property Locker_Code As String = String.Empty


    Public Property Remark As String = String.Empty

    Public Property Status As String = String.Empty
    Public Property Status_Desc As String = String.Empty


    Public Property Created_By As String = String.Empty
    Public Property Created_By_Name As String = String.Empty
    Public Property Creation_date As String = String.Empty
    Public Property LastUpdated_By As String = String.Empty
    Public Property LastUpdated_By_Name As String = String.Empty
    Public Property LastUpdated_Date As String = String.Empty

  End Class

#End Region

#Region "Public Properties (Linked tables)"

  Public Property LockerList As New List(Of LockerDetail)

#End Region

#Region "Public Properties (Supporting)"

  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  Public Property Action() As String
    Get
      Return _action
    End Get

    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property



#End Region
End Class
