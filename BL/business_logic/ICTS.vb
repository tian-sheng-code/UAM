Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class ICTS
  Inherits StandardUser

#Region "Constructors"

  Public Sub New()
    System_ID = "ICTS"
  End Sub

#End Region

#Region "Private Variables (Linked tables)"
  Private _user_group_list As List(Of UserGroup) = New List(Of UserGroup)()
  Private _department_group_list As List(Of DepartmentGroup) = New List(Of DepartmentGroup)()
  Private _department_list As List(Of Department) = New List(Of Department)
  Private _insured_entity_list As List(Of InsuredEntity) = New List(Of InsuredEntity)()
  Private _location_list As List(Of Location) = New List(Of Location)()
  Private _class_of_insurance_list As List(Of ClassOfInsurance) = New List(Of ClassOfInsurance)()
#End Region

#Region "Private Variables (User Head)"

  Private _usertype_code As String = String.Empty
  Private _usertype_desc As String = String.Empty
  Private _description As String = String.Empty
  'Private _department_code As String = String.Empty
  'Private _department_desc As String = String.Empty
  Private _phone_no As String = String.Empty
  Private _mobile As String = String.Empty
  'Private _supervisor_id As String = String.Empty
  ' Private _supervisor_name As String = String.Empty
  Private _status_desc As String = String.Empty
#End Region

#Region "Public Properties (User Head)"

  Public Property Description() As String
    Get
      Return _description
    End Get

    Set(ByVal rStrValue As String)
      _description = rStrValue
    End Set
  End Property

  Public Property UserType_Code() As String
    Get
      Return _usertype_code
    End Get
    Set(rStrValue As String)
      _usertype_code = rStrValue
    End Set
  End Property

  Public Property UserType_Desc() As String
    Get
      Return _usertype_desc
    End Get
    Set(rStrValue As String)
      _usertype_desc = rStrValue
    End Set
  End Property

  'Public Property Department_Code As String
  '  Get
  '    Return _department_code
  '  End Get
  '  Set(rStrValue As String)
  '    _department_code = rStrValue
  '  End Set
  'End Property

  'Public Property Department_Desc As String
  '  Get
  '    Return _department_desc
  '  End Get
  '  Set(rStrValue As String)
  '    _department_desc = rStrValue
  '  End Set
  'End Property

  Public Property Mobile() As String
    Get
      Return _mobile
    End Get
    Set(ByVal rStrValue As String)
      _mobile = rStrValue
    End Set
  End Property

  'Public Property Supervisor_ID As String
  '  Get
  '    Return _supervisor_id
  '  End Get
  '  Set(rStrValue As String)
  '    _supervisor_id = rStrValue
  '  End Set
  'End Property

  'Public Property Supervisor_Name As String
  '  Get
  '    Return _supervisor_name
  '  End Get
  '  Set(rStrValue As String)
  '    _supervisor_name = rStrValue
  '  End Set
  'End Property

  
#End Region

#Region "Internal Classes"
  <Serializable> Class InsuredEntity
    Public Property Code As String = String.Empty
    Public Property Description As String = String.Empty
    Public Property UAM_Site_Name As String = String.Empty
  End Class

  <Serializable> Class Location
    Public Code As String = String.Empty
    Public Description As String = String.Empty
    Public InsuredEntity_Code As String = String.Empty
  End Class

  <Serializable> Class DepartmentGroup
    Public Code As String = String.Empty
    Public Description As String = String.Empty
    Public Department_Code As String = String.Empty
  End Class

  <Serializable> Class UserGroup
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _remark As String = String.Empty


    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
        Get
            Return _active_until
        End Get
        Set(value As String)
            _active_until = value
        End Set
    End Property

    Public Property Remark As String
        Get
            Return _remark
        End Get
        Set(value As String)
            _remark = value
        End Set
    End Property
  End Class

  Class ClassOfInsurance
    Public Code As String = String.Empty
    Public Description As String = String.Empty
  End Class

  <Serializable> Class Department
    Private _department_code As String = String.Empty
    Private _department_desc As String = String.Empty
    Private _supervisor_id As String = String.Empty
    Private _supervisor_name As String = String.Empty
    Public Property Department_Code As String
      Get
        Return _department_code
      End Get
      Set(value As String)
        _department_code = value
      End Set
    End Property
    Public Property Department_Desc As String
      Get
        Return _department_desc
      End Get
      Set(value As String)
        _department_desc = value
      End Set
    End Property
    Public Property Supervisor_ID As String
      Get
        Return _supervisor_id
      End Get
      Set(value As String)
        _supervisor_id = value
      End Set
    End Property
    Public Property Supervisor_Name As String
      Get
        Return _supervisor_name
      End Get
      Set(value As String)
        _supervisor_name = value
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

  Public Property ClassOfInsuranceList As List(Of ClassOfInsurance)
    Get
      Return _class_of_insurance_list
    End Get
    Set(value As List(Of ClassOfInsurance))
      _class_of_insurance_list = value
    End Set
  End Property

  Public Property InsuredEntityList As List(Of InsuredEntity)
    Get
      Return _insured_entity_list
    End Get
    Set(value As List(Of InsuredEntity))
      _insured_entity_list = value
    End Set
  End Property

  Public Property LocationList As List(Of Location)
    Get
      Return _location_list
    End Get
    Set(value As List(Of Location))
      _location_list = value
    End Set
  End Property

  Public Property DepartmentGroupList As List(Of DepartmentGroup)
    Get
      Return _department_group_list
    End Get
    Set(value As List(Of DepartmentGroup))
      _department_group_list = value
    End Set
  End Property

  Public Property DepartmentList As List(Of Department)
    Get
      Return _department_list
    End Get
    Set(value As List(Of Department))
      _department_list = value
    End Set
  End Property
#End Region

End Class


