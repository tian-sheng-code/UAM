Imports System.IO
Imports System.Configuration
Public Class DeploymentManager

  Public Shared ReadOnly Property DeploymentConfiguration(ByVal rStrVar As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns pre-configured value.                                    ---
    '-----------------------------------------------------------------------------------------

    Get

      Dim strReturn As String = ""

      '--------------------------------------------------------------------------------------
      '--- ICOF Setting
      '--------------------------------------------------------------------------------------
     

      'Select Case rStrVar
      '  Case "DB_SERVER"
      '    strReturn = "sgdc2-icof-web1.icof.com.sg"
      '  Case "DB_DATABASE"
      '    strReturn = "UAM_Set1"
      '  Case "DB_USERID"
      '    strReturn = "uam_apps_user"
      '  Case "DB_PASSWORD"
      '    strReturn = "2+Ng5k64/Rc="
      '  Case "DBCR_USERID"
      '    strReturn = "uam_apps_user"
      '  Case "DBCR_PASSWORD"
      '    strReturn = "2+Ng5k64/Rc="
      '  Case "SYSTEM_EMAIL"
      '    strReturn = "no_reply@icofgroup.com"
      '  Case "LOGIN_LOGO"
      '    strReturn = "C001.gif"
      '  Case "REPORT_LOGO"
      '    strReturn = "C001.png"
      '  Case "LOGIN_COMPANYNAME"
      '    strReturn = "ICOF"
      '  Case "AD_SERVER"
      '    strReturn = "LDAP://GWW-SG-DC-01"
      '  Case "AD_USER"
      '    strReturn = "Administrator"
      '  Case "AD_PASSWORD"
      '    strReturn = "4PFlwZTwRCHwUoP7kfifBg=="
      '  Case "SYSTEM_PATH"
      '    strReturn = "http://sgdc2-icof-web1/uam/"
      '  Case "SMTP_HOST"
      '    strReturn = "casarray01.njinf.local"
      'End Select

      'Select Case rStrVar
      '  Case "DB_SERVER"
      '    strReturn = "sgdc2-icof-web1.icof.com.sg\OtherSQLServer"
      '  Case "DB_DATABASE"
      '    strReturn = "UAM_Set2"
      '  Case "DB_USERID"
      '    strReturn = "uam_apps_user"
      '  Case "DB_PASSWORD"
      '    strReturn = "2+Ng5k64/Rc="
      '  Case "DBCR_USERID"
      '    strReturn = "uam_apps_user"
      '  Case "DBCR_PASSWORD"
      '    strReturn = "2+Ng5k64/Rc="
      '  Case "SYSTEM_EMAIL"
      '    strReturn = "no_reply@icofgroup.com"
      '  Case "LOGIN_LOGO"
      '    strReturn = "C001.gif"
      '  Case "REPORT_LOGO"
      '    strReturn = "C001.png"
      '  Case "LOGIN_COMPANYNAME"
      '    strReturn = "ICOF"
      '  Case "AD_SERVER"
      '    strReturn = "LDAP://GWW-SG-DC-01"
      '  Case "AD_USER"
      '    strReturn = "Administrator"
      '  Case "AD_PASSWORD"
      '    strReturn = "4PFlwZTwRCHwUoP7kfifBg=="
      '  Case "SYSTEM_PATH"
      '    strReturn = "http://sgdc2-icof-web1/uam_other/"
      '  Case "SMTP_HOST"
      '    'strReturn = "10.70.70.60"
      '    'strReturn = "192.168.80.104"
      '    strReturn = "casarray01.njinf.local"
      'End Select

      Select Case rStrVar
        Case "DB_SERVER"
          'strReturn = "192.168.71.19"
          'strReturn = "192.168.71.18\SQLEXPRESS"
          'strReturn = "192.168.71.220"
          'strReturn = ".\SQLEXPRESS"
          strReturn = GeneralManager.GetExeConfiguration("DB_SERVER")
        Case "DB_DATABASE"
          'strReturn = "UserAccessManagement"
          'strReturn = "UserAccessManagement2"
          'strReturn = "UserAccessManagement_Training"
          strReturn = GeneralManager.GetExeConfiguration("DB_DATABASE")
        Case "DB_USERID"
          'strReturn = "UserAccessManagement"
          strReturn = GeneralManager.GetExeConfiguration("DB_USERID")
        Case "DB_PASSWORD"
          'strReturn = "XJzynYE5bIIClSfQVNf5/Q=="
          strReturn = GeneralManager.GetExeConfiguration("DB_PASSWORD")
        Case "DBCR_USERID"
          'strReturn = "UserAccessManagement"
          strReturn = GeneralManager.GetExeConfiguration("DB_USERID")
        Case "DBCR_PASSWORD"
          'strReturn = "uamanagement"
          strReturn = GeneralManager.GetExeConfiguration("DB_PASSWORD")
        Case "SYSTEM_EMAIL"
          'strReturn = "no_reply@icofgroup.com"
          strReturn = GeneralManager.GetExeConfiguration("SYSTEM_EMAIL")
        Case "LOGIN_LOGO"
          strReturn = "C001.gif"
        Case "REPORT_LOGO"
          strReturn = "C001.png"
        Case "LOGIN_COMPANYNAME"
          strReturn = "ICOF"
        Case "AD_SERVER"
          strReturn = "LDAP://GWW-SG-DC-01"
        Case "AD_USER"
          strReturn = "Administrator"
        Case "AD_PASSWORD"
          strReturn = "4PFlwZTwRCHwUoP7kfifBg=="
        Case "SYSTEM_PATH"
          'strReturn = "http://192.168.71.19/UserAccessManagement2/"
          'strReturn = "http://192.168.71.220/uam_uat/"
          strReturn = GeneralManager.GetExeConfiguration("SYSTEM_PATH")
        Case "SMTP_HOST"
          'strReturn = "10.70.70.60"
          'strReturn = "192.168.80.104"
          'strReturn = "casarray01.njinf.local"
          'strReturn = "localhost"
          strReturn = GeneralManager.GetExeConfiguration("SMTP_HOST") 

      End Select

      If (Trim(strReturn) = "") Then

      End If

      Return strReturn

    End Get

  End Property

  
End Class
