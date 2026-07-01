Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web
Imports Newtonsoft.Json


Public Class EmployeeDB

#Region "Private Functions"

    Private Shared Function GetEmployeeTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Employee_ID"
                Return "a.Emp_ID"
            Case "Employee_ID DESC"
                Return "a.Emp_ID Desc"
            Case "Pseudo_ID"
                Return "a.Pseudo_ID"
            Case "Pseudo_ID DESC"
                Return "a.Pseudo_ID Desc"
            Case "Joined_Date"
                Return "a.Joined_Date"
            Case "Joined_Date DESC"
                Return "a.Joined_Date Desc"
            Case "OfficialLast_Date"
                Return "a.OfficialLast_Date"
            Case "OfficialLast_Date DESC"
                Return "a.OfficialLast_Date Desc"
            Case "Employee_Name DESC"
                Return "a.Emp_Name Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "OrgStruct_Short_Name"
                Return "c.Short_Name"
            Case "OrgStruct_Short_Name DESC"
                Return "c.Short_Name Desc"
            Case Else 'User_Name
                Return "a.Emp_Name"
        End Select

    End Function

    Private Shared Function GetEmployeeListTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Employee_ID"
                Return "a.Emp_ID"
            Case "Employee_ID DESC"
                Return "a.Emp_ID Desc"
            Case "Pseudo_ID"
                Return "a.Pseudo_ID"
            Case "Pseudo_ID DESC"
                Return "a.Pseudo_ID Desc"
            Case "Employee_Name DESC"
                Return "a.Emp_Name Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "OrgStruct_Short_Name"
                Return "c.Short_Name"
            Case "OrgStruct_Short_Name DESC"
                Return "c.Short_Name Desc"
            Case "Email"
                Return "d.Email"
            Case "Email DESC"
                Return "d.Email Desc"
            Case Else 'User_Name
                Return "a.Emp_Name"
        End Select

    End Function

    Private Shared Function GetEmployeeEmailTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Email"
                Return "a.Email"
            Case "Email DESC"
                Return "a.Email Desc"
            Case "Primary"
                Return "a.[Primary]"
            Case "Primary DESC"
                Return "a.[Primary] Desc"
            Case Else 'User_Name
                Return "a.[Primary] Desc,a.Email"
        End Select

    End Function

    Private Shared Function GetDelegationTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Delegation List.                        ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "approver_name"
                Return "b.User_Name"
            Case "approver_name desc"
                Return "b.User_Name DESC"
            Case "delegatee_name"
                Return "c.User_Name"
            Case "delegatee_name desc"
                Return "c.User_Name DESC"
            Case "delegate_from"
                Return "a.Delegate_Period_From"
            Case "delegate_from desc"
                Return "a.Delegate_Period_From DESC"
            Case "delegate_to"
                Return "a.Delegate_Period_To"
            Case "delegate_to desc"
                Return "a.Delegate_Period_To DESC"
            Case Else
                Return "a.Delegate_Period_From DESC"
        End Select

    End Function

    Private Shared Function GetMasterEmployeeBankTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Delegation List.                        ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "bank_code"
                Return "a.bank_code"
            Case "bank_code desc"
                Return "a.bank_code DESC"
            Case "bank_short_name"
                Return "a.bank_short_name"
            Case "bank_short_name desc"
                Return "a.bank_short_name DESC"
            Case "achbank_code"
                Return "b.achbank_code"
            Case "achbank_code desc"
                Return "b.achbank_code DESC"
            Case "bank_name"
                Return "b.description "
            Case "bank_name desc"
                Return "b.description DESC"
            Case Else
                Return "b.description DESC"
        End Select

    End Function


#End Region

