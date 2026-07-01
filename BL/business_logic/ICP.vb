Imports Microsoft.VisualBasic

<Serializable> Public Class ICP
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "ICP"
  End Sub


#End Region

#Region "Private Variables (User)"

  Private _user_id_original As String = String.Empty
  Private _last_login_date As String = String.Empty
  Private _import_update As Boolean = False
  Private _batch_printing As Boolean = False
  Private _report As Boolean = False

  Private _claim_survey_by As Boolean = False
  Private _brokers As Boolean = False
  Private _sellers As Boolean = False
  Private _insurance_clauses As Boolean = False

  Private _reverse_printing As Boolean = False
  Private _system_setup As Boolean = False
  Private _limited As Boolean = False
  Private _inactive As Boolean = False

  Private _report2 As Boolean = False
    Private _approval_access As Boolean = False
    Private _ApprovalGroupingAccess As Boolean = False
#End Region

#Region "Public Properties (User)"

    Public Property User_ID_Original() As String
    Get
      Return _user_id_original
    End Get
    Set(ByVal rStrValue As String)
      _user_id_original = rStrValue
    End Set
  End Property

  Public Property Last_Login_Date() As String
    Get
      Return _last_login_date
    End Get
    Set(ByVal rStrValue As String)
      _last_login_date = rStrValue
    End Set
  End Property

  Public Property Import_Update() As Boolean
    Get
      Return _import_update
    End Get
    Set(ByVal rBlnValue As Boolean)
      _import_update = rBlnValue
    End Set
  End Property

  Public Property Batch_Printing() As Boolean
    Get
      Return _batch_printing
    End Get
    Set(ByVal rBlnValue As Boolean)
      _batch_printing = rBlnValue
    End Set
  End Property

  Public Property Report() As Boolean
    Get
      Return _report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _report = rBlnValue
    End Set
  End Property

  Public Property Claim_Survey_By() As Boolean
    Get
      Return _claim_survey_by
    End Get
    Set(ByVal rBlnValue As Boolean)
      _claim_survey_by = rBlnValue
    End Set
  End Property

  Public Property Brokers() As Boolean
    Get
      Return _brokers
    End Get
    Set(ByVal rBlnValue As Boolean)
      _brokers = rBlnValue
    End Set
  End Property

  Public Property Sellers() As Boolean
    Get
      Return _sellers
    End Get
    Set(ByVal rBlnValue As Boolean)
      _sellers = rBlnValue
    End Set
  End Property

  Public Property Insurance_Clauses() As Boolean
    Get
      Return _insurance_clauses
    End Get
    Set(ByVal rBlnValue As Boolean)
      _insurance_clauses = rBlnValue
    End Set
  End Property

  Public Property Reverse_Printing() As Boolean
    Get
      Return _reverse_printing
    End Get
    Set(ByVal rBlnValue As Boolean)
      _reverse_printing = rBlnValue
    End Set
  End Property

  Public Property System_Setup() As Boolean
    Get
      Return _system_setup
    End Get
    Set(ByVal rBlnValue As Boolean)
      _system_setup = rBlnValue
    End Set
  End Property

  Public Property Limited() As Boolean
    Get
      Return _limited
    End Get
    Set(ByVal rBlnValue As Boolean)
      _limited = rBlnValue
    End Set
  End Property

  Public Property Inactive() As Boolean
    Get
      Return _inactive
    End Get
    Set(ByVal rBlnValue As Boolean)
      _inactive = rBlnValue
    End Set
  End Property

    Public Property Report2() As Boolean
        Get
            Return _report2
        End Get
        Set(ByVal rBlnValue As Boolean)
            _report2 = rBlnValue
        End Set
    End Property

    Public Property Approval_Access() As Boolean
        Get
            Return _approval_access
        End Get
        Set(ByVal rBlnValue As Boolean)
            _approval_access = rBlnValue
        End Set
    End Property
    Public Property ApprovalGroupingAccess() As Boolean
        Get
            Return _ApprovalGroupingAccess
        End Get
        Set(ByVal rBlnValue As Boolean)
            _ApprovalGroupingAccess = rBlnValue
        End Set
    End Property

    Public Overrides Property Status() As String
        Get
            If Inactive Then Return GeneralManager.GetStatusInactive
            Return GeneralManager.GetStatusActive
        End Get
        Set(value As String)
            Inactive = (value = GeneralManager.GetStatusInactive)
        End Set
    End Property

#End Region


End Class
