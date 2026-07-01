Imports System.Collections.Generic

Public Class MasterBankTokenEntityGroup


#Region "Private Variables Properties (MasterBankTokenEntityGroup)"
  Private _company_code As String = String.Empty
  Private _code As String = String.Empty

  Private _dept_code As String = String.Empty
  Private _dept_desc As String = String.Empty

  Private _description As String = String.Empty
  Private _description_local As String = String.Empty 
  Private _bank_desc As String = String.Empty
  Private _location_desc As String = String.Empty
  Private _OrgStruct_desc As String = String.Empty
  Private _sequence As String = String.Empty
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _entity_detail As List(Of EntityDetail) = New List(Of EntityDetail)()

  Private _access_code As String = String.Empty
  Private _access_desc As String = String.Empty
  Private _access_filtercode As String = String.Empty

#End Region

#Region "Private Variables Properties (Supporting)"
  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
#End Region

#Region "Public Properties (MasterBankTokenEntityGroup)"
  Public Property Company_Code As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Code As String
    Get
      Return _code
    End Get
    Set(ByVal rStrValue As String)
      _code = rStrValue
    End Set
  End Property


  Public Property Dept_Code As String
    Get
      Return _dept_code
    End Get
    Set(ByVal rStrValue As String)
      _dept_code = rStrValue
    End Set
  End Property

  Public Property Dept_Desc As String
    Get
      Return _dept_desc
    End Get
    Set(ByVal rStrValue As String)
      _dept_desc = rStrValue
    End Set
  End Property

  Public Property Description As String
    Get
      Return _description
    End Get
    Set(ByVal rStrValue As String)
      _description = rStrValue
    End Set
  End Property

  Public Property Description_Local As String
    Get
      Return _description_local
    End Get
    Set(ByVal rStrValue As String)
      _description_local = rStrValue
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
      Return _OrgStruct_desc
    End Get
    Set(ByVal rStrValue As String)
      _OrgStruct_desc = rStrValue
    End Set
  End Property
   
  Public Property Sequence As String
    Get
      Return _sequence
    End Get
    Set(ByVal rStrValue As String)
      _sequence = rStrValue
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

  Public Property EntityDetail_List As List(Of EntityDetail)
    Get
      Return _entity_detail
    End Get
    Set(value As List(Of EntityDetail))
      _entity_detail = value
    End Set
  End Property

  Public Property Access_Code As String
    Get
      Return _access_code
    End Get
    Set(ByVal rStrValue As String)
      _access_code = rStrValue
    End Set
  End Property

  Public Property Access_Desc As String
    Get
      Return _access_desc
    End Get
    Set(ByVal rStrValue As String)
      _access_desc = rStrValue
    End Set
  End Property

  Public Property Access_FilterCode As String
    Get
      Return _access_filtercode
    End Get
    Set(ByVal rStrValue As String)
      _access_filtercode = rStrValue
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

#Region "Detail class"

  <Serializable()> Public Class EntityDetail

    Private group_detail_sys_no As String = String.Empty

    Private _orgStruct_code As String = String.Empty
    Private _orgStruct_desc As String = String.Empty
    Private _bank_code As String = String.Empty
    Private _bank_desc As String = String.Empty
    Private _location_code As String = String.Empty
    Private _location_desc As String = String.Empty

    Private _status_code As String = String.Empty
    Private _status_desc As String = String.Empty  
     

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
     
    Public Property Status_Desc As String
      Get
        Return _status_desc
      End Get
      Set(ByVal rStrValue As String)
        _status_desc = rStrValue
      End Set
    End Property

    Public Property Status_Code As String
      Get
        Return _status_code
      End Get
      Set(ByVal rStrValue As String)
        _status_code = rStrValue
      End Set
    End Property
  End Class

#End Region

End Class
