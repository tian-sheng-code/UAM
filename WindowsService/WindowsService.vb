Public Class WindowsService
  Dim objTask As BackgroundTask = New BackgroundTask()

  Protected Overrides Sub OnStart(ByVal args() As String)
    objTask.StartTasks()

  End Sub

  Protected Overrides Sub OnStop()
    objTask.StopTasks()

  End Sub

End Class
