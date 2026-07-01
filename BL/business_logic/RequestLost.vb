Imports System.Collections.Generic
<Serializable()> _
Public Class RequestLost

#Region "Private Variables Properties"
  Private _company_code As String = String.Empty
  Private _lost_sysno As String = String.Empty
  Private _request_sysno As String = String.Empty
  Private _handover_sysno As String = String.Empty
  Private _sequence As String = String.Empty

  Private _emp_id As String = String.Empty
  Private _emp_name As String = String.Empty

  Private _item_code As String = String.Empty
  Private _item_desc As String = String.Empty
  Private _item_SysNo As String = String.Empty
  Private _item_detail As String = String.Empty

  Private _item_status As String = String.Empty
  Private _item_status_desc As String = String.Empty
  Private _item_status_date As String = String.Empty
  Private _item_status_remarks As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _replacement_required As String = String.Empty
  Private _replacement_required_desc As String = String.Empty

#End Region

#Region "Private Variables Properties (Supporting)"
  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
#End Region

#Region "Public Properties"
  Public Property Company_Code As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Lost_SysNo As String
    Get
      Return _lost_sysno
    End Get
    Set(ByVal rStrValue As String)
      _lost_sysno = rStrValue
    End Set
  End Property

  Public Property Request_SysNo As String
    Get
      Return _request_sysno
    End Get
    Set(ByVal rStrValue As String)
      _request_sysno = rStrValue
    End Set
  End Property

  Public Property Handover_SysNo As String
    Get
      Return _handover_sysno
    End Get
    Set(ByVal rStrValue As String)
      _handover_sysno = rStrValue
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

  Public Property Item_Code As String
    Get
      Return _item_code
    End Get
    Set(ByVal rStrValue As String)
      _item_code = rStrValue
    End Set
  End Property

  Public Property Item_Desc As String
    Get
      Return _item_desc
    End Get
    Set(ByVal rStrValue As String)
      _item_desc = rStrValue
    End Set
  End Property

  Public Property Item_SysNo As String
    Get
      Return _item_SysNo
    End Get
    Set(ByVal rStrValue As String)
      _item_SysNo = rStrValue
    End Set
  End Property

  Public Property Item_Detail As String
    Get
      Return _item_detail
    End Get
    Set(ByVal rStrValue As String)
      _item_detail = rStrValue
    End Set
  End Property


  Public Property ItemStatus_Code As String
    Get
      Return _item_status
    End Get
    Set(ByVal rStrValue As String)
      _item_status = rStrValue
    End Set
  End Property

  Public Property ItemStatus_Desc As String
    Get
      Return _item_status_desc
    End Get
    Set(ByVal rStrValue As String)
      _item_status_desc = rStrValue
    End Set
  End Property


  Public Property ItemStatus_Date As String
    Get
      Return _item_status_date
    End Get
    Set(ByVal rStrValue As String)
      _item_status_date = rStrValue
    End Set
  End Property


  Public Property ItemStatus_Remarks As String
    Get
      Return _item_status_remarks
    End Get
    Set(ByVal rStrValue As String)
      _item_status_remarks = rStrValue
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

  Public Property Replacement_Required As String
    Get
      Return _replacement_required
    End Get
    Set(ByVal rStrValue As String)
      _replacement_required = rStrValue
    End Set
  End Property

  Public Property Replacement_Required_Desc As String
    Get
      Return _replacement_required_desc
    End Get
    Set(ByVal rStrValue As String)
      _replacement_required_desc = rStrValue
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
