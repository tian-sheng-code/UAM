
Public Class Master

#Region "Constructors"

  Public Sub New()
  End Sub

  Public Sub New(ByVal rStrCode As String)
    Me._code = rStrCode
  End Sub

#End Region

#Region "Private Variables (standard)"

  Private _company_code As String = String.Empty
  Private _code As String = String.Empty
  Private _description As String = String.Empty
  Private _description_local As String = String.Empty
  Private _common1_textbox As String = String.Empty
  Private _common1_dropdown_code As String = String.Empty
  Private _common1_datetime As String = String.Empty

  Private _common2_textbox As String = String.Empty
  Private _common2_dropdown_code As String = String.Empty
  Private _common2_datetime As String = String.Empty

  Private _sequence As Integer = 0
  Private _status As String = String.Empty
  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

#End Region

#Region "Private Variables (supporting)"

  Private _common1_textbox_mandatory As String = String.Empty
  Private _common1_textbox_mandatory_text As String = String.Empty
  Private _common1_textbox_label As String = String.Empty
  Private _common1_textbox_field As String = String.Empty
  Private _common1_textbox_flag As String = String.Empty
  Private _common1_textbox_maxlength As Integer = 0
  Private _common1_textbox_width As Integer = 0

  Private _common1_dropdown_code_mandatory As String = String.Empty
  Private _common1_dropdown_code_mandatory_text As String = String.Empty
  Private _common1_dropdown_code_label As String = String.Empty
  Private _common1_dropdown_code_table As String = String.Empty
  Private _common1_dropdown_code_field As String = String.Empty
  Private _common1_dropdown_code_flag As String = String.Empty
  Private _common1_dropdown_code_width As Integer = 0

  Private _common1_datetime_mandatory As String = String.Empty
  Private _common1_datetime_mandatory_text As String = String.Empty
  Private _common1_datetime_format_text As String = String.Empty
  Private _common1_datetime_label As String = String.Empty
  Private _common1_datetime_field As String = String.Empty
  Private _common1_datetime_flag As String = String.Empty

  Private _common2_textbox_mandatory As String = String.Empty
  Private _common2_textbox_mandatory_text As String = String.Empty
  Private _common2_textbox_label As String = String.Empty
  Private _common2_textbox_field As String = String.Empty
  Private _common2_textbox_flag As String = String.Empty
  Private _common2_textbox_maxlength As Integer = 0
  Private _common2_textbox_width As Integer = 0

  Private _common2_dropdown_code_mandatory As String = String.Empty
  Private _common2_dropdown_code_mandatory_text As String = String.Empty
  Private _common2_dropdown_code_label As String = String.Empty
  Private _common2_dropdown_code_table As String = String.Empty
  Private _common2_dropdown_code_field As String = String.Empty
  Private _common2_dropdown_code_flag As String = String.Empty
  Private _common2_dropdown_code_width As Integer = 0

  Private _common2_datetime_mandatory As String = String.Empty
  Private _common2_datetime_mandatory_text As String = String.Empty
  Private _common2_datetime_format_text As String = String.Empty
  Private _common2_datetime_label As String = String.Empty
  Private _common2_datetime_field As String = String.Empty
  Private _common2_datetime_flag As String = String.Empty

  Private _common_datetime_compare_flag As String = String.Empty
  Private _common_datetime_compare_text As String = String.Empty

  Private _show_description_local As Boolean = True
  Private _show_sequence As Boolean = True


  Private _status_desc As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _code_maxlength As Integer = 0
  Private _description_caption As String = "Description"
  Private _description_required As String = "DescriptionRequired"
  Private _description_maxlength As Integer = 0
  Private _description_local_maxlength As Integer = 0
  Private _sequence_maxlength As Integer = 0

  Private _source_table As String = String.Empty
  Private _sql_table As String = String.Empty
  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
  Private _screen_browse As String = String.Empty
  Private _screen_entry As String = String.Empty
  Private _screen_audit As String = String.Empty

  Private _accesscontrol_screenbrowse As String = String.Empty
  Private _accesscontrol_screenentryinsert As String = String.Empty
  Private _accesscontrol_screenentryedit As String = String.Empty
  Private _accesscontrol_buttonaddnew As String = String.Empty
  Private _accesscontrol_buttonsave As String = String.Empty
  Private _accesscontrol_buttondelete As String = String.Empty
  Private _accesscontrol_buttonlockmode As String = String.Empty
  Private _accesscontrol_buttonaudit As String = String.Empty
  Private _accesscontrol_buttonprint As String = String.Empty 

  Private _buttonaddnew_caption As String = String.Empty

  Private _check_active_linked_tables As String = String.Empty

