Imports Microsoft.VisualBasic


<Serializable()> Public Class ItemMobilePlanDetail

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Variables (ItemMobileVAS)"

  Private _company_code As String = String.Empty

  Private _mobilePlan_sysNo As String = String.Empty
  Private _periodStart_date As String = String.Empty
  Private _periodEnd_date As String = String.Empty
  Private _recontractElibility_date As String = String.Empty
  Private _plan_description As String = String.Empty
  Private _contract_status As String = String.Empty
  Private _simcard_number As String = String.Empty
  Private _comeWithMobilePhone As String = String.Empty
  Private _mobilePhoneIssued As String = String.Empty
  Private _remark As String = String.Empty
  Private _status As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _contract_status_desc As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _comeWithMobilePhone_desc As String = String.Empty
  Private _mobilePhoneIssued_desc As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

#End Region

#Region "Public Properties (ItemMobileDetail)"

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

  Public Property RecontractEligibility_Date() As String
    Get
      Return _recontractElibility_date
    End Get
    Set(ByVal rStrValue As String)
      _recontractElibility_date = rStrValue
    End Set
  End Property

  Public Property Plan_Description() As String
    Get
      Return _plan_description
    End Get
    Set(ByVal rStrValue As String)
      _plan_description = rStrValue
    End Set
  End Property

  Public Property Contract_Status() As String
    Get
      Return _contract_status
    End Get
    Set(ByVal rStrValue As String)
      _contract_status = rStrValue
    End Set
  End Property

  Public Property ComeWithMobilePhone() As String
    Get
      Return _comeWithMobilePhone
    End Get
    Set(ByVal rStrValue As String)
      _comeWithMobilePhone = rStrValue
    End Set
  End Property

  Public Property MobilePhoneIssued() As String
    Get
      Return _mobilePhoneIssued
    End Get
    Set(ByVal rStrValue As String)
      _mobilePhoneIssued = rStrValue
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

  Public Property SimCard_Number() As String
    Get
      Return _simcard_number
    End Get
    Set(ByVal rStrValue As String)
      _simcard_number = rStrValue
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

  Public Property Contract_Status_Desc() As String
    Get
      Return _contract_status_desc
    End Get
    Set(ByVal rStrValue As String)
      _contract_status_desc = rStrValue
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

  Public Property ComeWithMobilePhone_Desc() As String
    Get
      Return _comeWithMobilePhone_desc
    End Get
    Set(ByVal rStrValue As String)
      _comeWithMobilePhone_desc = rStrValue
    End Set
  End Property

  Public Property MobilePhoneIssued_Desc() As String
    Get
      Return _mobilePhoneIssued_desc
    End Get
    Set(ByVal rStrValue As String)
      _mobilePhoneIssued_desc = rStrValue
    End Set
  End Property

#End Region

End Class