#Region "Public Functions"

    '--- updated 16/04/16

    Public Shared Function GetEmployees(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                      ByVal rStrPseudoID As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String,
                                      ByVal rStrStatus As String, ByVal rStrReportingTo As String, ByVal rStrHODID As String,
                                      ByVal rStrJoinedDateFrom As String, ByVal rStrJoinedDateTo As String, ByVal rStrConnString As String,
                                      ByRef rObjMessage As MessageObject, ByVal rStrSort As String,
                                      Optional ByVal rBlnIncludeDelegatee As Boolean = True,
                                      Optional ByVal rBlnExcludePendingExitClearance As Boolean = False,
                                      Optional ByVal rStrBankAccountStatus As String = "",
                                      Optional ByVal rStrBankAccountName As String = "",
                                      Optional ByVal rStrBankAccountBranch As String = "") As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = 0
            '------------------------------------------------------------------------------------------------
            '--- Own Department : employee list under own department and employee itself
            strSQL = ""
            strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID,a.Emp_Name, a.Pseudo_ID, "
            strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, c.OrgStruct_Description, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
            strSQL = strSQL & "       a.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
            strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
            strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
            strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
            strSQL = strSQL & "		  ,BankAccount_ACHBranchCode "
            strSQL = strSQL & "       ,BankAccount_BankCode "
            strSQL = strSQL & "       ,BankAccount_BranchCode "
            strSQL = strSQL & "	      ,BankAccount_Name "
            strSQL = strSQL & "       ,BankAccount_No "
            strSQL = strSQL & "       ,mb.Bank_Short_Name As BankAccount_BankName "
            strSQL = strSQL & "       ,mbb.Branch_Description as BankAccount_BankBranchName "
            strSQL = strSQL & "       ,mbb.Swift_Code As BankAccount_Swift_Code "
            strSQL = strSQL & "	      ,BankAccount_Status "
            strSQL = strSQL & "From   Employee_Head As a "
            strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus As b On a.Status = b.Code And a.Company_Code = b.Company_Code And b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head As c On a.OrgStruct_Code = c.OrgStruct_Code And a.Company_Code = c.Company_Code "
            strSQL = strSQL & "         Left Join Master_Bank mb on mb.Bank_Code = BankAccount_BankCode "
            strSQL = strSQL & "         Left Join Master_BankBranch mbb On mbb.Bank_Code = BankAccount_BankCode And mbb.Branch_Code = BankAccount_BranchCode And mbb.ACHBranch_Code = BankAccount_ACHBranchCode "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
            strSQL = strSQL & " And   (a.Emp_ID       Like @emp_id) "
            strSQL = strSQL & " And   (a.Emp_Name     Like @emp_name) "
            strSQL = strSQL & " And   (a.Pseudo_ID    Like @pseudo_id) "
            strSQL = strSQL & " And   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) Or @joined_date_from  Is null) "
            strSQL = strSQL & " And   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) Or @joined_date_to  Is null) "
            strSQL = strSQL & " And   (a.OrgStruct_Code = @orgstruct_code Or @orgstruct_code Is null)  "
            strSQL = strSQL & " And   (a.Status         = @status Or @status Is null) "
            strSQL = strSQL & " And   (a.Dept_Code      = @dept_code Or @dept_code Is null) "
            strSQL = strSQL & " And   (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) "
            strSQL = strSQL & " And   (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is Null) "
            strSQL = strSQL & " And   (mbb.Branch_Description Like @Branch_Description or @Branch_Description Is Null) "
            If rBlnExcludePendingExitClearance = True Then
                strSQL = strSQL & " And (a.PhysicalLast_Date Is null) "
            End If
            If rStrReportingTo <> "" Or rStrHODID <> "" Then
                strSQL = strSQL & " And  (a.Emp_ID In (@reporting_to,@hod_id) Or a.Reporting_To In (@reporting_to,@hod_id)  Or a.HOD_ID In(@reporting_to,@hod_id)) "
            End If

            If rBlnIncludeDelegatee Then
                '--- Delegatee Department : combine with delegated employee list
                strSQL = strSQL & "  UNION  "
                strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name,a.Pseudo_ID, "
                strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, c.OrgStruct_Description, a.Status, b.Description As xStatusDesc, a.Joined_Date, "
                strSQL = strSQL & "       a.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
                strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
                strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
                strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
                strSQL = strSQL & "		  ,BankAccount_ACHBranchCode "
                strSQL = strSQL & "       ,BankAccount_BankCode "
                strSQL = strSQL & "       ,BankAccount_BranchCode "
                strSQL = strSQL & "	      ,BankAccount_Name "
                strSQL = strSQL & "       ,BankAccount_No "
                strSQL = strSQL & "       ,mb.Bank_Short_Name As BankAccount_BankName "
                strSQL = strSQL & "       ,mbb.Branch_Description as BankAccount_BankBranchName "
                strSQL = strSQL & "       ,mbb.Swift_Code As BankAccount_Swift_Code "
                strSQL = strSQL & "	      ,BankAccount_Status "
                strSQL = strSQL & "From   Employee_Head as a "
                strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
                strSQL = strSQL & "         Left Join Master_Bank mb on mb.Bank_Code = BankAccount_BankCode "
                strSQL = strSQL & "         Left Join Master_BankBranch mbb On mbb.Bank_Code = BankAccount_BankCode And mbb.Branch_Code = BankAccount_BranchCode And mbb.ACHBranch_Code = BankAccount_ACHBranchCode "
                strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
                strSQL = strSQL & " and   (a.Emp_ID       like @emp_id) "
                strSQL = strSQL & " and   (a.Emp_Name     like @emp_name) "
                strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id) "
                strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null) "
                strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null) "
                strSQL = strSQL & " and   (a.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null)  "
                strSQL = strSQL & " and   (a.Status       = @status or @status is null) "
                strSQL = strSQL & " and   (a.Dept_Code    = @dept_code or @dept_code is null) "
                strSQL = strSQL & " And   (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) "
                strSQL = strSQL & " And   (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is null) "
                strSQL = strSQL & " And   (mbb.Branch_Description Like @Branch_Description Or @Branch_Description Is null) "
                If rBlnExcludePendingExitClearance = True Then
                    strSQL = strSQL & " and (a.PhysicalLast_Date is null) "
                End If
                If rStrReportingTo <> "" Or rStrHODID <> "" Then
                    strSQL = strSQL & " and   ((a.Reporting_To IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112))) or "
                    strSQL = strSQL & "        (a.HOD_ID IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112)))) "

                    strSQL = strSQL & "  UNION  "
                    '--- combine with requester employee if any delegation
                    strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name,a.Pseudo_ID, "
                    strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, c.OrgStruct_Description, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
                    strSQL = strSQL & "       a.Reporting_To,  a.OfficialLast_Date, a.PhysicalLast_Date "
                    strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
                    strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
                    strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
                    strSQL = strSQL & "		  ,BankAccount_ACHBranchCode "
                    strSQL = strSQL & "       ,BankAccount_BankCode "
                    strSQL = strSQL & "       ,BankAccount_BranchCode "
                    strSQL = strSQL & "	      ,BankAccount_Name "
                    strSQL = strSQL & "       ,BankAccount_No "
                    strSQL = strSQL & "       ,mb.Bank_Short_Name As BankAccount_BankName "
                    strSQL = strSQL & "       ,mbb.Branch_Description as BankAccount_BankBranchName "
                    strSQL = strSQL & "       ,mbb.Swift_Code As BankAccount_Swift_Code "
                    strSQL = strSQL & "	      ,BankAccount_Status "
                    strSQL = strSQL & "From   Employee_Head as a "
                    strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
                    strSQL = strSQL & "         Left Join Master_Bank mb on mb.Bank_Code = BankAccount_BankCode "
                    strSQL = strSQL & "         Left Join Master_BankBranch mbb On mbb.Bank_Code = BankAccount_BankCode And mbb.Branch_Code = BankAccount_BranchCode And mbb.ACHBranch_Code = BankAccount_ACHBranchCode "
                    strSQL = strSQL & "Where  a.Emp_ID in "
                    strSQL = strSQL & "       (Select distinct Requester_ID From Requester_Delegation where Delegatee_ID in (@reporting_to,@hod_id) "
                    strSQL = strSQL & "       and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112))"
                    strSQL = strSQL & "       And   (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) "
                    strSQL = strSQL & " And   (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is null) "
                    strSQL = strSQL & " And   (mbb.Branch_Description Like @Branch_Description Or @Branch_Description Is null) "
                    If rBlnExcludePendingExitClearance = True Then
                        strSQL = strSQL & " and (a.PhysicalLast_Date is null) "
                    End If
                End If
            End If

            If rStrReportingTo <> "" Or rStrHODID <> "" Then

                strSQL = strSQL & "  UNION  "

                '--- Own Department : combine with transfer employee which has 'P' status
                strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
                strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, c.OrgStruct_Description, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
                strSQL = strSQL & "       h.Reporting_To,  a.OfficialLast_Date, a.PhysicalLast_Date "
                strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
                strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
                strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
                strSQL = strSQL & "		  ,BankAccount_ACHBranchCode "
                strSQL = strSQL & "       ,BankAccount_BankCode "
                strSQL = strSQL & "       ,BankAccount_BranchCode "
                strSQL = strSQL & "	      ,BankAccount_Name "
                strSQL = strSQL & "       ,BankAccount_No "
                strSQL = strSQL & "       ,mb.Bank_Short_Name As BankAccount_BankName "
                strSQL = strSQL & "       ,mbb.Branch_Description as BankAccount_BankBranchName "
                strSQL = strSQL & "       ,mbb.Swift_Code As BankAccount_Swift_Code "
                strSQL = strSQL & "	      ,BankAccount_Status "
                strSQL = strSQL & "From   Employee_Head as a "
                strSQL = strSQL & "         INNER Join Employee_TransferHistory h on h.Company_Code = a.Company_Code and h.Emp_ID = a.Emp_ID and h.Status = @transfer_pendingstatus "
                strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
                strSQL = strSQL & "         Left Join Master_Bank mb on mb.Bank_Code = BankAccount_BankCode "
                strSQL = strSQL & "         Left Join Master_BankBranch mbb On mbb.Bank_Code = BankAccount_BankCode And mbb.Branch_Code = BankAccount_BranchCode And mbb.ACHBranch_Code = BankAccount_ACHBranchCode "
                strSQL = strSQL & "Where  (a.Company_Code = @company_code)  "
                strSQL = strSQL & " and   (a.Emp_ID       like @emp_id)  "
                strSQL = strSQL & " and   (a.Emp_Name     like @emp_name)  "
                strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id)  "
                strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null)  "
                strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null)  "
                strSQL = strSQL & " and   (a.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null)  "
                strSQL = strSQL & " and   (a.Status       = @status or @status is null)  "
                strSQL = strSQL & " and   (a.Dept_Code    = @dept_code or @dept_code is null) "
                strSQL = strSQL & "       And   (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) "
                strSQL = strSQL & " And   (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is null) "
                strSQL = strSQL & " And   (mbb.Branch_Description Like @Branch_Description Or @Branch_Description Is null) "
                If rStrReportingTo <> "" Or rStrHODID <> "" Then
                    strSQL = strSQL & " and   (h.Reporting_To IN (@reporting_to,@hod_id) or  h.HOD_ID IN(@reporting_to,@hod_id)) "
                End If
                If rBlnExcludePendingExitClearance = True Then
                    strSQL = strSQL & " and (a.PhysicalLast_Date is null) "
                End If
                If rBlnIncludeDelegatee Then
                    strSQL = strSQL & "  UNION  "
                    '--- Delegated Department : combine with transfer employee which has 'P' status
                    strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
                    strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, c.OrgStruct_Description, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
                    strSQL = strSQL & "       h.Reporting_To,  a.OfficialLast_Date, a.PhysicalLast_Date "
                    strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
                    strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
                    strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
                    strSQL = strSQL & "		  ,BankAccount_ACHBranchCode "
                    strSQL = strSQL & "       ,BankAccount_BankCode "
                    strSQL = strSQL & "       ,BankAccount_BranchCode "
                    strSQL = strSQL & "	      ,BankAccount_Name "
                    strSQL = strSQL & "       ,BankAccount_No "
                    strSQL = strSQL & "       ,mb.Bank_Short_Name As BankAccount_BankName "
                    strSQL = strSQL & "       ,mbb.Branch_Description as BankAccount_BankBranchName "
                    strSQL = strSQL & "       ,mbb.Swift_Code As BankAccount_Swift_Code "
                    strSQL = strSQL & "	      ,BankAccount_Status "
                    strSQL = strSQL & "From   Employee_Head as a "
                    strSQL = strSQL & "         INNER Join Employee_TransferHistory h on h.Company_Code = a.Company_Code and h.Emp_ID = a.Emp_ID and h.Status = @transfer_pendingstatus "
                    strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
                    strSQL = strSQL & "         Left Join Master_Bank mb on mb.Bank_Code = BankAccount_BankCode "
                    strSQL = strSQL & "         Left Join Master_BankBranch mbb On mbb.Bank_Code = BankAccount_BankCode And mbb.Branch_Code = BankAccount_BranchCode And mbb.ACHBranch_Code = BankAccount_ACHBranchCode "
                    strSQL = strSQL & "Where  (a.Company_Code = @company_code)  "
                    strSQL = strSQL & " and   (a.Emp_ID       like @emp_id)  "
                    strSQL = strSQL & " and   (a.Emp_Name     like @emp_name)  "
                    strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id)  "
                    strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null)  "
                    strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null)  "
                    strSQL = strSQL & " and   (a.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null)  "
                    strSQL = strSQL & " and   (a.Status       = @status or @status is null)  "
                    strSQL = strSQL & " and   (a.Dept_Code    = @dept_code or @dept_code is null) "
                    strSQL = strSQL & "       And   (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) "
                    strSQL = strSQL & " And   (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is null) "
                    strSQL = strSQL & " And   (mbb.Branch_Description Like @Branch_Description Or @Branch_Description Is null) "
                    If rBlnExcludePendingExitClearance = True Then
                        strSQL = strSQL & " and (a.PhysicalLast_Date is null) "
                    End If
                    strSQL = strSQL & " and   ((h.Reporting_To IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112))) or "
                    strSQL = strSQL & "        (h.HOD_ID IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112)))) "
                End If
            End If

            strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
            sqlCmd.Parameters.AddWithValue("@pseudo_id", "%" & rStrPseudoID & "%")
            ' Indri 2013.04.22 Add Joined Date parameter for search
            sqlCmd.Parameters.AddWithValue("@joined_date_from", IIf(rStrJoinedDateFrom = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateFrom)))
            sqlCmd.Parameters.AddWithValue("@joined_date_to", IIf(rStrJoinedDateTo = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateTo)))
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@hod_id", IIf(rStrHODID = "", DBNull.Value, rStrHODID))
            sqlCmd.Parameters.AddWithValue("@reporting_to", IIf(rStrReportingTo = "", DBNull.Value, rStrReportingTo))
            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@transfer_pendingstatus", GeneralManager.GetStatusPending)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@dept_code", IIf(rStrDepartmentCode = "", DBNull.Value, rStrDepartmentCode))
            sqlCmd.Parameters.AddWithValue("@BankAccount_Status", IIf(String.IsNullOrEmpty(rStrBankAccountStatus), DBNull.Value, rStrBankAccountStatus))
            sqlCmd.Parameters.AddWithValue("@Bank_Short_Name", IIf(String.IsNullOrEmpty(rStrBankAccountName), DBNull.Value, "%" & rStrBankAccountName & "%"))
            sqlCmd.Parameters.AddWithValue("@Branch_Description", IIf(String.IsNullOrEmpty(rStrBankAccountBranch), DBNull.Value, "%" & rStrBankAccountBranch & "%"))

            Using AppMonLogging.StepWithProfiler("EmployeeManager", "GetEmployees", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using



            While sqlReader.Read()
                Dim objEmployee As New Employee

                objEmployee = SQLReader_Assigned_Employee(sqlReader, rStrConnString, rObjMessage)

                'objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                'objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                'objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                'objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                'objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                'If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
                '    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                'Else
                '    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                'End If
                'If (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
                '    objEmployee.OrgStruct_Description = ""
                'Else
                '    objEmployee.OrgStruct_Description = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                'End If
                'If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                '    objEmployee.Joined_Date = ""
                'Else
                '    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
                '    objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
                '    objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                'End If
                'objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                'If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                '    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                'Else
                '    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                '    objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                'End If

                'objEmployee.ReportingToSec_ID = ""


                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
                '    objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
                '    objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
                'End If
                'objEmployee.EmailCount = 0
                'objEmployee.EmailCount = sqlReader.GetValue(sqlReader.GetOrdinal("Count_Email"))

                'objEmployee.StatusAdmin = Resources.Caption.Pending
                'If objEmployee.Ext_Number <> "" Then objEmployee.StatusAdmin = Resources.Caption.Done
                'objEmployee.StatusIT = Resources.Caption.Pending
                'If objEmployee.AD_Account <> "" And objEmployee.EmailCount > 0 Then objEmployee.StatusIT = Resources.Caption.Done

                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_ACHBranchCode")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_ACHBankCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_ACHBranchCode"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BankCode")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BankCode"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BranchCode")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BranchCode"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_No")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_No = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_No"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BankName")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_BankName = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BankName"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BankBranchName")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_BranchName = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BankBranchName"))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Swift_Code")).Equals(DBNull.Value)) Then
                '    objEmployee.Bank_Account_SwiftCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Swift_Code"))
                'End If

                'objEmployee.BankAccount_Status_Desc = ""
                'objEmployee.BankAccount_Status = ""

                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Status")).Equals(DBNull.Value)) Then
                '    objEmployee.BankAccount_Status = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Status"))
                'End If

                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Status")).Equals(DBNull.Value)) Then
                '    Dim s = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Status"))
                '    If (s = "C") Then
                '        objEmployee.BankAccount_Status_Desc = "Confirmed"
                '    ElseIf (s = "P") Then
                '        objEmployee.BankAccount_Status_Desc = "Pending Confirmation"
                '    ElseIf (s = "R") Then
                '        objEmployee.BankAccount_Status_Desc = "Rejected"
                '    Else
                '        objEmployee.BankAccount_Status_Desc = ""
                '    End If

                'End If

                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function



    Public Shared Function GetEmployeesByDepartment(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name + ' (' + a.Emp_ID + ')' as Emp_Name, a.Pseudo_ID, "
            strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
            strSQL = strSQL & "       a.Reporting_To, a.HOD_ID, a.Dept_Code "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
            'strSQL = strSQL & "         Left Join Requester_Delegation g ON g.Company_Code = a.Company_Code and g.Requester_ID = a.Reporting_To and g.Delegatee_ID = @reporting_to and  (convert(varchar,g.Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) ) and  (convert(varchar,g.Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112) )  "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            'strSQL = strSQL & "       (a.Status         = @status) and"
            strSQL = strSQL & "       (a.OrgStruct_Code like @orgstruct_code) and "
            strSQL = strSQL & "       (a.Dept_Code      like @dept_code)  "
            'strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode Is Nothing, "%", rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@dept_code", IIf(rStrDepartmentCode Is Nothing, "%", rStrDepartmentCode))
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                Else
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Joined_Date = ""
                Else
                    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If


                objEmployee.ReportingToSec_ID = ""


                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                End If
                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployeesByDepartment"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetEmployeesByPseudoID(ByVal rStrCompanyCode As String, ByVal rStrPseudoID As String, ByRef rObjMessage As MessageObject) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
            strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Pseudo_ID    = @pseudo_id)  "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@pseudo_id", rStrPseudoID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                Else
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                End If
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Joined_Date = ""
                Else
                    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If

                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetEmployeesByPhysicalLastDate(ByVal rStrCompanyCode As String, ByVal rIntDaysBefore As Integer, ByRef rObjMessage As MessageObject, Optional ByVal rStrNow As String = "") As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.  (ei ei)                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "SELECT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
            strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, a.PhysicalLast_Date, "
            strSQL = strSQL & "       a.Reporting_To, a.HOD_ID, "
            strSQL = strSQL & "       d.Email, e.Email as ReportingTo_Email,f.Email as HOD_Email,     isnull(a.enable_resignation_email,'')  enable_resignation_email "
            strSQL = strSQL & "FROM   Employee_Head as a "
            strSQL = strSQL & "       LEFT JOIN SYS_EmployeeHeadStatus as b ON a.Status = b.Code AND a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "       LEFT JOIN OrgStruct_Head as c ON a.OrgStruct_Code = c.OrgStruct_Code AND a.Company_Code = c.Company_Code "
            strSQL = strSQL & "       LEFT JOIN Employee_Email as d ON a.Emp_ID=d.Emp_ID  AND d.[Primary] ='Y' "
            strSQL = strSQL & "       INNER JOIN Employee_Email e ON a.Reporting_To=e.Emp_ID  AND e.[Primary] ='Y' "
            strSQL = strSQL & "       INNER JOIN Employee_Email f ON a.HOD_ID=f.Emp_ID  AND f.[Primary] ='Y' "
            strSQL = strSQL & "WHERE  (a.Company_Code = @company_code) AND "
            strSQL = strSQL & "       (a.PhysicalLast_Date IS NOT NULL AND "
            'strSQL = strSQL & "       (DateDiff(d,GETDATE(),a.PhysicalLast_Date)= @daysBefore OR DateDiff(d,GETDATE(),a.PhysicalLast_Date)= 0)) AND "
            strSQL = strSQL & "       (DateDiff(d,@now,a.PhysicalLast_Date) between 0 and  @daysBefore ) ) AND "
            strSQL = strSQL & "       (a.PhysicalLast_Reminder IS NULL OR a.PhysicalLast_Reminder<>'Y') AND "
            strSQL = strSQL & "       (a.enable_resignation_email IS NULL OR a.enable_resignation_email='Y') AND "
            strSQL = strSQL & "       a.Status = 'A' "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@now", IIf(String.IsNullOrEmpty(rStrNow), DateTime.Now.ToString, rStrNow))
            sqlCmd.Parameters.AddWithValue("@daysBefore", rIntDaysBefore)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                Else
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                End If
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Joined_Date = ""
                Else
                    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objEmployee.Email = ""
                Else
                    objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.PhysicalLast_Date = ""
                Else
                    objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_ID = ""
                Else
                    objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If

                objEmployee.ReportingToSec_ID = ""


                If (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_ID = ""
                Else
                    objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Email")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_Email = ""
                Else
                    objEmployee.ReportingTo_Email = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Email"))
                End If



                If (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Email")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_Email = ""
                Else
                    objEmployee.HOD_Email = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Email"))
                End If

                objEmployee.Enable_Resignation_Email = sqlReader.GetString(sqlReader.GetOrdinal("enable_resignation_email"))
                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetEmployeeList(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrOrgStructShortName As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Distinct a.Company_Code, a.Emp_ID, a.Emp_Name, a.Emp_ID as Pseudo_ID, "
            strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, "
            strSQL = strSQL & "       d.Email, d.[Primary] "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "         Left Join Employee_Email d on a.Company_Code = d.Company_Code and a.Emp_ID = d.Emp_ID "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Emp_ID       like @emp_id) and "
            strSQL = strSQL & "       (a.Emp_Name     like @emp_name) and "
            strSQL = strSQL & "       (c.Short_Name   like @orgstruct_short_name ) and "
            strSQL = strSQL & "       (a.Status       = @status ) and "
            strSQL = strSQL & "       (c.Status       = @status) and "
            strSQL = strSQL & "       (d.Email        like @email) "
            strSQL = strSQL & "  UNION  "
            strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID as Pseudo_ID, "
            strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, "
            strSQL = strSQL & "       d.Email, d.[Primary] "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "         Left Join Employee_Email d on a.Company_Code = d.Company_Code and a.Emp_ID = d.Emp_ID "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Emp_Name     like @emp_name) and "
            strSQL = strSQL & "       (a.Pseudo_ID    like @emp_id) and a.Pseudo_ID <> '' and a.Pseudo_ID is not null and "
            strSQL = strSQL & "       (c.Short_Name   like @orgstruct_short_name) and "
            strSQL = strSQL & "       (a.Status       = @status) and "
            strSQL = strSQL & "       (c.Status       = @status) and "
            strSQL = strSQL & "       (d.Email        like @email) "
            strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeListTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
            sqlCmd.Parameters.AddWithValue("@orgstruct_short_name", "%" & rStrOrgStructShortName & "%")
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@email", "%" & rStrEmail & "%")
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("EmployeeManager", "GetEmployeeList", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using



            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If


                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetEmployeeInformation(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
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
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   Employee_Head "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Emp_ID = @emp_id or Pseudo_ID = @emp_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Alias_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Alias_Name = sqlReader.GetString(sqlReader.GetOrdinal("Alias_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_No")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_No = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_No"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                    objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If

                objEmployee.ReportingToSec_ID = ""

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Group")).Equals(DBNull.Value)) Then
                    objEmployee.Employee_Group = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Group"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
                    objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
                    objEmployee.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
                    objEmployee.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Location_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
                    objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
                    objEmployee.Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Joined_Date = ""
                Else
                    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.PhysicalLast_Date = ""
                Else
                    objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.OfficialLast_Date = ""
                Else
                    objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Building_Access_Card")).Equals(DBNull.Value)) Then
                    objEmployee.Building_Card = sqlReader.GetString(sqlReader.GetOrdinal("Building_Access_Card"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessCardHandover_Date")).Equals(DBNull.Value)) Then
                    objEmployee.BuildingCard_HandoverDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("AccessCardHandover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessCardAsset_ID")).Equals(DBNull.Value)) Then
                    objEmployee.BuildingCard_AssetID = sqlReader.GetString(sqlReader.GetOrdinal("AccessCardAsset_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Employee_Card")).Equals(DBNull.Value)) Then
                    objEmployee.Employee_Card = sqlReader.GetString(sqlReader.GetOrdinal("Employee_Card"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeCardHandover_Date")).Equals(DBNull.Value)) Then
                    objEmployee.EmployeeCard_HandoverDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("EmployeeCardHandover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeCardAsset_ID")).Equals(DBNull.Value)) Then
                    objEmployee.EmployeeCard_AssetID = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeCardAsset_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Required_Email")).Equals(DBNull.Value)) Then
                    objEmployee.Required_Email = sqlReader.GetString(sqlReader.GetOrdinal("Required_Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BankCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BankCode"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BranchCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BranchCode"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_ACHBranchCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_ACHBranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_ACHBranchCode"))
                End If
                objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
            End While

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Function GetEmployeeIT_AllInstance(ByVal strHOD As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------



        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter

        Dim strSQL = <String>
                
    DECLARE @dbname SYSNAME;
DECLARE @fixedname nvarchar(max);
DECLARE @Emp_ID nvarchar(max);
DECLARE @UAM_Instance nvarchar(max);

	create table #Temp
	(
UAM_Instance	nvarchar(max), 
Emp_ID		nvarchar(max), 
Emp_Name		nvarchar(max), 
Joined_Date		date,
OrgStruct_Description		nvarchar(max), 
Dept_Description		nvarchar(max), 
Position_Type		nvarchar(max), 
Designation		nvarchar(max), 
Reporting_To	nvarchar(max), 	
HOD_ID		nvarchar(max), 
Location		nvarchar(max), 
OfficialLast_Date	date,
Employee_Status	nvarchar(max),
LocalOperation_Company	nvarchar(max)


	)


DECLARE dbCursor CURSOR FOR
    SELECT name FROM master.sys.databases
    WHERE DATABASEPROPERTYEX(name, 'Status') = 'ONLINE'
    AND name like ('UAM_%')
	AND name not in ('UAM_source','uam_europe','UAM_Vietnam','UAM_IT');

OPEN dbCursor;
FETCH NEXT FROM dbCursor INTO @dbname;

WHILE @@FETCH_STATUS = 0   
BEGIN   

       SELECT @fixedname = REPLACE(QUOTENAME(@dbname),'''','''''');     
       EXEC ('USE ' + @fixedname + ';' + 
        '
			insert into #Temp
			select distinct  ' + '''' + @fixedname + '''' + ', e.Emp_ID,e.Emp_Name , e.Joined_Date, o.OrgStruct_Description,d.Dept_Description,e.Position_Type, e.Designation, e.Reporting_To,e.HOD_ID,e.Location,e.OfficialLast_Date,e.status, o.LocalOperation_Company from Employee_Head e
left join OrgStruct_Head o on o.OrgStruct_Code = e.OrgStruct_Code
left join OrgStruct_Dept d on (o.OrgStruct_Code = d.OrgStruct_Code and e.Dept_Code = d.Dept_Code)
where d.Dept_Description like ''IT%'' or d.Dept_Description like ''SAP %''  
        or e.Designation = ''IT''  
or e.Designation like ''IT %''  
or e.Designation like ''% IT %''  
        or e.HOD_ID = ''HOD_EMP_ID''
order by e.OfficialLast_Date'
			);

       FETCH NEXT FROM dbCursor INTO @dbname;
END;   

CLOSE dbCursor;
DEALLOCATE dbCursor;


select g.UAM_Instance,	g.Emp_ID,	g.Emp_Name,	g.Joined_Date,	g.OrgStruct_Description,	g.Dept_Description,	g.Position_Type,	g.Designation,	g.Reporting_To,	g.HOD_ID,	g.Location,	g.OfficialLast_Date,	g.Employee_Status	

from (
select * from #temp where Emp_ID not in (SELECT Emp_ID
FROM #Temp
GROUP BY Emp_ID
HAVING COUNT(*) > 1)

union 

select * from #temp where Emp_ID in (SELECT Emp_ID
FROM #Temp
GROUP BY Emp_ID
HAVING COUNT(*) > 1) and LocalOperation_Company = 'Y'
) g
ORDER BY g.Employee_Status, g.UAM_Instance, g.Emp_ID

drop table #Temp


              </String>.Value()


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            'sqlCmd.CommandType = CommandType.StoredProcedure


            sqlCmd.CommandText = strSQL.Replace("HOD_EMP_ID", strHOD)
            sqlCmd.Parameters.Clear()


            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException

        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetSystemUser_AllInstance(ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of SystemUser)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lsSystemUser As New List(Of SystemUser)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>
                         
                    DECLARE @dbname SYSNAME;
                    DECLARE @fixedname nvarchar(max);

	                    create table #Temp
	                    (
                    UAM_Instance	nvarchar(max), 
                    System_Code	nvarchar(max), 
                    System_Description	nvarchar(max), 
					Conn_DatabaseName	nvarchar(max), 
                    User_ID	nvarchar(max), 
                    Emp_ID	nvarchar(max), 
                    Status	nvarchar(max), 
                    Email 	nvarchar(max),
                    LastUpdated_Date date

	                    )


                    DECLARE dbCursor CURSOR FOR
                        SELECT name FROM master.sys.databases
                        WHERE DATABASEPROPERTYEX(name, 'Status') = 'ONLINE'
                        AND name like ('UAM_%')
	                    AND name not in ('UAM_source','uam_europe','uam_vietnam');

                    OPEN dbCursor;
                    FETCH NEXT FROM dbCursor INTO @dbname;

                    WHILE @@FETCH_STATUS = 0   
                    BEGIN   

                           SELECT @fixedname = REPLACE(QUOTENAME(@dbname),'''','''''');     
                           EXEC ('USE ' + @fixedname + ';' + 
                            '
			                    insert into #Temp
			                    select ' + '''' + @fixedname + '''' + ', s.System_Code,
								CASE
								   WHEN s.System_Description like ''%MTS%'' then ''MTS''
								   WHEN isnull(s.EMS_Api_Token_URL,'''') = '''' THEN s.System_Description 
								   WHEN s.Conn_DatabaseName = ''ICP_NonSG'' THEN ''ICP_NonSG'' 
								   ELSE s.EMS_Project_Code
							   END AS System_Description, 
							   CASE
								   WHEN isnull(EMS_Api_Token_URL,'''') = '''' THEN Conn_DatabaseName
								   ELSE EMS_Project_Code
							   END AS [Conn_DatabaseName], 
								u.User_ID,u.Emp_ID,u.Status,u.Email,u.LastUpdated_Date from ExternalApp_User u
                    left join Master_System s on s.System_Code = u.System_Code
                    where s.Status = ''A'' and u.User_ID not in (''ADMIN'',''BOD-01'',''BOD-02'',''BOD-03'')
                    and s.Navigate_URL not in (''ExternalUserBrowse.aspx'',''CorpPassUserBrowse.aspx'',''SharePointUserBrowse.aspx'')'
			                    );

                           FETCH NEXT FROM dbCursor INTO @dbname;
                    END;   

                    CLOSE dbCursor;
                    DEALLOCATE dbCursor;

                    WITH RankedData AS
					(
						SELECT *,
							   ROW_NUMBER() OVER (PARTITION BY Conn_DatabaseName, Emp_ID ORDER BY LastUpdated_Date DESC) AS RowNum
						FROM #Temp
					)
					SELECT *
					FROM RankedData
					WHERE RowNum = 1
					ORDER BY System_Description, Emp_ID;

                    drop table #Temp
            </String>.Value()

            sqlCmd.CommandText = strSQL
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim SystemUser As New SystemUser

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
                    SystemUser.SystemCode = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
                    SystemUser.SystemDescription = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_DatabaseName")).Equals(DBNull.Value)) Then
                    SystemUser.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    SystemUser.EmpID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_ID")).Equals(DBNull.Value)) Then
                    SystemUser.UserID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_ID")).Equals(DBNull.Value)) Then
                    SystemUser.UserID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    SystemUser.StatusInUAM = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    SystemUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    SystemUser.LastModifiedDate = ""
                Else
                    SystemUser.LastModifiedDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (SystemUser.StatusInUAM <> "A") Then
                    SystemUser.StatusInUAM = "Inactive"
                Else
                    SystemUser.StatusInUAM = "Active"
                    SystemUser.Remark = "User not found in source system"
                End If

                SystemUser.Status = "Not Found"

                lsSystemUser.Add(SystemUser)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetSystemUser_AllInstance"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lsSystemUser

    End Function

    Public Shared Function GetEmpStatus_AllInstance(ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of SystemUser)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lsSystemUser As New List(Of SystemUser)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>


                                                   DECLARE @dbname SYSNAME;
        DECLARE @fixedname nvarchar(max);

            create table #Temp
            (
        UAM_Instance	nvarchar(max),
        Emp_ID	nvarchar(max), 
		Emp_Name	nvarchar(max), 
            Designation nvarchar(max), 
		AD_Acct	nvarchar(max), 
		Email 	nvarchar(max), 
        Status	nvarchar(max),
		LocalOperation_Company	nvarchar(max),
        OfficialLast_Date datetime

            )


        DECLARE dbCursor CURSOR FOR
            SELECT name FROM master.sys.databases
            WHERE DATABASEPROPERTYEX(name, 'Status') = 'ONLINE'
            AND name like ('UAM_%')
            AND name not in ('UAM_source','uam_europe','uam_vietnam');

        OPEN dbCursor;
        FETCH NEXT FROM dbCursor INTO @dbname;

        WHILE @@FETCH_STATUS = 0   
        BEGIN   

               SELECT @fixedname = REPLACE(QUOTENAME(@dbname),'''','''''');     
               EXEC ('USE ' + @fixedname + ';' + 
                '
                    insert into #Temp
                    select ' + '''' + @fixedname + '''' + ', e.Emp_ID,e.Emp_Name, e.Designation,  e.AD_Acct,m.Email, e.Status,o.LocalOperation_Company, e.OfficialLast_Date from Employee_Head e 
left join  OrgStruct_Head o on o.OrgStruct_Code = e.OrgStruct_Code
left join Employee_Email m on (m.Emp_ID = e.Emp_ID and m.[Primary] = ''Y'')
                    ');

               FETCH NEXT FROM dbCursor INTO @dbname;
        END;   

        CLOSE dbCursor;
        DEALLOCATE dbCursor;



		SELECT 
    Emp_ID,

	 (SELECT TOP 1 t2.Emp_Name
     FROM #Temp t2
     WHERE t2.Emp_ID = t1.Emp_ID AND t2.LocalOperation_Company = 'Y' 
     ORDER BY t2.Emp_Name DESC) AS Emp_Name,

     (SELECT TOP 1 t2.Designation
     FROM #Temp t2
     WHERE t2.Emp_ID = t1.Emp_ID AND t2.LocalOperation_Company = 'Y' 
     ORDER BY t2.Designation DESC) AS Designation,

    CASE 
        WHEN MAX(CASE WHEN Status NOT IN ('I') THEN 1 ELSE 0 END) = 1 THEN 'Active'
        ELSE 'Inactive'
    END AS Status,

    (SELECT TOP 1 t2.AD_Acct
     FROM #Temp t2
     WHERE t2.Emp_ID = t1.Emp_ID AND t2.LocalOperation_Company = 'Y' 
     ORDER BY t2.AD_Acct DESC) AS AD_Acct,

    (SELECT TOP 1 t2.Email
     FROM #Temp t2
     WHERE t2.Emp_ID = t1.Emp_ID AND t2.LocalOperation_Company = 'Y' 
     ORDER BY t2.Email DESC) AS Email,

    STUFF((
        SELECT ',' + UAM_Instance
        FROM #Temp t2
        WHERE t2.Emp_ID = t1.Emp_ID AND t2.LocalOperation_Company = 'Y'
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS UAM_Instance_Main,
    
    STUFF((
        SELECT ',' + UAM_Instance
        FROM #Temp t2
        WHERE t2.Emp_ID = t1.Emp_ID
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS UAM_Instance_List,    

    STUFF((
        SELECT ', ' + ISNULL(CONVERT(VARCHAR, OfficialLast_Date, 23), 'NULL') + ' ' + UAM_Instance 
        FROM #Temp t2
        WHERE t2.Emp_ID = t1.Emp_ID AND t2.OfficialLast_Date IS NOT NULL
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS OfficialLast_Date
FROM 
    #Temp t1
GROUP BY 
    Emp_ID;

        drop table #Temp

                     </String>.Value()

            sqlCmd.CommandText = strSQL
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim SystemUser As New SystemUser


                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    SystemUser.EmpID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If


                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    SystemUser.EmpName = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    SystemUser.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    SystemUser.EmpStatus = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
                    SystemUser.AD_Acct = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    SystemUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
                    SystemUser.OfficialLast_Date = sqlReader.GetString(sqlReader.GetOrdinal("OfficialLast_Date"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UAM_Instance_Main")).Equals(DBNull.Value)) Then
                    SystemUser.UAM_Instance_Main = sqlReader.GetString(sqlReader.GetOrdinal("UAM_Instance_Main"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UAM_Instance_List")).Equals(DBNull.Value)) Then
                    SystemUser.UAM_Instance_List = sqlReader.GetString(sqlReader.GetOrdinal("UAM_Instance_List"))
                End If

                lsSystemUser.Add(SystemUser)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmpStatus_AllInstance"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lsSystemUser

    End Function
    Public Shared Function GetSystem_AllInstance(ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lsSystemAccess As New List(Of SystemAccess)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>
                         
                    DECLARE @dbname SYSNAME;
                    DECLARE @fixedname nvarchar(max);

	                    create table #Temp
	                    (
                    System_Description		nvarchar(max), 
                    Conn_ServerName		nvarchar(max), 
                    Conn_DatabaseName	nvarchar(max), 
                    Conn_UserID		nvarchar(max), 
                    Conn_Password		nvarchar(max), 
                    Access_TableName		nvarchar(max), 
                    Access_UserIDField		nvarchar(max), 
                    Access_StatusField		nvarchar(max), 
                    Access_StatusInactiveValue		nvarchar(max), 
                    Navigate_URL	nvarchar(max), 
                    UserID_Format	nvarchar(max), 
                    Remark	nvarchar(max), 
                    EMS_Api_Token_URL		nvarchar(max), 
                    EMS_Api_URL		nvarchar(max), 
                    EMS_Api_Client_Id		nvarchar(max), 
                    EMS_Api_Client_Secret		nvarchar(max), 
                    EMS_Project_Code	nvarchar(max)


	                    )


                    DECLARE dbCursor CURSOR FOR
                        SELECT name FROM master.sys.databases
                        WHERE DATABASEPROPERTYEX(name, 'Status') = 'ONLINE'
                        AND name like ('UAM_%')
	                    AND name not in ('UAM_source','uam_europe','uam_vietnam');

                    OPEN dbCursor;
                    FETCH NEXT FROM dbCursor INTO @dbname;

                    WHILE @@FETCH_STATUS = 0   
                    BEGIN   

                           SELECT @fixedname = REPLACE(QUOTENAME(@dbname),'''','''''');     
                           EXEC ('USE ' + @fixedname + ';' + 
                            '
			                    insert into #Temp
			                    select 
                    CASE
                               WHEN System_Description like ''%MTS%'' then ''MTS''
                               WHEN isnull(EMS_Api_Token_URL,'''') = '''' THEN System_Description 
		                       WHEN Conn_DatabaseName = ''ICP_NonSG'' THEN ''ICP_NonSG'' 
                               ELSE EMS_Project_Code
                           END AS System_Description, 
                    Conn_ServerName	, 
                    CASE
                               WHEN isnull(EMS_Api_Token_URL,'''') = '''' THEN Conn_DatabaseName
                               ELSE EMS_Project_Code
                           END AS Conn_DatabaseName	, 
                    Conn_UserID		, 
                    Conn_Password	, 
                    Access_TableName		, 
                    Access_UserIDField		, 
                    Access_StatusField	, 
                    Access_StatusInactiveValue		, 
                    Navigate_URL	, 
                    UserID_Format	, 
                    Remark	, 
                    isnull(EMS_Api_Token_URL,'''')		, 
                    isnull(EMS_Api_URL,'''')		, 
                    isnull(EMS_Api_Client_Id,'''')		, 
                    isnull(EMS_Api_Client_Secret,'''')	, 
                    isnull(EMS_Project_Code,'''')	 from Master_System
                    where Status = ''A''
                    and Navigate_URL not in (''ExternalUserBrowse.aspx'',''CorpPassUserBrowse.aspx'',''SharePointUserBrowse.aspx'')
			
			                    '
			                    );

                           FETCH NEXT FROM dbCursor INTO @dbname;
                    END;   

                    CLOSE dbCursor;
                    DEALLOCATE dbCursor;

                    select distinct * from #Temp order by Conn_DatabaseName



                    drop table #Temp




            </String>.Value()

            sqlCmd.CommandText = strSQL
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim s As New SystemAccess

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
                    s.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_ServerName")).Equals(DBNull.Value)) Then
                    s.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_DatabaseName")).Equals(DBNull.Value)) Then
                    s.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_UserID")).Equals(DBNull.Value)) Then
                    s.Conn_UserId = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_Password")).Equals(DBNull.Value)) Then
                    s.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_TableName")).Equals(DBNull.Value)) Then
                    s.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_UserIDField")).Equals(DBNull.Value)) Then
                    s.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_StatusField")).Equals(DBNull.Value)) Then
                    s.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_StatusInactiveValue")).Equals(DBNull.Value)) Then
                    s.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
                    s.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
                    s.UserID_Format = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
                    s.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EMS_Api_Token_URL")).Equals(DBNull.Value)) Then
                    s.EMS_Api_Token_URL = sqlReader.GetString(sqlReader.GetOrdinal("EMS_Api_Token_URL"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EMS_Api_URL")).Equals(DBNull.Value)) Then
                    s.EMS_Api_URL = sqlReader.GetString(sqlReader.GetOrdinal("EMS_Api_URL"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EMS_Api_Client_Id")).Equals(DBNull.Value)) Then
                    s.EMS_Api_Client_Id = sqlReader.GetString(sqlReader.GetOrdinal("EMS_Api_Client_Id"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EMS_Api_Client_Secret")).Equals(DBNull.Value)) Then
                    s.EMS_Api_Client_Secret = sqlReader.GetString(sqlReader.GetOrdinal("EMS_Api_Client_Secret"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EMS_Project_Code")).Equals(DBNull.Value)) Then
                    s.EMS_Project_Code = sqlReader.GetString(sqlReader.GetOrdinal("EMS_Project_Code"))
                End If


                lsSystemAccess.Add(s)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetSystem_AllInstance"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lsSystemAccess

    End Function

    Public Shared Function GetApplicationUserAccess_CrossCheck(ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As DataTable

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim dt As New DataTable()

        Dim strSQL As String = "		
            SELECT distinct
                a.EmpID as [Employee ID],
	            a.Email as [Employee Email],
                a.SystemDescription as [System Description],
                a.LastModifiedDate AS [Access Provisioned Date],
	            a.Status AS [Application Status],
	            a.StatusInUAM AS [UAM Recorded Status],
	            a.EmpStatus AS [Employee Status],
                d.AD_Acct as [AD Account],
                d.AD_Status as [AD Status],
                d.AD_LastLogon as [AD Last Logon],   
                case when isnull(a.Remark,'') = '' then (case when a.EmpStatus = 'Inactive' and (a.StatusInUAM = 'Active' or a.Status = 'Active') then 'Employee Status Inactive but User Access status still remained Active in UAM and source application' else '' end) else a.Remark end as [Finding],  
                a.OfficialLast_Date as [Employee Last Date],
                a.UAM_Instance_Main as [Main Instance],
                a.UAM_Instance_List as [Instance List],
                a.LastUpdatedDate AS [RecordRetrieval Date]
            FROM [dbo].[ApplicationUserAccess_CrossCheck] a
            LEFT JOIN ADUserList d ON d.EmpID = a.EmpID
            WHERE 
                (
                    ISNULL(a.Remark, '') = '' 
                    AND a.EmpStatus = 'Inactive' 
                    AND (
                        (a.EmpStatus <> a.StatusInUAM AND a.StatusInUAM <> 'Not Found') 
                        OR 
                        (a.EmpStatus <> a.Status AND a.Status <> 'Not Found')
                    )
                ) 
                OR 
                (
                    ISNULL(a.Remark, '') <> ''
                )
            ORDER BY a.EmpID
        "

        Using conSQL As New SqlConnection(rStrConnString)
            Try
                conSQL.Open()

                Using sqlCmd As New SqlCommand(strSQL, conSQL)
                    Using da As New SqlDataAdapter(sqlCmd)
                        da.Fill(dt)
                    End Using
                End Using

            Catch ex As SqlException
                Dim SqlException As New Exception($"GetApplicationUserAccess_CrossCheck - {ex.ToString}")
                Throw SqlException
            Catch ex2 As Exception
                Dim ex As New Exception($"GetApplicationUserAccess_CrossCheck - {ex2.ToString}")
                Throw ex
            Finally
                Try
                    If conSQL.State <> ConnectionState.Closed Then
                        conSQL.Close()
                    End If
                Catch closeEx As Exception
                End Try
            End Try
        End Using

        Return dt

    End Function

    Public Shared Function GetADUserList(ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As DataTable

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim dt As New DataTable()

        Dim strSQL As String = "
            select ad.*,
                CASE
                        WHEN [UAM_EmpID] IS NULL THEN 'No Employee Matched'
                        WHEN [UAM_EmpStatus] != AD_Status THEN 'Employee Status and AD Status not matched'
                        WHEN AD_Status = 'Active' AND AD_LastLogon IS NOT NULL AND DATEDIFF(MONTH, AD_LastLogon, GETDATE()) > 3 THEN 'Not login for more than 3 months'
                        WHEN AD_Status = 'Inactive' AND AD_LastLogon IS NOT NULL AND DATEDIFF(DAY, AD_LastLogon, GETDATE()) < 10 THEN 'Logon recent 10 days'
                        ELSE NULL
                    END AS [Finding]
                from (select 
                AD_Acct as [AD_Account]
                , 	CASE 		
                        WHEN USERID IS NULL OR USERID = '' THEN NULL
                        ELSE 
                            SUBSTRING(
                                USERID, 
                                CHARINDEX('||', USERID, CHARINDEX('||', USERID) + 1) + 2, 
                                CHARINDEX('||', USERID + '||', CHARINDEX('||', USERID, CHARINDEX('||', USERID) + 1) + 2) - CHARINDEX('||', USERID, CHARINDEX('||', USERID) + 1) - 2
                            )
                    END AS [UAM_ADAccount]
                ,AD_Server as [AD_Server]
                ,Email as [AD_Email]
                ,    CASE 
                        WHEN USERID IS NULL OR USERID = '' THEN NULL
                        WHEN CHARINDEX('||', USERID) = 0 THEN NULL
                        ELSE 
                            SUBSTRING(
                                USERID,
                                CHARINDEX('||', USERID) + 2,
                                CASE 
                                    WHEN CHARINDEX('||', USERID, CHARINDEX('||', USERID) + 2) = 0 THEN 0
                                    ELSE CHARINDEX('||', USERID, CHARINDEX('||', USERID) + 2) - CHARINDEX('||', USERID) - 2
                                END
                            ) 
                    END AS [UAM_Email]
                ,EmpID as [AD_EmpID]
                , CASE 
                        WHEN USERID IS NULL OR USERID = '' THEN NULL
                        ELSE SUBSTRING(USERID, 1, CHARINDEX('||', USERID + '||') - 1)
                    END AS [UAM_EmpID]
                ,AD_Status
                ,CASE 
                        WHEN USERID IS NULL OR USERID = '' THEN NULL
                        ELSE REVERSE(
                            SUBSTRING(
                                REVERSE(USERID),
                                1,
                                CHARINDEX('||', REVERSE(USERID)) - 1
                            )
                        )
                    END AS [UAM_EmpStatus]
                ,AD_LastLogon
                ,Remark as [UAM_Matched_By]
                from ADUserList) ad

                order by AD_Account, AD_Server
        "

        Using conSQL As New SqlConnection(rStrConnString)
            Try
                conSQL.Open()

                Using sqlCmd As New SqlCommand(strSQL, conSQL)
                    Using da As New SqlDataAdapter(sqlCmd)
                        da.Fill(dt)
                    End Using
                End Using

            Catch ex As SqlException
                Dim SqlException As New Exception($"GetADUserList - {ex.ToString}")
                Throw SqlException
            Catch ex2 As Exception
                Dim ex As New Exception($"GetADUserList - {ex2.ToString}")
                Throw ex
            Finally
                Try
                    If conSQL.State <> ConnectionState.Closed Then
                        conSQL.Close()
                    End If
                Catch closeEx As Exception
                End Try
            End Try
        End Using

        Return dt

    End Function

    Public Shared Function GetEmployeeData(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""

            strSQL = strSQL & " Select A.Emp_ID As [Employee_ID], A.Emp_Name As [Employee_Name], A.Alias_Name, A.BankAccount_Name, A.BankAccount_No, "
            strSQL = strSQL & " 	a.Joined_Date, a.OrgStruct_Code As [Company_Code], C.OrgStruct_Description As [Company_Name], C.Short_Name As [Company_Short_Name], "
            strSQL = strSQL & " 	A.Dept_Code As [Department_Code], B.Dept_Description As [Department_Name], A.Designation As [Position], "
            strSQL = strSQL & " 	A.Reporting_To As [Supervisor_ID], D.Emp_Name As [Supervisor_Name],  A.HOD_ID, D.Emp_Name As [HOD_Name], A.Emp_Group, "
            strSQL = strSQL & "   A.Ext_Number, A.DID_Number, A.Location, A.Location_Code, A.AD_Acct, A.Building_Access_Card, A.Status, "
            strSQL = strSQL & "   A.AccessCardAsset_ID, A.Employee_Card, A.EmployeeCardHandover_Date, A.EmployeeCardAsset_ID, A.Required_Email, "
            strSQL = strSQL & "   isnull((SELECT STUFF((SELECT   ', ' + ISNULL(b.Email , '')"
            strSQL = strSQL & "                       FROM	 Employee_Email  b  "
            strSQL = strSQL & "                       WHERE a.Company_Code = b.Company_Code And a.Emp_ID = b.Emp_ID"
            strSQL = strSQL & "                       ORDER BY [Primary] desc"
            strSQL = strSQL & "                       FOR XML PATH ('') "
            strSQL = strSQL & "                        ), 1, 2, '')),'')  AS Email "
            strSQL = strSQL & " FROM Employee_Head A"
            strSQL = strSQL & " LEFT JOIN OrgStruct_Dept B on A.Company_Code = B.Company_Code and A.Dept_Code = B.Dept_Code and B.OrgStruct_Code = A.OrgStruct_Code"
            strSQL = strSQL & " LEFT JOIN OrgStruct_Head C on C.Company_Code = A.Company_Code and C.OrgStruct_Code = A.OrgStruct_Code and C.OrgStruct_Code = B.OrgStruct_Code"
            strSQL = strSQL & " LEFT JOIN Employee_Head D on D.Company_Code = A.Company_Code and D.Emp_ID = A.Reporting_To "
            strSQL = strSQL & " LEFT JOIN Employee_Head E on E.Company_Code = A.Company_Code and E.Emp_ID = A.HOD_ID"
            strSQL = strSQL & " WHERE   (a.Company_Code = @company_code) and "
            strSQL = strSQL & "         (A.Emp_ID = @emp_id) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeeData"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetEmployee(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>
                Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.BankAccount_No, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, 
                       a.Location, a.Location_Code, h.Description as Location_Desc, a.Remarks, a.Status, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, a.DID_Number, a.Phone_Number,
                       a.HOD_ID, d.Emp_Name as HOD_Name, a.Emp_Group, a.Position_Type, f.Description as Position_Type_Desc, g.Description as Status_Desc,
                       a.AD_Acct ,a.Building_Access_Card, a.AccessCardHandover_Date, a.Reporting_To , e.Emp_Name as Reporting_To_Name, 
                       a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date ,   a.enable_resignation_email  enable_resignation_email
			                  ,  isnull((SELECT STUFF(
                              (SELECT   ', ' + ISNULL(b.Email , '')
                                FROM	 Employee_Email  b --ON rl.Company_Code = b.Company_Code AND rl.Emp_ID  = b.Emp_ID  
                                WHERE a.Company_Code = b.Company_Code AND a.Emp_ID  = b.Emp_ID    
                                ORDER BY [Primary] desc
                                FOR XML PATH ('') 
                              ), 1, 2, '')),'')  AS Email,
                      a.AccessCardAsset_ID,a.Employee_Card,a.EmployeeCardHandover_Date,a.EmployeeCardAsset_ID, a.Required_Email,
                      a.BankAccount_BankCode, a.BankAccount_BranchCode, a.BankAccount_ACHBranchCode
                        ,mb.Bank_Short_Name As BankAccount_BankName 
                        ,mbb.Branch_Description as BankAccount_BankBranchName 
                        ,mbb.Swift_Code As BankAccount_Swift_Code 
                        ,a.BankAccount_Status 
                From   Employee_Head as a 
                         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code 
                         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code 
                         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID 
                         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID 
                         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code 
                         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = f.Company_Code and a.Status  = g.Code and g.Culture_Code = @culture_code 
                         LEFT JOIN Master_EmployeeLocation as h on h.Company_Code = a.Company_Code and h.Location_ID = a.Location_Code
                         Left Join Master_Bank mb on mb.Bank_Code = a.BankAccount_BankCode 
                         Left Join Master_BankBranch mbb On mbb.Bank_Code = a.BankAccount_BankCode And mbb.Branch_Code = a.BankAccount_BranchCode And mbb.ACHBranch_Code = a.BankAccount_ACHBranchCode
                Where   (a.Company_Code   = @company_code) and 
                        (a.Emp_ID = @emp_id) 
              </String>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("EmployeeManager", "GetEmployee", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using



            While sqlReader.Read()
                objEmployee = SQLReader_Assigned_Employee(sqlReader, rStrConnString, rObjMessage)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function



    Public Shared Function SafeGetString(reader As SqlDataReader, columnName As String) As String
        For i As Integer = 0 To reader.FieldCount - 1
            If reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase) Then
                If Not reader.IsDBNull(i) Then
                    Return reader.GetString(i)
                End If
                Exit For
            End If
        Next
        Return ""
    End Function



    Public Shared Function SafeGetDateTimeFormatted(reader As SqlDataReader, columnName As String) As String
        For i As Integer = 0 To reader.FieldCount - 1
            If reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase) Then
                If Not reader.IsDBNull(i) Then
                    Return Format(reader.GetDateTime(i), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                Exit For
            End If
        Next
        Return ""
    End Function


    Public Shared Function SQLReader_Assigned_Employee(sqlReader As SqlDataReader, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        Dim objEmployee As Employee = Nothing

        If String.IsNullOrEmpty(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))) Then
            Return objEmployee
        End If

        Try
            objEmployee = New Employee(SafeGetString(sqlReader, "Emp_ID"))
            objEmployee.Employee_Name = SafeGetString(sqlReader, "Emp_Name")
            objEmployee.Pseudo_ID = SafeGetString(sqlReader, "Pseudo_ID")
            objEmployee.Company_Code = SafeGetString(sqlReader, "Company_Code")
            objEmployee.Alias_Name = SafeGetString(sqlReader, "Alias_Name")
            objEmployee.Bank_Account_Name = SafeGetString(sqlReader, "BankAccount_Name")
            objEmployee.Bank_Account_No = SafeGetString(sqlReader, "BankAccount_No")
            objEmployee.OrgStruct_Code = SafeGetString(sqlReader, "OrgStruct_Code")
            objEmployee.OrgStruct_Short_Name = SafeGetString(sqlReader, "Short_Name")
            objEmployee.OrgStruct_Description = SafeGetString(sqlReader, "OrgStruct_Description")
            objEmployee.Department_Code = SafeGetString(sqlReader, "Dept_Code")
            objEmployee.Department_Desc = SafeGetString(sqlReader, "Dept_Description")
            objEmployee.Status = SafeGetString(sqlReader, "Status")
            objEmployee.Status_Desc = SafeGetString(sqlReader, "Status_Desc")

            If objEmployee.Status_Desc = "" Then
                objEmployee.Status_Desc = objEmployee.Status
            End If

            objEmployee.PositionType_Code = SafeGetString(sqlReader, "Position_Type")
            objEmployee.PositionType_Desc = SafeGetString(sqlReader, "Position_Type_Desc")
            If objEmployee.PositionType_Desc = "" Then
                objEmployee.PositionType_Desc = objEmployee.PositionType_Code
            End If

            objEmployee.Designation = SafeGetString(sqlReader, "Designation")
            objEmployee.ReportingTo_ID = SafeGetString(sqlReader, "Reporting_To")
            objEmployee.ReportingTo_Name = SafeGetString(sqlReader, "Reporting_To_Name")
            objEmployee.HOD_ID = SafeGetString(sqlReader, "HOD_ID")
            objEmployee.HOD_Name = SafeGetString(sqlReader, "HOD_Name")
            objEmployee.Employee_Group = SafeGetString(sqlReader, "Emp_Group")
            objEmployee.Ext_Number = SafeGetString(sqlReader, "Ext_Number")
            objEmployee.DID_Number = SafeGetString(sqlReader, "DID_Number")
            objEmployee.Phone_Number = SafeGetString(sqlReader, "Phone_Number")
            objEmployee.Location = SafeGetString(sqlReader, "Location")
            objEmployee.Location_Code = SafeGetString(sqlReader, "Location_Code")
            objEmployee.Location_Desc = SafeGetString(sqlReader, "Location_Desc")
            objEmployee.AD_Account = SafeGetString(sqlReader, "AD_Acct")
            objEmployee.Remarks = SafeGetString(sqlReader, "Remarks")
            objEmployee.Joined_Date = SafeGetDateTimeFormatted(sqlReader, "Joined_Date")
            objEmployee.Commencement_Date = SafeGetDateTimeFormatted(sqlReader, "Commencement_Date")
            objEmployee.OfficialLast_Date = SafeGetDateTimeFormatted(sqlReader, "OfficialLast_Date")
            objEmployee.PhysicalLast_Date = SafeGetDateTimeFormatted(sqlReader, "PhysicalLast_Date")
            objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
            objEmployee.Email = HttpUtility.HtmlDecode(SafeGetString(sqlReader, "Email"))
            objEmployee.Enable_Resignation_Email = SafeGetString(sqlReader, "enable_resignation_email")
            objEmployee.Building_Card = SafeGetString(sqlReader, "Building_Access_Card")
            objEmployee.BuildingCard_HandoverDate = SafeGetDateTimeFormatted(sqlReader, "AccessCardHandover_Date")
            objEmployee.BuildingCard_AssetID = SafeGetString(sqlReader, "AccessCardAsset_ID")
            objEmployee.Employee_Card = SafeGetString(sqlReader, "Employee_Card")
            objEmployee.EmployeeCard_HandoverDate = SafeGetDateTimeFormatted(sqlReader, "EmployeeCardHandover_Date")
            objEmployee.EmployeeCard_AssetID = SafeGetString(sqlReader, "EmployeeCardAsset_ID")
            objEmployee.Required_Email = SafeGetString(sqlReader, "Required_Email")
            objEmployee.Bank_Account_BankCode = SafeGetString(sqlReader, "BankAccount_BankCode")
            objEmployee.Bank_Account_BranchCode = SafeGetString(sqlReader, "BankAccount_BranchCode")
            objEmployee.Bank_Account_ACHBranchCode = SafeGetString(sqlReader, "BankAccount_ACHBranchCode")
            objEmployee.Bank_Account_BankName = SafeGetString(sqlReader, "BankAccount_BankName")
            objEmployee.Bank_Account_BranchName = SafeGetString(sqlReader, "BankAccount_BankBranchName")
            objEmployee.Bank_Account_SwiftCode = SafeGetString(sqlReader, "BankAccount_Swift_Code")
            objEmployee.BankAccount_Status = SafeGetString(sqlReader, "BankAccount_Status")


            Select Case objEmployee.BankAccount_Status
                Case "C"
                    objEmployee.BankAccount_Status_Desc = "Confirmed"
                Case "P"
                    objEmployee.BankAccount_Status_Desc = "Pending Confirmation"
                Case "R"
                    objEmployee.BankAccount_Status_Desc = "Rejected"
                Case Else
                    objEmployee.BankAccount_Status_Desc = ""
            End Select


            'cs:22 jan 2014 - Add for Transfer Department
            objEmployee.TransferHistory = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryPendingStatus(objEmployee.Employee_ID, rStrConnString, rObjMessage)
            objEmployee.EmployeeEmailList = GetEmployeeEmailsList(GeneralManager.GetCurrentCompanyCode, objEmployee.Employee_ID, rStrConnString, rObjMessage, "")
            objEmployee.EmailCount = objEmployee.EmployeeEmailList.Count

            objEmployee.StatusAdmin = Resources.Caption.Pending
            If objEmployee.Ext_Number <> "" Then objEmployee.StatusAdmin = Resources.Caption.Done

            objEmployee.StatusIT = Resources.Caption.Pending
            If objEmployee.AD_Account <> "" And objEmployee.EmailCount > 0 Then objEmployee.StatusIT = Resources.Caption.Done



        Catch ex As Exception
            rObjMessage.MsgCode = $"SQLReader_Assigned_Employee {ex.Message}"
            rObjMessage.MsgType = "E"
            Throw
        End Try


        Return objEmployee

    End Function

    Public Shared Function GetEmployeeByADAccount(ByVal rStrCompanyCode As String, ByVal rStrADAccount As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>
                Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.BankAccount_No, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, 
                       a.Location, a.Location_Code, a.Remarks, a.Status, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, a.DID_Number, a.Phone_Number, 
                       a.HOD_ID, d.Emp_Name as HOD_Name, a.Emp_Group, a.Position_Type, f.Description as Position_Type_Desc, g.Description as Status_Desc,
                       a.AD_Acct ,a.Building_Access_Card, a.AccessCardHandover_Date, a.Reporting_To , e.Emp_Name as Reporting_To_Name,
                       a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date ,   a.enable_resignation_email  enable_resignation_email
			                  ,  isnull((SELECT STUFF(
                              (SELECT   ', ' + ISNULL(b.Email , '')
                                FROM	 Employee_Email  b --ON rl.Company_Code = b.Company_Code AND rl.Emp_ID  = b.Emp_ID  
                                WHERE a.Company_Code = b.Company_Code AND a.Emp_ID  = b.Emp_ID    
                                ORDER BY [Primary] desc
                                FOR XML PATH ('') 
                              ), 1, 2, '')),'')  AS Email,
                       a.AccessCardAsset_ID,a.Employee_Card,a.EmployeeCardHandover_Date,a.EmployeeCardAsset_ID, a.Required_Email,
                        a.BankAccount_BankCode, a.BankAccount_BranchCode , a.BankAccount_ACHBranchCode 
                From   Employee_Head as a 
                         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code 
                         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code 
                         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID 
                         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID 
                         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code 
                         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = f.Company_Code and a.Status  = g.Code and g.Culture_Code = @culture_code 
                Where   (a.Company_Code   = @company_code) and 
                        (a.AD_Acct = @ad_account) 
              </String>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@ad_account", rStrADAccount)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Alias_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Alias_Name = sqlReader.GetString(sqlReader.GetOrdinal("Alias_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_No")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_No = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_No"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                Else
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                End If
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_desc")).Equals(DBNull.Value)) Then
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                Else
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Description")).Equals(DBNull.Value)) Then
                    objEmployee.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                    objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type_Desc")).Equals(DBNull.Value)) Then
                    objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type_Desc"))
                Else
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                        objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To_Name")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To_Name"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Group")).Equals(DBNull.Value)) Then
                    objEmployee.Employee_Group = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Group"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
                    objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
                    objEmployee.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone_Number")).Equals(DBNull.Value)) Then
                    objEmployee.Phone_Number = sqlReader.GetString(sqlReader.GetOrdinal("Phone_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
                    objEmployee.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Location_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
                    objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
                    objEmployee.Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Joined_Date = ""
                Else
                    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Commencement_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Commencement_Date = ""
                Else
                    objEmployee.Commencement_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Commencement_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objEmployee.Email = HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("Email")))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("enable_resignation_email")).Equals(DBNull.Value)) Then
                    objEmployee.Enable_Resignation_Email = sqlReader.GetString(sqlReader.GetOrdinal("enable_resignation_email"))
                Else
                    objEmployee.Enable_Resignation_Email = ""
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Building_Access_Card")).Equals(DBNull.Value)) Then
                    objEmployee.Building_Card = sqlReader.GetString(sqlReader.GetOrdinal("Building_Access_Card"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessCardHandover_Date")).Equals(DBNull.Value)) Then
                    objEmployee.BuildingCard_HandoverDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("AccessCardHandover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessCardAsset_ID")).Equals(DBNull.Value)) Then
                    objEmployee.BuildingCard_AssetID = sqlReader.GetString(sqlReader.GetOrdinal("AccessCardAsset_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Employee_Card")).Equals(DBNull.Value)) Then
                    objEmployee.Employee_Card = sqlReader.GetString(sqlReader.GetOrdinal("Employee_Card"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeCardHandover_Date")).Equals(DBNull.Value)) Then
                    objEmployee.EmployeeCard_HandoverDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("EmployeeCardHandover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeCardAsset_ID")).Equals(DBNull.Value)) Then
                    objEmployee.EmployeeCard_AssetID = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeCardAsset_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Required_Email")).Equals(DBNull.Value)) Then
                    objEmployee.Required_Email = sqlReader.GetString(sqlReader.GetOrdinal("Required_Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BankCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BankCode"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BranchCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BranchCode"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_ACHBranchCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_ACHBranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_ACHBranchCode"))
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Sub InsertEmpProfileHistory(ByVal Emp_Id As String, ByVal objEmployee_from As Employee, ByVal objEmployee_to As Employee, ByVal ModifiedType As String, ByRef rObjMessage As MessageObject)

        If GeneralManager.CheckSQLTableExists("Employee_ProfileHistory", rObjMessage) Then

            Dim strSQL As String = "INSERT INTO Employee_ProfileHistory (Company_Code, Emp_ID, FromJson, ToJson, ModifiedBy, ModifiedDate, ModifiedType) " &
                               "VALUES (@company_code, @Emp_ID, @FromJson, @ToJson, @ModifiedBy, getdate(), @ModifiedType)"

            Dim fromJson As String = JsonConvert.SerializeObject(objEmployee_from)
            Dim toJson As String = JsonConvert.SerializeObject(objEmployee_to)


            Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
                Try
                    conSQL.Open()
                    Dim sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                    sqlCmd.CommandText = strSQL


                    sqlCmd.Parameters.Clear()

                    sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode())
                    sqlCmd.Parameters.AddWithValue("@Emp_ID", Emp_Id)
                    sqlCmd.Parameters.AddWithValue("@FromJson", fromJson)
                    sqlCmd.Parameters.AddWithValue("@ToJson", toJson)
                    sqlCmd.Parameters.AddWithValue("@ModifiedBy", GeneralManager.GetCurrentUserID())
                    sqlCmd.Parameters.AddWithValue("@ModifiedType", ModifiedType)


                    sqlCmd.ExecuteNonQuery()

                Catch ex As SqlException
                    ' Handle specific SQL exceptions (e.g., unique constraint violations)
                    If (ex.Number = 2627 Or ex.Number = 2601) Then ' Duplicate key or unique constraint violation
                        rObjMessage.MsgCode = "InsertEmpProfileHistory"
                        rObjMessage.MsgType = "W" ' Warning
                    Else
                        rObjMessage.MsgCode = "InsertEmpProfileHistory"
                        rObjMessage.MsgType = "E" ' Error
                    End If
                    rObjMessage.MsgNumber = ex.Number
                    Throw

                End Try
            End Using

        End If

    End Sub



    Public Shared Function GetEmpProfileHistory(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As List(Of EmpProfileHistory)

        Dim lsEmpProfileHistory As New List(Of EmpProfileHistory)

        If GeneralManager.CheckSQLTableExists("Employee_ProfileHistory", rObjMessage) Then


            Dim ls = {
                "Company_Code",
                "Employee_ID",
                "Employee_Name",
                "Alias_Name",
                "Bank_Account_Name",
                "Bank_Account_No",
                "Bank_Account_BranchCode",
                "Bank_Account_BankCode",
                "Bank_Account_ACHBankCode",
                "Bank_Account_ACHBranchCode",
                "Bank_Account_BankShortName",
                "Bank_Account_BankName",
                "Bank_Account_BranchName",
                "Bank_Account_SwiftCode",
                "Pseudo_ID",
                "OrgStruct_Short_Name",
                "Department_Desc",
                "PositionType_Desc",
                "Joined_Date",
                "OfficialLast_Date",
                "PhysicalLast_Date",
                "Commencement_Date",
                "Designation",
                "ReportingTo_ID",
                "ReportingToSec_ID",
                "HOD_ID",
                "Employee_Group",
                "Ext_Number",
                "DID_Number",
                "Phone_Number",
                "Location",
                "AD_Account",
                "Remarks",
                "Building_Card",
                "BuildingCard_HandoverDate",
                "BuildingCard_AssetID",
                "Employee_Card",
                "EmployeeCard_HandoverDate",
                "EmployeeCard_AssetID",
                "Required_Email",
                "Status_Desc",
                "Email"
            }



            Dim strSQL As String = ""

            Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
                Try
                    conSQL.Open()
                    Dim sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()


                    strSQL = "SELECT * FROM Employee_ProfileHistory WHERE Emp_ID = @Emp_ID ORDER BY ModifiedDate DESC"
                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@Emp_ID", rStrEmpID)

                    Using sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
                        While sqlReader.Read()


                            Dim fromJson = JsonConvert.DeserializeObject(Of Employee)(sqlReader.GetString(sqlReader.GetOrdinal("FromJson")))
                            Dim toJson = JsonConvert.DeserializeObject(Of Employee)(sqlReader.GetString(sqlReader.GetOrdinal("ToJson")))

                            Dim lsCompareObjects = GeneralManager.CompareObjects_General(fromJson, toJson)

                            For Each compareObject In lsCompareObjects
                                Dim p As New EmpProfileHistory()

                                If Not (ls.Any(Function(x) x.ToUpper() = compareObject.ObjProperty.ToUpper())) Then
                                    Continue For
                                End If


                                p.Emp_Id = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))

                                If Not IsDBNull(sqlReader.GetValue(sqlReader.GetOrdinal("ModifiedBy"))) Then
                                    p.ModifiedBy = sqlReader.GetString(sqlReader.GetOrdinal("ModifiedBy"))
                                End If

                                If Not IsDBNull(sqlReader.GetValue(sqlReader.GetOrdinal("ModifiedType"))) Then
                                    p.ModifiedType = sqlReader.GetString(sqlReader.GetOrdinal("ModifiedType"))
                                End If


                                If Not IsDBNull(sqlReader.GetValue(sqlReader.GetOrdinal("ModifiedDate"))) Then
                                    p.ModifiedDate = sqlReader.GetDateTime(sqlReader.GetOrdinal("ModifiedDate"))
                                End If

                                p.Field = compareObject.ObjProperty
                                p.FromValue = If(compareObject.FromValue IsNot Nothing, compareObject.FromValue.ToString(), "")
                                p.ToValue = If(compareObject.ToValue IsNot Nothing, compareObject.ToValue.ToString(), "")

                                lsEmpProfileHistory.Add(p)
                            Next
                        End While
                    End Using

                Catch ex As Exception
                    rObjMessage.MsgCode = "GetEmpProfileHistory"
                    rObjMessage.MsgType = "E"
                    rObjMessage.MsgNumber = ex.ToString()
                    Throw
                End Try
            End Using
        End If

        Return lsEmpProfileHistory

    End Function

    Public Shared Function GetEmployeeByReportingTo(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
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
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.BankAccount_No, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, a.DID_Number, a.Phone_Number, "
            strSQL = strSQL & "       a.Location, a.Location_Code, a.Remarks, a.Status, g.Description as Status_Desc, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, "
            strSQL = strSQL & "       a.HOD_ID, d.Emp_Name as HOD_Name, a.Emp_Group, a.Position_Type, f.Description as Position_Type_Desc, a.AD_Acct , a.Reporting_To , e.Emp_Name as Reporting_To_Name, a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date, "
            strSQL = strSQL & "       a.enable_resignation_email  enable_resignation_email,a.Building_Access_Card,a.AccessCardHandover_Date,a.AccessCardAsset_ID,a.Employee_Card,a.EmployeeCardHandover_Date,a.EmployeeCardAsset_ID, "
            strSQL = strSQL & "       a.Required_Email, a.BankAccount_BankCode, a.BankAccount_BranchCode, a.BankAccount_ACHBranchCode, a.BankAccount_Status "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code "
            strSQL = strSQL & "         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code "
            strSQL = strSQL & "         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID "
            strSQL = strSQL & "         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID "

            strSQL = strSQL & "         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = g.Company_Code and a.Status = g.Code and g.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code       = @company_code) "
            strSQL = strSQL & "       and (a.Emp_ID         = @emp_id)  "
            strSQL = strSQL & "       and ((a.Reporting_To   = @Reporting_To)  OR (a.HOD_ID   = @Reporting_To) OR (a.Emp_ID   = @Reporting_To) OR EXISTS ( "
            'strSQL = strSQL & "             SELECT 1 FROM User_Group WHERE Group_Code IN (@ADMINGROUP,@ITGROUP,@HRGROUP,@ALLMODULES,@LIMITEDADMIN) AND User_ID = @Reporting_To) "
            strSQL = strSQL & "             SELECT TOP 1 1 FROM User_Group x, User_AccessControl y WHERE x.Group_Code = y.UserGroup_ID AND x.User_ID = @Reporting_To AND y.OBJECT_ID = 'EMHD024') "
            strSQL = strSQL & "           OR a.Reporting_To IN(SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To) "
            strSQL = strSQL & "           OR a.HOD_ID IN (SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To) "
            strSQL = strSQL & "           OR a.Emp_ID IN (SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "

            strSQL = strSQL & "  UNION  "

            strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.BankAccount_No, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, a.DID_Number, a.Phone_Number, "
            strSQL = strSQL & "       a.Location, a.Location_Code, a.Remarks, a.Status, g.Description as Status_Desc, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, "
            strSQL = strSQL & "       a.HOD_ID, d.Emp_Name as HOD_Name, a.Emp_Group, a.Position_Type, f.Description as Position_Type_Desc, a.AD_Acct , a.Reporting_To , e.Emp_Name as Reporting_To_Name, a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date , "
            strSQL = strSQL & "       a.enable_resignation_email  enable_resignation_email,a.Building_Access_Card, a.AccessCardHandover_Date,a.AccessCardAsset_ID,a.Employee_Card,a.EmployeeCardHandover_Date,a.EmployeeCardAsset_ID, "
            strSQL = strSQL & "       a.Required_Email, a.BankAccount_BankCode, a.BankAccount_BranchCode, a.BankAccount_ACHBranchCode , a.BankAccount_Status "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         INNER Join Employee_TransferHistory h on h.Company_Code = a.Company_Code and h.Emp_ID = a.Emp_ID and h.Status = @transfer_pendingstatus "
            strSQL = strSQL & "         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code "
            strSQL = strSQL & "         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code "
            strSQL = strSQL & "         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID "
            strSQL = strSQL & "         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID "
            strSQL = strSQL & "         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = g.Company_Code and a.Status = g.Code and g.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code       = @company_code) "
            strSQL = strSQL & "       and (a.Emp_ID         = @emp_id)  "
            strSQL = strSQL & "       and ((h.Reporting_To   = @Reporting_To) OR (h.HOD_ID   = @Reporting_To) OR (a.Emp_ID   = @Reporting_To) OR EXISTS ( "
            'strSQL = strSQL & "             SELECT 1 FROM User_Group WHERE Group_Code IN (@ADMINGROUP,@ITGROUP,@HRGROUP,@ALLMODULES,@LIMITEDADMIN) AND User_ID = @Reporting_To) "
            strSQL = strSQL & "             SELECT TOP 1 1 FROM User_Group x, User_AccessControl y WHERE x.Group_Code = y.UserGroup_ID AND x.User_ID = @Reporting_To AND y.OBJECT_ID = 'EMHD024') "
            strSQL = strSQL & "           OR h.Reporting_To IN (SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlCmd.Parameters.AddWithValue("@Reporting_To", GeneralManager.GetCurrentUserID)
            'sqlCmd.Parameters.AddWithValue("@ADMINGROUP", GeneralManager.GetGroupADMIN)
            'sqlCmd.Parameters.AddWithValue("@ITGROUP", GeneralManager.GetGroupIT)
            'sqlCmd.Parameters.AddWithValue("@HRGROUP", GeneralManager.GetGroupHR)
            'sqlCmd.Parameters.AddWithValue("@ALLMODULES", GeneralManager.GetGroupAllModules)
            'sqlCmd.Parameters.AddWithValue("@LIMITEDADMIN", GeneralManager.GetGroupLimitedAdmin)
            sqlCmd.Parameters.AddWithValue("@transfer_pendingstatus", GeneralManager.GetStatusPending)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Alias_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Alias_Name = sqlReader.GetString(sqlReader.GetOrdinal("Alias_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_No")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_No = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_No"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                Else
                    objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                End If
                objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Description")).Equals(DBNull.Value)) Then
                    objEmployee.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                    objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type_Desc")).Equals(DBNull.Value)) Then
                    objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type_Desc"))
                Else
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
                        objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To_Name")).Equals(DBNull.Value)) Then
                    objEmployee.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To_Name"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objEmployee.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Group")).Equals(DBNull.Value)) Then
                    objEmployee.Employee_Group = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Group"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
                    objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
                    objEmployee.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Phone_Number")).Equals(DBNull.Value)) Then
                    objEmployee.Phone_Number = sqlReader.GetString(sqlReader.GetOrdinal("Phone_Number"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
                    objEmployee.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Location_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
                    objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
                    objEmployee.Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Joined_Date = ""
                Else
                    objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Commencement_Date")).Equals(DBNull.Value)) Then
                    objEmployee.Commencement_Date = ""
                Else
                    objEmployee.Commencement_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Commencement_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
                    objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("enable_resignation_email")).Equals(DBNull.Value)) Then
                    objEmployee.Enable_Resignation_Email = sqlReader.GetString(sqlReader.GetOrdinal("enable_resignation_email"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Building_Access_Card")).Equals(DBNull.Value)) Then
                    objEmployee.Building_Card = sqlReader.GetString(sqlReader.GetOrdinal("Building_Access_Card"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessCardHandover_Date")).Equals(DBNull.Value)) Then
                    objEmployee.BuildingCard_HandoverDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("AccessCardHandover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessCardAsset_ID")).Equals(DBNull.Value)) Then
                    objEmployee.BuildingCard_AssetID = sqlReader.GetString(sqlReader.GetOrdinal("AccessCardAsset_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Employee_Card")).Equals(DBNull.Value)) Then
                    objEmployee.Employee_Card = sqlReader.GetString(sqlReader.GetOrdinal("Employee_Card"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeCardHandover_Date")).Equals(DBNull.Value)) Then
                    objEmployee.EmployeeCard_HandoverDate = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("EmployeeCardHandover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeCardAsset_ID")).Equals(DBNull.Value)) Then
                    objEmployee.EmployeeCard_AssetID = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeCardAsset_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Required_Email")).Equals(DBNull.Value)) Then
                    objEmployee.Required_Email = sqlReader.GetString(sqlReader.GetOrdinal("Required_Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BankCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BankCode"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_BranchCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_BranchCode"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_ACHBranchCode")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_ACHBranchCode = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_ACHBranchCode"))
                End If

                objEmployee.BankAccount_Status_Desc = ""
                objEmployee.BankAccount_Status = ""

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Status")).Equals(DBNull.Value)) Then
                    objEmployee.BankAccount_Status = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Status"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Status")).Equals(DBNull.Value)) Then
                    Dim s = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Status"))
                    If (s = "C") Then
                        objEmployee.BankAccount_Status_Desc = "Confirmed"
                    ElseIf (s = "P") Then
                        objEmployee.BankAccount_Status_Desc = "Pending Confirmation"
                    ElseIf (s = "R") Then
                        objEmployee.BankAccount_Status_Desc = "Rejected"
                    Else
                        objEmployee.BankAccount_Status_Desc = ""
                    End If

                End If

                'cs:22 jan 2014 - Add for Transfer Department
                objEmployee.TransferHistory = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryPendingStatus(rStrEmpID, rObjMessage)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function


    Public Shared Function GetEmployeeCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master audit information.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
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
            strSQL = ""
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   Employee_Head as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Emp_ID = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()
                objEmployee.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objEmployee.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objEmployee.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objEmployee.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployeeCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Function GetEmployeeReportingTo(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrReportingToID As String, ByRef rObjMessage As MessageObject) As Boolean

        Dim blnFlag As Boolean = False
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
            strSQL = ""
            strSQL = strSQL & "SELECT 1 "
            strSQL = strSQL & "FROM Employee_Head E "
            strSQL = strSQL & "     LEFT JOIN Requester_Delegation R "
            strSQL = strSQL & "     ON (E.Reporting_To = R.Requester_ID) "
            strSQL = strSQL & "         AND ((CAST(GETDATE() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To ) "
            strSQL = strSQL & "         OR (Delegate_Period_From IS NULL) "
            strSQL = strSQL & "         OR (Delegate_Period_To IS NULL)) "
            strSQL = strSQL & "WHERE ( Reporting_To = @ReportingToID "
            strSQL = strSQL & "       OR Delegatee_ID = @ReportingToID "
            strSQL = strSQL & "       OR E.EMP_ID = @ReportingToID) "
            strSQL = strSQL & "       AND Emp_ID = @emp_id "
            strSQL = strSQL & "       AND E.Status = @EmpStatus "
            strSQL = strSQL & "       AND E.company_Code = @company_code"


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlCmd.Parameters.AddWithValue("@ReportingToID", rStrReportingToID)
            sqlCmd.Parameters.AddWithValue("@EmpStatus", GeneralManager.GetStatusActive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            If sqlReader.Read() Then
                blnFlag = True
            Else
                blnFlag = False
            End If

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnFlag

    End Function

    Public Shared Function GetEmployeeHOD_RequesterDelegation(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrReportingToID As String, ByRef rObjMessage As MessageObject) As Boolean

        Dim blnFlag As Boolean = False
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
            strSQL = ""
            strSQL = strSQL & "SELECT 1 "
            strSQL = strSQL & "FROM Employee_Head E "
            strSQL = strSQL & "     LEFT JOIN Requester_Delegation R "
            strSQL = strSQL & "     ON	E.HOD_ID = R.Requester_ID "
            strSQL = strSQL & "         AND ((CAST(GETDATE() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To ) "
            strSQL = strSQL & "         OR (Delegate_Period_From IS NULL) "
            strSQL = strSQL & "         OR (Delegate_Period_To IS NULL)) "
            strSQL = strSQL & "WHERE ( Reporting_To     = @ReportingToID OR Delegatee_ID = @ReportingToID OR E.EMP_ID = @ReportingToID OR E.HOD_ID = @ReportingToID)  "
            strSQL = strSQL & "       AND Emp_ID        = @emp_id  "
            strSQL = strSQL & "       AND E.Status      = @EmpStatus  "
            strSQL = strSQL & "       AND E.company_Code = @company_code  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlCmd.Parameters.AddWithValue("@ReportingToID", rStrReportingToID)
            sqlCmd.Parameters.AddWithValue("@EmpStatus", GeneralManager.GetStatusActive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            If sqlReader.Read() Then
                blnFlag = True
            Else
                blnFlag = False
            End If

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnFlag

    End Function


    Public Shared Function GetEmployeeHOD(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrHODID As String, ByRef rObjMessage As MessageObject) As Boolean

        Dim blnFlag As Boolean = False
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
            strSQL = ""
            strSQL = strSQL & "SELECT 1 "
            strSQL = strSQL & "FROM Employee_Head E "
            strSQL = strSQL & "     LEFT JOIN Approval_Delegation R "
            strSQL = strSQL & "     ON	E.HOD_ID = R.Approver_ID "
            strSQL = strSQL & "         AND ((CAST(GETDATE() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To ) "
            strSQL = strSQL & "         OR (Delegate_Period_From IS NULL) "
            strSQL = strSQL & "         OR (Delegate_Period_To IS NULL)) "
            strSQL = strSQL & "WHERE ( E.HOD_ID     = @HODID OR Delegatee_ID = @HODID OR E.EMP_ID = @HODID)  "
            strSQL = strSQL & "       AND Emp_ID        = @emp_id  "
            strSQL = strSQL & "       AND E.Status      = @EmpStatus  "
            strSQL = strSQL & "       AND E.company_Code = @company_code  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlCmd.Parameters.AddWithValue("@HODID", rStrHODID)
            sqlCmd.Parameters.AddWithValue("@EmpStatus", GeneralManager.GetStatusActive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            If sqlReader.Read() Then
                blnFlag = True
            Else
                blnFlag = False
            End If

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnFlag

    End Function

    Public Shared Function GetSYS_EmployeeHeadStatusList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   SYS_EmployeeHeadStatus "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       Culture_Code = @culture_code "
            strSQL = strSQL & "Order  By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployeeList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetSYS_EmployeeHeadStatus(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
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
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   SYS_EmployeeHeadStatus "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Code = @code) and "
            strSQL = strSQL & "       Culture_Code = @culture_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Code")))
                '--- Standard
                objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Sub InsertUpdateEmployee(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional modifiedType As String = "Employee Profile Update")

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim rObjEmployee_Before = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, rObjMessage)

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjEmployee.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Employee_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Emp_Name, "
                strSQL = strSQL & "  Alias_Name, "
                strSQL = strSQL & "  BankAccount_Name, "
                strSQL = strSQL & "  BankAccount_No, "
                strSQL = strSQL & "  Pseudo_ID, "
                strSQL = strSQL & "  OrgStruct_Code, "
                strSQL = strSQL & "  Joined_Date, "
                strSQL = strSQL & "  Designation, "
                strSQL = strSQL & "  Ext_Number, "
                strSQL = strSQL & "  DID_Number, "
                strSQL = strSQL & "  Location, "
                strSQL = strSQL & "  Location_Code, "
                strSQL = strSQL & "  Remarks, "
                strSQL = strSQL & "  Dept_Code,"
                strSQL = strSQL & "  HOD_ID,"
                strSQL = strSQL & "  Emp_Group,"
                strSQL = strSQL & "  Position_Type,"
                strSQL = strSQL & "  AD_Acct,"
                strSQL = strSQL & "  Reporting_To,"
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Building_Access_Card, "
                strSQL = strSQL & "  AccessCardHandover_Date, "
                strSQL = strSQL & "  Phone_Number, "
                strSQL = strSQL & "  AccessCardAsset_ID, "
                strSQL = strSQL & "  Employee_Card, "
                strSQL = strSQL & "  EmployeeCardHandover_Date, "
                strSQL = strSQL & "  EmployeeCardAsset_ID, "
                strSQL = strSQL & "  Required_Email, "
                strSQL = strSQL & "  BankAccount_BankCode, "
                strSQL = strSQL & "  BankAccount_BranchCode, "
                strSQL = strSQL & "  BankAccount_ACHBranchCode, "
                strSQL = strSQL & "  BankAccount_Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @emp_name, "
                strSQL = strSQL & "  @Alias_Name, "
                strSQL = strSQL & "  @bank_account_name, "
                strSQL = strSQL & "  @bank_account_no, "
                strSQL = strSQL & "  @pseudo_id, "
                strSQL = strSQL & "  @orgstruct_code, "
                strSQL = strSQL & "  @joined_date, "
                strSQL = strSQL & "  @designation, "
                strSQL = strSQL & "  @ext_number, "
                strSQL = strSQL & "  @DID_number, "
                strSQL = strSQL & "  @location, "
                strSQL = strSQL & "  @location_code, "
                strSQL = strSQL & "  @remarks, "
                strSQL = strSQL & "  @dept_code, "
                strSQL = strSQL & "  @hod_id, "
                strSQL = strSQL & "  @emp_group, "
                strSQL = strSQL & "  @position_type, "
                strSQL = strSQL & "  @ad_account, "
                strSQL = strSQL & "  @reporting_to, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @building_card, "
                strSQL = strSQL & "  @buildingcard_handoverdate, "
                strSQL = strSQL & "  @phone_number, "
                strSQL = strSQL & "  @accesscard_assetid, "
                strSQL = strSQL & "  @employee_card, "
                strSQL = strSQL & "  @employeecard_handoverdate, "
                strSQL = strSQL & "  @employeecard_assetid, "
                strSQL = strSQL & "  @required_email, "
                strSQL = strSQL & "  @bankaccount_bankcode, "
                strSQL = strSQL & "  @bankaccount_branchcode, "
                strSQL = strSQL & "  @bankaccount_achbranchcode, "
                strSQL = strSQL & "  @bankaccount_status, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                'strSQL = ""
                'strSQL = strSQL & "Update Employee_Head "
                'strSQL = strSQL & "Set    Emp_Name                  = @emp_name, "
                'strSQL = strSQL & "       Alias_Name                = @Alias_Name, "
                'strSQL = strSQL & "       BankAccount_Name          = @bank_account_name, "
                'strSQL = strSQL & "       BankAccount_No            = ISNULL(NULLIF(@bank_account_no, ''), BankAccount_No), "
                'strSQL = strSQL & "       Pseudo_ID                 = @pseudo_id, "
                'strSQL = strSQL & "       OrgStruct_Code            = @orgstruct_code, "
                'strSQL = strSQL & "       Joined_Date               = @joined_date, "
                'strSQL = strSQL & "       Designation               = @designation, "
                'strSQL = strSQL & "       Ext_Number                = @ext_number, "
                'strSQL = strSQL & "       Did_Number                = @DID_number, "
                'strSQL = strSQL & "       Location                  = @location, "
                'strSQL = strSQL & "       Location_Code             = @location_code, "
                'strSQL = strSQL & "       Remarks                   = @remarks, "
                'strSQL = strSQL & "       Dept_Code                 = @dept_code,"
                'strSQL = strSQL & "       HOD_ID                    = @hod_id,"
                'strSQL = strSQL & "       Emp_Group                 = @emp_group,"
                'strSQL = strSQL & "       Position_Type             = @position_type,"
                'strSQL = strSQL & "       AD_Acct                   = @ad_account,"
                'strSQL = strSQL & "       Reporting_To              = @reporting_to,"
                'strSQL = strSQL & "       Status                    = @status, "
                'strSQL = strSQL & "       OfficialLast_Date         = @officiallast_date, "
                'strSQL = strSQL & "       PhysicalLast_Date         = @physicallast_date, "
                'strSQL = strSQL & "       enable_resignation_email  = @enable_resignation_email, "
                'strSQL = strSQL & "       Building_Access_Card      = @building_card, "
                'strSQL = strSQL & "       AccessCardHandover_Date   = @buildingcard_handoverdate, "
                'strSQL = strSQL & "       Phone_Number              = ISNULL(NULLIF(@phone_number, ''), Phone_Number), "
                'strSQL = strSQL & "       AccessCardAsset_ID        = @accesscard_assetid, "
                'strSQL = strSQL & "       Employee_Card             = @employee_card, "
                'strSQL = strSQL & "       EmployeeCardHandover_Date = @employeecard_handoverdate, "
                'strSQL = strSQL & "       EmployeeCardAsset_ID      = @employeecard_assetid, "
                'strSQL = strSQL & "       Required_Email            = @required_email, "
                'strSQL = strSQL & "       BankAccount_BankCode      = ISNULL(NULLIF(@bankaccount_bankcode, ''), BankAccount_BankCode), "
                'strSQL = strSQL & "       BankAccount_BranchCode    = ISNULL(NULLIF(@bankaccount_branchcode, ''), BankAccount_BranchCode), "
                'strSQL = strSQL & "       BankAccount_ACHBranchCode = ISNULL(NULLIF(@bankaccount_achbranchcode, ''), BankAccount_ACHBranchCode), "
                'strSQL = strSQL & "       LastUpdated_By            = @lastupdated_by, "
                'strSQL = strSQL & "       LastUpdated_Date          = getdate() "
                'strSQL = strSQL & "Where  Company_Code              = @company_code and "
                'strSQL = strSQL & "       Emp_ID                    = @emp_id "



                strSQL = ""
                strSQL = strSQL & "Update Employee_Head "
                strSQL = strSQL & "Set    Emp_Name                  = @emp_name, "
                strSQL = strSQL & "       Alias_Name                = @Alias_Name, "
                strSQL = strSQL & "       BankAccount_Name          = @bank_account_name, "
                strSQL = strSQL & "       BankAccount_No            = @bank_account_no, "
                strSQL = strSQL & "       Pseudo_ID                 = @pseudo_id, "
                strSQL = strSQL & "       OrgStruct_Code            = @orgstruct_code, "
                strSQL = strSQL & "       Joined_Date               = @joined_date, "
                strSQL = strSQL & "       Designation               = @designation, "
                strSQL = strSQL & "       Ext_Number                = @ext_number, "
                strSQL = strSQL & "       Did_Number                = @DID_number, "
                strSQL = strSQL & "       Location                  = @location, "
                strSQL = strSQL & "       Location_Code             = @location_code, "
                strSQL = strSQL & "       Remarks                   = @remarks, "
                strSQL = strSQL & "       Dept_Code                 = @dept_code,"
                strSQL = strSQL & "       HOD_ID                    = @hod_id,"
                strSQL = strSQL & "       Emp_Group                 = @emp_group,"
                strSQL = strSQL & "       Position_Type             = @position_type,"
                strSQL = strSQL & "       AD_Acct                   = @ad_account,"
                strSQL = strSQL & "       Reporting_To              = @reporting_to,"
                strSQL = strSQL & "       Status                    = @status, "
                strSQL = strSQL & "       OfficialLast_Date         = @officiallast_date, "
                strSQL = strSQL & "       PhysicalLast_Date         = @physicallast_date, "
                strSQL = strSQL & "       enable_resignation_email  = @enable_resignation_email, "
                strSQL = strSQL & "       Building_Access_Card      = @building_card, "
                strSQL = strSQL & "       AccessCardHandover_Date   = @buildingcard_handoverdate, "
                strSQL = strSQL & "       Phone_Number              = @phone_number, "
                strSQL = strSQL & "       AccessCardAsset_ID        = @accesscard_assetid, "
                strSQL = strSQL & "       Employee_Card             = @employee_card, "
                strSQL = strSQL & "       EmployeeCardHandover_Date = @employeecard_handoverdate, "
                strSQL = strSQL & "       EmployeeCardAsset_ID      = @employeecard_assetid, "
                strSQL = strSQL & "       Required_Email            = @required_email, "
                strSQL = strSQL & "       BankAccount_BankCode      = ISNULL(NULLIF(@bankaccount_bankcode, ''), BankAccount_BankCode), "
                strSQL = strSQL & "       BankAccount_BranchCode    = @bankaccount_branchcode, "
                strSQL = strSQL & "       BankAccount_ACHBranchCode = @bankaccount_achbranchcode, "
                strSQL = strSQL & "       BankAccount_Status        = ISNULL(NULLIF(@bankaccount_status, ''), BankAccount_Status), "
                strSQL = strSQL & "       LastUpdated_By            = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date          = getdate() "
                strSQL = strSQL & "Where  Company_Code              = @company_code and "
                strSQL = strSQL & "       Emp_ID                    = @emp_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID.ToUpper)
            sqlCmd.Parameters.AddWithValue("@emp_name", rObjEmployee.Employee_Name.Trim)
            sqlCmd.Parameters.AddWithValue("@Alias_Name", rObjEmployee.Alias_Name.Trim)
            sqlCmd.Parameters.AddWithValue("@bank_account_name", rObjEmployee.Bank_Account_Name.Trim)
            sqlCmd.Parameters.AddWithValue("@bank_account_no", rObjEmployee.Bank_Account_No.Trim)
            sqlCmd.Parameters.AddWithValue("@pseudo_id", rObjEmployee.Pseudo_ID.ToUpper)
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjEmployee.OrgStruct_Code)

            sqlCmd.Parameters.AddWithValue("@designation", rObjEmployee.Designation)

            sqlCmd.Parameters.AddWithValue("@ext_number", rObjEmployee.Ext_Number)
            sqlCmd.Parameters.AddWithValue("@DID_number", rObjEmployee.DID_Number)
            sqlCmd.Parameters.AddWithValue("@phone_number", rObjEmployee.Phone_Number)
            sqlCmd.Parameters.AddWithValue("@dept_code", rObjEmployee.Department_Code)
            sqlCmd.Parameters.AddWithValue("@hod_id", rObjEmployee.HOD_ID)
            sqlCmd.Parameters.AddWithValue("@emp_group", IIf(rObjEmployee.Employee_Group = "", DBNull.Value, rObjEmployee.Employee_Group))
            sqlCmd.Parameters.AddWithValue("@position_type", rObjEmployee.PositionType_Code)
            sqlCmd.Parameters.AddWithValue("@ad_account", rObjEmployee.AD_Account)
            sqlCmd.Parameters.AddWithValue("@reporting_to", rObjEmployee.ReportingTo_ID)

            sqlCmd.Parameters.AddWithValue("@location", rObjEmployee.Location)
            sqlCmd.Parameters.AddWithValue("@location_code", rObjEmployee.Location_Code)
            sqlCmd.Parameters.AddWithValue("@remarks", rObjEmployee.Remarks)
            sqlCmd.Parameters.AddWithValue("@status", rObjEmployee.Status)
            sqlCmd.Parameters.AddWithValue("@joined_date", IIf(rObjEmployee.Joined_Date = "", DBNull.Value, rObjEmployee.Joined_Date))
            sqlCmd.Parameters.AddWithValue("@building_card", rObjEmployee.Building_Card)
            sqlCmd.Parameters.AddWithValue("@buildingcard_handoverdate", IIf(rObjEmployee.BuildingCard_HandoverDate = "", DBNull.Value, rObjEmployee.BuildingCard_HandoverDate))
            sqlCmd.Parameters.AddWithValue("@accesscard_assetid", rObjEmployee.BuildingCard_AssetID)
            sqlCmd.Parameters.AddWithValue("@employee_card", rObjEmployee.Employee_Card)
            sqlCmd.Parameters.AddWithValue("@employeecard_handoverdate", IIf(rObjEmployee.EmployeeCard_HandoverDate = "", DBNull.Value, rObjEmployee.EmployeeCard_HandoverDate))
            sqlCmd.Parameters.AddWithValue("@employeecard_assetid", rObjEmployee.EmployeeCard_AssetID)
            sqlCmd.Parameters.AddWithValue("@required_email", rObjEmployee.Required_Email)
            sqlCmd.Parameters.AddWithValue("@bankaccount_bankcode", rObjEmployee.Bank_Account_BankCode)
            sqlCmd.Parameters.AddWithValue("@bankaccount_branchcode", rObjEmployee.Bank_Account_BranchCode)
            sqlCmd.Parameters.AddWithValue("@bankaccount_achbranchcode", rObjEmployee.Bank_Account_ACHBranchCode)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployee.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@bankaccount_status", rObjEmployee.BankAccount_Status)

            If (rObjEmployee.Action = "UPDATE") Then
                sqlCmd.Parameters.AddWithValue("@physicallast_date", IIf(rObjEmployee.PhysicalLast_Date = "", DBNull.Value, rObjEmployee.PhysicalLast_Date))
                sqlCmd.Parameters.AddWithValue("@officiallast_date", IIf(rObjEmployee.OfficialLast_Date = "", DBNull.Value, rObjEmployee.OfficialLast_Date))
                sqlCmd.Parameters.AddWithValue("@enable_resignation_email", IIf(rObjEmployee.Enable_Resignation_Email = "", DBNull.Value, rObjEmployee.Enable_Resignation_Email))
            End If

            Using AppMonLogging.StepWithProfiler("EmployeeManager", "InsertUpdateEmployee", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlCmd.ExecuteNonQuery()
            End Using

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordEmployee"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingEmployee"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = " ||| Message::" & ex.Message & " ||| StackTrace: " & ex.StackTrace
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Dim rObjEmployee_After = EmployeeManager.GetEmployee(rObjEmployee.Employee_ID, rObjMessage)


        If Not (rObjEmployee_Before Is Nothing) And Not (rObjEmployee_After Is Nothing) Then

            Dim lsCompareObjects = GeneralManager.CompareObjects_General(rObjEmployee_Before, rObjEmployee_After)

            If (lsCompareObjects.Count > 0) Then
                InsertEmpProfileHistory(rObjEmployee.Employee_ID, rObjEmployee_Before, rObjEmployee_After, modifiedType, rObjMessage)
            End If

        End If


        rObjMessage.ReturnKey = rObjEmployee.Employee_ID
    End Sub


    Public Shared Sub DeleteEmployee(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From Employee_Head "
            strSQL = strSQL & "Where  Company_Code  = @company_code And "
            strSQL = strSQL & "       Emp_ID        = @emp_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateBankAccountStatus(ByVal emp_id As String, ByVal status As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "update Employee_Head set bankaccount_status = @status "
            strSQL = strSQL & "Where  Company_Code  = @company_code And "
            strSQL = strSQL & "       Emp_ID        = @emp_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", emp_id)
            sqlCmd.Parameters.AddWithValue("@status", status)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

            rObjMessage.MsgCode = ""



        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdateBankAccountStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

        ReminderDB.DeleteReminderLog_BankAccount(emp_id, "BANKACCOUNT", rObjMessage)

    End Sub

    Public Shared Function IsHODInUsed(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section checks if user is active                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        IsHODInUsed = False
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   Employee_Head "
            strSQL = strSQL & "Where  HOD_ID In (Select User_ID from User_Head where Emp_ID = @employee_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                IsHODInUsed = True
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsHODInUsed"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function


    Public Shared Sub UpdateEmployeeHOD(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrHODID As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            strSQL = ""
            strSQL = strSQL & "Update Employee_Head "
            strSQL = strSQL & "Set    HOD_ID            = @hod_id "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       HOD_ID            = @employee_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@hod_id", rStrHODID)
            sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingEmployeeHOD"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rStrHODID


    End Sub

    Public Shared Sub UpdateEmployeeReportingTo(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrReportingTo As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            strSQL = ""
            strSQL = strSQL & "Update Employee_Head "
            strSQL = strSQL & "Set    Reporting_To      = @reporting_to "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Reporting_To      = @employee_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@reporting_to", rStrReportingTo)
            sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingEmployeeReportingTo"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rStrReportingTo
    End Sub


    Public Shared Sub UpdateEmployeeMobilePhoneNumber(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrMobilePhoneNo As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            strSQL = ""
            strSQL = strSQL & "Update Employee_Head "
            strSQL = strSQL & "Set    Phone_Number      = @phone_number "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Emp_ID      = @employee_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@phone_number", rStrMobilePhoneNo)
            sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingEmployeeReportingTo"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rStrMobilePhoneNo
    End Sub

#End Region

#Region "Public Functions (Employee Email)"

    Public Shared Function GetEmployeeEmails(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.* "
            strSQL = strSQL & "From   Employee_Email as a "
            'strSQL = strSQL & "         Left Join SYS_YesNo as b on a.Primary = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Emp_ID       = @emp_id)  "
            strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeEmailTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.Primary = sqlReader.GetString(sqlReader.GetOrdinal("Primary"))
                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetEmployeeEmailsList(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EmployeeEmails) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of EmployeeEmails) = New List(Of EmployeeEmails)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.* "
            strSQL = strSQL & "From   Employee_Email as a "
            'strSQL = strSQL & "         Left Join SYS_YesNo as b on a.Primary = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Emp_ID       = @emp_id)  "
            strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeEmailTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim objEmployee As New EmployeeEmails
                objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                objEmployee.Primary = IIf(sqlReader.GetString(sqlReader.GetOrdinal("Primary")) = "Y", True, False)
                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Sub InsertEmployeeEmail(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts Employee Email record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try

                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If

                '------------------------------------------------------------------------------------------------
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Employee_Email ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Email, "
                strSQL = strSQL & "  [Primary] ) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @email, "
                strSQL = strSQL & "  @primary "
                strSQL = strSQL & ") "

                sqlCmd.CommandText = strSQL

                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@email", rObjEmployee.Email)
                sqlCmd.Parameters.AddWithValue("@primary", rObjEmployee.Primary)
                sqlCmd.ExecuteNonQuery()
                '------------------------------------------------------------------------------------------------

            Catch ex As SqlException

                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "DuplicationRecordEmployeeEmail"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "InsertingUpdatingEmployeeEmail"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number
                Throw

            End Try
        End Using



    End Sub

    Public Shared Sub DeleteEmployeeEmails(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes Employee Email record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try

                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From Employee_Email "
                strSQL = strSQL & "Where  Company_Code  = @company_code and "
                strSQL = strSQL & "       Emp_ID        = @emp_id "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
                sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
                sqlCmd.ExecuteNonQuery()
                '------------------------------------------------------------------------------------------------

            Catch ex As SqlException

                rObjMessage.MsgCode = "DeletingEmployeeEmail"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number
                Throw

            End Try
        End Using




    End Sub



    Public Shared Sub DeleteEmployeeEmail(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes Employee Email record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From Employee_Email "
            strSQL = strSQL & "Where  Company_Code  = @company_code and "
            strSQL = strSQL & "       Emp_ID        = @emp_id and "
            strSQL = strSQL & "       Email         = @email "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@email", rObjEmployee.Email)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingEmployeeEmail"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function InsertUpdateEmployeeEmail(ByVal rLstEmployees As List(Of Employee), ByVal Emp_ID As String, ByVal ObjMessage As MessageObject) As MessageObject

        Dim sqlCmd As SqlCommand

        Dim rObjEmployee_Before = EmployeeManager.GetEmployee(Emp_ID, ObjMessage)

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            conSQL.Open()

            Using trnSQL = conSQL.BeginTransaction()

                Try
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                    sqlCmd.Transaction = trnSQL



                    EmployeeDB.DeleteEmployeeEmails(GeneralManager.GetCurrentCompanyCode, Emp_ID, GeneralManager.GetConnectionString, ObjMessage, sqlCmd)

                    If (String.IsNullOrEmpty(ObjMessage.MsgCode)) Then
                        For Each e In rLstEmployees
                            EmployeeDB.InsertEmployeeEmail(e, GeneralManager.GetConnectionString, ObjMessage, sqlCmd)

                            If Not (String.IsNullOrEmpty(ObjMessage.MsgCode)) Then
                                trnSQL.Rollback()
                                Exit For
                            End If
                        Next
                    Else
                        trnSQL.Rollback()
                    End If

                    If (String.IsNullOrEmpty(ObjMessage.MsgCode)) Then
                        trnSQL.Commit()
                    End If


                Catch ex As Exception

                    trnSQL.Rollback()
                    ObjMessage.MsgCode = ex.Message

                End Try
            End Using

        End Using

        Dim rObjEmployee_After = EmployeeManager.GetEmployee(Emp_ID, ObjMessage)

        If Not (rObjEmployee_Before Is Nothing) And Not (rObjEmployee_After Is Nothing) Then
            Dim lsCompareObjects = GeneralManager.CompareObjects_General(rObjEmployee_Before, rObjEmployee_After)

            If (lsCompareObjects.Count > 0) Then
                InsertEmpProfileHistory(Emp_ID, rObjEmployee_Before, rObjEmployee_After, "Email Update", ObjMessage)
            End If

        End If

        Return ObjMessage

    End Function

    Public Shared Sub UpdatePhysicalLastReminder(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update PhysicalLast_Reminder .                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjEmployee.Action = "UPDATE") Then 'UPDATE       

                '------------------------------------------------------------------------------------------------
                'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "UPDATE Employee_Head "
                strSQL = strSQL & "SET    PhysicalLast_Reminder = @physicallst_reminder "
                strSQL = strSQL & "WHERE  Company_Code      = @company_code AND "
                strSQL = strSQL & "       Emp_ID            = @emp_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID.ToUpper)
            sqlCmd.Parameters.AddWithValue("@physicallst_reminder", rObjEmployee.PhysicalLast_Reminder)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingPhysicalLastReminder"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rObjEmployee.Employee_ID
    End Sub

    Public Shared Sub UpdateExitClearanceReminderDate(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update ExitClearance_ReminderDate.                               ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If (rObjEmployee.Action = "UPDATE") Then 'UPDATE       

                '------------------------------------------------------------------------------------------------
                'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "UPDATE Employee_Head "
                strSQL = strSQL & "SET    ExitClearance_ReminderDate = @reminder_sending_date "
                strSQL = strSQL & "WHERE  Company_Code      = @company_code AND "
                strSQL = strSQL & "       Emp_ID            = @emp_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID.ToUpper)
            sqlCmd.Parameters.AddWithValue("@reminder_sending_date", IIf(rObjEmployee.ExitClearance_ReminderDate = "", DBNull.Value, rObjEmployee.ExitClearance_ReminderDate))
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingExitClearanceReminderDate"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
        rObjMessage.ReturnKey = rObjEmployee.Employee_ID
    End Sub
    Public Shared Function GetEmployeeEmailByUserGroup(ByVal rStrCompanyCode As String, ByVal rStrUserGroupCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrRequest_SysNo As String = "") As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        'Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim StrEmail As String = ""
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()

            sqlCmd.Connection = conSQL

            If (String.IsNullOrEmpty(rStrRequest_SysNo)) Then

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & " SELECT ISNULL(EE.Email,U.Email) Email  "
                strSQL = strSQL & " FROM User_Group UG "
                strSQL = strSQL & " 	JOIN User_Head U ON UG.Company_Code = U.Company_Code AND UG.User_ID = U.User_ID  "
                strSQL = strSQL & " 	LEFT JOIN Employee_Head EH ON UG.Company_Code = EH.Company_Code AND  EH.Emp_ID = U.Emp_ID "
                strSQL = strSQL & "                                 and EH.Status = @ActiveStatus "
                strSQL = strSQL & " 	LEFT JOIN Employee_Email EE ON  UG.Company_Code = EE.Company_Code AND  EE.Emp_ID = EH.Emp_ID  "
                strSQL = strSQL & "                                 and [Primary] = @Yes "
                strSQL = strSQL & " WHERE UG.Company_Code = @Company_Code "
                strSQL = strSQL & " and UG.Group_Code = @Group_Code "
                strSQL = strSQL & " and U.Status =  @ActiveStatus "
                '------------------------------------------------------------------------------------------------

            Else


                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & " SELECT ISNULL(EE.Email,U.Email) Email  "
                strSQL = strSQL & " FROM User_Group UG "
                strSQL = strSQL & " 	JOIN User_Head U ON UG.Company_Code = U.Company_Code AND UG.User_ID = U.User_ID  "
                strSQL = strSQL & " 	LEFT JOIN Employee_Head EH ON UG.Company_Code = EH.Company_Code AND  EH.Emp_ID = U.Emp_ID "
                strSQL = strSQL & "                                 and EH.Status = @ActiveStatus "
                strSQL = strSQL & " 	LEFT JOIN Employee_Email EE ON  UG.Company_Code = EE.Company_Code AND  EE.Emp_ID = EH.Emp_ID  "
                strSQL = strSQL & "                                 and [Primary] = @Yes "
                strSQL = strSQL & " WHERE UG.Company_Code = @Company_Code "
                'strSQL = strSQL & " and UG.Group_Code = @Group_Code "
                strSQL = strSQL & " and UG.Group_Code = case (select top 1 type from Request_Item_BankToken where request_SysNo = @rStrRequest_SysNo)"
                strSQL = strSQL & " when 'Non-Payroll'    then 'BTNPayroll'"
                strSQL = strSQL & " when 'Payroll' then 'BTPayroll'"
                strSQL = strSQL & " Else @Group_Code "
                strSQL = strSQL & " End"
                strSQL = strSQL & " And U.Status =  @ActiveStatus "
                '------------------------------------------------------------------------------------------------


            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@Group_Code", rStrUserGroupCode)
            sqlCmd.Parameters.AddWithValue("@Yes", GeneralManager.GetYesCode)
            sqlCmd.Parameters.AddWithValue("@ActiveStatus", GeneralManager.GetStatusActive)
            If Not (String.IsNullOrEmpty(rStrRequest_SysNo)) Then
                sqlCmd.Parameters.AddWithValue("@rStrRequest_SysNo", rStrRequest_SysNo)
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            StrEmail = ""

            While sqlReader.Read()
                StrEmail = StrEmail + sqlReader.GetString(sqlReader.GetOrdinal("Email")) + ";"
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return StrEmail

    End Function


#End Region

#Region "Public Functions (Delegation)"

    Public Shared Function GetRequesterDelegations(ByVal rStrCompanyCode As String, ByVal rStrRequesterID As String, ByVal rStrRequesterName As String, ByVal rStrDelegateeName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim strSQL As String = ""
        Dim i As Integer = 0

        Dim lstSystemCode As List(Of String) = New List(Of String)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString())
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name As Requester_Name, a.Delegatee_ID, c.User_Name As Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
            strSQL = strSQL & "FROM   Requester_Delegation a "
            strSQL = strSQL & "         Left Join User_Head b On a.Company_Code = b.Company_Code And a.Requester_ID = b.User_ID "
            strSQL = strSQL & "         Left Join User_Head c On a.Company_Code = c.Company_Code And a.Delegatee_ID = c.User_ID "
            strSQL = strSQL & "Where  (b.User_Name Like @requester_name Or @requester_name Is null) And "
            strSQL = strSQL & "       (c.User_Name Like @delegatee_name Or @delegatee_name Is null) And "
            strSQL = strSQL & "       (a.Requester_ID Like @requester_id Or @requester_id Is null) And "
            strSQL = strSQL & "       a.Company_Code = @company_code "
            strSQL = strSQL & "Order  By " & EmployeeDB.GetDelegationTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@requester_id", IIf(rStrRequesterID = "", DBNull.Value, rStrRequesterID))
            sqlCmd.Parameters.AddWithValue("@requester_name", IIf(rStrRequesterName = "", DBNull.Value, "%" & rStrRequesterName & "%"))
            sqlCmd.Parameters.AddWithValue("@delegatee_name", IIf(rStrDelegateeName = "", DBNull.Value, "%" & rStrDelegateeName & "%"))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()

                objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
                End If
                objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingDelegations"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetRequesterDelegation(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = New Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim i As Integer = 0

        Dim lstSystemCode As List(Of String) = New List(Of String)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString())
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name As Requester_Name, a.Delegatee_ID, c.User_Name As Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
            strSQL = strSQL & "From   Requester_Delegation a "
            strSQL = strSQL & "         Left Join User_Head b On a.Company_Code = b.Company_Code And a.Requester_ID = b.User_ID "
            strSQL = strSQL & "         Left Join User_Head c On a.Company_Code = c.Company_Code And a.Delegatee_ID = c.User_ID "
            strSQL = strSQL & "Where  (a.Unikey      = @unikey) And "
            strSQL = strSQL & "       a.Company_Code = @company_code "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@unikey", rLngUnikey)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()

                objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
                End If
                objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingDelegation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Function GetActiveRequesterDelegation(ByVal rStrCompanyCode As String, ByVal rStrApproverID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim objEmployee As Employee = New Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim i As Integer = 0

        Dim lstSystemCode As List(Of String) = New List(Of String)


        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name As Requester_Name, a.Delegatee_ID, c.User_Name As Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
            strSQL = strSQL & "From   Requester_Delegation a "
            strSQL = strSQL & "         Left Join User_Head b On a.Company_Code = b.Company_Code And a.Requester_ID = b.User_ID "
            strSQL = strSQL & "         Left Join User_Head c On a.Company_Code = c.Company_Code And a.Delegatee_ID = c.User_ID "
            strSQL = strSQL & "Where  (a.Requester_ID = @requester_id) And "
            strSQL = strSQL & "       a.Company_Code = @company_code And "
            strSQL = strSQL & "       c.Status = 'A' and "
            strSQL = strSQL & "        GETDATE()  between  a.Delegate_Period_From and a.Delegate_Period_To "
            'strSQL = strSQL & "       convert(varchar, GETDATE(), 101) between convert( varchar, a.Delegate_Period_From , 101) and convert( varchar,a.Delegate_Period_To, 101) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@requester_id", rStrApproverID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()

                objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
                End If
                objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingActiveDelegation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetRequesterDelegationCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master audit information.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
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
            strSQL = ""
            strSQL = strSQL & "select a.Unikey, a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, b.User_Name as xCreation_By_Name, c.User_Name as xLastUpdated_By_Name  "
            strSQL = strSQL & "From   Requester_Delegation a "
            strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Created_By = b.User_ID "
            strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.LastUpdated_By = c.User_ID "
            strSQL = strSQL & "Where  (a.Unikey = @unikey) and "
            strSQL = strSQL & "       a.Company_Code = @company_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@unikey", rLngUnikey)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()
                objEmployee.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objEmployee.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objEmployee.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objEmployee.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployeeCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Function GetRequesterDelegationByCriteria(ByVal rObjRequester As Employee, ByRef rObjMessage As MessageObject) As List(Of Employee)
        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim objEmployee As Employee = New Employee
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim i As Integer = 0
        conSQL = New SqlConnection(GeneralManager.GetConnectionString())
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""

            strSQL = ""
            strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name as Requester_Name, a.Delegatee_ID,   "
            strSQL = strSQL & "       c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To "
            strSQL = strSQL & "From   Requester_Delegation a "
            strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Requester_ID = b.User_ID "
            strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
            strSQL = strSQL & "Where  (a.Delegatee_ID = @Requester_ID OR @Delegatee_ID = a.Requester_ID OR (@Requester_ID = a.Requester_ID AND @Delegatee_ID = a.Delegatee_ID)) and "
            strSQL = strSQL & "       ((@period_to BETWEEN a.Delegate_Period_From and a.Delegate_Period_To)  OR "
            strSQL = strSQL & "       (@period_from BETWEEN a.Delegate_Period_From and a.Delegate_Period_To))  and "
            strSQL = strSQL & "       (a.Company_Code = @company_code)  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjRequester.Company_Code)
            sqlCmd.Parameters.AddWithValue("@Requester_ID", rObjRequester.Requester_ID)
            sqlCmd.Parameters.AddWithValue("@Delegatee_ID", rObjRequester.Delegatee_ID)
            sqlCmd.Parameters.AddWithValue("@period_to", rObjRequester.Delegate_Period_To)
            sqlCmd.Parameters.AddWithValue("@period_from", rObjRequester.Delegate_Period_From)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()

                objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
                End If
                objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
                    objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingDelegation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try
        Return lstEmployee
    End Function

    Public Shared Sub InsertUpdateRequesterDelegation(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update 
            If (rObjEmployee.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Requester_Delegation ( "
                strSQL = strSQL & "  Unikey, "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Requester_ID, "
                strSQL = strSQL & "  Delegatee_ID, "
                strSQL = strSQL & "  Delegate_Period_From, "
                strSQL = strSQL & "  Delegate_Period_To, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From Requester_Delegation), "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @requester_id, "
                strSQL = strSQL & "  @delegatee_id, "
                strSQL = strSQL & "  @delegate_period_from, "
                strSQL = strSQL & "  @delegate_period_to, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update Requester_Delegation "
                strSQL = strSQL & "Set    Requester_ID           = @requester_id, "
                strSQL = strSQL & "       Delegatee_ID          = @delegatee_id, "
                strSQL = strSQL & "       Delegate_Period_From  = @delegate_period_from, "
                strSQL = strSQL & "       Delegate_Period_To    = @delegate_period_to, "
                strSQL = strSQL & "       LastUpdated_By        = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date      = getdate() "
                strSQL = strSQL & "Where  Unikey                = @unikey and "
                strSQL = strSQL & "       Company_Code          = @company_code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@unikey", rObjEmployee.Unikey)
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@getdate", rObjEmployee.Unikey)
            sqlCmd.Parameters.AddWithValue("@requester_id", rObjEmployee.Requester_ID)
            sqlCmd.Parameters.AddWithValue("@delegatee_id", rObjEmployee.Delegatee_ID)
            sqlCmd.Parameters.AddWithValue("@delegate_period_from", rObjEmployee.Delegate_Period_From)
            sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjEmployee.Delegate_Period_To & " 23:59:59")
            sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployee.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()


            '--- Insert/Update to History Table 
            If (rObjEmployee.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Requester_Delegation_History ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Requester_ID, "
                strSQL = strSQL & "  Delegatee_ID, "
                strSQL = strSQL & "  Delegate_Period_From, "
                strSQL = strSQL & "  Delegate_Period_To, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @requester_id, "
                strSQL = strSQL & "  @delegatee_id, "
                strSQL = strSQL & "  @delegate_period_from, "
                strSQL = strSQL & "  @delegate_period_to, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------

            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@getdate", rObjEmployee.Unikey)
            sqlCmd.Parameters.AddWithValue("@requester_id", rObjEmployee.Requester_ID)
            sqlCmd.Parameters.AddWithValue("@delegatee_id", rObjEmployee.Delegatee_ID)
            sqlCmd.Parameters.AddWithValue("@delegate_period_from", rObjEmployee.Delegate_Period_From)
            sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjEmployee.Delegate_Period_To & " 23:59:59")
            sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployee.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordDelegation"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingDelegation"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
    End Sub

    Public Shared Function GetDelegateeList(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrOrgStructCode As String,
                                            ByVal rStrDepartmentCode As String, ByVal rStrDepartmentDesc As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Select '' as User_ID, '' as User_Name, '' as UserNameAndID "
            strSQL = strSQL & " UNION "
            strSQL = strSQL & " select  distinct a.User_ID, a.User_Name,a.User_Name + ' (' + a.User_ID + ')' as UserNameAndID "
            strSQL = strSQL & " From    User_Head as a "
            strSQL = strSQL & "           INNER Join User_Group as b ON a.Company_Code = b.Company_Code and a.User_ID = b.User_ID  "
            strSQL = strSQL & "           LEFT JOIN Employee_Head as c on c.Company_Code = a.Company_Code and c.Emp_ID = a.Emp_ID "
            strSQL = strSQL & "           LEFT JOIN OrgStruct_Dept as d on d.Company_Code = a.Company_Code and d.dept_code = c.dept_code "
            strSQL = strSQL & " Where   (a.Company_Code = @company_code) and "
            strSQL = strSQL & "         (b.Group_Code like @usergroup_id) and "
            strSQL = strSQL & "         (a.Status = @status or @status is null) and "
            'strSQL = strSQL & "         (c.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null) and "
            strSQL = strSQL & "         (d.Dept_Description = @department_desc or @department_desc is null) "
            strSQL = strSQL & " Order   By User_Name "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & GeneralManager.GetGroupRequester & "%")
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            'sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@department_code", IIf(rStrDepartmentCode = "", DBNull.Value, rStrDepartmentCode))
            sqlCmd.Parameters.AddWithValue("@department_desc", IIf(rStrDepartmentDesc = "", DBNull.Value, rStrDepartmentDesc))

            Using AppMonLogging.StepWithProfiler("EmployeeManager", "GetDelegateeList", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)
            End Using



        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingDelegateeList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Sub DeleteRequesterDelegation(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------

            strSQL = ""
            strSQL = strSQL & " DELETE FROM Requester_Delegation"
            strSQL = strSQL & " WHERE Unikey  IN"
            strSQL = strSQL & " ("
            strSQL = strSQL & "   Select Unikey"
            strSQL = strSQL & " 	FROM Requester_Delegation RD"
            strSQL = strSQL & " 	WHERE  RD.Delegatee_ID + CAST(RD.Delegate_Period_From as VARCHAR) + CAST(RD.Delegate_Period_To as VARCHAR) IN"
            strSQL = strSQL & "	("
            strSQL = strSQL & "		SELECT Delegatee_ID + CAST(Delegate_Period_From as VARCHAR) + CAST(Delegate_Period_To as VARCHAR) "
            strSQL = strSQL & "   FROM Requester_Delegation"
            strSQL = strSQL & "		WHERE Unikey = @unikey AND Company_Code =@Company_Code"
            strSQL = strSQL & "	)"

            If UserManager.GetAccessControl("RDEL009", rObjMessage) Then
                strSQL = strSQL & "	AND RD.Requester_ID  IN (select Emp_ID  from Employee_Head where (Dept_Code =@Management_Department or Dept_Code =@Management_Department2) AND Status = @status_active)"
            Else
                strSQL = strSQL & "	AND Unikey = @unikey"
            End If

            strSQL = strSQL & " ) "
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@unikey", rObjEmployee.Unikey)
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@Management_Department", GeneralManager.GetManagementDepartment)
            sqlCmd.Parameters.AddWithValue("@Management_Department2", "MGMO")

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            rObjMessage.MsgCode = "DeletingDelegation"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
    End Sub

#End Region


#Region "Public Functions (Employee Action)"

    Public Shared Function GetLastEmployeeAction(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrActionCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader

        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as Action_Desc "
            strSQL = strSQL & "From   Employee_Action as a "
            strSQL = strSQL & "         Left Join SYS_EmployeeAction as b on a.Action_Code = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Action_Code       = @action_code or @action_code is null)  and  "
            strSQL = strSQL & "       (a.Emp_ID       = @emp_id)  "
            strSQL = strSQL & "Order  By a.Action_Date desc "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@action_code", IIf(rStrActionCode = "", DBNull.Value, rStrActionCode))
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
                objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objEmployee.Action_By = sqlReader.GetString(sqlReader.GetOrdinal("Action_By"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Date")).Equals(DBNull.Value)) Then
                    objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Action_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                objEmployee.Action_Code = sqlReader.GetString(sqlReader.GetOrdinal("Action_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Desc")).Equals(DBNull.Value)) Then
                    objEmployee.Action_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Action_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
                    objEmployee.Action_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
                End If

            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployeeAction"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Sub InsertEmployeeAction(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts Employee Email record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Insert Into Employee_Action ( "
            strSQL = strSQL & "  Company_Code, "
            strSQL = strSQL & "  Emp_ID, "
            strSQL = strSQL & "  Action_Date, "
            strSQL = strSQL & "  Action_By, "
            strSQL = strSQL & "  Action_Code, "
            strSQL = strSQL & "  Remarks ) "
            strSQL = strSQL & "Values ( "
            strSQL = strSQL & "  @company_code, "
            strSQL = strSQL & "  @emp_id, "
            strSQL = strSQL & "  @action_date, "
            strSQL = strSQL & "  @action_by, "
            strSQL = strSQL & "  @action_code, "
            strSQL = strSQL & "  @remarks "
            strSQL = strSQL & ") "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@action_date", rObjEmployee.Action_Date)
            sqlCmd.Parameters.AddWithValue("@action_by", rObjEmployee.Action_By)
            sqlCmd.Parameters.AddWithValue("@action_code", rObjEmployee.Action_Code)
            sqlCmd.Parameters.AddWithValue("@remarks", rObjEmployee.Action_Remarks)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordEmployeeAction"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingEmployeeAction"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub


    Public Shared Sub InsertEmployeeImport_Log(strEmp_ID As String, strRawData As String, strReturn As String, strStatus As String, strRemarks As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts Employee Email record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = "DECLARE @NewID INT; "
            strSQL = strSQL & "SET @NewID = ISNULL((SELECT MAX(ID) + 1 FROM EmployeeImport_Log), 1); "
            strSQL = strSQL & "IF EXISTS (SELECT 1 FROM EmployeeImport_Log WHERE Emp_ID = @Emp_ID) "
            strSQL = strSQL & "BEGIN "
            strSQL = strSQL & "    UPDATE EmployeeImport_Log "
            strSQL = strSQL & "    SET RawData = @RawData, [Return] = @Return, Status = @Status, Remarks = @remarks "
            strSQL = strSQL & "    WHERE Emp_ID = @Emp_ID; "
            strSQL = strSQL & "END "
            strSQL = strSQL & "ELSE "
            strSQL = strSQL & "BEGIN "
            strSQL = strSQL & "    Insert Into EmployeeImport_Log (ID, Emp_ID, RawData, [Return], Status, Remarks) "
            strSQL = strSQL & "    Values (@NewID, @Emp_ID, @RawData, @Return, @Status, @remarks); "
            strSQL = strSQL & "END; "


            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Emp_ID", strEmp_ID)
            sqlCmd.Parameters.AddWithValue("@RawData", strRawData)
            sqlCmd.Parameters.AddWithValue("@Return", strReturn)
            sqlCmd.Parameters.AddWithValue("@Status", strStatus)
            sqlCmd.Parameters.AddWithValue("@remarks", strRemarks)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordEmployeeImport_Log"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertEmployeeImport_Log"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number

        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try


    End Sub


    Public Shared Function GetEmployeeInterface_Process(ByVal strSource As String) As List(Of String)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lsEmployeeIds As New List(Of String)

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)

        Try
            conSQL.Open()
            sqlCmd = New SqlCommand("SELECT Emp_ID FROM Employee_Interface_Log WHERE Status = @Status and Source = @Source", conSQL)

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Status", GeneralManager.GetStatusPending)
            sqlCmd.Parameters.AddWithValue("@Source", strSource)

            sqlReader = sqlCmd.ExecuteReader()

            While sqlReader.Read()
                lsEmployeeIds.Add(sqlReader("Emp_ID").ToString())
            End While

            sqlReader.Close()

        Catch ex As SqlException
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "GetEmployeeInterface_Process Error", ex.ToString())

        Finally
            If conSQL.State = ConnectionState.Open Then
                conSQL.Close()
            End If
            conSQL.Dispose()
        End Try

        Return lsEmployeeIds
    End Function

    Public Shared Sub UpsertEmployeeInterfaceLog(empId As String, status As String, remarks As String, source As String, Source_Type As String, Endpoint As String)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)

        Try
            conSQL.Open()

            ' Use MERGE statement for upsert
            Dim strSQL As String = "
            MERGE Employee_Interface_Log AS target
            USING (SELECT @Emp_ID AS Emp_ID) AS source
            ON target.Emp_ID = source.Emp_ID
            WHEN MATCHED THEN
                UPDATE SET 

                    Status = @Status, 
                    Remarks = @Remarks, 
                    ModifiedAt = SYSDATETIME()
            WHEN NOT MATCHED THEN
                INSERT (Emp_ID, Source, Source_Type, Endpoint, Status, Remarks, CreatedAt, ModifiedAt)
                VALUES (@Emp_ID, @Source, @Source_Type, @Endpoint, @Status, @Remarks, getdate(), getdate());"

            sqlCmd = New SqlCommand(strSQL, conSQL)
            sqlCmd.Parameters.AddWithValue("@Emp_ID", empId)
            sqlCmd.Parameters.AddWithValue("@Status", status)
            sqlCmd.Parameters.AddWithValue("@Remarks", remarks)
            sqlCmd.Parameters.AddWithValue("@Source", source)
            sqlCmd.Parameters.AddWithValue("@Source_Type", Source_Type)
            sqlCmd.Parameters.AddWithValue("@Endpoint", Endpoint)

            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "UpsertEmployeeInterfaceLog Error", ex.ToString())

        Finally
            If conSQL.State = ConnectionState.Open Then
                conSQL.Close()
            End If
            conSQL.Dispose()
        End Try
    End Sub




#End Region

#Region "Public Functions (Employee Bank)"

    Public Shared Function GetMasterEmployeeBanks(ByVal rStrCompanyCode As String, ByVal rStrBankName As String, ByVal rStrBankCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstEmployee As List(Of Employee) = New List(Of Employee)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim objEmployee As Employee = Nothing

        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Bank_Code, a.Bank_Short_name, b.Branch_Code, b.Description As Bank_Name, b.ACHBank_Code, b.Is_Active As Status    "
            strSQL = strSQL & "from Master_Bank a "
            strSQL = strSQL & "  LEFT JOIN Master_Branch b On a.Bank_Code = b.Bank_Code "
            strSQL = strSQL & "Where  (b.Country_Code = @country_code)  "
            strSQL = strSQL & "  And (a.Bank_Code Like @bank_code Or @bank_code Is null)  "
            strSQL = strSQL & "  And  (b.Description Like @bank_name Or @bank_name Is null)  "
            strSQL = strSQL & "  And b.Is_Active = 1 And a.Is_Active = 1"
            strSQL = strSQL & "Order  By " & EmployeeDB.GetMasterEmployeeBankTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@country_code", GeneralManager.GetEmployeeBankCountry)
            sqlCmd.Parameters.AddWithValue("@bank_code", IIf(rStrBankCode = "", DBNull.Value, "%" & rStrBankCode & "%"))
            sqlCmd.Parameters.AddWithValue("@bank_name", IIf(rStrBankName = "", DBNull.Value, "%" & rStrBankName & "%"))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objEmployee = New Employee()
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Short_name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankShortName = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Short_name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Branch_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankName = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ACHBank_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_ACHBankCode = sqlReader.GetString(sqlReader.GetOrdinal("ACHBank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objEmployee.Status = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("Status")) = True, GeneralManager.GetStatusActive, GeneralManager.GetStatusInactive)
                End If

                lstEmployee.Add(objEmployee)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterEmployeeBanks"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstEmployee

    End Function

    Public Shared Function GetMasterEmployeeBank(ByVal rStrCompanyCode As String, ByVal rStrBankCode As String, ByVal rStrBranchCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim objEmployee As Employee = Nothing

        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Bank_Code, a.Bank_Short_name, b.Branch_Code, b.Description As Bank_Name, b.ACHBank_Code, b.Is_Active As Status    "
            strSQL = strSQL & "from Master_Bank a "
            strSQL = strSQL & "  LEFT JOIN Master_Branch b On a.Bank_Code = b.Bank_Code "
            strSQL = strSQL & "Where  (a.Bank_Code = @bank_code)  "
            strSQL = strSQL & "  And (b.Branch_Code = @branch_code )  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@country_code", GeneralManager.GetEmployeeBankCountry)
            sqlCmd.Parameters.AddWithValue("@bank_code", rStrBankCode)
            sqlCmd.Parameters.AddWithValue("@branch_code", rStrBranchCode)
            sqlReader = sqlCmd.ExecuteReader()

            If sqlReader.Read() Then
                objEmployee = New Employee()
                objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Short_name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankShortName = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Short_name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Branch_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankName = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ACHBank_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_ACHBankCode = sqlReader.GetString(sqlReader.GetOrdinal("ACHBank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objEmployee.Status = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("Status")) = True, GeneralManager.GetStatusActive, GeneralManager.GetStatusInactive)
                End If
            End If
            sqlReader.Close()



            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description As Status_Desc    "
            strSQL = strSQL & "From Master_BankBranch a "
            strSQL = strSQL & " LEFT JOIN SYS_MasterStatus b On a.Status = b.Code And b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Bank_Code = @bank_code)  "
            strSQL = strSQL & "  And (a.Branch_Code = @branch_code)  "
            'strSQL = strSQL & "  And (status = @active_status)"
            strSQL = strSQL & "Order  By a.ACHBranch_Code, a.Branch_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@bank_code", rStrBankCode)
            sqlCmd.Parameters.AddWithValue("@branch_code", rStrBranchCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetCultureCode)
            'sqlCmd.Parameters.AddWithValue("@active_status", GeneralManager.GetStatusActive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim objBank As Employee.Employee_Bank = New Employee.Employee_Bank()
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Bank_Code")) Then objBank.Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Branch_Code")) Then objBank.Branch_Code = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Code"))

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ACHBranch_Code")) Then objBank.ACHBranch_Code = sqlReader.GetString(sqlReader.GetOrdinal("ACHBranch_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Swift_Code")) Then objBank.Swift_Code = sqlReader.GetString(sqlReader.GetOrdinal("Swift_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Branch_Description")) Then objBank.Branch_Name = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objBank.BankBranch_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objBank.BankBranch_StatusDesc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

                objEmployee.EmployeeBankList.Add(objBank)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterEmployeeBank"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function

    Public Shared Function GetMasterEmployeeBankByBranchCode(ByVal rStrCompanyCode As String, ByVal rStrBranchCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim objEmployee As Employee = Nothing

        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Bank_Code, a.Bank_Short_name, b.Branch_Code, b.Description As Bank_Name, b.ACHBank_Code, b.Is_Active As Status    "
            strSQL = strSQL & "from Master_Bank a "
            strSQL = strSQL & "  LEFT JOIN Master_Branch b On a.Bank_Code = b.Bank_Code "
            strSQL = strSQL & "Where (b.Branch_Code = @branch_code )  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@country_code", GeneralManager.GetEmployeeBankCountry)
            sqlCmd.Parameters.AddWithValue("@branch_code", rStrBranchCode)
            sqlReader = sqlCmd.ExecuteReader()

            If sqlReader.Read() Then
                objEmployee = New Employee()
                objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankCode = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Short_name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankShortName = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Short_name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Branch_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BranchCode = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Name")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_BankName = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ACHBank_Code")).Equals(DBNull.Value)) Then
                    objEmployee.Bank_Account_ACHBankCode = sqlReader.GetString(sqlReader.GetOrdinal("ACHBank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objEmployee.Status = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("Status")) = True, GeneralManager.GetStatusActive, GeneralManager.GetStatusInactive)
                End If
            End If
            sqlReader.Close()



            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select *    "
            strSQL = strSQL & "From Master_BankBranch a "
            strSQL = strSQL & "Where  (a.Branch_Code = @branch_code)  "
            strSQL = strSQL & "  And (status = @active_status)"
            strSQL = strSQL & "Order  By a.ACHBranch_Code, Branch_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@branch_code", rStrBranchCode)
            sqlCmd.Parameters.AddWithValue("@active_status", GeneralManager.GetStatusActive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim objBank As Employee.Employee_Bank = New Employee.Employee_Bank()
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Bank_Code")) Then objBank.Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Branch_Code")) Then objBank.Branch_Code = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Code"))

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ACHBranch_Code")) Then objBank.ACHBranch_Code = sqlReader.GetString(sqlReader.GetOrdinal("ACHBranch_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Swift_Code")) Then objBank.Swift_Code = sqlReader.GetString(sqlReader.GetOrdinal("Swift_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Branch_Description")) Then objBank.Branch_Name = sqlReader.GetString(sqlReader.GetOrdinal("Branch_Description"))

                objEmployee.EmployeeBankList.Add(objBank)

            End While
            sqlReader.Close()




        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterEmployeeBank"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objEmployee

    End Function


    Public Shared Sub UpdateMasterEmployeeBank(ByVal rObjMasterEmployeeBank As Employee, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user record.                                     ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""
        Dim strList As String
        Dim strMappedCompanyCode As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            '------------------------------------------------------------------------------------------------
            ' UPDATE
            '------------------------------------------------------------------------------------------------


            strSQL = <string>

          UPDATE Master_Branch
          SET ACHBank_Code = @achbank_code,
            Description = @description,
            Modified_Date = GETDATE()
          WHERE Branch_Code = @branch_code
            and Bank_Code = @bank_code
      
        </string>.Value()




            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@achbank_code", rObjMasterEmployeeBank.Bank_Account_ACHBankCode)
            sqlCmd.Parameters.AddWithValue("@description", rObjMasterEmployeeBank.Bank_Account_BankName)
            sqlCmd.Parameters.AddWithValue("@branch_code", rObjMasterEmployeeBank.Bank_Account_BranchCode)
            sqlCmd.Parameters.AddWithValue("@bank_code", rObjMasterEmployeeBank.Bank_Account_BankCode)

            sqlCmd.ExecuteNonQuery()

            '---------------------------------------------------------------------------------------------------
            ' save branch list
            '---------------------------------------------------------------------------------------------------
            strList = ""
            For Each objItem As Employee.Employee_Bank In rObjMasterEmployeeBank.EmployeeBankList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from Master_BankBranch WHERE Branch_Code = @branch_code  and Bank_Code = @bank_code and ACHBranch_Code = @achbranch_code ) 
          UPDATE Master_BankBranch
          SET Branch_Description = @branch_description, 
            Swift_Code = @swift_code, 
            Status = @active_status,
            LastUpdated_By = @created_by, 
            LastUpdated_Date = GETDATE() 
          WHERE Branch_Code = @branch_code  
            and Bank_Code = @bank_code 
            and ACHBranch_Code = @achbranch_code  
        ELSE 
          INSERT INTO Master_BankBranch
          ( 
            Bank_Code,
            Branch_Code,
            Branch_Description,
            Swift_Code,
            ACHBranch_Code,
            Status, 
            Created_By, 
            Creation_Date, 
            LastUpdated_By, 
            LastUpdated_Date 
          ) VALUES ( 
            @bank_code,
            @branch_code,
            @branch_description,
            @swift_code,
            @achbranch_code,
            @active_status, 
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()

                sqlCmd.Parameters.AddWithValue("@bank_code", rObjMasterEmployeeBank.Bank_Account_BankCode)
                sqlCmd.Parameters.AddWithValue("@branch_code", rObjMasterEmployeeBank.Bank_Account_BranchCode)
                sqlCmd.Parameters.AddWithValue("@branch_description", objItem.Branch_Name)
                sqlCmd.Parameters.AddWithValue("@swift_code", objItem.Swift_Code)
                sqlCmd.Parameters.AddWithValue("@active_status", objItem.BankBranch_Status)
                sqlCmd.Parameters.AddWithValue("@achbranch_code", objItem.ACHBranch_Code)
                sqlCmd.Parameters.AddWithValue("@created_by", rObjMasterEmployeeBank.Created_By)
                sqlCmd.ExecuteNonQuery()

                strList &= ",'" & objItem.ACHBranch_Code.Replace("'", "''") & "'"
            Next

            'strSQL = <string>
            '  Update Master_BankBranch
            '  Set Status = @inactive_status 
            '  WHERE Branch_Code = @branch_code  
            '      and Bank_Code = @bank_code 
            '      and ACHBranch_Code NOT IN(''<%= strList %>)
            '</string>.Value()

            'sqlCmd.CommandText = strSQL
            'sqlCmd.Parameters.Clear()
            'sqlCmd.Parameters.AddWithValue("@inactive_status", GeneralManager.GetStatusInactive)
            'sqlCmd.Parameters.AddWithValue("@branch_code", rObjMasterEmployeeBank.Bank_Account_BranchCode)
            'sqlCmd.Parameters.AddWithValue("@bank_code", rObjMasterEmployeeBank.Bank_Account_BankCode)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()


        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordBranch"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingBranch"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Catch ex As Exception
            rObjMessage.MsgCode = "InsertingUpdatingBranch"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

        rObjMessage.ReturnKey = rObjMasterEmployeeBank.Bank_Account_BranchCode

    End Sub


    Public Shared Function GetMasterEmployeeBanksForDropdown() As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select  b.Branch_Code , b.ACHBank_Code + ' ' + isnull(b.Description,'') as DisplayName, b.Bank_Code, b.ACHBank_Code, b.Description as Bank_Name  "
            strSQL = strSQL & "from Master_Bank a "
            strSQL = strSQL & "  LEFT JOIN Master_Branch b on a.Bank_Code = b.Bank_Code "
            strSQL = strSQL & "Where  (b.Country_Code = @country_code)  "
            strSQL = strSQL & "  and a.Is_Active = 1  and b.Is_Active = 1  "
            strSQL = strSQL & "  and (b.ACHBank_Code is not null  and b.ACHBank_Code <> '') "
            strSQL = strSQL & "Order  By b.ACHBank_Code, b.Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@country_code", GeneralManager.GetEmployeeBankCountry)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            '---
        Catch ex2 As Exception
            '---
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function


    Public Shared Function GetMasterEmployeeBankBranchsForDropdown(ByVal rStrBranchCode As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select   a.ACHBranch_Code, a.ACHBranch_Code + ' ' + isnull(a.Branch_Description,'') as DisplayName , a.Branch_Description, a.Swift_Code  "
            strSQL = strSQL & "From Master_BankBranch a  "
            strSQL = strSQL & "   LEFT JOIN Master_Branch b on b.Branch_Code = a.Branch_Code and b.Bank_Code = a.Bank_Code "
            strSQL = strSQL & "Where  (b.Branch_Code = @branch_code)  "
            strSQL = strSQL & "  and (a.status = @active_status) "
            strSQL = strSQL & "  and b.Is_Active = 1 "
            strSQL = strSQL & "Order  By a.ACHBranch_Code, Branch_Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@branch_code", rStrBranchCode)
            sqlCmd.Parameters.AddWithValue("@active_status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            '---
        Catch ex2 As Exception
            '---
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetEmployeePrefixCount(ByVal rStrConn As String, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(rStrConn)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                         SELECT 
                            Prefix,
                            COUNT(*) AS Total_Count
                        FROM
                        (
                            SELECT 
                                CASE 
                                    WHEN PATINDEX('%[^a-zA-Z]%', e.Emp_ID) > 0 THEN LEFT(e.Emp_ID, PATINDEX('%[^a-zA-Z]%', e.Emp_ID) - 1)
                                    ELSE ''
                                END AS prefix,
                                e.OrgStruct_Code,
                                o.Short_Name,
                                o.LocalOperation_Company
                            FROM 
                                Employee_Head e
                            LEFT JOIN 
                                OrgStruct_Head o ON o.OrgStruct_Code = e.OrgStruct_Code
                            WHERE 
                                e.Status = 'A'
                                AND o.LocalOperation_Company = 'Y'
                        ) AS subquery
                        GROUP BY 
                            prefix,
                            OrgStruct_Code,
                            Short_Name,
                            LocalOperation_Company;
                     </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetEmployeePrefixCount"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

#End Region
End Class
