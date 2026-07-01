Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class MgmtApproval

#Region "Constructors"

    Public Sub New()

    End Sub

#End Region

#Region "Private Variables (Email)"

    Private _ItemApprovalMgt_Code As String = String.Empty
    Private _User_ID As String = String.Empty
    Private _Type As String = String.Empty
    Private _Description As String = String.Empty

#End Region

#Region "Public Properties (Email)"

    Public Property ItemApprovalMgt_Code() As String
        Get
            Return _ItemApprovalMgt_Code
        End Get
        Set(ByVal rStrValue As String)
            _ItemApprovalMgt_Code = rStrValue
        End Set
    End Property

    Public Property User_ID() As String
        Get
            Return _User_ID
        End Get
        Set(ByVal rStrValue As String)
            _User_ID = rStrValue
        End Set
    End Property

    Public Property Type() As String
        Get
            Return _Type
        End Get
        Set(ByVal rStrValue As String)
            _Type = rStrValue
        End Set
    End Property

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal rStrValue As String)
            _Description = rStrValue
        End Set
    End Property


#End Region

End Class
