Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class Standard3
  Inherits StandardUser

#Region "Constructors"

  Public Sub New()
    System_ID = "STANDARD3"
  End Sub

#End Region

#Region "Private Variables (Linked tables)"
  Private _user_group_list As List(Of UserGroup) = New List(Of UserGroup)()

  Private _user_site_list As List(Of UserSite) = New List(Of UserSite)()
  Private _user_compgroup_list As List(Of UserCompGroup) = New List(Of UserCompGroup)()
  Private _user_assetgroup_list As List(Of UserAssetGroup) = New List(Of UserAssetGroup)()
  Private _user_itemgroup_list As List(Of UserItemGroup) = New List(Of UserItemGroup)()

  Private _user_assetcategory_list As List(Of UserAssetCategory) = New List(Of UserAssetCategory)()
  Private _user_location_list As List(Of UserLocation) = New List(Of UserLocation)()

  Private _user_company_list As List(Of UserCompany) = New List(Of UserCompany)()
#End Region

#Region "Private Variables (User Head)"

  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty
  Private _job_title As String = String.Empty
  Private _mobile_no As String = String.Empty
  Private _dept_appover_emp_id As String = String.Empty

  Private _department_id As String = String.Empty
  Private _company_id As String = String.Empty
  Private _is_all_groups As String = String.Empty
  Private _is_all_assetcategories As String = String.Empty
  Private _is_all_locations As String = String.Empty

  Private _is_all_companies As String = String.Empty

  Private _is_active As Boolean = False
  Private _status_desc As String = String.Empty
#End Region

#Region "Private Variables (Optional Field)"

  Private _department_code_exists As Boolean = True
  Private _job_title_exists As Boolean = True
  Private _mobile_no_exists As Boolean = True
  Private _email_authentication_exists As Boolean = True
  Private _culture_code_exists As Boolean = True
  Private _empcompany_code_exists As Boolean = True
  Private _dept_approver_emp_id_exists As Boolean = True
  Private _company_code_exists As Boolean = True

  Private _department_id_exists As Boolean = True
  Private _company_id_exists As Boolean = True
  Private _is_all_groups_exists As Boolean = True
  Private _is_all_assetcategories_exists As Boolean = True
  Private _is_all_locations_exists As Boolean = True
  Private _is_all_companies_exists As Boolean = True

  Private _user_site_exists As Boolean = True

  Private _user_compgroup_exists As Boolean = True
  Private _user_assetgroup_exists As Boolean = True
  Private _user_itemgroup_exists As Boolean = True
  Private _user_assetcategory_exists As Boolean = True
  Private _user_location_exists As Boolean = True
  Private _user_company_exists As Boolean = True
#End Region

#Region "Public Properties (User Head)"


  Public Property Department_Code() As String
    Get
      Return _department_code
    End Get
    Set(rStrValue As String)
      _department_code = rStrValue
    End Set
  End Property

  Public Property Department_Desc() As String
    Get
      Return _department_desc
    End Get
    Set(rStrValue As String)
      _department_desc = rStrValue
    End Set
  End Property

  Public Property Job_Title() As String
    Get
      Return _job_title
    End Get
    Set(rStrValue As String)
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

  Public Property Dept_Approver_Emp_ID() As String
    Get
      Return _dept_appover_emp_id
    End Get
    Set(ByVal rStrValue As String)
      _dept_appover_emp_id = rStrValue
    End Set
  End Property

  Public Property Department_ID() As String
    Get
      Return _department_id
    End Get
    Set(ByVal rStrValue As String)
      _department_id = rStrValue
    End Set
  End Property

  Public Property Company_ID() As String
    Get
      Return _company_id
    End Get
    Set(ByVal rStrValue As String)
      _company_id = rStrValue
    End Set
  End Property


  Public Property Is_All_Groups() As String
    Get
      Return _is_all_groups
    End Get
    Set(ByVal rStrValue As String)
      _is_all_groups = rStrValue
    End Set
  End Property


  Public Property Is_All_AssetCategories() As String
    Get
      Return _is_all_assetcategories
    End Get
    Set(ByVal rStrValue As String)
      _is_all_assetcategories = rStrValue
    End Set
  End Property


  Public Property Is_All_Locations() As String
    Get
      Return _is_all_locations
    End Get
    Set(ByVal rStrValue As String)
      _is_all_locations = rStrValue
    End Set
  End Property

  Public Property Is_All_Companies() As String
    Get
      Return _is_all_companies
    End Get
    Set(ByVal rStrValue As String)
      _is_all_companies = rStrValue
    End Set
  End Property

  Public Property Is_Active() As Boolean
    Get
      Return _is_active
    End Get

    Set(ByVal rBlnValue As Boolean)
      _is_active = rBlnValue
    End Set
  End Property


