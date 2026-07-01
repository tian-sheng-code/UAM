Imports Microsoft.VisualBasic

<Serializable> Public Class HDP
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "HDP"
    User_ID = "0"
  End Sub

#End Region

#Region "Private Variables (User)"

  Private _department_id As Integer = 1
  Private _department_desc As String = String.Empty
  Private _subdepartment_id As Integer = 0
  Private _subdepartment_desc As String = String.Empty
  Private _job_title As String = String.Empty
  Private _mobile_no As String = String.Empty
  Private _contact_no As String = String.Empty
  Private _location_id As Integer = 1
  Private _location_desc As String = String.Empty
  Private _ip_address As String = String.Empty

  Private _requester_desc As String = String.Empty

  Private _status_user As Boolean = False
  Private _status_user_desc As String = String.Empty
  Private _is_technician As Boolean = False

#End Region

#Region "Private Variables (Role)"

  Private _role_id As Integer = 0
  Private _role_name As String = String.Empty
  Private _role_desc As String = String.Empty
  Private _role_remark As String = String.Empty

  Private _role_request_view As Boolean = False
  Private _role_request_add As Boolean = False
  Private _role_request_edit As Boolean = False
  Private _role_request_delete As Boolean = False

  Private _role_solution_view As Boolean = False
  Private _role_solution_add As Boolean = False
  Private _role_solution_edit As Boolean = False
  Private _role_solution_delete As Boolean = False

  Private _role_report_view As Boolean = False
  Private _role_report_add As Boolean = False
  Private _role_report_edit As Boolean = False
  Private _role_report_delete As Boolean = False

  Private _role_technician_view As String = String.Empty
  Private _role_global_view As Boolean = False
  Private _role_coordinator As Boolean = False

#End Region

#Region "Private Variables (Group)"
  Private _group_id As Integer = 0
  Private _group_name As String = String.Empty
  Private _group_desc As String = String.Empty

#End Region

#Region "Public Properties (User)"

  Public Property Department_ID() As Integer
    Get
      Return _department_id
    End Get
    Set(ByVal rIntValue As Integer)
      _department_id = rIntValue
    End Set
  End Property

  Public Property Department_Desc() As String
    Get
      Return _department_desc
    End Get
    Set(ByVal rStrValue As String)
      _department_desc = rStrValue
    End Set
  End Property

  Public Property SubDepartment_ID() As Integer
    Get
      Return _subdepartment_id
    End Get
    Set(ByVal rIntValue As Integer)
      _subdepartment_id = rIntValue
    End Set
  End Property

  Public Property SubDepartment_Desc() As String
    Get
      Return _subdepartment_desc
    End Get
    Set(ByVal rStrValue As String)
      _subdepartment_desc = rStrValue
    End Set
  End Property

  Public Property Job_Title() As String
    Get
      Return _job_title
    End Get
    Set(ByVal rStrValue As String)
      _job_title = rStrValue
    End Set
  End Property

  Public Property Mobile_No() As String
    Get
      Return _mobile_no
    End Get
    Set(ByVal rStrValue As String)
      _mobile_no = rStrValue
    End Set
  End Property

  Public Property Contact_No() As String
    Get
      Return _contact_no
    End Get
    Set(ByVal rStrValue As String)
      _contact_no = rStrValue
    End Set
  End Property

  Public Property Location_ID() As Integer
    Get
      Return _location_id
    End Get
    Set(ByVal rIntValue As Integer)
      _location_id = rIntValue
    End Set
  End Property

  Public Property Location_Desc() As String
    Get
      Return _location_desc
    End Get
    Set(ByVal rStrValue As String)
      _location_desc = rStrValue
    End Set
  End Property

  Public Property IP_Address() As String
    Get
      Return _ip_address
    End Get
    Set(ByVal rStrValue As String)
      _ip_address = rStrValue
    End Set
  End Property

  Public Property Requester_Desc() As String
    Get
      Return _requester_desc
    End Get
    Set(ByVal rStrValue As String)
      _requester_desc = rStrValue
    End Set
  End Property

  Public Property Status_User() As Boolean
    Get
      Return _status_user
    End Get
    Set(ByVal rBlnValue As Boolean)
      _status_user = rBlnValue
    End Set
  End Property

  Public Property Status_User_Desc() As String
    Get
      Return _status_user_desc
    End Get
    Set(ByVal rStrValue As String)
      _status_user_desc = rStrValue
    End Set
  End Property

  Public Overrides Property Status As String
    Get
      If Status_User Then Return GeneralManager.GetStatusActive
      Return GeneralManager.GetStatusInactive
    End Get
    Set(value As String)
      Status_User = (value.ToUpper() = GeneralManager.GetStatusActive.ToUpper())
    End Set
  End Property

  Public Overrides Property Status_Desc As String
    Get
      If Status_User Then Return "Active"
      Return "Inactive"
    End Get
    Set(value As String)
      Status_User = (value.ToUpper() = "Active".ToUpper())
    End Set
  End Property

  Public Property Is_Technician As Boolean
    Get
      Return _is_technician
    End Get
    Set(rBlnValue As Boolean)
      _is_technician = rBlnValue
    End Set
  End Property

  Public Property Employee_Group As String = String.Empty

  Public Overrides Property User_Login_ID As String
    Get
      If _user_login_id = "" Then Return Employee_ID
      Return _user_login_id
    End Get
    Set(rStrValue As String)
      _user_login_id = rStrValue
    End Set
  End Property

  Public Overrides ReadOnly Property Approval_Form As String
    Get
      Return System_ID & IIf(Is_Technician, "T", "") & "_APPROVALFORM"
    End Get
  End Property

