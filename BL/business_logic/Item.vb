Imports Microsoft.VisualBasic


<Serializable> Public Class Item

#Region "Constructors"

  Public Sub New()
  End Sub


  Public Sub New(ByVal rStrItemCode As String)
    Me._code = rStrItemCode
  End Sub

#End Region

#Region "Private Variables (Item)"

  Private _company_code As String = String.Empty

  Private _code As String = String.Empty
  Private _desc As String = String.Empty
  Private _remark_external As String = String.Empty
  Private _remark_internal As String = String.Empty

  Private _itemapprovalmgt_code As String = String.Empty
  Private _itemapprovalmgt_desc As String = String.Empty

  Private _system_code As String = String.Empty 
  Private _total_quantity As Integer = 0
  Private _sequence As Integer = 0
  Private _note_is_manadatory As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

#End Region

#Region "Private Variables (Item Category)"

  Private _category_code As String = String.Empty
  Private _category_desc As String = String.Empty
  Private _category_desc_local As String = String.Empty

  Private _category_remark_external As String = String.Empty
  Private _category_remark_internal As String = String.Empty

  Private _itemprovider_code As String = String.Empty
  Private _itemform_code As String = String.Empty
  Private _itemcolumn_code As String = String.Empty
  Private _controltype_code As String = String.Empty

  'Seet
  Private _itemprovider_desc As String = String.Empty
  Private _itemform_desc As String = String.Empty
  Private _itemcolumn_desc As String = String.Empty
  Private _controltype_desc As String = String.Empty

  Private _requestfilter_code As String = String.Empty
  Private _requestfilter_desc As String = String.Empty

#End Region

#Region "Private Variables (Item Custom)"
  'Seet
  Private _itemcustom_bank_value As String = String.Empty
  Private _itemcustom_company_value As String = String.Empty
  Private _itemcustom_rights_value As String = String.Empty 

  Private _itemcustom_location_value As String = String.Empty
  Private _itemcustom_type_value As String = String.Empty
  Private _itemcustom_name_value As String = String.Empty


  Private _itemcustom_code As String = String.Empty
  Private _itemcustom_value As String = String.Empty

#End Region

#Region "Private Variables (Item Attachment)"

    Private _has_item_attachment As Boolean = False
    Private _file_name As String = String.Empty
  Private _file_content As Byte() = Nothing
  Private _content_type As String = String.Empty
#End Region

#Region "Public Properties (Item Attachment)"

  Public Property HasItemAttachment() As Boolean
    Get
      Return _has_item_attachment
    End Get
    Set(ByVal rStrValue As Boolean)
      _has_item_attachment = rStrValue
    End Set
  End Property

  Public Property File_Name() As String
    Get
      Return _file_name
    End Get
    Set(ByVal rStrValue As String)
      _file_name = rStrValue
    End Set
  End Property

  Public Property File_Content() As Byte()
    Get
      Return _file_content
    End Get
    Set(ByVal rObjValue As Byte())
      _file_content = rObjValue
    End Set
  End Property

  Public Property Content_Type() As String
    Get
      Return _content_type
    End Get
    Set(ByVal rStrValue As String)
      _content_type = rStrValue
    End Set
  End Property

#End Region
#Region "Private Variables (supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
#End Region

#Region "Public Properties (Item)"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Code() As String
    Get
      Return _code
    End Get
    Set(ByVal rStrValue As String)
      _code = rStrValue
    End Set
  End Property

  Public Property Desc() As String
    Get
      Return _desc
    End Get
    Set(ByVal rStrValue As String)
      _desc = rStrValue
    End Set
  End Property

  Public Property Remark_External() As String
    Get
      Return _remark_external
    End Get
    Set(ByVal rStrValue As String)
      _remark_external = rStrValue
    End Set
  End Property

  Public Property Remark_Internal() As String
    Get
      Return _remark_internal
    End Get
    Set(ByVal rStrValue As String)
      _remark_internal = rStrValue
    End Set
  End Property

  Public Property ItemApprovalMgt_Code() As String
    Get
      Return _itemapprovalmgt_code
    End Get
    Set(ByVal rStrValue As String)
      _itemapprovalmgt_code = rStrValue
    End Set
  End Property

  Public Property ItemApprovalMgt_Desc() As String
    Get
      Return _itemapprovalmgt_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemapprovalmgt_desc = rStrValue
    End Set
  End Property

  Public Property System_Code() As String
    Get
      Return _system_code
    End Get
    Set(ByVal rStrValue As String)
      _system_code = rStrValue
    End Set
  End Property
 

  Public Property Total_Quantity() As Integer
    Get
      Return _total_quantity
    End Get
    Set(ByVal rIntValue As Integer)
      _total_quantity = rIntValue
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

  Public Property Note_Is_Manadatory() As String
    Get
      Return _note_is_manadatory
    End Get
    Set(ByVal rStrValue As String)
      _note_is_manadatory = rStrValue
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

