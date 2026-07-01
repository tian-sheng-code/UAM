Imports EPSBase
Imports System.Net
Imports System.IO
Imports System.Web
Imports System.Configuration
Imports System.Text
Imports Newtonsoft.Json

Public Class ApprovalManager
  Inherits ProcessEmailBase

  Public Overloads Overrides Function ProcessEmail(EmailAddress As String, TransType As String, path As String, Parameters As List(Of String), files As Dictionary(Of String, Byte())) As ReturnResult

    Dim objResult As New ReturnResult
    Dim lstMessage As New List(Of String)

    Config.LoadConfigFile(path)

    Dim transTypeParas As String() = TransType.Split("/")
    Dim inputPara As New EPSInputParameter

    Dim enumRequestType As EPSRequestType = -1
        If transTypeParas(0).Contains("HO") Then
            enumRequestType = EPSRequestType.PURCHASE_REQUEST
        ElseIf transTypeParas(0).Contains("REQ") Then
            enumRequestType = EPSRequestType.ITEM_REQUEST
        ElseIf transTypeParas(0).ToUpper.Contains("BAC") Then
            enumRequestType = EPSRequestType.BANKACCOUNT_CONFIRMATION
        Else
      enumRequestType = EPSRequestType.SYSTEM_REQUEST
    End If

    inputPara.ApproverEmail = EmailAddress

    'info retrieved from transtype
    Select Case enumRequestType
      Case EPSRequestType.ITEM_REQUEST
        inputPara.RequestSysNo = transTypeParas(0)
        inputPara.RequestStatus = transTypeParas(1)
        inputPara.TransNo = transTypeParas(2)

      Case EPSRequestType.SYSTEM_REQUEST
        inputPara.RequestSysNo = transTypeParas(0) & "/" & transTypeParas(1)
        inputPara.RequestStatus = transTypeParas(2)
        inputPara.TransNo = transTypeParas(3)

      Case EPSRequestType.PURCHASE_REQUEST
        inputPara.RequestSysNo = transTypeParas(0)
        inputPara.RequestStatus = transTypeParas(1)
                inputPara.TransNo = transTypeParas(2)


            Case EPSRequestType.BANKACCOUNT_CONFIRMATION
                inputPara.RequestSysNo = transTypeParas(0)
                inputPara.RequestStatus = transTypeParas(1)
                inputPara.TransNo = transTypeParas(2)

        End Select

    inputPara.ApprovalStatus = Parameters(0)
    inputPara.Remarks = Parameters(1)
    If files.Count > 0 Then
      inputPara.Files = files
    End If

    Dim encryptedData As String = GeneralManager.Encrypt(JsonConvert.SerializeObject(inputPara))
    Dim utf8Encoder As New UTF8Encoding
    Dim postData As Byte() = utf8Encoder.GetBytes(encryptedData)

    Dim url As String = Config.AppSettings("UAM_URL")
    Try

      Dim request As HttpWebRequest = HttpWebRequest.Create(url)
      request.KeepAlive = False
      request.ProtocolVersion = HttpVersion.Version10
      request.Method = "POST"
      request.Timeout = 30000
      request.ContentLength = postData.Length

      '--- write postdata
      Dim stream As Stream = request.GetRequestStream()
      stream.Write(postData, 0, postData.Length)
      stream.Close()

      '--- read response
      Dim response As HttpWebResponse = request.GetResponse()
      Dim streamR As StreamReader = New StreamReader(response.GetResponseStream())
      Dim strReturn As String = streamR.ReadToEnd()

      objResult.SuppressEmail = True
      If strReturn = "0" Then
        objResult.Result = False
      ElseIf strReturn = "1" Then
        objResult.Result = True
      Else
        objResult.Result = False
        lstMessage.Add(url)
        lstMessage.Add(strReturn)
        objResult.ReturnMessage = lstMessage
      End If

    Catch ex As Exception
      Throw
    End Try

    Return objResult
  End Function
End Class
