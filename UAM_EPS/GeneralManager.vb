Imports System.Text
Imports System.Security.Cryptography

Public Class GeneralManager

  Public Shared Function Encrypt(rStrMessage As String) As String

    Dim results As Byte() = Nothing

    '---build key
    Dim utf8Encoder As New UTF8Encoding
    Dim hashProvider As New MD5CryptoServiceProvider
    Dim TDESKey As Byte() = hashProvider.ComputeHash(utf8Encoder.GetBytes("password"))

    '---build algorithm
    Dim TDESAlogrithm As New TripleDESCryptoServiceProvider
    TDESAlogrithm.Key = TDESKey
    TDESAlogrithm.Mode = CipherMode.ECB
    TDESAlogrithm.Padding = PaddingMode.PKCS7

    '---encrypt message
    Dim dataToEncrypt As Byte() = utf8Encoder.GetBytes(rStrMessage)
    Try
      Dim encryptor As ICryptoTransform = TDESAlogrithm.CreateEncryptor()
      results = encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length)
    Catch ex As Exception

    Finally
      TDESAlogrithm.Clear()
      hashProvider.Clear()
    End Try

    Return Convert.ToBase64String(results)

  End Function

End Class
