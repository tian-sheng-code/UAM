Imports Microsoft.VisualBasic

Public Class ExitClearanceDetail

#Region "Constructors"

  Public Sub New()

  End Sub

#End Region

#Region "Private Variables (Exit Clearance Detail) "
  Private _company_code As String = String.Empty

  Private _exitclearance_sysno As String = String.Empty
  Private _exitclearancechecklist_code As String = String.Empty
  Private _exitclearancechecklist_desc As String = String.Empty
  Private _exitclearancechecklist_value As String = String.Empty
  Private _exitclearancehandler_code As String = String.Empty
  Private _mandatory As String = String.Empty
  Private _sequence As Integer = 0
#End Region


#Region "Private Variables (Exit Clearance Master)"


  Private _exitclearancechecklist_desclocal As String = String.Empty
  Private _exitclearancechecklist_handlercode As String = String.Empty
  Private _exitclearancechecklist_handlerdesc As String = String.Empty
  Private _exitclearance_status As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty
#End Region

#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

#End Region


#Region "Public Properties (Exit Clearance Detail)"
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

  Public Property ExitClearanceCheckList_Code() As String
    Get
      Return _exitclearancechecklist_code
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancechecklist_code = rStrValue
    End Set
  End Property

  Public Property ExitClearanceCheckList_Desc() As String
    Get
      Return _exitclearancechecklist_desc
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancechecklist_desc = rStrValue
    End Set
  End Property

  Public Property ExitClearanceCheckList_Value() As String
    Get
      Return _exitclearancechecklist_value
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancechecklist_value = rStrValue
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

  Public Property Mandatory() As String
    Get
      Return _mandatory
    End Get
    Set(ByVal rStrValue As String)
      _mandatory = rStrValue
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

#End Region


#Region "Public Properties (Exit Clearance Master)"

  Public Property ExitClearanceCheckList_DescLocal() As String
    Get
      Return _exitclearancechecklist_desclocal
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancechecklist_desclocal = rStrValue
    End Set
  End Property

  Public Property ExitClearanceCheckList_HandlerCode() As String
    Get
      Return _exitclearancechecklist_handlercode
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancechecklist_handlercode = rStrValue
    End Set
  End Property

  Public Property ExitClearanceCheckList_HandlerDesc() As String
    Get
      Return _exitclearancechecklist_handlerdesc
    End Get
    Set(ByVal rStrValue As String)
      _exitclearancechecklist_handlerdesc = rStrValue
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

  Public Property Created_By() As String
    Get
      Return _created_by
    End Get
    Set(ByVal rStrValue As String)
      _created_by = rStrValue
    End Set
  End Property

  Public Property Created_By_Name() As String
    Get
      Return _created_by_name
    End Get
    Set(ByVal rStrValue As String)
      _created_by_name = rStrValue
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

  Public Property LastUpdated_By_Name() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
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
