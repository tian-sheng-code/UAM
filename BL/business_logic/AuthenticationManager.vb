Imports Microsoft.VisualBasic
Imports System.DirectoryServices

Public Class AuthenticationManager

#Region "Public Function"

    'Public Shared Function EmailAuthenticate(ByVal rStrUserName As String, ByVal rstrPwd As String, ByRef rObjMessage As MessageObject) As Boolean

    '    '-----------------------------------------------------------------------------------------
    '    '---  1. This section authenticate user against email server.                           ---
    '    '-----------------------------------------------------------------------------------------

    '    Dim blnValidAccount As Boolean

    '    Try

    '        rObjMessage = New MessageObject()

    '        Dim strADServer As String = GeneralManager.GetEmailServer()
    '        Dim strDomain As String = strADServer.Substring(7)
    '        Dim dirEntry = New DirectoryEntry(strADServer, rStrUserName, rstrPwd)
    '        Try
    '            'Bind to the native AdsObject to force authentication.			
    '            Dim obj As Object = dirEntry.NativeObject
    '            Dim search As DirectorySearcher = New DirectorySearcher(dirEntry)
    '            search.Filter = "(userPrincipalName=" & rStrUserName & ")"
    '            search.PropertiesToLoad.Add("cn")
    '            search.PropertiesToLoad.Add("mail")

    '            Dim result As SearchResult = search.FindOne()
    '            If Not (result Is Nothing) Then
    '                blnValidAccount = True
    '            End If

    '        Catch ex As Exception
    '            rObjMessage.MsgCode = "EmailAuthenticate"
    '            rObjMessage.MsgType = "E"
    '        End Try

    '    Catch ex As Exception
    '        Throw
    '    End Try

    '    Return blnValidAccount
    'End Function

    Public Shared Function EmailAuthenticate(ByVal rStrUserName As String, ByVal rstrPwd As String, ByRef rObjMessage As MessageObject) As Boolean

        Try
      Dim strADServer_ls As String = GeneralManager.GetEmailServer()
      Dim userFormats As String() = {rStrUserName}

            Dim adServerList As String() = strADServer_ls.Split("|"c)


            For Each strADServer As String In adServerList

                strADServer = strADServer.Trim()

                If strADServer.StartsWith("LDAP://") Then
                    Dim serverPart As String = strADServer.Substring(7)
                    Dim isIPAddress As Boolean = System.Net.IPAddress.TryParse(serverPart.Split(":"c)(0), Nothing)

                    If Not isIPAddress Then

                        Dim strDomain As String = serverPart
                        If serverPart.Contains(".") Then
                            strDomain = serverPart.Split("."c)(0)
                        End If

                        userFormats = {
                        rStrUserName,                                           ' username
                        rStrUserName & "@" & strDomain & ".local",              ' username@domain.local
                        rStrUserName & "@" & serverPart,                        ' username@full.domain.com
                        strDomain.ToUpper() & "\" & rStrUserName                ' DOMAIN\username (fixed)
                    }
                    Else

                        userFormats = {
                        rStrUserName,                ' username
                        ".\\" & rStrUserName,        ' .\username
                        "localhost\" & rStrUserName  ' localhost\username
                    }
                    End If
                End If

                For Each userFormat As String In userFormats
                    Try
                        Using dirEntry As New DirectoryEntry(strADServer, userFormat, rstrPwd)

                            Dim obj As Object = dirEntry.NativeObject


                            Using search As New DirectorySearcher(dirEntry)
                                search.Filter = String.Format("(|(userPrincipalName={0})(sAMAccountName={1}))",
                                                         rStrUserName,
                                                         If(rStrUserName.Contains("@"), rStrUserName.Split("@"c)(0), rStrUserName))
                                search.PropertiesToLoad.Add("cn")
                                search.PropertiesToLoad.Add("mail")
                                search.PropertiesToLoad.Add("displayName")

                                Dim result As SearchResult = search.FindOne()
                                If Not (result Is Nothing) Then
                                    Return True
                                End If
                            End Using
                        End Using
                    Catch authEx As Exception
                        Continue For
                    End Try
                Next
            Next

        Catch ex As Exception
            Throw ex
        End Try

        Return False
    End Function


    Public Shared Function EmailValidation(ByVal rStrUserName As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section authenticate user against email server.                           ---
    '-----------------------------------------------------------------------------------------

    Dim blnValidAccount As Boolean

    Try

      rObjMessage = New MessageObject()

      Dim strADServer As String = GeneralManager.GetEmailServer()
      Dim strDomain As String = strADServer.Substring(7)
      Dim dirEntry = New DirectoryEntry(strADServer)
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