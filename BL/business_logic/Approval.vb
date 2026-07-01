Imports Microsoft.VisualBasic

Public Class Approval

#Region "Constructors"

  Public Sub New()

  End Sub

  Public Sub New(ByVal rStrSystemDescription As String)
    Me._system_description = rStrSystemDescription
  End Sub

#End Region

#Region "Private Variables (Approval)"

  Private _unikey As Long = 0
  Private _company_code As String = String.Empty

  Private _user_id As String = String.Empty
  Private _user_name As String = String.Empty
  Private _emp_id As String = String.Empty
  Private _emp_name As String = String.Empty
  Private _system_code As String = String.Empty
  Private _system_companyname As String = String.Empty
  Private _system_description As String = String.Empty
  Private _system_owner As String = String.Empty
  Private _request_type As String = String.Empty
  Private _request_type_desc As String = String.Empty
  Private _request_category As String = String.Empty
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _navigate_url As String = String.Empty
  Private _user_type As String = String.Empty

  Private _request_id As String = String.Empty
  Private _request_sys_no As String = String.Empty
  Private _request_by As String = String.Empty
  Private _onbehalf_by As String = String.Empty

  Private _approval_condition_code As String = String.Empty
  Private _approval_condition_description As String = String.Empty
  Private _approver1_id As String = String.Empty
  Private _approver2_id As String = String.Empty
  Private _delegatee1_id As String = String.Empty
  Private _delegatee2_id As String = String.Empty
  Private _hodapprover_id As String = String.Empty
  Private _hoddelegatee_id As String = String.Empty

  Private _lastmodified_date As String = String.Empty
  Private _lastmodified_by As String = String.Empty
  Private _lastmodified_byname As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_byname As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _creation_date_data As Date = Date.Now

#End Region

#Region "Private Variables(PRApproval)"
  Private _handover_sys_no As String = String.Empty
  Private _handover_form As String = String.Empty
  Private _item As String = String.Empty
  Private _item_info As String = String.Empty
  Private _item_list As String = String.Empty
#End Region

#Region "Private Variables (History) "
  Private _approver1_by As String = String.Empty
  Private _approver1_byname As String = String.Empty
  Private _approver1_date As String = String.Empty
  Private _approver1_remark As String = String.Empty
  Private _approver2_by As String = String.Empty
  Private _approver2_byname As String = String.Empty
  Private _approver2_date As String = String.Empty
  Private _approver2_remark As String = String.Empty
  Private _hodapprover_by As String = String.Empty
  Private _hodapprover_byname As String = String.Empty
  Private _hodapprover_date As String = String.Empty
  Private _hodapprover_remark As String = String.Empty

  Private _notsent_count As Integer = 0
  Private _pending_count As Integer = 0
  Private _rejected_count As Integer = 0
#End Region

#Region "Private Variables (Delegation)"

  Private _approver_id As String = String.Empty
  Private _approver_name As String = String.Empty
  Private _delegatee_id As String = String.Empty
  Private _delegatee_name As String = String.Empty
  Private _delegatee_email As String = String.Empty
  Private _delegate_period_from As String = String.Empty
  Private _delegate_period_to As String = String.Empty 

#End Region

#Region "Private Variables (Request Action)"

  Private _action_code As String = String.Empty
  Private _action_date As String = String.Empty
  Private _action_by As String = String.Empty
  Private _action_byname As String = String.Empty
  Private _action_description As String = String.Empty
  Private _action_remarks As String = String.Empty
  Private _previous_status As String = String.Empty
  Private _next_status As String = String.Empty

#End Region

#Region "Private Variables (Request Form)"
  Private _file_name As String = String.Empty
  Private _file_content As Byte() = Nothing
  Private _content_type As String = String.Empty
#End Region

#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
  Private _provider_comment_count As Integer = 0

#End Region