#End Region

#Region "Public Properties (Role)"


  Public Property Role_ID() As Integer
    Get
      Return _role_id
    End Get
    Set(ByVal rIntValue As Integer)
      _role_id = rIntValue
    End Set
  End Property

  Public Property Role_Name() As String
    Get
      Return _role_name
    End Get
    Set(ByVal rStrValue As String)
      _role_name = rStrValue
    End Set
  End Property

  Public Property Role_Desc() As String
        Get
            Return _role_desc
        End Get
        Set(ByVal rStrValue As String)
            _role_desc = rStrValue
        End Set
    End Property

  Public Property Role_Remark() As String
        Get
            Return _role_remark
        End Get
        Set(ByVal rStrValue As String)
            _role_remark = rStrValue
        End Set
    End Property

  Public Property Role_Request_View() As Boolean
    Get
      Return _role_request_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_request_view = rBlnValue
    End Set
  End Property

  Public Property Role_Request_Add() As Boolean
    Get
      Return _role_request_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_request_add = rBlnValue
    End Set
  End Property

  Public Property Role_Request_Edit() As Boolean
    Get
      Return _role_request_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_request_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Request_Delete() As Boolean
    Get
      Return _role_request_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_request_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Solution_View() As Boolean
    Get
      Return _role_solution_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_solution_view = rBlnValue
    End Set
  End Property

  Public Property Role_Solution_Add() As Boolean
    Get
      Return _role_solution_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_solution_add = rBlnValue
    End Set
  End Property

  Public Property Role_Solution_Edit() As Boolean
    Get
      Return _role_solution_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_solution_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Solution_Delete() As Boolean
    Get
      Return _role_solution_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_solution_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Report_View() As Boolean
    Get
      Return _role_report_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_report_view = rBlnValue
    End Set
  End Property

  Public Property Role_Report_Add() As Boolean
    Get
      Return _role_report_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_report_add = rBlnValue
    End Set
  End Property

  Public Property Role_Report_Edit() As Boolean
    Get
      Return _role_report_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_report_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Report_Delete() As Boolean
    Get
      Return _role_report_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_report_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Technician_View() As String
    Get
      Return _role_technician_view
    End Get
    Set(ByVal rStrValue As String)
      _role_technician_view = rStrValue
    End Set
  End Property

  Public Property Role_Global_View() As Boolean
    Get
      Return _role_global_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_global_view = rBlnValue
    End Set
  End Property

  Public Property Role_Coordinator() As Boolean
    Get
      Return _role_coordinator
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_coordinator = rBlnValue
    End Set
  End Property


#End Region

#Region "Public Properties (Group)"

  Public Property Group_ID() As Integer
    Get
      Return _group_id
    End Get
    Set(ByVal rIntValue As Integer)
      _group_id = rIntValue
    End Set
  End Property

  Public Property Group_Name() As String
    Get
      Return _group_name
    End Get
    Set(ByVal rStrValue As String)
      _group_name = rStrValue
    End Set
  End Property

  Public Property Group_Desc() As String
    Get
      Return _group_desc
    End Get
    Set(ByVal rStrValue As String)
      _group_desc = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Optional Field)"

    Public Property Employee_Group_Exists() As Boolean = False
  Public Property Old_UserID As Integer = 0

#End Region

End Class
