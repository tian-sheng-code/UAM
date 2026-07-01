Imports Microsoft.VisualBasic

Public Class ExitClearanceRemark

#Region "Constructors"

  Public Sub New()

  End Sub

#End Region

#Region "Private Variables (Exit Clearance Remark)"
  Private _company_code As String = String.Empty

  Private _exitclearance_sysno As String = String.Empty
  Private _exitclearancehandler_code As String = String.Empty
  Private _exitclearancehandler_desc As String = String.Empty

  Private _autoclearance As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _remark As String = String.Empty
  Private _sequence As Integer = 0
  Private _totalpendingitems As Integer = 0
  Private _handover_sysno As String = String.Empty

  Private _cleared_by As String = String.Empty
  Private _cleared_date As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_byname As String = String.Empty
  Private _creation_date As String = String.Empty

#End Region

#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

#End Region

#Region "Public Properties (Exit Clearance Remark)"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property ExitClearance_SysNo() As String
    Get
      Return _exitclearance_sysno
    End Get
    Set(ByVal rStrValue As String)
      _exitclearance_sysno = rStrValue
    End Set
  End Property

  Public Property ExitClearanceHandler_Code() As String
    Get
      Return _exitclearancehandler_code
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancehandler_code = rStrValue
    End Set
  End Property

  Public Property ExitClearanceHandler_Desc() As String
    Get
      Return _exitclearancehandler_desc
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancehandler_desc = rStrValue
    End Set
  End Property


  Public Property AutoClearance() As String
    Get
      Return _autoclearance
    End Get
    Set(ByVal rStrValue As String)
      _autoclearance = rStrValue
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

  Public Property Remark() As String
    Get
      Return _remark
    End Get
    Set(ByVal rStrValue As String)
      _remark = rStrValue
    End Set
  End Property

  Public Property Sequence() As Integer
    Get
      Return _sequence
    End Get

    Set(ByVal rNumValue As Integer)
      _sequence = rNumValue
    End Set
  End Property

  Public Property TotalPendingItems() As Integer
    Get
      Return _totalpendingitems
    End Get

    Set(ByVal rNumValue As Integer)
      _totalpendingitems = rNumValue
    End Set
  End Property

  Public Property HandOver_SysNo() As String
    Get
      Return _handover_sysno
    End Get
    Set(ByVal rStrValue As String)
      _handover_sysno = rStrValue
    End Set
  End Property

  Public Property Cleared_By() As String
    Get
      Return _cleared_by
    End Get
    Set(ByVal rStrValue As String)
      _cleared_by = rStrValue
    End Set
  End Property

  Public Property Cleared_Date() As String
    Get
      Return _cleared_date
    End Get
    Set(ByVal rStrValue As String)
      _cleared_date = rStrValue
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

  Public Property Created_ByName() As String
    Get
      Return _created_byname
    End Get
    Set(ByVal rStrValue As String)
      _created_byname = rStrValue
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
