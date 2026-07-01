Imports Microsoft.VisualBasic

<Serializable()> Public Class ItemMobilePlanValueAdded

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Variables (ItemMobilePlanValueAdded)"

  Private _company_code As String = String.Empty

  Private _mobilePlan_sysNo As String = String.Empty
  Private _periodStart_date As String = String.Empty
  Private _periodEnd_date As String = String.Empty
  Private _valueAdded_code As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _valueAdded_desc As String = String.Empty

#End Region

#Region "Public Properties (ItemMobilePlanValueAdded)"

  Public Property MobilePlan_SysNo() As String
    Get
      Return _mobilePlan_sysNo
    End Get
    Set(ByVal rStrValue As String)
      _mobilePlan_sysNo = rStrValue
    End Set
  End Property

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property PeriodStart_Date() As String
    Get
      Return _periodStart_date
    End Get
    Set(ByVal rStrValue As String)
      _periodStart_date = rStrValue
    End Set
  End Property

  Public Property PeriodEnd_Date() As String
    Get
      Return _periodEnd_date
    End Get
    Set(ByVal rStrValue As String)
      _periodEnd_date = rStrValue
    End Set
  End Property

  Public Property ValueAdded_Code() As String
    Get
      Return _valueAdded_code
    End Get
    Set(ByVal rStrValue As String)
      _valueAdded_code = rStrValue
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

  Public Property ValueAdded_Desc() As String
    Get
      Return _valueAdded_desc
    End Get
    Set(ByVal rStrValue As String)
      _valueAdded_desc = rStrValue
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

  Public Property LastUpdated_By_Name() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
    End Set
  End Property
#End Region

End Class
