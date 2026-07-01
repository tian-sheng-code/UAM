Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable()> _
Public Class IFUND
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "IFUND"
  End Sub

#End Region

#Region "Private Variables (User)"

  Private _user_role As Integer = 0
  Private _online_check As Boolean = False
  Private _admin_check As Boolean = False
  Private _limited_admin As Boolean = False
  Private _fd_check As Boolean = False
  Private _contract_check As Boolean = False
  Private _contractadmin_check As Boolean = False
    Private _status_user As String = String.Empty
    Private _privilege As String = String.Empty

#End Region

#Region "Private Variables (Group Company)"

    Private _group_id As Integer
  Private _group_name As String
  Private _company_id As Integer
  Private _company_name As String

#End Region

#Region "Public Properties (User)"

  Public Property User_Role() As Integer
    Get
      Return _user_role
    End Get
    Set(ByVal rIntValue As Integer)
      _user_role = rIntValue
    End Set
  End Property

  Public Property Online_Check() As Boolean
    Get
      Return _online_check
    End Get
    Set(ByVal rBlnValue As Boolean)
      _online_check = rBlnValue
    End Set
  End Property

  Public Property Admin_Check() As Boolean
    Get
      Return _admin_check
    End Get
    Set(ByVal rBlnValue As Boolean)
      _admin_check = rBlnValue
    End Set
  End Property

  Public Property Limited_Admin() As Boolean
    Get
      Return _limited_admin
    End Get
    Set(ByVal rBlnValue As Boolean)
      _limited_admin = rBlnValue
    End Set
  End Property

  Public Property FD_Check() As Boolean
    Get
      Return _fd_check
    End Get
    Set(ByVal rBlnValue As Boolean)
      _fd_check = rBlnValue
    End Set
  End Property

  Public Property Contract_Check() As Boolean
    Get
      Return _contract_check
    End Get
    Set(ByVal rBlnValue As Boolean)
      _contract_check = rBlnValue
    End Set
  End Property

  Public Property ContractAdmin_Check() As Boolean
    Get
      Return _contractadmin_check
    End Get
    Set(ByVal rBlnValue As Boolean)
      _contractadmin_check = rBlnValue
    End Set
  End Property

    Public Property Status_User() As String
        Get
            Return _status_user
        End Get
        Set(ByVal rStrValue As String)
            _status_user = rStrValue
        End Set
    End Property

    Public Property Privilege() As String
        Get
            Return _privilege
        End Get
        Set(ByVal rStrValue As String)
            _privilege = rStrValue
        End Set
    End Property

    Public Overrides Property Status As String
    Get
      If Status_User.ToUpper() = "Active".ToUpper() Then Return GeneralManager.GetStatusActive
      Return GeneralManager.GetStatusInactive
    End Get
    Set(value As String)
      If value.ToUpper() = GeneralManager.GetStatusActive.ToUpper() Then Status_User = "Active" Else Status_User = "Inactive"
    End Set
  End Property
#End Region

#Region "Public Properties (Group Company)"

  Public Property Group_ID() As Integer
    Get
      Return _group_id
    End Get
    Set(ByVal rIntValue As Integer)
      _group_id = rIntValue
    End Set
  End Property

  Public Property Group_Name() As String
    Get
      Return _group_name
    End Get
    Set(ByVal rStrValue As String)
      _group_name = rStrValue
    End Set
  End Property

  Public Property Company_ID() As Integer
    Get
      Return _company_id
    End Get
    Set(ByVal rIntValue As Integer)
      _company_id = rIntValue
    End Set
  End Property

  Public Property Company_Name() As String
    Get
      Return _company_name
    End Get
    Set(ByVal rStrValue As String)
      _company_name = rStrValue
    End Set
  End Property

#End Region

End Class
