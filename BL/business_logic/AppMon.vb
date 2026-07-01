Imports System.Data.SqlClient
Imports AppMonProfilerNET48
Imports AppMon
Imports AppMon.Model
Imports AppMonService
Imports System.Threading
Imports System.Web
Imports System.Web.UI


Public NotInheritable Class AppMonLogging

    Private Shared ReadOnly AppMgr As AppMonConfigurationManager = InitializeAppMgr()
    Private Sub New()
    End Sub

    ' Initialize the AppMgr only once
    Private Shared Function InitializeAppMgr() As AppMonConfigurationManager
        Dim manager = New AppMonConfigurationManager()
        manager.ProjectCode = "UAM"
        manager.Instance = GeneralManager.GetUAMSiteName
        manager.ApplicationVersion = GeneralManager.GetVersion
        manager.ProfilerEndPoint = String.Format(GeneralManager.getAppMonAccessLogEndPoint, "AppMonProfiler")
        manager.EncryptedKey = GeneralManager.getAppMonSecretKey
        manager.IsEnabled = IIf(GeneralManager.GetAppMonProfilerEnable = "Y", True, False)
        Return manager
    End Function

    Public Shared Sub AppMon(ByVal objUser As User, ByVal httpContext As Object, ByVal success As Boolean, ByRef rObjMessage As MessageObject)

        Dim objListUser As List(Of User) = Nothing
        Dim userRoles As String = String.Empty

        Try

            objListUser = UserDB.GetUserGroups(objUser.Company_Code, objUser.User_ID, rObjMessage, "")
            userRoles = String.Join(",", objListUser.Select(Function(x) x.Group_Code).ToList())

            AppEvent.AppMonOptions.AccessLogEndPoint = String.Format(GeneralManager.getAppMonAccessLogEndPoint, "AccessLogs")
            AppEvent.AppMonOptions.EncryptedKey = GeneralManager.getAppMonSecretKey

            Dim eventData = New AuthEventData(GeneralManager.GetUAMSiteName, objUser.User_ID, objUser.User_Name, userRoles, httpContext)


            Task.Factory.StartNew(
                Sub()
                    AppEvent.AddAuthEvent(
                        If(GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL, AuthEventSource.EmailAD, AuthEventSource.ApplicationPassword),
                        If(success, AuthEventValue.LoginSuccess, AuthEventValue.LoginFailed),
                        eventData
                    )
                End Sub,
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            )

        Catch ex As Exception
            GeneralManager.Log($"Err: AppMon: " + "[" + objUser.User_ID + "]  {ex.ToString()}")
        End Try

    End Sub
    Public Shared Sub AppMonProfiler_Init()

        AppMonProfiler.Initialize()

    End Sub


    Public Shared Sub Request(type As String)

        Try

            If (GeneralManager.GetAppMonProfilerEnable = "Y") Then

                Dim url As String = HttpContext.Current.Request.Url.ToString()
                If (url.Contains("localhost")) Then
                    Return
                End If

                If (type = "Begin") Then
                    AppMonProfiler.BeginRequest(AppMgr)
                Else

                    If Not (String.IsNullOrEmpty(GeneralManager.GetCurrentUserID)) Then
                        AppMonProfiler.userId = GeneralManager.GetCurrentUserID
                    End If

                    AppMonProfiler.EndRequest()

                End If

            End If

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: AppMonProfiler_Init:profilerEndPoint: [" + AppMgr.ProfilerEndPoint + "]", ex.ToString)
        End Try

    End Sub


    Public Shared Function StepWithProfiler(moduleName As String,
                                        Optional label As String = "",
                                        Optional data As Object = Nothing,
                                        Optional sqlQuery As String = "") As IDisposable

        Dim url As String = ""
        If HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request IsNot Nothing Then
            url = HttpContext.Current.Request.Url.ToString()
        End If

        If String.IsNullOrEmpty(url) Then
            Return New NoOpDisposable()
        End If

        Dim userID As String = GeneralManager.GetCurrentUserID()
        If String.IsNullOrEmpty(userID) Then
        End If

        If url.Contains("localhost") _
           OrElse String.IsNullOrEmpty(userID) _
           OrElse userID.Trim().ToUpper() = "ADMIN" Then

            Return New NoOpDisposable()
        End If

        Request("Begin")
        AppMonHttpContextManager.SetModuleName(moduleName)

        Dim stepObj As IDisposable = AppMonProfiler.Step(label, data, sqlQuery)
        If stepObj Is Nothing Then
            Return New NoOpDisposable()
        End If

        Return New DisposableStepWrapper(stepObj)
    End Function



    Public Shared Function UseSqlClientListener(ByVal enableSQLLog As Boolean, Optional Label As String = "", Optional Data As Object = Nothing, Optional ByVal completeSQLquery As Boolean = False) As IDisposable
        If (GeneralManager.GetAppMonProfilerEnable = "Y") Then

            If Not (String.IsNullOrEmpty(GeneralManager.GetCurrentUserID)) Then
                AppMonProfiler.userId = GeneralManager.GetCurrentUserID
            End If

            Dim SqlClientListener As New AppMonProfilerSqlClientListener()
            SqlClientListener.enableSQLLog = enableSQLLog

            If Not String.IsNullOrEmpty(Label) Then
                SqlClientListener.ExtendFunctions(Label, Data, completeSQLquery)
            End If

            Return SqlClientListener
        Else
            Return New NoOpDisposable()
        End If
    End Function



    Private Class NoOpDisposable
        Implements IDisposable
        Public Sub Dispose() Implements IDisposable.Dispose
            ' No operation needed
        End Sub
    End Class

    Private Class DisposableStepWrapper
        Implements IDisposable

        Private ReadOnly _step As IDisposable

        Public Sub New(stepObj As IDisposable)
            _step = stepObj
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            _step?.Dispose()
            Request("End")
        End Sub
    End Class




End Class



