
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

      'If (HttpContext.Current.Request.ServerVariables("URL").StartsWith("/UserAccessManagement2/", StringComparison.OrdinalIgnoreCase)) Then
      Select Case rStrVar
        Case "DB_SERVER"
          strReturn = "192.168.71.18"
          'strReturn = "192.168.71.19"
          'strReturn = "192.168.71.220"
          'strReturn = ".\SQLEXPRESS"
          'strReturn = "GWW-SG-LP-00128\SQLEXPRESS"
        Case "DB_DATABASE"
          'strReturn = "UserAccessManagement"
          strReturn = "UserAccessManagement2"
          'strReturn = "UserAccessManagement_Training"
          'strReturn = "UAMMasterTest"
          'strReturn = "UAM2"
          'strReturn = "UAM1PRD"
          'strReturn = "UserAccessManagement_Training"
          'strReturn = "UAM_Set2_Backup"
        Case "DB_USERID"
          strReturn = "UserAccessManagement"
        Case "DB_PASSWORD"
          strReturn = "XJzynYE5bIIClSfQVNf5/Q=="
        Case "DBCR_USERID"
          strReturn = "UserAccessManagement"
        Case "DBCR_PASSWORD"
          strReturn = "XJzynYE5bIIClSfQVNf5/Q=="
        Case "SYSTEM_EMAIL"
          strReturn = "no_reply@icofgroup.com"
        Case "LOGIN_LOGO"
          strReturn = "C001.gif"
        Case "REPORT_LOGO"
          strReturn = "C001.png"
        Case "LOGIN_COMPANYNAME"
          strReturn = "ICOF"
        Case "LOGIN_COMPANYCODE"
          strReturn = "C001"
        Case "AD_SERVER"
          'strReturn = "LDAP://192.168.71.97/DC=adtest,DC=local"
          'strReturn = "LDAP://GWW-SG-DC-01"
          strReturn = "LDAP://icof.com.sg"
        Case "AD_USER"
          'strReturn = "adtest.local\Administrator"
          strReturn = "Administrator"
        Case "AD_PASSWORD"
          'strReturn = "3liYZPC76txCkQQabIrpJw=="
          strReturn = "4PFlwZTwRCHwUoP7kfifBg=="
        Case "AD_SERVER2"
          strReturn = "LDAP://ADDC650ICOFG002.icofgroup.coe.local"
        Case "AD_USER2"
          strReturn = "Administrator"
        Case "AD_PASSWORD2"
          strReturn = "zTbgwFO68yb0O3vSe6NKeA=="
          'Case "FILTER_DATA"
          '  strReturn = "0"
          '  'set 0: for no filter, set 1: for filter based Employee master
          'Case "COMPANY_GROUP"
          '  strReturn = "UAM DEV"
          '  'set "UAM" for MMH, set "UAM-Other" for non-MMH, 
          'Case "AD_MANDATORY"
          '  strReturn = "1" 'Set 0 to made AD as non-mandatory, 1 mandatory 
          'Case "EMAIL_BCC"
          '  strReturn = ";indri.halim@icofgroup.com;fransisca.t@icofgroup.com"
          '  'for testing purpose, LIVE -> set ";"
        Case "UAM_SITE_NAME"
          'set "UAM MMH" or "UAM Other" to filter insured entities in ICTS
          strReturn = "UAM Other"
        Case "EMAIL_SERVER"
          'validate email and email pwd 
          strReturn = "LDAP://192.168.80.170"
      End Select
      '      End If



      'Select Case rStrVar
      '  Case "DB_SERVER"
      '    strReturn = "sgdc2-icof-web1.icof.com.sg\OtherSQLServer" '"192.168.71.21"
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
      '  Case "UAM_SITE_NAME"
      '    'set "UAM MMH" or "UAM Other" to filter insured entities in ICTS
      '    strReturn = "UAM MMH"
      '  Case "EMAIL_SERVER"
      '    'validate email and email pwd 
      '    strReturn = "LDAP://192.168.80.170"
      'End Select

      If (Trim(strReturn) = "") Then
        GeneralManager.RedirectToErrorPage()
      End If

      Return strReturn

    End Get

  End Property

End Class
