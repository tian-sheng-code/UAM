Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable()> _
Public Class HandoverItem

#Region "Constructors"

  Public Sub New()

  End Sub

#End Region

#Region "Private Variables (Handover Item Head)"

  Private _company_code As String = String.Empty

  Private _handover_sysno As String = String.Empty
  Private _handover_refno As String = String.Empty
  Private _request_sysno As String = String.Empty
  Private _request_refno As String = String.Empty
  Private _itemprovider_code As String = String.Empty
  Private _itemprovider_desc As String = String.Empty
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty

  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty

#End Region

#Region "Private Variables (Handover Item Detail) "

  Private _sequence As Integer = 0
  Private _item_code As String = String.Empty
  Private _item_description As String = String.Empty
  Private _item_remark As String = String.Empty
  Private _item_Info As String = String.Empty
  Private _quantity As Integer = 0
  Private _itemdetail_status As String = String.Empty
  Private _itemdetail_status_desc As String = String.Empty
  Private _status_date As String = String.Empty
  Private _status_remark As String = String.Empty

#End Region

#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

  Private _employee_id As String = String.Empty
  Private _employee_name As String = String.Empty
  Private _reportingto_id As String = String.Empty
  Private _reportingto_name As String = String.Empty
  Private _hod_id As String = String.Empty
  Private _hod_name As String = String.Empty

  Private _handoveritem_detail As List(Of HandoverItem)

#End Region

#Region "Public Properties (Handover Item Head)"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Handover_SysNo() As String
    Get
      Return _handover_sysno
    End Get
    Set(ByVal rStrValue As String)
      _handover_sysno = rStrValue
    End Set
  End Property

  Public Property Handover_RefNo() As String
    Get
      Return _handover_refno
    End Get
    Set(ByVal rStrValue As String)
      _handover_refno = rStrValue
    End Set
  End Property

  Public Property Request_SysNo() As String
    Get
      Return _request_sysno
    End Get
    Set(ByVal rStrValue As String)
      _request_sysno = rStrValue
    End Set
  End Property

  Public Property Request_RefNo() As String
    Get
      Return _request_refno
    End Get
    Set(ByVal rStrValue As String)
      _request_refno = rStrValue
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

  Public Property ItemProvider_Desc() As String
    Get
      Return _itemprovider_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemprovider_desc = rStrValue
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

#Region "Public Properties (Handover Item Detail)"
  Public Property Sequence() As Integer
    Get
      Return _sequence
    End Get
    Set(ByVal rIntValue As Integer)
      _sequence = rIntValue
    End Set
  End Property

  Public Property Item_Code() As String
    Get
      Return _item_code
    End Get
    Set(ByVal rStrValue As String)
      _item_code = rStrValue
    End Set
  End Property

  Public Property Item_Description() As String
    Get
      Return _item_description
    End Get
    Set(ByVal rStrValue As String)
      _item_description = rStrValue
    End Set
  End Property

  Public Property Quantity() As Integer
    Get
      Return _quantity
    End Get
    Set(ByVal rIntValue As Integer)
      _quantity = rIntValue
    End Set
  End Property

  Public Property ItemDetail_Status() As String
    Get
      Return _itemdetail_status
    End Get
    Set(ByVal rStrValue As String)
      _itemdetail_status = rStrValue
    End Set
  End Property

  Public Property ItemDetail_Status_Desc() As String
    Get
      Return _itemdetail_status_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemdetail_status_desc = rStrValue
    End Set
  End Property

  Public Property Status_Date() As String
    Get
      Return _status_date
    End Get
    Set(ByVal rStrValue As String)
      _status_date = rStrValue
    End Set
  End Property

  Public Property Status_Remark() As String
    Get
      Return _status_remark
    End Get
    Set(ByVal rStrValue As String)
      _status_remark = rStrValue
    End Set
  End Property

  Public Property Item_Remark() As String
    Get
      Return _item_remark
    End Get
    Set(ByVal rStrValue As String)
      _item_remark = rStrValue
    End Set
  End Property

  Public Property Item_Info() As String
    Get
      Return _item_Info
    End Get
    Set(ByVal rStrValue As String)
      _item_Info = rStrValue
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

  Public Property Employee_ID() As String
    Get
      Return _employee_id
    End Get
    Set(ByVal rStrValue As String)
      _employee_id = rStrValue
    End Set
  End Property

  Public Property Employee_Name() As String
    Get
      Return _employee_name
    End Get
    Set(ByVal rStrValue As String)
      _employee_name = rStrValue
    End Set
  End Property

  Public Property ReportingTo_ID() As String
    Get
      Return _reportingto_id
    End Get
    Set(ByVal rStrValue As String)
      _reportingto_id = rStrValue
    End Set
  End Property

  Public Property ReportingTo_Name() As String
    Get
      Return _reportingto_name
    End Get
    Set(ByVal rStrValue As String)
      _reportingto_name = rStrValue
    End Set
  End Property

  Public Property HOD_ID() As String
    Get
      Return _hod_id
    End Get
    Set(ByVal rStrValue As String)
      _hod_id = rStrValue
    End Set
  End Property

  Public Property HOD_Name() As String
    Get
      Return _hod_name
    End Get
    Set(ByVal rStrValue As String)
      _hod_name = rStrValue
    End Set
  End Property

  Public Property HandoverItem_Detail() As List(Of HandoverItem)
    Get
      Return _handoveritem_detail
    End Get
    Set(ByVal rObjValue As List(Of HandoverItem))
      _handoveritem_detail = rObjValue
    End Set
  End Property

#End Region

End Class
