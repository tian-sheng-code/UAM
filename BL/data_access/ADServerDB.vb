Imports System.Data.SqlClient

Public Class ADServerDB

#Region "Public Functions"

  Public Shared Function GetServers(ByRef rObjMessage As MessageObject) As List(Of ADServer)

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind User records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstAD As New List(Of ADServer)
    Dim objAD As ADServer
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader

    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 Select AD_Server,AD_User,AD_Password from SYS_ADServer
               </string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objAD = New ADServer()
        objAD.AD_Server = sqlReader.GetString(sqlReader.GetOrdinal("AD_Server"))
        objAD.AD_User = sqlReader.GetString(sqlReader.GetOrdinal("AD_User"))
        objAD.AD_Password = sqlReader.GetString(sqlReader.GetOrdinal("AD_Password"))
        lstAD.Add(objAD)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingADServer"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstAD

  End Function

#End Region
End Class
