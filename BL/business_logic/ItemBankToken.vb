Public Class ItemBankToken


#Region "Private Variables Properties (ItemBankTokenHead)"
  Private _company_code As String = String.Empty
    Private _banktoken_sysno As String = String.Empty
    Private _banktoken_type As String = String.Empty
    Private _item_code As String = String.Empty
  Private _entitygroup_code As String = String.Empty
  Private _entitygroup_desc As String = String.Empty 
  Private _bank_desc As String = String.Empty
  Private _location_desc As String = String.Empty
  Private _orgstruct_desc As String = String.Empty
  Private _banktoken_refno As String = String.Empty
  Private _remark As String = String.Empty
  Private _is_password As String = String.Empty
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty 
  Private _emp_id As String = String.Empty
  Private _emp_name As String = String.Empty 
  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty
#End Region

#Region "Private Variables Properties (Supporting)"
  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
#End Region

#Region "Public Properties (ItemBankTokenHead)"
  Public Property Company_Code As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

    Public Property BankToken_SysNo As String
        Get
            Return _banktoken_sysno
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_sysno = rStrValue
        End Set
    End Property

    Public Property Banktoken_type As String
        Get
            Return _banktoken_type
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_type = rStrValue
        End Set
    End Property

    Public Property Item_Code As String
    Get
      Return _item_code
    End Get
    Set(ByVal rStrValue As String)
      _item_code = rStrValue
    End Set
  End Property

  Public Property EntityGroup_Code As String
    Get
      Return _entitygroup_code
    End Get
    Set(ByVal rStrValue As String)
      _entitygroup_code = rStrValue
    End Set
  End Property

  Public Property EntityGroup_Desc As String
    Get
      Return _entitygroup_desc
    End Get
    Set(ByVal rStrValue As String)
      _entitygroup_desc = rStrValue
    End Set
  End Property
 
  Public Property Bank_Desc As String
    Get
      Return _bank_desc
    End Get
    Set(ByVal rStrValue As String)
      _bank_desc = rStrValue
    End Set
  End Property

  Public Property Location_Desc As String
    Get
      Return _location_desc
    End Get
    Set(ByVal rStrValue As String)
      _location_desc = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Desc As String
    Get
      Return _orgstruct_desc
    End Get
    Set(ByVal rStrValue As String)
      _orgstruct_desc = rStrValue
    End Set
  End Property

  Public Property BankToken_RefNo As String
    Get
      Return _banktoken_refno
    End Get
    Set(ByVal rStrValue As String)
      _banktoken_refno = rStrValue
    End Set
  End Property

  Public Property Remark As String
    Get
      Return _remark
    End Get
    Set(ByVal rStrValue As String)
      _remark = rStrValue
    End Set
  End Property

  Public Property IsPassword As String
    Get
      Return _is_password
    End Get
    Set(ByVal rStrValue As String)
      _is_password = rStrValue
    End Set
  End Property

  Public Property Status As String
    Get
      Return _status
    End Get
    Set(ByVal rStrValue As String)
      _status = rStrValue
    End Set
  End Property

  Public Property Emp_ID As String
    Get
      Return _emp_id
    End Get
    Set(ByVal rStrValue As String)
      _emp_id = rStrValue
    End Set
  End Property

  Public Property Emp_Name As String
    Get
      Return _emp_name
    End Get
    Set(ByVal rStrValue As String)
      _emp_name = rStrValue
    End Set
  End Property

  Public Property Status_Desc As String
    Get
      Return _status_desc
    End Get
    Set(ByVal rStrValue As String)
      _status_desc = rStrValue
    End Set
  End Property

  Public Property Created_By As String
    Get
      Return _created_by
    End Get
    Set(ByVal rStrValue As String)
      _created_by = rStrValue
    End Set
  End Property

  Public Property Created_By_Name As String
    Get
      Return _created_by_name
    End Get
    Set(ByVal rStrValue As String)
      _created_by_name = rStrValue
    End Set
  End Property

  Public Property Creation_Date As String
    Get
      Return _creation_date
    End Get
    Set(ByVal rStrValue As String)
      _creation_date = rStrValue
    End Set
  End Property

  Public Property LastUpdated_By As String
    Get
      Return _lastupdated_by
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by = rStrValue
    End Set
  End Property

  Public Property LastUpdated_By_Name As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
    End Set
  End Property

  Public Property LastUpdated_Date As String
    Get
      Return _lastupdated_date
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_date = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Supporting)"
  Public Property Section_ID As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  Public Property Action As String
    Get
      Return _action
    End Get
    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property

#End Region

End Class