#End Region

#Region "Public Properties (standard)"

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

  Public Property Description() As String
    Get
      Return _description
    End Get

    Set(ByVal rStrValue As String)
      _description = rStrValue
    End Set
  End Property

  Public Property Description_Local() As String
    Get
      Return _description_local
    End Get

    Set(ByVal rStrValue As String)
      _description_local = rStrValue
    End Set
  End Property

  Public ReadOnly Property Description_Custom() As String
    Get
      If _common1_textbox <> "" Then Return _description & " - " & Common1_TextBox
      Return _description
    End Get
  End Property

  Public Property Common1_TextBox() As String
    Get
      Return _common1_textbox
    End Get
    Set(ByVal rStrValue As String)
      _common1_textbox = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code() As String
    Get
      Return _common1_dropdown_code
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code = rStrValue
    End Set
  End Property

  Public Property Common1_DateTime() As String
    Get
      Return _common1_datetime
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox() As String
    Get
      Return _common2_textbox
    End Get
    Set(ByVal rStrValue As String)
      _common2_textbox = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code() As String
    Get
      Return _common2_dropdown_code
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code = rStrValue
    End Set
  End Property

  Public Property Common2_DateTime() As String
    Get
      Return _common2_datetime
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime = rStrValue
    End Set
  End Property

  Public Property Sequence() As Integer
    Get
      Return _sequence
    End Get

    Set(ByVal rNumValue As Integer)
      _sequence = rNumValue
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

#End Region

