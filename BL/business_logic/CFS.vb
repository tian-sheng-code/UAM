Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class CFS
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "CFS"
  End Sub

#End Region

#Region "Private Variables (User)"

  Private _status_user As String = String.Empty
  Private _admin_role As Boolean = False
  Private _limited_admin As Boolean = False
  Private _view_only As Boolean = False
  Private _to_do_list_check As Boolean = False
  Private _ba_less As Boolean = False
  Private _ba_more As Boolean = False
  Private _online_check As Boolean = False
  Private _delete_role As Boolean = False
  Private _normal_role As Boolean = False

  Private _user_role_id As Integer = 0
  Private _user_role_name As String = String.Empty
  Private _user_role_remark As String = String.Empty

#End Region

#Region "Public Properties (User)"

    Public Property Status_User() As String
    Get
      Return _status_user
    End Get
    Set(ByVal rStrValue As String)
      _status_user = rStrValue
    End Set
  End Property

  Public Overrides Property Status As String
    Get
      If Status_User.ToUpper().Trim() = "ACTIVE" Then Return GeneralManager.GetStatusActive
      Return GeneralManager.GetStatusInactive
    End Get
    Set(value As String)
      If value = GeneralManager.GetStatusActive Then Status_User = "Active" Else Status_User = "Inactive"
    End Set
  End Property

  Public Property Admin_Role() As Boolean
    Get
      Return _admin_role
    End Get
    Set(ByVal rBlnValue As Boolean)
      _admin_role = rBlnValue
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

  Public Property View_Only() As Boolean
    Get
      Return _view_only
    End Get
    Set(ByVal rBlnValue As Boolean)
      _view_only = rBlnValue
    End Set
  End Property

  Public Property To_Do_List_Check() As Boolean
    Get
      Return _to_do_list_check
    End Get
    Set(ByVal rBlnValue As Boolean)
      _to_do_list_check = rBlnValue
    End Set
  End Property

  Public Property Ba_More() As Boolean
    Get
      Return _ba_more
    End Get
    Set(ByVal rBlnValue As Boolean)
      _ba_more = rBlnValue
    End Set
  End Property

  Public Property Ba_Less() As Boolean
    Get
      Return _ba_less
    End Get
    Set(ByVal rBlnValue As Boolean)
      _ba_less = rBlnValue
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

  Public Property Delete_Role() As Boolean
    Get
      Return _delete_role
    End Get
    Set(ByVal rBlnValue As Boolean)
      _delete_role = rBlnValue
    End Set
  End Property

  Public Property Normal_Role() As Boolean
    Get
      Return _normal_role
    End Get
    Set(ByVal rBlnValue As Boolean)
      _normal_role = rBlnValue
    End Set
  End Property

  Public Property User_Role_Name() As String
    Get
      Return _user_role_name
    End Get
    Set(ByVal rStrValue As String)
      _user_role_name = rStrValue
    End Set
  End Property

  Public Property User_Role_Id() As Integer
        Get
            Return _user_role_id
        End Get
        Set(ByVal rIntValue As Integer)
            _user_role_id = rIntValue
        End Set
    End Property

  Public Property User_Role_Remark() As String
        Get
            Return _user_role_remark
        End Get
        Set(ByVal rStrValue As String)
            _user_role_remark = rStrValue
        End Set
    End Property

#End Region

End Class