#Region "Public Properties (Approval)"

  Public Property Unikey() As Long
    Get
      Return _unikey
    End Get
    Set(ByVal rLngValue As Long)
      _unikey = rLngValue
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

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal rStrValue As String)
      _user_id = rStrValue
    End Set
  End Property

  Public Property User_Name() As String
    Get
      Return _user_name
    End Get
    Set(ByVal rStrValue As String)
      _user_name = rStrValue
    End Set
  End Property

  Public Property Emp_ID() As String
    Get
      Return _emp_id
    End Get
    Set(ByVal rStrValue As String)
      _emp_id = rStrValue
    End Set
  End Property

  Public Property Emp_Name() As String
    Get
      Return _emp_name
    End Get
    Set(ByVal rStrValue As String)
      _emp_name = rStrValue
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

  Public Property System_CompanyName() As String
    Get
      Return _system_companyname
    End Get
    Set(ByVal rStrValue As String)
      _system_companyname = rStrValue
    End Set
  End Property

  Public Property System_Description() As String
    Get
      Return _system_description
    End Get
    Set(ByVal rStrValue As String)
      _system_description = rStrValue
    End Set
  End Property


  Public Property System_Owner() As String
    Get
      Return _system_owner
    End Get
    Set(ByVal rStrValue As String)
      _system_owner = rStrValue
    End Set
  End Property

  Public Property Request_Type() As String
    Get
      Return _request_type
    End Get
    Set(ByVal rStrValue As String)
      _request_type = rStrValue
    End Set
  End Property

  Public Property Request_Type_Desc() As String
    Get
      Return _request_type_desc
    End Get
    Set(ByVal rStrValue As String)
      _request_type_desc = rStrValue
    End Set
  End Property

  Public Property Request_Category() As String
    Get
      Return _request_category
    End Get
    Set(ByVal rStrValue As String)
      _request_category = rStrValue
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

  Public Property Navigate_Url() As String
    Get
      Return _navigate_url
    End Get
    Set(ByVal rStrValue As String)
      _navigate_url = rStrValue
    End Set
  End Property

  Public Property User_Type() As String
    Get
      Return _user_type
    End Get
    Set(ByVal rStrValue As String)
      _user_type = rStrValue
    End Set
  End Property

  Public Property Request_ID() As String
    Get
      Return _request_id
    End Get
    Set(ByVal rStrValue As String)
      _request_id = rStrValue
    End Set
  End Property

  Public Property Request_Sys_No() As String
    Get
      Return _request_sys_no
    End Get
    Set(ByVal rStrValue As String)
      _request_sys_no = rStrValue
    End Set
  End Property

  Public Property Request_By() As String
    Get
      Return _request_by
    End Get
    Set(ByVal rStrValue As String)
      _request_by = rStrValue
    End Set
  End Property

  Public Property OnBehalf_By() As String
    Get
      Return _onbehalf_by
    End Get
    Set(ByVal rStrValue As String)
      _onbehalf_by = rStrValue
    End Set
  End Property

  Public Property Approval_Condition_Code() As String
    Get
      Return _approval_condition_code
    End Get
    Set(ByVal rStrValue As String)
      _approval_condition_code = rStrValue
    End Set
  End Property

  Public Property Approval_Condition_Description() As String
    Get
      Return _approval_condition_description
    End Get
    Set(ByVal rStrValue As String)
      _approval_condition_description = rStrValue
    End Set
  End Property

  Public Property Approver1_ID() As String
    Get
      Return _approver1_id
    End Get
    Set(ByVal rStrValue As String)
      _approver1_id = rStrValue
    End Set
  End Property

  Public Property Approver2_ID() As String
    Get
      Return _approver2_id
    End Get
    Set(ByVal rStrValue As String)
      _approver2_id = rStrValue
    End Set
  End Property

  Public Property Delegatee1_ID() As String
    Get
      Return _delegatee1_id
    End Get
    Set(ByVal rStrValue As String)
      _delegatee1_id = rStrValue
    End Set
  End Property

  Public Property Delegatee2_ID() As String
    Get
      Return _delegatee2_id
    End Get
    Set(ByVal rStrValue As String)
      _delegatee2_id = rStrValue
    End Set
  End Property

  Public Property HODApprover_ID() As String
    Get
      Return _hodapprover_id
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_id = rStrValue
    End Set
  End Property

  Public Property HODDelegatee_ID() As String
    Get
      Return _hoddelegatee_id
    End Get
    Set(ByVal rStrValue As String)
      _hoddelegatee_id = rStrValue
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

  Public Property Created_ByName() As String
    Get
      Return _created_byname
    End Get
    Set(ByVal rStrValue As String)
      _created_byname = rStrValue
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

  Public Property Creation_Date_Data() As Date
    Get
      Return _creation_date_data
    End Get
    Set(ByVal rStrValue As Date)
      _creation_date_data = rStrValue
    End Set
  End Property

  Public Property LastModified_By() As String
    Get
      Return _lastmodified_by
    End Get
    Set(ByVal rStrValue As String)
      _lastmodified_by = rStrValue
    End Set
  End Property

  Public Property LastModified_ByName() As String
    Get
      Return _lastmodified_byname
    End Get
    Set(ByVal rStrValue As String)
      _lastmodified_byname = rStrValue
    End Set
  End Property

  Public Property LastModified_Date() As String
    Get
      Return _lastmodified_date
    End Get
    Set(ByVal rStrValue As String)
      _lastmodified_date = rStrValue
    End Set
  End Property
