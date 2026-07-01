Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class Email

#Region "Constructors"

    Public Sub New()

    End Sub

#End Region

#Region "Private Variables (Email)"
    Private _company_code As String = String.Empty

    Private _email_logsysno As String = String.Empty
    Private _trans_sysno As String = String.Empty
    Private _email_content As String = String.Empty
    Private _email_content_byte As Byte() = Nothing
    Private _trans_type As String = String.Empty
    Private _email_subject As String = String.Empty
    Private _email_message As String = String.Empty
    Private _email_recipient As String = String.Empty
    Private _email_cc As String = String.Empty
    Private _email_created As String = String.Empty
    Private _email_sent As String = String.Empty
    Private _email_attachment As String = String.Empty
#End Region

#Region "Public Properties (Email)"

    Public Property Company_Code() As String
        Get
            Return _company_code
        End Get
        Set(ByVal rStrValue As String)
            _company_code = rStrValue
        End Set
    End Property

    Public Property Email_LogSysNo() As String
        Get
            Return _email_logsysno
        End Get
        Set(ByVal rStrValue As String)
            _email_logsysno = rStrValue
        End Set
    End Property

    Public Property Email_Subject() As String
        Get
            Return _email_subject
        End Get
        Set(ByVal rStrValue As String)
            _email_subject = rStrValue
        End Set
    End Property

    Public Property Email_Message() As String
        Get
            Return _email_message
        End Get
        Set(ByVal rStrValue As String)
            _email_message = rStrValue
        End Set
    End Property

    Public Property Email_Recipient() As String
        Get
            Return _email_recipient
        End Get
        Set(ByVal rStrValue As String)
            _email_recipient = rStrValue
        End Set
    End Property

    Public Property Email_CC() As String
        Get
            Return _email_cc
        End Get
        Set(ByVal rStrValue As String)
            _email_cc = rStrValue
        End Set
    End Property

    Public Property Email_Content() As String
        Get
            Return _email_content
        End Get
        Set(ByVal rStrValue As String)
            _email_content = rStrValue
        End Set
    End Property

    Public Property Trans_Type() As String
        Get
            Return _trans_type
        End Get
        Set(ByVal rStrValue As String)
            _trans_type = rStrValue
        End Set
    End Property


    Public Property Trans_SysNo() As String
        Get
            Return _trans_sysno
        End Get
        Set(ByVal rStrValue As String)
            _trans_sysno = rStrValue
        End Set
    End Property

    Public Property Email_Created() As String
        Get
            Return _email_created
        End Get
        Set(ByVal rStrValue As String)
            _email_created = rStrValue
        End Set
    End Property

    Public Property Email_Sent() As String
        Get
            Return _email_sent
        End Get
        Set(ByVal rStrValue As String)
            _email_sent = rStrValue
        End Set
    End Property

    Public Property Email_Content_Byte() As Byte()
        Get
            Return _email_content_byte
        End Get
        Set(ByVal rObjValue As Byte())
            _email_content_byte = rObjValue
        End Set
    End Property

    Public Property Email_Attachment() As String
        Get
            Return _email_attachment
        End Get
        Set(ByVal rStrValue As String)
            _email_attachment = rStrValue
        End Set
    End Property

#End Region

End Class


<Serializable()> Public Class EmailApi

    Public email_from As String = ""
    Public email_filename As String = ""
    Public email_filetype As String = ""
    Public email_subject As String = ""
    Public email_message As String = ""
    Public email_recipient As String = ""
    Public email_cc As String = ""
    Public email_bcc As String = ""
    Public email_attachment As String = ""


End Class
