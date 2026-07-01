Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class EPS
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "EPS"
  End Sub

#End Region

#Region "Private Variables (Linked tables)"
  Private _user_group_list As List(Of UserGroup) = New List(Of UserGroup)()
#End Region

#Region "Private Variables (User Head)"
  Private _culture_code As String = String.Empty
#End Region

#Region "Public Properties (User Head)"

  Public Property Culture_Code() As String
    Get
      Return _culture_code
    End Get

    Set(ByVal rStrValue As String)
      _culture_code = rStrValue
    End Set
  End Property

#End Region

#Region "Internal Classes"
  <Serializable> Class UserGroup
    Private _company_code As String = String.Empty
    Private _system_code As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _description_local As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _sequence As Integer
    Private _status As String = String.Empty
    Private _status_desc As String = String.Empty
    Private _action As String = String.Empty
    Private _created_by As String = String.Empty
    Private _lastupdated_by As String = String.Empty
    Private _section_id As String = "MASTERUSERGROUP"

    Public Property Company_Code() As String
      Get
        Return _company_code
      End Get

      Set(ByVal rStrValue As String)
        _company_code = rStrValue
      End Set
    End Property

    Public Property System_Code() As String
      Get
        Return _system_code
      End Get

      Set(ByVal rStrValue As String)
        _system_code = rStrValue
      End Set
    End Property

    Public Property Code() As String
      Get
        Return _code
      End Get

      Set(ByVal rStrValue As String)
        _code = rStrValue
      End Set
    End Property

    Public Property Description() As String
      Get
        Return _description
      End Get

      Set(ByVal rStrValue As String)
        _description = rStrValue
      End Set
    End Property

    Public Property Description_Local() As String
      Get
        Return _description_local
      End Get

      Set(ByVal rStrValue As String)
        _description_local = rStrValue
      End Set
    End Property

    Public Property Active_From() As String
      Get
        Return _active_from
      End Get

      Set(ByVal rStrValue As String)
        _active_from = rStrValue
      End Set
    End Property

    Public Property Active_Until() As String
      Get
        Return _active_until
      End Get

      Set(ByVal rStrValue As String)
        _active_until = rStrValue
      End Set
    End Property
    Public Property Sequence() As Integer
      Get
        Return _sequence
      End Get

      Set(ByVal rStrValue As Integer)
        _sequence = rStrValue
      End Set
    End Property

    Public Property Status() As String
      Get
        Return _status
      End Get

      Set(ByVal rStrValue As String)
        _status = rStrValue
      End Set
    End Property

    Public Property Status_Desc() As String
      Get
        Return _status_desc
      End Get

      Set(ByVal rStrValue As String)
        _status_desc = rStrValue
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

    Public Property Created_By() As String
      Get
        Return _created_by
      End Get

      Set(ByVal rStrValue As String)
        _created_by = rStrValue
      End Set
    End Property

    Public Property LastUpdated_By() As String
      Get
        Return _lastupdated_by
      End Get

      Set(ByVal rStrValue As String)
        _lastupdated_by = rStrValue
      End Set
    End Property

    Public Property Section_ID() As String
      Get
        Return _section_id
      End Get

      Set(ByVal rStrValue As String)
        _section_id = rStrValue
      End Set
    End Property
  End Class

  <Serializable> Class UserAccessControl
    Private _company_code As String = String.Empty
    Private _system_code As String = String.Empty
    Private _usergroup_id As String = String.Empty
    Private _usergroup_name As String = String.Empty
    Private _usergroup_type As String = String.Empty
    Private _usergroup_type_desc As String = String.Empty
    Private _object_id As String = String.Empty
    Private _access_value As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _action As String = String.Empty
    Private _created_by As String = String.Empty
    Private _lastupdated_by As String = String.Empty
    Private _section_id As String = "USERACCESSCONTROL"

    Public Property Company_Code() As String
      Get
        Return _company_code
      End Get

      Set(ByVal rStrValue As String)
        _company_code = rStrValue
      End Set
    End Property

    Public Property System_Code() As String
      Get
        Return _system_code
      End Get

      Set(ByVal rStrValue As String)
        _system_code = rStrValue
      End Set
    End Property

    Public Property UserGroup_ID() As String
      Get
        Return _usergroup_id
      End Get

      Set(ByVal rStrValue As String)
        _usergroup_id = rStrValue
      End Set
    End Property

    Public Property UserGroup_Name() As String
      Get
        Return _usergroup_name
      End Get

      Set(ByVal rStrValue As String)
        _usergroup_name = rStrValue
      End Set
    End Property

    Public Property UserGroup_Type() As String
      Get
        Return _usergroup_type
      End Get

      Set(ByVal rStrValue As String)
        _usergroup_type = rStrValue
      End Set
    End Property

    Public Property UserGroup_Type_Desc() As String
      Get
        Return _usergroup_type_desc
      End Get

      Set(ByVal rStrValue As String)
        _usergroup_type_desc = rStrValue
      End Set
    End Property

    Public Property Object_ID() As String
      Get
        Return _object_id
      End Get

      Set(ByVal rStrValue As String)
        _object_id = rStrValue
      End Set
    End Property

    Public Property Access_Value() As String
      Get
        Return _access_value
      End Get

      Set(ByVal rStrValue As String)
        _access_value = rStrValue
      End Set
    End Property

    Public Property Active_From() As String
      Get
        Return _active_from
      End Get

      Set(ByVal rStrValue As String)
        _active_from = rStrValue
      End Set
    End Property

    Public Property Active_Until() As String
      Get
        Return _active_until
      End Get

      Set(ByVal rStrValue As String)
        _active_until = rStrValue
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

    Public Property Created_By() As String
      Get
        Return _created_by
      End Get

      Set(ByVal rStrValue As String)
        _created_by = rStrValue
      End Set
    End Property

    Public Property LastUpdated_By() As String
      Get
        Return _lastupdated_by
      End Get

      Set(ByVal rStrValue As String)
        _lastupdated_by = rStrValue
      End Set
    End Property

    Public Property Section_ID() As String
      Get
        Return _section_id
      End Get

      Set(ByVal rStrValue As String)
        _section_id = rStrValue
      End Set
    End Property
  End Class
#End Region

#Region "Public Properties (Linked tables)"

  Public Property UserGroupList As List(Of UserGroup)
    Get
      Return _user_group_list
    End Get
    Set(value As List(Of UserGroup))
      _user_group_list = value
    End Set
  End Property

#End Region

End Class


