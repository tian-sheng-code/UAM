

Imports ITSM.Logging.Contracts
Imports ITSM.Logging.Contracts.Abstractions
Imports ITSM.Logging.Contracts.Extensions
Imports ITSM.Logging.Contracts.Logging
Imports ITSM.Logging.Contracts.Options

Public NotInheritable Class ITSMLogging
    Private Sub New()
    End Sub

    Private Shared ReadOnly _LoggerFactory As IITSMLoggerFactory = New ITSMLoggerFactory()

    Public Shared Property logger As ILog

    Public Shared Function CreateLogger(Of TIndividualLogEntrySource)() As ILog
        Dim standardOptions = New StandardITSMProviderOptions With {
            .ITSMEndpointUrl = GeneralManager.GetITSMEndpointUrl,
            .LogLevel = LogLevel.Error,
            .ProjectCode = "UAM"
        }

        Dim ccOptions = New ITSMClientCredentialOptions With {
            .OAuthResourceUrl = GeneralManager.GetOAuthResourceUrl,
            .UserId = "UAM",
            .ClientId = GeneralManager.GetITSMClientId,
            .ClientSecret = GeneralManager.GetITSMClientSecret
        }

        logger = _LoggerFactory _
            .GetClientCredentialLogger(Of TIndividualLogEntrySource)(
                Function(builder)
                    Return builder _
                        .WithStandardOptions(standardOptions) _
                        .WithClientCredentialOptions(ccOptions) _
                        .WithLocationSite("GATEWAY WEST") _
                        .WithIsEnabled(True)
                End Function)

        Return logger
    End Function

    Public Shared Sub Log(ex As Exception)
        ITSMLogging.logger.Error(ex, $"[{GeneralManager.GetUAMSiteName}][{GeneralManager.GetCurrentUserID}]-" + ex.ToString())
        'Dim test = ITSMLogging.logger.LogIncident(LogLevel.Error, ex, ex.Message, "undefined")
    End Sub
End Class

Public NotInheritable Class GlobalExceptionHandler
    Private Sub New()
    End Sub

    Public Shared Sub Register()
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf UnhandledException
    End Sub

    Private Shared Sub UnhandledException(ByVal sender As Object, ByVal e As UnhandledExceptionEventArgs)
        Dim exception = TryCast(e.ExceptionObject, Exception)
        ITSMLogging.logger.Error(exception, exception.Message)
    End Sub
End Class

Public Class ITSMProviderIndividualLogEntry
    Inherits AbstractIndividualLogEntry

    Private ReadOnly _source As IIndividualLogEntrySource

    Public Sub New(ByVal source As IIndividualLogEntrySource)
        MyBase.New(source)
        _source = source
    End Sub

    Public Overrides Function GetApplicationCode() As String
        Return _source.GetApplicationCode()
    End Function

    Public Overrides Function GetUserId() As String
        Return GeneralManager.GetCurrentUserID
    End Function

    Public Overrides Function GetPayload() As Object
        Return _source.GetPayload()
    End Function

    Public Overrides Function GetControllerName() As String
        Return _source.GetControllerName()
    End Function

    Public Overrides Function GetActionName() As String
        Return _source.GetActionName()
    End Function

    Public Overrides Function GetRequestMethod() As String
        Return _source.GetRequestMethod()
    End Function

    Public Overrides Function GetRequestPath() As String
        Return _source.GetRequestPath()
    End Function

    Public Overrides Function GetEnvironment() As String
        Return _source.GetEnvironment()
    End Function

    Public Overrides Function GetIPAddress() As String
        Return _source.GetIPAddress()
    End Function

    Public Overrides Function GetHost() As String
        Return _source.GetHost()
    End Function

    Public Overrides Function GetLocationSite() As String
        Return _source.GetLocationSite()
    End Function
End Class