#End Region

#Region "Public Properties (PR Approval)"
  Public Property Handover_SysNo() As String
    Get
      Return _handover_sys_no
    End Get
    Set(ByVal rStrValue As String)
      _handover_sys_no = rStrValue
    End Set
  End Property
  Public Property Handover_Form() As String
    Get
      Return _handover_form
    End Get
    Set(ByVal rStrValue As String)
      _handover_form = rStrValue
    End Set
  End Property
  Public Property Item() As String
    Get
      Return _item
    End Get
    Set(ByVal rStrValue As String)
      _item = rStrValue
    End Set
  End Property
  Public Property Item_Info() As String
    Get
      Return _item_info
    End Get
    Set(ByVal rStrValue As String)
      _item_info = rStrValue
    End Set
  End Property
  Public Property Item_List() As String
    Get
      Return _item_list
    End Get
    Set(ByVal rStrValue As String)
      _item_list = rStrValue
    End Set
  End Property
#End Region
#Region "Public Properties (History)"
  Public Property Approver1_By() As String
    Get
      Return _approver1_by
    End Get
    Set(ByVal rStrValue As String)
      _approver1_by = rStrValue
    End Set
  End Property

  Public Property Approver1_ByName() As String
    Get
      Return _approver1_byname
    End Get
    Set(ByVal rStrValue As String)
      _approver1_byname = rStrValue
    End Set
  End Property

  Public Property Approver1_Date() As String
    Get
      Return _approver1_date
    End Get
    Set(ByVal rStrValue As String)
      _approver1_date = rStrValue
    End Set
  End Property

  Public Property Approver1_Remark() As String
    Get
      Return _approver1_remark
    End Get
    Set(ByVal rStrValue As String)
      _approver1_remark = rStrValue
    End Set
  End Property

  Public Property Approver2_By() As String
    Get
      Return _approver2_by
    End Get
    Set(ByVal rStrValue As String)
      _approver2_by = rStrValue
    End Set
  End Property

  Public Property Approver2_ByName() As String
    Get
      Return _approver2_byname
    End Get
    Set(ByVal rStrValue As String)
      _approver2_byname = rStrValue
    End Set
  End Property

  Public Property Approver2_Date() As String
    Get
      Return _approver2_date
    End Get
    Set(ByVal rStrValue As String)
      _approver2_date = rStrValue
    End Set
  End Property

  Public Property Approver2_Remark() As String
    Get
      Return _approver2_remark
    End Get
    Set(ByVal rStrValue As String)
      _approver2_remark = rStrValue
    End Set
  End Property

  Public Property HODApprover_By() As String
    Get
      Return _hodapprover_by
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_by = rStrValue
    End Set
  End Property

  Public Property HODApprover_ByName() As String
    Get
      Return _hodapprover_byname
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_byname = rStrValue
    End Set
  End Property

  Public Property HODApprover_Date() As String
    Get
      Return _hodapprover_date
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_date = rStrValue
    End Set
  End Property

  Public Property HODApprover_Remark() As String
    Get
      Return _hodapprover_remark
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_remark = rStrValue
    End Set
  End Property

  Public Property NotSent_Count() As Integer
    Get
      Return _notsent_count
    End Get
    Set(ByVal rIntValue As Integer)
      _notsent_count = rIntValue
    End Set
  End Property

  Public Property Pending_Count() As Integer
    Get
      Return _pending_count
    End Get
    Set(ByVal rIntValue As Integer)
      _pending_count = rIntValue
    End Set
  End Property

  Public Property Rejected_Count() As Integer
    Get
      Return _rejected_count
    End Get
    Set(ByVal rIntValue As Integer)
      _rejected_count = rIntValue
    End Set
  End Property

