Imports Microsoft.VisualBasic

<Serializable> Public Class RMI
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "RMI"
  End Sub

#End Region

#Region "Private Variables (User)"
  Private _department As String = String.Empty

  Private _user_account As Integer = 0
  Private _claim_bill_edit As Integer = 0
  Private _claim_bill_verify As Integer = 0

#End Region

#Region "Public Properties (User)"

  Public Property Department() As String
    Get
      Return _department
    End Get
    Set(ByVal rStrValue As String)
      _department = rStrValue
    End Set
  End Property

  Public Property User_Account() As Integer
    Get
      Return _user_account
    End Get
    Set(ByVal rIntValue As Integer)
      _user_account = rIntValue
    End Set
  End Property

  Public Property Claim_Bill_Edit() As Integer
    Get
      Return _claim_bill_edit
    End Get
    Set(ByVal rIntValue As Integer)
      _claim_bill_edit = rIntValue
    End Set
  End Property
  Public Property Claim_Bill_Verify() As Integer
    Get
      Return _claim_bill_verify
    End Get
    Set(ByVal rIntValue As Integer)
      _claim_bill_verify = rIntValue
    End Set
  End Property


  Public Property Status_User() As String
    Get
      Return Status
    End Get
    Set(ByVal rStrValue As String)
      Status = rStrValue
    End Set
  End Property
  Public Property Status_User_Desc() As String
    Get
      Return Status_Desc
    End Get
    Set(ByVal rStrValue As String)
      Status_Desc = rStrValue
    End Set
  End Property

#End Region

End Class
