<Serializable()> _
Public Class ItemBankTokenDetail


#Region "Private Variables Properties (ItemBankTokenDetail)"
  Private _company_code As String = String.Empty
    Private _banktoken_sysno As String = String.Empty
    Private _banktoken_type As String = String.Empty
    Private group_detail_sys_no As String = String.Empty

  Private _orgStruct_code As String = String.Empty
  Private _orgStruct_desc As String = String.Empty
  Private _bank_code As String = String.Empty
  Private _bank_desc As String = String.Empty
  Private _location_code As String = String.Empty
  Private _location_desc As String = String.Empty

  Private _accessright_code As String = String.Empty
  Private _accessright_desc As String = String.Empty
#End Region

#Region "Private Variables Properties (Supporting)"
  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
#End Region

#Region "Public Properties (ItemBankTokenDetail)"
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

    Public Property BankToken_Type As String
        Get
            Return _banktoken_type
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_type = rStrValue
        End Set
    End Property

    Public Property GroupDetail_SysNo As String
    Get
      Return group_detail_sys_no
    End Get
    Set(rStrValue As String)
      group_detail_sys_no = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Code As String
    Get
      Return _orgStruct_code
    End Get
    Set(rStrValue As String)
      _orgStruct_code = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Desc As String
    Get
      Return _orgStruct_desc
    End Get
    Set(rStrValue As String)
      _orgStruct_desc = rStrValue
    End Set
  End Property


  Public Property Bank_Code As String
    Get
      Return _bank_code
    End Get
    Set(ByVal rStrValue As String)
      _bank_code = rStrValue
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

  Public Property Location_Code As String
    Get
      Return _location_code
    End Get
    Set(ByVal rStrValue As String)
      _location_code = rStrValue
    End Set
  End Property

  Public Property AccessRight_Code As String
    Get
      Return _accessright_code
    End Get
    Set(ByVal rStrValue As String)
      _accessright_code = rStrValue
    End Set
  End Property

  Public Property AccessRight_Desc As String
    Get
      Return _accessright_desc
    End Get
    Set(ByVal rStrValue As String)
      _accessright_desc = rStrValue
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