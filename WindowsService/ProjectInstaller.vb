Imports System.ComponentModel
Imports System.Configuration.Install

Public Class ProjectInstaller

    Public Sub New()
        MyBase.New()

        'This call is required by the Component Designer.
        InitializeComponent()

        'Add initialization code after the call to InitializeComponent

    End Sub

  Public Overrides Sub Install(stateSaver As IDictionary)
    setServiceName()
    MyBase.Install(stateSaver)
  End Sub

  Public Overrides Sub Uninstall(savedState As IDictionary)
    setServiceName()
    MyBase.Uninstall(savedState)
  End Sub

  Public Sub setServiceName()
    Dim strName = Me.Context.Parameters("servicename").ToString()
    Me.ServiceInstaller1.DisplayName = strName
    Me.ServiceInstaller1.ServiceName = strName
    Me.ServiceInstaller1.Description = strName
  End Sub

End Class