#End Region

#Region "Public Properties (Delegation)"

  Public Property Approver_ID() As String
    Get
      Return _approver_id
    End Get
    Set(ByVal rStrValue As String)
      _approver_id = rStrValue
    End Set
  End Property

  Public Property Approver_Name() As String
    Get
      Return _approver_name
    End Get
    Set(ByVal rStrValue As String)
      _approver_name = rStrValue
    End Set
  End Property

  Public Property Delegatee_ID() As String
    Get
      Return _delegatee_id
    End Get
    Set(ByVal rStrValue As String)
      _delegatee_id = rStrValue
    End Set
  End Property

  Public Property Delegatee_Name() As String
    Get
      Return _delegatee_name
    End Get
    Set(ByVal rStrValue As String)
      _delegatee_name = rStrValue
    End Set
  End Property

  Public Property Delegatee_Email() As String
    Get
      Return _delegatee_email
    End Get
    Set(ByVal rStrValue As String)
      _delegatee_email = rStrValue
    End Set
  End Property

  Public Property Delegate_Period_From() As String
    Get
      Return _delegate_period_from
    End Get
    Set(ByVal rStrValue As String)
      _delegate_period_from = rStrValue
    End Set
  End Property

  Public Property Delegate_Period_To() As String
    Get
      Return _delegate_period_to
    End Get
    Set(ByVal rStrValue As String)
      _delegate_period_to = rStrValue
    End Set
  End Property
 

#End Region

#Region "Public Properties (Request Action)"

  Public Property Action_Code() As String
    Get
      Return _action_code
    End Get
    Set(ByVal rStrValue As String)
      _action_code = rStrValue
    End Set
  End Property

  Public Property Action_Date() As String
    Get
      Return _action_date
    End Get
    Set(ByVal rStrValue As String)
      _action_date = rStrValue
    End Set
  End Property

  Public Property Action_By() As String
    Get
      Return _action_by
    End Get
    Set(ByVal rStrValue As String)
      _action_by = rStrValue
    End Set
  End Property

  Public Property Action_ByName() As String
    Get
      Return _action_byname
    End Get
    Set(ByVal rStrValue As String)
      _action_byname = rStrValue
    End Set
  End Property

  Public Property Action_Description() As String
    Get
      Return _action_description
    End Get
    Set(ByVal rStrValue As String)
      _action_description = rStrValue
    End Set
  End Property

  Public Property Action_Remarks() As String
    Get
      Return _action_remarks
    End Get
    Set(ByVal rStrValue As String)
      _action_remarks = rStrValue
    End Set
  End Property

  Public Property Previous_Status() As String
    Get
      Return _previous_status
    End Get
    Set(ByVal rStrValue As String)
      _previous_status = rStrValue
    End Set
  End Property

  Public Property Next_Status() As String
    Get
      Return _next_status
    End Get
    Set(ByVal rStrValue As String)
      _next_status = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Request Form)"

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

  Public Property Provider_Comment_Count() As String
    Get
      Return _provider_comment_count
    End Get

    Set(ByVal rStrValue As String)
      _provider_comment_count = rStrValue
    End Set
  End Property


#End Region

End Class