#End Region

#Region "Public Properties (Optional Field)"


  Public Property Department_Code_Exists() As Boolean
    Get
      Return _department_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _department_code_exists = rBlnValue
    End Set
  End Property

  Public Property Job_Title_Exists() As Boolean
    Get
      Return _job_title_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _job_title_exists = rBlnValue
    End Set
  End Property

  Public Property Mobile_No_Exists() As Boolean
    Get
      Return _mobile_no_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _mobile_no_exists = rBlnValue
    End Set
  End Property


  Public Property Culture_Code_Exists() As Boolean
    Get
      Return _culture_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _culture_code_exists = rBlnValue
    End Set
  End Property

  Public Property EmpCompany_Code_Exists() As Boolean
    Get
      Return _empcompany_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _empcompany_code_exists = rBlnValue
    End Set
  End Property

  Public Property Dept_Approver_Emp_ID_Exists() As Boolean
    Get
      Return _dept_approver_emp_id_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _dept_approver_emp_id_exists = rBlnValue
    End Set
  End Property

  Public Property Company_Code_Exists() As Boolean
    Get
      Return _company_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _company_code_exists = rBlnValue
    End Set
  End Property



  Public Property Department_ID_Exists() As Boolean
    Get
      Return _department_id_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _department_id_exists = rBlnValue
    End Set
  End Property

  Public Property Company_ID_Exists() As Boolean
    Get
      Return _company_id_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _company_id_exists = rBlnValue
    End Set
  End Property

  Public Property Is_All_Groups_Exists() As Boolean
    Get
      Return _is_all_groups_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _is_all_groups_exists = rBlnValue
    End Set
  End Property

  Public Property Is_All_AssetCategories_Exists() As Boolean
    Get
      Return _is_all_assetcategories_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _is_all_assetcategories_exists = rBlnValue
    End Set
  End Property

  Public Property Is_All_Locations_Exists() As Boolean
    Get
      Return _is_all_locations_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _is_all_locations_exists = rBlnValue
    End Set
  End Property

  Public Property Is_All_Companies_Exists() As Boolean
    Get
      Return _is_all_companies_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _is_all_companies_exists = rBlnValue
    End Set
  End Property

  Public Property User_Site_Exists() As Boolean
    Get
      Return _user_site_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_site_exists = rBlnValue
    End Set
  End Property

  Public Property User_CompGroup_Exists() As Boolean
    Get
      Return _user_compgroup_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_compgroup_exists = rBlnValue
    End Set
  End Property

  Public Property User_AssetGroup_Exists() As Boolean
    Get
      Return _user_assetgroup_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_assetgroup_exists = rBlnValue
    End Set
  End Property


  Public Property User_ItemGroup_Exists() As Boolean
    Get
      Return _user_itemgroup_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_itemgroup_exists = rBlnValue
    End Set
  End Property


  Public Property User_AssetCategory_Exists() As Boolean
    Get
      Return _user_assetcategory_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_assetcategory_exists = rBlnValue
    End Set
  End Property


  Public Property User_Location_Exists() As Boolean
    Get
      Return _user_location_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_location_exists = rBlnValue
    End Set
  End Property


  Public Property User_Company_Exists() As Boolean
    Get
      Return _user_company_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _user_company_exists = rBlnValue
    End Set
  End Property

#End Region


