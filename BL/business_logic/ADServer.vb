Public Class ADServer

#Region "Private Variables"

  Private _ad_server As String = String.Empty
  Private _ad_user As String = String.Empty
  Private _ad_password As String = String.Empty

#End Region

#Region "Public Properties"

  Public Property AD_Server() As String
    Get
      Return _ad_server
    End Get
    Set(ByVal rStrValue As String)
      _ad_server = rStrValue
    End Set
  End Property

  Public Property AD_User() As String
    Get
      Return _ad_user
    End Get
    Set(ByVal rStrValue As String)
      _ad_user = rStrValue
    End Set
  End Property

  Public Property AD_Password() As String
    Get
      Return _ad_password
    End Get
    Set(ByVal rStrValue As String)
      _ad_password = rStrValue
    End Set
  End Property

#End Region

End Class
