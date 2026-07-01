Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class NCTS
  Inherits StandardUser

#Region "Constructors"

  Public Sub New()
    System_ID = "NCTS"
  End Sub

#End Region

#Region "Private Variables (Linked tables)"
    Private _user_group_list As List(Of UserGroup) = New List(Of UserGroup)()
    Private _user_broker_list As List(Of UserBroker) = New List(Of UserBroker)()
    Private _read_division_list As List(Of Division) = New List(Of Division)()
  Private _write_division_list As List(Of Division) = New List(Of Division)()
#End Region

#Region "Private Variables (User Head)"

  Private _employee_location As String = String.Empty
  Private _employee_location_desc As String = String.Empty

  Private _replacementemail As String = String.Empty

  Private _status_desc As String = String.Empty

  Private _read_division_option As String = String.Empty
  Private _read_division_code As String = String.Empty
  Private _write_division_option As String = String.Empty
  Private _write_division_code As String = String.Empty

#End Region


#Region "Public Properties (User Head)"

  Public Property Employee_Location() As String
    Get
      Return _employee_location
    End Get
    Set(rStrValue As String)
      _employee_location = rStrValue
    End Set
  End Property


  Public Property Employee_Location_Desc() As String
    Get
      Return _employee_location_desc
    End Get
    Set(rStrValue As String)
      _employee_location_desc = rStrValue
    End Set
  End Property

  Public Property ReplacementEmail() As String
    Get
      Return _replacementemail
    End Get
    Set(rStrValue As String)
      _replacementemail = rStrValue
    End Set
  End Property

  Public Property Read_Division_Option() As String
    Get
      Return _read_division_option
    End Get
    Set(ByVal rStrValue As String)
      _read_division_option = rStrValue
    End Set
  End Property

  Public Property Read_Division_Code() As String
    Get
      Return _read_division_code
    End Get
    Set(ByVal rStrValue As String)
      _read_division_code = rStrValue
    End Set
  End Property

  Public Property Write_Division_Option() As String
    Get
      Return _write_division_option
    End Get
    Set(ByVal rStrValue As String)
      _write_division_option = rStrValue
    End Set
  End Property

  Public Property Write_Division_Code() As String
    Get
      Return _write_division_code
    End Get
    Set(ByVal rStrValue As String)
      _write_division_code = rStrValue
    End Set
  End Property

#End Region



#Region "Internal Classes"
  <Serializable> Class Division
    Private _id As String = String.Empty
    Private _name As String = String.Empty

    Public Property ID As String
      Get
        Return _id
      End Get
      Set(value As String)
        _id = value
      End Set
    End Property

    Public Property Name As String
      Get
        Return _name
      End Get
      Set(value As String)
        _name = value
      End Set
    End Property

  End Class


    <Serializable> Class UserGroup
        Private _code As String = String.Empty
        Private _description As String = String.Empty
        Private _remark As String = String.Empty
        Private _active_from As String = String.Empty
        Private _active_until As String = String.Empty
        Private _IsRequireBrokerAssignment As String = String.Empty

        Public Property Code As String
            Get
                Return _code
            End Get
            Set(value As String)
                _code = value
            End Set
        End Property

        Public Property IsRequireBrokerAssignment As String
            Get
                Return _IsRequireBrokerAssignment
            End Get
            Set(value As String)
                _IsRequireBrokerAssignment = value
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

        Public Property Remark As String
            Get
                Return _remark
            End Get
            Set(value As String)
                _remark = value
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
    End Class

    <Serializable> Class UserBroker
        Private _id As String = String.Empty
        Private _name As String = String.Empty

        Public Property ID As String
            Get
                Return _id
            End Get
            Set(value As String)
                _id = value
            End Set
        End Property

        Public Property Name As String
            Get
                Return _name
            End Get
            Set(value As String)
                _name = value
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

    Public Property UserBrokerList As List(Of UserBroker)
        Get
            Return _user_broker_list
        End Get
        Set(value As List(Of UserBroker))
            _user_broker_list = value
        End Set
    End Property

    Public Property ReadDivisionList As List(Of Division)
    Get
      Return _read_division_list
    End Get
    Set(value As List(Of Division))
      _read_division_list = value
    End Set
  End Property

  Public Property WriteDivisionList As List(Of Division)
    Get
      Return _write_division_list
    End Get
    Set(value As List(Of Division))
      _write_division_list = value
    End Set
  End Property
#End Region

End Class