#Region "Internal Classes"
  <Serializable> Class UserGroup
    Private _account_role_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
        Private _active_until As String = String.Empty
        Private _remark As String = String.Empty
        Private _is_active As Boolean = False

        Public Property Account_Role_ID As String
            Get
                Return _account_role_id
            End Get
            Set(value As String)
                _account_role_id = value
            End Set
        End Property

        Public Property Remark As String
            Get
                Return _remark
            End Get
            Set(value As String)
                _remark = value
            End Set
        End Property

        Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class


  <Serializable> Class UserSite
    Private _account_site_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False

    Public Property Account_Site_ID As String
      Get
        Return _account_site_id
      End Get
      Set(value As String)
        _account_site_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class

  <Serializable> Class UserCompGroup
    Private _account_compgroup_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False

    Public Property Account_CompGroup_ID As String
      Get
        Return _account_compgroup_id
      End Get
      Set(value As String)
        _account_compgroup_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class

  <Serializable> Class UserAssetGroup
    Private _account_assetgroup_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False

    Public Property Account_AssetGroup_ID As String
      Get
        Return _account_assetgroup_id
      End Get
      Set(value As String)
        _account_assetgroup_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class

  <Serializable> Class UserItemGroup
    Private _account_itemgroup_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False

    Public Property Account_ItemGroup_ID As String
      Get
        Return _account_itemgroup_id
      End Get
      Set(value As String)
        _account_itemgroup_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class

  <Serializable> Class UserAssetCategory
    Private _account_assetcategory_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False

    Public Property Account_AssetCategory_ID As String
      Get
        Return _account_assetcategory_id
      End Get
      Set(value As String)
        _account_assetcategory_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class

  <Serializable> Class UserLocation
    Private _account_location_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _parent_id As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False
    Private _location_value As String = String.Empty

    Public Property Account_Location_ID As String
      Get
        Return _account_location_id
      End Get
      Set(value As String)
        _account_location_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property Parent_ID As String
      Get
        Return _parent_id
      End Get
      Set(value As String)
        _parent_id = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property


    Public Property Location_Value() As String
      Get
        Return _location_value
      End Get

      Set(ByVal rStrValue As String)
        _location_value = rStrValue
      End Set
    End Property


  End Class


  <Serializable> Class UserCompany
    Private _account_itemcompany_id As String = String.Empty
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _companycode As String = String.Empty
    Private _group As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty
    Private _is_active As Boolean = False

    Public Property Account_ItemCompany_ID As String
      Get
        Return _account_itemcompany_id
      End Get
      Set(value As String)
        _account_itemcompany_id = value
      End Set
    End Property

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
      End Set
    End Property

    Public Property CompanyCode As String
      Get
        Return _companycode
      End Get
      Set(value As String)
        _companycode = value
      End Set
    End Property
    Public Property Group As String
      Get
        Return _group
      End Get
      Set(value As String)
        _group = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

    Public Property Is_Active() As Boolean
      Get
        Return _is_active
      End Get

      Set(ByVal rBlnValue As Boolean)
        _is_active = rBlnValue
      End Set
    End Property
  End Class


#End Region

#Region "Public Properties (Linked tables)"
  Public Property UserGroupList As List(Of UserGroup)
    Get
      Return _user_group_list
    End Get
    Set(value As List(Of UserGroup))
      _user_group_list = value
    End Set
  End Property

  Public Property UserSiteList As List(Of UserSite)
    Get
      Return _user_site_list
    End Get
    Set(value As List(Of UserSite))
      _user_site_list = value
    End Set
  End Property


  Public Property UserCompGroupList As List(Of UserCompGroup)
    Get
      Return _user_compgroup_list
    End Get
    Set(value As List(Of UserCompGroup))
      _user_compgroup_list = value
    End Set
  End Property


  Public Property UserAssetGroupList As List(Of UserAssetGroup)
    Get
      Return _user_assetgroup_list
    End Get
    Set(value As List(Of UserAssetGroup))
      _user_assetgroup_list = value
    End Set
  End Property


  Public Property UserItemGroupList As List(Of UserItemGroup)
    Get
      Return _user_itemgroup_list
    End Get
    Set(value As List(Of UserItemGroup))
      _user_itemgroup_list = value
    End Set
  End Property

  Public Property UserAssetCategoryList As List(Of UserAssetCategory)
    Get
      Return _user_assetcategory_list
    End Get
    Set(value As List(Of UserAssetCategory))
      _user_assetcategory_list = value
    End Set
  End Property

  Public Property UserLocationList As List(Of UserLocation)
    Get
      Return _user_location_list
    End Get
    Set(value As List(Of UserLocation))
      _user_location_list = value
    End Set
  End Property


  Public Property UserCompanyList As List(Of UserCompany)
    Get
      Return _user_company_list
    End Get
    Set(value As List(Of UserCompany))
      _user_company_list = value
    End Set
  End Property

#End Region



End Class


