Imports System.IO
Imports System.Threading
Imports System.Net.Mail

Public Class Utils

  Public Shared Sub Log(ByVal rStrMessage As String)
    Try
      GeneralManager.Log(rStrMessage)
      'Dim strFileName As String = AppConfig.Instance.GetProperty("LOG_PATH") & "log_" & DateTime.Now.ToString("yyyyMMdd") & ".txt"
      'Using objWriter As StreamWriter = New StreamWriter(strFileName, True)
      '  objWriter.WriteLine(DateTime.Now.ToString("HH:mm:ss") & " [" & Thread.CurrentThread.ManagedThreadId & "] " & rStrMessage)
      'End Using
      'Console.WriteLine(rStrMessage)
    Catch ex As Exception
    End Try
  End Sub

  Public Shared Sub SendEmailError(ByVal rStrSubject As String, ByVal rObjException As Exception)
    Dim ex As Exception = rObjException
    Dim strMsg As String = String.Empty
    While ex IsNot Nothing
      strMsg &= ex.Message & vbNewLine & ex.StackTrace & vbNewLine & vbNewLine
      ex = ex.InnerException
    End While

    GeneralManager.SendEmail(GeneralManager.GetEmailAddress(), GeneralManager.GetTechnicalSupportEmail(), "", "", rStrSubject, strMsg, "M", "")

    'Dim objMailMessage As New MailMessage()
    'objMailMessage.From = New MailAddress(AppConfig.Instance.GetProperty("ERROR_MAIL_FROM"))

    'For Each strEmail As String In AppConfig.Instance.GetProperty("ERROR_MAIL_TO").Split(";")
    '  objMailMessage.To.Add(New MailAddress(strEmail))
    'Next

    'objMailMessage.Subject = rStrSubject
    'objMailMessage.Body = strMsg
    'objMailMessage.IsBodyHtml = False
    'objMailMessage.Priority = MailPriority.Normal

    'Try
    '  Dim objSmtpClient As New SmtpClient()

    '  objSmtpClient.Host = AppConfig.Instance.GetProperty("SMTP_SERVER")
    '  objSmtpClient.Send(objMailMessage)

    'Catch ex1 As Exception
    '  Utils.Log("*** error sending email: " & ex1.Message & vbNewLine & rStrSubject & vbNewLine & strMsg)

    'End Try
  End Sub

End Class
