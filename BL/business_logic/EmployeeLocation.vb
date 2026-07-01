Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class EmployeeLocation

#Region "Constructors"

    Public Sub New()
    End Sub


    Public Sub New(ByVal rIntLocationID As String)
        Me._location_id = rIntLocationID
    End Sub

#End Region

#Region "Private Variables (EmployeeLocation)"

    Private _company_code As String = String.Empty

    Private _location_id As String = String.Empty
    Private _description As String = String.Empty
    Private _short_description As String = String.Empty
    Private _location_type As String = String.Empty
  Private _parent_id As String = String.Empty
  Private _parent_description As String = String.Empty
  Private _sequence As Integer = 0
  Private _is_active As Boolean = False


    Private _created_by As String = String.Empty
    Private _creation_date As String = String.Empty
    Private _lastupdated_by As String = String.Empty
    Private _lastupdated_date As String = String.Empty
    Private _Location_Full_Path As String = String.Empty

#End Region

#Region "Private Variables (supporting)"

    Private _section_id As String = String.Empty
    Private _action As String = String.Empty

#End Region

#Region "Public Properties (EmployeeLocation)"


    Public Property Company_Code() As String
        Get
            Return _company_code
        End Get
        Set(ByVal rStrValue As String)
            _company_code = rStrValue
        End Set
    End Property

    Public Property Location_ID() As String
        Get
            Return _location_id
        End Get
        Set(ByVal rStrValue As String)
            _location_id = rStrValue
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

    Public Property Short_Description() As String
        Get
            Return _short_description
        End Get
        Set(ByVal rStrValue As String)
            _short_description = rStrValue
        End Set
    End Property

    Public Property Location_Type() As String
        Get
            Return _location_type
        End Get
        Set(ByVal rStrValue As String)
            _location_type = rStrValue
        End Set
    End Property

  Public Property Parent_ID() As String
    Get
      Return _parent_id
    End Get
    Set(ByVal rStrValue As String)
      _parent_id = rStrValue
    End Set
  End Property

  Public Property Parent_Description() As String
    Get
      Return _parent_description
    End Get
    Set(ByVal rStrValue As String)
      _parent_description = rStrValue
    End Set
  End Property
  Public Property Sequence() As Integer
        Get
            Return _sequence
        End Get
        Set(ByVal rIntValue As Integer)
            _sequence = rIntValue
        End Set
    End Property

    Public Property Is_Active() As Boolean
        Get
            Return _is_active
        End Get
        Set(ByVal rBlnValue As Boolean)
            _is_active = rBlnValue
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

    Public Property Creation_Date() As String
        Get
            Return _creation_date
        End Get
        Set(ByVal rStrValue As String)
            _creation_date = rStrValue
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

    Public Property LastUpdated_Date() As String
        Get
            Return _lastupdated_date
        End Get
        Set(ByVal rStrValue As String)
            _lastupdated_date = rStrValue
        End Set
    End Property

    Public Property Location_Full_Path() As String
        Get
            Return _Location_Full_Path
        End Get
        Set(ByVal rStrValue As String)
            _Location_Full_Path = rStrValue
        End Set
    End Property


#End Region

#Region "Public Properties (supporting)"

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