#Region "Public Properties (supporting)"

  Public Property Code_MaxLength() As Integer
    Get
      Return _code_maxlength
    End Get
    Set(ByVal rIntValue As Integer)
      _code_maxlength = rIntValue
    End Set
  End Property

  Public Property Description_Caption() As String
    Get
      Return _description_caption
    End Get

    Set(ByVal rStrValue As String)
      _description_caption = rStrValue
    End Set
  End Property

  Public Property Description_Required() As String
    Get
      Return _description_required
    End Get

    Set(ByVal rStrValue As String)
      _description_required = rStrValue
    End Set
  End Property

  Public Property Description_MaxLength() As Integer
    Get
      Return _description_maxlength
    End Get

    Set(ByVal rIntValue As Integer)
      _description_maxlength = rIntValue
    End Set
  End Property

  Public Property Description_Local_MaxLength() As Integer
    Get
      Return _description_local_maxlength
    End Get

    Set(ByVal rIntValue As Integer)
      _description_local_maxlength = rIntValue
    End Set
  End Property

  Public Property Common1_TextBox_Mandatory() As String
    Get
      Return _common1_textbox_mandatory
    End Get
    Set(ByVal rStrValue As String)
      _common1_textbox_mandatory = rStrValue
    End Set
  End Property

  Public Property Common1_TextBox_Mandatory_Text() As String
    Get
      Return _common1_textbox_mandatory_text
    End Get
    Set(ByVal rStrValue As String)
      _common1_textbox_mandatory_text = rStrValue
    End Set
  End Property

  Public Property Common1_TextBox_Label() As String
    Get
      Return _common1_textbox_label
    End Get
    Set(ByVal rStrValue As String)
      _common1_textbox_label = rStrValue
    End Set
  End Property

  Public Property Common1_TextBox_Field() As String
    Get
      Return _common1_textbox_field
    End Get
    Set(ByVal rStrValue As String)
      _common1_textbox_field = rStrValue
    End Set
  End Property

  Public Property Common1_TextBox_Flag() As String
    Get
      Return _common1_textbox_flag
    End Get
    Set(ByVal rStrValue As String)
      _common1_textbox_flag = rStrValue
    End Set
  End Property

  Public Property Common1_TextBox_MaxLength() As Integer
    Get
      Return _common1_textbox_maxlength
    End Get
    Set(ByVal rIntValue As Integer)
      _common1_textbox_maxlength = rIntValue
    End Set
  End Property

  Public Property Common1_TextBox_Width() As Integer
    Get
      Return _common1_textbox_width
    End Get
    Set(ByVal rIntValue As Integer)
      _common1_textbox_width = rIntValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Mandatory() As String
    Get
      Return _common1_dropdown_code_mandatory
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code_mandatory = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Mandatory_Text() As String
    Get
      Return _common1_dropdown_code_mandatory_text
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code_mandatory_text = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Label() As String
    Get
      Return _common1_dropdown_code_label
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code_label = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Table() As String
    Get
      Return _common1_dropdown_code_table
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code_table = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Field() As String
    Get
      Return _common1_dropdown_code_field
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code_field = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Flag() As String
    Get
      Return _common1_dropdown_code_flag
    End Get
    Set(ByVal rStrValue As String)
      _common1_dropdown_code_flag = rStrValue
    End Set
  End Property

  Public Property Common1_DropDown_Code_Width() As Integer
    Get
      Return _common1_dropdown_code_width
    End Get
    Set(ByVal rIntValue As Integer)
      _common1_dropdown_code_width = rIntValue
    End Set
  End Property


  Public Property Common1_DateTime_Mandatory() As String
    Get
      Return _common1_datetime_mandatory
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime_mandatory = rStrValue
    End Set
  End Property

  Public Property Common1_DateTime_Mandatory_Text() As String
    Get
      Return _common1_datetime_mandatory_text
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime_mandatory_text = rStrValue
    End Set
  End Property

  Public Property Common1_DateTime_Format_Text() As String
    Get
      Return _common1_datetime_format_text
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime_format_text = rStrValue
    End Set
  End Property

  Public Property Common1_DateTime_Label() As String
    Get
      Return _common1_datetime_label
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime_label = rStrValue
    End Set
  End Property

  Public Property Common1_DateTime_Field() As String
    Get
      Return _common1_datetime_field
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime_field = rStrValue
    End Set
  End Property

  Public Property Common1_DateTime_Flag() As String
    Get
      Return _common1_datetime_flag
    End Get
    Set(ByVal rStrValue As String)
      _common1_datetime_flag = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox_Mandatory() As String
    Get
      Return _common2_textbox_mandatory
    End Get
    Set(ByVal rStrValue As String)
      _common2_textbox_mandatory = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox_Mandatory_Text() As String
    Get
      Return _common2_textbox_mandatory_text
    End Get
    Set(ByVal rStrValue As String)
      _common2_textbox_mandatory_text = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox_Label() As String
    Get
      Return _common2_textbox_label
    End Get
    Set(ByVal rStrValue As String)
      _common2_textbox_label = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox_Field() As String
    Get
      Return _common2_textbox_field
    End Get
    Set(ByVal rStrValue As String)
      _common2_textbox_field = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox_Flag() As String
    Get
      Return _common2_textbox_flag
    End Get
    Set(ByVal rStrValue As String)
      _common2_textbox_flag = rStrValue
    End Set
  End Property

  Public Property Common2_TextBox_MaxLength() As Integer
    Get
      Return _common2_textbox_maxlength
    End Get
    Set(ByVal rIntValue As Integer)
      _common2_textbox_maxlength = rIntValue
    End Set
  End Property

  Public Property Common2_TextBox_Width() As Integer
    Get
      Return _common2_textbox_width
    End Get
    Set(ByVal rIntValue As Integer)
      _common2_textbox_width = rIntValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Mandatory() As String
    Get
      Return _common2_dropdown_code_mandatory
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code_mandatory = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Mandatory_Text() As String
    Get
      Return _common2_dropdown_code_mandatory_text
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code_mandatory_text = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Label() As String
    Get
      Return _common2_dropdown_code_label
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code_label = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Table() As String
    Get
      Return _common2_dropdown_code_table
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code_table = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Field() As String
    Get
      Return _common2_dropdown_code_field
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code_field = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Flag() As String
    Get
      Return _common2_dropdown_code_flag
    End Get
    Set(ByVal rStrValue As String)
      _common2_dropdown_code_flag = rStrValue
    End Set
  End Property

  Public Property Common2_DropDown_Code_Width() As Integer
    Get
      Return _common2_dropdown_code_width
    End Get
    Set(ByVal rIntValue As Integer)
      _common2_dropdown_code_width = rIntValue
    End Set
  End Property


  Public Property Common2_DateTime_Mandatory() As String
    Get
      Return _common2_datetime_mandatory
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime_mandatory = rStrValue
    End Set
  End Property

  Public Property Common2_DateTime_Mandatory_Text() As String
    Get
      Return _common2_datetime_mandatory_text
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime_mandatory_text = rStrValue
    End Set
  End Property

  Public Property Common2_DateTime_Format_Text() As String
    Get
      Return _common2_datetime_format_text
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime_format_text = rStrValue
    End Set
  End Property

  Public Property Common2_DateTime_Label() As String
    Get
      Return _common2_datetime_label
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime_label = rStrValue
    End Set
  End Property

  Public Property Common2_DateTime_Field() As String
    Get
      Return _common2_datetime_field
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime_field = rStrValue
    End Set
  End Property

  Public Property Common2_DateTime_Flag() As String
    Get
      Return _common2_datetime_flag
    End Get
    Set(ByVal rStrValue As String)
      _common2_datetime_flag = rStrValue
    End Set
  End Property

  Public Property Common_DateTime_Compare_Flag() As String
    Get
      Return _common_datetime_compare_flag
    End Get
    Set(ByVal rStrValue As String)
      _common_datetime_compare_flag = rStrValue
    End Set
  End Property

  Public Property Common_DateTime_Compare_Text() As String
    Get
      Return _common_datetime_compare_text
    End Get
    Set(ByVal rStrValue As String)
      _common_datetime_compare_text = rStrValue
    End Set
  End Property

  Public Property ShowDescriptionLocal As String
    Get
      Return _show_description_local
    End Get
    Set(rBlnValue As String)
      _show_description_local = rBlnValue
    End Set
  End Property

  Public Property ShowSequence As String
    Get
      Return _show_sequence
    End Get
    Set(rBlnValue As String)
      _show_sequence = rBlnValue
    End Set
  End Property

  Public Property Sequence_MaxLength() As Integer
    Get
      Return _sequence_maxlength
    End Get

    Set(ByVal rIntValue As Integer)
      _sequence_maxlength = rIntValue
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

  Public Property Source_Table() As String
    Get
      Return _source_table
    End Get

    Set(ByVal rStrValue As String)
      _source_table = rStrValue
    End Set
  End Property

  Public Property SQL_Table() As String
    Get
      Return _sql_table
    End Get

    Set(ByVal rStrValue As String)
      _sql_table = rStrValue
    End Set
  End Property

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

  Public Property Screen_Browse() As String
    Get
      Return _screen_browse
    End Get

    Set(ByVal rStrValue As String)
      _screen_browse = rStrValue
    End Set
  End Property

  Public Property Screen_Entry() As String
    Get
      Return _screen_entry
    End Get

    Set(ByVal rStrValue As String)
      _screen_entry = rStrValue
    End Set
  End Property

  Public Property Screen_Audit() As String
    Get
      Return _screen_audit
    End Get

    Set(ByVal rStrValue As String)
      _screen_audit = rStrValue
    End Set
  End Property

  Public Property AccessControl_ScreenBrowse() As String
    Get
      Return _accesscontrol_screenbrowse
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_screenbrowse = rStrValue
    End Set
  End Property

  Public Property AccessControl_ScreenEntryInsert() As String
    Get
      Return _accesscontrol_screenentryinsert
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_screenentryinsert = rStrValue
    End Set
  End Property

  Public Property AccessControl_ScreenEntryEdit() As String
    Get
      Return _accesscontrol_screenentryedit
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_screenentryedit = rStrValue
    End Set
  End Property

  Public Property AccessControl_ButtonAddNew() As String
    Get
      Return _accesscontrol_buttonaddnew
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_buttonaddnew = rStrValue
    End Set
  End Property

  Public Property AccessControl_ButtonSave() As String
    Get
      Return _accesscontrol_buttonsave
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_buttonsave = rStrValue
    End Set
  End Property

  Public Property AccessControl_ButtonDelete() As String
    Get
      Return _accesscontrol_buttondelete
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_buttondelete = rStrValue
    End Set
  End Property

  Public Property AccessControl_ButtonLockMode() As String
    Get
      Return _accesscontrol_buttonlockmode
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_buttonlockmode = rStrValue
    End Set
  End Property

  Public Property AccessControl_ButtonAudit() As String
    Get
      Return _accesscontrol_buttonaudit
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_buttonaudit = rStrValue
    End Set
  End Property

  Public Property AccessControl_ButtonPrint() As String
    Get
      Return _accesscontrol_buttonprint
    End Get

    Set(ByVal rStrValue As String)
      _accesscontrol_buttonprint = rStrValue
    End Set
  End Property

  Public Property ButtonAddNew_Caption() As String
    Get
      Return _buttonaddnew_caption
    End Get

    Set(ByVal rStrValue As String)
      _buttonaddnew_caption = rStrValue
    End Set
  End Property

  Public Property CheckActive_LinkedTables() As String
    Get
      Return _check_active_linked_tables
    End Get

    Set(ByVal rStrValue As String)
      _check_active_linked_tables = rStrValue
    End Set
  End Property


#End Region

End Class
