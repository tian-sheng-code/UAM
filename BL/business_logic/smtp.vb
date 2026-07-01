Imports System.Net
Imports System.Net.Mail
Imports System.IO
Imports Newtonsoft.Json
Imports NPOI.SS.Formula.Functions
Imports System.Drawing

Public Class SMTPConfig
    Public Property Host As String
    Public Property Port As Integer
    Public Property UseAuth As Boolean
    Public Property Username As String
    Public Property Password As String
    Public Property UseSSL As Boolean
    Public Property MailSender As String
    Public Property MailSubjectPrefix As String
End Class

Public Class smtp

    Private smtpSvr As SmtpClient
    Private MailMsg As MailMessage
    Public MailSender As String
    Private config As SMTPConfig

    Public Sub New()
        LoadConfiguration()
        SetupSMTPClient()
        MailMsg = New MailMessage
        MailSender = config.MailSender
    End Sub

    Private Sub LoadConfiguration()
        Try
            Dim jsonConfig As String = GeneralManager.getSMTPConfig
            config = JsonConvert.DeserializeObject(Of SMTPConfig)(jsonConfig)
        Catch ex As JsonException
            Throw New Exception("Invalid JSON format in SMTPConfig: " & ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Failed to load SMTP configuration: " & ex.Message, ex)
        End Try
    End Sub

    Private Sub SetupSMTPClient()

        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls13

        smtpSvr = New SmtpClient
        smtpSvr.Host = config.Host
        smtpSvr.Port = config.Port
        smtpSvr.EnableSsl = config.UseSSL
        smtpSvr.Timeout = 500000
        smtpSvr.UseDefaultCredentials = False  ' Important for AWS SES
        smtpSvr.DeliveryMethod = SmtpDeliveryMethod.Network


        If config.UseAuth AndAlso Not String.IsNullOrEmpty(config.Username) AndAlso Not String.IsNullOrEmpty(config.Password) Then
            smtpSvr.Credentials = New NetworkCredential(config.Username, config.Password)
        End If

    End Sub



    ' Main function that uses the configured SMTP client
    Public Function Send(ByRef objMailMessage As MailMessage, ByVal rObjArrEmail As Object) As MailMessage
        Dim objMessage As MessageObject = New MessageObject
        Try
            If GeneralManager.GetSendEmail <> GeneralManager.GetNoCode Then

                ' Set sender (use config default if not provided)
                Dim fromEmail As String = If(String.IsNullOrEmpty(rObjArrEmail(0)), config.MailSender, rObjArrEmail(0))
                objMailMessage.From = New MailAddress(fromEmail)

                Dim lstCheckEmail As List(Of String) = New List(Of String)()

                ' Add Recipients (TO)
                Dim strRecipient As String = rObjArrEmail(1)
                Dim lstEmail As String() = strRecipient.Split(";")
                For i As Integer = 0 To lstEmail.Length - 1
                    If lstEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstEmail(i)) Then
                        objMailMessage.To.Add(New MailAddress(lstEmail(i).Trim()))
                        lstCheckEmail.Add(lstEmail(i).Trim())
                    End If
                Next

                ' Add CC recipients
                If Not String.IsNullOrEmpty(rObjArrEmail(3)) Then
                    Dim strCC As String = rObjArrEmail(3)
                    Dim lstCCEmail As String() = strCC.Split(";")
                    For i As Integer = 0 To lstCCEmail.Length - 1
                        If lstCCEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstCCEmail(i).Trim()) Then
                            objMailMessage.CC.Add(New MailAddress(lstCCEmail(i).Trim()))
                            lstCheckEmail.Add(lstCCEmail(i).Trim())
                        End If
                    Next
                End If

                ' Add BCC recipients
                If Not String.IsNullOrEmpty(rObjArrEmail(2)) Then
                    Dim strBCC As String = rObjArrEmail(2)
                    Dim lstBCCEmail As String() = strBCC.Split(";")
                    For i As Integer = 0 To lstBCCEmail.Length - 1
                        If lstBCCEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstBCCEmail(i).Trim()) Then
                            objMailMessage.Bcc.Add(New MailAddress(lstBCCEmail(i).Trim()))
                            lstCheckEmail.Add(lstBCCEmail(i).Trim())
                        End If
                    Next
                End If

                ' Set subject with prefix from config
                objMailMessage.Subject = config.MailSubjectPrefix + rObjArrEmail(4)
                objMailMessage.Body = rObjArrEmail(5)
                objMailMessage.IsBodyHtml = True
                objMailMessage.Priority = MailPriority.Normal

                ' Add attachment if provided
                If rObjArrEmail.Length > 10 AndAlso rObjArrEmail(10) <> "" Then
                    objMailMessage.Attachments.Add(New Attachment(New MemoryStream(CType(rObjArrEmail(8), Byte())), rObjArrEmail(9), rObjArrEmail(10)))
                End If

                ' **KEY FIX: Use the configured smtpSvr client**
                Try

                    smtpSvr.Send(objMailMessage)


                Catch ex As Exception
                    Throw ex
                End Try

            End If

        Catch ex As Exception
            Throw ex
        End Try

        Return objMailMessage
    End Function

    ' Additional helper methods for individual email sending
    Public Sub SetSender(email As String, Optional displayName As String = "")
        If String.IsNullOrEmpty(displayName) Then
            MailMsg.From = New MailAddress(email)
        Else
            MailMsg.From = New MailAddress(email, displayName)
        End If
    End Sub

    Public Sub AddRecipient(email As String, Optional displayName As String = "")
        If String.IsNullOrEmpty(displayName) Then
            MailMsg.To.Add(New MailAddress(email))
        Else
            MailMsg.To.Add(New MailAddress(email, displayName))
        End If
    End Sub

    Public Sub AddCC(email As String, Optional displayName As String = "")
        If String.IsNullOrEmpty(displayName) Then
            MailMsg.CC.Add(New MailAddress(email))
        Else
            MailMsg.CC.Add(New MailAddress(email, displayName))
        End If
    End Sub

    Public Sub AddBCC(email As String, Optional displayName As String = "")
        If String.IsNullOrEmpty(displayName) Then
            MailMsg.Bcc.Add(New MailAddress(email))
        Else
            MailMsg.Bcc.Add(New MailAddress(email, displayName))
        End If
    End Sub

    Public Sub SetSubject(subject As String)
        MailMsg.Subject = config.MailSubjectPrefix + subject
    End Sub

    Public Sub SetBody(body As String, Optional isHtml As Boolean = True)
        MailMsg.Body = body
        MailMsg.IsBodyHtml = isHtml
    End Sub

    Public Sub AddAttachment(filePath As String)
        MailMsg.Attachments.Add(New Attachment(filePath))
    End Sub

    Public Sub AddAttachment(stream As Stream, fileName As String, mediaType As String)
        MailMsg.Attachments.Add(New Attachment(stream, fileName, mediaType))
    End Sub



End Class