Imports System.IO
Imports System.Net.Mail
Imports System.Reflection
Imports System.Text

Public NotInheritable Class MailMessageExtensions
  Private Sub New()
  End Sub

  '<System.Runtime.CompilerServices.Extension> _
  Public Shared Function ToEml(message As MailMessage) As String
    Dim assembly = GetType(SmtpClient).Assembly
    Dim mailWriterType = assembly.[GetType]("System.Net.Mail.MailWriter")
    Dim lstType As Type() = New Type() {GetType(Stream)}


    Using memoryStream = New MemoryStream()
      ' Get reflection info for MailWriter contructor
      Dim mailWriterContructor = mailWriterType.GetConstructor(BindingFlags.Instance Or BindingFlags.NonPublic, Nothing, lstType, Nothing)

      ' Construct MailWriter object with our FileStream
      Dim mailWriter = mailWriterContructor.Invoke(New Object() {memoryStream})
      Dim lstParameter As Object() = New Object() {mailWriter, True, True}
      ' Get reflection info for Send() method on MailMessage
      Dim sendMethod = GetType(MailMessage).GetMethod("Send", BindingFlags.Instance Or BindingFlags.NonPublic)

      ' Call method passing in MailWriter
      If (sendMethod.GetParameters().Length = 2) Then
        lstParameter = New Object() {mailWriter, True}
      End If
      sendMethod.Invoke(message, BindingFlags.Instance Or BindingFlags.NonPublic, Nothing, lstParameter, Nothing)

      ' Finally get reflection info for Close() method on our MailWriter
      Dim closeMethod = mailWriter.[GetType]().GetMethod("Close", BindingFlags.Instance Or BindingFlags.NonPublic)

      ' Call close method
      closeMethod.Invoke(mailWriter, BindingFlags.Instance Or BindingFlags.NonPublic, Nothing, New Object() {}, Nothing)

      Return Encoding.ASCII.GetString(memoryStream.ToArray())
    End Using
  End Function
End Class


