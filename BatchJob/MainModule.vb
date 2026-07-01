
Imports System.Net

Module MainModule
  'Sub Main()
  '  Try
  '    Dim objMessage As MessageObject = New MessageObject

  '    Dim strValue As String = ""
  '    strValue = GeneralManager.GetExeConfiguration("DaysBeforeExit")
  '    objMessage = EmployeeManager.SendExitReminderEmail(Convert.ToInt32(strValue))

  '    Dim tsStart As TimeSpan = TimeSpan.FromHours(Convert.ToDouble(GeneralManager.GetExeConfiguration("StartTime")))
  '    Dim tsEnd As TimeSpan = TimeSpan.FromHours(Convert.ToDouble(GeneralManager.GetExeConfiguration("EndTime")))
  '    If (DateTime.Now.TimeOfDay.CompareTo(tsStart) >= 0 And DateTime.Now.TimeOfDay.CompareTo(tsEnd) < 0) Then
  '      strValue = GeneralManager.GetExeConfiguration("DaysBeforeTransfer")
  '      objMessage = EmployeeTransferHistoryManager.ExecuteTransferDepartment(Convert.ToInt32(strValue))
  '    End If

  '    '--- Transfer from User_Head_Temp tables
  '    ApprovalManager.TransferEffectiveUser(True, objMessage)

  '  Catch ex As Exception
  '    Console.WriteLine(ex.Message)
  '    Console.WriteLine(ex)
  '    Console.ReadKey()
  '  End Try


  'End Sub

  Sub main()

    Dim strUrl As String = ""
    strUrl = GeneralManager.GetExeConfiguration("SYSTEM_PATH") & "scheduler.aspx?scheduler=1"

    Dim strResult As String = ""

    'Request a web page
    Try
      Console.WriteLine("Calling " & strUrl)

      Dim webRequester As New WebClient
      strResult = webRequester.DownloadString(strUrl)
      webRequester.Dispose()  ' Dispose the object.
      webRequester = Nothing

      Console.WriteLine("done")

    Catch ex As Exception
      Console.Write("Err: " & ex.Message.ToString)
    End Try

  End Sub


End Module



