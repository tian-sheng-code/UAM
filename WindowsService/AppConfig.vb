Imports System.Configuration
Imports System.Reflection

Public Class AppConfig

  Public Shared Instance As AppConfig = New AppConfig()

  'Private _config As Configuration
  'Private _settings As AppSettingsSection

  Public Function GetProperty(propertyName As String) As String
    Return GeneralManager.Items(propertyName)
    'Return _settings.Settings.Item(propertyName).Value
  End Function

  Public Sub SetProperty(propertyName As String, propertyValue As String)
    GeneralManager.SetConfig(propertyName, propertyValue)
    '_settings.Settings.Item(propertyName).Value = propertyValue
    '_config.Save(ConfigurationSaveMode.Modified)
  End Sub

  Public Sub New()
    '_config = ConfigurationManager.OpenExeConfiguration(Assembly.GetEntryAssembly().Location)
    '_settings = _config.AppSettings
  End Sub

  Protected Overrides Sub Finalize()
    MyBase.Finalize()
  End Sub

End Class
