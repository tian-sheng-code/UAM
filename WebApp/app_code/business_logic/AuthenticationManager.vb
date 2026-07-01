Imports Microsoft.VisualBasic
Imports System.DirectoryServices

Public Class AuthenticationManager

#Region "Public Function"

  Public Shared Function EmailAuthenticate(ByVal rStrUserName As String, ByVal rstrPwd As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section authenticate user against email server.                           ---
    '-----------------------------------------------------------------------------------------

    Dim blnValidAccount As Boolean

    Try

      rObjMessage = New MessageObject()

      Dim strADServer As String = DeploymentManager.DeploymentConfiguration("EMAIL_SERVER")
      Dim strDomain As String = strADServer.Substring(7)
      Dim dirEntry = New DirectoryEntry(strADServer, rStrUserName, rstrPwd)
      Try
        'Bind to the native AdsObject to force authentication.			
        Dim obj As Object = dirEntry.NativeObject
        Dim search As DirectorySearcher = New DirectorySearcher(dirEntry)
        search.Filter = "(userPrincipalName=" & rStrUserName & ")"
        search.PropertiesToLoad.Add("cn")
        search.PropertiesToLoad.Add("mail")

        Dim result As SearchResult = search.FindOne()
        If Not (result Is Nothing) Then
          blnValidAccount = True
        End If

      Catch ex As Exception
        rObjMessage.MsgCode = "EmailAuthenticate"
        rObjMessage.MsgType = "E"
      End Try

    Catch ex As Exception
      Throw
    End Try

    Return blnValidAccount
  End Function

#End Region
End Class