#End Region

#Region "Public Properties (Item Category)"

  Public Property Category_Code() As String
    Get
      Return _category_code
    End Get
    Set(ByVal rStrValue As String)
      _category_code = rStrValue
    End Set
  End Property

  Public Property Category_Desc() As String
    Get
      Return _category_desc
    End Get
    Set(ByVal rStrValue As String)
      _category_desc = rStrValue
    End Set
  End Property

  Public Property Category_Desc_Local() As String
    Get
      Return _category_desc_local
    End Get
    Set(ByVal rStrValue As String)
      _category_desc_local = rStrValue
    End Set
  End Property

  Public Property Category_Remark_External() As String
    Get
      Return _category_remark_external
    End Get
    Set(ByVal rStrValue As String)
      _category_remark_external = rStrValue
    End Set
  End Property

  Public Property Category_Remark_Internal() As String
    Get
      Return _category_remark_internal
    End Get
    Set(ByVal rStrValue As String)
      _category_remark_internal = rStrValue
    End Set
  End Property

  Public Property ItemProvider_Code() As String
    Get
      Return _itemprovider_code
    End Get
    Set(ByVal rStrValue As String)
      _itemprovider_code = rStrValue
    End Set
  End Property

  Public Property ItemForm_Code() As String
    Get
      Return _itemform_code
    End Get
    Set(ByVal rStrValue As String)
      _itemform_code = rStrValue
    End Set
  End Property

  Public Property ItemColumn_Code() As String
    Get
      Return _itemcolumn_code
    End Get
    Set(ByVal rStrValue As String)
      _itemcolumn_code = rStrValue
    End Set
  End Property

  Public Property ControlType_Code() As String
    Get
      Return _controltype_code
    End Get
    Set(ByVal rStrValue As String)
      _controltype_code = rStrValue
    End Set
  End Property


  Public Property ItemProvider_Desc() As String
    Get
      Return _itemprovider_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemprovider_desc = rStrValue
    End Set
  End Property

  Public Property ItemForm_Desc() As String
    Get
      Return _itemform_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemform_desc = rStrValue
    End Set
  End Property

  Public Property ItemColumn_Desc() As String
    Get
      Return _itemcolumn_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemcolumn_desc = rStrValue
    End Set
  End Property

  Public Property ControlType_Desc() As String
    Get
      Return _controltype_desc
    End Get
    Set(ByVal rStrValue As String)
      _controltype_desc = rStrValue
    End Set
  End Property

  Public Property RequestFilter_Code() As String
    Get
      Return _requestfilter_code
    End Get
    Set(ByVal rStrValue As String)
      _requestfilter_code = rStrValue
    End Set
  End Property

  Public Property RequestFilter_Desc() As String
    Get
      Return _requestfilter_desc
    End Get
    Set(ByVal rStrValue As String)
      _requestfilter_desc = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Item Custom)"

  Public Property ItemCustom_Bank_Value() As String
    Get
      Return _itemcustom_bank_value
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_bank_value = rStrValue
    End Set
  End Property

  Public Property ItemCustom_Company_Value() As String
    Get
      Return _itemcustom_company_value
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_company_value = rStrValue
    End Set
  End Property

  Public Property ItemCustom_Rights_Value() As String
    Get
      Return _itemcustom_rights_value
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_rights_value = rStrValue
    End Set
  End Property


  Public Property ItemCustom_Location_Value() As String
    Get
      Return _itemcustom_location_value
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_location_value = rStrValue
    End Set
  End Property


  Public Property ItemCustom_Type_Value() As String
    Get
      Return _itemcustom_type_value
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_type_value = rStrValue
    End Set
  End Property


  Public Property ItemCustom_Name_Value() As String
    Get
      Return _itemcustom_name_value
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_name_value = rStrValue
    End Set
  End Property

  Public Property ItemCustom_Code() As String
    Get
      Return _itemcustom_code
    End Get
    Set(ByVal rStrValue As String)
      _itemcustom_code = rStrValue
    End Set
  End Property

  Public Property ItemCustom_Value() As String
    Get
      Return _itemcustom_value
    End Get

    Set(ByVal rStrValue As String)
      _itemcustom_value = rStrValue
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
